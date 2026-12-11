using System;
using System.Collections.Generic;
using Colossal.UI.Binding;

namespace CinematicScreensaver.UI.Controls
{
    /// <summary>
    /// A control of the mod's panel, described for the UI module: what it shows, its current value, its default and the
    /// controls below it.
    /// </summary>
    /// <remarks>
    /// The UI module draws every control with one generic renderer and identifies it by <see cref="Id"/> when the user
    /// changes or resets it. Values are read from the settings whenever the control is written, so a binding only
    /// needs to be told to update.
    /// </remarks>
    internal abstract class PanelControl : IJsonWritable
    {
        private Func<string?>? m_Hint;

        /// <summary>
        /// Initializes the parts every control has.
        /// </summary>
        /// <param name="id">The identifier, unique within the panel.</param>
        /// <param name="labelKey">The localization key of the label.</param>
        /// <param name="tooltipKey">The localization key of the tooltip, or <c>null</c> for none.</param>
        /// <param name="children">The controls shown below this one, or <c>null</c> for none.</param>
        protected PanelControl(string id, string labelKey, string? tooltipKey, IReadOnlyList<PanelControl>? children)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            LabelKey = labelKey ?? throw new ArgumentNullException(nameof(labelKey));
            TooltipKey = tooltipKey;
            Children = children ?? Array.Empty<PanelControl>();
        }

        /// <summary>Gets the identifier, unique within the panel.</summary>
        public string Id { get; }

        /// <summary>Gets the localization key of the label.</summary>
        public string LabelKey { get; }

        /// <summary>Gets the localization key of the tooltip, or <c>null</c> for none.</summary>
        public string? TooltipKey { get; }

        /// <summary>Gets the controls shown below this one.</summary>
        public IReadOnlyList<PanelControl> Children { get; }

        /// <summary>
        /// Gets whether the control's own value equals its default. Groups compare everything below them.
        /// </summary>
        public abstract bool IsAtDefault { get; }

        /// <summary>
        /// Gets the kind of control, which tells the UI module how to draw it.
        /// </summary>
        protected abstract string Kind { get; }

        /// <summary>
        /// Adds a hint that is shown with the control while it applies, e.g. why a shot type is skipped.
        /// </summary>
        /// <param name="hint">Returns the localization key of the hint, or <c>null</c> while there is none.</param>
        /// <returns>This control, for chaining.</returns>
        public PanelControl WithHint(Func<string?> hint)
        {
            m_Hint = hint ?? throw new ArgumentNullException(nameof(hint));
            return this;
        }

        /// <summary>
        /// Returns the control's own value to its default. Groups reset everything below them.
        /// </summary>
        public abstract void Reset();

        /// <inheritdoc />
        public void Write(IJsonWriter writer)
        {
            writer.TypeBegin(GetType().FullName);
            writer.PropertyName("kind");
            writer.Write(Kind);
            writer.PropertyName("id");
            writer.Write(Id);
            writer.PropertyName("labelKey");
            writer.Write(LabelKey);
            writer.PropertyName("tooltipKey");
            WriteNullable(writer, TooltipKey);
            writer.PropertyName("hintKey");
            WriteNullable(writer, m_Hint?.Invoke());
            writer.PropertyName("isDefault");
            writer.Write(IsAtDefault);
            WriteProperties(writer);
            writer.PropertyName("children");
            WriteAll(writer, Children);
            writer.TypeEnd();
        }

        /// <summary>
        /// Writes a list of controls as a JSON array.
        /// </summary>
        /// <param name="writer">The JSON writer.</param>
        /// <param name="controls">The controls to write.</param>
        public static void WriteAll(IJsonWriter writer, IReadOnlyList<PanelControl> controls)
        {
            writer.ArrayBegin((uint)controls.Count);
            for (int i = 0; i < controls.Count; i++)
            {
                controls[i].Write(writer);
            }

            writer.ArrayEnd();
        }

        /// <summary>
        /// Writes the properties specific to the kind of control, e.g. its value and limits.
        /// </summary>
        /// <param name="writer">The JSON writer, positioned inside the control's object.</param>
        protected abstract void WriteProperties(IJsonWriter writer);

        /// <summary>
        /// Writes a string that may be missing.
        /// </summary>
        /// <param name="writer">The JSON writer.</param>
        /// <param name="value">The string, or <c>null</c>.</param>
        protected static void WriteNullable(IJsonWriter writer, string? value)
        {
            if (value == null)
            {
                writer.WriteNull();
            }
            else
            {
                writer.Write(value);
            }
        }

        /// <summary>
        /// Returns whether every control in <paramref name="controls"/> and everything below them is at its default.
        /// </summary>
        /// <param name="controls">The controls to check.</param>
        /// <returns><c>true</c> if nothing differs from its default.</returns>
        public static bool AreAtDefault(IReadOnlyList<PanelControl> controls)
        {
            for (int i = 0; i < controls.Count; i++)
            {
                if (!controls[i].IsAtDefault || !AreAtDefault(controls[i].Children))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Resets every control in <paramref name="controls"/> and everything below them.
        /// </summary>
        /// <param name="controls">The controls to reset.</param>
        protected static void ResetAll(IReadOnlyList<PanelControl> controls)
        {
            for (int i = 0; i < controls.Count; i++)
            {
                controls[i].Reset();
                ResetAll(controls[i].Children);
            }
        }
    }
}
