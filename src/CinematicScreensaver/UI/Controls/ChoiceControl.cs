using System;
using System.Collections.Generic;
using Colossal.UI.Binding;

namespace CinematicScreensaver.UI.Controls
{
    /// <summary>
    /// A dropdown that chooses one of several values, e.g. a visual style.
    /// </summary>
    internal sealed class ChoiceControl : PanelControl
    {
        private readonly Func<int> m_Get;
        private readonly Action<int> m_Set;
        private readonly int m_Default;
        private readonly IReadOnlyList<Option> m_Options;

        /// <summary>
        /// Creates a dropdown.
        /// </summary>
        /// <param name="id">The identifier, unique within the panel.</param>
        /// <param name="labelKey">The localization key of the label.</param>
        /// <param name="tooltipKey">The localization key of the tooltip, or <c>null</c> for none.</param>
        /// <param name="get">Reads the current value from the settings.</param>
        /// <param name="set">Writes a value to the settings. Only values of <paramref name="options"/> are passed.</param>
        /// <param name="defaultValue">The shipped default.</param>
        /// <param name="options">The values to choose from, in display order.</param>
        public ChoiceControl(
            string id,
            string labelKey,
            string? tooltipKey,
            Func<int> get,
            Action<int> set,
            int defaultValue,
            IReadOnlyList<Option> options)
            : base(id, labelKey, tooltipKey, null)
        {
            m_Get = get ?? throw new ArgumentNullException(nameof(get));
            m_Set = set ?? throw new ArgumentNullException(nameof(set));
            m_Default = defaultValue;
            m_Options = options ?? throw new ArgumentNullException(nameof(options));
        }

        /// <inheritdoc />
        public override bool IsAtDefault => m_Get() == m_Default;

        /// <inheritdoc />
        protected override string Kind => "choice";

        /// <summary>
        /// Chooses a value. Values that are not among the options are ignored.
        /// </summary>
        /// <param name="value">The value received from the UI module.</param>
        /// <returns><c>false</c> if the value is not an option.</returns>
        public bool TrySetValue(int value)
        {
            for (int i = 0; i < m_Options.Count; i++)
            {
                if (m_Options[i].Value == value)
                {
                    m_Set(value);
                    return true;
                }
            }

            return false;
        }

        /// <inheritdoc />
        public override void Reset() => m_Set(m_Default);

        /// <inheritdoc />
        protected override void WriteProperties(IJsonWriter writer)
        {
            writer.PropertyName("value");
            writer.Write(m_Get());
            writer.PropertyName("options");
            writer.ArrayBegin((uint)m_Options.Count);
            for (int i = 0; i < m_Options.Count; i++)
            {
                writer.TypeBegin(typeof(Option).FullName);
                writer.PropertyName("value");
                writer.Write(m_Options[i].Value);
                writer.PropertyName("labelKey");
                writer.Write(m_Options[i].LabelKey);
                writer.TypeEnd();
            }

            writer.ArrayEnd();
        }

        /// <summary>
        /// One value of a dropdown.
        /// </summary>
        public readonly struct Option
        {
            /// <summary>
            /// Creates an option.
            /// </summary>
            /// <param name="value">The value stored when the option is chosen.</param>
            /// <param name="labelKey">The localization key of the option's text.</param>
            public Option(int value, string labelKey)
            {
                Value = value;
                LabelKey = labelKey;
            }

            /// <summary>Gets the value stored when the option is chosen.</summary>
            public int Value { get; }

            /// <summary>Gets the localization key of the option's text.</summary>
            public string LabelKey { get; }
        }
    }
}
