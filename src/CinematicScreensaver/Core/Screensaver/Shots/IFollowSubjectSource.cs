namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Provides moving subjects for follow shots, e.g. the vehicles or the citizens out in the city.
    /// </summary>
    public interface IFollowSubjectSource
    {
        /// <summary>
        /// Returns whether there is anything to pick from at the moment.
        /// </summary>
        /// <returns><c>true</c> if <see cref="TryPickSubject"/> can succeed.</returns>
        bool HasSubjects();

        /// <summary>
        /// Picks a subject at random, each with the same probability.
        /// </summary>
        /// <param name="random">The random source to pick with.</param>
        /// <param name="subject">The picked subject.</param>
        /// <returns><c>false</c> if there is nothing to pick from.</returns>
        bool TryPickSubject(IRandomSource random, out IFollowSubject? subject);
    }
}
