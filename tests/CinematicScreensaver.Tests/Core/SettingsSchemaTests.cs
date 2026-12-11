using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Miniature;
using Xunit;

namespace CinematicScreensaver.Tests.Core
{
    public class SettingsSchemaTests
    {
        [Fact]
        public void Defaults_LieWithinTheirRanges()
        {
            Assert.True(SettingsSchema.BlurStrengthPercent.Contains(SettingsSchema.DefaultBlurStrengthPercent));
            Assert.True(SettingsSchema.FocusBandHeightPercent.Contains(SettingsSchema.DefaultFocusBandHeightPercent));
            Assert.True(SettingsSchema.FocusBandPositionPercent.Contains(SettingsSchema.DefaultFocusBandPositionPercent));
            Assert.True(SettingsSchema.ForegroundBlurPercent.Contains(SettingsSchema.DefaultForegroundBlurPercent));
            Assert.True(SettingsSchema.ApertureBladeCount.Contains(SettingsSchema.DefaultApertureBladeCount));
            Assert.True(SettingsSchema.ShotDurationSeconds.Contains(SettingsSchema.DefaultShotDurationSeconds));
            Assert.True(SettingsSchema.ShotTypeWeight.Contains(SettingsSchema.DefaultShotTypeWeight));
            Assert.True(SettingsSchema.LensFocalLengthMillimeters.Contains(SettingsSchema.DefaultLensFocalLengthMillimeters));
            Assert.True(SettingsSchema.LensShift.Contains(SettingsSchema.DefaultLensHorizontalShift));
            Assert.True(SettingsSchema.LensShift.Contains(SettingsSchema.DefaultLensVerticalShift));
            Assert.True(SettingsSchema.ClarityPercent.Contains(SettingsSchema.DefaultClarityPercent));
            Assert.True(SettingsSchema.HazeReductionPercent.Contains(SettingsSchema.DefaultHazeReductionPercent));
            Assert.True(SettingsSchema.VignettePercent.Contains(SettingsSchema.DefaultVignettePercent));
            Assert.True(SettingsSchema.HighlightBoostPercent.Contains(SettingsSchema.DefaultHighlightBoostPercent));
            Assert.True(SettingsSchema.TransitionSeconds.Contains(SettingsSchema.DefaultTransitionSeconds));
        }

        [Fact]
        public void ShotSpeeds_ExistForTheMovingShotTypesOnly()
        {
            Assert.True(SettingsSchema.TryGetShotSpeed(ShotType.Flyover, out _));
            Assert.True(SettingsSchema.TryGetShotSpeed(ShotType.Orbit, out _));
            Assert.True(SettingsSchema.TryGetShotSpeed(ShotType.StreetDrive, out _));
            Assert.False(SettingsSchema.TryGetShotSpeed(ShotType.FollowVehicle, out _));
            Assert.False(SettingsSchema.TryGetShotSpeed(ShotType.FollowCitizen, out _));
        }

        [Fact]
        public void ShotSpeedDefaults_LieWithinTheirLimitsAndAboveZero()
        {
            foreach (ShotType type in ShotTypes.All)
            {
                if (SettingsSchema.TryGetShotSpeed(type, out ShotSpeedSchema speed))
                {
                    Assert.True(speed.Limits.Min > 0f, $"{type} could stand still.");
                    Assert.True(speed.Limits.Contains(speed.Defaults.Min), $"{type} minimum default.");
                    Assert.True(speed.Limits.Contains(speed.Defaults.Max), $"{type} maximum default.");
                }
            }
        }

        [Fact]
        public void LongestTransition_LeavesTheShortestShotPartlyUnfaded()
        {
            Assert.True(SettingsSchema.TransitionSeconds.Max < SettingsSchema.ShotDurationSeconds.Min);
        }

        [Fact]
        public void HazeReductionRange_MatchesTheCalculator()
        {
            Assert.Equal(
                HazeReduction.MaxReductionFraction,
                Percentage.ToFraction(SettingsSchema.HazeReductionPercent.Max),
                precision: 5);
        }

        [Fact]
        public void FocusBandHeightRange_MatchesTheBlurShape()
        {
            Assert.Equal(
                ScreenBlurShape.MaxBandHeight,
                Percentage.ToFraction(SettingsSchema.FocusBandHeightPercent.Max),
                precision: 5);
        }

        [Fact]
        public void ApertureBladeRange_FormsPolygons()
        {
            Assert.True(SettingsSchema.ApertureBladeCount.Min >= ScreenBlurShape.MinApertureBladeCount);
        }

        [Fact]
        public void DefaultFocusBand_IsNotMovedByTheBlurShape()
        {
            // The default band fits into the image with room for the blur on both sides; the shape keeps it as is.
            ScreenBlurShape shape = ScreenBlurShape.Create(
                1f,
                1f,
                Percentage.ToFraction(SettingsSchema.DefaultFocusBandPositionPercent),
                Percentage.ToFraction(SettingsSchema.DefaultFocusBandHeightPercent),
                SettingsSchema.DefaultApertureBladeCount);

            Assert.Equal(Percentage.ToFraction(SettingsSchema.DefaultFocusBandPositionPercent), shape.BandCenter, precision: 5);
        }

        [Fact]
        public void ShotTypeWeight_DoesNotAllowZero()
        {
            // "Never show this type" is expressed by disabling it; a zero weight would be a second way to say the same.
            Assert.True(SettingsSchema.ShotTypeWeight.Min > 0);
        }

        [Fact]
        public void Defaults_EnableShotTypes()
        {
            // With every type disabled by default, the screensaver could not be started after installation.
            Assert.True(SettingsSchema.DefaultShotTypeEnabled);
        }
    }
}
