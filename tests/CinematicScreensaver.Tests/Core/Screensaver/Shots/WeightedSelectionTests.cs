using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class WeightedSelectionTests
    {
        [Theory]
        [InlineData(0f, 0)]
        [InlineData(0.09f, 0)]
        [InlineData(0.1f, 2)]
        [InlineData(0.39f, 2)]
        [InlineData(0.4f, 3)]
        [InlineData(0.99f, 3)]
        public void RunningTotals_SelectInProportionToTheWeights(float fraction, int expected)
        {
            // Weights 1, 0, 3 and 6.
            double[] runningTotals = { 1d, 1d, 4d, 10d };

            Assert.Equal(expected, WeightedSelection.SelectIndexFromRunningTotals(runningTotals, fraction));
        }

        [Fact]
        public void RunningTotals_WithoutWeight_SelectNothing()
        {
            Assert.Equal(-1, WeightedSelection.SelectIndexFromRunningTotals(new double[0], 0.5f));
            Assert.Equal(-1, WeightedSelection.SelectIndexFromRunningTotals(new[] { 0d, 0d }, 0.5f));
        }

        [Fact]
        public void RunningTotals_FractionOfOne_SelectsTheLastIndexInsteadOfFailing()
        {
            Assert.Equal(1, WeightedSelection.SelectIndexFromRunningTotals(new[] { 1d, 4d }, 1f));
        }
    }
}
