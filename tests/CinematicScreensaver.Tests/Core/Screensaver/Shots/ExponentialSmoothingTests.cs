using System;
using System.Numerics;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class ExponentialSmoothingTests
    {
        [Fact]
        public void Approach_CoversAboutTwoThirdsInOneTimeConstant()
        {
            float value = ExponentialSmoothing.Approach(0f, 100f, timeConstantSeconds: 2f, deltaSeconds: 2f);

            Assert.Equal(100f * (1f - (float)Math.Exp(-1d)), value, precision: 3);
        }

        [Fact]
        public void Approach_DoesNotDependOnTheFrameRate()
        {
            float coarse = ExponentialSmoothing.Approach(0f, 10f, 1f, 1f);
            float fine = 0f;
            for (int i = 0; i < 100; i++)
            {
                fine = ExponentialSmoothing.Approach(fine, 10f, 1f, 0.01f);
            }

            Assert.Equal(coarse, fine, precision: 3);
        }

        [Fact]
        public void Approach_WithoutTimeConstantReachesTheTargetAtOnce()
        {
            Assert.Equal(7f, ExponentialSmoothing.Approach(0f, 7f, 0f, 0.01f));
        }

        [Fact]
        public void Approach_WithoutElapsedTimeStaysPut()
        {
            Assert.Equal(3f, ExponentialSmoothing.Approach(3f, 7f, 0f, 0f));
        }

        [Fact]
        public void Approach_MovesVectors()
        {
            Vector3 value = ExponentialSmoothing.Approach(Vector3.Zero, new Vector3(10f, 0f, -10f), 0f, 1f);

            Assert.Equal(new Vector3(10f, 0f, -10f), value);
        }

        [Theory]
        [InlineData(350f, 10f, 20f)]
        [InlineData(10f, 350f, -20f)]
        [InlineData(0f, 180f, -180f)]
        [InlineData(90f, -90f, -180f)]
        [InlineData(720f, 45f, 45f)]
        public void HeadingDifference_TakesTheShorterWayRound(float from, float to, float expected)
        {
            Assert.Equal(expected, ExponentialSmoothing.HeadingDifference(from, to), precision: 3);
        }

        [Fact]
        public void ApproachHeading_TurnsAcrossNorth()
        {
            float heading = ExponentialSmoothing.ApproachHeading(350f, 10f, 0f, 1f);

            Assert.Equal(10f, heading, precision: 3);
        }

        [Fact]
        public void ApproachHeading_TurnsHalfwayTheShorterWay()
        {
            float timeConstant = 1f / (float)Math.Log(2d);

            float heading = ExponentialSmoothing.ApproachHeading(350f, 30f, timeConstant, 1f);

            Assert.Equal(10f, heading, precision: 3);
        }

        [Theory]
        [InlineData(-90f, 270f)]
        [InlineData(360f, 0f)]
        [InlineData(725f, 5f)]
        public void NormalizeHeading_StaysWithinOneTurn(float degrees, float expected)
        {
            Assert.Equal(expected, ExponentialSmoothing.NormalizeHeading(degrees), precision: 3);
        }
    }
}
