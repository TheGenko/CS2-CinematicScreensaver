namespace CinematicScreensaver.Core
{
    /// <summary>
    /// Conversions for settings that the user edits in percent.
    /// </summary>
    public static class Percentage
    {
        /// <summary>The percentage that corresponds to a fraction of one.</summary>
        public const float PercentPerUnit = 100f;

        /// <summary>
        /// Converts a percentage into a fraction, e.g. 50 into 0.5.
        /// </summary>
        /// <param name="percent">The value in percent.</param>
        /// <returns>The value as a fraction of one.</returns>
        public static float ToFraction(int percent) => percent / PercentPerUnit;
    }
}
