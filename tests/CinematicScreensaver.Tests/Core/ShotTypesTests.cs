using System;
using System.Linq;
using CinematicScreensaver.Core;
using Xunit;

namespace CinematicScreensaver.Tests.Core
{
    public class ShotTypesTests
    {
        [Fact]
        public void All_ContainsEveryEnumValueExactlyOnce()
        {
            ShotType[] enumValues = Enum.GetValues(typeof(ShotType)).Cast<ShotType>().ToArray();

            Assert.Equal(enumValues.OrderBy(t => t), ShotTypes.All.OrderBy(t => t));
            Assert.Equal(ShotTypes.All.Count, ShotTypes.All.Distinct().Count());
        }

        [Fact]
        public void TryFromValue_ReturnsKnownTypes()
        {
            Assert.True(ShotTypes.TryFromValue((int)ShotType.Orbit, out ShotType type));
            Assert.Equal(ShotType.Orbit, type);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(1000)]
        public void TryFromValue_RejectsUnknownValues(int value)
        {
            Assert.False(ShotTypes.TryFromValue(value, out _));
        }

        [Fact]
        public void AnySelectable_IsFalseWhenAllTypesAreDisabled()
        {
            ShotTypeSetting[] settings = ShotTypes.All.Select(t => new ShotTypeSetting(t, false, 5)).ToArray();

            Assert.False(ShotTypes.AnySelectable(settings, VisualStyle.None));
        }

        [Fact]
        public void AnySelectable_IsTrueWhenOneTypeIsEnabled()
        {
            ShotTypeSetting[] settings = ShotTypes.All
                .Select(t => new ShotTypeSetting(t, t == ShotType.FollowCitizen, 5))
                .ToArray();

            Assert.True(ShotTypes.AnySelectable(settings, VisualStyle.None));
        }

        [Fact]
        public void AnySelectable_IgnoresEnabledTypesWithoutWeight()
        {
            ShotTypeSetting[] settings = { new ShotTypeSetting(ShotType.Flyover, true, 0) };

            Assert.False(ShotTypes.AnySelectable(settings, VisualStyle.None));
        }

        [Fact]
        public void AnySelectable_IgnoresTypesExcludedByTheScreensaverStyle()
        {
            ShotTypeSetting[] streetDriveOnly = { new ShotTypeSetting(ShotType.StreetDrive, true, 5) };
            ShotTypeSetting[] withFlyover = { streetDriveOnly[0], new ShotTypeSetting(ShotType.Flyover, true, 5) };

            Assert.False(ShotTypes.AnySelectable(streetDriveOnly, VisualStyle.Miniature));
            Assert.True(ShotTypes.AnySelectable(streetDriveOnly, VisualStyle.None));
            Assert.True(ShotTypes.AnySelectable(withFlyover, VisualStyle.Miniature));
        }
    }
}
