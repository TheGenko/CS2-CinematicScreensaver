using System;

namespace CinematicScreensaver.Core.Miniature
{
    /// <summary>
    /// Thins out the atmospheric haze. Haze that grows with distance tells the eye that a scene is large; a model on
    /// a table has none.
    /// </summary>
    /// <remarks>
    /// The render pipeline's fog is described by its mean free path: the distance a ray of light travels on average
    /// before it hits a fog particle. The fog density is inversely proportional to it, so reducing the density by a
    /// fraction means dividing the mean free path by the remaining fraction.
    /// </remarks>
    public static class HazeReduction
    {
        /// <summary>
        /// The largest reduction. A complete reduction would need an infinite mean free path; 95 % already lengthens it
        /// twentyfold.
        /// </summary>
        public const float MaxReductionFraction = 0.95f;

        /// <summary>
        /// Returns the mean free path that thins the game's current fog by a fraction.
        /// </summary>
        /// <param name="gameMeanFreePathMeters">The mean free path the game currently uses (weather dependent).</param>
        /// <param name="reductionFraction">
        /// How much of the fog to remove, from 0 (none) to <see cref="MaxReductionFraction"/>; clamped.
        /// </param>
        /// <returns>The lengthened mean free path in meters.</returns>
        public static float MeanFreePathMeters(float gameMeanFreePathMeters, float reductionFraction)
        {
            float reduction = float.IsNaN(reductionFraction)
                ? 0f
                : Math.Max(0f, Math.Min(MaxReductionFraction, reductionFraction));
            return gameMeanFreePathMeters / (1f - reduction);
        }
    }
}
