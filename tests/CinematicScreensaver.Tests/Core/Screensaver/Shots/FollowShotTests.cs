using System;
using System.Numerics;
using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class FollowShotTests
    {
        private const float Duration = 20f;
        private const float FieldOfView = 30f;
        private const float Distance = 100f;
        private const float Pitch = 30f;
        private const float Smoothing = 1.5f;

        /// <summary>The camera's height above the subject's center and its horizontal distance at 30° and 100 m.</summary>
        private const float HeightAbove = 50f;
        private static readonly float s_HorizontalDistance = 100f * (float)Math.Cos(Math.PI / 6d);

        private static readonly ShotRequest s_Request = new ShotRequest(Duration, FieldOfView, isMiniatureModeActive: true);

        private static readonly ShotRequest s_PausedRequest =
            new ShotRequest(Duration, FieldOfView, isMiniatureModeActive: true, canFollowWhilePaused: true);

        [Fact]
        public void Shot_FromBehind_LooksTheWayTheSubjectFaces()
        {
            var subject = ScriptedSubject.At(Vector3.Zero, headingDegrees: 0f);
            FollowShot shot = CreateShot(subject, FollowShotFactory.BehindHeadingOffsetDegrees);

            Assert.True(shot.TryEvaluate(0f, out CameraPose pose));

            ShotAssert.Equal(new Vector3(0f, 1f + HeightAbove, -s_HorizontalDistance), pose.Position);
            Assert.Equal(0f, pose.HeadingDegrees, precision: 3);
            Assert.Equal(Pitch, pose.PitchDegrees, precision: 3);
            ShotAssert.LooksAt(pose, subject.State.Center);
        }

        [Fact]
        public void Shot_FromAhead_LooksBackAtTheSubject()
        {
            var subject = ScriptedSubject.At(Vector3.Zero, headingDegrees: 0f);
            FollowShot shot = CreateShot(subject, FollowShotFactory.AheadHeadingOffsetDegrees);

            shot.TryEvaluate(0f, out CameraPose pose);

            ShotAssert.Equal(new Vector3(0f, 1f + HeightAbove, s_HorizontalDistance), pose.Position);
            Assert.Equal(180f, pose.HeadingDegrees, precision: 3);
            ShotAssert.LooksAt(pose, subject.State.Center);
        }

        [Fact]
        public void Shot_FromTheSide_LooksAcrossTheSubjectsWay()
        {
            var subject = ScriptedSubject.At(Vector3.Zero, headingDegrees: 0f);
            FollowShot shot = CreateShot(subject, FollowShotFactory.BesideHeadingOffsetDegrees);

            shot.TryEvaluate(0f, out CameraPose pose);

            ShotAssert.Equal(new Vector3(-s_HorizontalDistance, 1f + HeightAbove, 0f), pose.Position);
            Assert.Equal(90f, pose.HeadingDegrees, precision: 3);
            ShotAssert.LooksAt(pose, subject.State.Center);
        }

        [Fact]
        public void Shot_TravelsWithTheSubject()
        {
            var subject = ScriptedSubject.At(Vector3.Zero, headingDegrees: 0f);
            FollowShot shot = CreateShot(subject, FollowShotFactory.BehindHeadingOffsetDegrees);
            shot.TryEvaluate(0f, out _);

            subject.State = Subject.State(new Vector3(0f, 0f, 30f), headingDegrees: 0f);
            shot.TryEvaluate(1f, out CameraPose pose);

            ShotAssert.Equal(new Vector3(0f, 1f + HeightAbove, 30f - s_HorizontalDistance), pose.Position);
            ShotAssert.LooksAt(pose, subject.State.Center);
        }

        [Fact]
        public void Shot_TurnsWithTheSubjectDamped()
        {
            var subject = ScriptedSubject.At(Vector3.Zero, headingDegrees: 0f);
            FollowShot shot = CreateShot(subject, FollowShotFactory.BehindHeadingOffsetDegrees);
            shot.TryEvaluate(0f, out _);
            subject.State = Subject.State(Vector3.Zero, headingDegrees: 90f);

            shot.TryEvaluate(Smoothing, out CameraPose afterOneTimeConstant);
            float elapsed = Smoothing;
            CameraPose settled = afterOneTimeConstant;
            for (int i = 0; i < 10; i++)
            {
                elapsed += Smoothing;
                shot.TryEvaluate(elapsed, out settled);
            }

            Assert.Equal(90f * (1f - (float)Math.Exp(-1d)), afterOneTimeConstant.HeadingDegrees, precision: 2);
            ShotAssert.LooksAt(afterOneTimeConstant, subject.State.Center);
            Assert.Equal(90f, settled.HeadingDegrees, precision: 2);
        }

        [Fact]
        public void Shot_EndsWhenTheSubjectDisappears()
        {
            var subject = ScriptedSubject.At(Vector3.Zero);
            FollowShot shot = CreateShot(subject, FollowShotFactory.BehindHeadingOffsetDegrees);
            shot.TryEvaluate(0f, out CameraPose before);

            subject.IsGone = true;
            bool canContinue = shot.TryEvaluate(1f, out CameraPose after);

            Assert.False(canContinue);
            ShotAssert.Equal(before.Position, after.Position);
        }

        [Fact]
        public void Shot_EndsWhenTheSubjectGoesUnderground()
        {
            var subject = ScriptedSubject.At(Vector3.Zero);
            FollowShot shot = CreateShot(subject, FollowShotFactory.BehindHeadingOffsetDegrees);
            shot.TryEvaluate(0f, out _);

            subject.State = Subject.State(new Vector3(0f, -UndergroundCheck.MinDepthMeters - 1f, 20f));

            Assert.False(shot.TryEvaluate(1f, out _));
        }

        [Fact]
        public void Shot_StaysOnALoweredRoad()
        {
            var subject = ScriptedSubject.At(new Vector3(0f, -UndergroundCheck.MinDepthMeters + 1f, 0f));
            FollowShot shot = CreateShot(subject, FollowShotFactory.BehindHeadingOffsetDegrees);

            Assert.True(shot.TryEvaluate(0f, out _));
        }

        [Fact]
        public void Shot_StartsAboveTallBuildingsAndStillAimsAtTheSubject()
        {
            var subject = ScriptedSubject.At(Vector3.Zero);
            var tower = new Tower(0f, -s_HorizontalDistance - 10f, topHeight: 80f);
            FollowShot shot = CreateShot(subject, new TrailingHeading(0f, Smoothing), tower);

            shot.TryEvaluate(0f, out CameraPose pose);

            Assert.Equal(80f + PathClearance.MinObstacleClearanceMeters, pose.Position.Y, precision: 3);
            Assert.True(pose.PitchDegrees > Pitch);
            ShotAssert.LooksAt(pose, subject.State.Center);
        }

        [Fact]
        public void Shot_RisesQuicklyWhenSomethingTallComesUp()
        {
            var subject = ScriptedSubject.At(Vector3.Zero);
            var obstacles = new SequenceObstacles(null, 80f, 80f);
            FollowShot shot = CreateShot(subject, new TrailingHeading(0f, Smoothing), obstacles);
            float neededLift = 80f + PathClearance.MinObstacleClearanceMeters - (1f + HeightAbove);

            shot.TryEvaluate(0f, out _);
            float liftAtStart = shot.LiftMeters;
            shot.TryEvaluate(FollowShot.ClearanceCheckIntervalSeconds, out _);
            float liftAfterCheck = shot.LiftMeters;
            shot.TryEvaluate(FollowShot.ClearanceCheckIntervalSeconds + (5f * FollowShot.LiftRiseSeconds), out _);

            Assert.Equal(0f, liftAtStart);
            Assert.InRange(liftAfterCheck, 0.1f, neededLift);
            Assert.InRange(shot.LiftMeters, neededLift * 0.95f, neededLift);
        }

        [Fact]
        public void Shot_SinksSlowlyOnceTheWayIsClear()
        {
            var subject = ScriptedSubject.At(Vector3.Zero);
            var obstacles = new SequenceObstacles(80f, null);
            FollowShot shot = CreateShot(subject, new TrailingHeading(0f, Smoothing), obstacles);

            shot.TryEvaluate(0f, out _);
            float liftAtStart = shot.LiftMeters;
            shot.TryEvaluate(FollowShot.ClearanceCheckIntervalSeconds, out _);

            Assert.True(liftAtStart > 0f);
            Assert.InRange(shot.LiftMeters, liftAtStart * 0.8f, liftAtStart * 0.99f);
        }

        [Fact]
        public void Shot_ChecksTheClearanceAheadOfAMovingSubject()
        {
            const float Speed = 50f;
            const int Frames = 5;
            var subject = ScriptedSubject.At(Vector3.Zero);

            // Far from where the camera is, but in its way within the lookahead.
            var tower = new Tower(0f, 30f, topHeight: 80f);
            FollowShot shot = CreateShot(subject, new TrailingHeading(0f, Smoothing), tower);

            CameraPose pose = default;
            for (int frame = 0; frame <= Frames; frame++)
            {
                // Ends exactly at the first clearance check after the start.
                float elapsed = FollowShot.ClearanceCheckIntervalSeconds * frame / Frames;
                subject.State = Subject.State(new Vector3(0f, 0f, Speed * elapsed));
                shot.TryEvaluate(elapsed, out pose);
            }

            Assert.True(30f - pose.Position.Z > PathClearance.ObstacleRadiusMeters, "The camera is already at the tower.");
            Assert.True(shot.LiftMeters > 0f);
        }

        [Fact]
        public void Shot_Circling_TurnsAroundTheSubjectAndKeepsItCentered()
        {
            var subject = ScriptedSubject.At(Vector3.Zero, headingDegrees: 30f);
            FollowShot shot = CreateShot(subject, new CirclingHeading(0f, 10f), NoObstacles.Instance);

            shot.TryEvaluate(0f, out CameraPose start);
            shot.TryEvaluate(9f, out CameraPose later);

            Assert.Equal(0f, start.HeadingDegrees, precision: 3);
            Assert.Equal(90f, later.HeadingDegrees, precision: 3);
            ShotAssert.Equal(new Vector3(-s_HorizontalDistance, 1f + HeightAbove, 0f), later.Position);
            ShotAssert.LooksAt(later, subject.State.Center);
        }

        [Fact]
        public void Shot_Circling_ChecksTheClearanceAheadOnTheCircle()
        {
            const int Frames = 5;
            var subject = ScriptedSubject.At(Vector3.Zero, speed: 0f);

            // On the circle, 45° further round than the start: out of reach at first, but in the camera's way.
            var tower = new Tower(-61.2f, -61.2f, topHeight: 80f);
            FollowShot shot = CreateShot(subject, new CirclingHeading(0f, 20f), tower);

            CameraPose pose = default;
            for (int frame = 0; frame <= Frames; frame++)
            {
                shot.TryEvaluate(FollowShot.ClearanceCheckIntervalSeconds * frame / Frames, out pose);
            }

            float distanceToTower = Vector2.Distance(new Vector2(pose.Position.X, pose.Position.Z), new Vector2(-61.2f, -61.2f));
            Assert.True(distanceToTower > PathClearance.ObstacleRadiusMeters, "The camera is already at the tower.");
            Assert.True(shot.LiftMeters > 0f);
        }

        [Fact]
        public void Factory_IsNotAvailableWhileThePauseStopsTheCity()
        {
            FollowShotFactory factory = CreateFactory(FixedSimulation.Paused, ScriptedSubject.At(Vector3.Zero));

            Assert.False(factory.IsAvailable(s_Request));
            Assert.False(factory.TryCreate(s_Request, out _));
        }

        [Fact]
        public void Factory_CirclesAStandingSubjectWhilePausedIfAllowed()
        {
            var request = new ShotRequest(Duration, FieldOfView, isMiniatureModeActive: true, canFollowWhilePaused: true);
            var standing = ScriptedSubject.At(Vector3.Zero, speed: 0f);
            FollowShotFactory factory = CreateFactory(FixedSimulation.Paused, standing);

            Assert.True(factory.IsAvailable(request));
            Assert.True(factory.TryCreate(request, out IShot? shot));

            var heading = Assert.IsType<CirclingHeading>(Assert.IsType<FollowShot>(shot).Heading);
            Assert.True(FollowShotFactory.PausedCirclingDegreesPerSecond.Contains(Math.Abs(heading.SpeedDegreesPerSecond)));
        }

        [Fact]
        public void Factory_WhilePaused_StartsTheCircleWhereNoBuildingHidesTheSubject()
        {
            // All draws 0: the circle starts at 0° (camera to the south) and turns clockwise by 40° during the shot.
            var wallToTheSouth = new BuildingBoxes((new Vector3(-15f, 0f, -30f), new Vector3(15f, 200f, -20f)));
            FollowShotFactory factory = CreatePausedFactory(wallToTheSouth, ScriptedSubject.At(Vector3.Zero, speed: 0f));

            Assert.True(factory.TryCreate(s_PausedRequest, out IShot? shot));

            var heading = Assert.IsType<CirclingHeading>(Assert.IsType<FollowShot>(shot).Heading);
            Assert.Equal(360f / FollowShotFactory.CirclingStartAttempts, heading.StartHeadingDegrees, precision: 3);
            Assert.Equal(FollowShotFactory.PausedCirclingDegreesPerSecond.Min, heading.SpeedDegreesPerSecond, precision: 3);
        }

        [Fact]
        public void Factory_WhilePaused_DrawsAnotherSubjectWhenBuildingsHideTheFirstFromAllSides()
        {
            var hidden = ScriptedSubject.At(Vector3.Zero, speed: 0f);
            var inSight = ScriptedSubject.At(new Vector3(1000f, 0f, 1000f), speed: 0f);
            var roofOverTheFirst = new BuildingBoxes((new Vector3(-200f, 5f, -200f), new Vector3(200f, 500f, 200f)));
            FollowShotFactory factory = CreatePausedFactory(roofOverTheFirst, hidden, inSight);

            Assert.True(factory.TryCreate(s_PausedRequest, out IShot? shot));

            shot!.TryEvaluate(0f, out CameraPose pose);
            ShotAssert.LooksAt(pose, inSight.State.Center);
        }

        [Fact]
        public void Factory_WhilePaused_CirclesTheFirstSubjectWhenNoneIsInSight()
        {
            var first = ScriptedSubject.At(Vector3.Zero, speed: 0f);
            var second = ScriptedSubject.At(new Vector3(1000f, 0f, 1000f), speed: 0f);
            FollowShotFactory factory = CreatePausedFactory(BlockedSight.Instance, first, second);

            Assert.True(factory.TryCreate(s_PausedRequest, out IShot? shot));

            shot!.TryEvaluate(0f, out CameraPose pose);
            ShotAssert.LooksAt(pose, first.State.Center);
        }

        [Fact]
        public void Factory_WhileTheGameRuns_DoesNotCheckTheSight()
        {
            var buildings = new BuildingBoxes();
            var factory = new FollowShotFactory(
                ShotType.FollowVehicle, new SubjectSequence(ScriptedSubject.At(Vector3.Zero)), FollowProfile.Vehicle,
                FixedSimulation.Running, Clearance.OverGround(0f), new FlatGround(0f), buildings, new SequenceRandom(0f));

            Assert.True(factory.TryCreate(s_PausedRequest, out _));
            Assert.Equal(0, buildings.QueryCount);
        }

        [Fact]
        public void Factory_CountsLessWhilePausedThanWhileTheGameRuns()
        {
            var subject = ScriptedSubject.At(Vector3.Zero);

            Assert.Equal(FollowShotFactory.PausedWeightFactor, CreateFactory(FixedSimulation.Paused, subject).GetWeightFactor(s_Request));
            Assert.Equal(WeightedSelection.NeutralWeightFactor, CreateFactory(FixedSimulation.Running, subject).GetWeightFactor(s_Request));
            Assert.True(FollowShotFactory.PausedWeightFactor < WeightedSelection.NeutralWeightFactor);
        }

        [Fact]
        public void Factory_FollowsWithATrailingCameraWhileTheGameRuns()
        {
            var request = new ShotRequest(Duration, FieldOfView, isMiniatureModeActive: true, canFollowWhilePaused: true);
            FollowShotFactory factory = CreateFactory(FixedSimulation.Running, ScriptedSubject.At(Vector3.Zero));

            Assert.True(factory.TryCreate(request, out IShot? shot));

            Assert.IsType<TrailingHeading>(Assert.IsType<FollowShot>(shot).Heading);
        }

        [Fact]
        public void Factory_IsNotAvailableWithoutSubjects()
        {
            FollowShotFactory factory = CreateFactory(FixedSimulation.Running);

            Assert.False(factory.IsAvailable(s_Request));
            Assert.False(factory.TryCreate(s_Request, out _));
        }

        [Fact]
        public void Factory_HasTheTypeItWasCreatedFor()
        {
            FollowShotFactory factory = CreateFactory(FixedSimulation.Running, ScriptedSubject.At(Vector3.Zero));

            Assert.Equal(ShotType.FollowVehicle, factory.Type);
            Assert.True(factory.IsAvailable(s_Request));
        }

        [Fact]
        public void Factory_SkipsSubjectsUndergroundStandingStillOrGone()
        {
            var underground = ScriptedSubject.At(new Vector3(0f, -50f, 0f));
            var standing = ScriptedSubject.At(Vector3.Zero, speed: 0f);
            var gone = new ScriptedSubject(default) { IsGone = true };
            var driving = ScriptedSubject.At(new Vector3(500f, 0f, 500f));
            FollowShotFactory factory = CreateFactory(FixedSimulation.Running, underground, standing, gone, driving);

            Assert.True(factory.TryCreate(s_Request, out IShot? shot));
            Assert.NotNull(shot);
            shot!.TryEvaluate(0f, out CameraPose pose);
            ShotAssert.LooksAt(pose, driving.State.Center);
        }

        [Fact]
        public void Factory_GivesUpAfterTooManyUnfitSubjects()
        {
            var subjects = new IFollowSubject[FollowShotFactory.MaxPickAttempts + 1];
            for (int i = 0; i < FollowShotFactory.MaxPickAttempts; i++)
            {
                subjects[i] = ScriptedSubject.At(Vector3.Zero, speed: 0f);
            }

            subjects[FollowShotFactory.MaxPickAttempts] = ScriptedSubject.At(Vector3.Zero);
            var source = new SubjectSequence(subjects);
            var factory = new FollowShotFactory(
                ShotType.FollowVehicle, source, FollowProfile.Vehicle, FixedSimulation.Running,
                Clearance.OverGround(0f), new FlatGround(0f), BuildingBoxes.None, new SequenceRandom(0f));

            Assert.False(factory.TryCreate(s_Request, out _));
            Assert.Equal(FollowShotFactory.MaxPickAttempts, source.PickCount);
        }

        [Theory]
        [InlineData(0f, FollowShotFactory.BehindHeadingOffsetDegrees)]
        [InlineData(FollowShotFactory.BehindShare, FollowShotFactory.AheadHeadingOffsetDegrees)]
        [InlineData(FollowShotFactory.BehindShare + FollowShotFactory.AheadShare, FollowShotFactory.BesideHeadingOffsetDegrees)]
        public void Factory_DrawsTheAngleToTheSubject(float angleDraw, float expectedOffset)
        {
            // Pitch, angle, side (only for side views), view height.
            var random = new SequenceRandom(0f, angleDraw, 0f, 0f);

            FollowShot shot = CreateFactoryShot(s_Request, random);

            Assert.Equal(expectedOffset, Assert.IsType<TrailingHeading>(shot.Heading).OffsetDegrees);
        }

        [Fact]
        public void Factory_TurnsWithTheSubjectAsDampedAsItsProfileSays()
        {
            FollowShot shot = CreateFactoryShot(s_Request, new SequenceRandom(0f));

            Assert.Equal(
                FollowProfile.Citizen.HeadingSmoothingSeconds,
                Assert.IsType<TrailingHeading>(shot.Heading).SmoothingSeconds);
            Assert.True(FollowProfile.Citizen.HeadingSmoothingSeconds > FollowProfile.Vehicle.HeadingSmoothingSeconds);
        }

        [Theory]
        [InlineData(true, 30f)]
        [InlineData(false, 15f)]
        public void Factory_LooksFlatterWithoutTheMiniatureMode(bool isMiniatureModeActive, float expectedPitch)
        {
            var request = new ShotRequest(Duration, FieldOfView, isMiniatureModeActive);

            FollowShot shot = CreateFactoryShot(request, new SequenceRandom(0f));
            shot.TryEvaluate(0f, out CameraPose pose);

            Assert.Equal(expectedPitch, pose.PitchDegrees, precision: 3);
        }

        [Theory]
        [InlineData(5f, 0f, 30f)]
        [InlineData(20f, 0f, 80f)]
        [InlineData(20f, 0.99f, 139.4f)]
        [InlineData(60f, 0.99f, 150f)]
        public void Factory_FramesVehiclesBySize(float sizeMeters, float sizeDraw, float expectedViewHeight)
        {
            var subject = ScriptedSubject.At(Vector3.Zero, sizeMeters: sizeMeters);
            var factory = new FollowShotFactory(
                ShotType.FollowVehicle, new SubjectSequence(subject), FollowProfile.Vehicle, FixedSimulation.Running,
                Clearance.OverGround(-1000f), new FlatGround(-1000f), BuildingBoxes.None, new SequenceRandom(0f, 0f, sizeDraw));

            factory.TryCreate(s_Request, out IShot? shot);
            shot!.TryEvaluate(0f, out CameraPose pose);

            float expectedDistance = CameraGeometry.DistanceForViewHeight(expectedViewHeight, FieldOfView);
            Assert.Equal(expectedDistance, Vector3.Distance(pose.Position, subject.State.Center), precision: 1);
        }

        private static FollowShot CreateShot(ScriptedSubject subject, float headingOffset) =>
            CreateShot(subject, new TrailingHeading(headingOffset, Smoothing), NoObstacles.Instance);

        private static FollowShot CreateShot(ScriptedSubject subject, IFollowHeading heading, IObstacleHeightProbe obstacles) =>
            new FollowShot(
                subject,
                heading,
                new PathClearance(new FlatGround(0f), obstacles),
                new FlatGround(0f),
                Distance,
                Pitch,
                Duration);

        private static FollowShotFactory CreateFactory(FixedSimulation simulation, params IFollowSubject[] subjects) =>
            new FollowShotFactory(
                ShotType.FollowVehicle,
                new SubjectSequence(subjects),
                FollowProfile.Vehicle,
                simulation,
                Clearance.OverGround(0f),
                new FlatGround(0f),
                BuildingBoxes.None,
                new SequenceRandom(0f));

        private static FollowShotFactory CreatePausedFactory(ISightLineProbe sightLines, params IFollowSubject[] subjects) =>
            new FollowShotFactory(
                ShotType.FollowVehicle,
                new SubjectSequence(subjects),
                FollowProfile.Vehicle,
                FixedSimulation.Paused,
                Clearance.OverGround(0f),
                new FlatGround(0f),
                sightLines,
                new SequenceRandom(0f));

        private static FollowShot CreateFactoryShot(in ShotRequest request, SequenceRandom random)
        {
            var factory = new FollowShotFactory(
                ShotType.FollowCitizen,
                new SubjectSequence(ScriptedSubject.At(Vector3.Zero)),
                FollowProfile.Citizen,
                FixedSimulation.Running,
                Clearance.OverGround(-1000f),
                new FlatGround(-1000f),
                BuildingBoxes.None,
                random);

            Assert.True(factory.TryCreate(request, out IShot? shot));
            return Assert.IsType<FollowShot>(shot);
        }
    }
}
