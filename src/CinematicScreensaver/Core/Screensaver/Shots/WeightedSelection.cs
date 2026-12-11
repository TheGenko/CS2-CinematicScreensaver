using System.Collections.Generic;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Weighted random choice, e.g. among shot types or road sections.
    /// </summary>
    public static class WeightedSelection
    {
        /// <summary>The factor that leaves a weight unchanged.</summary>
        public const float NeutralWeightFactor = 1f;

        /// <summary>
        /// Chooses an index with a probability proportional to its weight, given the running totals of the weights.
        /// Each choice is a binary search, so long lists that are picked from several times stay cheap.
        /// </summary>
        /// <param name="runningTotals">
        /// For each index, the sum of the weights up to and including it; never decreasing. An index whose total equals
        /// the one before it has no weight and never wins.
        /// </param>
        /// <param name="fraction">A random number from 0 (inclusive) to 1 (exclusive).</param>
        /// <returns>The chosen index, or -1 if the list is empty or the weights add up to zero.</returns>
        public static int SelectIndexFromRunningTotals(IReadOnlyList<double> runningTotals, float fraction)
        {
            if (runningTotals.Count == 0 || runningTotals[runningTotals.Count - 1] <= 0d)
            {
                return -1;
            }

            // The first index whose running total lies beyond the point owns the slice the point falls into.
            double point = fraction * runningTotals[runningTotals.Count - 1];
            int low = 0;
            int high = runningTotals.Count - 1;
            while (low < high)
            {
                int middle = low + ((high - low) / 2);
                if (runningTotals[middle] > point)
                {
                    high = middle;
                }
                else
                {
                    low = middle + 1;
                }
            }

            return low;
        }
    }
}
