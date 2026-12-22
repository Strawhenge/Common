using Strawhenge.Common.Collections;

namespace Strawhenge.Common.Tests.Cycle.TestCases
{
    public class Single_item_after_next<T> : BaseCycleTestCase<T>
    {
        readonly T _one;

        public Single_item_after_next(T one)
        {
            _one = one;
        }

        public override T ExpectedCurrent => _one;

        public override T ExpectedNext => _one;

        public override T ExpectedPrevious => _one;

        public override Cycle<T> CreateSut() => new Cycle<T>(_one);

        public override void PerformTest(Cycle<T> cycle)
        {
            cycle.Next();
        }
    }
}
