using CinematicScreensaver.Core.Screensaver;

namespace CinematicScreensaver.Core
{
    /// <summary>
    /// Defines the default value and the allowed range of every user setting.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The single source of truth for setting limits: the settings class clamps against these ranges, and the UI
    /// module receives them through a binding.
    /// </para>
    /// <para>
    /// The miniature defaults imitate a photo of a model: a long lens, a wide-open aperture with a narrow sharp band,
    /// crisp detail, clear air and a slight vignette.
    /// </para>
    /// </remarks>
    public static class SettingsSchema
    {
        /// <summary>Smallest value of a percentage setting: off.</summary>
        public const int MinPercent = 0;

        /// <summary>Largest value of a percentage setting that cannot exceed the whole.</summary>
        public const int MaxPercent = 100;

        /// <summary>
        /// Default visual style of the screensaver: none, so the screensaver first shows the city as the game renders
        /// it, and a style is something the user chooses.
        /// </summary>
        public const VisualStyle DefaultStyleInScreensaver = VisualStyle.None;

        /// <summary>
        /// Default visual style of the regular game: none, so the game never starts with an unexpected look. Not
        /// persisted; it returns to this value with every game start and save load.
        /// </summary>
        public const VisualStyle DefaultStyleInGame = VisualStyle.None;

        /// <summary>
        /// Default for whether follow shots circle a standing subject while the game is paused. On: seen from all
        /// sides, a standing vehicle or citizen looks like a model.
        /// </summary>
        public const bool DefaultFollowShotsWhilePaused = true;

        /// <summary>
        /// Default for the input that ends the screensaver: only Escape, so screenshots and the speed keys do not end it.
        /// </summary>
        public const ScreensaverExitInput DefaultScreensaverExitInput = ScreensaverExitInput.EscapeOnly;

        /// <summary>Default for whether the game's visual style also applies in photo mode.</summary>
        public const bool DefaultKeepStyleInPhotoMode = true;

        /// <summary>Default for whether the miniature mode also changes the camera lens.</summary>
        public const bool DefaultMiniatureLensEnabled = true;

        /// <summary>Default for whether the miniature mode adds local contrast (clarity).</summary>
        public const bool DefaultMiniatureClarityEnabled = true;

        /// <summary>Default for whether the miniature mode thins out the atmospheric haze.</summary>
        public const bool DefaultMiniatureHazeReductionEnabled = true;

        /// <summary>Default for whether the miniature mode adds lens effects (vignette, bright bokeh).</summary>
        public const bool DefaultMiniatureLensEffectsEnabled = true;

        /// <summary>
        /// Default blur strength in percent of the largest blur: the strength of a wide-open aperture close to the
        /// subject, strong enough to read as a miniature without hiding the city.
        /// </summary>
        public const int DefaultBlurStrengthPercent = 50;

        /// <summary>
        /// Default height of the sharp band in percent of the image height. Macro shots of models have a depth of
        /// field of a few centimeters, which leaves only a narrow strip in focus.
        /// </summary>
        public const int DefaultFocusBandHeightPercent = 12;

        /// <summary>Largest height of the sharp band in percent of the image height.</summary>
        public const int MaxFocusBandHeightPercent = 50;

        /// <summary>
        /// Default vertical position of the sharp band in percent of the image height from the bottom: slightly below
        /// the center, where the main subject of a picture looking down at a model usually sits.
        /// </summary>
        public const int DefaultFocusBandPositionPercent = 45;

        /// <summary>Lowest position of the sharp band in percent of the image height from the bottom.</summary>
        public const int MinFocusBandPositionPercent = 20;

        /// <summary>Highest position of the sharp band in percent of the image height from the bottom.</summary>
        public const int MaxFocusBandPositionPercent = 80;

        /// <summary>
        /// Default blur of the foreground (bottom of the image) in percent of the background's blur. A softer
        /// foreground keeps the transition to the sharp band calm, which makes the effect read better.
        /// </summary>
        public const int DefaultForegroundBlurPercent = 50;

        /// <summary>
        /// Default number of aperture blades: six, which shape out-of-focus highlights into the hexagons that are
        /// most easily recognized as lens bokeh.
        /// </summary>
        public const int DefaultApertureBladeCount = 6;

        /// <summary>Smallest number of aperture blades (as in photo mode).</summary>
        public const int MinApertureBladeCount = 3;

        /// <summary>Largest number of aperture blades (as in photo mode).</summary>
        public const int MaxApertureBladeCount = 11;

        /// <summary>
        /// Default focal length of the miniature lens in millimeters: a telephoto lens, whose narrow view and flat
        /// perspective resemble a close-up of a diorama. The game's own camera corresponds to about 45 mm.
        /// </summary>
        public const int DefaultLensFocalLengthMillimeters = 200;

        /// <summary>Smallest focal length of the miniature lens in millimeters.</summary>
        public const int MinLensFocalLengthMillimeters = 20;

        /// <summary>Largest focal length of the miniature lens in millimeters.</summary>
        public const int MaxLensFocalLengthMillimeters = 400;

        /// <summary>Default horizontal lens shift, as a fraction of the sensor width.</summary>
        public const float DefaultLensHorizontalShift = 0f;

        /// <summary>
        /// Default vertical lens shift, as a fraction of the sensor height. Without a shift, vertical lines converge
        /// like in a photo taken looking down at a model.
        /// </summary>
        public const float DefaultLensVerticalShift = 0f;

        /// <summary>Smallest lens shift in either direction, as a fraction of the sensor size (as in photo mode).</summary>
        public const float MinLensShift = -1f;

        /// <summary>Largest lens shift in either direction, as a fraction of the sensor size (as in photo mode).</summary>
        public const float MaxLensShift = 1f;

        /// <summary>Default amount of local contrast (clarity) in percent.</summary>
        public const int DefaultClarityPercent = 25;

        /// <summary>
        /// Default share of the atmospheric haze removed in percent. A model sits in a room with clear air, so
        /// almost no haze should remain.
        /// </summary>
        public const int DefaultHazeReductionPercent = 90;

        /// <summary>Largest haze reduction in percent (see <c>HazeReduction.MaxReductionFraction</c>).</summary>
        public const int MaxHazeReductionPercent = 95;

        /// <summary>Default darkening of the image corners in percent, about the natural vignetting of a normal lens.</summary>
        public const int DefaultVignettePercent = 25;

        /// <summary>Default emphasis of bright out-of-focus highlights in percent.</summary>
        public const int DefaultHighlightBoostPercent = 50;

        /// <summary>Default duration of a single screensaver shot in seconds.</summary>
        public const int DefaultShotDurationSeconds = 15;

        /// <summary>
        /// Default duration of the transition between two shots in seconds: half of it to fade to black, half to fade
        /// the next shot in.
        /// </summary>
        public const float DefaultTransitionSeconds = 1f;

        /// <summary>Number of decimal places of the transition slider: tenths of a second.</summary>
        public const int TransitionFractionDigits = 1;

        /// <summary>Default for whether a shot type takes part in the screensaver.</summary>
        public const bool DefaultShotTypeEnabled = true;

        /// <summary>Default relative weight of a shot type. All types share it, so they are equally likely.</summary>
        public const int DefaultShotTypeWeight = 5;

        /// <summary>Allowed blur strength in percent of the largest blur.</summary>
        public static readonly IntRange BlurStrengthPercent = new IntRange(MinPercent, MaxPercent);

        /// <summary>Allowed height of the sharp band in percent of the image height.</summary>
        public static readonly IntRange FocusBandHeightPercent = new IntRange(MinPercent, MaxFocusBandHeightPercent);

        /// <summary>Allowed position of the sharp band in percent of the image height from the bottom.</summary>
        public static readonly IntRange FocusBandPositionPercent =
            new IntRange(MinFocusBandPositionPercent, MaxFocusBandPositionPercent);

        /// <summary>Allowed blur of the foreground in percent of the background's blur.</summary>
        public static readonly IntRange ForegroundBlurPercent = new IntRange(MinPercent, MaxPercent);

        /// <summary>Allowed number of aperture blades.</summary>
        public static readonly IntRange ApertureBladeCount = new IntRange(MinApertureBladeCount, MaxApertureBladeCount);

        /// <summary>Allowed focal length of the miniature lens in millimeters.</summary>
        public static readonly IntRange LensFocalLengthMillimeters =
            new IntRange(MinLensFocalLengthMillimeters, MaxLensFocalLengthMillimeters);

        /// <summary>Allowed lens shift in either direction, as a fraction of the sensor size.</summary>
        public static readonly FloatRange LensShift = new FloatRange(MinLensShift, MaxLensShift);

        /// <summary>Allowed amount of local contrast in percent.</summary>
        public static readonly IntRange ClarityPercent = new IntRange(MinPercent, MaxPercent);

        /// <summary>Allowed haze reduction in percent.</summary>
        public static readonly IntRange HazeReductionPercent = new IntRange(MinPercent, MaxHazeReductionPercent);

        /// <summary>Allowed darkening of the image corners in percent.</summary>
        public static readonly IntRange VignettePercent = new IntRange(MinPercent, MaxPercent);

        /// <summary>Allowed emphasis of bright out-of-focus highlights in percent.</summary>
        public static readonly IntRange HighlightBoostPercent = new IntRange(MinPercent, MaxPercent);

        /// <summary>Allowed duration of a single screensaver shot in seconds.</summary>
        public static readonly IntRange ShotDurationSeconds = new IntRange(5, 60);

        /// <summary>
        /// Allowed duration of the transition between two shots in seconds. Zero cuts straight to the next shot. The
        /// largest value leaves part of the shortest shot unfaded.
        /// </summary>
        public static readonly FloatRange TransitionSeconds = new FloatRange(0f, 4f);

        /// <summary>
        /// Speeds of the flyover in kilometers per hour, from a slow walk to a fast helicopter. The default range moves
        /// the camera across the framed area slowly enough to follow the city.
        /// </summary>
        public static readonly ShotSpeedSchema FlyoverSpeedKilometersPerHour =
            new ShotSpeedSchema(ShotSpeedUnit.KilometersPerHour, new FloatRange(5f, 200f), new FloatRange(20f, 100f), fractionDigits: 0);

        /// <summary>
        /// Speeds of the orbit in degrees per second. The default range turns a quarter to half way round the building
        /// in a minute, slow enough to read it from all sides.
        /// </summary>
        public static readonly ShotSpeedSchema OrbitSpeedDegreesPerSecond =
            new ShotSpeedSchema(ShotSpeedUnit.DegreesPerSecond, new FloatRange(0.5f, 20f), new FloatRange(3f, 6f), fractionDigits: 1);

        /// <summary>
        /// Cruising speeds of the street drive in kilometers per hour, on the straight; the camera slows down for bends.
        /// The default range is that of a fast drive through the city.
        /// </summary>
        public static readonly ShotSpeedSchema StreetDriveSpeedKilometersPerHour =
            new ShotSpeedSchema(ShotSpeedUnit.KilometersPerHour, new FloatRange(10f, 200f), new FloatRange(50f, 100f), fractionDigits: 0);

        /// <summary>
        /// Allowed relative weight of a shot type. The minimum is 1 because "never" is expressed by disabling the
        /// shot type, not by a weight of zero.
        /// </summary>
        public static readonly IntRange ShotTypeWeight = new IntRange(1, 10);

        /// <summary>
        /// Returns the speed setting of a shot type.
        /// </summary>
        /// <param name="type">The shot type.</param>
        /// <param name="schema">The allowed and default speeds, if the shot type has a speed setting.</param>
        /// <returns><c>false</c> for shot types that take the speed of the subject they follow.</returns>
        public static bool TryGetShotSpeed(ShotType type, out ShotSpeedSchema schema)
        {
            switch (type)
            {
                case ShotType.Flyover:
                    schema = FlyoverSpeedKilometersPerHour;
                    return true;
                case ShotType.Orbit:
                    schema = OrbitSpeedDegreesPerSecond;
                    return true;
                case ShotType.StreetDrive:
                    schema = StreetDriveSpeedKilometersPerHour;
                    return true;
                default:
                    schema = default;
                    return false;
            }
        }
    }
}
