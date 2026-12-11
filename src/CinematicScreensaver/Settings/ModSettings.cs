using System;
using System.Collections.Generic;
using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Miniature;
using CinematicScreensaver.Core.Screensaver;
using Colossal.IO.AssetDatabase;
using Colossal.Json;
using Game.Modding;
using Game.Settings;

namespace CinematicScreensaver.Settings
{
    /// <summary>
    /// The persistent user settings of the mod.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The game serializes every public read/write property into the settings file and compares them by reflection,
    /// so derived values are exposed as methods, not properties.
    /// </para>
    /// <para>
    /// All setters clamp their input against <see cref="SettingsSchema"/>, which also guards against a hand-edited
    /// settings file.
    /// </para>
    /// <para>
    /// Everything seen in the image is edited in the mod's own panel. Behavior (exit input, follow shots while paused,
    /// style in photo mode) appears on the game's options page, built from the <c>SettingsUI</c> attributes. Each
    /// setting belongs to exactly one place: a new property is either <c>[SettingsUIHidden]</c> or not in the panel.
    /// </para>
    /// <para>
    /// Session settings are excluded from the settings file and return to their defaults whenever a game is loaded
    /// (<see cref="ResetSessionSettings"/>).
    /// </para>
    /// </remarks>
    [FileLocation("ModsSettings/" + ModInfo.Id + "/" + ModInfo.Id)]
    [SettingsUIGroupOrder(ScreensaverGroup, VisualStyleGroup, ResetGroup)]
    [SettingsUIShowGroupName(ScreensaverGroup, VisualStyleGroup)]
    public sealed class ModSettings : ModSetting
    {
        /// <summary>The only tab of the mod's options page.</summary>
        public const string OptionsTab = "General";

        /// <summary>The options group with details of the screensaver's shots.</summary>
        public const string ScreensaverGroup = "Screensaver";

        /// <summary>The options group with the behavior of the visual styles.</summary>
        public const string VisualStyleGroup = "VisualStyle";

        /// <summary>The options group with the reset button.</summary>
        public const string ResetGroup = "Reset";

        /// <summary>
        /// The settings shown on the options page, each with its own reset. <see cref="ResetOptionsSettings"/> and the
        /// reset buttons next to the options use this table, so a new option needs only one entry here.
        /// </summary>
        private static readonly OptionDefault[] s_OptionDefaults =
        {
            new OptionDefault(
                nameof(FollowShotsWhilePaused),
                settings => settings.FollowShotsWhilePaused == SettingsSchema.DefaultFollowShotsWhilePaused,
                settings => settings.FollowShotsWhilePaused = SettingsSchema.DefaultFollowShotsWhilePaused),
            new OptionDefault(
                nameof(ScreensaverExitInput),
                settings => settings.ScreensaverExitInput == SettingsSchema.DefaultScreensaverExitInput,
                settings => settings.ScreensaverExitInput = SettingsSchema.DefaultScreensaverExitInput),
            new OptionDefault(
                nameof(KeepStyleInPhotoMode),
                settings => settings.KeepStyleInPhotoMode == SettingsSchema.DefaultKeepStyleInPhotoMode,
                settings => settings.KeepStyleInPhotoMode = SettingsSchema.DefaultKeepStyleInPhotoMode),
        };

        private VisualStyle m_StyleInScreensaver;
        private VisualStyle m_StyleInGame;
        private int m_BlurStrengthPercent;
        private int m_FocusBandHeightPercent;
        private int m_ShotDurationSeconds;
        private float m_TransitionSeconds;
        private float m_FlyoverMinSpeedKilometersPerHour;
        private float m_FlyoverMaxSpeedKilometersPerHour;
        private float m_OrbitMinSpeedDegreesPerSecond;
        private float m_OrbitMaxSpeedDegreesPerSecond;
        private int m_FlyoverWeight;
        private int m_OrbitWeight;
        private int m_FollowVehicleWeight;
        private int m_FollowCitizenWeight;
        private int m_StreetDriveWeight;
        private float m_StreetDriveMinSpeedKilometersPerHour;
        private float m_StreetDriveMaxSpeedKilometersPerHour;
        private int m_LensFocalLengthMillimeters;
        private float m_LensHorizontalShift;
        private float m_LensVerticalShift;
        private int m_FocusBandPositionPercent;
        private int m_ForegroundBlurPercent;
        private int m_ApertureBladeCount;
        private int m_ClarityPercent;
        private int m_HazeReductionPercent;
        private int m_VignettePercent;
        private int m_HighlightBoostPercent;

        /// <summary>
        /// Creates the settings with default values.
        /// </summary>
        /// <param name="mod">The mod instance that owns the settings.</param>
        public ModSettings(IMod mod)
            : base(mod)
        {
            SetDefaults();
        }

        /// <summary>
        /// Gets or sets the visual style applied while the screensaver runs. Unknown values, e.g. from a settings file
        /// of a newer version, fall back to the default.
        /// </summary>
        [SettingsUIHidden]
        public VisualStyle StyleInScreensaver
        {
            get => m_StyleInScreensaver;
            set => m_StyleInScreensaver = ValidStyleOrDefault(value, SettingsSchema.DefaultStyleInScreensaver);
        }

        /// <summary>
        /// Gets or sets the visual style applied to the regular game camera, photo mode and cinematic camera. A session
        /// setting: it is not saved and returns to <see cref="VisualStyle.None"/> whenever a game is loaded.
        /// </summary>
        [Exclude]
        [SettingsUIHidden]
        public VisualStyle StyleInGame
        {
            get => m_StyleInGame;
            set => m_StyleInGame = ValidStyleOrDefault(value, SettingsSchema.DefaultStyleInGame);
        }

        /// <summary>Gets or sets whether the miniature style also changes the camera lens.</summary>
        [SettingsUIHidden]
        public bool MiniatureLensEnabled { get; set; }

        /// <summary>Gets or sets whether the miniature style adds local contrast (clarity) to the sharp area.</summary>
        [SettingsUIHidden]
        public bool MiniatureClarityEnabled { get; set; }

        /// <summary>Gets or sets whether the miniature style thins out the atmospheric haze.</summary>
        [SettingsUIHidden]
        public bool MiniatureHazeReductionEnabled { get; set; }

        /// <summary>Gets or sets whether the miniature style adds lens effects (vignette, bright bokeh).</summary>
        [SettingsUIHidden]
        public bool MiniatureLensEffectsEnabled { get; set; }

        /// <summary>Gets or sets the blur strength in percent of the largest blur.</summary>
        [SettingsUIHidden]
        public int BlurStrengthPercent
        {
            get => m_BlurStrengthPercent;
            set => m_BlurStrengthPercent = SettingsSchema.BlurStrengthPercent.Clamp(value);
        }

        /// <summary>Gets or sets the height of the sharp band in percent of the image height.</summary>
        [SettingsUIHidden]
        public int FocusBandHeightPercent
        {
            get => m_FocusBandHeightPercent;
            set => m_FocusBandHeightPercent = SettingsSchema.FocusBandHeightPercent.Clamp(value);
        }

        /// <summary>Gets or sets the duration of a single screensaver shot in seconds.</summary>
        [SettingsUIHidden]
        public int ShotDurationSeconds
        {
            get => m_ShotDurationSeconds;
            set => m_ShotDurationSeconds = SettingsSchema.ShotDurationSeconds.Clamp(value);
        }

        /// <summary>Gets or sets the duration of the transition between two shots in seconds; zero cuts.</summary>
        [SettingsUIHidden]
        public float TransitionSeconds
        {
            get => m_TransitionSeconds;
            set => m_TransitionSeconds = SettingsSchema.TransitionSeconds.Clamp(value);
        }

        /// <summary>Gets or sets whether flyover shots take part in the screensaver.</summary>
        [SettingsUIHidden]
        public bool FlyoverEnabled { get; set; }

        /// <summary>Gets or sets the relative weight of flyover shots.</summary>
        [SettingsUIHidden]
        public int FlyoverWeight
        {
            get => m_FlyoverWeight;
            set => m_FlyoverWeight = SettingsSchema.ShotTypeWeight.Clamp(value);
        }

        /// <summary>
        /// Gets or sets the slowest speed of a flyover in kilometers per hour. Use
        /// <see cref="SetShotTypeMinSpeed"/> to keep it below the fastest speed.
        /// </summary>
        [SettingsUIHidden]
        public float FlyoverMinSpeedKilometersPerHour
        {
            get => m_FlyoverMinSpeedKilometersPerHour;
            set => m_FlyoverMinSpeedKilometersPerHour = SettingsSchema.FlyoverSpeedKilometersPerHour.Limits.Clamp(value);
        }

        /// <summary>
        /// Gets or sets the fastest speed of a flyover in kilometers per hour. Use <see cref="SetShotTypeMaxSpeed"/> to
        /// keep it above the slowest speed.
        /// </summary>
        [SettingsUIHidden]
        public float FlyoverMaxSpeedKilometersPerHour
        {
            get => m_FlyoverMaxSpeedKilometersPerHour;
            set => m_FlyoverMaxSpeedKilometersPerHour = SettingsSchema.FlyoverSpeedKilometersPerHour.Limits.Clamp(value);
        }

        /// <summary>Gets or sets whether orbit shots take part in the screensaver.</summary>
        [SettingsUIHidden]
        public bool OrbitEnabled { get; set; }

        /// <summary>Gets or sets the relative weight of orbit shots.</summary>
        [SettingsUIHidden]
        public int OrbitWeight
        {
            get => m_OrbitWeight;
            set => m_OrbitWeight = SettingsSchema.ShotTypeWeight.Clamp(value);
        }

        /// <summary>
        /// Gets or sets the slowest turning speed of an orbit in degrees per second. Use
        /// <see cref="SetShotTypeMinSpeed"/> to keep it below the fastest speed.
        /// </summary>
        [SettingsUIHidden]
        public float OrbitMinSpeedDegreesPerSecond
        {
            get => m_OrbitMinSpeedDegreesPerSecond;
            set => m_OrbitMinSpeedDegreesPerSecond = SettingsSchema.OrbitSpeedDegreesPerSecond.Limits.Clamp(value);
        }

        /// <summary>
        /// Gets or sets the fastest turning speed of an orbit in degrees per second. Use
        /// <see cref="SetShotTypeMaxSpeed"/> to keep it above the slowest speed.
        /// </summary>
        [SettingsUIHidden]
        public float OrbitMaxSpeedDegreesPerSecond
        {
            get => m_OrbitMaxSpeedDegreesPerSecond;
            set => m_OrbitMaxSpeedDegreesPerSecond = SettingsSchema.OrbitSpeedDegreesPerSecond.Limits.Clamp(value);
        }

        /// <summary>Gets or sets whether vehicle follow shots take part in the screensaver.</summary>
        [SettingsUIHidden]
        public bool FollowVehicleEnabled { get; set; }

        /// <summary>Gets or sets the relative weight of vehicle follow shots.</summary>
        [SettingsUIHidden]
        public int FollowVehicleWeight
        {
            get => m_FollowVehicleWeight;
            set => m_FollowVehicleWeight = SettingsSchema.ShotTypeWeight.Clamp(value);
        }

        /// <summary>Gets or sets whether citizen follow shots take part in the screensaver.</summary>
        [SettingsUIHidden]
        public bool FollowCitizenEnabled { get; set; }

        /// <summary>Gets or sets the relative weight of citizen follow shots.</summary>
        [SettingsUIHidden]
        public int FollowCitizenWeight
        {
            get => m_FollowCitizenWeight;
            set => m_FollowCitizenWeight = SettingsSchema.ShotTypeWeight.Clamp(value);
        }

        /// <summary>Gets or sets whether street drives take part in the screensaver.</summary>
        [SettingsUIHidden]
        public bool StreetDriveEnabled { get; set; }

        /// <summary>Gets or sets the relative weight of street drives.</summary>
        [SettingsUIHidden]
        public int StreetDriveWeight
        {
            get => m_StreetDriveWeight;
            set => m_StreetDriveWeight = SettingsSchema.ShotTypeWeight.Clamp(value);
        }

        /// <summary>
        /// Gets or sets the slowest speed of a street drive in kilometers per hour. Use
        /// <see cref="SetShotTypeMinSpeed"/> to keep it below the fastest speed.
        /// </summary>
        [SettingsUIHidden]
        public float StreetDriveMinSpeedKilometersPerHour
        {
            get => m_StreetDriveMinSpeedKilometersPerHour;
            set => m_StreetDriveMinSpeedKilometersPerHour = SettingsSchema.StreetDriveSpeedKilometersPerHour.Limits.Clamp(value);
        }

        /// <summary>
        /// Gets or sets the fastest speed of a street drive in kilometers per hour. Use
        /// <see cref="SetShotTypeMaxSpeed"/> to keep it above the slowest speed.
        /// </summary>
        [SettingsUIHidden]
        public float StreetDriveMaxSpeedKilometersPerHour
        {
            get => m_StreetDriveMaxSpeedKilometersPerHour;
            set => m_StreetDriveMaxSpeedKilometersPerHour = SettingsSchema.StreetDriveSpeedKilometersPerHour.Limits.Clamp(value);
        }

        /// <summary>
        /// Gets or sets whether follow shots are shown while the game is paused. The camera then circles slowly around
        /// a vehicle or citizen standing still; otherwise follow shots are skipped while paused.
        /// </summary>
        [SettingsUISection(OptionsTab, ScreensaverGroup)]
        public bool FollowShotsWhilePaused { get; set; }

        /// <summary>
        /// Gets or sets which input ends the screensaver. Escape always does; the game's simulation speed keys never do.
        /// </summary>
        [SettingsUISection(OptionsTab, ScreensaverGroup)]
        public ScreensaverExitInput ScreensaverExitInput { get; set; }

        /// <summary>
        /// Gets or sets whether the game's visual style also applies in photo mode. If not, photo mode shows the plain
        /// image, so the user can compose their own shot.
        /// </summary>
        [SettingsUISection(OptionsTab, VisualStyleGroup)]
        public bool KeepStyleInPhotoMode { get; set; }

        /// <summary>Gets or sets the focal length of the miniature lens in millimeters.</summary>
        [SettingsUIHidden]
        public int LensFocalLengthMillimeters
        {
            get => m_LensFocalLengthMillimeters;
            set => m_LensFocalLengthMillimeters = SettingsSchema.LensFocalLengthMillimeters.Clamp(value);
        }

        /// <summary>Gets or sets the horizontal shift of the miniature lens, as a fraction of the sensor width.</summary>
        [SettingsUIHidden]
        public float LensHorizontalShift
        {
            get => m_LensHorizontalShift;
            set => m_LensHorizontalShift = SettingsSchema.LensShift.Clamp(value);
        }

        /// <summary>Gets or sets the vertical shift of the miniature lens, as a fraction of the sensor height.</summary>
        [SettingsUIHidden]
        public float LensVerticalShift
        {
            get => m_LensVerticalShift;
            set => m_LensVerticalShift = SettingsSchema.LensShift.Clamp(value);
        }

        /// <summary>Gets or sets the vertical position of the sharp band in percent of the image height from the bottom.</summary>
        [SettingsUIHidden]
        public int FocusBandPositionPercent
        {
            get => m_FocusBandPositionPercent;
            set => m_FocusBandPositionPercent = SettingsSchema.FocusBandPositionPercent.Clamp(value);
        }

        /// <summary>Gets or sets the blur of the foreground (bottom of the image) in percent of the background's blur.</summary>
        [SettingsUIHidden]
        public int ForegroundBlurPercent
        {
            get => m_ForegroundBlurPercent;
            set => m_ForegroundBlurPercent = SettingsSchema.ForegroundBlurPercent.Clamp(value);
        }

        /// <summary>Gets or sets the number of aperture blades, which shapes out-of-focus highlights.</summary>
        [SettingsUIHidden]
        public int ApertureBladeCount
        {
            get => m_ApertureBladeCount;
            set => m_ApertureBladeCount = SettingsSchema.ApertureBladeCount.Clamp(value);
        }

        /// <summary>Gets or sets the amount of local contrast (clarity) in percent.</summary>
        [SettingsUIHidden]
        public int ClarityPercent
        {
            get => m_ClarityPercent;
            set => m_ClarityPercent = SettingsSchema.ClarityPercent.Clamp(value);
        }

        /// <summary>Gets or sets the share of the atmospheric haze removed by the miniature style in percent.</summary>
        [SettingsUIHidden]
        public int HazeReductionPercent
        {
            get => m_HazeReductionPercent;
            set => m_HazeReductionPercent = SettingsSchema.HazeReductionPercent.Clamp(value);
        }

        /// <summary>Gets or sets how much the image corners are darkened in percent.</summary>
        [SettingsUIHidden]
        public int VignettePercent
        {
            get => m_VignettePercent;
            set => m_VignettePercent = SettingsSchema.VignettePercent.Clamp(value);
        }

        /// <summary>Gets or sets how strongly bright spots dominate the blur in percent.</summary>
        [SettingsUIHidden]
        public int HighlightBoostPercent
        {
            get => m_HighlightBoostPercent;
            set => m_HighlightBoostPercent = SettingsSchema.HighlightBoostPercent.Clamp(value);
        }

        /// <summary>
        /// Resets the settings of the options page when its button is confirmed. The panel's settings are kept.
        /// </summary>
        /// <remarks>
        /// The game shows a write-only property with these attributes as a button with a confirmation dialog and
        /// saves the settings afterwards.
        /// </remarks>
        [SettingsUISection(OptionsTab, ResetGroup)]
        [SettingsUIButton]
        [SettingsUIConfirmation]
        public bool ResetOptions
        {
            set
            {
                ModLog.Logger.Info("Resetting the options page settings to their defaults.");
                ResetOptionsSettings();
            }
        }

        /// <summary>
        /// Resets every setting to its shipped default value.
        /// </summary>
        public override void SetDefaults()
        {
            ResetPanelSettings();
            ResetOptionsSettings();
        }

        /// <summary>
        /// Resets the settings edited in the mod's panel, including the session settings, to their defaults.
        /// </summary>
        public void ResetPanelSettings()
        {
            StyleInScreensaver = SettingsSchema.DefaultStyleInScreensaver;
            ResetMiniatureStyle();
            ShotDurationSeconds = SettingsSchema.DefaultShotDurationSeconds;
            TransitionSeconds = SettingsSchema.DefaultTransitionSeconds;

            foreach (ShotType type in ShotTypes.All)
            {
                SetShotTypeEnabled(type, SettingsSchema.DefaultShotTypeEnabled);
                SetShotTypeWeight(type, SettingsSchema.DefaultShotTypeWeight);
                if (SettingsSchema.TryGetShotSpeed(type, out ShotSpeedSchema speed))
                {
                    SetShotSpeed(type, speed.Defaults);
                }
            }

            ResetSessionSettings();
        }

        /// <summary>
        /// Resets all settings of the miniature style to their defaults. Where the style is applied is kept.
        /// </summary>
        public void ResetMiniatureStyle()
        {
            MiniatureLensEnabled = SettingsSchema.DefaultMiniatureLensEnabled;
            MiniatureClarityEnabled = SettingsSchema.DefaultMiniatureClarityEnabled;
            MiniatureHazeReductionEnabled = SettingsSchema.DefaultMiniatureHazeReductionEnabled;
            MiniatureLensEffectsEnabled = SettingsSchema.DefaultMiniatureLensEffectsEnabled;
            BlurStrengthPercent = SettingsSchema.DefaultBlurStrengthPercent;
            FocusBandHeightPercent = SettingsSchema.DefaultFocusBandHeightPercent;
            LensFocalLengthMillimeters = SettingsSchema.DefaultLensFocalLengthMillimeters;
            LensHorizontalShift = SettingsSchema.DefaultLensHorizontalShift;
            LensVerticalShift = SettingsSchema.DefaultLensVerticalShift;
            FocusBandPositionPercent = SettingsSchema.DefaultFocusBandPositionPercent;
            ForegroundBlurPercent = SettingsSchema.DefaultForegroundBlurPercent;
            ApertureBladeCount = SettingsSchema.DefaultApertureBladeCount;
            ClarityPercent = SettingsSchema.DefaultClarityPercent;
            HazeReductionPercent = SettingsSchema.DefaultHazeReductionPercent;
            VignettePercent = SettingsSchema.DefaultVignettePercent;
            HighlightBoostPercent = SettingsSchema.DefaultHighlightBoostPercent;
        }

        /// <summary>
        /// Resets the settings shown on the options page to their defaults.
        /// </summary>
        public void ResetOptionsSettings()
        {
            foreach (OptionDefault option in s_OptionDefaults)
            {
                option.Reset(this);
            }
        }

        /// <summary>
        /// Gets the names of the properties shown on the options page that have their own reset button.
        /// </summary>
        /// <returns>The property names, in display order.</returns>
        public static IEnumerable<string> GetResettableOptionNames()
        {
            foreach (OptionDefault option in s_OptionDefaults)
            {
                yield return option.PropertyName;
            }
        }

        /// <summary>
        /// Returns whether a setting of the options page has its default value.
        /// </summary>
        /// <param name="propertyName">The name of the property, as returned by <see cref="GetResettableOptionNames"/>.</param>
        /// <returns><c>true</c> if the setting is at its default; also <c>true</c> for unknown names.</returns>
        public bool IsOptionAtDefault(string propertyName) =>
            !TryFindOption(propertyName, out OptionDefault option) || option.IsAtDefault(this);

        /// <summary>
        /// Resets a single setting of the options page to its default.
        /// </summary>
        /// <param name="propertyName">The name of the property, as returned by <see cref="GetResettableOptionNames"/>.</param>
        /// <returns><c>false</c> if no option of that name has a reset.</returns>
        public bool ResetOption(string propertyName)
        {
            if (!TryFindOption(propertyName, out OptionDefault option))
            {
                return false;
            }

            option.Reset(this);
            return true;
        }

        /// <summary>
        /// Returns the settings that only last for one session to their defaults.
        /// </summary>
        /// <remarks>
        /// A player who left the game with a visual style on and returns months later might not remember the mod and
        /// wonder why the game looks blurred. The style in the game is therefore switched off with every save load; a
        /// game restart starts with the default anyway, because the setting is not saved.
        /// </remarks>
        public void ResetSessionSettings()
        {
            StyleInGame = SettingsSchema.DefaultStyleInGame;
        }

        /// <summary>
        /// Returns the miniature lens described by the lens settings.
        /// </summary>
        /// <returns>The lens to put on the camera.</returns>
        public MiniatureLens GetMiniatureLens() =>
            new MiniatureLens(LensFocalLengthMillimeters, LensHorizontalShift, LensVerticalShift);

        /// <summary>
        /// Returns the local contrast described by the look settings. Whether it is wanted at all is decided by
        /// <see cref="MiniatureClarityEnabled"/>.
        /// </summary>
        /// <returns>The clarity to apply to the sharp area.</returns>
        public Clarity GetClarity() => new Clarity(Percentage.ToFraction(ClarityPercent));

        /// <summary>
        /// Returns the shape of the tilt-shift blur described by the panel's and the blur settings.
        /// </summary>
        /// <returns>The sharp band, the blur strength on both sides and the aperture.</returns>
        public ScreenBlurShape GetScreenBlurShape() =>
            ScreenBlurShape.Create(
                Percentage.ToFraction(BlurStrengthPercent),
                Percentage.ToFraction(ForegroundBlurPercent),
                Percentage.ToFraction(FocusBandPositionPercent),
                Percentage.ToFraction(FocusBandHeightPercent),
                ApertureBladeCount);

        /// <summary>
        /// Returns the lens effects described by the lens effect settings. Whether they are wanted at all is decided by
        /// <see cref="MiniatureLensEffectsEnabled"/>.
        /// </summary>
        /// <returns>Vignette and highlight boost.</returns>
        public LensEffects GetLensEffects() =>
            new LensEffects(Percentage.ToFraction(VignettePercent), Percentage.ToFraction(HighlightBoostPercent));

        /// <summary>
        /// Gets the configuration of a single shot type.
        /// </summary>
        /// <param name="type">The shot type.</param>
        /// <returns>Whether the type is enabled, its weight and, if it has one, its speed range.</returns>
        public ShotTypeSetting GetShotTypeSetting(ShotType type)
        {
            switch (type)
            {
                case ShotType.Flyover: return new ShotTypeSetting(type, FlyoverEnabled, FlyoverWeight, GetShotSpeed(type));
                case ShotType.Orbit: return new ShotTypeSetting(type, OrbitEnabled, OrbitWeight, GetShotSpeed(type));
                case ShotType.FollowVehicle: return new ShotTypeSetting(type, FollowVehicleEnabled, FollowVehicleWeight);
                case ShotType.FollowCitizen: return new ShotTypeSetting(type, FollowCitizenEnabled, FollowCitizenWeight);
                case ShotType.StreetDrive: return new ShotTypeSetting(type, StreetDriveEnabled, StreetDriveWeight, GetShotSpeed(type));
                default: throw UnknownShotType(type);
            }
        }

        /// <summary>
        /// Gets the configuration of all shot types in display order.
        /// </summary>
        /// <returns>A new list with one entry per shot type.</returns>
        public List<ShotTypeSetting> GetShotTypeSettings()
        {
            var result = new List<ShotTypeSetting>(ShotTypes.All.Count);
            foreach (ShotType type in ShotTypes.All)
            {
                result.Add(GetShotTypeSetting(type));
            }

            return result;
        }

        /// <summary>
        /// Enables or disables a shot type.
        /// </summary>
        /// <param name="type">The shot type.</param>
        /// <param name="isEnabled">Whether the shot type takes part in the screensaver.</param>
        public void SetShotTypeEnabled(ShotType type, bool isEnabled)
        {
            switch (type)
            {
                case ShotType.Flyover: FlyoverEnabled = isEnabled; break;
                case ShotType.Orbit: OrbitEnabled = isEnabled; break;
                case ShotType.FollowVehicle: FollowVehicleEnabled = isEnabled; break;
                case ShotType.FollowCitizen: FollowCitizenEnabled = isEnabled; break;
                case ShotType.StreetDrive: StreetDriveEnabled = isEnabled; break;
                default: throw UnknownShotType(type);
            }
        }

        /// <summary>
        /// Sets the relative weight of a shot type. The value is clamped to <see cref="SettingsSchema.ShotTypeWeight"/>.
        /// </summary>
        /// <param name="type">The shot type.</param>
        /// <param name="weight">The relative likelihood of the shot type being chosen.</param>
        public void SetShotTypeWeight(ShotType type, int weight)
        {
            switch (type)
            {
                case ShotType.Flyover: FlyoverWeight = weight; break;
                case ShotType.Orbit: OrbitWeight = weight; break;
                case ShotType.FollowVehicle: FollowVehicleWeight = weight; break;
                case ShotType.FollowCitizen: FollowCitizenWeight = weight; break;
                case ShotType.StreetDrive: StreetDriveWeight = weight; break;
                default: throw UnknownShotType(type);
            }
        }

        /// <summary>
        /// Sets the slowest speed of a shot type, clamped to its allowed speeds. A fastest speed below it is raised to
        /// it, so the range stays valid.
        /// </summary>
        /// <param name="type">The shot type.</param>
        /// <param name="speed">The slowest speed in the unit of the shot type.</param>
        /// <returns><c>false</c> if the shot type has no speed setting.</returns>
        public bool SetShotTypeMinSpeed(ShotType type, float speed)
        {
            if (!SettingsSchema.TryGetShotSpeed(type, out ShotSpeedSchema schema))
            {
                return false;
            }

            SetShotSpeed(type, GetShotSpeed(type).WithMin(schema.Limits.Clamp(speed)));
            return true;
        }

        /// <summary>
        /// Sets the fastest speed of a shot type, clamped to its allowed speeds. A slowest speed above it is lowered to
        /// it, so the range stays valid.
        /// </summary>
        /// <param name="type">The shot type.</param>
        /// <param name="speed">The fastest speed in the unit of the shot type.</param>
        /// <returns><c>false</c> if the shot type has no speed setting.</returns>
        public bool SetShotTypeMaxSpeed(ShotType type, float speed)
        {
            if (!SettingsSchema.TryGetShotSpeed(type, out ShotSpeedSchema schema))
            {
                return false;
            }

            SetShotSpeed(type, GetShotSpeed(type).WithMax(schema.Limits.Clamp(speed)));
            return true;
        }

        /// <summary>
        /// Returns whether the screensaver has at least one shot type it may show.
        /// </summary>
        /// <returns>
        /// <c>true</c> if at least one shot type is enabled that the screensaver's visual style does not exclude.
        /// </returns>
        public bool CanStartScreensaver() => ShotTypes.AnySelectable(GetShotTypeSettings(), StyleInScreensaver);

        /// <summary>
        /// The two ends are stored separately, so a hand-edited settings file may have them swapped; the range is
        /// built from them in either order.
        /// </summary>
        private FloatRange GetShotSpeed(ShotType type)
        {
            switch (type)
            {
                case ShotType.Flyover: return FloatRange.Spanning(FlyoverMinSpeedKilometersPerHour, FlyoverMaxSpeedKilometersPerHour);
                case ShotType.Orbit: return FloatRange.Spanning(OrbitMinSpeedDegreesPerSecond, OrbitMaxSpeedDegreesPerSecond);
                case ShotType.StreetDrive:
                    return FloatRange.Spanning(StreetDriveMinSpeedKilometersPerHour, StreetDriveMaxSpeedKilometersPerHour);
                default: throw UnknownShotType(type);
            }
        }

        private void SetShotSpeed(ShotType type, FloatRange speed)
        {
            switch (type)
            {
                case ShotType.Flyover:
                    FlyoverMinSpeedKilometersPerHour = speed.Min;
                    FlyoverMaxSpeedKilometersPerHour = speed.Max;
                    break;
                case ShotType.Orbit:
                    OrbitMinSpeedDegreesPerSecond = speed.Min;
                    OrbitMaxSpeedDegreesPerSecond = speed.Max;
                    break;
                case ShotType.StreetDrive:
                    StreetDriveMinSpeedKilometersPerHour = speed.Min;
                    StreetDriveMaxSpeedKilometersPerHour = speed.Max;
                    break;
                default: throw UnknownShotType(type);
            }
        }

        private static ArgumentOutOfRangeException UnknownShotType(ShotType type) =>
            new ArgumentOutOfRangeException(nameof(type), type, "Unknown shot type.");

        private static VisualStyle ValidStyleOrDefault(VisualStyle style, VisualStyle fallback) =>
            VisualStyles.TryFromValue((int)style, out VisualStyle valid) ? valid : fallback;

        private static bool TryFindOption(string propertyName, out OptionDefault option)
        {
            foreach (OptionDefault candidate in s_OptionDefaults)
            {
                if (candidate.PropertyName == propertyName)
                {
                    option = candidate;
                    return true;
                }
            }

            option = default;
            return false;
        }

        /// <summary>
        /// How a setting of the options page compares with and returns to its default.
        /// </summary>
        private readonly struct OptionDefault
        {
            private readonly Func<ModSettings, bool> m_IsAtDefault;
            private readonly Action<ModSettings> m_Reset;

            public OptionDefault(string propertyName, Func<ModSettings, bool> isAtDefault, Action<ModSettings> reset)
            {
                PropertyName = propertyName;
                m_IsAtDefault = isAtDefault;
                m_Reset = reset;
            }

            public string PropertyName { get; }

            public bool IsAtDefault(ModSettings settings) => m_IsAtDefault(settings);

            public void Reset(ModSettings settings) => m_Reset(settings);
        }
    }
}
