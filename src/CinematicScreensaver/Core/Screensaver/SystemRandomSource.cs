using System;

namespace CinematicScreensaver.Core.Screensaver
{
    /// <summary>
    /// Random numbers from <see cref="Random"/>.
    /// </summary>
    public sealed class SystemRandomSource : IRandomSource
    {
        private readonly Random m_Random;

        /// <summary>
        /// Creates a random source seeded from the system clock.
        /// </summary>
        public SystemRandomSource()
        {
            m_Random = new Random();
        }

        /// <inheritdoc />
        public float NextFraction()
        {
            // Rounding a double just below 1 to float can give exactly 1, which the contract excludes.
            float fraction = (float)m_Random.NextDouble();
            return fraction < 1f ? fraction : 0f;
        }
    }
}
