using System.Numerics;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    internal static class ShotAssert
    {
        /// <summary>Asserts that a point lies in the center of the camera's image, in front of the camera.</summary>
        public static void LooksAt(CameraPose pose, Vector3 point, float toleranceMeters = 0.05f)
        {
            Vector3 view = CameraGeometry.ViewDirection(pose.PitchDegrees, pose.HeadingDegrees);
            Vector3 toPoint = point - pose.Position;

            Assert.True(Vector3.Dot(view, toPoint) > 0f, "The point is behind the camera.");
            Assert.InRange(Vector3.Cross(view, toPoint).Length(), 0f, toleranceMeters);
        }

        public static void Equal(Vector3 expected, Vector3 actual, float toleranceMeters = 0.01f)
        {
            Assert.InRange(Vector3.Distance(expected, actual), 0f, toleranceMeters);
        }
    }
}
