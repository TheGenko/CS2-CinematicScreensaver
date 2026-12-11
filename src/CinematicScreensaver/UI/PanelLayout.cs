using System;
using System.Collections.Generic;
using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Units;
using CinematicScreensaver.Localization;
using CinematicScreensaver.Settings;
using CinematicScreensaver.UI.Controls;
using CinematicScreensaver.UI.Styles;

namespace CinematicScreensaver.UI
{
    /// <summary>
    /// The controls of the mod's panel, grouped by the place the UI module shows them, and a lookup by identifier for
    /// the user's changes.
    /// </summary>
    /// <remarks>
    /// Shot types and styles are built from <see cref="ShotTypes.All"/> and the style providers, so a new one appears
    /// in the panel without changes here.
    /// </remarks>
    internal sealed class PanelLayout
    {
        private readonly Dictionary<string, PanelControl> m_ControlsById = new Dictionary<string, PanelControl>();

        /// <summary>
        /// Builds the panel's controls.
        /// </summary>
        /// <param name="settings">The settings the controls read and write.</param>
        /// <param name="speedUnit">Returns the unit in which speeds are shown.</param>
        /// <param name="stylePanels">One provider per visual style, in display order.</param>
        /// <exception cref="InvalidOperationException">Thrown if two controls share an identifier.</exception>
        public PanelLayout(ModSettings settings, Func<SpeedUnit> speedUnit, IReadOnlyList<IStylePanel> stylePanels)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            if (stylePanels == null)
            {
                throw new ArgumentNullException(nameof(stylePanels));
            }

            ScreensaverControls = CreateScreensaverControls(settings);
            ShotTypeControls = CreateShotTypeControls(settings, SliderUnit.Speed(speedUnit));
            StyleSelectionControls = CreateStyleSelectionControls(settings);
            StyleControls = CreateStyleControls(settings, stylePanels);

            Register(ScreensaverControls);
            Register(ShotTypeControls);
            Register(StyleSelectionControls);
            Register(StyleControls);
        }

        /// <summary>Gets the general screensaver settings: shot duration and transition.</summary>
        public PanelControl[] ScreensaverControls { get; }

        /// <summary>Gets one checkbox per shot type, with its frequency and speeds below it.</summary>
        public PanelControl[] ShotTypeControls { get; }

        /// <summary>Gets the choice of the visual style for the game and for the screensaver.</summary>
        public PanelControl[] StyleSelectionControls { get; }

        /// <summary>Gets one entry per visual style with all its settings.</summary>
        public PanelControl[] StyleControls { get; }

        /// <summary>
        /// Returns whether every control of the panel is at its default, i.e. whether resetting the panel would
        /// change nothing.
        /// </summary>
        /// <returns><c>true</c> if nothing in the panel differs from its default.</returns>
        public bool AreAllAtDefault() =>
            PanelControl.AreAtDefault(ScreensaverControls)
            && PanelControl.AreAtDefault(ShotTypeControls)
            && PanelControl.AreAtDefault(StyleSelectionControls)
            && PanelControl.AreAtDefault(StyleControls);

        /// <summary>
        /// Finds a control by its identifier.
        /// </summary>
        /// <param name="id">The identifier received from the UI module.</param>
        /// <param name="control">The control, if found.</param>
        /// <returns><c>true</c> if a control has this identifier.</returns>
        public bool TryFind(string id, out PanelControl control) => m_ControlsById.TryGetValue(id, out control);

        private static PanelControl[] CreateScreensaverControls(ModSettings settings) =>
            new PanelControl[]
            {
                SliderControl.ForWholeNumber(
                    "screensaver.shotDuration",
                    LocaleKeys.ShotDuration,
                    LocaleKeys.ShotDurationTooltip,
                    () => settings.ShotDurationSeconds,
                    value => settings.ShotDurationSeconds = value,
                    SettingsSchema.DefaultShotDurationSeconds,
                    SettingsSchema.ShotDurationSeconds,
                    SliderUnit.Seconds),
                new SliderControl(
                    "screensaver.transition",
                    LocaleKeys.Transition,
                    LocaleKeys.TransitionTooltip,
                    () => settings.TransitionSeconds,
                    value => settings.TransitionSeconds = value,
                    SettingsSchema.DefaultTransitionSeconds,
                    SettingsSchema.TransitionSeconds,
                    SettingsSchema.TransitionFractionDigits,
                    SliderUnit.Seconds),
            };

        private static PanelControl[] CreateShotTypeControls(ModSettings settings, SliderUnit travelSpeedUnit)
        {
            var controls = new PanelControl[ShotTypes.All.Count];
            for (int i = 0; i < controls.Length; i++)
            {
                ShotType type = ShotTypes.All[i];
                string id = "shotType." + type;
                var children = new List<PanelControl>
                {
                    SliderControl.ForWholeNumber(
                        id + ".weight",
                        LocaleKeys.ShotTypeWeight,
                        LocaleKeys.ShotTypeWeightTooltip,
                        () => settings.GetShotTypeSetting(type).Weight,
                        value => settings.SetShotTypeWeight(type, value),
                        SettingsSchema.DefaultShotTypeWeight,
                        SettingsSchema.ShotTypeWeight,
                        SliderUnit.None),
                };

                if (SettingsSchema.TryGetShotSpeed(type, out ShotSpeedSchema speed))
                {
                    SliderUnit unit = speed.Unit == ShotSpeedUnit.KilometersPerHour
                        ? travelSpeedUnit
                        : SliderUnit.DegreesPerSecond;
                    children.Add(new SliderControl(
                        id + ".minSpeed",
                        LocaleKeys.ShotTypeMinSpeed,
                        LocaleKeys.ShotTypeSpeedTooltip,
                        () => settings.GetShotTypeSetting(type).Speed.Min,
                        value => settings.SetShotTypeMinSpeed(type, value),
                        speed.Defaults.Min,
                        speed.Limits,
                        speed.FractionDigits,
                        unit));
                    children.Add(new SliderControl(
                        id + ".maxSpeed",
                        LocaleKeys.ShotTypeMaxSpeed,
                        LocaleKeys.ShotTypeSpeedTooltip,
                        () => settings.GetShotTypeSetting(type).Speed.Max,
                        value => settings.SetShotTypeMaxSpeed(type, value),
                        speed.Defaults.Max,
                        speed.Limits,
                        speed.FractionDigits,
                        unit));
                }

                controls[i] = new ToggleControl(
                        id,
                        LocaleKeys.ShotTypeName(type),
                        null,
                        () => settings.GetShotTypeSetting(type).IsEnabled,
                        value => settings.SetShotTypeEnabled(type, value),
                        SettingsSchema.DefaultShotTypeEnabled,
                        children)
                    .WithHint(() => VisualStyles.Excludes(settings.StyleInScreensaver, type)
                        ? LocaleKeys.StyleExcludedShotTypeHint(settings.StyleInScreensaver)
                        : null);
            }

            return controls;
        }

        private static PanelControl[] CreateStyleSelectionControls(ModSettings settings)
        {
            var options = new ChoiceControl.Option[VisualStyles.Choices.Count];
            for (int i = 0; i < options.Length; i++)
            {
                VisualStyle style = VisualStyles.Choices[i];
                options[i] = new ChoiceControl.Option((int)style, LocaleKeys.StyleName(style));
            }

            return new PanelControl[]
            {
                new ChoiceControl(
                    "style.inGame",
                    LocaleKeys.StyleInGame,
                    LocaleKeys.StyleInGameTooltip,
                    () => (int)settings.StyleInGame,
                    value => settings.StyleInGame = (VisualStyle)value,
                    (int)SettingsSchema.DefaultStyleInGame,
                    options),
                new ChoiceControl(
                    "style.inScreensaver",
                    LocaleKeys.StyleInScreensaver,
                    LocaleKeys.StyleInScreensaverTooltip,
                    () => (int)settings.StyleInScreensaver,
                    value => settings.StyleInScreensaver = (VisualStyle)value,
                    (int)SettingsSchema.DefaultStyleInScreensaver,
                    options),
            };
        }

        private static PanelControl[] CreateStyleControls(ModSettings settings, IReadOnlyList<IStylePanel> stylePanels)
        {
            var controls = new PanelControl[stylePanels.Count];
            for (int i = 0; i < controls.Length; i++)
            {
                IStylePanel panel = stylePanels[i];
                controls[i] = new StyleControl(
                    panel.Style,
                    () => settings.StyleInGame,
                    () => settings.StyleInScreensaver,
                    panel.CreateControls());
            }

            return controls;
        }

        private void Register(IReadOnlyList<PanelControl> controls)
        {
            foreach (PanelControl control in controls)
            {
                if (m_ControlsById.ContainsKey(control.Id))
                {
                    throw new InvalidOperationException($"Two panel controls share the identifier '{control.Id}'.");
                }

                m_ControlsById.Add(control.Id, control);
                Register(control.Children);
            }
        }
    }
}
