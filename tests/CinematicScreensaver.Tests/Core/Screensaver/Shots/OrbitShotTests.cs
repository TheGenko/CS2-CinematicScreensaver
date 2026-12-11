using System.Numerics;
using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class OrbitShotTests
    {
        private const float Duration = 20f;
        private const float FieldOfView = 30f;

        private static readonly ShotTarget s_Target = new ShotTarget(new Vector3(-300f, 20f, 700f), 60f, 40f);
        private static readonly FloatRange s_SpeedDegreesPerSecond = new FloatRange(3f, 6f);

        private static readonly ShotRequest s_Request =
            new ShotRequest(Duration, FieldOfView, isMiniatureModeActive: true).WithSpeed(s_SpeedDegreesPerSecond);

        [Fact]
        public void Shot_CirclesAtConstantSpeed()
        {
            var shot = new OrbitShot(Vector3.Zero, 100f, 100f, 0f, 10f, 30f);

            shot.TryEvaluate(9f, out CameraPose pose);

            Assert.Equal(90f, pose.HeadingDegrees, precision: 4);
            Assert.Equal(45f, pose.PitchDegrees, precision: 4);
            ShotAssert.Equal(new Vector3(-100f, 100f, 0f), pose.Position);
        }

        [Fact]
        public void Shot_StopsAtTheEndOfItsDuration()
        {
            var shot = new OrbitShot(Vector3.Zero, 100f, 100f, 0f, 10f, 30f);

            shot.TryEvaluate(100f, out CameraPose pose);

            Assert.Equal(300f, pose.HeadingDegrees, precision: 4);
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(0.42f)]
        [InlineData(0.99f)]
        public void Factory_KeepsTheTargetInTheCenterThroughout(float fraction)
        {
            OrbitShot shot = CreateShot(fraction, groundHeight: 0f);

            for (float elapsed = 0f; elapsed <= Duration; elapsed += 2.5f)
            {
                shot.TryEvaluate(elapsed, out CameraPose pose);
                ShotAssert.LooksAt(pose, s_Target.AimPoint);
            }
        }

        [Fact]
        public void Factory_FramesTheTargetBySize()
        {
            OrbitShot shot = CreateShot(0f, groundHeight: 0f);

            float viewHeight = s_Target.SizeMeters * OrbitShotFactory.ViewHeightPerSubjectSize.Min;
            float expectedDistance = CameraGeometry.DistanceForViewHeight(viewHeight, FieldOfView);
            float distance = new Vector2(shot.HorizontalRadiusMeters, shot.HeightAboveAimMeters).Length();
            Assert.Equal(expectedDistance, distance, precision: 2);
            Assert.Equal(ShotPerspective.PitchDegrees.Min, shot.PitchDegrees, precision: 3);
        }

        [Fact]
        public void Factory_FramesSmallTargetsNoCloserThanTheMinimumView()
        {
            var tiny = new ShotTarget(Vector3.Zero, 2f, 2f);
            var factory = new OrbitShotFactory(new FixedTargets(tiny), Clearance.OverGround(-1000f), new SequenceRandom(0.5f));
            factory.TryCreate(s_Request, out IShot? shot);
            var orbit = Assert.IsType<OrbitShot>(shot);

            float minimumDistance = CameraGeometry.DistanceForViewHeight(OrbitShotFactory.ViewHeightMeters.Min, FieldOfView);
            float distance = new Vector2(orbit.HorizontalRadiusMeters, orbit.HeightAboveAimMeters).Length();
            Assert.Equal(minimumDistance, distance, precision: 2);
        }

        [Fact]
        public void Factory_TurnsAtASpeedFromItsRange()
        {
            OrbitShot clockwise = CreateShot(0.2f, groundHeight: 0f);
            OrbitShot counterClockwise = CreateShot(0.7f, groundHeight: 0f);

            Assert.True(s_SpeedDegreesPerSecond.Contains(clockwise.HeadingSpeedDegreesPerSecond));
            Assert.True(s_SpeedDegreesPerSecond.Contains(-counterClockwise.HeadingSpeedDegreesPerSecond));
        }

        [Fact]
        public void Factory_RaisesTheCameraAboveHighGroundAndStillAimsAtTheTarget()
        {
            const float GroundHeight = 2000f;
            OrbitShot shot = CreateShot(0.5f, GroundHeight);

            for (float elapsed = 0f; elapsed <= Duration; elapsed += 5f)
            {
                shot.TryEvaluate(elapsed, out CameraPose pose);
                Assert.True(pose.Position.Y >= GroundHeight + PathClearance.MinGroundClearanceMeters - 0.01f);
                ShotAssert.LooksAt(pose, s_Target.AimPoint, toleranceMeters: 0.5f);
            }
        }

        [Fact]
        public void Factory_RaisesTheCameraAboveANearbyTowerAndStillAimsAtTheTarget()
        {
            // The tower stands where the unobstructed orbit would start.
            OrbitShot unobstructed = CreateShot(0.5f, groundHeight: 0f);
            Vector3 start = unobstructed.PositionAt(unobstructed.StartHeadingDegrees);
            var tower = new Tower(start.X, start.Z, topHeight: 1500f);
            var factory = new OrbitShotFactory(
                new FixedTargets(s_Target), new PathClearance(new FlatGround(0f), tower), new SequenceRandom(0.5f));
            Assert.True(factory.TryCreate(s_Request, out IShot? created));
            var shot = Assert.IsType<OrbitShot>(created);

            for (float elapsed = 0f; elapsed <= Duration; elapsed += 5f)
            {
                shot.TryEvaluate(elapsed, out CameraPose pose);
                Assert.True(pose.Position.Y >= tower.TopHeight + PathClearance.MinObstacleClearanceMeters - 0.01f);
                ShotAssert.LooksAt(pose, s_Target.AimPoint, toleranceMeters: 0.5f);
            }
        }

        [Fact]
        public void Factory_IsUnavailableWithoutTargets()
        {
            var factory = new OrbitShotFactory(new FixedTargets(null), Clearance.OverGround(0f), new SequenceRandom(0.5f));

            Assert.False(factory.IsAvailable(s_Request));
            Assert.False(factory.TryCreate(s_Request, out _));
            Assert.Equal(ShotType.Orbit, factory.Type);
        }

        private static OrbitShot CreateShot(float fraction, float groundHeight)
        {
            var factory = new OrbitShotFactory(
                new FixedTargets(s_Target), Clearance.OverGround(groundHeight), new SequenceRandom(fraction));
            Assert.True(factory.TryCreate(s_Request, out IShot? shot));
            return Assert.IsType<OrbitShot>(shot);
        }
    }
}
