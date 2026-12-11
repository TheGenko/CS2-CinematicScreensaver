using System;
using System.Collections.Generic;
using CinematicScreensaver.Screensaver;
using CinematicScreensaver.Settings;
using CinematicScreensaver.UI.Controls;
using CinematicScreensaver.UI.Styles;
using Colossal.Serialization.Entities;
using Colossal.UI.Binding;
using Game;
using Game.Settings;
using Game.UI;

namespace CinematicScreensaver.UI
{
    /// <summary>
    /// Connects the mod's panel in the UI module with the C# side: it publishes the panel's controls as value bindings
    /// and applies the user's changes received through triggers.
    /// </summary>
    /// <remarks>
    /// The system is created by the game's update system, so its dependencies cannot be passed to a constructor.
    /// <see cref="Initialize"/> must be called once right after creation.
    /// </remarks>
    public sealed partial class ModPanelUISystem : UISystemBase
    {
        /// <summary>
        /// How long to wait after the last change before writing the settings file. Dragging a slider produces a
        /// change per frame; without this delay every one of them would be written to disk.
        /// </summary>
        private const float SaveDelaySeconds = 1f;

        private readonly List<ValueBinding<PanelControl[]>> m_ControlBindings = new List<ValueBinding<PanelControl[]>>();

        private ModSettings? m_Settings;
        private ScreensaverSystem? m_Screensaver;
        private GameUnitSystem? m_UnitSystem;
        private PanelLayout? m_Layout;
        private ValueBinding<bool>? m_CanStartScreensaverBinding;
        private ValueBinding<bool>? m_PanelAtDefaultBinding;
        private float? m_SaveDueTime;

        /// <summary>
        /// Registers all bindings and starts listening for settings changes.
        /// </summary>
        /// <param name="settings">The mod settings to expose and edit.</param>
        /// <param name="screensaver">The screensaver started by the panel's start button.</param>
        /// <exception cref="InvalidOperationException">Thrown if the system has already been initialized.</exception>
        public void Initialize(ModSettings settings, ScreensaverSystem screensaver)
        {
            if (m_Settings != null)
            {
                throw new InvalidOperationException($"{nameof(ModPanelUISystem)} is already initialized.");
            }

            m_Settings = settings ?? throw new ArgumentNullException(nameof(settings));
            m_Screensaver = screensaver ?? throw new ArgumentNullException(nameof(screensaver));
            m_UnitSystem = new GameUnitSystem();
            GameUnitSystem unitSystem = m_UnitSystem;
            m_Layout = new PanelLayout(
                settings,
                () => unitSystem.SpeedUnit,
                new IStylePanel[] { new MiniatureStylePanel(settings) });

            BindControls(BindingNames.ScreensaverControls, m_Layout.ScreensaverControls);
            BindControls(BindingNames.ShotTypeControls, m_Layout.ShotTypeControls);
            BindControls(BindingNames.StyleSelectionControls, m_Layout.StyleSelectionControls);
            BindControls(BindingNames.StyleControls, m_Layout.StyleControls);

            m_CanStartScreensaverBinding = new ValueBinding<bool>(
                BindingNames.Group,
                BindingNames.CanStartScreensaver,
                settings.CanStartScreensaver());
            AddBinding(m_CanStartScreensaverBinding);

            m_PanelAtDefaultBinding = new ValueBinding<bool>(
                BindingNames.Group,
                BindingNames.PanelAtDefault,
                m_Layout.AreAllAtDefault());
            AddBinding(m_PanelAtDefaultBinding);

            AddBinding(new TriggerBinding<string, bool>(BindingNames.Group, BindingNames.SetToggle, OnSetToggle));
            AddBinding(new TriggerBinding<string, float>(BindingNames.Group, BindingNames.SetNumber, OnSetNumber));
            AddBinding(new TriggerBinding<string, int>(BindingNames.Group, BindingNames.SetChoice, OnSetChoice));
            AddBinding(new TriggerBinding<string>(BindingNames.Group, BindingNames.ResetControl, OnResetControl));
            AddBinding(new TriggerBinding(BindingNames.Group, BindingNames.StartScreensaver, OnStartScreensaver));
            AddBinding(new TriggerBinding(BindingNames.Group, BindingNames.ResetToDefaults, OnResetToDefaults));

            settings.onSettingsApplied += OnSettingsApplied;
            m_UnitSystem.Changed += RefreshBindings;
        }

        /// <inheritdoc />
        protected override void OnUpdate()
        {
            base.OnUpdate();

            if (m_SaveDueTime.HasValue && UnityEngine.Time.realtimeSinceStartup >= m_SaveDueTime.Value)
            {
                SavePendingChanges();
            }
        }

        /// <inheritdoc />
        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            base.OnGamePreload(purpose, mode);

            // Applying also refreshes the bindings, so the panel shows the reset state.
            if (m_Settings != null)
            {
                m_Settings.ResetSessionSettings();
                ApplyChanges();
            }
        }

        /// <inheritdoc />
        protected override void OnDestroy()
        {
            if (m_Settings != null)
            {
                m_Settings.onSettingsApplied -= OnSettingsApplied;
                SavePendingChanges();
            }

            m_UnitSystem?.Dispose();
            base.OnDestroy();
        }

        /// <summary>
        /// Publishes a list of controls. The list itself never changes; its values are read whenever it is written.
        /// </summary>
        private void BindControls(string name, PanelControl[] controls)
        {
            var binding = new ValueBinding<PanelControl[]>(
                BindingNames.Group,
                name,
                controls,
                new ArrayWriter<PanelControl>(new ValueWriter<PanelControl>()));
            AddBinding(binding);
            m_ControlBindings.Add(binding);
        }

        private void OnSetToggle(string id, bool value)
        {
            if (TryFindControl(id, out ToggleControl? toggle))
            {
                toggle!.SetValue(value);
                ApplyChanges();
            }
        }

        private void OnSetNumber(string id, float value)
        {
            if (TryFindControl(id, out SliderControl? slider))
            {
                slider!.SetDisplayedValue(value);
                ApplyChanges();
            }
        }

        private void OnSetChoice(string id, int value)
        {
            if (!TryFindControl(id, out ChoiceControl? choice))
            {
                return;
            }

            if (choice!.TrySetValue(value))
            {
                ApplyChanges();
            }
            else
            {
                ModLog.Logger.WarnFormat("Ignoring the unknown value {0} for the panel control '{1}'.", value, id);
            }
        }

        private void OnResetControl(string id)
        {
            if (TryFindControl(id, out PanelControl? control))
            {
                control!.Reset();
                ApplyChanges();
            }
        }

        private void OnStartScreensaver()
        {
            if (!RequireSettings().CanStartScreensaver())
            {
                ModLog.Logger.Warn("Start of the screensaver requested although no shot type can be shown.");
                return;
            }

            m_Screensaver?.RequestStart();
        }

        private void OnResetToDefaults()
        {
            ModLog.Logger.Info("Resetting the panel settings to their defaults.");
            RequireSettings().ResetPanelSettings();
            ApplyChanges();
        }

        private bool TryFindControl<T>(string id, out T? control)
            where T : PanelControl
        {
            control = null;
            if (m_Layout == null || id == null || !m_Layout.TryFind(id, out PanelControl found))
            {
                ModLog.Logger.WarnFormat("Ignoring a request for the unknown panel control '{0}'.", id);
                return false;
            }

            control = found as T;
            if (control == null)
            {
                ModLog.Logger.WarnFormat("Ignoring a request for the panel control '{0}', which is a {1}.", id, found.GetType().Name);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Applies a change immediately and schedules writing it to disk.
        /// </summary>
        /// <remarks>
        /// Applying raises <see cref="Setting.onSettingsApplied"/>, which refreshes the bindings, so the UI always
        /// shows the clamped values actually stored. Writing is deferred, see <see cref="SaveDelaySeconds"/>.
        /// </remarks>
        private void ApplyChanges()
        {
            RequireSettings().Apply();
            m_SaveDueTime = UnityEngine.Time.realtimeSinceStartup + SaveDelaySeconds;
        }

        private void SavePendingChanges()
        {
            if (!m_SaveDueTime.HasValue)
            {
                return;
            }

            m_SaveDueTime = null;
            RequireSettings().ApplyAndSave();
        }

        private void OnSettingsApplied(Setting setting) => RefreshBindings();

        private void RefreshBindings()
        {
            // The control lists are the same objects every time, so an equality check would drop the update.
            foreach (ValueBinding<PanelControl[]> binding in m_ControlBindings)
            {
                binding.TriggerUpdate();
            }

            m_CanStartScreensaverBinding?.Update(RequireSettings().CanStartScreensaver());
            if (m_Layout != null)
            {
                m_PanelAtDefaultBinding?.Update(m_Layout.AreAllAtDefault());
            }
        }

        private ModSettings RequireSettings() =>
            m_Settings ?? throw new InvalidOperationException($"{nameof(ModPanelUISystem)} has not been initialized.");
    }
}
