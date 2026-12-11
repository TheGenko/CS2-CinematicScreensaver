using System.Collections.Generic;
using Colossal.UI.Binding;

namespace CinematicScreensaver.UI.Controls
{
    /// <summary>
    /// A collapsible group of controls, e.g. "Advanced". It has no value of its own: it is at its default when
    /// everything below it is, and its reset resets everything below it.
    /// </summary>
    internal class GroupControl : PanelControl
    {
        /// <summary>
        /// Creates a group.
        /// </summary>
        /// <param name="id">The identifier, unique within the panel.</param>
        /// <param name="labelKey">The localization key of the group's title.</param>
        /// <param name="tooltipKey">The localization key of the tooltip, or <c>null</c> for none.</param>
        /// <param name="children">The controls in the group.</param>
        public GroupControl(string id, string labelKey, string? tooltipKey, IReadOnlyList<PanelControl> children)
            : base(id, labelKey, tooltipKey, children)
        {
        }

        /// <inheritdoc />
        public override bool IsAtDefault => AreAtDefault(Children);

        /// <inheritdoc />
        protected override string Kind => "group";

        /// <inheritdoc />
        public override void Reset() => ResetAll(Children);

        /// <inheritdoc />
        protected override void WriteProperties(IJsonWriter writer)
        {
        }
    }
}
