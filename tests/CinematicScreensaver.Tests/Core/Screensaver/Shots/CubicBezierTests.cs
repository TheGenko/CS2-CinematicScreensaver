using System.Numerics;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class CubicBezierTests
    {
        private static readonly CubicBezier s_Bend = new CubicBezier(
            new Vector3(0f, 0f, 0f), new Vector3(50f, 0f, 0f), new Vector3(100f, 0f, 50f), new Vector3(100f, 0f, 100f));

        [Fact]
        public void Position_RunsFromStartToEnd()
        {
            ShotAssert.Equal(s_Bend.Start, s_Bend.Position(0f));
            ShotAssert.Equal(s_Bend.End, s_Bend.Position(1f));
            ShotAssert.Equal(new Vector3(68.75f, 0f, 31.25f), s_Bend.Position(0.5f));
        }

        [Fact]
        public void Directions_FollowTheControlPoints()
        {
            Assert.Equal(90f, CameraGeometry.HeadingOf(s_Bend.StartDirection), 3);
            Assert.Equal(0f, CameraGeometry.HeadingOf(s_Bend.EndDirection), 3);
        }

        [Fact]
        public void Directions_SkipControlPointsOnTopOfTheirEnds()
        {
            var straight = new CubicBezier(Vector3.Zero, Vector3.Zero, new Vector3(0f, 0f, 10f), new Vector3(0f, 0f, 10f));

            Assert.Equal(0f, CameraGeometry.HeadingOf(straight.StartDirection), 3);
            Assert.Equal(0f, CameraGeometry.HeadingOf(straight.EndDirection), 3);
        }

        [Fact]
        public void Reversed_RunsTheOtherWay()
        {
            CubicBezier reversed = s_Bend.Reversed();

            ShotAssert.Equal(s_Bend.Position(0.25f), reversed.Position(0.75f));
            Assert.Equal(180f, CameraGeometry.HeadingOf(reversed.StartDirection), 3);
        }

        [Fact]
        public void ControlPolygonLength_IsNeverShorterThanTheCurve()
        {
            float chord = Vector3.Distance(s_Bend.Start, s_Bend.Position(0.5f)) + Vector3.Distance(s_Bend.Position(0.5f), s_Bend.End);

            Assert.True(s_Bend.ControlPolygonLengthMeters >= chord);
        }
    }
}
