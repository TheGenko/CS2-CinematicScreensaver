using System;
using System.Numerics;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class PathClearanceTests
    {
        private static readonly Vector3 s_From = new Vector3(0f, 100f, 0f);
        private static readonly Vector3 s_To = new Vector3(1000f, 100f, 0f);

        [Fact]
        public void Lift_IsZeroHighAboveFlatGroundWithNothingBuilt()
        {
            Assert.Equal(0f, Clearance.OverGround(0f).LiftForSegment(s_From, s_To));
        }

        [Fact]
        public void Lift_KeepsTheGroundClearance()
        {
            float lift = Clearance.OverGround(95f).LiftForSegment(s_From, s_To);

            Assert.Equal(95f + PathClearance.MinGroundClearanceMeters - 100f, lift, precision: 3);
        }

        [Fact]
        public void Lift_FindsAHillBetweenTheEndsOfALongPath()
        {
            var hill = new Hill(fromX: 480f, toX: 520f, height: 300f);

            float lift = new PathClearance(hill, NoObstacles.Instance).LiftForSegment(s_From, s_To);

            Assert.Equal(300f + PathClearance.MinGroundClearanceMeters - 100f, lift, precision: 3);
        }

        [Fact]
        public void Lift_SamplesAShortPathAtBothEnds()
        {
            var ground = new CountingGround();

            new PathClearance(ground, NoObstacles.Instance).LiftForSegment(s_From, s_From);

            Assert.Equal(2, ground.SampleCount);
        }

        [Fact]
        public void Lift_SamplesAVeryLongPathAtMostTheMaximumNumberOfTimes()
        {
            var ground = new CountingGround();

            new PathClearance(ground, NoObstacles.Instance).LiftForSegment(s_From, new Vector3(1e6f, 100f, 0f));

            Assert.Equal(PathClearance.MaxGroundSamples, ground.SampleCount);
        }

        [Fact]
        public void Lift_KeepsTheObstacleClearanceAboveATowerNearThePath()
        {
            var tower = new Tower(500f, PathClearance.ObstacleRadiusMeters - 1f, topHeight: 250f);

            float lift = new PathClearance(new FlatGround(0f), tower).LiftForSegment(s_From, s_To);

            Assert.Equal(250f + PathClearance.MinObstacleClearanceMeters - 100f, lift, precision: 3);
        }

        [Fact]
        public void Lift_IgnoresATowerBeyondTheRadius()
        {
            var tower = new Tower(500f, PathClearance.ObstacleRadiusMeters + 1f, topHeight: 250f);

            Assert.Equal(0f, new PathClearance(new FlatGround(0f), tower).LiftForSegment(s_From, s_To));
        }

        [Fact]
        public void Lift_IsZeroAboveLowObstacles()
        {
            var tower = new Tower(500f, 0f, topHeight: 100f - PathClearance.MinObstacleClearanceMeters);

            Assert.Equal(0f, new PathClearance(new FlatGround(0f), tower).LiftForSegment(s_From, s_To));
        }

        [Fact]
        public void Lift_MeasuresObstaclesFromTheLowerEndOfASlopedPath()
        {
            var tower = new Tower(500f, 0f, topHeight: 200f);
            var higherEnd = new Vector3(1000f, 400f, 0f);

            float lift = new PathClearance(new FlatGround(0f), tower).LiftForSegment(s_From, higherEnd);

            Assert.Equal(200f + PathClearance.MinObstacleClearanceMeters - s_From.Y, lift, precision: 3);
        }

        [Fact]
        public void Constructor_RejectsMissingProbes()
        {
            Assert.Throws<ArgumentNullException>(() => new PathClearance(null!, NoObstacles.Instance));
            Assert.Throws<ArgumentNullException>(() => new PathClearance(new FlatGround(0f), null!));
        }

        /// <summary>Flat ground at zero with a ridge across the X axis.</summary>
        private sealed class Hill : IGroundHeightProbe
        {
            private readonly float m_FromX;
            private readonly float m_ToX;
            private readonly float m_Height;

            public Hill(float fromX, float toX, float height)
            {
                m_FromX = fromX;
                m_ToX = toX;
                m_Height = height;
            }

            public float GetGroundHeight(float x, float z) => x >= m_FromX && x <= m_ToX ? m_Height : 0f;
        }

        private sealed class CountingGround : IGroundHeightProbe
        {
            public int SampleCount { get; private set; }

            public float GetGroundHeight(float x, float z)
            {
                SampleCount++;
                return 0f;
            }
        }
    }
}
