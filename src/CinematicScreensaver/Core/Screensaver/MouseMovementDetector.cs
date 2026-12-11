namespace CinematicScreensaver.Core.Screensaver
{
    /// <summary>
    /// Decides whether the mouse has been moved on purpose, ignoring the slight jitter of a mouse at rest.
    /// </summary>
    /// <remarks>
    /// Works like a leaking bucket: every movement fills it, it drains at a constant rate, and a deliberate movement
    /// is one that fills it faster than it drains until it overflows. A single jolt of the desk or a slowly drifting
    /// sensor never gets there.
    /// </remarks>
    public sealed class MouseMovementDetector
    {
        /// <summary>
        /// The movement in screen pixels, after draining, that counts as deliberate: a short, slow push of the mouse.
        /// </summary>
        public const float ThresholdPixels = 24f;

        /// <summary>How fast past movement is forgotten, in screen pixels per second.</summary>
        public const float DrainPixelsPerSecond = 48f;

        private float m_Level;

        /// <summary>
        /// Adds the mouse movement of one frame.
        /// </summary>
        /// <param name="distancePixels">How far the mouse moved in this frame, in screen pixels.</param>
        /// <param name="deltaSeconds">The time since the last frame.</param>
        /// <returns><c>true</c> if the mouse has been moved deliberately.</returns>
        public bool AddMovement(float distancePixels, float deltaSeconds)
        {
            float drained = m_Level - (DrainPixelsPerSecond * (deltaSeconds > 0f ? deltaSeconds : 0f));
            m_Level = (drained > 0f ? drained : 0f) + (distancePixels > 0f ? distancePixels : 0f);
            return m_Level >= ThresholdPixels;
        }

        /// <summary>
        /// Forgets all movement so far.
        /// </summary>
        public void Reset() => m_Level = 0f;
    }
}
