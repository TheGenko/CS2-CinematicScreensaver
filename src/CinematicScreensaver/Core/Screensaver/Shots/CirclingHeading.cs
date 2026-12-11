namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Lets the camera circle the subject at a constant turning speed, whichever way the subject faces. Used while the
    /// game is paused and the subject stands still.
    /// </summary>
    public sealed class CirclingHeading : IFollowHeading
    {
        private float m_ViewHeadingDegrees;

        /// <summary>
        /// Creates the heading.
        /// </summary>
        /// <param name="startHeadingDegrees">The compass direction the camera looks in at the start.</param>
        /// <param name="speedDegreesPerSecond">How fast the camera circles; positive values turn clockwise seen from above.</param>
        public CirclingHeading(float startHeadingDegrees, float speedDegreesPerSecond)
        {
            StartHeadingDegrees = startHeadingDegrees;
            SpeedDegreesPerSecond = speedDegreesPerSecond;
        }

        /// <summary>Gets the compass direction the camera looks in at the start.</summary>
        public float StartHeadingDegrees { get; }

        /// <summary>Gets how fast the camera circles; positive values turn clockwise seen from above.</summary>
        public float SpeedDegreesPerSecond { get; }

        /// <inheritdoc />
        public float Begin(float subjectHeadingDegrees)
        {
            m_ViewHeadingDegrees = ExponentialSmoothing.NormalizeHeading(StartHeadingDegrees);
            return m_ViewHeadingDegrees;
        }

        /// <inheritdoc />
        public float Advance(float subjectHeadingDegrees, float deltaSeconds)
        {
            m_ViewHeadingDegrees = ExponentialSmoothing.NormalizeHeading(
                m_ViewHeadingDegrees + (SpeedDegreesPerSecond * deltaSeconds));
            return m_ViewHeadingDegrees;
        }
    }
}
