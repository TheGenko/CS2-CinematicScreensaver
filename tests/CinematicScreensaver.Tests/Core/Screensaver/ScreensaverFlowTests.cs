using CinematicScreensaver.Core.Screensaver;
using Xunit;

namespace CinematicScreensaver.Tests.Core.Screensaver
{
    public class ScreensaverFlowTests
    {
        /// <summary>A frame time of 60 frames per second.</summary>
        private const float Frame = 1f / 60f;

        /// <summary>The transition between shots the tests start with: half a second out, half a second in.</summary>
        private const float Transition = 1f;

        private const float ShotFade = Transition / 2f;

        private readonly RecordingHost m_Host = new RecordingHost();
        private readonly ScreensaverFlow m_Flow;

        public ScreensaverFlowTests()
        {
            m_Flow = new ScreensaverFlow(m_Host);
        }

        [Fact]
        public void NewFlow_IsIdleAndClear()
        {
            Assert.Equal(ScreensaverPhase.Idle, m_Flow.Phase);
            Assert.False(m_Flow.IsRunning);
            Assert.Equal(0f, m_Flow.FadeLevel);
        }

        [Fact]
        public void Start_HidesTheInterfaceAndBeginsToFade()
        {
            Assert.True(m_Flow.Start(Transition));

            Assert.Equal(ScreensaverPhase.Entering, m_Flow.Phase);
            Assert.Equal(new[] { "HideInterface" }, m_Host.Calls);
        }

        [Fact]
        public void Start_IsRefusedWhileRunning()
        {
            m_Flow.Start(Transition);

            Assert.False(m_Flow.Start(Transition));
            Assert.Single(m_Host.Calls);
        }

        [Fact]
        public void Entering_TakesOverTheCameraOnlyOnceTheScreenIsBlack()
        {
            m_Flow.Start(Transition);
            float elapsed = 0f;

            while (!m_Host.Calls.Contains("TakeOverCamera"))
            {
                Assert.True(m_Flow.FadeLevel < 1f);
                m_Flow.Update(Frame, hasUserInput: false);
                elapsed += Frame;
            }

            Assert.Equal(1f, m_Flow.FadeLevel);
            Assert.InRange(elapsed, ScreensaverFlow.EnterFadeSeconds - Frame, ScreensaverFlow.EnterFadeSeconds + Frame);
        }

        [Fact]
        public void FirstShot_WaitsUntilTheCameraHasSettled()
        {
            m_Host.IsSettled = false;
            m_Flow.Start(Transition);

            Advance(2f);
            Assert.Equal(ScreensaverPhase.WaitingForCamera, m_Flow.Phase);
            Assert.DoesNotContain("TryStartNextShot", m_Host.Calls);

            m_Host.IsSettled = true;
            m_Flow.Update(Frame, hasUserInput: false);
            Assert.Equal(ScreensaverPhase.ShowingShot, m_Flow.Phase);
            Assert.True(m_Flow.IsShotActive);
        }

        [Fact]
        public void Shot_FadesInRunsAndFadesOutIntoTheNextShot()
        {
            const float Margin = 0.1f;
            StartFirstShot();
            Assert.Equal(0f, m_Flow.ShotElapsedSeconds);
            Assert.Equal(1f, m_Flow.FadeLevel);

            Advance(m_Host.ShotDurationSeconds - ShotFade - Margin);
            Assert.Equal(0f, m_Flow.FadeLevel);
            Assert.Single(m_Host.Calls, "TryStartNextShot");

            Advance(ShotFade + (2f * Margin));
            Assert.Equal(2, m_Host.Calls.FindAll(call => call == "TryStartNextShot").Count);
            Assert.InRange(m_Flow.ShotElapsedSeconds, 0f, (2f * Margin) + Frame);
        }

        [Fact]
        public void Transition_FadesInOverHalfItsDuration()
        {
            const float LongTransition = 3f;
            StartFirstShot(LongTransition);
            Assert.Equal(1f, m_Flow.FadeLevel);

            Advance(LongTransition / 4f);
            Assert.InRange(m_Flow.FadeLevel, 0.45f, 0.55f);

            Advance(LongTransition / 4f);
            Assert.Equal(0f, m_Flow.FadeLevel);
        }

        [Fact]
        public void ZeroTransition_CutsToTheNextShotWithoutABlackFrame()
        {
            StartFirstShot(0f);
            m_Flow.Update(Frame, hasUserInput: false);
            Assert.Equal(0f, m_Flow.FadeLevel);

            for (float time = 0f; time < m_Host.ShotDurationSeconds + 1f; time += Frame)
            {
                m_Flow.Update(Frame, hasUserInput: false);
                Assert.Equal(0f, m_Flow.FadeLevel);
                Assert.True(m_Flow.IsShotActive);
            }

            Assert.Equal(2, m_Host.Calls.FindAll(call => call == "TryStartNextShot").Count);
        }

        [Fact]
        public void TransitionLongerThanTheShot_FadesHalfTheShotEachWay()
        {
            m_Host.ShotDurationSeconds = 2f;
            StartFirstShot(10f);

            // The image clears towards the middle of the shot, and the next shot starts on time.
            Advance(1f - Frame);
            Assert.InRange(m_Flow.FadeLevel, 0f, 0.05f);
            Assert.Single(m_Host.Calls, "TryStartNextShot");

            Advance(1f + (2f * Frame));
            Assert.Equal(2, m_Host.Calls.FindAll(call => call == "TryStartNextShot").Count);
        }

        [Fact]
        public void ShotElapsedTime_FollowsTheFrameTime()
        {
            StartFirstShot();

            Advance(1f);

            Assert.InRange(m_Flow.ShotElapsedSeconds, 1f - Frame, 1f + Frame);
        }

        [Fact]
        public void InputDuringTheGracePeriod_IsIgnored()
        {
            m_Flow.Start(Transition);

            m_Flow.Update(ScreensaverFlow.InputGracePeriodSeconds / 2f, hasUserInput: true);

            Assert.NotEqual(ScreensaverPhase.Leaving, m_Flow.Phase);
        }

        [Fact]
        public void InputAfterTheGracePeriod_ReturnsToTheGameInOrder()
        {
            StartFirstShot();
            Advance(ScreensaverFlow.InputGracePeriodSeconds);
            m_Host.Calls.Clear();

            m_Flow.Update(Frame, hasUserInput: true);
            Assert.Equal(ScreensaverPhase.Leaving, m_Flow.Phase);
            Assert.True(m_Flow.IsShotActive);

            Advance(ScreensaverFlow.ExitFadeSeconds + 0.1f);
            Assert.Equal(new[] { "ReleaseCamera", "RestoreInterface" }, m_Host.Calls);
            Assert.Equal(ScreensaverPhase.Returning, m_Flow.Phase);
            Assert.False(m_Flow.IsShotActive);

            Advance(ScreensaverFlow.ExitFadeSeconds + 0.1f);
            Assert.Equal(new[] { "ReleaseCamera", "RestoreInterface", "RestoreWorldOverlay" }, m_Host.Calls);
            Assert.Equal(ScreensaverPhase.Idle, m_Flow.Phase);
            Assert.Equal(0f, m_Flow.FadeLevel);
        }

        [Fact]
        public void WorldOverlay_ComesBackOnlyOnceTheGameHasFadedIn()
        {
            StartFirstShot();
            Advance(ScreensaverFlow.InputGracePeriodSeconds);
            m_Flow.Update(Frame, hasUserInput: true);
            Advance(ScreensaverFlow.ExitFadeSeconds + 0.1f);

            m_Flow.Update(ScreensaverFlow.ExitFadeSeconds / 2f, hasUserInput: false);

            Assert.True(m_Flow.FadeLevel > 0f);
            Assert.DoesNotContain("RestoreWorldOverlay", m_Host.Calls);
        }

        [Fact]
        public void ReturningCamera_IsAwaitedBeforeTheInterfaceComesBack()
        {
            StartFirstShot();
            Advance(ScreensaverFlow.InputGracePeriodSeconds);
            m_Host.IsSettled = false;

            m_Flow.Update(Frame, hasUserInput: true);
            Advance(1f);

            Assert.Equal(ScreensaverPhase.WaitingForReturn, m_Flow.Phase);
            Assert.DoesNotContain("RestoreInterface", m_Host.Calls);

            m_Host.IsSettled = true;
            m_Flow.Update(Frame, hasUserInput: false);
            Assert.Contains("RestoreInterface", m_Host.Calls);
        }

        [Fact]
        public void InputBeforeTheCameraIsTaken_RestoresOnlyTheInterface()
        {
            m_Flow.Start(Transition);

            // One long frame: the grace period is over before the fade to black has finished.
            m_Flow.Update(ScreensaverFlow.InputGracePeriodSeconds, hasUserInput: true);
            Advance(1f);

            Assert.Equal(new[] { "HideInterface", "RestoreInterface", "RestoreWorldOverlay" }, m_Host.Calls);
            Assert.Equal(ScreensaverPhase.Idle, m_Flow.Phase);
        }

        [Fact]
        public void NoShotToShow_EndsTheScreensaver()
        {
            m_Host.CanStartShot = false;
            m_Flow.Start(Transition);

            Advance(2f);

            Assert.Equal(
                new[] { "HideInterface", "TakeOverCamera", "TryStartNextShot", "ReleaseCamera", "RestoreInterface", "RestoreWorldOverlay" },
                m_Host.Calls);
            Assert.Equal(ScreensaverPhase.Idle, m_Flow.Phase);
        }

        [Fact]
        public void EndShotEarly_StopsTheCameraAndMovesOnAfterTheFade()
        {
            StartFirstShot();
            Advance(2f);

            m_Flow.EndShotEarly();
            Assert.False(m_Flow.IsShotActive);

            Advance(ShotFade + 0.1f);
            Assert.Equal(2, m_Host.Calls.FindAll(call => call == "TryStartNextShot").Count);
            Assert.True(m_Flow.IsShotActive);
        }

        [Fact]
        public void Reset_ReturnsToIdleWithoutCallingTheHost()
        {
            StartFirstShot();
            m_Host.Calls.Clear();

            m_Flow.Reset();

            Assert.Equal(ScreensaverPhase.Idle, m_Flow.Phase);
            Assert.Equal(0f, m_Flow.FadeLevel);
            Assert.False(m_Flow.IsShotActive);
            Assert.Empty(m_Host.Calls);
        }

        [Fact]
        public void Update_DoesNothingWhileIdle()
        {
            m_Flow.Update(10f, hasUserInput: true);

            Assert.Equal(ScreensaverPhase.Idle, m_Flow.Phase);
            Assert.Empty(m_Host.Calls);
        }

        private void StartFirstShot(float transitionSeconds = Transition)
        {
            m_Flow.Start(transitionSeconds);
            while (m_Flow.Phase != ScreensaverPhase.ShowingShot)
            {
                m_Flow.Update(Frame, hasUserInput: false);
            }
        }

        private void Advance(float seconds)
        {
            for (float time = 0f; time < seconds; time += Frame)
            {
                m_Flow.Update(Frame, hasUserInput: false);
            }
        }
    }
}
