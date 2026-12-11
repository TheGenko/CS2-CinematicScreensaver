using CinematicScreensaver.Core.Miniature;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Miniature
{
    public class LensEffectsTests
    {
        [Fact]
        public void None_LeavesTheImageUnchanged()
        {
            Assert.True(LensEffects.None.IsNone);
            Assert.True(new LensEffects(0f, 0f).IsNone);
        }

        [Theory]
        [InlineData(0.25f, 0f)]
        [InlineData(0f, 0.5f)]
        public void AnyEffect_ChangesTheImage(float vignette, float highlightBoost)
        {
            Assert.False(new LensEffects(vignette, highlightBoost).IsNone);
        }

        [Theory]
        [InlineData(-1f, 0f)]
        [InlineData(2f, 1f)]
        [InlineData(float.NaN, 0f)]
        public void Values_AreClamped(float value, float expected)
        {
            var effects = new LensEffects(value, value);

            Assert.Equal(expected, effects.Vignette);
            Assert.Equal(expected, effects.HighlightBoost);
        }
    }
}
