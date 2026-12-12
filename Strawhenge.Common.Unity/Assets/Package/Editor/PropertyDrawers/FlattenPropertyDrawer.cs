using Strawhenge.Common.Unity.Editor.Helpers;
using Strawhenge.Common.Unity.Serialization;
using UnityEditor;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor
{
    // Draws a [Flatten] field's children in its place, each as it would be drawn on its own (headers, tooltips and
    // custom drawers included), with no label or foldout for the field itself.
    [CustomPropertyDrawer(typeof(FlattenAttribute))]
    public class FlattenPropertyDrawer : PropertyDrawer
    {
        const string NotSupportedMessage = "[Flatten] only works on a field of a serializable class or struct.";

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (!CanFlatten(property))
                return EditorGUIUtility.singleLineHeight * 2;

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

            foreach (var child in property.GetVisibleChildren())
            {
                position.height = EditorGUI.GetPropertyHeight(child, includeChildren: true);
                EditorGUI.PropertyField(position, child, includeChildren: true);
                position.y += position.height + EditorGUIUtility.standardVerticalSpacing;
            }
        }

        // Arrays are Generic too, but aren't a class or struct to flatten.
        static bool CanFlatten(SerializedProperty property) =>
            property.propertyType == SerializedPropertyType.Generic && !property.isArray;
    }
}