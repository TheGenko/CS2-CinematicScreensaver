using CinematicScreensaver.Core.Miniature;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Miniature
{
    public class HazeReductionTests
    {
        [Theory]
        [InlineData(8000f, 0f, 8000f)]
        [InlineData(8000f, 0.5f, 16000f)]
        [InlineData(8000f, 0.75f, 32000f)]
        [InlineData(500f, 0.9f, 5000f)]
        public void MeanFreePath_GrowsInverselyToTheRemainingFog(float game, float reduction, float expected)
        {
            Assert.Equal(expected, HazeReduction.MeanFreePathMeters(game, reduction), precision: 1);
        }

        [Fact]
        public void Reduction_IsCappedBelowOne()
        {
            float capped = HazeReduction.MeanFreePathMeters(1000f, HazeReduction.MaxReductionFraction);

            Assert.Equal(capped, HazeReduction.MeanFreePathMeters(1000f, 1f));
            Assert.False(float.IsInfinity(capped));
        }

        [Theory]
        [InlineData(-0.5f)]
        [InlineData(float.NaN)]
        public void InvalidReduction_KeepsTheGameValue(float reduction)
        {
            Assert.Equal(1000f, HazeReduction.MeanFreePathMeters(1000f, reduction));
        }
    }
}
