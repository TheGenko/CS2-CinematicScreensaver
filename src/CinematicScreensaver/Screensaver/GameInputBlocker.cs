using System;
using Game.Input;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Stops the game from reacting to keys, buttons and mouse movement while the screensaver runs.
    /// </summary>
    /// <remarks>
    /// Uses an input barrier over all of the game's action maps, like the game's own benchmark. The screensaver still
    /// sees the raw input through <see cref="UserInputMonitor"/>, which reads the devices directly.
    /// </remarks>
    internal sealed class GameInputBlocker : IDisposable
    {
        private const string BarrierName = ModInfo.Id + ".Screensaver";

        private InputBarrier? m_Barrier;

        /// <summary>Gets whether the game's input is currently blocked.</summary>
        public bool IsBlocked => m_Barrier != null;

        /// <summary>
        /// Blocks all of the game's input actions.
        /// </summary>
        public void Block()
        {
            InputManager? inputManager = InputManager.instance;
            if (m_Barrier != null || inputManager == null)
            {
                return;
            }

            // No map is excluded: the screensaver ends on any input, so no game action may run in between.
            m_Barrier = inputManager.CreateGlobalBarrierExcluding(BarrierName);
            m_Barrier.blocked = true;
        }

        /// <summary>
        /// Lets the game react to input again.
        /// </summary>
        public void Unblock()
        {
            // Disposing removes the barrier from all actions it blocked.
            m_Barrier?.Dispose();
            m_Barrier = null;
        }

        /// <inheritdoc />
        public void Dispose() => Unblock();
    }
}
