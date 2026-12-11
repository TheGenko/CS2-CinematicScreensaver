using System.Linq;
using CinematicScreensaver.Core;
using CinematicScreensaver.Localization;
using Xunit;

namespace CinematicScreensaver.Tests.Localization
{
    public class TranslationsTests
    {
        [Fact]
        public void German_HasExactlyTheEnglishKeys()
        {
            string[] missingInGerman = Translations.English.Keys.Except(Translations.German.Keys).ToArray();
            string[] unknownInGerman = Translations.German.Keys.Except(Translations.English.Keys).ToArray();

            Assert.Empty(missingInGerman);
            Assert.Empty(unknownInGerman);
        }

        [Fact]
        public void English_HasANameForEveryShotType()
        {
            foreach (ShotType type in ShotTypes.All)
            {
                Assert.True(Translations.English.ContainsKey(LocaleKeys.ShotTypeName(type)), $"Missing name for {type}.");
            }
        }

        [Fact]
        public void English_HasANameForEveryStyleChoice()
        {
            foreach (VisualStyle style in VisualStyles.Choices)
            {
                Assert.True(Translations.English.ContainsKey(LocaleKeys.StyleName(style)), $"Missing name for {style}.");
            }
        }

        [Fact]
        public void English_HasADescriptionForEveryStyle()
        {
            foreach (VisualStyle style in VisualStyles.All)
            {
                Assert.True(Translations.English.ContainsKey(LocaleKeys.StyleDescription(style)), $"Missing description for {style}.");
            }
        }

        [Fact]
        public void English_HasAHintForEveryStyleThatExcludesShotTypes()
        {
            foreach (VisualStyle style in VisualStyles.All)
            {
                if (ShotTypes.All.Any(type => VisualStyles.Excludes(style, type)))
                {
                    Assert.True(
                        Translations.English.ContainsKey(LocaleKeys.StyleExcludedShotTypeHint(style)),
                        $"Missing hint for the shot types {style} excludes.");
                }
            }
        }

        [Fact]
        public void Translations_HaveNoEmptyValues()
        {
            Assert.DoesNotContain(Translations.English, entry => string.IsNullOrWhiteSpace(entry.Value));
            Assert.DoesNotContain(Translations.German, entry => string.IsNullOrWhiteSpace(entry.Value));
        }

        [Fact]
        public void Keys_AreScopedToTheMod()
        {
            Assert.All(Translations.English.Keys, key => Assert.StartsWith(ModInfo.Id + ".", key));
        }
    }
}
