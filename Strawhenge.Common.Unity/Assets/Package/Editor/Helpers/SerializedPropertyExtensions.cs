using System.Collections.Generic;
using UnityEditor;

namespace Strawhenge.Common.Unity.Editor.Helpers
{
    public static class SerializedPropertyExtensions
    {
        // The property's visible direct children, not their children, in order. Each is a copy, so it can be kept.
        public static IEnumerable<SerializedProperty> GetVisibleChildren(this SerializedProperty property)
        {
            var child = property.Copy();
            var end = property.GetEndProperty();

            if (!child.NextVisible(enterChildren: true))
                yield break;

            while (!SerializedProperty.EqualContents(child, end))
            {
                yield return child.Copy();

                if (!child.NextVisible(enterChildren: false))
                    yield break;
            }
        }
    }
}