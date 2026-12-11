using System.Collections.Generic;

namespace CinematicScreensaver.Core
{
    /// <summary>
    /// Helpers for working with the set of shot types.
    /// </summary>
    public static class ShotTypes
    {
        private static readonly ShotType[] s_All =
        {
            ShotType.Flyover,
            ShotType.Orbit,
            ShotType.FollowVehicle,
            ShotType.FollowCitizen,
            ShotType.StreetDrive,
        };

        /// <summary>
        /// Gets all shot types in display order.
        /// </summary>
        /// <remarks>Backed by a cached array, so iterating it does not allocate.</remarks>
        public static IReadOnlyList<ShotType> All => s_All;

        /// <summary>
        /// Returns whether <paramref name="value"/> is the numeric value of a known shot type.
        /// </summary>
        /// <param name="value">A number received from outside, e.g. from the UI module.</param>
        /// <param name="type">The matching shot type, if any.</param>
        /// <returns><c>true</c> if a shot type with this value exists.</returns>
        public static bool TryFromValue(int value, out ShotType type)
        {
            foreach (ShotType candidate in s_All)
            {
                if ((int)candidate == value)
                {
                    type = candidate;
                    return true;
                }
            }

            type = default;
            return false;
        }

        /// <summary>
        /// Returns whether at least one shot type in <paramref name="settings"/> can be chosen.
        /// </summary>
        /// <param name="settings">The configuration of all shot types.</param>
        /// <param name="screensaverStyle">The visual style applied to the screensaver, which may exclude shot types.</param>
        /// <returns><c>true</c> if the screensaver has something to show.</returns>
        public static bool AnySelectable(IEnumerable<ShotTypeSetting> settings, VisualStyle screensaverStyle)
        {
            foreach (ShotTypeSetting setting in settings)
            {
                if (setting.IsSelectable && !VisualStyles.Excludes(screensaverStyle, setting.Type))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
