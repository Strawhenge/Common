using System;
using Strawhenge.Common.Ranges;
using UnityEngine;

namespace Strawhenge.Common.Unity.Serialization
{
    // A struct, so reading or checking it never allocates. Value builds a FloatRange snapshot, which does,
    // and throws if max is less than min.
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

        public FloatRange Value => new FloatRange(_min, _max);

        // Inclusive. A range with max less than min contains nothing.
        public bool IsInRange(float value) => value >= _min && value <= _max;

        public override string ToString() => $"[{_min}, {_max}]";
    }
}