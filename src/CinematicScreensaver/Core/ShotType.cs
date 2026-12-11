namespace CinematicScreensaver.Core
{
    /// <summary>
    /// The kinds of camera shots the screensaver can show.
    /// </summary>
    /// <remarks>
    /// The numeric values are part of the contract with the UI module, which identifies shot types by number.
    /// Append new values at the end and never renumber existing ones.
    /// </remarks>
    public enum ShotType
    {
        /// <summary>A slow flight across a randomly chosen part of the city.</summary>
        Flyover = 0,

        /// <summary>A slow circle around a randomly chosen building.</summary>
        Orbit = 1,

        /// <summary>The camera follows a randomly chosen vehicle.</summary>
        FollowVehicle = 2,

        /// <summary>The camera follows a randomly chosen citizen.</summary>
        FollowCitizen = 3,

        /// <summary>The camera travels along the roads of the city, looking ahead along the street.</summary>
        StreetDrive = 4,
    }
}
