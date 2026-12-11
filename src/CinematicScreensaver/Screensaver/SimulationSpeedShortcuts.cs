using System.Collections.Generic;
using CinematicScreensaver.Core.Screensaver;
using Game.Input;
using Game.Simulation;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Keeps the game's simulation speed shortcuts working while the screensaver runs, so the user can pause the city,
    /// or let it run faster, without ending the screensaver.
    /// </summary>
    /// <remarks>
    /// The game handles these shortcuts in its interface, which is hidden while the screensaver runs, and its input
    /// actions are blocked (<see cref="GameInputBlocker"/>). So the bound keys, including rebound ones, are looked up
    /// when the screensaver starts and read directly from the keyboard.
    /// </remarks>
    internal sealed class SimulationSpeedShortcuts
    {
        /// <summary>
        /// The game's shortcut actions and what they do. "Pause" and "Resume" share a key by default. The actions are
        /// looked up by name in all input maps, since not all of them live in the same map.
        /// </summary>
        private static readonly (string Action, SimulationSpeedCommand Command)[] s_Actions =
        {
            ("Speed 1", SimulationSpeedCommand.NormalSpeed),
            ("Speed 2", SimulationSpeedCommand.DoubleSpeed),
            ("Speed 3", SimulationSpeedCommand.QuadrupleSpeed),
            ("Pause Simulation", SimulationSpeedCommand.TogglePause),
            ("Resume Simulation", SimulationSpeedCommand.TogglePause),
            ("Switch Speed", SimulationSpeedCommand.SwitchSpeed),
        };

        private readonly SimulationSystem m_Simulation;
        private readonly List<KeyControl> m_Keys = new List<KeyControl>();
        private readonly List<SimulationSpeedCommand> m_Commands = new List<SimulationSpeedCommand>();
        private float m_SpeedBeforePause = SimulationSpeedRules.NormalSpeed;
        private bool m_HasWarned;

        /// <summary>
        /// Creates the shortcuts.
        /// </summary>
        /// <param name="simulation">The game's simulation, whose speed the shortcuts change.</param>
        public SimulationSpeedShortcuts(SimulationSystem simulation)
        {
            m_Simulation = simulation;
        }

        /// <summary>
        /// Looks up the keys currently bound to the game's speed shortcuts. Call when the screensaver starts.
        /// </summary>
        public void Bind()
        {
            m_Keys.Clear();
            m_Commands.Clear();
            RememberRunningSpeed();

            InputManager? inputManager = InputManager.instance;
            if (inputManager != null)
            {
                foreach (ProxyAction action in inputManager.actions)
                {
                    if (TryGetCommand(action.name, out SimulationSpeedCommand command))
                    {
                        AddKeys(action, command);
                    }
                }
            }

            if (m_Keys.Count == 0)
            {
                WarnNoKeys();
            }
        }

        /// <summary>
        /// Returns whether a key is bound to one of the speed shortcuts.
        /// </summary>
        /// <param name="key">The key to check.</param>
        /// <returns><c>true</c> if the key changes the simulation speed.</returns>
        public bool IsShortcutKey(KeyControl key)
        {
            for (int i = 0; i < m_Keys.Count; i++)
            {
                if (m_Keys[i] == key)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Changes the simulation speed for the shortcut keys pressed in this frame. Call every frame while the
        /// screensaver runs.
        /// </summary>
        public void Update()
        {
            RememberRunningSpeed();
            for (int i = 0; i < m_Keys.Count; i++)
            {
                if (m_Keys[i].wasPressedThisFrame)
                {
                    m_Simulation.selectedSpeed = SimulationSpeedRules.Apply(
                        m_Commands[i], m_Simulation.selectedSpeed, m_SpeedBeforePause);
                    RememberRunningSpeed();
                }
            }
        }

        private void RememberRunningSpeed()
        {
            if (m_Simulation.selectedSpeed > SimulationSpeedRules.PausedSpeed)
            {
                m_SpeedBeforePause = m_Simulation.selectedSpeed;
            }
        }

        private static bool TryGetCommand(string actionName, out SimulationSpeedCommand command)
        {
            for (int i = 0; i < s_Actions.Length; i++)
            {
                if (s_Actions[i].Action == actionName)
                {
                    command = s_Actions[i].Command;
                    return true;
                }
            }

            command = default;
            return false;
        }

        private void AddKeys(ProxyAction action, SimulationSpeedCommand command)
        {
            foreach (string path in action.usedKeys)
            {
                // The first action bound to a key wins, so a key shared by "Pause" and "Resume" toggles only once.
                if (InputSystem.FindControl(path) is KeyControl key && !m_Keys.Contains(key))
                {
                    m_Keys.Add(key);
                    m_Commands.Add(command);
                }
            }
        }

        private void WarnNoKeys()
        {
            // Without the bindings, the speed keys simply count as any other key; one warning per session is enough.
            if (!m_HasWarned)
            {
                m_HasWarned = true;
                ModLog.Logger.Warn("No keys of the game's speed shortcuts were found; they may end the screensaver.");
            }
        }
    }
}
