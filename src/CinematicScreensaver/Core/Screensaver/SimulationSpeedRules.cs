using System;

namespace CinematicScreensaver.Core.Screensaver
{
    /// <summary>
    /// Works out the simulation speed a speed shortcut leads to, the way the game's own time controls do.
    /// </summary>
    /// <remarks>
    /// The game knows three speeds, 1, 2 and 4 times normal, and 0 while paused.
    /// </remarks>
    public static class SimulationSpeedRules
    {
        /// <summary>The speed of a paused simulation.</summary>
        public const float PausedSpeed = 0f;

        /// <summary>Normal speed, the slowest of the game's three speeds.</summary>
        public const float NormalSpeed = 1f;

        /// <summary>Each of the game's speeds is twice the one before.</summary>
        private const float SpeedStepFactor = 2f;

        /// <summary>The speed level of normal speed: no step above it.</summary>
        private const int NormalSpeedLevel = 0;

        /// <summary>The speed level of double speed: one step above normal.</summary>
        private const int DoubleSpeedLevel = 1;

        /// <summary>The speed level of quadruple speed, the fastest: two steps above normal.</summary>
        private const int FastestSpeedLevel = 2;

        /// <summary>
        /// Returns the speed after a shortcut.
        /// </summary>
        /// <param name="command">The shortcut the user pressed.</param>
        /// <param name="currentSpeed">The simulation speed now; 0 while paused.</param>
        /// <param name="speedBeforePause">The last speed while the simulation ran, to resume at.</param>
        /// <returns>The new simulation speed.</returns>
        public static float Apply(SimulationSpeedCommand command, float currentSpeed, float speedBeforePause)
        {
            bool isPaused = !(currentSpeed > PausedSpeed);
            switch (command)
            {
                case SimulationSpeedCommand.NormalSpeed:
                    return SpeedOfLevel(NormalSpeedLevel);
                case SimulationSpeedCommand.DoubleSpeed:
                    return SpeedOfLevel(DoubleSpeedLevel);
                case SimulationSpeedCommand.QuadrupleSpeed:
                    return SpeedOfLevel(FastestSpeedLevel);
                case SimulationSpeedCommand.TogglePause:
                    return isPaused ? (speedBeforePause > PausedSpeed ? speedBeforePause : NormalSpeed) : PausedSpeed;
                case SimulationSpeedCommand.SwitchSpeed:
                    if (isPaused)
                    {
                        return NormalSpeed;
                    }

                    int level = LevelOfSpeed(currentSpeed);
                    return level < FastestSpeedLevel ? SpeedOfLevel(level + 1) : PausedSpeed;
                default:
                    return currentSpeed;
            }
        }

        private static float SpeedOfLevel(int level) => (float)Math.Pow(SpeedStepFactor, level);

        private static int LevelOfSpeed(float speed)
        {
            int level = (int)Math.Round(Math.Log(speed, SpeedStepFactor));
            return Math.Max(NormalSpeedLevel, Math.Min(FastestSpeedLevel, level));
        }
    }
}
