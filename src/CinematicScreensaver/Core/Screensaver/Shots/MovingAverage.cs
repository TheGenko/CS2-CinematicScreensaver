using System;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Smooths a series of equally spaced values by averaging each with its neighbors.
    /// </summary>
    public static class MovingAverage
    {
        /// <summary>
        /// Returns the series averaged over a window around each value. Near the ends the window shrinks to the values
        /// that exist.
        /// </summary>
        /// <param name="values">The values to smooth.</param>
        /// <param name="halfWidth">How many values before and after each value are averaged with it; 0 copies the series.</param>
        /// <returns>A new array with the smoothed values.</returns>
        public static float[] Apply(float[] values, int halfWidth)
        {
            if (values == null)
            {
                throw new ArgumentNullException(nameof(values));
            }

            if (halfWidth < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(halfWidth), halfWidth, "The window cannot be negative.");
            }

            // Prefix sums in double precision make every window cost the same and keep long series accurate.
            var sums = new double[values.Length + 1];
            for (int i = 0; i < values.Length; i++)
            {
                sums[i + 1] = sums[i] + values[i];
            }

            var result = new float[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                int first = Math.Max(0, i - halfWidth);
                int last = Math.Min(values.Length - 1, i + halfWidth);
                result[i] = (float)((sums[last + 1] - sums[first]) / (last - first + 1));
            }

            return result;
        }

        /// <summary>
        /// Smooths a series twice with the same window. The result equals one pass with a triangular window of twice
        /// the width: sharp corners become gradual, and small wiggles disappear almost completely.
        /// </summary>
        /// <param name="values">The values to smooth.</param>
        /// <param name="halfWidth">The half width of each pass.</param>
        /// <returns>A new array with the smoothed values.</returns>
        public static float[] ApplyTwice(float[] values, int halfWidth) => Apply(Apply(values, halfWidth), halfWidth);
    }
}
