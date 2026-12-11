using CinematicScreensaver.Core.Miniature;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Miniature
{
    public class PhotoModeLensHandoverTests
    {
        [Fact]
        public void EnteringPhotoMode_SeedsWhenTheLensIsWanted()
        {
            var handover = new PhotoModeLensHandover();

            Assert.Equal(PhotoModeLensStep.Seed, handover.Update(isPhotoModeCameraActive: true, isLensWanted: true));
            Assert.True(handover.IsSeeded);
        }

        [Fact]
        public void EnteringPhotoMode_DoesNothingWhenTheLensIsNotWanted()
        {
            var handover = new PhotoModeLensHandover();

            Assert.Equal(PhotoModeLensStep.None, handover.Update(isPhotoModeCameraActive: true, isLensWanted: false));
            Assert.False(handover.IsSeeded);
        }

        [Fact]
        public void OutsideOfPhotoMode_NeverSeeds()
        {
            var handover = new PhotoModeLensHandover();

            Assert.Equal(PhotoModeLensStep.None, handover.Update(isPhotoModeCameraActive: false, isLensWanted: true));
            Assert.False(handover.IsSeeded);
        }

        [Fact]
        public void InPhotoMode_SeedsOnlyOnce()
        {
            var handover = new PhotoModeLensHandover();
            handover.Update(isPhotoModeCameraActive: true, isLensWanted: true);

            Assert.Equal(PhotoModeLensStep.None, handover.Update(isPhotoModeCameraActive: true, isLensWanted: true));
        }

        [Fact]
        public void InPhotoMode_KeepsTheUsersValuesWhenTheLensIsNoLongerWanted()
        {
            var handover = new PhotoModeLensHandover();
            handover.Update(isPhotoModeCameraActive: true, isLensWanted: true);

            Assert.Equal(PhotoModeLensStep.None, handover.Update(isPhotoModeCameraActive: true, isLensWanted: false));
            Assert.True(handover.IsSeeded);
        }

        [Fact]
        public void InPhotoMode_SeedsOnceTheLensBecomesWanted()
        {
            var handover = new PhotoModeLensHandover();
            handover.Update(isPhotoModeCameraActive: true, isLensWanted: false);

            Assert.Equal(PhotoModeLensStep.Seed, handover.Update(isPhotoModeCameraActive: true, isLensWanted: true));
        }

        [Fact]
        public void LeavingPhotoMode_RestoresSeededValues()
        {
            var handover = new PhotoModeLensHandover();
            handover.Update(isPhotoModeCameraActive: true, isLensWanted: true);

            Assert.Equal(PhotoModeLensStep.Restore, handover.Update(isPhotoModeCameraActive: false, isLensWanted: true));
            Assert.False(handover.IsSeeded);
        }

        [Fact]
        public void LeavingPhotoMode_RestoresOnlyOnce()
        {
            var handover = new PhotoModeLensHandover();
            handover.Update(isPhotoModeCameraActive: true, isLensWanted: true);
            handover.Update(isPhotoModeCameraActive: false, isLensWanted: true);

            Assert.Equal(PhotoModeLensStep.None, handover.Update(isPhotoModeCameraActive: false, isLensWanted: true));
        }

        [Fact]
        public void LeavingPhotoMode_DoesNothingWhenNotSeeded()
        {
            var handover = new PhotoModeLensHandover();
            handover.Update(isPhotoModeCameraActive: true, isLensWanted: false);

            Assert.Equal(PhotoModeLensStep.None, handover.Update(isPhotoModeCameraActive: false, isLensWanted: false));
        }

        [Fact]
        public void ReenteringPhotoMode_SeedsAgain()
        {
            var handover = new PhotoModeLensHandover();
            handover.Update(isPhotoModeCameraActive: true, isLensWanted: true);
            handover.Update(isPhotoModeCameraActive: false, isLensWanted: true);

            Assert.Equal(PhotoModeLensStep.Seed, handover.Update(isPhotoModeCameraActive: true, isLensWanted: true));
        }

        [Fact]
        public void Release_RestoresSeededValues()
        {
            var handover = new PhotoModeLensHandover();
            handover.Update(isPhotoModeCameraActive: true, isLensWanted: true);

            Assert.Equal(PhotoModeLensStep.Restore, handover.Release());
            Assert.False(handover.IsSeeded);
        }

        [Fact]
        public void Release_DoesNothingWhenNotSeeded()
        {
            var handover = new PhotoModeLensHandover();

            Assert.Equal(PhotoModeLensStep.None, handover.Release());
        }
    }
}
