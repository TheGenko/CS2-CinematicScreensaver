namespace CinematicScreensaver.Core.Screensaver
{
    /// <summary>
    /// A source of random numbers for the screensaver's choices (shot type, target, perspective).
    /// </summary>
    /// <remarks>
    /// Kept behind an interface so the choices can be tested with predetermined numbers.
    /// </remarks>
    public interface IRandomSource
    {
        /// <summary>
        /// Returns the next random number.
        /// </summary>
        /// <returns>A number that is at least 0 and less than 1.</returns>
        float NextFraction();
    }
}
