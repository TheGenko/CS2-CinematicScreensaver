using System;
using System.Collections.Generic;
using CinematicScreensaver.Core;
using CinematicScreensaver.Localization;
using Colossal.UI.Binding;

namespace CinematicScreensaver.UI.Controls
{
    /// <summary>
    /// The entry of one visual style in the panel: a collapsible group with all of the style's settings, marked with
    /// the places where the style is applied.
    /// </summary>
    internal sealed class StyleControl : GroupControl
    {
        private readonly VisualStyle m_Style;
        private readonly Func<VisualStyle> m_StyleInGame;
        private readonly Func<VisualStyle> m_StyleInScreensaver;

        /// <summary>
        /// Creates the entry of a style.
        /// </summary>
        /// <param name="style">The style.</param>
        /// <param name="styleInGame">Returns the style currently applied in the game.</param>
        /// <param name="styleInScreensaver">Returns the style currently applied in the screensaver.</param>
        /// <param name="children">The style's settings.</param>
        public StyleControl(
            VisualStyle style,
            Func<VisualStyle> styleInGame,
            Func<VisualStyle> styleInScreensaver,
            IReadOnlyList<PanelControl> children)
            : base(IdOf(style), LocaleKeys.StyleName(style), LocaleKeys.StyleDescription(style), children)
        {
            m_Style = style;
            m_StyleInGame = styleInGame ?? throw new ArgumentNullException(nameof(styleInGame));
            m_StyleInScreensaver = styleInScreensaver ?? throw new ArgumentNullException(nameof(styleInScreensaver));
        }

        /// <inheritdoc />
        protected override string Kind => "style";

        /// <summary>
        /// Returns the identifier of a style's entry.
        /// </summary>
        /// <param name="style">The style.</param>
        /// <returns>An identifier of the form <c>style.Miniature</c>.</returns>
        public static string IdOf(VisualStyle style) => "style." + style;

        /// <inheritdoc />
        protected override void WriteProperties(IJsonWriter writer)
        {
            writer.PropertyName("style");
            writer.Write((int)m_Style);
            writer.PropertyName("activeInGame");
            writer.Write(m_StyleInGame() == m_Style);
            writer.PropertyName("activeInScreensaver");
            writer.Write(m_StyleInScreensaver() == m_Style);
        }
    }
}
