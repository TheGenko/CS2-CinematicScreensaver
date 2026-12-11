using CinematicScreensaver.Core.Miniature;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Miniature
{
    public class ClarityTests
    {
        [Fact]
        public void None_LeavesTheImageUnchanged()
        {
            Assert.True(Clarity.None.IsNone);
            Assert.True(new Clarity(0f).IsNone);
        }

        [Fact]
        public void AnyAmount_ChangesTheImage()
        {
            Assert.False(new Clarity(0.1f).IsNone);
        }

        [Theory]
        [InlineData(-1f, 0f)]
        [InlineData(float.NaN, 0f)]
        [InlineData(0.25f, 0.25f)]
        [InlineData(3f, 1f)]
        public void Amount_IsClamped(float amount, float expected)
        {
            Assert.Equal(expected, new Clarity(amount).Amount);
        }
    }
}
