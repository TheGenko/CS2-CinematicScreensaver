using System;
using System.Collections.Generic;
using CinematicScreensaver.Localization;
using CinematicScreensaver.Rendering;
using CinematicScreensaver.Screensaver;
using CinematicScreensaver.Settings;
using CinematicScreensaver.UI;
using Colossal;
using Colossal.IO.AssetDatabase;
using Game;
using Game.Modding;
using Game.Rendering;
using Game.SceneFlow;

namespace CinematicScreensaver
{
    /// <summary>
    /// The mod's entry point and composition root: it creates all parts of the mod, wires them together and
    /// releases them again when the mod is unloaded.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The game creates this class without running its constructor or field initializers, so all state is created
    /// in <see cref="OnLoad"/> and fields have no initializers.
    /// </para>
    /// <para>
    /// <see cref="OnDispose"/> must never throw. If <see cref="OnLoad"/> fails, the game calls it from inside its
    /// own error handler, and an exception escaping from there aborts the loading of every other mod.
    /// </para>
    /// </remarks>
    public sealed class Mod : IMod
    {
        private List<KeyValuePair<string, IDictionarySource>>? m_LocaleSources;
        private ModSettings? m_Settings;

        /// <summary>
        /// Called by the game when the mod is loaded.
        /// </summary>
        /// <param name="updateSystem">The game's update system, used to register the mod's systems.</param>
        public void OnLoad(UpdateSystem updateSystem)
        {
            ModLog.Logger.Info($"Loading {ModInfo.Id}.");

            m_LocaleSources = new List<KeyValuePair<string, IDictionarySource>>();

            m_Settings = new ModSettings(this);
            AssetDatabase.global.LoadSettings(ModInfo.Id, m_Settings, new ModSettings(this));

            RegisterLocale(
                Translations.EnglishLocaleId, OptionsLocalization.WithOptionsEntries(m_Settings, Translations.English));
            RegisterLocale(
                Translations.GermanLocaleId, OptionsLocalization.WithOptionsEntries(m_Settings, Translations.German));
            m_Settings.RegisterInOptionsUI();

            // Before the game's camera update, so a camera switch and the shot's camera pose take effect in the same
            // frame, and before the miniature mode, which then sees the switch in that frame as well.
            updateSystem.UpdateBefore<ScreensaverSystem, CameraUpdateSystem>(SystemUpdatePhase.PreCulling);
            var screensaver = updateSystem.World.GetOrCreateSystemManaged<ScreensaverSystem>();

            // After the autosave, which switches the world overlay back on right before the frame is drawn.
            updateSystem.UpdateAfter<WorldOverlaySystem, AutoSaveSystem>(SystemUpdatePhase.LateUpdate);
            screensaver.Initialize(m_Settings, updateSystem.World.GetOrCreateSystemManaged<WorldOverlaySystem>());

            updateSystem.UpdateAt<ModPanelUISystem>(SystemUpdatePhase.UIUpdate);
            updateSystem.World.GetOrCreateSystemManaged<ModPanelUISystem>().Initialize(m_Settings, screensaver);

            // The options page can be opened from the main menu as well, so its bindings must exist from the start.
            updateSystem.UpdateAt<OptionsPageUISystem>(SystemUpdatePhase.UIUpdate);
            updateSystem.World.GetOrCreateSystemManaged<OptionsPageUISystem>().Initialize(m_Settings);

            // After the game's camera update, which selects the camera controller the lens is put on.
            updateSystem.UpdateAfter<MiniatureModeSystem, CameraUpdateSystem>(SystemUpdatePhase.PreCulling);
            updateSystem.World.GetOrCreateSystemManaged<MiniatureModeSystem>().Initialize(m_Settings, screensaver);

            ModLog.Logger.Info($"Loaded {ModInfo.Id}.");
        }

        /// <summary>
        /// Called by the game when the mod is unloaded, and after a failed <see cref="OnLoad"/>. Releases whatever
        /// has been set up so far and never throws.
        /// </summary>
        public void OnDispose()
        {
            try
            {
                ModLog.Logger.Info($"Unloading {ModInfo.Id}.");
                m_Settings?.UnregisterInOptionsUI();
                UnregisterLocales();
                m_Settings = null;
            }
            catch (Exception exception)
            {
                // Swallowing is deliberate: see the class remarks for why an exception must not leave this method.
                ModLog.Logger.Error(exception, $"Error while unloading {ModInfo.Id}.");
            }
        }

        private void RegisterLocale(string localeId, IReadOnlyDictionary<string, string> entries)
        {
            var source = new DictionaryLocaleSource(entries);
            GameManager.instance.localizationManager.AddSource(localeId, source);
            m_LocaleSources?.Add(new KeyValuePair<string, IDictionarySource>(localeId, source));
        }

        private void UnregisterLocales()
        {
            var localizationManager = GameManager.instance?.localizationManager;
            if (m_LocaleSources == null || localizationManager == null)
            {
                return;
            }

            foreach (KeyValuePair<string, IDictionarySource> source in m_LocaleSources)
            {
                localizationManager.RemoveSource(source.Key, source.Value);
            }

            m_LocaleSources.Clear();
        }
    }
}
