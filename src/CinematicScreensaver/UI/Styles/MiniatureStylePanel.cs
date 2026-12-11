using System;
using System.Collections.Generic;
using CinematicScreensaver.Core;
using CinematicScreensaver.Localization;
using CinematicScreensaver.Settings;
using CinematicScreensaver.UI.Controls;

namespace CinematicScreensaver.UI.Styles
{
    /// <summary>
    /// The panel controls of the miniature style: blur, and below each of its optional parts the values that tune it;
    /// position and shape of the blur under "Advanced".
    /// </summary>
    internal sealed class MiniatureStylePanel : IStylePanel
    {
        /// <summary>
        /// Decimal places of the lens shift sliders: steps of a hundredth of the sensor size, fine enough for any framing.
        /// </summary>
        private const int LensShiftFractionDigits = 2;

        private const string IdPrefix = "miniature.";

        private readonly ModSettings m_Settings;

        /// <summary>
        /// Creates the provider.
        /// </summary>
        /// <param name="settings">The settings the controls read and write.</param>
        public MiniatureStylePanel(ModSettings settings)
        {
            m_Settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <inheritdoc />
        public VisualStyle Style => VisualStyle.Miniature;

        /// <inheritdoc />
        public IReadOnlyList<PanelControl> CreateControls()
        {
            ModSettings s = m_Settings;
            return new PanelControl[]
            {
                Percent(
                    "blurStrength",
                    LocaleKeys.MiniatureBlurStrength,
                    LocaleKeys.MiniatureBlurStrengthTooltip,
                    () => s.BlurStrengthPercent,
                    value => s.BlurStrengthPercent = value,
                    SettingsSchema.DefaultBlurStrengthPercent,
                    SettingsSchema.BlurStrengthPercent),
                Percent(
                    "focusBandHeight",
                    LocaleKeys.MiniatureFocusBandHeight,
                    LocaleKeys.MiniatureFocusBandHeightTooltip,
                    () => s.FocusBandHeightPercent,
                    value => s.FocusBandHeightPercent = value,
                    SettingsSchema.DefaultFocusBandHeightPercent,
                    SettingsSchema.FocusBandHeightPercent),
                new ToggleControl(
                    IdPrefix + "lens",
                    LocaleKeys.MiniatureLens,
                    LocaleKeys.MiniatureLensTooltip,
                    () => s.MiniatureLensEnabled,
                    value => s.MiniatureLensEnabled = value,
                    SettingsSchema.DefaultMiniatureLensEnabled,
                    new PanelControl[]
                    {
                        SliderControl.ForWholeNumber(
                            IdPrefix + "focalLength",
                            LocaleKeys.MiniatureFocalLength,
                            LocaleKeys.MiniatureFocalLengthTooltip,
                            () => s.LensFocalLengthMillimeters,
                            value => s.LensFocalLengthMillimeters = value,
                            SettingsSchema.DefaultLensFocalLengthMillimeters,
                            SettingsSchema.LensFocalLengthMillimeters,
                            SliderUnit.Millimeters),
                        LensShift(
                            "horizontalShift",
                            LocaleKeys.MiniatureHorizontalShift,
                            LocaleKeys.MiniatureHorizontalShiftTooltip,
                            () => s.LensHorizontalShift,
                            value => s.LensHorizontalShift = value,
                            SettingsSchema.DefaultLensHorizontalShift),
                        LensShift(
                            "verticalShift",
                            LocaleKeys.MiniatureVerticalShift,
                            LocaleKeys.MiniatureVerticalShiftTooltip,
                            () => s.LensVerticalShift,
                            value => s.LensVerticalShift = value,
                            SettingsSchema.DefaultLensVerticalShift),
                    }),
                new ToggleControl(
                    IdPrefix + "clarity",
                    LocaleKeys.MiniatureClarity,
                    LocaleKeys.MiniatureClarityTooltip,
                    () => s.MiniatureClarityEnabled,
                    value => s.MiniatureClarityEnabled = value,
                    SettingsSchema.DefaultMiniatureClarityEnabled,
                    new PanelControl[]
                    {
                        Percent(
                            "clarityAmount",
                            LocaleKeys.MiniatureClarityAmount,
                            LocaleKeys.MiniatureClarityAmountTooltip,
                            () => s.ClarityPercent,
                            value => s.ClarityPercent = value,
                            SettingsSchema.DefaultClarityPercent,
                            SettingsSchema.ClarityPercent),
                    }),
                new ToggleControl(
                    IdPrefix + "hazeReduction",
                    LocaleKeys.MiniatureHazeReduction,
                    LocaleKeys.MiniatureHazeReductionTooltip,
                    () => s.MiniatureHazeReductionEnabled,
                    value => s.MiniatureHazeReductionEnabled = value,
                    SettingsSchema.DefaultMiniatureHazeReductionEnabled,
                    new PanelControl[]
                    {
                        Percent(
                            "hazeReductionAmount",
                            LocaleKeys.MiniatureHazeReductionAmount,
                            LocaleKeys.MiniatureHazeReductionAmountTooltip,
                            () => s.HazeReductionPercent,
                            value => s.HazeReductionPercent = value,
                            SettingsSchema.DefaultHazeReductionPercent,
                            SettingsSchema.HazeReductionPercent),
                    }),
                new ToggleControl(
                    IdPrefix + "lensEffects",
                    LocaleKeys.MiniatureLensEffects,
                    LocaleKeys.MiniatureLensEffectsTooltip,
                    () => s.MiniatureLensEffectsEnabled,
                    value => s.MiniatureLensEffectsEnabled = value,
                    SettingsSchema.DefaultMiniatureLensEffectsEnabled,
                    new PanelControl[]
                    {
                        Percent(
                            "vignette",
                            LocaleKeys.MiniatureVignette,
                            LocaleKeys.MiniatureVignetteTooltip,
                            () => s.VignettePercent,
                            value => s.VignettePercent = value,
                            SettingsSchema.DefaultVignettePercent,
                            SettingsSchema.VignettePercent),
                        Percent(
                            "highlightBoost",
                            LocaleKeys.MiniatureHighlightBoost,
                            LocaleKeys.MiniatureHighlightBoostTooltip,
                            () => s.HighlightBoostPercent,
                            value => s.HighlightBoostPercent = value,
                            SettingsSchema.DefaultHighlightBoostPercent,
                            SettingsSchema.HighlightBoostPercent),
                    }),
                new GroupControl(
                    IdPrefix + "advanced",
                    LocaleKeys.AdvancedGroup,
                    null,
                    new PanelControl[]
                    {
                        Percent(
                            "focusBandPosition",
                            LocaleKeys.MiniatureFocusBandPosition,
                            LocaleKeys.MiniatureFocusBandPositionTooltip,
                            () => s.FocusBandPositionPercent,
                            value => s.FocusBandPositionPercent = value,
                            SettingsSchema.DefaultFocusBandPositionPercent,
                            SettingsSchema.FocusBandPositionPercent),
                        Percent(
                            "foregroundBlur",
                            LocaleKeys.MiniatureForegroundBlur,
                            LocaleKeys.MiniatureForegroundBlurTooltip,
                            () => s.ForegroundBlurPercent,
                            value => s.ForegroundBlurPercent = value,
                            SettingsSchema.DefaultForegroundBlurPercent,
                            SettingsSchema.ForegroundBlurPercent),
                        SliderControl.ForWholeNumber(
                            IdPrefix + "apertureBladeCount",
                            LocaleKeys.MiniatureApertureBladeCount,
                            LocaleKeys.MiniatureApertureBladeCountTooltip,
                            () => s.ApertureBladeCount,
                            value => s.ApertureBladeCount = value,
                            SettingsSchema.DefaultApertureBladeCount,
                            SettingsSchema.ApertureBladeCount,
                            SliderUnit.None),
                    }),
            };
        }

        private static SliderControl Percent(
            string name,
            string labelKey,
            string tooltipKey,
            Func<int> get,
            Action<int> set,
            int defaultValue,
            IntRange limits) =>
            SliderControl.ForWholeNumber(IdPrefix + name, labelKey, tooltipKey, get, set, defaultValue, limits, SliderUnit.Percent);

        private static SliderControl LensShift(
            string name,
            string labelKey,
            string tooltipKey,
            Func<float> get,
            Action<float> set,
            float defaultValue) =>
            new SliderControl(
                IdPrefix + name,
                labelKey,
                tooltipKey,
                get,
                set,
                defaultValue,
                SettingsSchema.LensShift,
                LensShiftFractionDigits,
                SliderUnit.None);
    }
}
