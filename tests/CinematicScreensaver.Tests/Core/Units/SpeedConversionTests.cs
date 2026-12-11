using System;
using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Units;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Units
{
    public class SpeedConversionTests
    {
        private const int Precision = 3;

        [Fact]
        public void ToDisplay_KeepsKilometersPerHour()
        {
            Assert.Equal(50f, SpeedConversion.ToDisplay(50f, SpeedUnit.KilometersPerHour));
            Assert.Equal(50f, SpeedConversion.FromDisplay(50f, SpeedUnit.KilometersPerHour));
        }

        [Fact]
        public void ToDisplay_ConvertsToMilesPerHour()
        {
            Assert.Equal(100f, SpeedConversion.ToDisplay(160.9344f, SpeedUnit.MilesPerHour), Precision);
            Assert.Equal(160.9344f, SpeedConversion.FromDisplay(100f, SpeedUnit.MilesPerHour), Precision);
        }

        [Theory]
        [InlineData(5f)]
        [InlineData(37.5f)]
        [InlineData(200f)]
        public void FromDisplay_ReversesToDisplay(float kilometersPerHour)
        {
            float displayed = SpeedConversion.ToDisplay(kilometersPerHour, SpeedUnit.MilesPerHour);

            Assert.Equal(kilometersPerHour, SpeedConversion.FromDisplay(displayed, SpeedUnit.MilesPerHour), Precision);
        }

        [Fact]
        public void ToDisplayRange_IsUnchangedForWholeKilometersPerHour()
        {
            FloatRange range = SpeedConversion.ToDisplay(new FloatRange(5f, 200f), SpeedUnit.KilometersPerHour, 0);

            Assert.Equal(new FloatRange(5f, 200f), range);
        }

        [Fact]
        public void ToDisplayRange_RoundsMilesPerHourInwards()
        {
            // 5 km/h = 3.1 mph, 200 km/h = 124.3 mph.
            FloatRange range = SpeedConversion.ToDisplay(new FloatRange(5f, 200f), SpeedUnit.MilesPerHour, 0);

            Assert.Equal(new FloatRange(4f, 124f), range);
        }

        [Fact]
        public void ToDisplayRange_KeepsBoundsThatConvertToWholeSteps()
        {
            // Exactly 10 and 100 mph, which the conversion error must not push to 11 or 99.
            FloatRange range = SpeedConversion.ToDisplay(
                new FloatRange(16.09344f, 160.9344f), SpeedUnit.MilesPerHour, 0);

            Assert.Equal(10f, range.Min, Precision);
            Assert.Equal(100f, range.Max, Precision);
        }

        [Fact]
        public void ToDisplayRange_RespectsDecimalPlaces()
        {
            FloatRange range = SpeedConversion.ToDisplay(new FloatRange(5f, 200f), SpeedUnit.MilesPerHour, 1);

            Assert.Equal(3.2f, range.Min, Precision);
            Assert.Equal(124.2f, range.Max, Precision);
        }

        [Fact]
        public void ToDisplayRange_StaysInsideTheStoredLimits()
        {
            var limits = new FloatRange(5f, 200f);
            FloatRange range = SpeedConversion.ToDisplay(limits, SpeedUnit.MilesPerHour, 0);

            Assert.True(limits.Contains(SpeedConversion.FromDisplay(range.Min, SpeedUnit.MilesPerHour)));
            Assert.True(limits.Contains(SpeedConversion.FromDisplay(range.Max, SpeedUnit.MilesPerHour)));
        }

        [Fact]
        public void ToDisplayRange_RejectsNegativeDecimalPlaces()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => SpeedConversion.ToDisplay(new FloatRange(5f, 200f), SpeedUnit.MilesPerHour, -1));
        }
    }
}
