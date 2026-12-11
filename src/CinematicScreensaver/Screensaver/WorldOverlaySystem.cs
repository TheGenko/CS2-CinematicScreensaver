using Game;
using Game.Common;
using Game.Rendering;
using Game.Tools;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Hides what the game draws into the world on top of the city: road and district names, notification icons above
    /// buildings, area outlines, tool highlights and what the player's active tool shows, such as zone grids and
    /// see-through buildings.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Uses the same switches as photo mode's "hide overlay" option: the overlay is hidden, tool raycasts are paused,
    /// so nothing under the hidden cursor is highlighted, and the default tool is activated. Unlike photo mode, the
    /// player's tool is activated again afterwards; tools keep their selected asset while inactive, and the toolbar
    /// follows the active tool. The previous states are put back.
    /// </para>
    /// <para>
    /// The game switches the overlay back on after capturing a save preview, e.g. during an autosave. As a system of its
    /// own it can hide the overlay again after the autosave and before the frame is drawn; register it after
    /// <see cref="AutoSaveSystem"/> in <see cref="SystemUpdatePhase.LateUpdate"/>.
    /// </para>
    /// </remarks>
    public sealed partial class WorldOverlaySystem : GameSystemBase
    {
        private RenderingSystem? m_RenderingSystem;
        private ToolRaycastSystem? m_ToolRaycastSystem;
        private ToolSystem? m_ToolSystem;
        private DefaultToolSystem? m_DefaultToolSystem;
        private bool m_IsHidden;
        private bool m_WasOverlayHidden;
        private bool m_WasRaycastDisabled;

        // The player's tool while the overlay is hidden, or null if the default tool was active.
        private ToolBaseSystem? m_SuspendedTool;

        /// <summary>
        /// Hides the overlay, pauses tool raycasts and suspends the player's tool until <see cref="Restore"/> is called.
        /// </summary>
        public void Hide()
        {
            if (m_IsHidden || !IsReady)
            {
                return;
            }

            m_IsHidden = true;
            m_WasOverlayHidden = m_RenderingSystem!.hideOverlay;
            m_WasRaycastDisabled = (m_ToolRaycastSystem!.raycastFlags & RaycastFlags.FreeCameraDisable) != 0;
            m_SuspendedTool = null;
            KeepHidden();
        }

        /// <summary>
        /// Shows the overlay, resumes tool raycasts and activates the player's tool again as before <see cref="Hide"/>.
        /// </summary>
        public void Restore()
        {
            if (!m_IsHidden || !IsReady)
            {
                return;
            }

            m_IsHidden = false;
            m_RenderingSystem!.hideOverlay = m_WasOverlayHidden;
            if (!m_WasRaycastDisabled)
            {
                m_ToolRaycastSystem!.raycastFlags &= ~RaycastFlags.FreeCameraDisable;
            }

            // Only if nothing else has chosen a tool meanwhile. Loading a save resets the tool system right after this
            // anyway, so a tool from the previous city does not survive.
            if (m_SuspendedTool != null && m_ToolSystem!.activeTool == m_DefaultToolSystem)
            {
                m_ToolSystem.activeTool = m_SuspendedTool;
            }

            m_SuspendedTool = null;
        }

        /// <inheritdoc />
        protected override void OnCreate()
        {
            base.OnCreate();
            m_RenderingSystem = World.GetOrCreateSystemManaged<RenderingSystem>();
            m_ToolRaycastSystem = World.GetOrCreateSystemManaged<ToolRaycastSystem>();
            m_ToolSystem = World.GetOrCreateSystemManaged<ToolSystem>();
            m_DefaultToolSystem = World.GetOrCreateSystemManaged<DefaultToolSystem>();
        }

        /// <inheritdoc />
        protected override void OnUpdate()
        {
            if (!m_IsHidden || !IsReady)
            {
                return;
            }

            // The autosave captures its preview in this phase and switches the overlay on afterwards, whatever it was.
            // The toolbar may also activate the selected asset's tool again, e.g. when a milestone unlocks new assets.
            KeepHidden();
        }

        /// <inheritdoc />
        protected override void OnDestroy()
        {
            // The world is being torn down; switching tools now would only notify systems that are going away.
            m_SuspendedTool = null;
            Restore();
            base.OnDestroy();
        }

        private bool IsReady =>
            m_RenderingSystem != null && m_ToolRaycastSystem != null && m_ToolSystem != null && m_DefaultToolSystem != null;

        private void KeepHidden()
        {
            m_RenderingSystem!.hideOverlay = true;
            m_ToolRaycastSystem!.raycastFlags |= RaycastFlags.FreeCameraDisable;

            ToolBaseSystem activeTool = m_ToolSystem!.activeTool;
            if (activeTool != m_DefaultToolSystem)
            {
                // The first tool seen is normally the player's from before the start; one the game activates later
                // must not replace it.
                m_SuspendedTool ??= activeTool;
                m_ToolSystem.activeTool = m_DefaultToolSystem;
            }
        }
    }
}
