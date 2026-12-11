using System.Numerics;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class CameraGeometryTests
    {
        [Fact]
        public void ViewDirection_FollowsTheGameConventions()
        {
            ShotAssert.Equal(new Vector3(0f, 0f, 1f), CameraGeometry.ViewDirection(0f, 0f), 1e-5f);
            ShotAssert.Equal(new Vector3(1f, 0f, 0f), CameraGeometry.ViewDirection(0f, 90f), 1e-5f);
            ShotAssert.Equal(new Vector3(0f, -1f, 0f), CameraGeometry.ViewDirection(90f, 123f), 1e-5f);
        }

        [Fact]
        public void ViewDirection_IsAUnitVector()
        {
            Assert.Equal(1f, CameraGeometry.ViewDirection(37f, 211f).Length(), precision: 5);
        }

        [Fact]
        public void HorizontalDirection_LiesInTheGroundPlane()
        {
            Vector3 direction = CameraGeometry.HorizontalDirection(135f);

            Assert.Equal(0f, direction.Y);
            Assert.Equal(1f, direction.Length(), precision: 5);
            ShotAssert.Equal(new Vector3(0.7071f, 0f, -0.7071f), direction, 1e-3f);
        }

        [Theory]
        [InlineData(100f, 90f, 50f)]
        [InlineData(100f, 60f, 86.6025f)]
        public void DistanceForViewHeight_FramesTheGivenHeight(float viewHeight, float fieldOfView, float expected)
        {
            Assert.Equal(expected, CameraGeometry.DistanceForViewHeight(viewHeight, fieldOfView), precision: 3);
        }

        [Fact]
        public void DistanceForViewHeight_GrowsWithALongerLens()
        {
            // The game's own lens (about 31.7°) against the miniature mode's 200 mm telephoto lens (about 7.3°).
            float normal = CameraGeometry.DistanceForViewHeight(100f, 31.7f);
            float telephoto = CameraGeometry.DistanceForViewHeight(100f, 7.3f);

            Assert.True(telephoto > 4f * normal);
        }

        [Theory]
        [InlineData(10f, 10f, 45f)]
        [InlineData(0f, 10f, 0f)]
        [InlineData(10f, 0f, 90f)]
        public void PitchTowards_ReturnsTheAngleDownToThePoint(float height, float distance, float expected)
        {
            Assert.Equal(expected, CameraGeometry.PitchTowards(height, distance), precision: 4);
        }

        [Theory]
        [InlineData(0f, 1f, 0f)]
        [InlineData(1f, 0f, 90f)]
        [InlineData(0f, -1f, 180f)]
        [InlineData(-1f, 0f, -90f)]
        public void HeadingOf_IsClockwiseFromPlusZ(float x, float z, float expected)
        {
            Assert.Equal(expected, CameraGeometry.HeadingOf(new Vector3(x, 5f, z)), 3);
        }
    }
}
