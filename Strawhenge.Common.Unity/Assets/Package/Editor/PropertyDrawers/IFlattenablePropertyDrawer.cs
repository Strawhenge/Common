using System;
using UnityEditor;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.PropertyDrawers
{
    // Implement on a type's PropertyDrawer for [Flatten] to use it. Unity only uses one drawer for a field, and picks
    // the attribute's over the type's, so without this [Flatten] draws the type's children as if it had no drawer.
    // Needs a parameterless constructor, and can't use the drawer's fieldInfo or attribute, as Unity doesn't create it.
    public interface IFlattenablePropertyDrawer
    {
        Type FieldType { get; }

        float GetFlattenedHeight(SerializedProperty property);

        // Draws the property's contents, with no label or foldout for the property itself.
        void DrawFlattened(Rect position, SerializedProperty property);
    }
}