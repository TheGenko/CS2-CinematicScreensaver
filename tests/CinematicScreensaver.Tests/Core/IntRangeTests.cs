using System;
using CinematicScreensaver.Core;
using Xunit;

namespace CinematicScreensaver.Tests.Core
{
    public class IntRangeTests
    {
        [Fact]
        public void Constructor_RejectsMaximumBelowMinimum()
        {
            Assert.Throws<ArgumentException>(() => new IntRange(5, 4));
        }

        [Fact]
        public void Constructor_AcceptsSingleValueRange()
        {
            var range = new IntRange(3, 3);

            Assert.Equal(3, range.Min);
            Assert.Equal(3, range.Max);
        }

        [Theory]
        [InlineData(-10, 0)]
        [InlineData(0, 0)]
        [InlineData(7, 7)]
        [InlineData(10, 10)]
        [InlineData(99, 10)]
        public void Clamp_LimitsValueToRange(int input, int expected)
        {
            var range = new IntRange(0, 10);

            Assert.Equal(expected, range.Clamp(input));
        }

        [Theory]
        [InlineData(-1, false)]
        [InlineData(0, true)]
        [InlineData(10, true)]
        [InlineData(11, false)]
        public void Contains_IsInclusiveOnBothEnds(int value, bool expected)
        {
            var range = new IntRange(0, 10);

            Assert.Equal(expected, range.Contains(value));
        }

        [Fact]
        public void Equality_ComparesBounds()
        {
            Assert.Equal(new IntRange(1, 2), new IntRange(1, 2));
            Assert.NotEqual(new IntRange(1, 2), new IntRange(1, 3));
        }
    }
}
