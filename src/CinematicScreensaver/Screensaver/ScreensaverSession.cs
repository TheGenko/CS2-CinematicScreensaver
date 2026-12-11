using System;
using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Screensaver;
using CinematicScreensaver.Core.Screensaver.Shots;
using CinematicScreensaver.Settings;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Carries out the screensaver's steps in the game and keeps track of everything it has changed, so all of it can
    /// be put back.
    /// </summary>
    /// <remarks>
    /// <see cref="ScreensaverFlow"/> decides when each step happens; this class decides how. Every change to the game
    /// (hidden interface and world overlay, blocked input, camera, fade) is undone either by the matching step of the
    /// flow or, when the screensaver has to stop at once, by <see cref="Abort"/>.
    /// </remarks>
    internal sealed class ScreensaverSession : IScreensaverHost, IDisposable
    {
        private readonly ModSettings m_Settings;
        private readonly ScreensaverCamera m_Camera;
        private readonly ShotDirector m_Director;
        private readonly UserInputMonitor m_InputMonitor;
        private readonly WorldOverlaySystem m_WorldOverlay;
        private readonly InterfaceVisibility m_Interface = new InterfaceVisibility();
        private readonly GameInputBlocker m_InputBlocker = new GameInputBlocker();
        private readonly ScreenFade m_Fade;
        private IShot? m_Shot;
        private bool m_IsWaitingForButtonRelease;

        /// <summary>
        /// Creates a session.
        /// </summary>
        /// <param name="settings">The settings that configure the shots.</param>
        /// <param name="camera">The screensaver's camera.</param>
        /// <param name="director">Chooses and creates the shots.</param>
        /// <param name="inputMonitor">Tells when the user has let go of all keys and buttons.</param>
        /// <param name="worldOverlay">Hides names and icons drawn into the world.</param>
        public ScreensaverSession(
            ModSettings settings,
            ScreensaverCamera camera,
            ShotDirector director,
            UserInputMonitor inputMonitor,
            WorldOverlaySystem worldOverlay)
        {
            m_Settings = settings ?? throw new ArgumentNullException(nameof(settings));
            m_Camera = camera ?? throw new ArgumentNullException(nameof(camera));
            m_Director = director ?? throw new ArgumentNullException(nameof(director));
            m_InputMonitor = inputMonitor ?? throw new ArgumentNullException(nameof(inputMonitor));
            m_WorldOverlay = worldOverlay ?? throw new ArgumentNullException(nameof(worldOverlay));
            m_Fade = new ScreenFade();
        }

        /// <summary>Gets whether the screensaver's camera has taken over from the game's camera.</summary>
        public bool IsControllingCamera => m_Camera.IsControlling;

        /// <summary>Gets the user's duration of the transition between two shots, in seconds.</summary>
        public float TransitionSeconds => m_Settings.TransitionSeconds;

        /// <summary>
        /// Returns whether the screensaver can start now.
        /// </summary>
        /// <returns><c>true</c> if a shot type is enabled and the camera can be taken over.</returns>
        public bool CanStart() => m_Settings.CanStartScreensaver() && m_Camera.CanTakeOver();

        /// <inheritdoc />
        public void HideInterface()
        {
            m_IsWaitingForButtonRelease = false;
            m_InputMonitor.Reset();
            m_Interface.Hide();
            m_WorldOverlay.Hide();
            m_InputBlocker.Block();
        }

        /// <inheritdoc />
        public void TakeOverCamera()
        {
            if (!m_Camera.TakeOver())
            {
                // The flow then finds no shot to show and returns to the game.
                ModLog.Logger.Warn("The screensaver could not take over the camera.");
            }
        }

        /// <inheritdoc />
        public bool IsCameraSettled() => m_Camera.IsSettled();

        /// <inheritdoc />
        public bool TryStartNextShot(out float durationSeconds)
        {
            m_Shot = null;
            durationSeconds = 0f;
            if (!m_Camera.IsControlling)
            {
                return false;
            }

            // Photo mode and first-person cameras cannot be active while the screensaver controls the camera, so the
            // screensaver style alone decides whether the miniature look applies.
            var request = new ShotRequest(
                m_Settings.ShotDurationSeconds,
                m_Camera.VerticalFieldOfViewDegrees,
                m_Settings.StyleInScreensaver == VisualStyle.Miniature,
                m_Settings.FollowShotsWhilePaused);
            if (!m_Director.TryCreateNextShot(m_Settings.GetShotTypeSettings(), request, out IShot? shot, out ShotType type)
                || shot == null)
            {
                ModLog.Logger.Warn("The screensaver has no shot to show (no enabled shot type is possible in this city).");
                return false;
            }

            ModLog.Logger.InfoFormat("Screensaver shot: {0}, {1} s.", type, shot.DurationSeconds);
            m_Shot = shot;
            durationSeconds = shot.DurationSeconds;
            return true;
        }

        /// <inheritdoc />
        public void ReleaseCamera()
        {
            m_Shot = null;
            m_Camera.Release();
        }

        /// <inheritdoc />
        public void RestoreInterface()
        {
            m_Interface.Restore();

            // The key that ended the screensaver must not reach the game, e.g. Escape opening the pause menu.
            m_IsWaitingForButtonRelease = true;
        }

        /// <inheritdoc />
        public void RestoreWorldOverlay() => m_WorldOverlay.Restore();

        /// <summary>
        /// Moves the camera along the current shot and applies the fade. Call every frame after the flow's update,
        /// also while the screensaver is idle.
        /// </summary>
        /// <param name="flow">The screensaver's state machine.</param>
        public void Update(ScreensaverFlow flow)
        {
            if (flow.IsShotActive && m_Shot != null)
            {
                if (m_Shot.TryEvaluate(flow.ShotElapsedSeconds, out CameraPose pose))
                {
                    m_Camera.Apply(pose);
                }
                else
                {
                    ModLog.Logger.InfoFormat(
                        "Screensaver shot ended after {0:F1} s: its subject has arrived, entered a building or gone underground.",
                        flow.ShotElapsedSeconds);
                    flow.EndShotEarly();
                }
            }

            m_Fade.SetLevel(flow.FadeLevel);

            if (m_IsWaitingForButtonRelease && !m_InputMonitor.IsAnyButtonHeld())
            {
                m_IsWaitingForButtonRelease = false;
                m_InputBlocker.Unblock();
            }
        }

        /// <summary>
        /// Puts everything back at once, without fades, e.g. when a save is loaded or the mod fails.
        /// </summary>
        public void Abort()
        {
            m_Shot = null;
            m_IsWaitingForButtonRelease = false;
            m_Camera.Release();
            m_Interface.Restore();
            m_WorldOverlay.Restore();
            m_InputBlocker.Unblock();
            m_Fade.Clear();
        }

        /// <summary>
        /// Puts everything back and destroys the fade volume.
        /// </summary>
        public void Dispose()
        {
            Abort();
            m_Fade.Dispose();
        }
    }
}
