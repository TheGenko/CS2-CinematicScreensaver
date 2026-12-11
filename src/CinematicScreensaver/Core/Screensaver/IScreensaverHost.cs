namespace CinematicScreensaver.Core.Screensaver
{
    /// <summary>
    /// The game side of the screensaver: everything <see cref="ScreensaverFlow"/> asks the game to do.
    /// </summary>
    /// <remarks>
    /// Keeping these calls behind an interface keeps the order of the steps, which matters for restoring the game
    /// reliably, in plain testable code.
    /// </remarks>
    public interface IScreensaverHost
    {
        /// <summary>
        /// Hides the game's interface and what it draws into the world, suspends the player's tool and stops the game
        /// from reacting to input.
        /// </summary>
        void HideInterface();

        /// <summary>Switches from the game's camera to the screensaver's camera.</summary>
        void TakeOverCamera();

        /// <summary>
        /// Returns whether the last camera switch has finished, i.e. the game no longer blends between the cameras.
        /// </summary>
        /// <returns><c>true</c> once the image shows only the newly active camera.</returns>
        bool IsCameraSettled();

        /// <summary>
        /// Chooses and starts the next shot.
        /// </summary>
        /// <param name="durationSeconds">How long the new shot lasts.</param>
        /// <returns><c>false</c> if no shot can be shown, which ends the screensaver.</returns>
        bool TryStartNextShot(out float durationSeconds);

        /// <summary>Switches back to the camera the game used before the screensaver started.</summary>
        void ReleaseCamera();

        /// <summary>Shows the game's interface again and lets the game react to input once all keys are released.</summary>
        void RestoreInterface();

        /// <summary>
        /// Shows the names and icons drawn into the world again and gives the player back their tool. Called once the
        /// game's image has faded in fully, so they do not flicker up while the image is still dark.
        /// </summary>
        void RestoreWorldOverlay();
    }
}
