using System.Collections.Generic;

namespace Strawhenge.Common.Unity.Extensions
{
    public static class ListExtensions
    {
        public static void RemoveDestroyed<T>(this IList<T> list) where T : UnityEngine.Object
        {
            for (var i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] == null)
                    list.RemoveAt(i);
            }
        }
    }
}