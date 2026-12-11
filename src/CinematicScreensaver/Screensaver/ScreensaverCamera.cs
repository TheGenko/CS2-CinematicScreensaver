using CinematicScreensaver.Core.Screensaver.Shots;
using Cinemachine;
using Game;
using Game.Rendering;
using UnityEngine;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Gives the screensaver a camera of its own and hands the game's camera back afterwards.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The screensaver drives the game's cinematic camera controller, which has no movement limits and is also used by
    /// photo mode and the game's benchmark. The player's camera is only deactivated, never moved, so switching back
    /// returns exactly to where the player was.
    /// </para>
    /// <para>
    /// Cinemachine blends between cameras when the active one changes. The screensaver switches behind a black screen
    /// and cuts these blends short, so neither start nor exit shows a camera flight.
    /// </para>
    /// <para>
    /// The cinematic camera's collision check is off while the screensaver drives it: the shots keep their own
    /// clearance, and the check would push a camera grazing a tree far along its view axis, which shows as a jump.
    /// </para>
    /// </remarks>
    internal sealed class ScreensaverCamera
    {
        /// <summary>
        /// The frames to wait after a switch before the camera counts as settled. Cinemachine notices a newly active
        /// camera only in its own update after the switch, so a blend may begin one frame later.
        /// </summary>
        private const int SettleFrames = 2;

        private readonly CameraUpdateSystem m_CameraSystem;
        private readonly PhotoModeRenderSystem m_PhotoMode;
        private readonly ClipPlaneMatch m_ClipPlanes = new ClipPlaneMatch();
        private IGameCameraController? m_PreviousController;
        private CinematicCameraController? m_Controller;
        private bool m_WasInputEnabled;
        private bool m_WereCollisionsEnabled;
        private int m_FramesSinceSwitch;

        /// <summary>
        /// Creates the camera adapter.
        /// </summary>
        /// <param name="cameraSystem">The game's camera system, which owns the camera controllers.</param>
        /// <param name="photoMode">The game's photo mode, which must not be open when the screensaver takes over.</param>
        public ScreensaverCamera(CameraUpdateSystem cameraSystem, PhotoModeRenderSystem photoMode)
        {
            m_CameraSystem = cameraSystem;
            m_PhotoMode = photoMode;
        }

        /// <summary>Gets whether the screensaver currently controls the camera.</summary>
        public bool IsControlling => m_Controller != null;

        /// <summary>
        /// Gets the vertical field of view of the screensaver's camera, including a lens the miniature mode may have put
        /// on it.
        /// </summary>
        public float VerticalFieldOfViewDegrees => m_Controller != null ? m_Controller.lens.FieldOfView : 0f;

        /// <summary>
        /// Returns whether the screensaver can take over at the moment: a game camera is in use, and neither photo mode
        /// nor the game's cinematic camera already use the screensaver's camera.
        /// </summary>
        /// <returns><c>true</c> if <see cref="TakeOver"/> can succeed.</returns>
        public bool CanTakeOver()
        {
            CinematicCameraController cinematic = m_CameraSystem.cinematicCameraController;
            IGameCameraController? active = m_CameraSystem.activeCameraController;
            // Photo mode may also use the orbit camera, so the active controller alone does not tell it is closed.
            return cinematic != null && active != null && !ReferenceEquals(active, cinematic) && !m_PhotoMode.Enabled;
        }

        /// <summary>
        /// Switches to the screensaver's camera, starting where the game's camera is.
        /// </summary>
        /// <returns><c>false</c> if the camera could not be taken over.</returns>
        public bool TakeOver()
        {
            if (IsControlling || !CanTakeOver())
            {
                return false;
            }

            CinematicCameraController controller = m_CameraSystem.cinematicCameraController;
            m_PreviousController = m_CameraSystem.activeCameraController;
            m_WasInputEnabled = controller.inputEnabled;
            m_WereCollisionsEnabled = controller.collisionsEnabled;

            controller.TryMatchPosition(m_PreviousController);
            m_ClipPlanes.Apply(m_PreviousController, controller);
            controller.inputEnabled = false;
            controller.collisionsEnabled = false;
            m_CameraSystem.activeCameraController = controller;
            m_Controller = controller;
            m_FramesSinceSwitch = 0;
            return true;
        }

        /// <summary>
        /// Switches back to the camera the game used before <see cref="TakeOver"/>.
        /// </summary>
        public void Release()
        {
            CinematicCameraController? controller = m_Controller;
            IGameCameraController? previous = m_PreviousController;
            m_Controller = null;
            m_PreviousController = null;
            m_FramesSinceSwitch = 0;
            m_ClipPlanes.Restore();

            // Controllers are Unity components and may already be destroyed while a save is unloaded.
            if (controller == null)
            {
                return;
            }

            controller.inputEnabled = m_WasInputEnabled;
            controller.collisionsEnabled = m_WereCollisionsEnabled;
            if (ReferenceEquals(m_CameraSystem.activeCameraController, controller))
            {
                m_CameraSystem.activeCameraController = IsAlive(previous) ? previous : m_CameraSystem.gamePlayController;
            }
        }

        /// <summary>
        /// Returns whether the last switch has finished. Call once per frame while waiting; a blend Cinemachine has
        /// started between the cameras is cut short.
        /// </summary>
        /// <returns><c>true</c> once the image shows only the active camera.</returns>
        public bool IsSettled()
        {
            m_FramesSinceSwitch++;
            CinemachineBrain? brain = CinemachineCore.Instance.BrainCount > 0
                ? CinemachineCore.Instance.GetActiveBrain(0)
                : null;
            if (brain != null && brain.IsBlending)
            {
                brain.ActiveBlend = null;
                return false;
            }

            return m_FramesSinceSwitch > SettleFrames;
        }

        /// <summary>
        /// Puts the screensaver's camera at a pose.
        /// </summary>
        /// <param name="pose">Where the camera should be and look.</param>
        public void Apply(in CameraPose pose)
        {
            if (m_Controller == null)
            {
                return;
            }

            m_Controller.position = new Vector3(pose.Position.X, pose.Position.Y, pose.Position.Z);
            m_Controller.rotation = new Vector3(pose.PitchDegrees, pose.HeadingDegrees, 0f);

            // Without this, Cinemachine's damping would let the camera trail behind its anchor.
            m_Controller.SnapToTarget();
        }

        private static bool IsAlive(IGameCameraController? controller) =>
            controller != null && !(controller is Object unityObject && unityObject == null);
    }
}
