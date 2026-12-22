using Strawhenge.Common.Unity.Serialization;
using UnityEngine;

namespace Development.Serialization
{
    public class SerializedListContainerScript : MonoBehaviour
    {
        [SerializeField] SerializedList<SampleScript> _samples;
        [SerializeField] SerializedList<Collider> _colliders;
    }
}