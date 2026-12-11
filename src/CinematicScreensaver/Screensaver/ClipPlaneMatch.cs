using System.Globalization;
using Cinemachine;
using Game.Rendering;
using UnityEngine;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Gives the screensaver's camera the near and far clip planes of the game's camera while the screensaver runs, and
    /// puts the screensaver camera's own clip planes back afterwards.
    /// </summary>
    /// <remarks>
    /// The screensaver uses the game's cinematic camera, whose lens is configured separately. HDRP divides the depth
    /// between the clip planes into the slices of its light grid, so other clip planes change how many lights fall into
    /// a cell; at night this showed as flickering street lights. Both lenses are logged once per take-over to make such
    /// differences visible.
    /// </remarks>
    internal sealed class ClipPlaneMatch
    {
        private IGameCameraController? m_Controller;
        private float m_OwnNearClipPlane;
        private float m_OwnFarClipPlane;

        /// <summary>
        /// Copies the clip planes of the game's camera to the screensaver's camera.
        /// </summary>
        /// <param name="gameCamera">The camera the game used before the screensaver took over.</param>
        /// <param name="screensaverCamera">The screensaver's camera.</param>
        public void Apply(IGameCameraController gameCamera, IGameCameraController screensaverCamera)
        {
            Restore();

            ref LensSettings game = ref gameCamera.lens;
            ref LensSettings own = ref screensaverCamera.lens;
            ModLog.Logger.InfoFormat("Game camera lens: {0}.", Describe(ref game));
            ModLog.Logger.InfoFormat("Screensaver camera lens: {0}.", Describe(ref own));

            m_Controller = screensaverCamera;
            m_OwnNearClipPlane = own.NearClipPlane;
            m_OwnFarClipPlane = own.FarClipPlane;
            own.NearClipPlane = game.NearClipPlane;
            own.FarClipPlane = game.FarClipPlane;
        }

        /// <summary>
        /// Puts the screensaver camera's own clip planes back, if they were replaced.
        /// </summary>
        public void Restore()
        {
            IGameCameraController? controller = m_Controller;
            m_Controller = null;

            // Controllers are Unity components; one destroyed while a save is unloaded needs no restoring.
            if (controller == null || (controller is Object unityObject && unityObject == null))
            {
                return;
            }

            ref LensSettings lens = ref controller.lens;
            lens.NearClipPlane = m_OwnNearClipPlane;
            lens.FarClipPlane = m_OwnFarClipPlane;
        }

        private static string Describe(ref LensSettings lens) =>
            string.Format(
                CultureInfo.InvariantCulture,
                "clip planes {0:0.###} to {1:0.#} m, field of view {2:F1}°, physical {3}, sensor {4}, mode {5}, "
                + "gate fit {6}, aperture f/{7:0.#}, ISO {8}, shutter {9:0.#####} s, focus distance {10:0.#} m",
                lens.NearClipPlane,
                lens.FarClipPlane,
                lens.FieldOfView,
                lens.IsPhysicalCamera,
                lens.SensorSize,
                lens.ModeOverride,
                lens.GateFit,
                lens.Aperture,
                lens.Iso,
                lens.ShutterSpeed,
                lens.FocusDistance);
    }
}
