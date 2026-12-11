namespace CinematicScreensaver.Core.Screensaver
{
    /// <summary>
    /// The input the user has given in one frame, sorted by the kinds that can end the screensaver.
    /// </summary>
    public readonly struct UserInputFrame
    {
        /// <summary>
        /// Creates the frame.
        /// </summary>
        /// <param name="isEscapePressed">Whether the Escape key was pressed.</param>
        /// <param name="isOtherKeyPressed">
        /// Whether another key was pressed, apart from the keys that change the simulation speed.
        /// </param>
        /// <param name="isMouseUsed">Whether the mouse was moved on purpose, scrolled or clicked.</param>
        /// <param name="isGamepadUsed">Whether a gamepad button was pressed or a stick pushed.</param>
        public UserInputFrame(bool isEscapePressed, bool isOtherKeyPressed, bool isMouseUsed, bool isGamepadUsed)
        {
            IsEscapePressed = isEscapePressed;
            IsOtherKeyPressed = isOtherKeyPressed;
            IsMouseUsed = isMouseUsed;
            IsGamepadUsed = isGamepadUsed;
        }

        /// <summary>Gets whether the Escape key was pressed.</summary>
        public bool IsEscapePressed { get; }

        /// <summary>Gets whether another key was pressed, apart from the keys that change the simulation speed.</summary>
        public bool IsOtherKeyPressed { get; }

        /// <summary>Gets whether the mouse was moved on purpose, scrolled or clicked.</summary>
        public bool IsMouseUsed { get; }

        /// <summary>Gets whether a gamepad button was pressed or a stick pushed.</summary>
        public bool IsGamepadUsed { get; }

        /// <summary>
        /// Returns whether this input ends the screensaver.
        /// </summary>
        /// <param name="exitInput">The input the user has chosen to end the screensaver.</param>
        /// <returns><c>true</c> if the screensaver should end.</returns>
        public bool EndsScreensaver(ScreensaverExitInput exitInput)
        {
            // Escape always ends it, so the user can never be locked in, whichever input was chosen.
            if (IsEscapePressed)
            {
                return true;
            }

            switch (exitInput)
            {
                case ScreensaverExitInput.Keyboard:
                    return IsOtherKeyPressed;
                case ScreensaverExitInput.Mouse:
                    return IsMouseUsed;
                case ScreensaverExitInput.Everything:
                    return IsOtherKeyPressed || IsMouseUsed || IsGamepadUsed;
                default:
                    return false;
            }
        }
    }
}
