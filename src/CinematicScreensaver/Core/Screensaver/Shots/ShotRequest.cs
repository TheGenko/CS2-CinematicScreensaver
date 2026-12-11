namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// What a new shot must fit: its length and the camera it is shown with.
    /// </summary>
    public readonly struct ShotRequest
    {
        /// <summary>A field of view of 180° or more cannot be framed by a pinhole camera.</summary>
        private const float MaxFieldOfViewDegrees = 180f;

        /// <summary>
        /// Creates a request.
        /// </summary>
        /// <param name="durationSeconds">How long the shot should last.</param>
        /// <param name="verticalFieldOfViewDegrees">The vertical field of view of the camera that shows the shot.</param>
        /// <param name="isMiniatureModeActive">Whether the miniature mode is applied to the screensaver's image.</param>
        /// <param name="canFollowWhilePaused">
        /// Whether follow shots may show their subject standing still while the game is paused.
        /// </param>
        public ShotRequest(
            float durationSeconds,
            float verticalFieldOfViewDegrees,
            bool isMiniatureModeActive,
            bool canFollowWhilePaused = false)
        {
            DurationSeconds = durationSeconds;
            VerticalFieldOfViewDegrees = verticalFieldOfViewDegrees;
            IsMiniatureModeActive = isMiniatureModeActive;
            CanFollowWhilePaused = canFollowWhilePaused;
            Speed = default;
        }

        private ShotRequest(in ShotRequest request, FloatRange speed)
        {
            DurationSeconds = request.DurationSeconds;
            VerticalFieldOfViewDegrees = request.VerticalFieldOfViewDegrees;
            IsMiniatureModeActive = request.IsMiniatureModeActive;
            CanFollowWhilePaused = request.CanFollowWhilePaused;
            Speed = speed;
        }

        /// <summary>Gets how long the shot should last.</summary>
        public float DurationSeconds { get; }

        /// <summary>Gets the vertical field of view of the camera that shows the shot.</summary>
        public float VerticalFieldOfViewDegrees { get; }

        /// <summary>
        /// Gets whether the miniature mode is applied to the screensaver's image. Shots then keep to oblique views from
        /// above; a view towards the horizon would break the illusion and blur the sky instead of the city.
        /// </summary>
        public bool IsMiniatureModeActive { get; }

        /// <summary>
        /// Gets whether follow shots may circle a standing subject while the game is paused.
        /// </summary>
        public bool CanFollowWhilePaused { get; }

        /// <summary>
        /// Gets the slowest and fastest speed the shot may move at, in the unit of its shot type (see
        /// <see cref="SettingsSchema.TryGetShotSpeed"/>). Zero for shot types without a speed setting.
        /// </summary>
        public FloatRange Speed { get; }

        /// <summary>
        /// Returns a copy of this request with the speed range of the shot type that will fulfill it.
        /// </summary>
        /// <param name="speed">The slowest and fastest speed, in the unit of the shot type.</param>
        /// <returns>The request with the speed range.</returns>
        public ShotRequest WithSpeed(FloatRange speed) => new ShotRequest(this, speed);

        /// <summary>
        /// Gets whether a shot can be planned for this request: a positive duration and a field of view between 0°
        /// and 180°.
        /// </summary>
        public bool IsValid =>
            DurationSeconds > 0f && VerticalFieldOfViewDegrees > 0f && VerticalFieldOfViewDegrees < MaxFieldOfViewDegrees;
    }
}
