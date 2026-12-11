namespace CinematicScreensaver.Core.Screensaver
{
    /// <summary>
    /// The game's shortcuts for the simulation speed, which keep working while the screensaver runs.
    /// </summary>
    public enum SimulationSpeedCommand
    {
        /// <summary>Normal speed (the game's "Speed 1").</summary>
        NormalSpeed,

        /// <summary>Double speed (the game's "Speed 2").</summary>
        DoubleSpeed,

        /// <summary>Quadruple speed (the game's "Speed 3").</summary>
        QuadrupleSpeed,

        /// <summary>Pauses a running simulation or resumes a paused one at its previous speed.</summary>
        TogglePause,

        /// <summary>Steps to the next faster speed; after the fastest it pauses, and a paused simulation resumes at normal speed.</summary>
        SwitchSpeed,
    }
}
