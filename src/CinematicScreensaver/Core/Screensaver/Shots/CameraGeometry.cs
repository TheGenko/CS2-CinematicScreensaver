using System;
using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Geometry shared by the shots: view directions and the distance that frames a subject.
    /// </summary>
    public static class CameraGeometry
    {
        private const double RadiansPerDegree = Math.PI / 180d;
        private const double DegreesPerRadian = 180d / Math.PI;

        /// <summary>
        /// Returns the direction a camera looks in.
        /// </summary>
        /// <param name="pitchDegrees">How far the camera looks down; 0° is horizontal, 90° straight down.</param>
        /// <param name="headingDegrees">The compass direction, clockwise from +Z.</param>
        /// <returns>A unit vector.</returns>
        public static Vector3 ViewDirection(float pitchDegrees, float headingDegrees)
        {
            double pitch = pitchDegrees * RadiansPerDegree;
            double heading = headingDegrees * RadiansPerDegree;
            double horizontal = Math.Cos(pitch);
            return new Vector3(
                (float)(Math.Sin(heading) * horizontal),
                (float)-Math.Sin(pitch),
                (float)(Math.Cos(heading) * horizontal));
        }

        /// <summary>
        /// Returns the horizontal direction of a compass heading.
        /// </summary>
        /// <param name="headingDegrees">The compass direction, clockwise from +Z.</param>
        /// <returns>A unit vector in the ground plane.</returns>
        public static Vector3 HorizontalDirection(float headingDegrees)
        {
            double heading = headingDegrees * RadiansPerDegree;
            return new Vector3((float)Math.Sin(heading), 0f, (float)Math.Cos(heading));
        }

        /// <summary>
        /// Returns how far away a camera must be for its image to show a given height at the subject.
        /// </summary>
        /// <remarks>
        /// Framing by view height instead of a fixed distance keeps shots alike whatever lens is on the camera: with
        /// the miniature mode's telephoto lens the camera simply stays farther away.
        /// </remarks>
        /// <param name="viewHeightMeters">The height the image should cover at the subject's distance.</param>
        /// <param name="verticalFieldOfViewDegrees">The camera's vertical field of view.</param>
        /// <returns>The distance between camera and subject in meters.</returns>
        public static float DistanceForViewHeight(float viewHeightMeters, float verticalFieldOfViewDegrees)
        {
            double halfAngle = verticalFieldOfViewDegrees * RadiansPerDegree / 2d;
            return (float)(viewHeightMeters / 2d / Math.Tan(halfAngle));
        }

        /// <summary>
        /// Returns the compass heading of a direction, ignoring its vertical part.
        /// </summary>
        /// <param name="direction">Any direction with a horizontal part.</param>
        /// <returns>The heading in degrees, clockwise from +Z, from -180° to 180°; 0° for a vertical direction.</returns>
        public static float HeadingOf(Vector3 direction) =>
            (float)(Math.Atan2(direction.X, direction.Z) * DegreesPerRadian);

        /// <summary>
        /// Returns the pitch at which a camera looks at a point.
        /// </summary>
        /// <param name="heightAboveMeters">How far the camera is above the point.</param>
        /// <param name="horizontalDistanceMeters">The camera's distance from the point in the ground plane.</param>
        /// <returns>The pitch in degrees; positive when looking down.</returns>
        public static float PitchTowards(float heightAboveMeters, float horizontalDistanceMeters) =>
            (float)(Math.Atan2(heightAboveMeters, horizontalDistanceMeters) * DegreesPerRadian);

        /// <summary>
        /// Converts an angle from degrees to radians.
        /// </summary>
        /// <param name="degrees">The angle in degrees.</param>
        /// <returns>The angle in radians.</returns>
        public static double ToRadians(float degrees) => degrees * RadiansPerDegree;
    }
}
