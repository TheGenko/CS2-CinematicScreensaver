using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// A flight along a straight line at constant speed, with the camera's view direction fixed.
    /// </summary>
    public sealed class FlyoverShot : IShot
    {
        /// <summary>
        /// Creates a flyover.
        /// </summary>
        /// <param name="startPosition">The camera position at the start of the shot.</param>
        /// <param name="endPosition">The camera position at the end of the shot.</param>
        /// <param name="pitchDegrees">How far the camera looks down during the whole shot.</param>
        /// <param name="headingDegrees">The compass direction the camera looks in during the whole shot.</param>
        /// <param name="durationSeconds">How long the flight takes.</param>
        public FlyoverShot(
            Vector3 startPosition, Vector3 endPosition, float pitchDegrees, float headingDegrees, float durationSeconds)
        {
            StartPosition = startPosition;
            EndPosition = endPosition;
            PitchDegrees = pitchDegrees;
            HeadingDegrees = headingDegrees;
            DurationSeconds = durationSeconds;
        }

        /// <summary>Gets the camera position at the start of the shot.</summary>
        public Vector3 StartPosition { get; }

        /// <summary>Gets the camera position at the end of the shot.</summary>
        public Vector3 EndPosition { get; }

        /// <summary>Gets how far the camera looks down during the whole shot.</summary>
        public float PitchDegrees { get; }

        /// <summary>Gets the compass direction the camera looks in during the whole shot.</summary>
        public float HeadingDegrees { get; }

        /// <inheritdoc />
        public float DurationSeconds { get; }

        /// <inheritdoc />
        public bool TryEvaluate(float elapsedSeconds, out CameraPose pose)
        {
            float progress = DurationSeconds > 0f ? elapsedSeconds / DurationSeconds : 1f;
            progress = progress < 0f ? 0f : progress > 1f ? 1f : progress;
            pose = new CameraPose(Vector3.Lerp(StartPosition, EndPosition, progress), PitchDegrees, HeadingDegrees);
            return true;
        }
    }
}
