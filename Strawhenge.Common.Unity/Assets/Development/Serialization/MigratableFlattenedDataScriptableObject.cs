using Strawhenge.Common.Unity.Serialization;
using UnityEngine;

namespace Development.Serialization
{
    [CreateAssetMenu(menuName = "Samples/Migratable Flattened Data")]
    public class MigratableFlattenedDataScriptableObject : ScriptableObject
    {
        [Header("New Data (flattened)")]
        [SerializeField, Flatten] SerializedData _data;

        [Header("Old Data")]
        [SerializeField] int _id;

        [SerializeField] string _name;
        [SerializeField] bool _isValid;
        [SerializeField] SerializedFloatRange _range;
        [SerializeField] ValueToggle<Vector3> _destination;
    }
}