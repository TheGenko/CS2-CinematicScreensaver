using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Where a moving subject, e.g. a vehicle or a citizen, is at the moment and which way it faces.
    /// </summary>
    public readonly struct SubjectState
    {
        /// <summary>
        /// Creates a state.
        /// </summary>
        /// <param name="basePosition">The point the subject stands or drives on, in world space.</param>
        /// <param name="center">The center of the subject's bounds, in world space.</param>
        /// <param name="headingDegrees">The compass direction the subject faces, clockwise from +Z.</param>
        /// <param name="sizeMeters">The subject's largest extent in any direction.</param>
        /// <param name="speedMetersPerSecond">How fast the subject moves in the simulation.</param>
        public SubjectState(
            Vector3 basePosition, Vector3 center, float headingDegrees, float sizeMeters, float speedMetersPerSecond)
        {
            BasePosition = basePosition;
            Center = center;
            HeadingDegrees = headingDegrees;
            SizeMeters = sizeMeters;
            SpeedMetersPerSecond = speedMetersPerSecond;
        }

        /// <summary>Gets the point the subject stands or drives on, in world space.</summary>
        public Vector3 BasePosition { get; }

        /// <summary>Gets the center of the subject's bounds, in world space: the point the camera aims at.</summary>
        public Vector3 Center { get; }

        /// <summary>Gets the compass direction the subject faces, clockwise from +Z.</summary>
        public float HeadingDegrees { get; }

        /// <summary>Gets the subject's largest extent in any direction.</summary>
        public float SizeMeters { get; }

        /// <summary>Gets how fast the subject moves in the simulation, in meters per second of game time.</summary>
        public float SpeedMetersPerSecond { get; }
    }
}
