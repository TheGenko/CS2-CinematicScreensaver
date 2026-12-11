using CinematicScreensaver.Core.Screensaver;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Watches keyboard, mouse and gamepad for any input by the user.
    /// </summary>
    /// <remarks>
    /// The devices are read directly through Unity's input system, so the input is seen even while the game's own
    /// input actions are blocked (<see cref="GameInputBlocker"/>). Small mouse movements are filtered by a
    /// <see cref="MouseMovementDetector"/>. Keys bound to the game's simulation speed shortcuts are not input
    /// in this sense; they change the speed instead (<see cref="SimulationSpeedShortcuts"/>).
    /// </remarks>
    internal sealed class UserInputMonitor
    {
        private readonly MouseMovementDetector m_MouseMovement = new MouseMovementDetector();
        private readonly SimulationSpeedShortcuts m_SpeedShortcuts;

        /// <summary>
        /// Creates the monitor.
        /// </summary>
        /// <param name="speedShortcuts">Tells which keys change the simulation speed.</param>
        public UserInputMonitor(SimulationSpeedShortcuts speedShortcuts)
        {
            m_SpeedShortcuts = speedShortcuts;
        }

        /// <summary>
        /// Returns the input the user has given in this frame: keys, mouse movement on purpose, scrolling, clicks and
        /// gamepad buttons.
        /// </summary>
        /// <param name="deltaSeconds">The time since the last frame.</param>
        /// <returns>The input of this frame.</returns>
        public UserInputFrame ReadFrame(float deltaSeconds)
        {
            // Every device is read, even after a hit, so the mouse movement is always tracked.
            Keyboard? keyboard = Keyboard.current;
            return new UserInputFrame(
                keyboard != null && keyboard.escapeKey.wasPressedThisFrame,
                IsOtherKeyPressed(keyboard),
                HasMouseInput(Mouse.current, deltaSeconds),
                HasGamepadInput(Gamepad.current));
        }

        /// <summary>
        /// Returns whether any key or button is held down at the moment.
        /// </summary>
        /// <returns><c>true</c> while the user still holds a key or button.</returns>
        public bool IsAnyButtonHeld()
        {
            if (Keyboard.current != null && Keyboard.current.anyKey.isPressed)
            {
                return true;
            }

            Mouse? mouse = Mouse.current;
            if (mouse != null
                && (mouse.leftButton.isPressed
                    || mouse.rightButton.isPressed
                    || mouse.middleButton.isPressed
                    || mouse.forwardButton.isPressed
                    || mouse.backButton.isPressed))
            {
                return true;
            }

            return AnyGamepadButton(Gamepad.current, isHeld: true);
        }

        /// <summary>
        /// Forgets the mouse movement seen so far.
        /// </summary>
        public void Reset() => m_MouseMovement.Reset();

        private bool IsOtherKeyPressed(Keyboard? keyboard)
        {
            if (keyboard == null || !keyboard.anyKey.wasPressedThisFrame)
            {
                return false;
            }

            var keys = keyboard.allKeys;
            for (int i = 0; i < keys.Count; i++)
            {
                // Unity leaves a gap (null) for every key the keyboard layout does not have.
                KeyControl? key = keys[i];
                if (key != null
                    && key.wasPressedThisFrame
                    && key != keyboard.escapeKey
                    && !m_SpeedShortcuts.IsShortcutKey(key))
                {
                    return true;
                }
            }

            return false;
        }

        private bool HasMouseInput(Mouse? mouse, float deltaSeconds)
        {
            if (mouse == null)
            {
                return false;
            }

            bool isMoved = m_MouseMovement.AddMovement(mouse.delta.ReadValue().magnitude, deltaSeconds);
            return isMoved
                || mouse.scroll.ReadValue() != UnityEngine.Vector2.zero
                || mouse.leftButton.wasPressedThisFrame
                || mouse.rightButton.wasPressedThisFrame
                || mouse.middleButton.wasPressedThisFrame
                || mouse.forwardButton.wasPressedThisFrame
                || mouse.backButton.wasPressedThisFrame;
        }

        private static bool HasGamepadInput(Gamepad? gamepad) => AnyGamepadButton(gamepad, isHeld: false);

        /// <summary>
        /// Checks every button-like control of the gamepad. Stick directions and triggers are button controls with a
        /// press threshold, so pushing a stick counts as well.
        /// </summary>
        private static bool AnyGamepadButton(Gamepad? gamepad, bool isHeld)
        {
            if (gamepad == null)
            {
                return false;
            }

            var controls = gamepad.allControls;
            for (int i = 0; i < controls.Count; i++)
            {
                if (controls[i] is ButtonControl button && (isHeld ? button.isPressed : button.wasPressedThisFrame))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
