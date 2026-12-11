namespace CinematicScreensaver.Core.Screensaver
{
    /// <summary>
    /// Tells whether the city's simulation is running. The screensaver never changes it.
    /// </summary>
    public interface ISimulationState
    {
        /// <summary>Gets whether the simulation is paused, so nothing in the city moves.</summary>
        bool IsPaused { get; }
    }
}
