using System;

namespace CinematicScreensaver.Core.Screensaver
{
    /// <summary>
    /// The screensaver's state machine: it fades through black at the start, between shots and at the exit, and calls
    /// the game side (<see cref="IScreensaverHost"/>) at the right moments.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Every switch of the camera happens behind a black screen, so the player never sees the camera jump or the game
    /// blend between cameras. Any user input after a short grace period ends the screensaver from whatever step it is
    /// in.
    /// </para>
    /// <para>
    /// The flow only keeps time and order. Moving the camera along the current shot is left to the caller, which
    /// reads <see cref="IsShotActive"/> and <see cref="ShotElapsedSeconds"/> every frame.
    /// </para>
    /// </remarks>
    public sealed class ScreensaverFlow
    {
        /// <summary>The time to fade from the game's image to black at the start.</summary>
        public const float EnterFadeSeconds = 0.5f;

        /// <summary>The time to fade to black, and back, when the user ends the screensaver: short to feel responsive.</summary>
        public const float ExitFadeSeconds = 0.25f;

        /// <summary>
        /// The time after the start during which input is ignored, so the click on the start button and the hand
        /// leaving the mouse do not end the screensaver right away.
        /// </summary>
        public const float InputGracePeriodSeconds = 1f;

        /// <summary>The fade level of a black screen.</summary>
        private const float Black = 1f;

        /// <summary>The fade level of the unchanged image.</summary>
        private const float Clear = 0f;

        private readonly IScreensaverHost m_Host;
        private float m_FadeLevel;
        private float m_SecondsSinceStart;
        private float m_ShotDurationSeconds;
        private float m_ShotFadeSeconds;
        private bool m_HasCamera;
        private bool m_IsShotEndedEarly;

        /// <summary>
        /// Creates the flow in its idle state.
        /// </summary>
        /// <param name="host">The game side that carries out the steps.</param>
        public ScreensaverFlow(IScreensaverHost host)
        {
            m_Host = host ?? throw new ArgumentNullException(nameof(host));
        }

        /// <summary>Gets the current step.</summary>
        public ScreensaverPhase Phase { get; private set; }

        /// <summary>Gets whether the screensaver is running, from the start until the game's camera has faded back in.</summary>
        public bool IsRunning => Phase != ScreensaverPhase.Idle;

        /// <summary>Gets how dark the image is: 0 is the unchanged image, 1 is black.</summary>
        public float FadeLevel => m_FadeLevel;

        /// <summary>Gets whether a shot is in progress and the camera should follow it.</summary>
        public bool IsShotActive { get; private set; }

        /// <summary>Gets the time since the current shot started.</summary>
        public float ShotElapsedSeconds { get; private set; }

        /// <summary>
        /// Starts the screensaver: hides the interface and begins to fade to black.
        /// </summary>
        /// <param name="transitionSeconds">
        /// The time from the last unfaded frame of one shot to the first unfaded frame of the next: half of it fades to
        /// black, half fades the next shot in. Zero cuts straight to the next shot.
        /// </param>
        /// <returns><c>false</c> if the screensaver is already running.</returns>
        public bool Start(float transitionSeconds)
        {
            if (IsRunning)
            {
                return false;
            }

            Reset();
            m_ShotFadeSeconds = transitionSeconds > 0f ? transitionSeconds / 2f : 0f;
            m_Host.HideInterface();
            Phase = ScreensaverPhase.Entering;
            return true;
        }

        /// <summary>
        /// Advances the screensaver by one frame.
        /// </summary>
        /// <param name="deltaSeconds">The real time since the last frame.</param>
        /// <param name="hasUserInput">Whether the user has pressed a key or button or moved the mouse in this frame.</param>
        public void Update(float deltaSeconds, bool hasUserInput)
        {
            if (!IsRunning)
            {
                return;
            }

            float delta = deltaSeconds > 0f ? deltaSeconds : 0f;
            m_SecondsSinceStart += delta;
            if (IsShotActive)
            {
                ShotElapsedSeconds += delta;
            }

            if (hasUserInput && m_SecondsSinceStart >= InputGracePeriodSeconds && IsBeforeLeaving())
            {
                Phase = ScreensaverPhase.Leaving;
            }

            switch (Phase)
            {
                case ScreensaverPhase.Entering:
                    if (FadeTowards(Black, EnterFadeSeconds, delta))
                    {
                        m_Host.TakeOverCamera();
                        m_HasCamera = true;
                        Phase = ScreensaverPhase.WaitingForCamera;
                    }

                    break;

                case ScreensaverPhase.WaitingForCamera:
                    if (m_Host.IsCameraSettled())
                    {
                        StartNextShot();
                    }

                    break;

                case ScreensaverPhase.ShowingShot:
                    UpdateShot(delta);
                    break;

                case ScreensaverPhase.Leaving:
                    if (FadeTowards(Black, ExitFadeSeconds, delta))
                    {
                        ReturnCamera();
                    }

                    break;

                case ScreensaverPhase.WaitingForReturn:
                    if (m_Host.IsCameraSettled())
                    {
                        BeginReturning();
                    }

                    break;

                case ScreensaverPhase.Returning:
                    if (FadeTowards(Clear, ExitFadeSeconds, delta))
                    {
                        m_Host.RestoreWorldOverlay();
                        Phase = ScreensaverPhase.Idle;
                    }

                    break;
            }
        }

        /// <summary>
        /// Ends the current shot ahead of time, e.g. because its subject has disappeared. The camera stops where it is
        /// and the next shot follows after the fade to black.
        /// </summary>
        public void EndShotEarly()
        {
            if (Phase == ScreensaverPhase.ShowingShot)
            {
                m_IsShotEndedEarly = true;
                IsShotActive = false;
            }
        }

        /// <summary>
        /// Returns to the idle state at once, without calling the host. Used after the caller has restored the game
        /// itself, e.g. when a save is loaded while the screensaver runs.
        /// </summary>
        public void Reset()
        {
            Phase = ScreensaverPhase.Idle;
            m_FadeLevel = Clear;
            m_SecondsSinceStart = 0f;
            m_ShotDurationSeconds = 0f;
            m_ShotFadeSeconds = 0f;
            m_HasCamera = false;
            m_IsShotEndedEarly = false;
            IsShotActive = false;
            ShotElapsedSeconds = 0f;
        }

        private bool IsBeforeLeaving() =>
            Phase == ScreensaverPhase.Entering
            || Phase == ScreensaverPhase.WaitingForCamera
            || Phase == ScreensaverPhase.ShowingShot;

        private void UpdateShot(float delta)
        {
            // Both fades are part of the shot, so the next shot starts on time. A shot shorter than the transition
            // fades for half its length each way instead.
            float fadeSeconds = Math.Min(m_ShotFadeSeconds, m_ShotDurationSeconds / 2f);
            bool isEnding = m_IsShotEndedEarly || ShotElapsedSeconds >= m_ShotDurationSeconds - fadeSeconds;
            if (isEnding && fadeSeconds <= 0f)
            {
                // A hard cut: the next shot replaces this one in the same frame, without a black frame in between.
                StartNextShot();
                return;
            }

            if (FadeTowards(isEnding ? Black : Clear, fadeSeconds, delta) && isEnding)
            {
                StartNextShot();
            }
        }

        private void StartNextShot()
        {
            IsShotActive = false;
            m_IsShotEndedEarly = false;
            ShotElapsedSeconds = 0f;

            if (!m_Host.TryStartNextShot(out float durationSeconds))
            {
                // Nothing left to show: leave as if the user had ended the screensaver. The screen is already black.
                Phase = ScreensaverPhase.Leaving;
                return;
            }

            m_ShotDurationSeconds = durationSeconds;
            IsShotActive = true;
            Phase = ScreensaverPhase.ShowingShot;
        }

        private void ReturnCamera()
        {
            IsShotActive = false;
            if (m_HasCamera)
            {
                m_HasCamera = false;
                m_Host.ReleaseCamera();
                Phase = ScreensaverPhase.WaitingForReturn;
            }
            else
            {
                BeginReturning();
            }
        }

        private void BeginReturning()
        {
            m_Host.RestoreInterface();
            Phase = ScreensaverPhase.Returning;
        }

        /// <summary>
        /// Moves the fade level towards a target at the speed of a full fade over the given time; a time of zero
        /// reaches the target at once.
        /// </summary>
        /// <returns><c>true</c> once the target is reached.</returns>
        private bool FadeTowards(float target, float fullFadeSeconds, float delta)
        {
            float step = fullFadeSeconds > 0f ? delta / fullFadeSeconds : float.PositiveInfinity;
            m_FadeLevel = m_FadeLevel < target
                ? Math.Min(target, m_FadeLevel + step)
                : Math.Max(target, m_FadeLevel - step);
            return m_FadeLevel == target;
        }
    }
}
