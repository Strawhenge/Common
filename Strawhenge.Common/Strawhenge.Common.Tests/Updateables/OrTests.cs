using System.Collections.Generic;
using Strawhenge.Common.Updateables.Bool;
using Xunit;

namespace Strawhenge.Common.Tests.Updateables
{
    public class OrTests
    {
        [Theory]
        [InlineData(false, false, false)]
        [InlineData(true, false, true)]
        [InlineData(false, true, true)]
        [InlineData(true, true, true)]
        public void Current_should_be_correct_before_any_changes(bool first, bool second, bool expected)
        {
            var or = new UpdateableStub<bool>(first).Or(new UpdateableStub<bool>(second));

            Assert.Equal(expected, or.Current);
        }

        [Fact]
        public void Should_raise_changed_when_last_true_value_becomes_false()
        {
            var first = new UpdateableStub<bool>(true);
            var or = first.Or(new UpdateableStub<bool>(false));

            var changes = new List<bool>();
            or.Changed += changes.Add;

            first.Set(false);

            Assert.False(or.Current);
            Assert.Equal(new[] { false }, changes);
        }

        [Fact]
        public void Should_not_raise_changed_when_another_value_is_still_true()
        {
            var first = new UpdateableStub<bool>(true);
            var or = first.Or(new UpdateableStub<bool>(true));

            var changes = new List<bool>();
            or.Changed += changes.Add;

            first.Set(false);

            Assert.True(or.Current);
            Assert.Empty(changes);
        }
    }
}
