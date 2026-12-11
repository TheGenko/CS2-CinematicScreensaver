using Game.Input;
using Game.SceneFlow;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Hides the game's interface and the mouse cursor and shows them again afterwards.
    /// </summary>
    /// <remarks>
    /// The interface is hidden by disabling its view, as the game does for its benchmark and photo mode screenshots.
    /// The previous states are remembered and put back.
    /// </remarks>
    internal sealed class InterfaceVisibility
    {
        private bool m_IsHidden;
        private bool m_WasViewEnabled;
        private bool m_WasCursorHidden;

        /// <summary>Gets whether the interface is currently hidden by the mod.</summary>
        public bool IsHidden => m_IsHidden;

        /// <summary>
        /// Hides the interface and the cursor.
        /// </summary>
        public void Hide()
        {
            if (m_IsHidden)
            {
                return;
            }

            m_IsHidden = true;
            var view = GameManager.instance?.userInterface?.view;
            if (view != null)
            {
                m_WasViewEnabled = view.enabled;
                view.enabled = false;
            }

            InputManager? inputManager = InputManager.instance;
            if (inputManager != null)
            {
                m_WasCursorHidden = inputManager.hideCursor;
                inputManager.hideCursor = true;
            }
        }

        /// <summary>
        /// Shows the interface and the cursor as they were before <see cref="Hide"/>.
        /// </summary>
        public void Restore()
        {
            if (!m_IsHidden)
            {
                return;
            }

            m_IsHidden = false;
            var view = GameManager.instance?.userInterface?.view;
            if (view != null)
            {
                view.enabled = m_WasViewEnabled;
            }

            InputManager? inputManager = InputManager.instance;
            if (inputManager != null)
            {
                inputManager.hideCursor = m_WasCursorHidden;
            }
        }
    }
}
