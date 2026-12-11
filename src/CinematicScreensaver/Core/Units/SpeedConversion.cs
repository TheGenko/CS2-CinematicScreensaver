using System;

namespace CinematicScreensaver.Core.Units
{
    /// <summary>
    /// Converts speeds between the stored unit (kilometers per hour), the unit shown to the player and the meters per
    /// second the shots move at.
    /// </summary>
    /// <remarks>
    /// Settings always keep kilometers per hour, so switching the game's unit system never changes a stored value.
    /// Only what the player sees and enters is converted.
    /// </remarks>
    public static class SpeedConversion
    {
        /// <summary>The length of an international mile in kilometers.</summary>
        public const float KilometersPerMile = 1.609344f;

        /// <summary>Converts a speed in kilometers per hour to meters per second.</summary>
        public const float MetersPerSecondPerKilometerPerHour = 1f / 3.6f;

        /// <summary>
        /// How far a converted bound may lie beyond a whole display step and still count as on it. Absorbs the
        /// rounding error of the conversion, e.g. 160.9344 km/h, which should be exactly 100 mph.
        /// </summary>
        private const double StepTolerance = 1e-3;

        /// <summary>
        /// Converts a stored speed into the display unit.
        /// </summary>
        /// <param name="kilometersPerHour">The stored speed.</param>
        /// <param name="unit">The unit shown to the player.</param>
        /// <returns>The speed in <paramref name="unit"/>.</returns>
        public static float ToDisplay(float kilometersPerHour, SpeedUnit unit) =>
            unit == SpeedUnit.MilesPerHour ? kilometersPerHour / KilometersPerMile : kilometersPerHour;

        /// <summary>
        /// Converts a speed entered by the player into the stored unit.
        /// </summary>
        /// <param name="value">The speed in <paramref name="unit"/>.</param>
        /// <param name="unit">The unit shown to the player.</param>
        /// <returns>The speed in kilometers per hour.</returns>
        public static float FromDisplay(float value, SpeedUnit unit) =>
            unit == SpeedUnit.MilesPerHour ? value * KilometersPerMile : value;

        /// <summary>
        /// Converts the allowed speeds into the display unit, with both bounds moved inwards to the slider's precision,
        /// so that every value the slider offers converts back into the allowed range.
        /// </summary>
        /// <param name="kilometersPerHour">The allowed stored speeds.</param>
        /// <param name="unit">The unit shown to the player.</param>
        /// <param name="fractionDigits">The number of decimal places the slider offers.</param>
        /// <returns>The slider's range in <paramref name="unit"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="fractionDigits"/> is negative.</exception>
        public static FloatRange ToDisplay(FloatRange kilometersPerHour, SpeedUnit unit, int fractionDigits)
        {
            if (fractionDigits < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(fractionDigits), fractionDigits, "Must not be negative.");
            }

            double step = Math.Pow(10, -fractionDigits);
            double min = Math.Ceiling((ToDisplay(kilometersPerHour.Min, unit) / step) - StepTolerance) * step;
            double max = Math.Floor((ToDisplay(kilometersPerHour.Max, unit) / step) + StepTolerance) * step;

            // A range narrower than one step has no step inside; keep its lower bound rather than inverting it.
            return new FloatRange((float)min, (float)Math.Max(min, max));
        }
    }
}
