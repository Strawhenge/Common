using System;
using System.Collections.Generic;
using System.Linq;
using Strawhenge.Common.Collections;
using Strawhenge.Common.Tests.Cycle.TestCases;
using Xunit;

namespace Strawhenge.Common.Tests.Cycle
{
    public class ObjectCycleTests : BaseCycleTests<object>
    {
        static readonly object One = new object();
        static readonly object Two = "Two";
        static readonly object Three = new List<string>();

        static readonly BaseCycleTestCase<object>[] TestCases =
        {
            new Single_item_without_moving<object>(One),
            new Single_item_after_next<object>(One),
            new Single_item_after_previous<object>(One),
            new Three_items_after_next<object>(One, Two, Three),
            new Three_items_after_next_twice<object>(One, Two, Three),
            new Three_items_after_previous<object>(One, Two, Three),
            new Three_items_after_previous_twice<object>(One, Two, Three),
        };

        public static readonly IEnumerable<object[]> CurrentTestData = TestCases
            .Select(x => x.CreateTestForCurrent());

        [Theory]
        [MemberData(nameof(CurrentTestData))]
        public override void Current(Cycle<object> cycle, Action<Cycle<object>> performSequence, object expected) =>
            base.Current(cycle, performSequence, expected);

        public static readonly IEnumerable<object[]> NextTestData = TestCases
            .Select(x => x.CreateTestForNext());

        [Theory]
        [MemberData(nameof(NextTestData))]
        public override void Next(Cycle<object> cycle, Action<Cycle<object>> performSequence, object expected) =>
            base.Next(cycle, performSequence, expected);

        public static readonly IEnumerable<object[]> PreviousTestData = TestCases
            .Select(x => x.CreateTestForPrevious());

        [Theory]
        [MemberData(nameof(PreviousTestData))]
        public override void Previous(Cycle<object> cycle, Action<Cycle<object>> performTest, object expected) =>
            base.Previous(cycle, performTest, expected);
    }
}