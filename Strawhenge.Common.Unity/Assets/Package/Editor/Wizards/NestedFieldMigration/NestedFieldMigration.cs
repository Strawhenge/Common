using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Strawhenge.Common.Unity.Editor.Wizards.NestedFieldMigration
{
    // Copies a ScriptableObject's fields into a nested serialized object that has fields of the same names, for when
    // the fields move into one (such as the serialized version of a SerializedSource, drawn with [Flatten]). Run it
    // while both sets of fields exist, then remove the old ones.
    static class NestedFieldMigration
    {
        const BindingFlags DeclaredInstanceFields =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        // The fields a type's assets can be migrated into: serialized fields of a serializable class, not a Unity
        // object, array or list.
        public static IReadOnlyList<FieldInfo> GetNestedFields(Type scriptableObjectType) =>
            GetSerializedFields(scriptableObjectType).Where(IsNestable).ToArray();

        // Which of the nested object's fields are copied (the asset has a field of the same name), and which aren't.
        public static NestedFieldMigrationPlan Plan(Type scriptableObjectType, FieldInfo nestedField)
        {
            var assetFieldNames = new HashSet<string>(GetSerializedFields(scriptableObjectType)
                .Where(field => field != nestedField)
                .Select(field => field.Name));

            var nestedFieldNames = GetSerializedFields(nestedField.FieldType)
                .Select(field => field.Name)
                .ToArray();

            return new NestedFieldMigrationPlan(
                nestedFieldNames.Where(assetFieldNames.Contains).ToArray(),
                nestedFieldNames.Where(name => !assetFieldNames.Contains(name)).ToArray());
        }

        // Every asset of the type (or a type derived from it) under Assets/, sub-assets included.
        public static IReadOnlyList<ScriptableObject> FindAssets(Type scriptableObjectType) =>
            AssetDatabase.FindAssets($"t:{scriptableObjectType.Name}", new[] { "Assets" })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Distinct()
                .SelectMany(AssetDatabase.LoadAllAssetsAtPath)
                .Where(scriptableObjectType.IsInstanceOfType)
                .Cast<ScriptableObject>()
                .ToArray();

        // Migrates each asset as one undo step, and saves them.
        public static void MigrateAssets(IReadOnlyList<ScriptableObject> assets, FieldInfo nestedField)
        {
            Undo.RecordObjects(assets.Cast<Object>().ToArray(), NestedFieldMigrationWizard.Name);

            foreach (var asset in assets)
            {
                Migrate(asset, nestedField);
                EditorUtility.SetDirty(asset);
            }

            AssetDatabase.SaveAssets();
        }

        // Sets each of the nested object's fields that has a field of the same name on the asset to that field's
        // value, through the asset's JSON. The asset's own fields, and nested fields with no match, are left as they
        // are. A null nested object is created first.
        public static void Migrate(ScriptableObject asset, FieldInfo nestedField)
        {
            var nested = nestedField.GetValue(asset) ?? Activator.CreateInstance(nestedField.FieldType, nonPublic: true);

            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(asset), nested);
            nestedField.SetValue(asset, nested);
        }

        // Base class fields first, as Unity serializes them.
        static IEnumerable<FieldInfo> GetSerializedFields(Type type)
        {
            var types = new Stack<Type>();
            for (var current = type; IsUserType(current); current = current.BaseType)
                types.Push(current);

            return types
                .SelectMany(current => current.GetFields(DeclaredInstanceFields))
                .Where(IsSerialized);
        }

        static bool IsUserType(Type type) =>
            type != null &&
            type != typeof(object) &&
            type != typeof(ScriptableObject) &&
            type != typeof(Object);

        static bool IsSerialized(FieldInfo field) =>
            !field.IsNotSerialized &&
            !field.IsInitOnly &&
            (field.IsPublic || field.IsDefined(typeof(SerializeField), inherit: false));

        static bool IsNestable(FieldInfo field)
        {
            var type = field.FieldType;

            return type.IsClass &&
                   !type.IsAbstract &&
                   !type.IsArray &&
                   type != typeof(string) &&
                   !typeof(Object).IsAssignableFrom(type) &&
                   !(type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>)) &&
                   type.IsDefined(typeof(SerializableAttribute), inherit: false);
        }
    }
}