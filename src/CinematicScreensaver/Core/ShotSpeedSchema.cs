namespace CinematicScreensaver.Core
{
    /// <summary>
    /// The allowed and default speeds of a shot type whose camera moves on its own.
    /// </summary>
    /// <remarks>
    /// The unit depends on how the shot type moves, see <see cref="Unit"/>. Shot types that follow a subject take its
    /// speed and have no speed setting.
    /// </remarks>
    public readonly struct ShotSpeedSchema
    {
        /// <summary>
        /// Creates a speed schema.
        /// </summary>
        /// <param name="unit">The unit of <paramref name="limits"/> and <paramref name="defaults"/>.</param>
        /// <param name="limits">The slowest and fastest speed the user can choose.</param>
        /// <param name="defaults">The default minimum and maximum speed.</param>
        /// <param name="fractionDigits">The number of decimal places the sliders offer.</param>
        public ShotSpeedSchema(ShotSpeedUnit unit, FloatRange limits, FloatRange defaults, int fractionDigits)
        {
            Unit = unit;
            Limits = limits;
            Defaults = defaults;
            FractionDigits = fractionDigits;
        }

        /// <summary>Gets the unit in which the speeds are stored.</summary>
        public ShotSpeedUnit Unit { get; }

        /// <summary>Gets the slowest and fastest speed the user can choose.</summary>
        public FloatRange Limits { get; }

        /// <summary>Gets the default minimum and maximum speed.</summary>
        public FloatRange Defaults { get; }

        /// <summary>Gets the number of decimal places the sliders offer.</summary>
        public int FractionDigits { get; }
    }
}
