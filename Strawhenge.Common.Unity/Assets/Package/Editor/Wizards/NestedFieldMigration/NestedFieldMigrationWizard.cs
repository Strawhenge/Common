using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor
{
    // Copies the fields of every asset of a ScriptableObject type into one of its nested serialized objects, by
    // field name (NestedFieldMigration). Opened with a script selected in the Project window, it starts with that.
    public class NestedFieldMigrationWizard : ScriptableWizard
    {
        internal const string Name = "Migrate To Nested Field";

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
        int _copiedFieldCount;

        protected override bool DrawWizardGUI()
        {
            var changed = base.DrawWizardGUI();

            if (_nestedFields.Count == 0)
                return changed;

            var names = _nestedFields.Select(field => ObjectNames.NicifyVariableName(field.Name)).ToArray();
            var index = EditorGUILayout.Popup("Nested Field", _nestedFieldIndex, names);

            if (index == _nestedFieldIndex)
                return changed;

            _nestedFieldIndex = index;
            return true;
        }

        void OnWizardUpdate() => Refresh();

        void OnWizardCreate()
        {
            var nestedField = _nestedFields[_nestedFieldIndex];

            NestedFieldMigration.MigrateAssets(_assets, nestedField);

            EditorUtility.DisplayDialog(
                Name,
                $"Copied {_copiedFieldCount} field(s) into '{nestedField.Name}' on {_assets.Count} asset(s). " +
                "Check them, then remove the old fields.",
                "OK");
        }

        void Refresh()
        {
            isValid = false;
            errorString = string.Empty;
            helpString = string.Empty;
            _nestedFields = Array.Empty<FieldInfo>();
            _assets = Array.Empty<ScriptableObject>();
            _copiedFieldCount = 0;

            if (_script == null)
            {
                helpString = "Select the ScriptableObject script whose assets to migrate.";
                return;
            }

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
            _copiedFieldCount = plan.CopiedFields.Count;

            if (plan.CopiedFields.Count == 0)
            {
                errorString = $"None of '{nestedField.Name}''s fields has a field of the same name on {type.Name}.";
                return;
            }

            _assets = NestedFieldMigration.FindAssets(type);
            helpString = Describe(type, nestedField, plan);

            if (_assets.Count == 0)
            {
                errorString = $"There are no {type.Name} assets under Assets/.";
                return;
            }

            isValid = true;
        }

        string Describe(Type type, FieldInfo nestedField, NestedFieldMigrationPlan plan)
        {
            var description =
                $"{_assets.Count} {type.Name} asset(s). Copies into '{nestedField.Name}': " +
                string.Join(", ", plan.CopiedFields) + ".";

            if (plan.UnmatchedFields.Count > 0)
                description += " Left as they are (no field of the same name): " +
                               string.Join(", ", plan.UnmatchedFields) + ".";

            return description;
        }
    }
}