using Strawhenge.Common.Unity.Serialization;
using UnityEngine;

[CreateAssetMenu(menuName = "Samples/Flattened Data")]
public class FlattenedDataScriptableObject : ScriptableObject, IData
{
    [SerializeField, Flatten] SerializedData _data;

    public int Id => _data.Id;

    public string Name => _data.Name;

    public bool IsValid => _data.IsValid;

    public SerializedFloatRange Range => _data.Range;

    public Vector3? Destination => _data.Destination;
}