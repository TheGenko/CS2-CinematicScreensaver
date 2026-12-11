using System;
using CinematicScreensaver.Core.Units;
using Game.Settings;

namespace CinematicScreensaver.UI
{
    /// <summary>
    /// Follows the game's unit setting (metric or imperial) and reports when it changes, so the panel can show speeds
    /// in the player's unit.
    /// </summary>
    /// <remarks>
    /// The setting lives in the game's interface settings (<c>InterfaceSettings.unitSystem</c>). If they are not
    /// available, speeds are shown in kilometers per hour.
    /// </remarks>
    internal sealed class GameUnitSystem : IDisposable
    {
        private InterfaceSettings? m_InterfaceSettings;
        private SpeedUnit m_LastSpeedUnit;

        /// <summary>
        /// Starts following the game's unit setting.
        /// </summary>
        public GameUnitSystem()
        {
            m_InterfaceSettings = SharedSettings.instance?.userInterface;
            if (m_InterfaceSettings == null)
            {
                ModLog.Logger.Warn("The game's interface settings are not available; speeds are shown in km/h.");
                return;
            }

            m_LastSpeedUnit = SpeedUnit;
            m_InterfaceSettings.onSettingsApplied += OnInterfaceSettingsApplied;
        }

        /// <summary>
        /// Raised after the player switched between metric and imperial units.
        /// </summary>
        public event Action? Changed;

        /// <summary>
        /// Gets the unit in which speeds are shown.
        /// </summary>
        public SpeedUnit SpeedUnit =>
            m_InterfaceSettings?.unitSystem == InterfaceSettings.UnitSystem.Freedom
                ? SpeedUnit.MilesPerHour
                : SpeedUnit.KilometersPerHour;

        /// <inheritdoc />
        public void Dispose()
        {
            if (m_InterfaceSettings != null)
            {
                m_InterfaceSettings.onSettingsApplied -= OnInterfaceSettingsApplied;
                m_InterfaceSettings = null;
            }
        }

        private void OnInterfaceSettingsApplied(Setting setting)
        {
            SpeedUnit current = SpeedUnit;
            if (current == m_LastSpeedUnit)
            {
                return;
            }

            m_LastSpeedUnit = current;
            Changed?.Invoke();
        }
    }
}
