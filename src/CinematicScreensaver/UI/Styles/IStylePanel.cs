using System.Collections.Generic;
using CinematicScreensaver.Core;
using CinematicScreensaver.UI.Controls;

namespace CinematicScreensaver.UI.Styles
{
    /// <summary>
    /// Provides the panel controls of one visual style. Each style has its own implementation, so adding a style does
    /// not change the panel or the other styles.
    /// </summary>
    internal interface IStylePanel
    {
        /// <summary>Gets the style whose settings are provided.</summary>
        VisualStyle Style { get; }

        /// <summary>
        /// Creates the controls of the style's settings, shown inside the style's entry in the panel.
        /// </summary>
        /// <returns>The controls in display order.</returns>
        IReadOnlyList<PanelControl> CreateControls();
    }
}
