namespace CinematicScreensaver.Core.Units
{
    /// <summary>
    /// The unit in which speeds are shown to the player, following the game's unit setting.
    /// </summary>
    public enum SpeedUnit
    {
        /// <summary>Kilometers per hour, for the metric unit system. Speeds are also stored in this unit.</summary>
        KilometersPerHour = 0,

        /// <summary>Miles per hour, for the imperial unit system.</summary>
        MilesPerHour = 1,
    }
}
