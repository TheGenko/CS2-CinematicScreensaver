using System;
using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Where a follow camera stands relative to its subject before any raising: at a fixed distance, looking down at a
    /// fixed pitch, from whichever direction it looks in.
    /// </summary>
    public readonly struct FollowFraming
    {
        /// <summary>
        /// Creates the framing.
        /// </summary>
        /// <param name="viewDistanceMeters">The camera's distance from the subject.</param>
        /// <param name="pitchDegrees">How far the camera looks down; 0° is horizontal.</param>
        public FollowFraming(float viewDistanceMeters, float pitchDegrees)
        {
            double pitch = CameraGeometry.ToRadians(pitchDegrees);
            HorizontalDistanceMeters = (float)(viewDistanceMeters * Math.Cos(pitch));
            HeightAboveMeters = (float)(viewDistanceMeters * Math.Sin(pitch));
        }

        /// <summary>Gets the camera's distance from the subject in the ground plane, in meters.</summary>
        public float HorizontalDistanceMeters { get; }

        /// <summary>Gets how far the camera is above the subject's center, in meters.</summary>
        public float HeightAboveMeters { get; }

        /// <summary>
        /// Returns where the camera stands to look at the subject in a given direction.
        /// </summary>
        /// <param name="center">The subject's center, the point the camera aims at.</param>
        /// <param name="viewHeadingDegrees">The compass direction the camera looks in, clockwise from +Z.</param>
        /// <returns>The camera position in world space.</returns>
        public Vector3 CameraPosition(Vector3 center, float viewHeadingDegrees) =>
            center
            - (CameraGeometry.HorizontalDirection(viewHeadingDegrees) * HorizontalDistanceMeters)
            + new Vector3(0f, HeightAboveMeters, 0f);
    }
}
