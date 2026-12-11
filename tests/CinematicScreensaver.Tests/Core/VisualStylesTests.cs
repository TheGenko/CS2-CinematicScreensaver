using System;
using System.Linq;
using CinematicScreensaver.Core;
using Xunit;

namespace CinematicScreensaver.Tests.Core
{
    public class VisualStylesTests
    {
        [Fact]
        public void Choices_StartWithNoneAndContainEveryEnumValueOnce()
        {
            VisualStyle[] enumValues = Enum.GetValues(typeof(VisualStyle)).Cast<VisualStyle>().ToArray();

            Assert.Equal(VisualStyle.None, VisualStyles.Choices[0]);
            Assert.Equal(enumValues.OrderBy(s => s), VisualStyles.Choices.OrderBy(s => s));
            Assert.Equal(VisualStyles.Choices.Count, VisualStyles.Choices.Distinct().Count());
        }

        [Fact]
        public void All_ContainsEveryChoiceButNone()
        {
            Assert.Equal(VisualStyles.Choices.Where(s => s != VisualStyle.None), VisualStyles.All);
        }

        [Fact]
        public void TryFromValue_ReturnsKnownStyles()
        {
            Assert.True(VisualStyles.TryFromValue((int)VisualStyle.Miniature, out VisualStyle style));
            Assert.Equal(VisualStyle.Miniature, style);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(1000)]
        public void TryFromValue_RejectsUnknownValues(int value)
        {
            Assert.False(VisualStyles.TryFromValue(value, out VisualStyle style));
            Assert.Equal(VisualStyle.None, style);
        }

        [Fact]
        public void Excludes_OnlyTheStreetDriveWithTheMiniatureStyle()
        {
            foreach (ShotType type in ShotTypes.All)
            {
                Assert.Equal(type == ShotType.StreetDrive, VisualStyles.Excludes(VisualStyle.Miniature, type));
                Assert.False(VisualStyles.Excludes(VisualStyle.None, type));
            }
        }
    }
}
