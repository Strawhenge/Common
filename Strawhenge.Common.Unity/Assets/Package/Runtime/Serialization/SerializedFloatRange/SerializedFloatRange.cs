using System;
using Strawhenge.Common.Ranges;
using UnityEngine;

namespace Strawhenge.Common.Unity.Serialization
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

        [Obsolete("Throws when max is less than min. Use " + nameof(TryGetFloatRange) + ", or " +
                  nameof(Min) + ", " + nameof(Max) + " and " + nameof(IsInRange) + ", which don't allocate.")]
        public FloatRange Value => new FloatRange(_min, _max);

        public bool IsInRange(float value) => value >= _min && value <= _max;

        // A FloatRange snapshot of the current values (allocates). False when max is less than min,
        // which FloatRange doesn't allow.
        public bool TryGetFloatRange(out FloatRange range)
        {
            if (!FloatRange.IsValidRange(_min, _max))
            {
                range = null;
                return false;
            }

            range = new FloatRange(_min, _max);
            return true;
        }

        public override string ToString() => $"[{_min}, {_max}]";
    }
}