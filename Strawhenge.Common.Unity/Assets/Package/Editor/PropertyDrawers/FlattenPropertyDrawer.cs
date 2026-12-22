using System;
using System.Collections.Generic;
using System.Linq;
using Strawhenge.Common.Unity.Editor.Helpers;
using Strawhenge.Common.Unity.Serialization;
using UnityEditor;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.PropertyDrawers
{
    // Draws a [Flatten] field's children in its place, each as it would be drawn on its own (headers, tooltips and
    // custom drawers included), with no label or foldout for the field itself.
    // If the field's type has a drawer that's an IFlattenablePropertyDrawer, that draws the children instead.
    [CustomPropertyDrawer(typeof(FlattenAttribute))]
    public class FlattenPropertyDrawer : PropertyDrawer
    {
        const string NotSupportedMessage = "[Flatten] only works on a field of a serializable class or struct.";

        static readonly Dictionary<Type, IFlattenablePropertyDrawer> DrawersByFieldType = FindDrawers();

        static Dictionary<Type, IFlattenablePropertyDrawer> FindDrawers()
        {
            var drawersByFieldType = new Dictionary<Type, IFlattenablePropertyDrawer>();

            // Ordered, so the same one is used every time.
            var drawerTypes = TypeCache.GetTypesDerivedFrom<IFlattenablePropertyDrawer>()
                .Where(type => !type.IsAbstract && !type.IsGenericTypeDefinition)
                .OrderBy(type => type.FullName, StringComparer.Ordinal);

            foreach (var drawerType in drawerTypes)
            {
                var drawer = (IFlattenablePropertyDrawer)Activator.CreateInstance(drawerType);

                if (drawersByFieldType.TryGetValue(drawer.FieldType, out var existing))
                {
                    Debug.LogWarning(
                        $"'{drawerType.FullName}' and '{existing.GetType().FullName}' both flatten " +
                        $"'{drawer.FieldType.Name}' - using '{existing.GetType().FullName}'.");
                    continue;
                }

                drawersByFieldType.Add(drawer.FieldType, drawer);
            }

            return drawersByFieldType;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (!CanFlatten(property))
                return EditorGUIUtility.singleLineHeight * 2;

            if (TryGetDrawer(out var drawer))
                return drawer.GetFlattenedHeight(property);

            var height = -EditorGUIUtility.standardVerticalSpacing;

            foreach (var child in property.GetVisibleChildren())
                height += EditorGUIUtility.standardVerticalSpacing + EditorGUI.GetPropertyHeight(child, includeChildren: true);

            return Mathf.Max(0f, height);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (!CanFlatten(property))
            {
                EditorGUI.HelpBox(position, NotSupportedMessage, MessageType.Warning);
                return;
            }

            if (TryGetDrawer(out var drawer))
            {
                drawer.DrawFlattened(position, property);
                return;
            }

            foreach (var child in property.GetVisibleChildren())
            {
                position.height = EditorGUI.GetPropertyHeight(child, includeChildren: true);
                EditorGUI.PropertyField(position, child, includeChildren: true);
                position.y += position.height + EditorGUIUtility.standardVerticalSpacing;
            }
        }

        bool TryGetDrawer(out IFlattenablePropertyDrawer drawer) =>
            DrawersByFieldType.TryGetValue(GetDrawnType(fieldInfo.FieldType), out drawer);

        // On an array or list, Unity uses the drawer for each element, but fieldInfo is still the array or list's.
        static Type GetDrawnType(Type fieldType)
        {
            if (fieldType.IsArray)
                return fieldType.GetElementType();

            return fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(List<>)
                ? fieldType.GetGenericArguments()[0]
                : fieldType;
        }

        // Arrays are Generic too, but aren't a class or struct to flatten.
        static bool CanFlatten(SerializedProperty property) =>
            property.propertyType == SerializedPropertyType.Generic && !property.isArray;
    }
}