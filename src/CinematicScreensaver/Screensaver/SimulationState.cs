using System;
using CinematicScreensaver.Core.Screensaver;
using Game.Simulation;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Reads whether the game's simulation is paused. The screensaver only reads it and never changes it.
    /// </summary>
    internal sealed class SimulationState : ISimulationState
    {
        private readonly SimulationSystem m_Simulation;

        /// <summary>
        /// Creates the adapter.
        /// </summary>
        /// <param name="simulation">The game's simulation system.</param>
        public SimulationState(SimulationSystem simulation)
        {
            m_Simulation = simulation ?? throw new ArgumentNullException(nameof(simulation));
        }

        /// <inheritdoc />
        /// <remarks>Pausing sets the speed the player has selected to zero.</remarks>
        public bool IsPaused => m_Simulation.selectedSpeed <= SimulationSpeedRules.PausedSpeed;
    }
}
