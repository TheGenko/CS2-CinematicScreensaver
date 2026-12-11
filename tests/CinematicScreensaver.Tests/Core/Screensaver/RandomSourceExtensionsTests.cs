using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Screensaver;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver
{
    public class RandomSourceExtensionsTests
    {
        [Theory]
        [InlineData(0f, 10f)]
        [InlineData(0.5f, 15f)]
        [InlineData(0.999f, 19.99f)]
        public void NextInRange_MapsTheFractionOntoTheRange(float fraction, float expected)
        {
            var random = new SequenceRandom(fraction);

            Assert.Equal(expected, random.NextInRange(new FloatRange(10f, 20f)), precision: 3);
        }

        [Theory]
        [InlineData(0f, 0)]
        [InlineData(0.5f, 2)]
        [InlineData(0.9999999f, 3)]
        public void NextIndex_StaysWithinTheCount(float fraction, int expected)
        {
            var random = new SequenceRandom(fraction);

            Assert.Equal(expected, random.NextIndex(4));
        }

        [Theory]
        [InlineData(0f, 1f)]
        [InlineData(0.49f, 1f)]
        [InlineData(0.5f, -1f)]
        [InlineData(0.99f, -1f)]
        public void NextSign_SplitsEvenly(float fraction, float expected)
        {
            var random = new SequenceRandom(fraction);

            Assert.Equal(expected, random.NextSign());
        }

        [Fact]
        public void SystemRandomSource_StaysBelowOne()
        {
            var random = new SystemRandomSource();

            for (int i = 0; i < 10000; i++)
            {
                float fraction = random.NextFraction();
                Assert.InRange(fraction, 0f, 0.9999999f);
            }
        }
    }
}
