namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Keeps the camera at a fixed angle to the direction the subject faces, e.g. behind it, and turns with the subject
    /// damped, so it swings round a corner like a camera operator would instead of snapping with every small turn.
    /// </summary>
    public sealed class TrailingHeading : IFollowHeading
    {
        private float m_SubjectHeadingDegrees;

        /// <summary>
        /// Creates the heading.
        /// </summary>
        /// <param name="offsetDegrees">
        /// The camera's view direction relative to the direction the subject faces: 0° looks the same way from behind,
        /// 180° looks back at it from ahead, ±90° from the side.
        /// </param>
        /// <param name="smoothingSeconds">How sluggishly the camera turns with the subject (time constant).</param>
        public TrailingHeading(float offsetDegrees, float smoothingSeconds)
        {
            OffsetDegrees = offsetDegrees;
            SmoothingSeconds = smoothingSeconds;
        }

        /// <summary>Gets the camera's view direction relative to the direction the subject faces.</summary>
        public float OffsetDegrees { get; }

        /// <summary>Gets how sluggishly the camera turns with the subject, as a time constant in seconds.</summary>
        public float SmoothingSeconds { get; }

        /// <inheritdoc />
        public float Begin(float subjectHeadingDegrees)
        {
            m_SubjectHeadingDegrees = subjectHeadingDegrees;
            return ViewHeading();
        }

        /// <inheritdoc />
        public float Advance(float subjectHeadingDegrees, float deltaSeconds)
        {
            m_SubjectHeadingDegrees = ExponentialSmoothing.ApproachHeading(
                m_SubjectHeadingDegrees, subjectHeadingDegrees, SmoothingSeconds, deltaSeconds);
            return ViewHeading();
        }

        private float ViewHeading() => ExponentialSmoothing.NormalizeHeading(m_SubjectHeadingDegrees + OffsetDegrees);
    }
}
