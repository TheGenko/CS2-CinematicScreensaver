using System;
using System.Numerics;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class RoutePathTests
    {
        /// <summary>100 m east, then 100 m north.</summary>
        private static readonly RoutePath s_Corner = new RoutePath(new[]
        {
            new Vector3(0f, 0f, 0f),
            new Vector3(100f, 0f, 0f),
            new Vector3(100f, 0f, 100f),
        });

        [Fact]
        public void Length_IsTheSumOfItsPieces()
        {
            Assert.Equal(200f, s_Corner.LengthMeters, 3);
        }

        [Theory]
        [InlineData(50f, 50f, 0f)]
        [InlineData(100f, 100f, 0f)]
        [InlineData(150f, 100f, 50f)]
        public void PointAt_InterpolatesAlongThePieces(float distance, float expectedX, float expectedZ)
        {
            ShotAssert.Equal(new Vector3(expectedX, 0f, expectedZ), s_Corner.PointAt(distance));
        }

        [Fact]
        public void PointAt_ContinuesStraightBeyondBothEnds()
        {
            ShotAssert.Equal(new Vector3(-20f, 0f, 0f), s_Corner.PointAt(-20f));
            ShotAssert.Equal(new Vector3(100f, 0f, 130f), s_Corner.PointAt(230f));
        }

        [Fact]
        public void Constructor_LeavesOutRepeatedPoints()
        {
            var route = new RoutePath(new[] { Vector3.Zero, Vector3.Zero, new Vector3(0f, 0f, 10f), new Vector3(0f, 0f, 10f) });

            Assert.Equal(10f, route.LengthMeters, 3);
            ShotAssert.Equal(new Vector3(0f, 0f, 5f), route.PointAt(5f));
        }

        [Fact]
        public void Simplified_StraightensSmallZigzags()
        {
            var route = new RoutePath(new[]
            {
                Vector3.Zero, new Vector3(1f, 0f, 50f), new Vector3(0f, 0f, 100f), new Vector3(1f, 0f, 150f), new Vector3(0f, 0f, 200f),
            });

            RoutePath simplified = route.Simplified(1.5f);

            Assert.Equal(200f, simplified.LengthMeters, 3);
            ShotAssert.Equal(new Vector3(0f, 0f, 50f), simplified.PointAt(50f));
        }

        [Fact]
        public void Simplified_KeepsCorners()
        {
            RoutePath simplified = s_Corner.Simplified(1.5f);

            Assert.Equal(200f, simplified.LengthMeters, 3);
            ShotAssert.Equal(new Vector3(100f, 0f, 0f), simplified.PointAt(100f));
        }

        [Fact]
        public void Simplified_KeepsABendWithinTheTolerance()
        {
            var points = new Vector3[91];
            for (int i = 0; i < points.Length; i++)
            {
                double angle = i * System.Math.PI / 180d;
                points[i] = new Vector3((float)(100d * System.Math.Cos(angle)), 0f, (float)(100d * System.Math.Sin(angle)));
            }

            var bend = new RoutePath(points);
            RoutePath simplified = bend.Simplified(1.5f);

            for (float distance = 0f; distance <= simplified.LengthMeters; distance += 5f)
            {
                Vector3 point = simplified.PointAt(distance);
                Assert.InRange(new Vector2(point.X, point.Z).Length(), 98.4f, 100.1f);
            }
        }

        [Fact]
        public void Constructor_RejectsARouteWithoutLength()
        {
            Assert.Throws<ArgumentException>(() => new RoutePath(new[] { Vector3.One, Vector3.One }));
        }
    }
}
