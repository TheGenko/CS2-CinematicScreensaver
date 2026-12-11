using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Miniature;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Miniature
{
    public class MiniatureLensTests
    {
        private const int Precision = 2;

        [Fact]
        public void VerticalFieldOfView_MatchesTheFocalLengthOnAFullFrameSensor()
        {
            // 200 mm on a 24 mm high sensor: 2 * atan(12 / 200) = 6.87 degrees.
            Assert.Equal(6.87f, CreateLens(200).VerticalFieldOfViewDegrees(24f), Precision);
        }

        [Fact]
        public void VerticalFieldOfView_GrowsWithTheSensorHeight()
        {
            MiniatureLens lens = CreateLens(200);

            Assert.True(lens.VerticalFieldOfViewDegrees(36f) > lens.VerticalFieldOfViewDegrees(24f));
        }

        [Fact]
        public void VerticalFieldOfView_ShrinksWithTheFocalLength()
        {
            Assert.True(CreateLens(400).VerticalFieldOfViewDegrees(24f) < CreateLens(200).VerticalFieldOfViewDegrees(24f));
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-5f)]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        public void VerticalFieldOfView_FallsBackToAFullFrameSensor(float sensorHeight)
        {
            MiniatureLens lens = CreateLens(200);
            float expected = lens.VerticalFieldOfViewDegrees(MiniatureLens.DefaultSensorHeightMillimeters);

            Assert.Equal(expected, lens.VerticalFieldOfViewDegrees(sensorHeight), Precision);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-50)]
        public void Constructor_FallsBackToTheDefaultFocalLength(int focalLength)
        {
            Assert.Equal(SettingsSchema.DefaultLensFocalLengthMillimeters, CreateLens(focalLength).FocalLengthMillimeters);
        }

        private static MiniatureLens CreateLens(int focalLengthMillimeters) =>
            new MiniatureLens(
                focalLengthMillimeters,
                SettingsSchema.DefaultLensHorizontalShift,
                SettingsSchema.DefaultLensVerticalShift);
    }
}
