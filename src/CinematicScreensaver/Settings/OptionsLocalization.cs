using System.Collections.Generic;
using CinematicScreensaver.Core.Screensaver;
using CinematicScreensaver.Localization;

namespace CinematicScreensaver.Settings
{
    /// <summary>
    /// Makes the mod's translations available under the localization ids the game uses for the options page.
    /// </summary>
    /// <remarks>
    /// The game derives the ids of the options page from the type and property names of the settings. The translation
    /// tables use the mod's own stable keys instead; this class maps one onto the other, so property names are checked
    /// by the compiler and the tables stay free of game types.
    /// </remarks>
    internal static class OptionsLocalization
    {
        /// <summary>Every option on the page with the translation keys of its label and description.</summary>
        private static readonly (string Property, string LabelKey, string DescriptionKey)[] s_Options =
        {
            (
                nameof(ModSettings.FollowShotsWhilePaused),
                LocaleKeys.OptionsFollowShotsWhilePaused,
                LocaleKeys.OptionsFollowShotsWhilePausedDescription
            ),
            (
                nameof(ModSettings.ScreensaverExitInput),
                LocaleKeys.OptionsScreensaverExitInput,
                LocaleKeys.OptionsScreensaverExitInputDescription
            ),
            (
                nameof(ModSettings.KeepStyleInPhotoMode),
                LocaleKeys.OptionsKeepStyleInPhotoMode,
                LocaleKeys.OptionsKeepStyleInPhotoModeDescription
            ),
            (nameof(ModSettings.ResetOptions), LocaleKeys.ResetButton, LocaleKeys.OptionsResetDescription),
        };

        /// <summary>
        /// Returns a copy of a translation table that additionally contains the entries of the options page.
        /// </summary>
        /// <param name="settings">The settings shown on the options page.</param>
        /// <param name="translations">A translation table from <see cref="Translations"/>.</param>
        /// <returns>A new table with the original entries and those of the options page.</returns>
        public static IReadOnlyDictionary<string, string> WithOptionsEntries(
            ModSettings settings,
            IReadOnlyDictionary<string, string> translations)
        {
            var result = new Dictionary<string, string>(translations.Count);
            foreach (KeyValuePair<string, string> entry in translations)
            {
                result[entry.Key] = entry.Value;
            }

            foreach (KeyValuePair<string, string> alias in GetOptionsIds(settings))
            {
                if (translations.TryGetValue(alias.Value, out string text))
                {
                    result[alias.Key] = text;
                }
                else
                {
                    ModLog.Logger.WarnFormat("No translation for '{0}' on the options page.", alias.Value);
                }
            }

            return result;
        }

        /// <summary>
        /// Pairs each id of the options page with the key of its translation.
        /// </summary>
        private static IEnumerable<KeyValuePair<string, string>> GetOptionsIds(ModSettings settings)
        {
            yield return Pair(settings.GetSettingsLocaleID(), LocaleKeys.PanelTitle);
            yield return Pair(settings.GetOptionTabLocaleID(ModSettings.OptionsTab), LocaleKeys.OptionsTab);
            yield return Pair(
                settings.GetOptionGroupLocaleID(ModSettings.ScreensaverGroup), LocaleKeys.OptionsScreensaverGroup);
            yield return Pair(
                settings.GetOptionGroupLocaleID(ModSettings.VisualStyleGroup), LocaleKeys.OptionsVisualStyleGroup);
            yield return Pair(settings.GetOptionGroupLocaleID(ModSettings.ResetGroup), LocaleKeys.ResetConfirmTitle);

            foreach ((string property, string labelKey, string descriptionKey) in s_Options)
            {
                yield return Pair(settings.GetOptionLabelLocaleID(property), labelKey);
                yield return Pair(settings.GetOptionDescLocaleID(property), descriptionKey);
            }

            yield return Pair(
                settings.GetOptionWarningLocaleID(nameof(ModSettings.ResetOptions)),
                LocaleKeys.OptionsResetConfirmMessage);
            yield return Pair(
                settings.GetEnumValueLocaleID(ScreensaverExitInput.EscapeOnly),
                LocaleKeys.OptionsScreensaverExitInputEscapeOnly);
            yield return Pair(
                settings.GetEnumValueLocaleID(ScreensaverExitInput.Keyboard),
                LocaleKeys.OptionsScreensaverExitInputKeyboard);
            yield return Pair(
                settings.GetEnumValueLocaleID(ScreensaverExitInput.Mouse),
                LocaleKeys.OptionsScreensaverExitInputMouse);
            yield return Pair(
                settings.GetEnumValueLocaleID(ScreensaverExitInput.Everything),
                LocaleKeys.OptionsScreensaverExitInputEverything);
        }

        private static KeyValuePair<string, string> Pair(string optionsId, string translationKey) =>
            new KeyValuePair<string, string>(optionsId, translationKey);
    }
}
