using Strawhenge.Common.Unity.Serialization.SerializedFloatRange;
using UnityEngine;

namespace Development.Serialization
{
    public interface IData
    {
        int Id { get; }

        string Name { get; }

        bool IsValid { get; }

        SerializedFloatRange Range { get; }

        Vector3? Destination { get; }
    }
}