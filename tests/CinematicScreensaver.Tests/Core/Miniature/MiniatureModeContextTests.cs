using CinematicScreensaver.Core.Miniature;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Miniature
{
    public class MiniatureModeContextTests
    {
        [Theory]
        [InlineData(false, false, false)]
        [InlineData(false, true, true)]
        [InlineData(true, false, false)]
        [InlineData(true, true, true)]
        public void InGame_FollowsTheInGameToggle(bool inScreensaver, bool inGame, bool expected)
        {
            MiniatureModeContext context = Create(isScreensaverRunning: false, inScreensaver, inGame);

            Assert.Equal(expected, context.IsTiltShiftActive());
            Assert.Equal(expected, context.IsLensActive());
        }

        [Theory]
        [InlineData(false, false, false)]
        [InlineData(false, true, false)]
        [InlineData(true, false, true)]
        [InlineData(true, true, true)]
        public void InScreensaver_FollowsTheScreensaverToggle(bool inScreensaver, bool inGame, bool expected)
        {
            MiniatureModeContext context = Create(isScreensaverRunning: true, inScreensaver, inGame);

            Assert.Equal(expected, context.IsTiltShiftActive());
            Assert.Equal(expected, context.IsLensActive());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void FirstPersonView_TurnsEverythingOff(bool isScreensaverRunning)
        {
            MiniatureModeContext context = Create(isScreensaverRunning, isFirstPersonViewActive: true);

            Assert.False(context.IsTiltShiftActive());
            Assert.False(context.IsLensActive());
        }

        [Fact]
        public void ManualPhotoModeDepthOfField_TurnsOnlyTheTiltShiftOff()
        {
            MiniatureModeContext context = Create(isPhotoModeDepthOfFieldManual: true);

            Assert.False(context.IsTiltShiftActive());
            Assert.True(context.IsLensActive());
        }

        [Fact]
        public void CinematicCamera_KeepsItsOwnLens()
        {
            MiniatureModeContext context = Create(isCinematicCameraActive: true);

            Assert.True(context.IsTiltShiftActive());
            Assert.False(context.IsLensActive());
        }

        [Fact]
        public void CinematicCameraOfTheScreensaver_GetsTheLens()
        {
            MiniatureModeContext context = Create(isScreensaverRunning: true, isCinematicCameraActive: true);

            Assert.True(context.IsLensActive());
            Assert.False(context.IsLensHandedToPhotoMode());
        }

        [Fact]
        public void DisabledLens_TurnsOnlyTheLensOff()
        {
            MiniatureModeContext context = Create(isLensEnabled: false);

            Assert.True(context.IsTiltShiftActive());
            Assert.False(context.IsLensActive());
        }

        [Fact]
        public void PhotoMode_TurnsEverythingOffWhenNotWanted()
        {
            MiniatureModeContext context = Create(isPhotoModeActive: true, isEnabledInPhotoMode: false);

            Assert.False(context.IsTiltShiftActive());
            Assert.False(context.IsLensActive());
        }

        [Fact]
        public void PhotoMode_KeepsTheTiltShiftWhenWanted()
        {
            MiniatureModeContext context = Create(isPhotoModeActive: true, isCinematicCameraActive: true);

            Assert.True(context.IsTiltShiftActive());
        }

        [Fact]
        public void PhotoModeCamera_GetsTheLensHandedOver()
        {
            MiniatureModeContext context = Create(isPhotoModeActive: true, isCinematicCameraActive: true);

            Assert.True(context.IsPhotoModeCameraActive());
            Assert.True(context.IsLensHandedToPhotoMode());
            Assert.False(context.IsLensActive());
        }

        [Fact]
        public void PhotoModeFollowingATarget_KeepsTheLensOnTheGameCamera()
        {
            MiniatureModeContext context = Create(isPhotoModeActive: true, isCinematicCameraActive: false);

            Assert.False(context.IsPhotoModeCameraActive());
            Assert.False(context.IsLensHandedToPhotoMode());
            Assert.True(context.IsLensActive());
        }

        [Theory]
        [InlineData(true, false, true)]
        [InlineData(true, true, false)]
        [InlineData(false, true, true)]
        public void PhotoModeCamera_GetsNoLensWhenNotWanted(bool isEnabledInGame, bool isLensEnabled, bool isEnabledInPhotoMode)
        {
            MiniatureModeContext context = Create(
                isEnabledInGame: isEnabledInGame,
                isLensEnabled: isLensEnabled,
                isEnabledInPhotoMode: isEnabledInPhotoMode,
                isPhotoModeActive: true,
                isCinematicCameraActive: true);

            Assert.False(context.IsLensHandedToPhotoMode());
        }

        [Fact]
        public void NoPhotoMode_HandsNoLensOver()
        {
            MiniatureModeContext context = Create();

            Assert.False(context.IsPhotoModeCameraActive());
            Assert.False(context.IsLensHandedToPhotoMode());
        }

        [Fact]
        public void PhotoModeChoice_DoesNotMatterOutsideOfPhotoMode()
        {
            MiniatureModeContext context = Create(isEnabledInPhotoMode: false);

            Assert.True(context.IsTiltShiftActive());
            Assert.True(context.IsLensActive());
        }

        [Theory]
        [InlineData(false, false)]
        [InlineData(false, true)]
        [InlineData(true, false)]
        [InlineData(true, true)]
        public void ClarityAndHaze_FollowTheirOwnToggles(bool isClarityEnabled, bool isHazeReductionEnabled)
        {
            MiniatureModeContext context = Create(
                isClarityEnabled: isClarityEnabled, isHazeReductionEnabled: isHazeReductionEnabled);

            Assert.Equal(isClarityEnabled, context.IsClarityActive());
            Assert.Equal(isHazeReductionEnabled, context.IsHazeReductionActive());
            Assert.True(context.IsTiltShiftActive());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void LensEffects_FollowTheirOwnToggle(bool isLensEffectsEnabled)
        {
            MiniatureModeContext context = Create(isLensEffectsEnabled: isLensEffectsEnabled);

            Assert.Equal(isLensEffectsEnabled, context.IsLensEffectsActive());
            Assert.True(context.IsTiltShiftActive());
        }

        [Fact]
        public void OptionalParts_AreOffWithTheMode()
        {
            MiniatureModeContext context = Create(isEnabledInGame: false);

            Assert.False(context.IsClarityActive());
            Assert.False(context.IsHazeReductionActive());
            Assert.False(context.IsLensEffectsActive());
        }

        [Fact]
        public void FirstPersonView_TurnsOptionalPartsOff()
        {
            MiniatureModeContext context = Create(isFirstPersonViewActive: true);

            Assert.False(context.IsClarityActive());
            Assert.False(context.IsHazeReductionActive());
            Assert.False(context.IsLensEffectsActive());
        }

        [Fact]
        public void ManualPhotoModeDepthOfField_KeepsOptionalParts()
        {
            MiniatureModeContext context = Create(isPhotoModeActive: true, isPhotoModeDepthOfFieldManual: true);

            Assert.True(context.IsClarityActive());
            Assert.True(context.IsHazeReductionActive());
            Assert.True(context.IsLensEffectsActive());
        }

        private static MiniatureModeContext Create(
            bool isScreensaverRunning = false,
            bool isEnabledInScreensaver = true,
            bool isEnabledInGame = true,
            bool isEnabledInPhotoMode = true,
            bool isLensEnabled = true,
            bool isClarityEnabled = true,
            bool isHazeReductionEnabled = true,
            bool isLensEffectsEnabled = true,
            bool isFirstPersonViewActive = false,
            bool isPhotoModeActive = false,
            bool isCinematicCameraActive = false,
            bool isPhotoModeDepthOfFieldManual = false) =>
            new MiniatureModeContext(
                isScreensaverRunning,
                isEnabledInScreensaver,
                isEnabledInGame,
                isEnabledInPhotoMode,
                isLensEnabled,
                isClarityEnabled,
                isHazeReductionEnabled,
                isLensEffectsEnabled,
                isFirstPersonViewActive,
                isPhotoModeActive,
                isCinematicCameraActive,
                isPhotoModeDepthOfFieldManual);
    }
}
