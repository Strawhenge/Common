using UnityEngine;

namespace Strawhenge.Common.Unity.Serialization
{
    // Draws a serialized class or struct field's own fields in its place, with no label or foldout, so a
    // ScriptableObject that keeps its data in a nested object (such as the serialized version of a SerializedSource)
    // shows it as if the fields were its own. Their headers and tooltips still show. Use it on a single field: on an
    // array or list, Unity applies it to each element instead.
    public class FlattenAttribute : PropertyAttribute
    {
    }
}