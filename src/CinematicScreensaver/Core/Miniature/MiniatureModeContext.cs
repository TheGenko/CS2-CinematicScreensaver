namespace CinematicScreensaver.Core.Miniature
{
    /// <summary>
    /// Everything that decides which parts of the miniature mode are applied in the current frame.
    /// </summary>
    /// <remarks>
    /// The miniature mode consists of the tilt-shift blur and the optional parts the user can switch individually: a
    /// lens on the camera, clarity, thinner haze, and lens effects (vignette and bright bokeh).
    /// All follow the user's toggle for the current context (screensaver or regular game), but some have exceptions
    /// of their own.
    /// </remarks>
    public readonly struct MiniatureModeContext
    {
        /// <summary>
        /// Creates a new context.
        /// </summary>
        /// <param name="isScreensaverRunning">Whether the screensaver currently controls the camera.</param>
        /// <param name="isEnabledInScreensaver">The user's choice for the screensaver.</param>
        /// <param name="isEnabledInGame">
        /// The user's choice for the regular game camera, photo mode and cinematic camera.
        /// </param>
        /// <param name="isEnabledInPhotoMode">The user's choice whether the mode also applies in photo mode.</param>
        /// <param name="isLensEnabled">The user's choice whether the miniature mode also changes the camera lens.</param>
        /// <param name="isClarityEnabled">The user's choice whether the miniature mode adds clarity.</param>
        /// <param name="isHazeReductionEnabled">The user's choice whether the miniature mode thins out the haze.</param>
        /// <param name="isLensEffectsEnabled">The user's choice whether the miniature mode adds lens effects.</param>
        /// <param name="isFirstPersonViewActive">Whether a first-person camera mod currently controls the camera.</param>
        /// <param name="isPhotoModeActive">Whether photo mode is open or blending in or out.</param>
        /// <param name="isCinematicCameraActive">
        /// Whether the game's cinematic camera is active, which is also the camera of photo mode.
        /// </param>
        /// <param name="isPhotoModeDepthOfFieldManual">
        /// Whether the user has enabled depth of field in photo mode and thereby set it up by hand.
        /// </param>
        public MiniatureModeContext(
            bool isScreensaverRunning,
            bool isEnabledInScreensaver,
            bool isEnabledInGame,
            bool isEnabledInPhotoMode,
            bool isLensEnabled,
            bool isClarityEnabled,
            bool isHazeReductionEnabled,
            bool isLensEffectsEnabled,
            bool isFirstPersonViewActive,
            bool isPhotoModeActive,
            bool isCinematicCameraActive,
            bool isPhotoModeDepthOfFieldManual)
        {
            IsScreensaverRunning = isScreensaverRunning;
            IsEnabledInScreensaver = isEnabledInScreensaver;
            IsEnabledInGame = isEnabledInGame;
            IsEnabledInPhotoMode = isEnabledInPhotoMode;
            IsLensEnabled = isLensEnabled;
            IsClarityEnabled = isClarityEnabled;
            IsHazeReductionEnabled = isHazeReductionEnabled;
            IsLensEffectsEnabled = isLensEffectsEnabled;
            IsFirstPersonViewActive = isFirstPersonViewActive;
            IsPhotoModeActive = isPhotoModeActive;
            IsCinematicCameraActive = isCinematicCameraActive;
            IsPhotoModeDepthOfFieldManual = isPhotoModeDepthOfFieldManual;
        }

        /// <summary>Gets whether the screensaver currently controls the camera.</summary>
        public bool IsScreensaverRunning { get; }

        /// <summary>Gets the user's choice for the screensaver.</summary>
        public bool IsEnabledInScreensaver { get; }

        /// <summary>Gets the user's choice for the regular game camera, photo mode and cinematic camera.</summary>
        public bool IsEnabledInGame { get; }

        /// <summary>Gets the user's choice whether the miniature mode also applies in photo mode.</summary>
        public bool IsEnabledInPhotoMode { get; }

        /// <summary>Gets the user's choice whether the miniature mode also changes the camera lens.</summary>
        public bool IsLensEnabled { get; }

        /// <summary>Gets the user's choice whether the miniature mode adds clarity (local contrast).</summary>
        public bool IsClarityEnabled { get; }

        /// <summary>Gets the user's choice whether the miniature mode thins out the atmospheric haze.</summary>
        public bool IsHazeReductionEnabled { get; }

        /// <summary>Gets the user's choice whether the miniature mode adds vignette and bright bokeh.</summary>
        public bool IsLensEffectsEnabled { get; }

        /// <summary>Gets whether a first-person camera mod currently controls the camera.</summary>
        public bool IsFirstPersonViewActive { get; }

        /// <summary>Gets whether photo mode is open or blending in or out.</summary>
        public bool IsPhotoModeActive { get; }

        /// <summary>Gets whether the game's cinematic camera (also used by photo mode) is active.</summary>
        public bool IsCinematicCameraActive { get; }

        /// <summary>Gets whether the user has set up depth of field by hand in photo mode.</summary>
        public bool IsPhotoModeDepthOfFieldManual { get; }

        /// <summary>
        /// Returns whether the tilt-shift blur is applied.
        /// </summary>
        /// <remarks>
        /// In photo mode the user's own depth-of-field settings win as soon as they enable them; two blurs on top of
        /// each other would only look muddy.
        /// </remarks>
        /// <returns><c>true</c> if the blur is applied.</returns>
        public bool IsTiltShiftActive() => IsModeActive() && !IsPhotoModeDepthOfFieldManual;

        /// <summary>
        /// Returns whether the miniature lens is applied to the camera.
        /// </summary>
        /// <remarks>
        /// The cinematic camera and photo mode have lens controls of their own, so the lens is not forced on them.
        /// In photo mode it is handed over as a starting value instead (see <see cref="IsLensHandedToPhotoMode"/>).
        /// The screensaver also shows its shots through the cinematic camera, but then the camera belongs to the
        /// screensaver, not to the user, and gets the lens like the game camera.
        /// </remarks>
        /// <returns><c>true</c> if the lens is applied.</returns>
        public bool IsLensActive() =>
            IsModeActive() && IsLensEnabled && (IsScreensaverRunning || !IsCinematicCameraActive);

        /// <summary>
        /// Returns whether photo mode is open with its own camera, whose lens is controlled by photo mode's settings.
        /// </summary>
        /// <remarks>
        /// While photo mode blends out, the game camera is already back in use. When photo mode follows a vehicle or
        /// citizen, it keeps the game's orbit camera; the miniature lens is applied to that one directly.
        /// </remarks>
        /// <returns><c>true</c> if photo mode's lens settings determine the image.</returns>
        public bool IsPhotoModeCameraActive() => IsPhotoModeActive && IsCinematicCameraActive;

        /// <summary>
        /// Returns whether the miniature lens should be handed to photo mode's lens settings.
        /// </summary>
        /// <returns><c>true</c> if photo mode's camera is in use and the miniature mode wants its lens there.</returns>
        public bool IsLensHandedToPhotoMode() => IsModeActive() && IsLensEnabled && IsPhotoModeCameraActive();

        /// <summary>
        /// Returns whether clarity is added.
        /// </summary>
        /// <returns><c>true</c> if clarity is applied.</returns>
        public bool IsClarityActive() => IsModeActive() && IsClarityEnabled;

        /// <summary>
        /// Returns whether the atmospheric haze is thinned out.
        /// </summary>
        /// <remarks>
        /// In photo mode the user's own fog settings still win, because photo mode's volume lies above the mod's.
        /// </remarks>
        /// <returns><c>true</c> if the haze reduction is applied.</returns>
        public bool IsHazeReductionActive() => IsModeActive() && IsHazeReductionEnabled;

        /// <summary>
        /// Returns whether the lens effects (vignette and bright bokeh) are applied.
        /// </summary>
        /// <returns><c>true</c> if the lens effects are applied.</returns>
        public bool IsLensEffectsActive() => IsModeActive() && IsLensEffectsEnabled;

        /// <summary>
        /// A miniature look makes no sense from a pedestrian's eyes, so first-person view always turns the mode off.
        /// In photo mode the user may prefer the plain image to compose their own shot.
        /// </summary>
        private bool IsModeActive()
        {
            if (IsFirstPersonViewActive || (IsPhotoModeActive && !IsEnabledInPhotoMode))
            {
                return false;
            }

            return IsScreensaverRunning ? IsEnabledInScreensaver : IsEnabledInGame;
        }
    }
}
