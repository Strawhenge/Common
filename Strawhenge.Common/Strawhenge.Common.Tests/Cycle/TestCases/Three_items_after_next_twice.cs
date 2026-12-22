using Strawhenge.Common.Collections;

namespace Strawhenge.Common.Tests.Cycle.TestCases
{
    public class Three_items_after_next_twice<T> : BaseCycleTestCase<T>
    {
        readonly T _one;
        readonly T _two;
        readonly T _three;

        public Three_items_after_next_twice(T one, T two, T three)
        {
            _one = one;
            _two = two;
            _three = three;
        }

        public override T ExpectedCurrent => _three;

        public override T ExpectedNext => _one;

        public override T ExpectedPrevious => _two;

        public override Cycle<T> CreateSut() => new Cycle<T>(_one, _two, _three);

        public override void PerformTest(Cycle<T> cycle)
        {
            cycle.Next();
            cycle.Next();
        }
    }
}
