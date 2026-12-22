using System;

namespace Strawhenge.Common.Ranges
{
    public abstract class Range<T> where T : IComparable<T>
    {
        public static bool IsValidRange(T min, T max) => max.CompareTo(min) >= 0;

        readonly Func<T> _getMin;
        readonly Func<T> _getMax;

        protected Range(T min, T max) : this(() => min, () => max)
        {
        }

        protected Range(Func<T> getMin, Func<T> getMax)
        {
            _getMin = getMin;
            _getMax = getMax;
        }

        public T Min => _getMin();

        public T Max => _getMax();

        public bool IsInRange(T value) =>
            value.CompareTo(Min) >= 0 &&
            value.CompareTo(Max) <= 0;

        public T Clamp(T value)
        {
            if (value.CompareTo(Min) < 0)
                return Min;

            if (value.CompareTo(Max) > 0)
                return Max;

            return value;
        }

        public override string ToString() => $"{GetType().Name} [{_getMin()} - {_getMax()}]";
    }
}