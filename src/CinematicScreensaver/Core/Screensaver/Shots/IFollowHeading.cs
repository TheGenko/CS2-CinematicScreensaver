namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Decides which way the camera of a follow shot looks while it stays at its distance from the subject, e.g.
    /// turning with the subject or circling around it.
    /// </summary>
    /// <remarks>
    /// One instance belongs to one shot and keeps its state between frames.
    /// </remarks>
    public interface IFollowHeading
    {
        /// <summary>
        /// Returns the camera's view direction in the shot's first frame.
        /// </summary>
        /// <param name="subjectHeadingDegrees">The compass direction the subject faces.</param>
        /// <returns>The compass direction the camera looks in.</returns>
        float Begin(float subjectHeadingDegrees);

        /// <summary>
        /// Returns the camera's view direction in a later frame.
        /// </summary>
        /// <param name="subjectHeadingDegrees">The compass direction the subject faces now.</param>
        /// <param name="deltaSeconds">The time since the last frame; positive.</param>
        /// <returns>The compass direction the camera looks in.</returns>
        float Advance(float subjectHeadingDegrees, float deltaSeconds);
    }
}
