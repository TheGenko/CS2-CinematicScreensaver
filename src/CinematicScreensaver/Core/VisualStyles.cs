using System.Collections.Generic;

namespace CinematicScreensaver.Core
{
    /// <summary>
    /// Helpers for working with the set of visual styles.
    /// </summary>
    public static class VisualStyles
    {
        private static readonly VisualStyle[] s_Choices =
        {
            VisualStyle.None,
            VisualStyle.Miniature,
        };

        private static readonly VisualStyle[] s_Styles =
        {
            VisualStyle.Miniature,
        };

        /// <summary>
        /// Gets everything that can be chosen for a place, starting with <see cref="VisualStyle.None"/>.
        /// </summary>
        /// <remarks>Backed by a cached array, so iterating it does not allocate.</remarks>
        public static IReadOnlyList<VisualStyle> Choices => s_Choices;

        /// <summary>
        /// Gets the actual styles in display order, without <see cref="VisualStyle.None"/>.
        /// </summary>
        /// <remarks>Backed by a cached array, so iterating it does not allocate.</remarks>
        public static IReadOnlyList<VisualStyle> All => s_Styles;

        /// <summary>
        /// Returns whether <paramref name="value"/> is the numeric value of a known choice.
        /// </summary>
        /// <param name="value">A number received from outside, e.g. from the UI module or a settings file.</param>
        /// <param name="style">The matching style, if any.</param>
        /// <returns><c>true</c> if a choice with this value exists.</returns>
        public static bool TryFromValue(int value, out VisualStyle style)
        {
            foreach (VisualStyle candidate in s_Choices)
            {
                if ((int)candidate == value)
                {
                    style = candidate;
                    return true;
                }
            }

            style = VisualStyle.None;
            return false;
        }

        /// <summary>
        /// Returns whether a style keeps a shot type out of the screensaver. The miniature style excludes the street
        /// drive: its fast, low view towards the horizon is the opposite of a photo of a model.
        /// </summary>
        /// <param name="style">The style applied to the screensaver.</param>
        /// <param name="type">The shot type.</param>
        /// <returns><c>true</c> if the shot type is skipped while <paramref name="style"/> is applied.</returns>
        public static bool Excludes(VisualStyle style, ShotType type) =>
            style == VisualStyle.Miniature && type == ShotType.StreetDrive;
    }
}
