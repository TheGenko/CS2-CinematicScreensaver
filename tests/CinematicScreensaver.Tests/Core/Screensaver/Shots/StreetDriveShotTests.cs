using System;
using System.Numerics;
using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class StreetDriveShotTests
    {
        private const float Duration = 20f;
        private const float FieldOfView = 31.7f;

        /// <summary>10 to 20 meters per second.</summary>
        private static readonly FloatRange s_SpeedKilometersPerHour = new FloatRange(36f, 72f);

        private static readonly ShotRequest s_Request =
            new ShotRequest(Duration, FieldOfView, isMiniatureModeActive: false).WithSpeed(s_SpeedKilometersPerHour);

        private static readonly FlatGround s_Ground = new FlatGround(0f);

        // With every fraction at zero: pitch 2°, 8 m above the road, cruising at 10 m/s, driving from the first node.
        private static readonly float s_LowestHeight = StreetDriveShotFactory.HeightAboveRoadMeters.Min;
        private static readonly float s_FlattestPitch = StreetDriveShotFactory.PitchDegrees.Min;

        [Fact]
        public void Factory_FliesLowAboveTheRoadAndLooksAlongIt()
        {
            StreetDriveShot shot = CreateShot(Road.AlongZ(20, 500f), s_Request);

            Assert.True(shot.TryEvaluate(0f, out CameraPose pose));

            ShotAssert.Equal(new Vector3(0f, s_LowestHeight, 0f), pose.Position);
            Assert.Equal(s_FlattestPitch, pose.PitchDegrees, 2);
            Assert.Equal(0f, pose.HeadingDegrees, 2);
        }

        [Fact]
        public void Factory_CruisesAtTheDrawnSpeedOnAStraightRoad()
        {
            StreetDriveShot shot = CreateShot(Road.AlongZ(20, 500f), s_Request);

            shot.TryEvaluate(10f, out CameraPose pose);

            ShotAssert.Equal(new Vector3(0f, s_LowestHeight, 100f), pose.Position, 0.05f);
        }

        [Fact]
        public void Factory_NeverRunsWithTheMiniatureMode()
        {
            var request = new ShotRequest(Duration, FieldOfView, isMiniatureModeActive: true).WithSpeed(s_SpeedKilometersPerHour);
            var factory = new StreetDriveShotFactory(Road.AlongZ(20, 500f), s_Ground, NoObstacles.Instance, new SequenceRandom(0f));

            Assert.False(factory.IsAvailable(request));
            Assert.False(factory.TryCreate(request, out IShot? shot));
            Assert.Null(shot);
        }

        [Fact]
        public void Factory_IsUnavailableWithoutRoads()
        {
            var factory = new StreetDriveShotFactory(new ScriptedRoads(), s_Ground, NoObstacles.Instance, new SequenceRandom(0f));

            Assert.Equal(ShotType.StreetDrive, factory.Type);
            Assert.False(factory.IsAvailable(s_Request));
            Assert.False(factory.TryCreate(s_Request, out _));
        }

        [Fact]
        public void Factory_BrakesForACornerSoTheImageNeverTurnsTooFast()
        {
            const float WestLength = 300f;
            ScriptedRoads roads = Road.Through(new Vector3(-WestLength, 0f, 0f), Vector3.Zero, new Vector3(0f, 0f, 1000f));

            // The fastest cruising speed, 40 m/s, would turn the image far faster than allowed at the corner.
            ShotRequest fast = s_Request.WithSpeed(new FloatRange(36f, 144f));
            StreetDriveShot shot = CreateShot(roads, fast, 0f, 0f, 1f, 0f);

            Assert.Equal(40f, shot.Speed.SpeedAt(0f), 2);
            Assert.True(shot.Speed.SpeedAt(WestLength) < 30f, "The camera should slow down at the corner.");

            const float Step = 0.05f;
            shot.TryEvaluate(0f, out CameraPose previous);
            Assert.Equal(90f, previous.HeadingDegrees, 1);
            for (float elapsed = Step; elapsed <= Duration; elapsed += Step)
            {
                shot.TryEvaluate(elapsed, out CameraPose pose);
                float turn = Math.Abs(ExponentialSmoothing.HeadingDifference(previous.HeadingDegrees, pose.HeadingDegrees));
                Assert.InRange(turn, 0f, StreetDriveShotFactory.MaxTurnDegreesPerSecond * Step * 1.1f);
                previous = pose;
            }

            Assert.Equal(0f, ExponentialSmoothing.HeadingDifference(0f, previous.HeadingDegrees), 1);
        }

        [Fact]
        public void Factory_DoesNotSwingAtSlightJointsOfAStraightLookingRoad()
        {
            // After a straight start, sections of 50 m whose ends alternate 0.9 m to the side: each section deviates
            // by about 1°, and they meet at joints of about 2°, as on a road drawn by hand.
            var points = new Vector3[41];
            for (int i = 0; i < points.Length; i++)
            {
                points[i] = new Vector3(i > 1 && i % 2 == 0 ? 0.9f : 0f, 0f, i * 50f);
            }

            StreetDriveShot shot = CreateShot(Road.Through(points), s_Request);

            const float Allowed = 0.01f;
            for (float elapsed = 0f; elapsed <= Duration; elapsed += 0.1f)
            {
                shot.TryEvaluate(elapsed, out CameraPose pose);
                Assert.InRange(ExponentialSmoothing.HeadingDifference(0f, pose.HeadingDegrees), -Allowed, Allowed);
            }
        }

        [Fact]
        public void Factory_LooksUpWithAClimbingRoad()
        {
            ScriptedRoads roads = Road.Through(Vector3.Zero, new Vector3(0f, 50f, 1000f));

            StreetDriveShot shot = CreateShot(roads, s_Request);
            shot.TryEvaluate(10f, out CameraPose pose);

            float slope = CameraGeometry.PitchTowards(50f, 1000f);
            Assert.Equal(s_FlattestPitch - slope, pose.PitchDegrees, 1);
            Assert.Equal(5f + s_LowestHeight, pose.Position.Y, 1);
        }

        [Fact]
        public void Factory_RisesAboveABridgeAcrossTheRoadWithoutTiltingDown()
        {
            var bridge = new Tower(0f, 150f, 20f);
            var factory = new StreetDriveShotFactory(Road.AlongZ(20, 500f), s_Ground, bridge, new SequenceRandom(0f));
            Assert.True(factory.TryCreate(s_Request, out IShot? created));
            var shot = (StreetDriveShot)created!;

            shot.TryEvaluate(0f, out CameraPose start);
            shot.TryEvaluate(15f, out CameraPose atBridge);

            Assert.Equal(s_LowestHeight, start.Position.Y, 2);
            Assert.True(atBridge.Position.Y >= bridge.TopHeight + StreetDriveShotFactory.ObstacleClearanceMeters - 0.01f);
            Assert.Equal(start.PitchDegrees, atBridge.PitchDegrees, 3);
        }

        [Fact]
        public void Factory_DrivesSlowerWhenNoRouteIsLongEnough()
        {
            ShotRequest request = s_Request.WithSpeed(new FloatRange(18f, 72f));

            // The fastest cruising speed, 20 m/s, would need 400 m of road.
            StreetDriveShot shot = CreateShot(Road.AlongZ(1, 250f), request, 0f, 0f, 1f, 0f);

            Assert.True(shot.Speed.TotalSeconds >= Duration);
            Assert.True(shot.Speed.SpeedAt(100f) < 15f);
        }

        [Fact]
        public void Factory_FailsWhenEvenTheSlowestSpeedNeedsALongerRoute()
        {
            var factory = new StreetDriveShotFactory(Road.AlongZ(1, 150f), s_Ground, NoObstacles.Instance, new SequenceRandom(0f));

            Assert.False(factory.TryCreate(s_Request, out IShot? shot));
            Assert.Null(shot);
        }

        [Theory]
        [InlineData(-1f, 0f)]
        [InlineData(25f, Duration)]
        public void Shot_StaysAtItsEndsOutsideItsDuration(float elapsed, float clampedElapsed)
        {
            StreetDriveShot shot = CreateShot(Road.AlongZ(20, 500f), s_Request);

            shot.TryEvaluate(elapsed, out CameraPose outside);
            shot.TryEvaluate(clampedElapsed, out CameraPose inside);

            ShotAssert.Equal(inside.Position, outside.Position);
        }

        private static StreetDriveShot CreateShot(ScriptedRoads roads, in ShotRequest request, params float[] fractions)
        {
            var random = new SequenceRandom(fractions.Length > 0 ? fractions : new[] { 0f });
            var factory = new StreetDriveShotFactory(roads, s_Ground, NoObstacles.Instance, random);

            Assert.True(factory.TryCreate(request, out IShot? shot));
            return Assert.IsType<StreetDriveShot>(shot);
        }
    }
}
