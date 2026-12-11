using System;
using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// A camera that stays at a fixed distance from a subject, e.g. a car or a citizen, and is always aimed at it. Which
    /// way it looks is decided by an <see cref="IFollowHeading"/>: turning with the subject, or circling around it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The camera's path is not known in advance, so its clearance above the city is checked while it moves: a little
    /// ahead along its current movement, a few times per second. The camera rises quickly when something tall comes up
    /// and sinks back slowly afterwards; a raised camera looks down more steeply, so the subject stays in the center of
    /// the image.
    /// </para>
    /// <para>
    /// Unlike the planned shots, a follow shot keeps state between frames: <see cref="TryEvaluate"/> must be called
    /// with increasing times, once per frame.
    /// </para>
    /// </remarks>
    public sealed class FollowShot : IShot
    {
        /// <summary>How sluggishly the estimate of the camera's velocity follows its movement, in seconds.</summary>
        public const float VelocitySmoothingSeconds = 0.5f;

        /// <summary>How often the clearance above the city is checked, in seconds.</summary>
        public const float ClearanceCheckIntervalSeconds = 0.5f;

        /// <summary>
        /// How far ahead the clearance is checked, in seconds of the camera's current movement. Gives the camera time
        /// to rise before it reaches a tall building.
        /// </summary>
        public const float ClearanceLookaheadSeconds = 2f;

        /// <summary>How quickly the camera rises above something tall, in seconds.</summary>
        public const float LiftRiseSeconds = 0.5f;

        /// <summary>How slowly the camera sinks back once the way is clear, in seconds.</summary>
        public const float LiftFallSeconds = 3f;

        private readonly IFollowSubject m_Subject;
        private readonly PathClearance m_Clearance;
        private readonly IGroundHeightProbe m_Ground;
        private readonly FollowFraming m_Framing;
        private bool m_HasStarted;
        private float m_LastElapsedSeconds;
        private float m_ViewHeadingDegrees;
        private Vector3 m_LastCameraPosition;
        private Vector3 m_CameraVelocity;
        private float m_TargetLiftMeters;
        private float m_LiftMeters;
        private float m_NextClearanceCheckSeconds;
        private CameraPose m_LastPose;

        /// <summary>
        /// Creates a follow shot.
        /// </summary>
        /// <param name="subject">The subject to follow.</param>
        /// <param name="heading">Decides which way the camera looks; belongs to this shot alone.</param>
        /// <param name="clearance">Keeps the camera above the ground and the buildings.</param>
        /// <param name="ground">Tells when the subject has gone underground.</param>
        /// <param name="viewDistanceMeters">The camera's distance from the subject before any raising.</param>
        /// <param name="pitchDegrees">How far the camera looks down before any raising.</param>
        /// <param name="durationSeconds">How long the shot lasts.</param>
        public FollowShot(
            IFollowSubject subject,
            IFollowHeading heading,
            PathClearance clearance,
            IGroundHeightProbe ground,
            float viewDistanceMeters,
            float pitchDegrees,
            float durationSeconds)
        {
            m_Subject = subject ?? throw new ArgumentNullException(nameof(subject));
            Heading = heading ?? throw new ArgumentNullException(nameof(heading));
            m_Clearance = clearance ?? throw new ArgumentNullException(nameof(clearance));
            m_Ground = ground ?? throw new ArgumentNullException(nameof(ground));
            DurationSeconds = durationSeconds;
            m_Framing = new FollowFraming(viewDistanceMeters, pitchDegrees);
        }

        /// <summary>Gets what decides which way the camera looks.</summary>
        public IFollowHeading Heading { get; }

        /// <inheritdoc />
        public float DurationSeconds { get; }

        /// <summary>Gets how far the camera is currently raised above its planned height, in meters.</summary>
        public float LiftMeters => m_LiftMeters;

        /// <inheritdoc />
        public bool TryEvaluate(float elapsedSeconds, out CameraPose pose)
        {
            if (!m_Subject.TryGetState(out SubjectState state) || UndergroundCheck.IsUnderground(m_Ground, state.BasePosition))
            {
                // The camera stays where it was while the screensaver fades to the next shot.
                pose = m_LastPose;
                return false;
            }

            if (m_HasStarted)
            {
                Follow(state, elapsedSeconds);
            }
            else
            {
                Begin(state, elapsedSeconds);
            }

            m_LastPose = ComposePose(state.Center);
            pose = m_LastPose;
            return true;
        }

        /// <summary>The first frame starts right at its view direction and with the clearance it needs there.</summary>
        private void Begin(in SubjectState state, float elapsedSeconds)
        {
            m_HasStarted = true;
            m_LastElapsedSeconds = elapsedSeconds;
            m_ViewHeadingDegrees = Heading.Begin(state.HeadingDegrees);
            m_LastCameraPosition = UnraisedCameraPosition(state.Center);
            m_CameraVelocity = Vector3.Zero;
            m_TargetLiftMeters = LiftAhead(m_LastCameraPosition);
            m_LiftMeters = m_TargetLiftMeters;
            m_NextClearanceCheckSeconds = elapsedSeconds + ClearanceCheckIntervalSeconds;
        }

        private void Follow(in SubjectState state, float elapsedSeconds)
        {
            float delta = elapsedSeconds - m_LastElapsedSeconds;
            if (delta <= 0f)
            {
                // A second call in the same frame: only the subject's position is taken over.
                return;
            }

            m_LastElapsedSeconds = elapsedSeconds;
            m_ViewHeadingDegrees = Heading.Advance(state.HeadingDegrees, delta);

            // The camera's own movement, in real time: it covers the subject's travel at any simulation speed as well
            // as the camera swinging or circling around the subject.
            Vector3 camera = UnraisedCameraPosition(state.Center);
            Vector3 measuredVelocity = (camera - m_LastCameraPosition) / delta;
            m_LastCameraPosition = camera;
            m_CameraVelocity = ExponentialSmoothing.Approach(
                m_CameraVelocity, measuredVelocity, VelocitySmoothingSeconds, delta);

            if (elapsedSeconds >= m_NextClearanceCheckSeconds)
            {
                m_TargetLiftMeters = LiftAhead(camera);
                m_NextClearanceCheckSeconds = elapsedSeconds + ClearanceCheckIntervalSeconds;
            }

            float smoothing = m_TargetLiftMeters > m_LiftMeters ? LiftRiseSeconds : LiftFallSeconds;
            m_LiftMeters = ExponentialSmoothing.Approach(m_LiftMeters, m_TargetLiftMeters, smoothing, delta);
        }

        private float LiftAhead(Vector3 unraisedCamera) =>
            m_Clearance.LiftForSegment(unraisedCamera, unraisedCamera + (m_CameraVelocity * ClearanceLookaheadSeconds));

        private Vector3 UnraisedCameraPosition(Vector3 center) => m_Framing.CameraPosition(center, m_ViewHeadingDegrees);

        private CameraPose ComposePose(Vector3 center)
        {
            Vector3 position = UnraisedCameraPosition(center) + new Vector3(0f, m_LiftMeters, 0f);
            float pitch = CameraGeometry.PitchTowards(
                m_Framing.HeightAboveMeters + m_LiftMeters, m_Framing.HorizontalDistanceMeters);
            return new CameraPose(position, pitch, m_ViewHeadingDegrees);
        }
    }
}
