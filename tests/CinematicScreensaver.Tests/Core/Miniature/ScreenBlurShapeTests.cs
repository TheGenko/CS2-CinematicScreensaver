using CinematicScreensaver.Core.Miniature;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Miniature
{
    public class ScreenBlurShapeTests
    {
        private const int Precision = 5;
        private const int Blades = 8;

        [Fact]
        public void Create_GivesTheBackgroundTheFullStrength()
        {
            ScreenBlurShape shape = ScreenBlurShape.Create(0.6f, 0.5f, 0.45f, 0.12f, Blades);

            Assert.Equal(0.6f, shape.BackgroundStrength, Precision);
            Assert.Equal(0.3f, shape.ForegroundStrength, Precision);
        }

        [Fact]
        public void Create_KeepsAFittingBand()
        {
            ScreenBlurShape shape = ScreenBlurShape.Create(1f, 1f, 0.45f, 0.12f, Blades);

            Assert.Equal(0.45f, shape.BandCenter, Precision);
            Assert.Equal(0.06f, shape.BandHalfHeight, Precision);
            Assert.Equal(0.39f, shape.ForegroundRampHeight, Precision);
            Assert.Equal(0.49f, shape.BackgroundRampHeight, Precision);
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(0.1f)]
        [InlineData(0.9f)]
        [InlineData(1f)]
        public void BandNearAnEdge_IsMovedInwardsToLeaveRoomForTheBlur(float bandCenter)
        {
            ScreenBlurShape shape = ScreenBlurShape.Create(1f, 1f, bandCenter, 0.3f, Blades);

            Assert.True(shape.ForegroundRampHeight >= ScreenBlurShape.MinRampHeight - 1e-6f);
            Assert.True(shape.BackgroundRampHeight >= ScreenBlurShape.MinRampHeight - 1e-6f);
        }

        [Fact]
        public void BandHeight_IsLimited()
        {
            ScreenBlurShape shape = ScreenBlurShape.Create(1f, 1f, 0.5f, 5f, Blades);

            Assert.Equal(ScreenBlurShape.MaxBandHeight / 2f, shape.BandHalfHeight, Precision);
        }

        [Theory]
        [InlineData(-1f, 0f)]
        [InlineData(2f, 1f)]
        [InlineData(float.NaN, 0f)]
        public void Strengths_AreClamped(float value, float expected)
        {
            var shape = new ScreenBlurShape(0.5f, 0.1f, value, value, Blades);

            Assert.Equal(expected, shape.BackgroundStrength);
            Assert.Equal(expected, shape.ForegroundStrength);
        }

        [Fact]
        public void ApertureBladeCount_FormsAtLeastATriangle()
        {
            Assert.Equal(ScreenBlurShape.MinApertureBladeCount, new ScreenBlurShape(0.5f, 0.1f, 1f, 1f, 0).ApertureBladeCount);
        }

        [Fact]
        public void None_IsNotVisible()
        {
            Assert.False(ScreenBlurShape.None.IsVisible);
            Assert.False(ScreenBlurShape.Create(0f, 1f, 0.5f, 0.1f, Blades).IsVisible);
        }

        [Fact]
        public void BackgroundOnly_IsVisible()
        {
            Assert.True(ScreenBlurShape.Create(1f, 0f, 0.5f, 0.1f, Blades).IsVisible);
        }
    }
}
