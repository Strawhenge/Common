namespace Strawhenge.Common.Unity.Serialization
{
    public partial struct SerializedFloatRange
    {
        internal static string MinPropertyName => nameof(_min);
        
        internal static string MaxPropertyName => nameof(_max);
    }
}