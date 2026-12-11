using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Where the camera is and where it looks, in world space.
    /// </summary>
    /// <remarks>
    /// The world uses the game's (Unity's) convention: Y points up, and a heading of 0° looks along +Z. The camera is
    /// never rolled.
    /// </remarks>
    public readonly struct CameraPose
    {
        /// <summary>
        /// Creates a pose.
        /// </summary>
        /// <param name="position">The camera position in meters.</param>
        /// <param name="pitchDegrees">How far the camera looks down; 0° is horizontal, 90° straight down.</param>
        /// <param name="headingDegrees">The compass direction the camera looks in, clockwise from +Z.</param>
        public CameraPose(Vector3 position, float pitchDegrees, float headingDegrees)
        {
            Position = position;
            PitchDegrees = pitchDegrees;
            HeadingDegrees = headingDegrees;
        }

        /// <summary>Gets the camera position in meters.</summary>
        public Vector3 Position { get; }

        /// <summary>Gets how far the camera looks down; 0° is horizontal, 90° straight down.</summary>
        public float PitchDegrees { get; }

        /// <summary>Gets the compass direction the camera looks in, clockwise from +Z.</summary>
        public float HeadingDegrees { get; }
    }
}
