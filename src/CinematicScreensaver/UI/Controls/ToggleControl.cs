using System;
using System.Collections.Generic;
using Colossal.UI.Binding;

namespace CinematicScreensaver.UI.Controls
{
    /// <summary>
    /// A checkbox. Its children are the settings that belong to it; the panel shows them only while it is ticked.
    /// </summary>
    internal sealed class ToggleControl : PanelControl
    {
        private readonly Func<bool> m_Get;
        private readonly Action<bool> m_Set;
        private readonly bool m_Default;

        /// <summary>
        /// Creates a checkbox.
        /// </summary>
        /// <param name="id">The identifier, unique within the panel.</param>
        /// <param name="labelKey">The localization key of the label.</param>
        /// <param name="tooltipKey">The localization key of the tooltip, or <c>null</c> for none.</param>
        /// <param name="get">Reads the current value from the settings.</param>
        /// <param name="set">Writes a new value to the settings.</param>
        /// <param name="defaultValue">The shipped default.</param>
        /// <param name="children">The settings that belong to the checkbox, or <c>null</c> for none.</param>
        public ToggleControl(
            string id,
            string labelKey,
            string? tooltipKey,
            Func<bool> get,
            Action<bool> set,
            bool defaultValue,
            IReadOnlyList<PanelControl>? children = null)
            : base(id, labelKey, tooltipKey, children)
        {
            m_Get = get ?? throw new ArgumentNullException(nameof(get));
            m_Set = set ?? throw new ArgumentNullException(nameof(set));
            m_Default = defaultValue;
        }

        /// <inheritdoc />
        public override bool IsAtDefault => m_Get() == m_Default;

        /// <inheritdoc />
        protected override string Kind => "toggle";

        /// <summary>
        /// Ticks or unticks the checkbox.
        /// </summary>
        /// <param name="value">The new value.</param>
        public void SetValue(bool value) => m_Set(value);

        /// <inheritdoc />
        /// <remarks>Only the checkbox itself; the settings below it keep their values.</remarks>
        public override void Reset() => m_Set(m_Default);

        /// <inheritdoc />
        protected override void WriteProperties(IJsonWriter writer)
        {
            writer.PropertyName("value");
            writer.Write(m_Get());
        }
    }
}
