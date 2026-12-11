using System;
using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Units;
using CinematicScreensaver.Localization;

namespace CinematicScreensaver.UI.Controls
{
    /// <summary>
    /// The unit a slider shows, and how its values convert between the stored and the displayed unit.
    /// </summary>
    internal abstract class SliderUnit
    {
        /// <summary>A plain number without unit, e.g. a count or a factor.</summary>
        public static readonly SliderUnit None = new FixedUnit(null);

        /// <summary>Percent.</summary>
        public static readonly SliderUnit Percent = new FixedUnit(LocaleKeys.UnitPercent);

        /// <summary>Seconds.</summary>
        public static readonly SliderUnit Seconds = new FixedUnit(LocaleKeys.UnitSeconds);

        /// <summary>Millimeters.</summary>
        public static readonly SliderUnit Millimeters = new FixedUnit(LocaleKeys.UnitMillimeters);

        /// <summary>Degrees per second.</summary>
        public static readonly SliderUnit DegreesPerSecond = new FixedUnit(LocaleKeys.UnitDegreesPerSecond);

        /// <summary>
        /// Gets the localization key of the displayed unit, or <c>null</c> for a plain number.
        /// </summary>
        public abstract string? UnitKey { get; }

        /// <summary>
        /// Returns a speed unit that shows stored kilometers per hour in the game's current unit system.
        /// </summary>
        /// <param name="currentUnit">Returns the speed unit the game currently uses.</param>
        /// <returns>The unit for speed sliders.</returns>
        public static SliderUnit Speed(Func<SpeedUnit> currentUnit) => new SpeedSliderUnit(currentUnit);

        /// <summary>
        /// Converts a stored value into the displayed unit.
        /// </summary>
        /// <param name="value">The stored value.</param>
        /// <returns>The value to show.</returns>
        public virtual float ToDisplay(float value) => value;

        /// <summary>
        /// Converts a value entered by the user into the stored unit.
        /// </summary>
        /// <param name="value">The entered value.</param>
        /// <returns>The value to store.</returns>
        public virtual float FromDisplay(float value) => value;

        /// <summary>
        /// Converts the allowed stored values into the slider's range.
        /// </summary>
        /// <param name="limits">The allowed stored values.</param>
        /// <param name="fractionDigits">The number of decimal places the slider offers.</param>
        /// <returns>The slider's range in the displayed unit.</returns>
        public virtual FloatRange ToDisplay(FloatRange limits, int fractionDigits) => limits;

        private sealed class FixedUnit : SliderUnit
        {
            private readonly string? m_UnitKey;

            public FixedUnit(string? unitKey)
            {
                m_UnitKey = unitKey;
            }

            public override string? UnitKey => m_UnitKey;
        }

        private sealed class SpeedSliderUnit : SliderUnit
        {
            private readonly Func<SpeedUnit> m_CurrentUnit;

            public SpeedSliderUnit(Func<SpeedUnit> currentUnit)
            {
                m_CurrentUnit = currentUnit ?? throw new ArgumentNullException(nameof(currentUnit));
            }

            public override string UnitKey =>
                m_CurrentUnit() == SpeedUnit.MilesPerHour ? LocaleKeys.UnitMilesPerHour : LocaleKeys.UnitKilometersPerHour;

            public override float ToDisplay(float value) => SpeedConversion.ToDisplay(value, m_CurrentUnit());

            public override float FromDisplay(float value) => SpeedConversion.FromDisplay(value, m_CurrentUnit());

            public override FloatRange ToDisplay(FloatRange limits, int fractionDigits) =>
                SpeedConversion.ToDisplay(limits, m_CurrentUnit(), fractionDigits);
        }
    }
}
