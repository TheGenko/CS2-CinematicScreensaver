namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Provides subjects for shots, e.g. the buildings of the city.
    /// </summary>
    public interface IShotTargetSource
    {
        /// <summary>
        /// Returns whether there is anything to pick from at the moment.
        /// </summary>
        /// <returns><c>true</c> if <see cref="TryPickTarget"/> can succeed.</returns>
        bool HasTargets();

        /// <summary>
        /// Picks a subject at random, each with the same probability.
        /// </summary>
        /// <param name="random">The random source to pick with.</param>
        /// <param name="target">The picked subject.</param>
        /// <returns><c>false</c> if there is nothing to pick from.</returns>
        bool TryPickTarget(IRandomSource random, out ShotTarget target);
    }
}
