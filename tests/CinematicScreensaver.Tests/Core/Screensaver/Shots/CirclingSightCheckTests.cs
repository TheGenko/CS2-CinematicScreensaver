using System;
using System.Numerics;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class CirclingSightCheckTests
    {
        /// <summary>The subject's center; the camera circles it 86.6 m away and 50 m above (100 m at 30°).</summary>
        private static readonly Vector3 s_Center = new Vector3(0f, 1f, 0f);
        private static readonly FollowFraming s_Framing = new FollowFraming(100f, 30f);

        /// <summary>A tall building between the subject and a camera looking north (heading 0°, camera to the south).</summary>
        private static readonly (Vector3, Vector3) s_TowerToTheSouth =
            (new Vector3(-10f, 0f, -50f), new Vector3(10f, 200f, -40f));

        /// <summary>A tall building between the subject and a camera looking east (heading 90°, camera to the west).</summary>
        private static readonly (Vector3, Vector3) s_TowerToTheWest =
            (new Vector3(-50f, 0f, -10f), new Vector3(-40f, 200f, 10f));

        [Fact]
        public void OpenGround_KeepsTheSubjectInSight()
        {
            Assert.True(CreateCheck(BuildingBoxes.None).IsInSight(s_Center, s_Framing, 0f, 90f));
        }

        [Fact]
        public void BuildingBetweenCameraAndSubject_HidesIt()
        {
            var check = CreateCheck(new BuildingBoxes(s_TowerToTheSouth));

            Assert.False(check.IsInSight(s_Center, s_Framing, 0f, 0f));
        }

        [Fact]
        public void BuildingBehindTheSubject_DoesNotHideIt()
        {
            var check = CreateCheck(new BuildingBoxes(s_TowerToTheSouth));

            Assert.True(check.IsInSight(s_Center, s_Framing, 180f, 0f));
        }

        [Theory]
        [InlineData(90f, false)]
        [InlineData(-20f, true)]
        public void TheWholeArc_IsChecked_InTheDirectionOfTurn(float sweepDegrees, bool expected)
        {
            var check = CreateCheck(new BuildingBoxes(s_TowerToTheWest));

            Assert.Equal(expected, check.IsInSight(s_Center, s_Framing, 0f, sweepDegrees));
        }

        [Theory]
        [InlineData(90f, 10)]
        [InlineData(-5f, 2)]
        [InlineData(0f, 2)]
        [InlineData(720f, 37)]
        public void TheArc_IsCheckedEveryTenDegrees_AtMostOnceRound(float sweepDegrees, int expectedChecks)
        {
            var buildings = new BuildingBoxes();

            CreateCheck(buildings).IsInSight(s_Center, s_Framing, 0f, sweepDegrees);

            Assert.Equal(expectedChecks, buildings.QueryCount);
        }

        [Fact]
        public void BoxReachingOverTheSubject_IsIgnoredNearIt()
        {
            // The box of a turned building reaching over the sidewalk the subject stands on.
            var check = CreateCheck(new BuildingBoxes((new Vector3(-8f, 0f, -8f), new Vector3(8f, 30f, 8f))));

            Assert.True(check.IsInSight(s_Center, s_Framing, 0f, 0f));
        }

        [Fact]
        public void CameraRaisedAboveTheBuildingBelowIt_LooksOverIt()
        {
            // Unraised, the camera stands inside the building at 51 m; the clearance lifts it to 75 m, above the roof.
            var building = new BuildingBoxes((new Vector3(-5f, 0f, -91.6f), new Vector3(5f, 60f, -81.6f)));
            var tower = new Tower(0f, -86.6f, topHeight: 60f);

            Assert.False(CreateCheck(building).IsInSight(s_Center, s_Framing, 0f, 0f));
            Assert.True(new CirclingSightCheck(building, new PathClearance(new FlatGround(-1000f), tower))
                .IsInSight(s_Center, s_Framing, 0f, 0f));
        }

        [Fact]
        public void CameraNearlyAboveTheSubject_NeedsNoCheck()
        {
            var framing = new FollowFraming(10f, 30f);

            Assert.True(CreateCheck(BlockedSight.Instance).IsInSight(s_Center, framing, 0f, 90f));
        }

        [Fact]
        public void Constructor_RejectsMissingDependencies()
        {
            Assert.Throws<ArgumentNullException>(() => new CirclingSightCheck(null!, Clearance.OverGround(0f)));
            Assert.Throws<ArgumentNullException>(() => new CirclingSightCheck(BuildingBoxes.None, null!));
        }

        private static CirclingSightCheck CreateCheck(ISightLineProbe sightLines) =>
            new CirclingSightCheck(sightLines, Clearance.OverGround(-1000f));
    }
}
