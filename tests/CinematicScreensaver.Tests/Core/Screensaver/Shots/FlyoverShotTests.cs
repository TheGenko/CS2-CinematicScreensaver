using System.Numerics;
using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Screensaver.Shots;
using CinematicScreensaver.Core.Units;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class FlyoverShotTests
    {
        private const float Duration = 20f;
        private const float FieldOfView = 30f;

        private static readonly ShotTarget s_Target = new ShotTarget(new Vector3(1000f, 50f, -2000f), 40f, 30f);
        /// <summary>10 to 20 meters per second.</summary>
        private static readonly FloatRange s_SpeedKilometersPerHour = new FloatRange(36f, 72f);

        private static readonly ShotRequest s_Request =
            new ShotRequest(Duration, FieldOfView, isMiniatureModeActive: true).WithSpeed(s_SpeedKilometersPerHour);

        private static readonly ShotRequest s_NaturalRequest =
            new ShotRequest(Duration, FieldOfView, isMiniatureModeActive: false).WithSpeed(s_SpeedKilometersPerHour);

        [Fact]
        public void Shot_MovesInAStraightLineAtConstantSpeed()
        {
            var shot = new FlyoverShot(new Vector3(0f, 100f, 0f), new Vector3(100f, 100f, 0f), 40f, 10f, 10f);

            Assert.True(shot.TryEvaluate(2.5f, out CameraPose pose));

            ShotAssert.Equal(new Vector3(25f, 100f, 0f), pose.Position);
            Assert.Equal(40f, pose.PitchDegrees);
            Assert.Equal(10f, pose.HeadingDegrees);
        }

        [Theory]
        [InlineData(-1f, 0f)]
        [InlineData(15f, 100f)]
        public void Shot_StaysAtItsEndsOutsideItsDuration(float elapsed, float expectedX)
        {
            var shot = new FlyoverShot(Vector3.Zero, new Vector3(100f, 0f, 0f), 40f, 0f, 10f);

            shot.TryEvaluate(elapsed, out CameraPose pose);

            Assert.Equal(expectedX, pose.Position.X);
        }

        // Fractions from the sum of the forward and backward shares upwards draw a sideways glide.
        [Theory]
        [InlineData(0.4f)]
        [InlineData(0.67f)]
        [InlineData(0.99f)]
        public void Factory_ShowsTheTargetInTheCenterHalfwayThrough(float fraction)
        {
            FlyoverShot shot = CreateShot(fraction, Clearance.OverGround(0f));

            shot.TryEvaluate(Duration / 2f, out CameraPose pose);

            ShotAssert.LooksAt(pose, s_Target.AimPoint);
        }

        [Fact]
        public void Factory_DrawsObliquePitchesWithTheMiniatureMode()
        {
            FlyoverShot low = CreateShot(0.4f, Clearance.OverGround(0f));
            FlyoverShot high = CreateShot(0.99f, Clearance.OverGround(0f));

            Assert.True(ShotPerspective.PitchDegrees.Contains(low.PitchDegrees));
            Assert.True(ShotPerspective.PitchDegrees.Contains(high.PitchDegrees));
            Assert.True(low.PitchDegrees < high.PitchDegrees);
        }

        [Theory]
        [InlineData(0.45f)]
        [InlineData(0.8f)]
        public void Factory_GlidesSidewaysAtASpeedFromTheRangeWithTheMiniatureMode(float fraction)
        {
            FlyoverShot shot = CreateShot(fraction, Clearance.OverGround(0f));

            AssertTravel(shot, fraction);
            Assert.InRange(TravelCosine(shot), -0.51f, 0.51f);
        }

        [Fact]
        public void Factory_GlidesSidewaysWithFlatterPitchesWithoutTheMiniatureMode()
        {
            // A fraction above the forward and backward shares draws a sideways glide; 0.45 lands below the oblique range.
            FlyoverShot shot = CreateShot(0.45f, Clearance.OverGround(0f), s_NaturalRequest);

            Assert.True(FlyoverShotFactory.PanoramaPitchDegrees.Contains(shot.PitchDegrees));
            Assert.True(shot.PitchDegrees < ShotPerspective.PitchDegrees.Min);
            AssertTravel(shot, 0.45f);
            Assert.InRange(TravelCosine(shot), -0.51f, 0.51f);
            shot.TryEvaluate(Duration / 2f, out CameraPose halfway);
            ShotAssert.LooksAt(halfway, s_Target.AimPoint);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Factory_TravelsForwardAndArrivesAtTheTarget(bool isMiniatureModeActive)
        {
            // A fraction below the forward share draws a forward flight.
            FlyoverShot shot = CreateShot(0.1f, Clearance.OverGround(0f), RequestFor(isMiniatureModeActive));

            Assert.True(DepthTravelPitchesFor(isMiniatureModeActive).Contains(shot.PitchDegrees));
            AssertTravel(shot, 0.1f);
            Assert.True(TravelCosine(shot) >= MinDepthTravelCosine());

            shot.TryEvaluate(Duration, out CameraPose end);
            ShotAssert.LooksAt(end, s_Target.AimPoint);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Factory_TravelsBackwardFromTheTarget(bool isMiniatureModeActive)
        {
            // A fraction between the forward share and the sum of both shares draws a backward flight.
            FlyoverShot shot = CreateShot(0.3f, Clearance.OverGround(0f), RequestFor(isMiniatureModeActive));

            Assert.True(DepthTravelPitchesFor(isMiniatureModeActive).Contains(shot.PitchDegrees));
            AssertTravel(shot, 0.3f);
            Assert.True(-TravelCosine(shot) >= MinDepthTravelCosine());

            shot.TryEvaluate(0f, out CameraPose start);
            ShotAssert.LooksAt(start, s_Target.AimPoint);
        }

        [Fact]
        public void Factory_MovesAtExactlyTheSpeedOfAClosedRange()
        {
            const float KilometersPerHour = 54f;
            ShotRequest request = new ShotRequest(Duration, FieldOfView, isMiniatureModeActive: true)
                .WithSpeed(new FloatRange(KilometersPerHour, KilometersPerHour));

            FlyoverShot slow = CreateShot(0f, Clearance.OverGround(0f), request);
            FlyoverShot fast = CreateShot(0.99f, Clearance.OverGround(0f), request);

            float expected = KilometersPerHour * SpeedConversion.MetersPerSecondPerKilometerPerHour * Duration;
            Assert.Equal(expected, (slow.EndPosition - slow.StartPosition).Length(), precision: 2);
            Assert.Equal(expected, (fast.EndPosition - fast.StartPosition).Length(), precision: 2);
        }

        [Fact]
        public void Factory_RaisesThePathAboveHighGroundAndStillShowsTheTarget()
        {
            const float GroundHeight = 5000f;
            FlyoverShot shot = CreateShot(0.5f, Clearance.OverGround(GroundHeight));

            float minimum = GroundHeight + PathClearance.MinGroundClearanceMeters;
            Assert.True(shot.StartPosition.Y >= minimum - 0.01f);
            Assert.True(shot.EndPosition.Y >= minimum - 0.01f);
            Assert.Equal(shot.StartPosition.Y, shot.EndPosition.Y, precision: 3);
            shot.TryEvaluate(Duration / 2f, out CameraPose halfway);
            ShotAssert.LooksAt(halfway, s_Target.AimPoint, toleranceMeters: 0.5f);
        }

        [Fact]
        public void Factory_RaisesThePathAboveObstaclesAndStillShowsTheTarget()
        {
            const float Top = 900f;
            FlyoverShot shot = CreateShot(
                0.5f, new PathClearance(new FlatGround(0f), new SequenceObstacles(Top)), s_NaturalRequest);

            Assert.True(shot.StartPosition.Y >= Top + PathClearance.MinObstacleClearanceMeters - 0.01f);
            Assert.True(shot.PitchDegrees > FlyoverShotFactory.PanoramaPitchDegrees.Max);
            shot.TryEvaluate(Duration / 2f, out CameraPose halfway);
            ShotAssert.LooksAt(halfway, s_Target.AimPoint, toleranceMeters: 0.5f);
        }

        [Fact]
        public void Factory_StopsAtTheFirstPerspectiveThatNeedsNoRaising()
        {
            FlyoverShot unobstructed = CreateShot(0.5f, Clearance.OverGround(0f));
            var obstacles = new SequenceObstacles(1000f, 800f, null);

            FlyoverShot shot = CreateShot(0.5f, new PathClearance(new FlatGround(0f), obstacles));

            Assert.Equal(3, obstacles.QueryCount);
            ShotAssert.Equal(unobstructed.StartPosition, shot.StartPosition);
        }

        [Fact]
        public void Factory_TakesThePerspectiveThatNeedsTheLeastRaising()
        {
            var obstacles = new SequenceObstacles(1000f, 600f, 900f, 700f);

            FlyoverShot shot = CreateShot(0.5f, new PathClearance(new FlatGround(0f), obstacles));

            Assert.Equal(FlyoverShotFactory.PlanAttempts, obstacles.QueryCount);
            Assert.Equal(600f + PathClearance.MinObstacleClearanceMeters, shot.StartPosition.Y, precision: 2);
        }

        [Fact]
        public void Factory_LeavesThePathAloneOverLowGround()
        {
            FlyoverShot overLowGround = CreateShot(0.5f, Clearance.OverGround(-100f));
            FlyoverShot overLowerGround = CreateShot(0.5f, Clearance.OverGround(-200f));

            Assert.Equal(overLowerGround.StartPosition.Y, overLowGround.StartPosition.Y, precision: 3);
            Assert.Equal(overLowerGround.PitchDegrees, overLowGround.PitchDegrees, precision: 3);
        }

        [Fact]
        public void Factory_IsUnavailableWithoutTargets()
        {
            var factory = new FlyoverShotFactory(new FixedTargets(null), Clearance.OverGround(0f), new SequenceRandom(0.5f));

            Assert.False(factory.IsAvailable(s_Request));
            Assert.False(factory.TryCreate(s_Request, out IShot? shot));
            Assert.Null(shot);
            Assert.Equal(ShotType.Flyover, factory.Type);
        }

        [Theory]
        [InlineData(0f, 30f)]
        [InlineData(10f, 0f)]
        [InlineData(10f, 180f)]
        public void Factory_RejectsInvalidRequests(float duration, float fieldOfView)
        {
            var factory = new FlyoverShotFactory(new FixedTargets(s_Target), Clearance.OverGround(0f), new SequenceRandom(0.5f));

            Assert.False(factory.TryCreate(new ShotRequest(duration, fieldOfView, isMiniatureModeActive: false), out _));
        }

        private static FlyoverShot CreateShot(float fraction, PathClearance clearance) =>
            CreateShot(fraction, clearance, s_Request);

        private static FlyoverShot CreateShot(float fraction, PathClearance clearance, ShotRequest request)
        {
            var factory = new FlyoverShotFactory(new FixedTargets(s_Target), clearance, new SequenceRandom(fraction));
            Assert.True(factory.TryCreate(request, out IShot? shot));
            return Assert.IsType<FlyoverShot>(shot);
        }

        /// <summary>Asserts a level path whose length follows from the speed drawn with the fraction.</summary>
        private static void AssertTravel(FlyoverShot shot, float fraction)
        {
            Vector3 travel = shot.EndPosition - shot.StartPosition;
            float kilometersPerHour = s_SpeedKilometersPerHour.Min
                + (fraction * (s_SpeedKilometersPerHour.Max - s_SpeedKilometersPerHour.Min));

            Assert.Equal(0f, travel.Y);
            Assert.Equal(
                kilometersPerHour * SpeedConversion.MetersPerSecondPerKilometerPerHour * Duration,
                travel.Length(),
                precision: 2);
        }

        private static ShotRequest RequestFor(bool isMiniatureModeActive) =>
            isMiniatureModeActive ? s_Request : s_NaturalRequest;

        /// <summary>
        /// With the miniature mode, forward and backward flights keep the oblique view that keeps the horizon out of
        /// the image; without it they look flat.
        /// </summary>
        private static FloatRange DepthTravelPitchesFor(bool isMiniatureModeActive) =>
            isMiniatureModeActive ? ShotPerspective.PitchDegrees : FlyoverShotFactory.DepthTravelPitchDegrees;

        private static float MinDepthTravelCosine() =>
            (float)System.Math.Cos(CameraGeometry.ToRadians(FlyoverShotFactory.DepthTravelAngleDegrees.Max)) - 0.001f;

        /// <summary>Returns the cosine of the horizontal angle between view and travel direction.</summary>
        private static float TravelCosine(FlyoverShot shot)
        {
            Vector3 view = CameraGeometry.HorizontalDirection(shot.HeadingDegrees);
            return Vector3.Dot(view, Vector3.Normalize(shot.EndPosition - shot.StartPosition));
        }
    }
}
