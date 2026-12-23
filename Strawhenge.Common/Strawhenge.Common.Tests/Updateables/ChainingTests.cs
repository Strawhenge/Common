using System.Collections.Generic;
using Strawhenge.Common.Updateables.Bool;
using Xunit;

namespace Strawhenge.Common.Tests.Updateables
{
    public class ChainingTests
    {
        [Theory]
        [InlineData(false, false, false, false)]
        [InlineData(false, false, true, true)]
        [InlineData(true, false, false, true)]
        [InlineData(true, true, true, true)]
        public void Or_should_be_correct_before_any_changes(bool first, bool second, bool third, bool expected)
        {
            var or = new UpdateableStub<bool>(first)
                .Or(new UpdateableStub<bool>(second))
                .Or(new UpdateableStub<bool>(third));

            Assert.Equal(expected, or.Current);
        }

        [Theory]
        [InlineData(true, true, true, true)]
        [InlineData(true, true, false, false)]
        [InlineData(false, true, true, false)]
        [InlineData(false, false, false, false)]
        public void And_should_be_correct_before_any_changes(bool first, bool second, bool third, bool expected)
        {
            var and = new UpdateableStub<bool>(first)
                .And(new UpdateableStub<bool>(second))
                .And(new UpdateableStub<bool>(third));

            Assert.Equal(expected, and.Current);
        }

        [Fact]
        public void Or_should_raise_changed_once_when_added_values_change_it()
        {
            var or = new UpdateableStub<bool>(false).Or(new UpdateableStub<bool>(false));

            var changes = new List<bool>();
            or.Changed += changes.Add;

            or.Or(new UpdateableStub<bool>(true), new UpdateableStub<bool>(true));

            Assert.Equal(new[] { true }, changes);
        }

        [Fact]
        public void And_should_raise_changed_once_when_added_values_change_it()
        {
            var and = new UpdateableStub<bool>(true).And(new UpdateableStub<bool>(true));

            var changes = new List<bool>();
            and.Changed += changes.Add;

            and.And(new UpdateableStub<bool>(false), new UpdateableStub<bool>(false));

            Assert.Equal(new[] { false }, changes);
        }

        [Fact]
        public void Should_not_raise_changed_when_added_values_do_not_change_it()
        {
            var or = new UpdateableStub<bool>(true).Or(new UpdateableStub<bool>(true));
            var and = new UpdateableStub<bool>(true).And(new UpdateableStub<bool>(true));

            var changes = new List<bool>();
            or.Changed += changes.Add;
            and.Changed += changes.Add;

            or.Or(new UpdateableStub<bool>(false));
            and.And(new UpdateableStub<bool>(true));

            Assert.Empty(changes);
        }

        [Fact]
        public void Should_update_when_an_added_value_changes()
        {
            var third = new UpdateableStub<bool>(false);
            var or = new UpdateableStub<bool>(false).Or(new UpdateableStub<bool>(false)).Or(third);
            var and = new UpdateableStub<bool>(true).And(new UpdateableStub<bool>(true)).And(third);

            third.Set(true);

            Assert.True(or.Current);
            Assert.True(and.Current);
        }
    }
}
