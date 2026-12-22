using System;
using Strawhenge.Common.Ranges;
using UnityEngine;

namespace Strawhenge.Common.Unity.Serialization.SerializedFloatRange
{
    // An inclusive min-max range, serialized in place. A struct, so reading or checking it never allocates.
    // A range with max less than min contains nothing (the inspector warns about it).
    [Serializable]
    public partial struct SerializedFloatRange
    {
        [SerializeField] float _min;
        [SerializeField] float _max;

        public SerializedFloatRange(float min, float max)
        {
            _min = min;
            _max = max;
        }

        public float Min => _min;

        public float Max => _max;

        public bool IsInRange(float value) => value >= _min && value <= _max;

        public FloatRange Value => new(RetrieveMin, RetrieveMax);

        float RetrieveMin() => _min;

        float RetrieveMax() => _max;

        public override string ToString() => $"{nameof(SerializedFloatRange)} [{_min} - {_max}]";
    }
}