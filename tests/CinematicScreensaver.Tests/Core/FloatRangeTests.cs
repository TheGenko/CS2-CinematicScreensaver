using System;
using CinematicScreensaver.Core;
using Xunit;

namespace CinematicScreensaver.Tests.Core
{
    public class FloatRangeTests
    {
        [Fact]
        public void Constructor_RejectsMaximumBelowMinimum()
        {
            Assert.Throws<ArgumentException>(() => new FloatRange(1f, 0.5f));
        }

        [Theory]
        [InlineData(float.NaN, 1f)]
        [InlineData(0f, float.PositiveInfinity)]
        public void Constructor_RejectsNonFiniteBounds(float min, float max)
        {
            Assert.Throws<ArgumentException>(() => new FloatRange(min, max));
        }

        [Theory]
        [InlineData(-2f, -1f)]
        [InlineData(0.25f, 0.25f)]
        [InlineData(3f, 1f)]
        [InlineData(float.NaN, -1f)]
        public void Clamp_LimitsValueToRange(float input, float expected)
        {
            var range = new FloatRange(-1f, 1f);

            Assert.Equal(expected, range.Clamp(input));
        }

        [Theory]
        [InlineData(-1f, true)]
        [InlineData(1f, true)]
        [InlineData(1.01f, false)]
        [InlineData(float.NaN, false)]
        public void Contains_IsInclusiveOnBothEnds(float value, bool expected)
        {
            Assert.Equal(expected, new FloatRange(-1f, 1f).Contains(value));
        }

        [Theory]
        [InlineData(2f, 5f)]
        [InlineData(5f, 2f)]
        public void Spanning_OrdersItsEnds(float first, float second)
        {
            Assert.Equal(new FloatRange(2f, 5f), FloatRange.Spanning(first, second));
        }

        [Theory]
        [InlineData(3f, 3f, 5f)]
        [InlineData(7f, 7f, 7f)]
        public void WithMin_PushesTheMaximumAlong(float min, float expectedMin, float expectedMax)
        {
            Assert.Equal(new FloatRange(expectedMin, expectedMax), new FloatRange(2f, 5f).WithMin(min));
        }

        [Theory]
        [InlineData(4f, 2f, 4f)]
        [InlineData(1f, 1f, 1f)]
        public void WithMax_PushesTheMinimumAlong(float max, float expectedMin, float expectedMax)
        {
            Assert.Equal(new FloatRange(expectedMin, expectedMax), new FloatRange(2f, 5f).WithMax(max));
        }
    }
}
