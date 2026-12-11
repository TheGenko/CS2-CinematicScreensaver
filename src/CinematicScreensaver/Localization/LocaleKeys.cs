using CinematicScreensaver.Core;

namespace CinematicScreensaver.Localization
{
    /// <summary>
    /// Localization keys used by the mod.
    /// </summary>
    /// <remarks>
    /// The UI module refers to the keys of its static texts in <c>ui/src/localization/keys.ts</c>; keep both files in
    /// sync. The keys of the panel's controls are sent to the UI module with the controls, so they are only defined
    /// here.
    /// </remarks>
    public static class LocaleKeys
    {
        private const string Prefix = ModInfo.Id + ".";

        /// <summary>Tooltip of the button in the universal mod menu.</summary>
        public const string MenuButtonTooltip = Prefix + "MenuButton.Tooltip";

        /// <summary>Title of the mod's panel and of its options page.</summary>
        public const string PanelTitle = Prefix + "Panel.Title";

        /// <summary>Title of the panel tab with the screensaver settings.</summary>
        public const string ScreensaverTab = Prefix + "Tabs.Screensaver";

        /// <summary>Title of the panel tab with the visual styles.</summary>
        public const string VisualStyleTab = Prefix + "Tabs.VisualStyle";

        /// <summary>Label of a collapsed group of rarely changed values.</summary>
        public const string AdvancedGroup = Prefix + "Controls.Advanced";

        /// <summary>Tooltip of the reset button behind a single value.</summary>
        public const string ResetValueTooltip = Prefix + "Controls.ResetValue";

        /// <summary>Tooltip of the reset button of a whole visual style.</summary>
        public const string ResetStyleTooltip = Prefix + "Controls.ResetStyle";

        /// <summary>Unit of values in percent.</summary>
        public const string UnitPercent = Prefix + "Units.Percent";

        /// <summary>Unit of durations in seconds.</summary>
        public const string UnitSeconds = Prefix + "Units.Seconds";

        /// <summary>Unit of focal lengths in millimeters.</summary>
        public const string UnitMillimeters = Prefix + "Units.Millimeters";

        /// <summary>Unit of speeds in the metric unit system.</summary>
        public const string UnitKilometersPerHour = Prefix + "Units.KilometersPerHour";

        /// <summary>Unit of speeds in the imperial unit system.</summary>
        public const string UnitMilesPerHour = Prefix + "Units.MilesPerHour";

        /// <summary>Unit of turning speeds.</summary>
        public const string UnitDegreesPerSecond = Prefix + "Units.DegreesPerSecond";

        /// <summary>Label of the button that starts the screensaver.</summary>
        public const string ScreensaverStart = Prefix + "Screensaver.Start";

        /// <summary>Hint shown while the screensaver cannot be started.</summary>
        public const string ScreensaverStartUnavailable = Prefix + "Screensaver.StartUnavailable";

        /// <summary>Label of the shot duration slider.</summary>
        public const string ShotDuration = Prefix + "Screensaver.ShotDuration";

        /// <summary>Tooltip of the shot duration slider.</summary>
        public const string ShotDurationTooltip = Prefix + "Screensaver.ShotDuration.Tooltip";

        /// <summary>Label of the transition duration slider.</summary>
        public const string Transition = Prefix + "Screensaver.Transition";

        /// <summary>Tooltip of the transition duration slider.</summary>
        public const string TransitionTooltip = Prefix + "Screensaver.Transition.Tooltip";

        /// <summary>Heading of the list of shot types.</summary>
        public const string ShotTypesSection = Prefix + "ShotTypes.Section";

        /// <summary>Label of a shot type's weight slider.</summary>
        public const string ShotTypeWeight = Prefix + "ShotTypes.Weight";

        /// <summary>Tooltip of a shot type's weight slider.</summary>
        public const string ShotTypeWeightTooltip = Prefix + "ShotTypes.Weight.Tooltip";

        /// <summary>Label of a shot type's slowest-speed slider.</summary>
        public const string ShotTypeMinSpeed = Prefix + "ShotTypes.MinSpeed";

        /// <summary>Label of a shot type's fastest-speed slider.</summary>
        public const string ShotTypeMaxSpeed = Prefix + "ShotTypes.MaxSpeed";

        /// <summary>Tooltip of the speed sliders.</summary>
        public const string ShotTypeSpeedTooltip = Prefix + "ShotTypes.Speed.Tooltip";

        /// <summary>Label of the choice of the game's visual style.</summary>
        public const string StyleInGame = Prefix + "VisualStyle.InGame";

        /// <summary>Tooltip of the choice of the game's visual style.</summary>
        public const string StyleInGameTooltip = Prefix + "VisualStyle.InGame.Tooltip";

        /// <summary>Label of the choice of the screensaver's visual style.</summary>
        public const string StyleInScreensaver = Prefix + "VisualStyle.InScreensaver";

        /// <summary>Tooltip of the choice of the screensaver's visual style.</summary>
        public const string StyleInScreensaverTooltip = Prefix + "VisualStyle.InScreensaver.Tooltip";

        /// <summary>Heading of the list of visual styles.</summary>
        public const string StylesSection = Prefix + "VisualStyle.Styles";

        /// <summary>Marks a style entry that is applied in the game.</summary>
        public const string StyleActiveInGame = Prefix + "VisualStyle.ActiveInGame";

        /// <summary>Marks a style entry that is applied in the screensaver.</summary>
        public const string StyleActiveInScreensaver = Prefix + "VisualStyle.ActiveInScreensaver";

        /// <summary>Hint in a style entry whose style is not applied in the game.</summary>
        public const string StylePreviewHint = Prefix + "VisualStyle.PreviewHint";

        /// <summary>Label of the button that applies a style in the game.</summary>
        public const string StylePreviewButton = Prefix + "VisualStyle.PreviewButton";

        /// <summary>Label of the blur strength slider.</summary>
        public const string MiniatureBlurStrength = Prefix + "Miniature.BlurStrength";

        /// <summary>Tooltip of the blur strength slider.</summary>
        public const string MiniatureBlurStrengthTooltip = Prefix + "Miniature.BlurStrength.Tooltip";

        /// <summary>Label of the slider for the height of the sharp band.</summary>
        public const string MiniatureFocusBandHeight = Prefix + "Miniature.FocusBandHeight";

        /// <summary>Tooltip of the slider for the height of the sharp band.</summary>
        public const string MiniatureFocusBandHeightTooltip = Prefix + "Miniature.FocusBandHeight.Tooltip";

        /// <summary>Label of the lens checkbox.</summary>
        public const string MiniatureLens = Prefix + "Miniature.Lens";

        /// <summary>Tooltip of the lens checkbox.</summary>
        public const string MiniatureLensTooltip = Prefix + "Miniature.Lens.Tooltip";

        /// <summary>Label of the focal length slider.</summary>
        public const string MiniatureFocalLength = Prefix + "Miniature.FocalLength";

        /// <summary>Tooltip of the focal length slider.</summary>
        public const string MiniatureFocalLengthTooltip = Prefix + "Miniature.FocalLength.Tooltip";

        /// <summary>Label of the horizontal lens shift slider.</summary>
        public const string MiniatureHorizontalShift = Prefix + "Miniature.HorizontalShift";

        /// <summary>Tooltip of the horizontal lens shift slider.</summary>
        public const string MiniatureHorizontalShiftTooltip = Prefix + "Miniature.HorizontalShift.Tooltip";

        /// <summary>Label of the vertical lens shift slider.</summary>
        public const string MiniatureVerticalShift = Prefix + "Miniature.VerticalShift";

        /// <summary>Tooltip of the vertical lens shift slider.</summary>
        public const string MiniatureVerticalShiftTooltip = Prefix + "Miniature.VerticalShift.Tooltip";

        /// <summary>Label of the clarity checkbox.</summary>
        public const string MiniatureClarity = Prefix + "Miniature.Clarity";

        /// <summary>Tooltip of the clarity checkbox.</summary>
        public const string MiniatureClarityTooltip = Prefix + "Miniature.Clarity.Tooltip";

        /// <summary>Label of the clarity amount slider.</summary>
        public const string MiniatureClarityAmount = Prefix + "Miniature.Clarity.Amount";

        /// <summary>Tooltip of the clarity amount slider.</summary>
        public const string MiniatureClarityAmountTooltip = Prefix + "Miniature.Clarity.Amount.Tooltip";

        /// <summary>Label of the haze reduction checkbox.</summary>
        public const string MiniatureHazeReduction = Prefix + "Miniature.HazeReduction";

        /// <summary>Tooltip of the haze reduction checkbox.</summary>
        public const string MiniatureHazeReductionTooltip = Prefix + "Miniature.HazeReduction.Tooltip";

        /// <summary>Label of the haze reduction amount slider.</summary>
        public const string MiniatureHazeReductionAmount = Prefix + "Miniature.HazeReduction.Amount";

        /// <summary>Tooltip of the haze reduction amount slider.</summary>
        public const string MiniatureHazeReductionAmountTooltip = Prefix + "Miniature.HazeReduction.Amount.Tooltip";

        /// <summary>Label of the lens effects checkbox.</summary>
        public const string MiniatureLensEffects = Prefix + "Miniature.LensEffects";

        /// <summary>Tooltip of the lens effects checkbox.</summary>
        public const string MiniatureLensEffectsTooltip = Prefix + "Miniature.LensEffects.Tooltip";

        /// <summary>Label of the vignette slider.</summary>
        public const string MiniatureVignette = Prefix + "Miniature.Vignette";

        /// <summary>Tooltip of the vignette slider.</summary>
        public const string MiniatureVignetteTooltip = Prefix + "Miniature.Vignette.Tooltip";

        /// <summary>Label of the bright bokeh slider.</summary>
        public const string MiniatureHighlightBoost = Prefix + "Miniature.HighlightBoost";

        /// <summary>Tooltip of the bright bokeh slider.</summary>
        public const string MiniatureHighlightBoostTooltip = Prefix + "Miniature.HighlightBoost.Tooltip";

        /// <summary>Label of the slider for the position of the sharp band.</summary>
        public const string MiniatureFocusBandPosition = Prefix + "Miniature.FocusBandPosition";

        /// <summary>Tooltip of the slider for the position of the sharp band.</summary>
        public const string MiniatureFocusBandPositionTooltip = Prefix + "Miniature.FocusBandPosition.Tooltip";

        /// <summary>Label of the foreground blur slider.</summary>
        public const string MiniatureForegroundBlur = Prefix + "Miniature.ForegroundBlur";

        /// <summary>Tooltip of the foreground blur slider.</summary>
        public const string MiniatureForegroundBlurTooltip = Prefix + "Miniature.ForegroundBlur.Tooltip";

        /// <summary>Label of the aperture blade slider.</summary>
        public const string MiniatureApertureBladeCount = Prefix + "Miniature.ApertureBladeCount";

        /// <summary>Tooltip of the aperture blade slider.</summary>
        public const string MiniatureApertureBladeCountTooltip = Prefix + "Miniature.ApertureBladeCount.Tooltip";

        /// <summary>Label of the button that resets all settings of the options page.</summary>
        public const string ResetButton = Prefix + "Reset.Button";

        /// <summary>Tooltip of the icon button in the panel's title bar that resets all settings of the panel.</summary>
        public const string ResetPanelTooltip = Prefix + "Reset.PanelTooltip";

        /// <summary>Title of the confirmation dialog of the panel's reset button, also the options page's reset group.</summary>
        public const string ResetConfirmTitle = Prefix + "Reset.ConfirmTitle";

        /// <summary>Question of the confirmation dialog of the panel's reset button.</summary>
        public const string ResetConfirmMessage = Prefix + "Reset.ConfirmMessage";

        /// <summary>Confirm button of the reset dialog.</summary>
        public const string ResetConfirm = Prefix + "Reset.Confirm";

        /// <summary>Cancel button of the reset dialog.</summary>
        public const string ResetCancel = Prefix + "Reset.Cancel";

        /// <summary>Name of the options page's only tab.</summary>
        public const string OptionsTab = Prefix + "Options.Tab";

        /// <summary>Heading of the options group with the screensaver's behavior.</summary>
        public const string OptionsScreensaverGroup = Prefix + "Options.Screensaver.Group";

        /// <summary>Label of the option for follow shots while paused.</summary>
        public const string OptionsFollowShotsWhilePaused = Prefix + "Options.Screensaver.FollowShotsWhilePaused";

        /// <summary>Description of the option for follow shots while paused.</summary>
        public const string OptionsFollowShotsWhilePausedDescription = Prefix + "Options.Screensaver.FollowShotsWhilePaused.Description";

        /// <summary>Label of the option for the input that ends the screensaver.</summary>
        public const string OptionsScreensaverExitInput = Prefix + "Options.Screensaver.ExitInput";

        /// <summary>Description of the option for the input that ends the screensaver.</summary>
        public const string OptionsScreensaverExitInputDescription = Prefix + "Options.Screensaver.ExitInput.Description";

        /// <summary>Choice: only Escape ends the screensaver.</summary>
        public const string OptionsScreensaverExitInputEscapeOnly = Prefix + "Options.Screensaver.ExitInput.EscapeOnly";

        /// <summary>Choice: any key ends the screensaver.</summary>
        public const string OptionsScreensaverExitInputKeyboard = Prefix + "Options.Screensaver.ExitInput.Keyboard";

        /// <summary>Choice: the mouse ends the screensaver.</summary>
        public const string OptionsScreensaverExitInputMouse = Prefix + "Options.Screensaver.ExitInput.Mouse";

        /// <summary>Choice: any input ends the screensaver.</summary>
        public const string OptionsScreensaverExitInputEverything = Prefix + "Options.Screensaver.ExitInput.Everything";

        /// <summary>Heading of the options group with the behavior of the visual styles.</summary>
        public const string OptionsVisualStyleGroup = Prefix + "Options.VisualStyle.Group";

        /// <summary>Label of the option for the visual style in photo mode.</summary>
        public const string OptionsKeepStyleInPhotoMode = Prefix + "Options.VisualStyle.KeepInPhotoMode";

        /// <summary>Description of the option for the visual style in photo mode.</summary>
        public const string OptionsKeepStyleInPhotoModeDescription = Prefix + "Options.VisualStyle.KeepInPhotoMode.Description";

        /// <summary>Description of the options page's reset button.</summary>
        public const string OptionsResetDescription = Prefix + "Options.Reset.Description";

        /// <summary>Question of the confirmation dialog of the options page's reset button.</summary>
        public const string OptionsResetConfirmMessage = Prefix + "Options.Reset.ConfirmMessage";

        /// <summary>
        /// Returns the key of a shot type's display name.
        /// </summary>
        /// <param name="type">The shot type.</param>
        /// <returns>A key of the form <c>CinematicScreensaver.ShotType[Flyover]</c>.</returns>
        public static string ShotTypeName(ShotType type) => Prefix + "ShotType[" + type + "]";

        /// <summary>
        /// Returns the key of a visual style's display name, including <see cref="VisualStyle.None"/>.
        /// </summary>
        /// <param name="style">The visual style.</param>
        /// <returns>A key of the form <c>CinematicScreensaver.VisualStyle[Miniature]</c>.</returns>
        public static string StyleName(VisualStyle style) => Prefix + "VisualStyle[" + style + "]";

        /// <summary>
        /// Returns the key of the short description of a visual style, shown as the tooltip of its entry.
        /// </summary>
        /// <param name="style">The visual style.</param>
        /// <returns>A key of the form <c>CinematicScreensaver.VisualStyle[Miniature].Description</c>.</returns>
        public static string StyleDescription(VisualStyle style) => StyleName(style) + ".Description";

        /// <summary>
        /// Returns the key of the hint shown at a shot type that the screensaver's visual style skips.
        /// </summary>
        /// <param name="style">The visual style applied to the screensaver.</param>
        /// <returns>A key of the form <c>CinematicScreensaver.VisualStyle[Miniature].ExcludedShotType</c>.</returns>
        public static string StyleExcludedShotTypeHint(VisualStyle style) => StyleName(style) + ".ExcludedShotType";
    }
}
