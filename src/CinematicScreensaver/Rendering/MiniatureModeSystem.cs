using System;
using CinematicScreensaver.Compatibility;
using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Miniature;
using CinematicScreensaver.Rendering.MiniatureLook;
using CinematicScreensaver.Screensaver;
using CinematicScreensaver.Settings;
using Colossal.Serialization.Entities;
using Game;
using Game.Rendering;

namespace CinematicScreensaver.Rendering
{
    /// <summary>
    /// Applies the miniature mode every frame while it is enabled for the current context: the tilt-shift blur and
    /// the optional parts (lens on the camera, clarity, haze reduction, lens effects).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Blur, clarity and lens effects are rendered by the mod's shader (<see cref="MiniatureLookOverride"/>), the lens
    /// is put on the active camera controller (<see cref="CameraLensOverride"/>) and the haze is thinned out
    /// (<see cref="HazeOverride"/>). Photo mode's camera gets the lens as a starting value of its own lens settings
    /// (<see cref="PhotoModeLensHandover"/>).
    /// </para>
    /// <para>
    /// Whenever a part is not wanted (see <see cref="MiniatureModeContext"/>, or outside a loaded city) its override
    /// is released, so the game's own settings apply unchanged.
    /// </para>
    /// <para>
    /// The game creates the system, so its dependencies cannot go through a constructor; call
    /// <see cref="Initialize"/> once right after creation.
    /// </para>
    /// </remarks>
    public sealed partial class MiniatureModeSystem : GameSystemBase
    {
        private ModSettings? m_Settings;
        private IScreensaverState? m_Screensaver;
        private CameraUpdateSystem? m_CameraUpdateSystem;
        private ClimateRenderSystem? m_ClimateRenderSystem;
        private PhotoModeProbe? m_PhotoModeProbe;
        private PhotoModeLensSettings? m_PhotoModeLensSettings;
        private PhotoModeLensHandover? m_PhotoModeLensHandover;
        private FirstPersonCameraDetector? m_FirstPersonDetector;
        private CameraLensOverride? m_LensOverride;
        private MiniatureLookOverride? m_LookOverride;
        private HazeOverride? m_HazeOverride;
        private bool m_IsCityLoaded;

        /// <summary>
        /// Connects the system to the user settings and the screensaver.
        /// </summary>
        /// <param name="settings">The mod settings that enable and tune the miniature mode.</param>
        /// <param name="screensaver">
        /// Tells whether the screensaver controls the camera, which selects the screensaver's miniature mode toggle
        /// instead of the in-game one.
        /// </param>
        /// <exception cref="InvalidOperationException">Thrown if the system has already been initialized.</exception>
        public void Initialize(ModSettings settings, IScreensaverState screensaver)
        {
            if (m_Settings != null)
            {
                throw new InvalidOperationException($"{nameof(MiniatureModeSystem)} is already initialized.");
            }

            m_Settings = settings ?? throw new ArgumentNullException(nameof(settings));
            m_Screensaver = screensaver ?? throw new ArgumentNullException(nameof(screensaver));
        }

        /// <inheritdoc />
        protected override void OnCreate()
        {
            base.OnCreate();

            m_CameraUpdateSystem = World.GetOrCreateSystemManaged<CameraUpdateSystem>();
            m_ClimateRenderSystem = World.GetOrCreateSystemManaged<ClimateRenderSystem>();
            var photoMode = World.GetOrCreateSystemManaged<PhotoModeRenderSystem>();
            m_PhotoModeProbe = new PhotoModeProbe(photoMode);
            m_PhotoModeLensSettings = new PhotoModeLensSettings(photoMode);
            m_PhotoModeLensHandover = new PhotoModeLensHandover();
            m_FirstPersonDetector = new FirstPersonCameraDetector(World);
            m_LensOverride = new CameraLensOverride();
            m_HazeOverride = new HazeOverride();

            // Without the shader the lens and the haze reduction still work.
            m_LookOverride = MiniatureLookOverride.TryCreate(out MiniatureLookOverride? lookOverride) ? lookOverride : null;
        }

        /// <inheritdoc />
        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            base.OnGamePreload(purpose, mode);

            // The camera is about to be reset; never carry the mode over into another city or the main menu.
            m_IsCityLoaded = false;
            ReleaseAll();
        }

        /// <inheritdoc />
        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);

            m_IsCityLoaded = mode.IsGame();
            m_PhotoModeProbe?.Reset();
            m_PhotoModeLensSettings?.Reset();
        }

        /// <inheritdoc />
        protected override void OnUpdate()
        {
            try
            {
                UpdateMiniatureMode();
            }
            catch (Exception exception)
            {
                // A game update may have changed something this system relies on. Turn the feature off for this
                // session instead of failing every frame.
                ModLog.Logger.Error(exception, "Miniature mode failed and is disabled until the game is restarted.");
                ReleaseAll();
                Enabled = false;
            }
        }

        /// <inheritdoc />
        protected override void OnDestroy()
        {
            ReleaseLens();
            ReleasePhotoModeLens();
            m_LensOverride = null;
            m_LookOverride?.Dispose();
            m_LookOverride = null;
            m_HazeOverride?.Dispose();
            m_HazeOverride = null;
            base.OnDestroy();
        }

        private void UpdateMiniatureMode()
        {
            if (m_Settings == null || !m_IsCityLoaded || m_CameraUpdateSystem == null)
            {
                ReleaseAll();
                return;
            }

            IGameCameraController? activeController = m_CameraUpdateSystem.activeCameraController;
            var context = new MiniatureModeContext(
                m_Screensaver?.IsControllingCamera ?? false,
                m_Settings.StyleInScreensaver == VisualStyle.Miniature,
                m_Settings.StyleInGame == VisualStyle.Miniature,
                m_Settings.KeepStyleInPhotoMode,
                m_Settings.MiniatureLensEnabled,
                m_Settings.MiniatureClarityEnabled,
                m_Settings.MiniatureHazeReductionEnabled,
                m_Settings.MiniatureLensEffectsEnabled,
                m_FirstPersonDetector?.IsFirstPersonViewActive() ?? false,
                m_PhotoModeProbe?.IsPhotoModeActive() ?? false,
                activeController != null && ReferenceEquals(activeController, m_CameraUpdateSystem.cinematicCameraController),
                m_PhotoModeProbe?.IsManualDepthOfFieldActive() ?? false);

            // Photo mode first: when its lens settings are restored, the game copies the game camera's current lens
            // into photo mode's camera, so this must happen before the miniature lens is put back on the game camera.
            UpdatePhotoModeLens(context, m_Settings);
            UpdateLens(context.IsLensActive() ? activeController : null, m_Settings);
            UpdateLook(
                context.IsTiltShiftActive() ? m_Settings.GetScreenBlurShape() : ScreenBlurShape.None,
                context.IsClarityActive() ? m_Settings.GetClarity() : Clarity.None,
                context.IsLensEffectsActive() ? m_Settings.GetLensEffects() : LensEffects.None);
            UpdateHaze(context.IsHazeReductionActive(), m_Settings);
        }

        private void UpdateLook(ScreenBlurShape blurShape, Clarity clarity, LensEffects lensEffects)
        {
            UnityEngine.Camera? camera = null;
            if (m_CameraUpdateSystem != null && m_CameraUpdateSystem.TryGetViewer(out Viewer viewer))
            {
                camera = viewer.camera;
            }

            if (m_LookOverride == null || camera == null || (!blurShape.IsVisible && clarity.IsNone && lensEffects.IsNone))
            {
                ReleaseLook();
                return;
            }

            if (!m_LookOverride.IsApplied)
            {
                ModLog.Logger.Info("Miniature look applied.");
            }

            m_LookOverride.Apply(camera, blurShape, clarity, lensEffects);
        }

        private void UpdateHaze(bool isWanted, ModSettings settings)
        {
            if (m_HazeOverride == null || !isWanted)
            {
                ReleaseHaze();
                return;
            }

            if (!m_HazeOverride.IsApplied)
            {
                ModLog.Logger.Info("Haze reduction applied.");
            }

            m_HazeOverride.Apply(
                m_ClimateRenderSystem?.climateControlVolume, Percentage.ToFraction(settings.HazeReductionPercent));
        }

        private void UpdateLens(IGameCameraController? controller, ModSettings settings)
        {
            if (m_LensOverride == null || controller == null)
            {
                ReleaseLens();
                return;
            }

            if (!m_LensOverride.IsApplied)
            {
                ModLog.Logger.Info("Miniature lens applied.");
            }

            m_LensOverride.Apply(controller, settings.GetMiniatureLens());
        }

        private void UpdatePhotoModeLens(in MiniatureModeContext context, ModSettings settings)
        {
            if (m_PhotoModeLensHandover == null)
            {
                return;
            }

            PhotoModeLensStep step = m_PhotoModeLensHandover.Update(
                context.IsPhotoModeCameraActive(), context.IsLensHandedToPhotoMode());
            if (step == PhotoModeLensStep.Seed)
            {
                SeedPhotoModeLens(settings);
            }
            else if (step == PhotoModeLensStep.Restore)
            {
                RestorePhotoModeLens();
            }
        }

        private void SeedPhotoModeLens(ModSettings settings)
        {
            if (m_PhotoModeLensSettings != null &&
                m_PhotoModeLensSettings.TrySeed(settings.GetMiniatureLens(), settings.ApertureBladeCount))
            {
                ModLog.Logger.Info("Miniature lens handed to photo mode.");
            }
        }

        private void RestorePhotoModeLens()
        {
            if (m_PhotoModeLensSettings != null && m_PhotoModeLensSettings.Restore())
            {
                ModLog.Logger.Info("Photo mode lens settings restored.");
            }
        }

        private void ReleaseAll()
        {
            // The game camera gets its own lens back first; restoring photo mode's settings copies it (see
            // UpdateMiniatureMode).
            ReleaseLens();
            ReleasePhotoModeLens();
            ReleaseLook();
            ReleaseHaze();
        }

        private void ReleaseLook()
        {
            if (m_LookOverride != null && m_LookOverride.IsApplied)
            {
                m_LookOverride.Release();
                ModLog.Logger.Info("Miniature look released.");
            }
        }

        private void ReleaseHaze()
        {
            if (m_HazeOverride != null && m_HazeOverride.IsApplied)
            {
                m_HazeOverride.Release();
                ModLog.Logger.Info("Haze reduction released.");
            }
        }

        private void ReleasePhotoModeLens()
        {
            if (m_PhotoModeLensHandover?.Release() == PhotoModeLensStep.Restore)
            {
                RestorePhotoModeLens();
            }
        }

        private void ReleaseLens()
        {
            if (m_LensOverride != null && m_LensOverride.IsApplied)
            {
                m_LensOverride.Release();
                ModLog.Logger.Info("Miniature lens released.");
            }
        }
    }
}
