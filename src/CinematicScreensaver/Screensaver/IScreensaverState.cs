namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Tells other parts of the mod whether the screensaver is in charge of the camera.
    /// </summary>
    public interface IScreensaverState
    {
        /// <summary>
        /// Gets whether the screensaver's camera has taken over from the game's camera. This is the case from the
        /// switch behind the black screen at the start until the switch back at the exit.
        /// </summary>
        bool IsControllingCamera { get; }
    }
}
