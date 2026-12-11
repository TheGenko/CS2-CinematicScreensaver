using System;
using System.Collections.Generic;
using CinematicScreensaver.Settings;
using Colossal.UI.Binding;
using Game.Settings;
using Game.UI;

namespace CinematicScreensaver.UI
{
    /// <summary>
    /// Supplies the reset buttons that the UI module adds to the fields of the mod's options page: which fields have
    /// one, whether each is at its default, and the reset itself.
    /// </summary>
    /// <remarks>
    /// The game generates the options page and offers no reset per option, so the UI module extends the game's option
    /// field. Fields are identified by the path the game gives them: the settings' id, class name and property name,
    /// joined by dots. Call <see cref="Initialize"/> once right after creation.
    /// </remarks>
    public sealed partial class OptionsPageUISystem : UISystemBase
    {
        private readonly Dictionary<string, string> m_PropertyByPath = new Dictionary<string, string>();

        private ModSettings? m_Settings;
        private ValueBinding<OptionResetView[]>? m_OptionResetsBinding;

        /// <summary>
        /// Registers the bindings and starts listening for settings changes.
        /// </summary>
        /// <param name="settings">The mod settings shown on the options page.</param>
        /// <exception cref="InvalidOperationException">Thrown if the system has already been initialized.</exception>
        public void Initialize(ModSettings settings)
        {
            if (m_Settings != null)
            {
                throw new InvalidOperationException($"{nameof(OptionsPageUISystem)} is already initialized.");
            }

            m_Settings = settings ?? throw new ArgumentNullException(nameof(settings));
            foreach (string property in ModSettings.GetResettableOptionNames())
            {
                m_PropertyByPath.Add(settings.id + "." + settings.name + "." + property, property);
            }

            m_OptionResetsBinding = new ValueBinding<OptionResetView[]>(
                BindingNames.Group,
                BindingNames.OptionResets,
                CreateViews(),
                new ArrayWriter<OptionResetView>(new ValueWriter<OptionResetView>()));
            AddBinding(m_OptionResetsBinding);
            AddBinding(new TriggerBinding<string>(BindingNames.Group, BindingNames.ResetOption, OnResetOption));

            settings.onSettingsApplied += OnSettingsApplied;
        }

        /// <inheritdoc />
        protected override void OnDestroy()
        {
            if (m_Settings != null)
            {
                m_Settings.onSettingsApplied -= OnSettingsApplied;
            }

            base.OnDestroy();
        }

        private void OnResetOption(string path)
        {
            if (m_Settings == null || path == null || !m_PropertyByPath.TryGetValue(path, out string property))
            {
                ModLog.Logger.WarnFormat("Ignoring a reset of the unknown option '{0}'.", path);
                return;
            }

            if (m_Settings.ResetOption(property))
            {
                // The options page saves after each of its own changes as well.
                m_Settings.ApplyAndSave();
            }
        }

        private void OnSettingsApplied(Setting setting) => m_OptionResetsBinding?.Update(CreateViews());

        private OptionResetView[] CreateViews()
        {
            var views = new OptionResetView[m_PropertyByPath.Count];
            int index = 0;
            foreach (KeyValuePair<string, string> entry in m_PropertyByPath)
            {
                views[index++] = new OptionResetView(entry.Key, m_Settings!.IsOptionAtDefault(entry.Value));
            }

            return views;
        }

        /// <summary>
        /// The reset state of one field of the options page, as the UI module receives it.
        /// </summary>
        private readonly struct OptionResetView : IJsonWritable
        {
            private readonly string m_Path;
            private readonly bool m_IsDefault;

            public OptionResetView(string path, bool isDefault)
            {
                m_Path = path;
                m_IsDefault = isDefault;
            }

            public void Write(IJsonWriter writer)
            {
                writer.TypeBegin(typeof(OptionResetView).FullName);
                writer.PropertyName("path");
                writer.Write(m_Path);
                writer.PropertyName("isDefault");
                writer.Write(m_IsDefault);
                writer.TypeEnd();
            }
        }
    }
}
