using System;
using System.Numerics;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class LiftProfileTests
    {
        private const float Spacing = 10f;
        private const float Radius = 12f;
        private const float CameraHeight = 30f;

        /// <summary>Camera positions every 10 m along +Z, from 0 to 800 m.</summary>
        private static readonly Vector3[] s_Positions = CreatePositions(81);

        [Fact]
        public void Plan_DoesNotRaiseAClearPath()
        {
            LiftProfile profile = LiftProfile.Plan(s_Positions, Spacing, Clearance.OverGround(0f), Radius);

            for (float travel = 0f; travel <= 800f; travel += 5f)
            {
                Assert.Equal(0f, profile.LiftAt(travel));
            }
        }

        [Fact]
        public void Plan_RaisesTheCameraAboveAnObstacle()
        {
            var tower = new Tower(0f, 200f, 60f);
            LiftProfile profile = LiftProfile.Plan(s_Positions, Spacing, new PathClearance(new FlatGround(0f), tower), Radius);

            float required = tower.TopHeight + PathClearance.MinObstacleClearanceMeters - CameraHeight;
            Assert.True(profile.LiftAt(200f) >= required - 0.01f);
        }

        [Fact]
        public void Plan_RisesAheadOfAnObstacleAndSinksSlowlyAfterIt()
        {
            var tower = new Tower(0f, 200f, 60f);
            LiftProfile profile = LiftProfile.Plan(s_Positions, Spacing, new PathClearance(new FlatGround(0f), tower), Radius);

            float previous = profile.LiftAt(0f);
            for (float travel = 1f; travel <= 800f; travel += 1f)
            {
                float lift = profile.LiftAt(travel);
                float slope = lift - previous;
                Assert.InRange(slope, -LiftProfile.MaxFallSlope - 0.001f, LiftProfile.MaxRiseSlope + 0.001f);
                previous = lift;
            }

            Assert.Equal(0f, profile.LiftAt(0f));
            Assert.Equal(0f, profile.LiftAt(800f));
            Assert.True(profile.LiftAt(150f) > 0f, "The camera should already be rising 50 m ahead of the obstacle.");
        }

        [Fact]
        public void Plan_KeepsTheGroundClearance()
        {
            var hill = new GroundFunction((x, z) => z > 300f ? 25f : 0f);
            LiftProfile profile = LiftProfile.Plan(s_Positions, Spacing, new PathClearance(hill, NoObstacles.Instance), Radius);

            float required = 25f + PathClearance.MinGroundClearanceMeters - CameraHeight;
            Assert.True(profile.LiftAt(350f) >= required - 0.01f);
        }

        [Fact]
        public void Plan_HandlesASinglePosition()
        {
            LiftProfile profile = LiftProfile.Plan(
                new[] { new Vector3(0f, 10f, 0f) }, 0f, Clearance.OverGround(0f), Radius);

            Assert.Equal(PathClearance.MinGroundClearanceMeters - 10f, profile.LiftAt(0f), 3);
            Assert.Equal(PathClearance.MinGroundClearanceMeters - 10f, profile.LiftAt(50f), 3);
        }

        [Fact]
        public void Plan_RejectsAnEmptyPath()
        {
            Assert.Throws<ArgumentException>(
                () => LiftProfile.Plan(Array.Empty<Vector3>(), Spacing, Clearance.OverGround(0f), Radius));
        }

        private static Vector3[] CreatePositions(int count)
        {
            var positions = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                positions[i] = new Vector3(0f, CameraHeight, i * Spacing);
            }

            return positions;
        }
    }
}
