using System;
using CinematicScreensaver.Core.Screensaver;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver
{
    public class FadeCurveTests
    {
        [Theory]
        [InlineData(0f, 0f)]
        [InlineData(1f, 1f)]
        [InlineData(-0.5f, 0f)]
        [InlineData(2f, 1f)]
        public void Ends_AreTheImageAndBlack(float fadeLevel, float expected)
        {
            Assert.Equal(expected, FadeCurve.ToLightReduction(fadeLevel), precision: 6);
        }

        [Fact]
        public void HalfwayFade_KeepsThePerceivedHalfOfTheBrightness()
        {
            // Half the perceived brightness corresponds to about a fifth of the light.
            float expected = (float)(1d - Math.Pow(0.5d, FadeCurve.DisplayGamma));

            Assert.Equal(expected, FadeCurve.ToLightReduction(0.5f), precision: 5);
            Assert.InRange(FadeCurve.ToLightReduction(0.5f), 0.75f, 0.8f);
        }

        [Fact]
        public void Reduction_GrowsWithTheFadeLevel()
        {
            float previous = -1f;
            for (int step = 0; step <= 10; step++)
            {
                float reduction = FadeCurve.ToLightReduction(step / 10f);
                Assert.True(reduction > previous);
                previous = reduction;
            }
        }
    }
}
