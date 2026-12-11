using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// A subject a shot is built around, e.g. a building.
    /// </summary>
    public readonly struct ShotTarget
    {
        /// <summary>
        /// Creates a target.
        /// </summary>
        /// <param name="basePosition">The center of the subject's base, in world space.</param>
        /// <param name="heightMeters">The subject's height.</param>
        /// <param name="footprintMeters">The subject's larger horizontal extent.</param>
        public ShotTarget(Vector3 basePosition, float heightMeters, float footprintMeters)
        {
            BasePosition = basePosition;
            HeightMeters = heightMeters;
            FootprintMeters = footprintMeters;
        }

        /// <summary>Gets the center of the subject's base, in world space.</summary>
        public Vector3 BasePosition { get; }

        /// <summary>Gets the subject's height.</summary>
        public float HeightMeters { get; }

        /// <summary>Gets the subject's larger horizontal extent.</summary>
        public float FootprintMeters { get; }

        /// <summary>
        /// Gets the point a camera aims at: the middle of the subject, so tall buildings are not cut off at the top.
        /// </summary>
        public Vector3 AimPoint => BasePosition + new Vector3(0f, HeightMeters / 2f, 0f);

        /// <summary>Gets the subject's largest extent in any direction.</summary>
        public float SizeMeters => HeightMeters > FootprintMeters ? HeightMeters : FootprintMeters;
    }
}
