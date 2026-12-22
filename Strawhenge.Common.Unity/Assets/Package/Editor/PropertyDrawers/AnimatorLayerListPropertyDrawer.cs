using System;
using System.Collections.Generic;
using System.Linq;
using Strawhenge.Common.Unity.Serialization.AnimatorLayers;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.PropertyDrawers
{
    // Draws a field for the animator controller, then a checkbox for each of its layers. Selected names the controller
    // doesn't have (it was changed, or the layer was renamed) are kept and listed as missing, until they're unchecked.
    [CustomPropertyDrawer(typeof(AnimatorLayerList))]
    public class AnimatorLayerListPropertyDrawer : PropertyDrawer, IFlattenablePropertyDrawer
    {
        const string LayersLabel = "Layers";
        const string MissingFormat = "{0} (missing)";
        const string NoControllerMessage = "No animator controller selected";
        const string MixedValuesMessage = "Can't edit different values together";

        static float RowHeight => EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

        public Type FieldType => typeof(AnimatorLayerList);

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) =>
            property.isExpanded
                ? RowHeight + GetFlattenedHeight(property)
                : EditorGUIUtility.singleLineHeight;

        public float GetFlattenedHeight(SerializedProperty property)
        {
            // The controller and the layers label, then the message and the layers, if any.
            var rows = 2;

            if (GetMessage(property) != null)
                rows++;

            if (!HasMixedValues(property))
                rows += GetControllerLayerNames(property).Length + GetMissingLayerNames(property).Length;

            return rows * RowHeight - EditorGUIUtility.standardVerticalSpacing;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            position.height = EditorGUIUtility.singleLineHeight;

            label = EditorGUI.BeginProperty(position, label, property);
            property.isExpanded = EditorGUI.Foldout(position, property.isExpanded, label, toggleOnLabelClick: true);
            EditorGUI.EndProperty();

            if (!property.isExpanded)
                return;

            using (new EditorGUI.IndentLevelScope())
            {
                position.y += RowHeight;
                DrawFlattened(position, property);
            }
        }

        public void DrawFlattened(Rect position, SerializedProperty property)
        {
            position.height = EditorGUIUtility.singleLineHeight;
            EditorGUI.PropertyField(position, GetControllerProperty(property));

            position.y += RowHeight;
            DrawLayers(position, property);
        }

        static void DrawLayers(Rect position, SerializedProperty property)
        {
            var label = EditorGUI.BeginProperty(position, new GUIContent(LayersLabel), GetLayerNamesProperty(property));
            EditorGUI.LabelField(position, label);
            EditorGUI.EndProperty();

            using (new EditorGUI.IndentLevelScope())
            {
                var message = GetMessage(property);
                if (message != null)
                {
                    position.y += RowHeight;

                    using (new EditorGUI.DisabledScope(true))
                        EditorGUI.LabelField(position, message);
                }

                if (HasMixedValues(property))
                    return;

                var controllerLayers = GetControllerLayerNames(property);
                var missingLayers = GetMissingLayerNames(property);
                var selectedLayers = new HashSet<string>(GetSelectedLayerNames(property));

                EditorGUI.BeginChangeCheck();

                foreach (var layer in controllerLayers)
                    DrawLayer(layer, layer);

                foreach (var layer in missingLayers)
                    DrawLayer(layer, string.Format(MissingFormat, layer));

                // Saved in the controller's order, whatever order they were checked in.
                if (EditorGUI.EndChangeCheck())
                    SetSelectedLayerNames(
                        property,
                        controllerLayers.Concat(missingLayers).Where(selectedLayers.Contains).ToArray());

                void DrawLayer(string layer, string text)
                {
                    position.y += RowHeight;

                    if (EditorGUI.ToggleLeft(position, text, selectedLayers.Contains(layer)))
                        selectedLayers.Add(layer);
                    else
                        selectedLayers.Remove(layer);
                }
            }
        }

        static string GetMessage(SerializedProperty property)
        {
            if (HasMixedValues(property))
                return MixedValuesMessage;

            return GetControllerProperty(property).objectReferenceValue == null
                ? NoControllerMessage
                : null;
        }

        static bool HasMixedValues(SerializedProperty property) =>
            GetControllerProperty(property).hasMultipleDifferentValues ||
            GetLayerNamesProperty(property).hasMultipleDifferentValues;

        static string[] GetControllerLayerNames(SerializedProperty property)
        {
            var controller = GetControllerProperty(property).objectReferenceValue;

            // An override controller has the layers of the controller it overrides.
            while (controller is AnimatorOverrideController overrideController)
                controller = overrideController.runtimeAnimatorController;

            return controller is AnimatorController animatorController
                ? animatorController.layers.Select(layer => layer.name).ToArray()
                : Array.Empty<string>();
        }

        static string[] GetMissingLayerNames(SerializedProperty property) =>
            GetSelectedLayerNames(property).Except(GetControllerLayerNames(property)).ToArray();

        static string[] GetSelectedLayerNames(SerializedProperty property)
        {
            var layerNamesProperty = GetLayerNamesProperty(property);
            var layerNames = new string[layerNamesProperty.arraySize];

            for (var i = 0; i < layerNames.Length; i++)
                layerNames[i] = layerNamesProperty.GetArrayElementAtIndex(i).stringValue;

            return layerNames;
        }

        static void SetSelectedLayerNames(SerializedProperty property, string[] layerNames)
        {
            var layerNamesProperty = GetLayerNamesProperty(property);
            layerNamesProperty.arraySize = layerNames.Length;

            for (var i = 0; i < layerNames.Length; i++)
                layerNamesProperty.GetArrayElementAtIndex(i).stringValue = layerNames[i];
        }

        static SerializedProperty GetControllerProperty(SerializedProperty property) =>
            property.FindPropertyRelative(AnimatorLayerList.AnimatorControllerFieldName);

        static SerializedProperty GetLayerNamesProperty(SerializedProperty property) =>
            property.FindPropertyRelative(AnimatorLayerList.LayerNamesFieldName);
    }
}