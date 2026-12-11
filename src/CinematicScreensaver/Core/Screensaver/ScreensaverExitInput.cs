namespace CinematicScreensaver.Core.Screensaver
{
    /// <summary>
    /// Which input of the user ends the screensaver. The Escape key always does, and the game's simulation speed keys
    /// never do (they change the speed while the screensaver runs).
    /// </summary>
    /// <remarks>
    /// The values are stored in the user's settings by name; do not rename them.
    /// </remarks>
    public enum ScreensaverExitInput
    {
        /// <summary>Only the Escape key, so the user can take screenshots or change the game speed while watching.</summary>
        EscapeOnly,

        /// <summary>Any key of the keyboard.</summary>
        Keyboard,

        /// <summary>Moving the mouse on purpose, scrolling or clicking.</summary>
        Mouse,

        /// <summary>Any key, any mouse input and any gamepad button.</summary>
        Everything,
    }
}
