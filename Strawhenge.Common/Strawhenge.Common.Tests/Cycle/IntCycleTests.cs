using System;
using System.Collections.Generic;
using System.Linq;
using Strawhenge.Common.Collections;
using Xunit;

namespace Strawhenge.Common.Tests.CycleTests
{
    public class IntCycleTests : BaseCycleTests<int>
    {
        static readonly BaseCycleTestCase<int>[] TestCases = {
            new Single_item_without_moving<int>(0),
            new Single_item_after_next<int>(0),
            new Single_item_after_previous<int>(0),
            new Three_items_after_next<int>(0, 10, int.MaxValue),
            new Three_items_after_next_twice<int>(0, 10, int.MaxValue),
            new Three_items_after_previous<int>(0, 10, int.MaxValue),
            new Three_items_after_previous_twice<int>(0, 10, int.MaxValue),
        };

        public static readonly IEnumerable<object[]> Current_TestData = TestCases.Select(x => x.CreateTestForCurrent());
        public static readonly IEnumerable<object[]> Next_TestData = TestCases.Select(x => x.CreateTestForNext());
        public static readonly IEnumerable<object[]> Previous_TestData = TestCases.Select(x => x.CreateTestForPrevious());

        [Theory]
        [MemberData(nameof(Current_TestData))]
        public override void Current(Cycle<int> cycle, Action<Cycle<int>> performSequence, int expected) => base.Current(cycle, performSequence, expected);

        [Theory]
        [MemberData(nameof(Next_TestData))]
        public override void Next(Cycle<int> cycle, Action<Cycle<int>> performSequence, int expected) => base.Next(cycle, performSequence, expected);

        [Theory]
        [MemberData(nameof(Previous_TestData))]
        public override void Previous(Cycle<int> cycle, Action<Cycle<int>> performTest, int expected) => base.Previous(cycle, performTest, expected);
    }
}