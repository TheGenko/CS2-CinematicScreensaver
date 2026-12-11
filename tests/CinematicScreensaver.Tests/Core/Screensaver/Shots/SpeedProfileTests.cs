using System;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class SpeedProfileTests
    {
        private const float Spacing = 2f;
        private const float Cruise = 20f;
        private const float MaxTurn = 40f;
        private const float Braking = 4f;
        private const float Acceleration = 2.5f;

        [Fact]
        public void Plan_CruisesOnAStraightCourse()
        {
            SpeedProfile profile = Plan(new float[101]);

            Assert.Equal(Cruise, profile.SpeedAt(100f), 3);
            Assert.Equal(200f / Cruise, profile.TotalSeconds, 3);
            Assert.Equal(100f, profile.DistanceAt(5f), 2);
        }

        [Fact]
        public void Plan_LimitsTheSpeedWhereTheViewTurns()
        {
            float[] turns = new float[301];
            turns[150] = 4f;

            SpeedProfile profile = Plan(turns);

            Assert.Equal(MaxTurn / 4f, profile.SpeedAt(300f), 3);
        }

        [Fact]
        public void Plan_BrakesAheadOfABendAndAcceleratesAfterIt()
        {
            float[] turns = new float[301];
            turns[150] = 4f;

            SpeedProfile profile = Plan(turns);

            for (int i = 1; i <= 300; i++)
            {
                float before = profile.SpeedAt((i - 1) * Spacing);
                float after = profile.SpeedAt(i * Spacing);
                float change = (after * after) - (before * before);
                Assert.InRange(change, (-2f * Braking * Spacing) - 0.01f, (2f * Acceleration * Spacing) + 0.01f);
            }

            Assert.Equal(Cruise, profile.SpeedAt(0f), 3);
            Assert.Equal(Cruise, profile.SpeedAt(600f), 3);
        }

        [Fact]
        public void Plan_NeverStandsStill()
        {
            SpeedProfile profile = Plan(new[] { 1000f, 1000f, 1000f }, cruise: 0f);

            Assert.Equal(SpeedProfile.MinSpeedMetersPerSecond, profile.SpeedAt(2f), 3);
            Assert.True(profile.TotalSeconds < float.PositiveInfinity);
        }

        [Fact]
        public void DistanceAt_GrowsWithTimeAndStaysOnTheCourse()
        {
            float[] turns = new float[201];
            turns[100] = 3f;
            SpeedProfile profile = Plan(turns);

            float previous = profile.DistanceAt(0f);
            for (float seconds = 0.1f; seconds < profile.TotalSeconds + 1f; seconds += 0.1f)
            {
                float distance = profile.DistanceAt(seconds);
                Assert.True(distance >= previous);
                previous = distance;
            }

            Assert.Equal(0f, profile.DistanceAt(-1f));
            Assert.Equal(400f, previous, 3);
        }

        [Fact]
        public void Plan_RejectsAnEmptyCourse()
        {
            Assert.Throws<ArgumentException>(() => Plan(Array.Empty<float>()));
        }

        private static SpeedProfile Plan(float[] turnPerMeter, float cruise = Cruise) =>
            SpeedProfile.Plan(turnPerMeter, Spacing, cruise, MaxTurn, Braking, Acceleration);
    }
}
