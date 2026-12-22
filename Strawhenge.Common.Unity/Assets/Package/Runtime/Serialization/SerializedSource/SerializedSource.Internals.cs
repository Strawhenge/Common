namespace Strawhenge.Common.Unity.Serialization.SerializedSource
{
    public partial class SerializedSource<T, TSerialized, TScriptableObject>
    {
        internal static string SerializedFieldName => nameof(_serialized);

        internal static string ScriptableObjectFieldName => nameof(_scriptableObject);

        internal static string TypeFieldName => nameof(_type);

        internal TSerialized Serialized
        {
            set => _serialized = value;
        }

        internal TScriptableObject ScriptableObject
        {
            set => _scriptableObject = value;
        }

        internal SerializedSourceType Type
        {
            set => _type = value;
        }
    }
}