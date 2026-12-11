using System;
using CinematicScreensaver.Core;
using CinematicScreensaver.Core.Screensaver.Shots;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver.Shots
{
    public class ShotDirectorTests
    {
        private static readonly ShotRequest s_Request = new ShotRequest(15f, 30f, isMiniatureModeActive: true);

        private readonly StubShotFactory m_Flyover = new StubShotFactory(ShotType.Flyover);
        private readonly StubShotFactory m_Orbit = new StubShotFactory(ShotType.Orbit);

        [Theory]
        [InlineData(0.1f, ShotType.Flyover)]
        [InlineData(0.9f, ShotType.Orbit)]
        public void NextShot_IsDrawnByWeight(float fraction, ShotType expected)
        {
            ShotDirector director = CreateDirector(fraction);
            ShotTypeSetting[] settings = ShotTypeSettings.Of((ShotType.Flyover, true, 1), (ShotType.Orbit, true, 1));

            Assert.True(director.TryCreateNextShot(settings, s_Request, out IShot? shot, out ShotType type));

            Assert.Equal(expected, type);
            Assert.NotNull(shot);
            Assert.Equal(s_Request.DurationSeconds, shot!.DurationSeconds);
        }

        [Theory]
        [InlineData(0.6f, ShotType.Flyover)]
        [InlineData(0.7f, ShotType.Orbit)]
        public void NextShot_IsDrawnByTheWeightScaledByItsFactory(float fraction, ShotType expected)
        {
            // Weights 1 and 0.5 after scaling: the flyover owns the first two thirds.
            m_Orbit.WeightFactor = 0.5f;
            ShotDirector director = CreateDirector(fraction);
            ShotTypeSetting[] settings = ShotTypeSettings.Of((ShotType.Flyover, true, 1), (ShotType.Orbit, true, 1));

            Assert.True(director.TryCreateNextShot(settings, s_Request, out _, out ShotType type));

            Assert.Equal(expected, type);
        }

        [Fact]
        public void TypesScaledToNoWeight_AreSkipped()
        {
            m_Flyover.WeightFactor = 0f;
            ShotDirector director = CreateDirector(0f);
            ShotTypeSetting[] settings = ShotTypeSettings.Of((ShotType.Flyover, true, 10), (ShotType.Orbit, true, 1));

            Assert.True(director.TryCreateNextShot(settings, s_Request, out _, out ShotType type));

            Assert.Equal(ShotType.Orbit, type);
            Assert.Equal(0, m_Flyover.CreateCount);
        }

        [Fact]
        public void FailedType_LeavesTheOthersInTheirProportions()
        {
            // After the flyover fails, the fraction 0.5 falls into the second half: the follow shot of weight 1
            // after the orbit of weight 1.
            m_Flyover.CanCreate = false;
            var follow = new StubShotFactory(ShotType.FollowVehicle);
            var director = new ShotDirector(new[] { m_Flyover, m_Orbit, follow }, new SequenceRandom(0f, 0.5f));
            ShotTypeSetting[] settings = ShotTypeSettings.Of(
                (ShotType.Flyover, true, 2), (ShotType.Orbit, true, 1), (ShotType.FollowVehicle, true, 1));

            Assert.True(director.TryCreateNextShot(settings, s_Request, out _, out ShotType type));

            Assert.Equal(ShotType.FollowVehicle, type);
        }

        [Theory]
        [InlineData(0.4f, ShotType.Orbit)]
        [InlineData(0.3f, ShotType.Flyover)]
        public void TypeShownLast_CountsLessInTheNextDraw(float secondFraction, ShotType expected)
        {
            // The first draw shows a flyover; then its weight 1 counts half: the flyover owns the first third.
            ShotDirector director = new ShotDirector(new[] { m_Flyover, m_Orbit }, new SequenceRandom(0.1f, secondFraction));
            ShotTypeSetting[] settings = ShotTypeSettings.Of((ShotType.Flyover, true, 1), (ShotType.Orbit, true, 1));
            Assert.True(director.TryCreateNextShot(settings, s_Request, out _, out ShotType first));
            Assert.Equal(ShotType.Flyover, first);

            Assert.True(director.TryCreateNextShot(settings, s_Request, out _, out ShotType second));

            Assert.Equal(expected, second);
        }

        [Fact]
        public void OnlyEnabledType_CanFollowItself()
        {
            ShotDirector director = CreateDirector(0.9f);
            ShotTypeSetting[] settings = ShotTypeSettings.Of((ShotType.Flyover, false, 1), (ShotType.Orbit, true, 1));

            Assert.True(director.TryCreateNextShot(settings, s_Request, out _, out _));
            Assert.True(director.TryCreateNextShot(settings, s_Request, out _, out ShotType type));

            Assert.Equal(ShotType.Orbit, type);
        }

        [Fact]
        public void FailedType_DoesNotCountAsShown()
        {
            // The flyover fails in the first draw, so the orbit is shown: in the next draw the flyover keeps its weight 1
            // and the orbit counts half, so the fraction 0.6 falls on the flyover.
            m_Flyover.CanCreate = false;
            ShotDirector director = new ShotDirector(new[] { m_Flyover, m_Orbit }, new SequenceRandom(0f, 0.4f, 0.6f));
            ShotTypeSetting[] settings = ShotTypeSettings.Of((ShotType.Flyover, true, 1), (ShotType.Orbit, true, 1));
            Assert.True(director.TryCreateNextShot(settings, s_Request, out _, out _));
            m_Flyover.CanCreate = true;

            Assert.True(director.TryCreateNextShot(settings, s_Request, out _, out ShotType type));

            Assert.Equal(ShotType.Flyover, type);
        }

        [Fact]
        public void DisabledTypes_AreSkipped()
        {
            ShotDirector director = CreateDirector(0f);
            ShotTypeSetting[] settings = ShotTypeSettings.Of((ShotType.Flyover, false, 10), (ShotType.Orbit, true, 1));

            director.TryCreateNextShot(settings, s_Request, out _, out ShotType type);

            Assert.Equal(ShotType.Orbit, type);
            Assert.Equal(0, m_Flyover.CreateCount);
        }

        [Fact]
        public void UnavailableTypes_AreSkipped()
        {
            m_Flyover.Available = false;
            ShotDirector director = CreateDirector(0f);
            ShotTypeSetting[] settings = ShotTypeSettings.Of((ShotType.Flyover, true, 10), (ShotType.Orbit, true, 1));

            director.TryCreateNextShot(settings, s_Request, out _, out ShotType type);

            Assert.Equal(ShotType.Orbit, type);
        }

        [Fact]
        public void TypesWithoutFactory_AreSkipped()
        {
            ShotDirector director = CreateDirector(0f);
            ShotTypeSetting[] settings = ShotTypeSettings.Of((ShotType.FollowCitizen, true, 10), (ShotType.Orbit, true, 1));

            Assert.True(director.TryCreateNextShot(settings, s_Request, out _, out ShotType type));
            Assert.Equal(ShotType.Orbit, type);
        }

        [Fact]
        public void FailedType_FallsBackToTheOthers()
        {
            m_Flyover.CanCreate = false;
            ShotDirector director = CreateDirector(0f);
            ShotTypeSetting[] settings = ShotTypeSettings.Of((ShotType.Flyover, true, 10), (ShotType.Orbit, true, 1));

            Assert.True(director.TryCreateNextShot(settings, s_Request, out _, out ShotType type));

            Assert.Equal(ShotType.Orbit, type);
            Assert.Equal(1, m_Flyover.CreateCount);
        }

        [Fact]
        public void NothingPossible_CreatesNoShot()
        {
            m_Flyover.CanCreate = false;
            m_Orbit.Available = false;
            ShotDirector director = CreateDirector(0.5f);
            ShotTypeSetting[] settings = ShotTypeSettings.Of((ShotType.Flyover, true, 1), (ShotType.Orbit, true, 1));

            Assert.False(director.TryCreateNextShot(settings, s_Request, out IShot? shot, out _));
            Assert.Null(shot);
        }

        [Fact]
        public void NextShot_IsRequestedWithTheSpeedOfItsType()
        {
            var orbitSpeed = new FloatRange(2f, 4f);
            ShotDirector director = CreateDirector(0.9f);
            ShotTypeSetting[] settings =
            {
                new ShotTypeSetting(ShotType.Flyover, true, 1, new FloatRange(10f, 50f)),
                new ShotTypeSetting(ShotType.Orbit, true, 1, orbitSpeed),
            };

            Assert.True(director.TryCreateNextShot(settings, s_Request, out _, out ShotType type));

            Assert.Equal(ShotType.Orbit, type);
            Assert.Equal(orbitSpeed, m_Orbit.LastRequest.Speed);
            Assert.Equal(s_Request.DurationSeconds, m_Orbit.LastRequest.DurationSeconds);
            Assert.Equal(s_Request.IsMiniatureModeActive, m_Orbit.LastRequest.IsMiniatureModeActive);
        }

        [Fact]
        public void TwoFactoriesForOneType_AreRejected()
        {
            Assert.Throws<ArgumentException>(() => new ShotDirector(
                new[] { m_Flyover, new StubShotFactory(ShotType.Flyover) },
                new SequenceRandom()));
        }

        private ShotDirector CreateDirector(float fraction) =>
            new ShotDirector(new[] { m_Flyover, m_Orbit }, new SequenceRandom(fraction));
    }
}
