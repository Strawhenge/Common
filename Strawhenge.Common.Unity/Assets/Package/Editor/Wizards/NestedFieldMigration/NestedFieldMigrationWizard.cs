using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Wizards.NestedFieldMigration
{
    // Copies the fields of every asset of a ScriptableObject type into one of its nested serialized objects, by
    // field name (NestedFieldMigration). Opened with a script selected in the Project window, it starts with that.
    public class NestedFieldMigrationWizard : ScriptableWizard
    {
        internal const string Name = "Migrate To Nested Field";

        const string Instructions =
            "Copies the fields of every asset of a ScriptableObject type into one of its nested serialized fields, " +
            "matching fields by name. Use it when a ScriptableObject's fields move into a nested object, such as " +
            "the serialized version of a SerializedSource drawn with [Flatten].\n\n" +
            "1. Add the nested field beside the old fields, keeping the old ones.\n" +
            "2. Select the script and the nested field to copy into.\n" +
            "3. Check the fields and assets listed below, then Migrate (one undo step).\n" +
            "4. Check the migrated assets, then remove the old fields.";

        [MenuItem("Strawhenge/Common/" + Name)]
        public static void ShowEditorWindow()
        {
            var wizard = DisplayWizard<NestedFieldMigrationWizard>(Name, "Migrate");

            if (Selection.activeObject is MonoScript script)
                wizard._script = script;

            wizard.Refresh();
        }

        [Tooltip("The ScriptableObject script whose assets to migrate.")]
        [SerializeField] MonoScript _script;

        int _nestedFieldIndex;
        IReadOnlyList<FieldInfo> _nestedFields = Array.Empty<FieldInfo>();
        IReadOnlyList<ScriptableObject> _assets = Array.Empty<ScriptableObject>();

        // Null until a script and nested field with fields to copy are chosen.
        NestedFieldMigrationPlan _plan;

        protected override bool DrawWizardGUI()
        {
            EditorGUILayout.HelpBox(Instructions, MessageType.Info);
            EditorGUILayout.Space();

            var changed = base.DrawWizardGUI();

            if (_nestedFields.Count == 0)
                return changed;

            var names = _nestedFields.Select(field => ObjectNames.NicifyVariableName(field.Name)).ToArray();
            var index = EditorGUILayout.Popup("Nested Field", _nestedFieldIndex, names);

            if (index != _nestedFieldIndex)
            {
                _nestedFieldIndex = index;
                changed = true;
            }

            DrawPlan();
            return changed;
        }

        void OnWizardUpdate() => Refresh();

        void OnWizardCreate()
        {
            var nestedField = _nestedFields[_nestedFieldIndex];

            NestedFieldMigration.MigrateAssets(_assets, nestedField);

            EditorUtility.DisplayDialog(
                Name,
                $"Copied {_plan.CopiedFields.Count} field(s) into '{nestedField.Name}' on {_assets.Count} asset(s). " +
                "Check them, then remove the old fields.",
                "OK");
        }

        void DrawPlan()
        {
            if (_plan == null)
                return;

            EditorGUILayout.Space();
            DrawFieldNames($"Fields copied ({_plan.CopiedFields.Count})", _plan.CopiedFields);

            if (_plan.UnmatchedFields.Count > 0)
                DrawFieldNames(
                    $"Left as they are, with no field of the same name ({_plan.UnmatchedFields.Count})",
                    _plan.UnmatchedFields);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField($"Assets to migrate ({_assets.Count})", EditorStyles.boldLabel);

            foreach (var asset in _assets)
            {
                if (GUILayout.Button(AssetLabel(asset), EditorStyles.label))
                    EditorGUIUtility.PingObject(asset);
            }
        }

        static void DrawFieldNames(string heading, IReadOnlyList<string> fieldNames)
        {
            EditorGUILayout.LabelField(heading, EditorStyles.boldLabel);
            EditorGUILayout.LabelField(
                string.Join(", ", fieldNames.Select(ObjectNames.NicifyVariableName)),
                EditorStyles.wordWrappedLabel);
        }

        // Sub-assets share their main asset's path, so they're named too.
        static string AssetLabel(ScriptableObject asset)
        {
            var path = AssetDatabase.GetAssetPath(asset);

            return AssetDatabase.IsMainAsset(asset)
                ? path
                : $"{path} ({asset.name})";
        }

        void Refresh()
        {
            isValid = false;
            errorString = string.Empty;
            helpString = string.Empty;
            _nestedFields = Array.Empty<FieldInfo>();
            _assets = Array.Empty<ScriptableObject>();
            _plan = null;

            if (_script == null)
                return;

            var type = _script.GetClass();
            if (type == null || !typeof(ScriptableObject).IsAssignableFrom(type))
            {
                errorString = $"'{_script.name}' isn't a ScriptableObject.";
                return;
            }

            _nestedFields = NestedFieldMigration.GetNestedFields(type);
            if (_nestedFields.Count == 0)
            {
                errorString = $"{type.Name} has no serialized field of a serializable class to migrate into.";
                return;
            }

            _nestedFieldIndex = Mathf.Clamp(_nestedFieldIndex, 0, _nestedFields.Count - 1);
            var nestedField = _nestedFields[_nestedFieldIndex];
            var plan = NestedFieldMigration.Plan(type, nestedField);

            if (plan.CopiedFields.Count == 0)
            {
                errorString = $"None of '{nestedField.Name}''s fields has a field of the same name on {type.Name}.";
                return;
            }

            _plan = plan;
            _assets = NestedFieldMigration.FindAssets(type);

            if (_assets.Count == 0)
            {
                errorString = $"There are no {type.Name} assets under Assets/.";
                return;
            }

            isValid = true;
        }
    }
}