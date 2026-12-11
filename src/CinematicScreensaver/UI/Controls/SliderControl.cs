using System;
using CinematicScreensaver.Core;
using Colossal.UI.Binding;

namespace CinematicScreensaver.UI.Controls
{
    /// <summary>
    /// A slider for a number. Its value, limits and unit are written in the displayed unit, e.g. miles per hour for a
    /// speed stored in kilometers per hour.
    /// </summary>
    internal sealed class SliderControl : PanelControl
    {
        private readonly Func<float> m_Get;
        private readonly Action<float> m_Set;
        private readonly float m_Default;
        private readonly FloatRange m_Limits;
        private readonly int m_FractionDigits;
        private readonly SliderUnit m_Unit;

        /// <summary>
        /// Creates a slider for a decimal setting.
        /// </summary>
        /// <param name="id">The identifier, unique within the panel.</param>
        /// <param name="labelKey">The localization key of the label.</param>
        /// <param name="tooltipKey">The localization key of the tooltip, or <c>null</c> for none.</param>
        /// <param name="get">Reads the stored value from the settings.</param>
        /// <param name="set">Writes a new stored value to the settings, which clamp it.</param>
        /// <param name="defaultValue">The shipped default, in the stored unit.</param>
        /// <param name="limits">The allowed values, in the stored unit.</param>
        /// <param name="fractionDigits">The number of decimal places the slider offers; 0 for whole numbers.</param>
        /// <param name="unit">The displayed unit.</param>
        public SliderControl(
            string id,
            string labelKey,
            string? tooltipKey,
            Func<float> get,
            Action<float> set,
            float defaultValue,
            FloatRange limits,
            int fractionDigits,
            SliderUnit unit)
            : base(id, labelKey, tooltipKey, null)
        {
            if (fractionDigits < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(fractionDigits), fractionDigits, "Must not be negative.");
            }

            m_Get = get ?? throw new ArgumentNullException(nameof(get));
            m_Set = set ?? throw new ArgumentNullException(nameof(set));
            m_Default = defaultValue;
            m_Limits = limits;
            m_FractionDigits = fractionDigits;
            m_Unit = unit ?? throw new ArgumentNullException(nameof(unit));
        }

        /// <inheritdoc />
        public override bool IsAtDefault => m_Get().Equals(m_Default);

        /// <inheritdoc />
        protected override string Kind => "slider";

        /// <summary>
        /// Creates a slider for a whole-number setting.
        /// </summary>
        /// <param name="id">The identifier, unique within the panel.</param>
        /// <param name="labelKey">The localization key of the label.</param>
        /// <param name="tooltipKey">The localization key of the tooltip, or <c>null</c> for none.</param>
        /// <param name="get">Reads the stored value from the settings.</param>
        /// <param name="set">Writes a new stored value to the settings, which clamp it.</param>
        /// <param name="defaultValue">The shipped default.</param>
        /// <param name="limits">The allowed values.</param>
        /// <param name="unit">The displayed unit.</param>
        /// <returns>The slider.</returns>
        public static SliderControl ForWholeNumber(
            string id,
            string labelKey,
            string? tooltipKey,
            Func<int> get,
            Action<int> set,
            int defaultValue,
            IntRange limits,
            SliderUnit unit)
        {
            if (get == null)
            {
                throw new ArgumentNullException(nameof(get));
            }

            if (set == null)
            {
                throw new ArgumentNullException(nameof(set));
            }

            return new SliderControl(
                id,
                labelKey,
                tooltipKey,
                () => get(),
                value => set((int)Math.Round(value, MidpointRounding.AwayFromZero)),
                defaultValue,
                new FloatRange(limits.Min, limits.Max),
                fractionDigits: 0,
                unit);
        }

        /// <summary>
        /// Stores a value the user has chosen on the slider.
        /// </summary>
        /// <param name="displayedValue">The value in the displayed unit.</param>
        public void SetDisplayedValue(float displayedValue) => m_Set(m_Unit.FromDisplay(displayedValue));

        /// <inheritdoc />
        public override void Reset() => m_Set(m_Default);

        /// <inheritdoc />
        protected override void WriteProperties(IJsonWriter writer)
        {
            FloatRange displayedLimits = m_Unit.ToDisplay(m_Limits, m_FractionDigits);
            writer.PropertyName("value");
            writer.Write(m_Unit.ToDisplay(m_Get()));
            writer.PropertyName("min");
            writer.Write(displayedLimits.Min);
            writer.PropertyName("max");
            writer.Write(displayedLimits.Max);
            writer.PropertyName("fractionDigits");
            writer.Write(m_FractionDigits);
            writer.PropertyName("unitKey");
            WriteNullable(writer, m_Unit.UnitKey);
        }
    }
}
