using System.Collections.Generic;
using Colossal;

namespace CinematicScreensaver.Localization
{
    /// <summary>
    /// Feeds one of the mod's translation tables into the game's localization system.
    /// </summary>
    internal sealed class DictionaryLocaleSource : IDictionarySource
    {
        private readonly IReadOnlyDictionary<string, string> m_Entries;

        /// <summary>
        /// Creates a source for the given translation table.
        /// </summary>
        /// <param name="entries">The translations, keyed by localization key.</param>
        public DictionaryLocaleSource(IReadOnlyDictionary<string, string> entries)
        {
            m_Entries = entries;
        }

        /// <inheritdoc />
        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return m_Entries;
        }

        /// <inheritdoc />
        public void Unload()
        {
            // Nothing to release: the entries are static data owned by Translations.
        }
    }
}
