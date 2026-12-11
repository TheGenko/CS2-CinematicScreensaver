using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class RoadActivityTests
    {
        [Fact]
        public void StartWeight_GrowsWithTheLength()
        {
            Assert.Equal(2f * RoadActivity.StartWeight(100f, 4f), RoadActivity.StartWeight(200f, 4f), 3);
        }

        [Fact]
        public void StartWeight_FavorsDowntownFarOverQuietRoads()
        {
            float highway = RoadActivity.StartWeight(100f, 0f);
            float houses = RoadActivity.StartWeight(100f, 1f);
            float towers = RoadActivity.StartWeight(100f, 25f);

            Assert.True(highway > 0f, "Quiet roads should still come up now and then.");
            Assert.True(houses > 3f * highway);
            Assert.True(towers > 15f * highway);
            Assert.True(towers > 3f * houses);
        }

        [Fact]
        public void StartWeight_TreatsNegativeValuesAsZero()
        {
            Assert.Equal(RoadActivity.StartWeight(100f, 0f), RoadActivity.StartWeight(100f, -3f));
            Assert.Equal(0f, RoadActivity.StartWeight(-5f, 10f));
        }
    }
}
