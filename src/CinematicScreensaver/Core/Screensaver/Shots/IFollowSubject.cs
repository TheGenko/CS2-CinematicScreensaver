namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// A moving subject a shot follows, e.g. a vehicle or a citizen of the city.
    /// </summary>
    public interface IFollowSubject
    {
        /// <summary>
        /// Reads where the subject is now. Called once per frame while the shot runs.
        /// </summary>
        /// <param name="state">The subject's current state, if it can still be seen.</param>
        /// <returns>
        /// <c>false</c> if the subject has disappeared from the city's surface, e.g. it has arrived in a building, has
        /// parked or no longer exists.
        /// </returns>
        bool TryGetState(out SubjectState state);
    }
}
