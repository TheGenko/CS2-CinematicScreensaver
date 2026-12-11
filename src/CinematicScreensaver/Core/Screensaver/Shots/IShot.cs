namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// A single camera shot of the screensaver: a camera movement over a fixed time.
    /// </summary>
    /// <remarks>
    /// Each shot type implements this interface in a class of its own (Strategy pattern), so the screensaver shows
    /// any shot the same way and a new shot type needs no change to the existing ones.
    /// </remarks>
    public interface IShot
    {
        /// <summary>Gets how long the shot lasts, including its fades, in seconds.</summary>
        float DurationSeconds { get; }

        /// <summary>
        /// Returns the camera pose at a point in time of the shot.
        /// </summary>
        /// <param name="elapsedSeconds">
        /// The time since the shot started. Values outside the shot's duration are limited to it.
        /// </param>
        /// <param name="pose">The camera pose, if the shot can continue.</param>
        /// <returns>
        /// <c>false</c> if the shot cannot continue, e.g. because its subject has disappeared; the screensaver then
        /// moves on to the next shot early.
        /// </returns>
        bool TryEvaluate(float elapsedSeconds, out CameraPose pose);
    }
}
