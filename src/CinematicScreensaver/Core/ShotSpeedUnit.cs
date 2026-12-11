namespace CinematicScreensaver.Core
{
    /// <summary>
    /// The unit in which a shot type's speed is stored.
    /// </summary>
    public enum ShotSpeedUnit
    {
        /// <summary>
        /// Kilometers per hour, for shots that travel. Shown in miles per hour when the game uses imperial units.
        /// </summary>
        KilometersPerHour = 0,

        /// <summary>Degrees per second, for shots that turn around a point. The same in every unit system.</summary>
        DegreesPerSecond = 1,
    }
}
