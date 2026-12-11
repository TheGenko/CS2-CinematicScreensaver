using System.Numerics;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class AxisAlignedBoxTests
    {
        private static readonly Vector3 s_Min = new Vector3(-10f, 0f, -10f);
        private static readonly Vector3 s_Max = new Vector3(10f, 50f, 10f);

        [Fact]
        public void Segment_ThroughTheBox_Intersects()
        {
            Assert.True(AxisAlignedBox.IntersectsSegment(
                s_Min, s_Max, new Vector3(-30f, 20f, 0f), new Vector3(30f, 30f, 0f)));
        }

        [Fact]
        public void Segment_PassingAboveTheBox_DoesNotIntersect()
        {
            Assert.False(AxisAlignedBox.IntersectsSegment(
                s_Min, s_Max, new Vector3(-30f, 60f, 0f), new Vector3(30f, 51f, 0f)));
        }

        [Fact]
        public void Segment_EndingBeforeTheBox_DoesNotIntersect()
        {
            Assert.False(AxisAlignedBox.IntersectsSegment(
                s_Min, s_Max, new Vector3(-30f, 20f, 0f), new Vector3(-11f, 20f, 0f)));
        }

        [Fact]
        public void Segment_DescendingOntoTheRoof_Intersects()
        {
            Assert.True(AxisAlignedBox.IntersectsSegment(
                s_Min, s_Max, new Vector3(-30f, 100f, 0f), new Vector3(0f, 40f, 0f)));
        }

        [Fact]
        public void Segment_InsideTheBox_Intersects()
        {
            Assert.True(AxisAlignedBox.IntersectsSegment(
                s_Min, s_Max, new Vector3(-1f, 10f, 0f), new Vector3(1f, 10f, 0f)));
        }

        [Theory]
        [InlineData(5f, true)]
        [InlineData(15f, false)]
        public void Segment_ParallelToAFace_IntersectsOnlyBetweenTheFaces(float z, bool expected)
        {
            Assert.Equal(expected, AxisAlignedBox.IntersectsSegment(
                s_Min, s_Max, new Vector3(-30f, 20f, z), new Vector3(30f, 20f, z)));
        }

        [Theory]
        [InlineData(0f, true)]
        [InlineData(20f, false)]
        public void Point_IntersectsOnlyInsideTheBox(float x, bool expected)
        {
            var point = new Vector3(x, 20f, 0f);

            Assert.Equal(expected, AxisAlignedBox.IntersectsSegment(s_Min, s_Max, point, point));
        }
    }
}
