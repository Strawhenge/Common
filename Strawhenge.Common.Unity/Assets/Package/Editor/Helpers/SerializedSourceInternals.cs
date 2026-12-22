using Strawhenge.Common.Unity.Serialization.SerializedSource;
using UnityEngine;

namespace Strawhenge.Common.Unity.Editor.Helpers
{
    public static class SerializedSourceInternals
    {
        public static string SerializedFieldName =>
            SerializedSource<Object, Object, ScriptableObject>.SerializedFieldName;

        public static string ScriptableObjectFieldName =>
            SerializedSource<Object, Object, ScriptableObject>.ScriptableObjectFieldName;

        public static string TypeFieldName =>
            SerializedSource<Object, Object, ScriptableObject>.TypeFieldName;

        public static int NoneTypeValue => (int)SerializedSourceType.None;

        public static int SerializedTypeValue => (int)SerializedSourceType.Serialized;

        public static int ScriptableObjectTypeValue => (int)SerializedSourceType.ScriptableObject;
    }
}