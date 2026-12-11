using CinematicScreensaver.Core.Miniature;
using Cinemachine;
using Game.Rendering;
using UnityEngine;

namespace CinematicScreensaver.Rendering
{
    /// <summary>
    /// Puts the miniature lens on a camera controller and restores the controller's own lens afterwards.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Each of the game's camera controllers owns a Cinemachine lens that is pushed to the Unity camera every frame.
    /// The override remembers the values it replaces and writes them back on <see cref="Release"/>.
    /// </para>
    /// <para>
    /// The lens is written every frame while applied, because the game itself sets the field of view in some
    /// situations (the map tile view).
    /// </para>
    /// </remarks>
    internal sealed class CameraLensOverride
    {
        private IGameCameraController? m_Controller;
        private float m_OriginalFieldOfView;
        private Vector2 m_OriginalLensShift;
        private bool m_HasWarnedAboutNonPhysicalCamera;

        /// <summary>Gets whether the miniature lens is currently on a controller.</summary>
        public bool IsApplied => m_Controller != null;

        /// <summary>
        /// Puts the miniature lens on a controller. If it is on another controller, that one is restored first.
        /// </summary>
        /// <param name="controller">The camera controller that is currently active.</param>
        /// <param name="miniatureLens">The lens values to apply.</param>
        public void Apply(IGameCameraController controller, MiniatureLens miniatureLens)
        {
            if (!ReferenceEquals(controller, m_Controller))
            {
                Release();
                Remember(controller);
            }

            ref LensSettings lens = ref controller.lens;
            lens.FieldOfView = miniatureLens.VerticalFieldOfViewDegrees(GetSensorHeight(ref lens));
            lens.LensShift = new Vector2(miniatureLens.HorizontalShift, miniatureLens.VerticalShift);
        }

        /// <summary>
        /// Restores the lens of the controller the miniature lens is on, if any.
        /// </summary>
        public void Release()
        {
            IGameCameraController? controller = m_Controller;
            m_Controller = null;

            // Controllers are Unity components; one destroyed while a save is unloaded needs no restoring.
            if (controller == null || (controller is Object unityObject && unityObject == null))
            {
                return;
            }

            ref LensSettings lens = ref controller.lens;
            lens.FieldOfView = m_OriginalFieldOfView;
            lens.LensShift = m_OriginalLensShift;
        }

        private void Remember(IGameCameraController controller)
        {
            ref LensSettings lens = ref controller.lens;
            m_OriginalFieldOfView = lens.FieldOfView;
            m_OriginalLensShift = lens.LensShift;
            m_Controller = controller;
            ModLog.Logger.InfoFormat(
                "Camera lens replaced: field of view {0:F1}°, sensor height {1:F1} mm, lens shift {2}.",
                lens.FieldOfView,
                GetSensorHeight(ref lens),
                lens.LensShift);

            if (!lens.IsPhysicalCamera && !m_HasWarnedAboutNonPhysicalCamera)
            {
                // Cinemachine only passes the lens shift on to physical cameras.
                m_HasWarnedAboutNonPhysicalCamera = true;
                ModLog.Logger.Warn(
                    "The camera is not a physical camera; the miniature lens can only change the focal length.");
            }
        }

        /// <summary>
        /// The focal length is relative to the sensor. Physical cameras report their sensor in millimeters; for other
        /// cameras Cinemachine stores the aspect ratio there instead, so a full-frame sensor is assumed.
        /// </summary>
        private static float GetSensorHeight(ref LensSettings lens) =>
            lens.IsPhysicalCamera ? lens.SensorSize.y : MiniatureLens.DefaultSensorHeightMillimeters;
    }
}
