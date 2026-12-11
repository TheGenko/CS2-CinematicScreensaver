namespace CinematicScreensaver.Core.Screensaver
{
    /// <summary>
    /// The steps the screensaver goes through from start to exit.
    /// </summary>
    public enum ScreensaverPhase
    {
        /// <summary>The screensaver is not running; the game is untouched.</summary>
        Idle,

        /// <summary>The interface is hidden and the game's camera fades to black.</summary>
        Entering,

        /// <summary>The screensaver's camera has taken over behind the black screen and is settling.</summary>
        WaitingForCamera,

        /// <summary>A shot is shown, including its fade in from and out to black.</summary>
        ShowingShot,

        /// <summary>The user has given input; the image fades to black before the game's camera returns.</summary>
        Leaving,

        /// <summary>The game's camera is back behind the black screen and is settling.</summary>
        WaitingForReturn,

        /// <summary>The interface is back and the game's camera fades in; names and icons in the world follow after the fade.</summary>
        Returning,
    }
}
