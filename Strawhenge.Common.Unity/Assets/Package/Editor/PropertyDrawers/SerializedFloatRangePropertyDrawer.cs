using Strawhenge.Common.Unity.Serialization.SerializedFloatRange;
using UnityEditor;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.PropertyDrawers
{
    // Draws a SerializedFloatRange as Min and Max side by side on one line, with a warning underneath if max < min.
    // It never changes the values itself, so viewing an asset doesn't edit it.
    [CustomPropertyDrawer(typeof(SerializedFloatRange))]
    public class SerializedFloatRangePropertyDrawer : PropertyDrawer
    {
        const float Spacing = 4f;
        const float FieldLabelWidth = 28f;

        static readonly string MinPropertyName = SerializedFloatRange.MinPropertyName;

        static readonly string MaxPropertyName = SerializedFloatRange.MaxPropertyName;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var lineHeight = EditorGUIUtility.singleLineHeight;

            return IsInvalid(property)
                ? lineHeight + EditorGUIUtility.standardVerticalSpacing + lineHeight * 2
                : lineHeight;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var min = property.FindPropertyRelative(MinPropertyName);
            var max = property.FindPropertyRelative(MaxPropertyName);

            EditorGUI.BeginProperty(position, label, property);

            var line = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            var fields = EditorGUI.PrefixLabel(line, label);

            var indentLevel = EditorGUI.indentLevel;
            var labelWidth = EditorGUIUtility.labelWidth;
            EditorGUI.indentLevel = 0;
            EditorGUIUtility.labelWidth = FieldLabelWidth;

            var halfWidth = (fields.width - Spacing) / 2f;
            EditorGUI.PropertyField(new Rect(fields.x, fields.y, halfWidth, fields.height), min, new GUIContent("Min"));
            EditorGUI.PropertyField(
                new Rect(fields.x + halfWidth + Spacing, fields.y, halfWidth, fields.height),
                max,
                new GUIContent("Max"));

            EditorGUIUtility.labelWidth = labelWidth;
            EditorGUI.indentLevel = indentLevel;

            if (IsInvalid(property))
            {
                var warning = new Rect(
                    fields.x,
                    line.yMax + EditorGUIUtility.standardVerticalSpacing,
                    position.xMax - fields.x,
                    EditorGUIUtility.singleLineHeight * 2);

                EditorGUI.HelpBox(warning, "Max is less than Min, so this range contains nothing.", MessageType.Warning);
            }

            EditorGUI.EndProperty();
        }

        static bool IsInvalid(SerializedProperty property) =>
            property.FindPropertyRelative(MaxPropertyName).floatValue <
            property.FindPropertyRelative(MinPropertyName).floatValue;
    }
}