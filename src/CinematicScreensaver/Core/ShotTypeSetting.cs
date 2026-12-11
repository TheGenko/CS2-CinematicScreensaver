namespace CinematicScreensaver.Core
{
    /// <summary>
    /// The user's configuration for a single shot type.
    /// </summary>
    public readonly struct ShotTypeSetting
    {
        /// <summary>
        /// Creates a new shot type setting.
        /// </summary>
        /// <param name="type">The shot type this setting applies to.</param>
        /// <param name="isEnabled">Whether the shot type takes part in the screensaver.</param>
        /// <param name="weight">The relative likelihood of the shot type being chosen.</param>
        public ShotTypeSetting(ShotType type, bool isEnabled, int weight)
        {
            Type = type;
            IsEnabled = isEnabled;
            Weight = weight;
            HasSpeed = false;
            Speed = default;
        }

        /// <summary>
        /// Creates a new setting for a shot type whose camera moves at a speed chosen by the user.
        /// </summary>
        /// <param name="type">The shot type this setting applies to.</param>
        /// <param name="isEnabled">Whether the shot type takes part in the screensaver.</param>
        /// <param name="weight">The relative likelihood of the shot type being chosen.</param>
        /// <param name="speed">
        /// The slowest and fastest speed of a shot, in the unit of the shot type (see <see cref="SettingsSchema.TryGetShotSpeed"/>).
        /// </param>
        public ShotTypeSetting(ShotType type, bool isEnabled, int weight, FloatRange speed)
        {
            Type = type;
            IsEnabled = isEnabled;
            Weight = weight;
            HasSpeed = true;
            Speed = speed;
        }

        /// <summary>Gets the shot type this setting applies to.</summary>
        public ShotType Type { get; }

        /// <summary>Gets whether the shot type takes part in the screensaver.</summary>
        public bool IsEnabled { get; }

        /// <summary>Gets the relative likelihood of the shot type being chosen, compared to the other types.</summary>
        public int Weight { get; }

        /// <summary>Gets whether the shot type has a speed setting.</summary>
        public bool HasSpeed { get; }

        /// <summary>
        /// Gets the slowest and fastest speed of a shot, in the unit of the shot type. Each shot draws its speed from
        /// this range. Only meaningful if <see cref="HasSpeed"/> is <c>true</c>.
        /// </summary>
        public FloatRange Speed { get; }

        /// <summary>Gets whether this shot type can be chosen at all.</summary>
        public bool IsSelectable => IsEnabled && Weight > 0;
    }
}
