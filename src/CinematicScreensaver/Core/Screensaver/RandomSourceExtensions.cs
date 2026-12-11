namespace CinematicScreensaver.Core.Screensaver
{
    /// <summary>
    /// Convenience methods for drawing values from an <see cref="IRandomSource"/>.
    /// </summary>
    public static class RandomSourceExtensions
    {
        /// <summary>Half of all random fractions, used for an even yes/no decision.</summary>
        private const float EvenChance = 0.5f;

        /// <summary>
        /// Returns a random value within a range.
        /// </summary>
        /// <param name="random">The random source.</param>
        /// <param name="range">The range to draw from.</param>
        /// <returns>A value between <see cref="FloatRange.Min"/> (inclusive) and <see cref="FloatRange.Max"/>.</returns>
        public static float NextInRange(this IRandomSource random, FloatRange range) =>
            range.Min + (random.NextFraction() * (range.Max - range.Min));

        /// <summary>
        /// Returns a random index into a collection.
        /// </summary>
        /// <param name="random">The random source.</param>
        /// <param name="count">The number of elements; must be positive.</param>
        /// <returns>A value from 0 to <paramref name="count"/> - 1.</returns>
        public static int NextIndex(this IRandomSource random, int count)
        {
            int index = (int)(random.NextFraction() * count);

            // Guards against a fraction that rounds up to the count.
            return index < count ? index : count - 1;
        }

        /// <summary>
        /// Returns 1 or -1 with equal probability, e.g. for the direction of a movement.
        /// </summary>
        /// <param name="random">The random source.</param>
        /// <returns>Either 1 or -1.</returns>
        public static float NextSign(this IRandomSource random) => random.NextFraction() < EvenChance ? 1f : -1f;
    }
}
