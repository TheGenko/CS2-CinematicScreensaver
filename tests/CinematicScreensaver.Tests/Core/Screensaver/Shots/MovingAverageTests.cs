using System;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class MovingAverageTests
    {
        [Fact]
        public void Apply_KeepsAConstantSeries()
        {
            float[] result = MovingAverage.Apply(new[] { 3f, 3f, 3f, 3f, 3f }, 2);

            Assert.All(result, value => Assert.Equal(3f, value, 5));
        }

        [Fact]
        public void Apply_SpreadsASpikeOverTheWindow()
        {
            float[] result = MovingAverage.Apply(new[] { 0f, 0f, 0f, 9f, 0f, 0f, 0f }, 1);

            Assert.Equal(new[] { 0f, 0f, 3f, 3f, 3f, 0f, 0f }, result);
        }

        [Fact]
        public void Apply_ShrinksTheWindowAtTheEnds()
        {
            float[] result = MovingAverage.Apply(new[] { 0f, 3f, 6f }, 1);

            Assert.Equal(new[] { 1.5f, 3f, 4.5f }, result);
        }

        [Fact]
        public void Apply_WithoutAWindowCopiesTheSeries()
        {
            float[] values = { 1f, 2f, 4f };

            float[] result = MovingAverage.Apply(values, 0);

            Assert.Equal(values, result);
            Assert.NotSame(values, result);
        }

        [Fact]
        public void ApplyTwice_MakesAStepGradual()
        {
            float[] step = { 0f, 0f, 0f, 0f, 1f, 1f, 1f, 1f };

            float[] result = MovingAverage.ApplyTwice(step, 1);

            for (int i = 1; i < result.Length; i++)
            {
                Assert.True(result[i] >= result[i - 1]);
                Assert.True(result[i] - result[i - 1] < 0.5f);
            }
        }

        [Fact]
        public void Apply_RejectsANegativeWindow()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => MovingAverage.Apply(new[] { 1f }, -1));
        }
    }
}
