using System;
using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Creates follow shots: the camera travels with a randomly chosen moving subject, filmed from behind, from the
    /// side or from ahead.
    /// </summary>
    /// <remarks>
    /// <para>
    /// One factory serves one shot type; what it follows comes from its subject source (e.g. vehicles or citizens) and
    /// how closely from its <see cref="FollowProfile"/>.
    /// </para>
    /// <para>
    /// While the game is paused the shot type is skipped unless <see cref="ShotRequest.CanFollowWhilePaused"/> is set;
    /// the camera then circles slowly around the standing subject. Its whole arc is known in advance, so a subject
    /// hidden behind buildings is noticed before the shot starts: other starting points on the circle are tried, then
    /// other subjects. If none stays in sight, the first subject drawn is circled anyway rather than showing no follow
    /// shot at all.
    /// </para>
    /// <para>
    /// Subjects underground, and while the game runs subjects standing still, are drawn again. Redrawing among all
    /// subjects keeps every fitting subject equally likely.
    /// </para>
    /// </remarks>
    public sealed class FollowShotFactory : IShotFactory
    {
        /// <summary>
        /// How many subjects are drawn for one shot at most before giving up, e.g. in a city whose traffic is mostly
        /// underground.
        /// </summary>
        public const int MaxPickAttempts = 16;

        /// <summary>
        /// How many starting points on the circle around a standing subject are tried, evenly spread, before the next
        /// subject is drawn. A building hides a subject from one side; the other sides are often clear.
        /// </summary>
        public const int CirclingStartAttempts = 4;

        /// <summary>The share of follow shots that film the subject from behind, looking the way it travels.</summary>
        public const float BehindShare = 0.4f;

        /// <summary>The share of follow shots that film the subject from ahead, looking back at it.</summary>
        public const float AheadShare = 0.25f;

        /// <summary>The camera's view direction relative to the subject when filming from behind.</summary>
        public const float BehindHeadingOffsetDegrees = 0f;

        /// <summary>The camera's view direction relative to the subject when filming from the side, to either side.</summary>
        public const float BesideHeadingOffsetDegrees = 90f;

        /// <summary>The camera's view direction relative to the subject when filming from ahead.</summary>
        public const float AheadHeadingOffsetDegrees = 180f;

        /// <summary>
        /// The factor on the user's weight of a follow shot type while the game is paused (see
        /// <see cref="GetWeightFactor"/>): half as likely as set in the panel.
        /// </summary>
        public const float PausedWeightFactor = 0.5f;

        /// <summary>A full turn of the compass in degrees.</summary>
        private const float FullTurnDegrees = 360f;

        /// <summary>
        /// The range of pitches without the miniature mode: flatter than the oblique views of the miniature mode, so
        /// the street ahead and the skyline are in view, but steep enough to look over parked cars and street trees.
        /// </summary>
        public static readonly FloatRange FreePitchDegrees = new FloatRange(15f, 45f);

        /// <summary>
        /// The range of turning speeds of the circle around a subject while the game is paused, in degrees per second,
        /// in either direction: slow, so the frozen scene can be taken in.
        /// </summary>
        public static readonly FloatRange PausedCirclingDegreesPerSecond = new FloatRange(2f, 4f);

        private readonly IFollowSubjectSource m_Subjects;
        private readonly FollowProfile m_Profile;
        private readonly ISimulationState m_Simulation;
        private readonly PathClearance m_Clearance;
        private readonly IGroundHeightProbe m_Ground;
        private readonly CirclingSightCheck m_SightCheck;
        private readonly IRandomSource m_Random;

        /// <summary>
        /// Creates the factory.
        /// </summary>
        /// <param name="type">The shot type this factory creates.</param>
        /// <param name="subjects">The subjects the camera follows.</param>
        /// <param name="profile">How closely the subjects are framed and which are worth following.</param>
        /// <param name="simulation">Tells whether the city moves at all.</param>
        /// <param name="clearance">Keeps the camera above the ground and the buildings.</param>
        /// <param name="ground">Tells whether a subject is underground.</param>
        /// <param name="sightLines">Tells whether buildings hide a standing subject from the circling camera.</param>
        /// <param name="random">The random source for subject and perspective.</param>
        public FollowShotFactory(
            ShotType type,
            IFollowSubjectSource subjects,
            FollowProfile profile,
            ISimulationState simulation,
            PathClearance clearance,
            IGroundHeightProbe ground,
            ISightLineProbe sightLines,
            IRandomSource random)
        {
            Type = type;
            m_Subjects = subjects ?? throw new ArgumentNullException(nameof(subjects));
            m_Profile = profile ?? throw new ArgumentNullException(nameof(profile));
            m_Simulation = simulation ?? throw new ArgumentNullException(nameof(simulation));
            m_Clearance = clearance ?? throw new ArgumentNullException(nameof(clearance));
            m_Ground = ground ?? throw new ArgumentNullException(nameof(ground));
            m_SightCheck = new CirclingSightCheck(
                sightLines ?? throw new ArgumentNullException(nameof(sightLines)), clearance);
            m_Random = random ?? throw new ArgumentNullException(nameof(random));
        }

        /// <inheritdoc />
        public ShotType Type { get; }

        /// <inheritdoc />
        public bool IsAvailable(in ShotRequest request) => CanFollowNow(request) && m_Subjects.HasSubjects();

        /// <inheritdoc />
        /// <remarks>
        /// While the game is paused a follow shot circles its subject much like an orbit, so the follow types count
        /// less and leave room for shots that travel through the city.
        /// </remarks>
        public float GetWeightFactor(in ShotRequest request) =>
            m_Simulation.IsPaused ? PausedWeightFactor : WeightedSelection.NeutralWeightFactor;

        /// <inheritdoc />
        public bool TryCreate(in ShotRequest request, out IShot? shot)
        {
            shot = null;
            if (!request.IsValid || !CanFollowNow(request))
            {
                return false;
            }

            return m_Simulation.IsPaused ? TryCreateCircling(request, out shot) : TryCreateTrailing(request, out shot);
        }

        private bool CanFollowNow(in ShotRequest request) => !m_Simulation.IsPaused || request.CanFollowWhilePaused;

        private bool TryCreateTrailing(in ShotRequest request, out IShot? shot)
        {
            shot = null;
            for (int attempt = 0; attempt < MaxPickAttempts; attempt++)
            {
                if (!m_Subjects.TryPickSubject(m_Random, out IFollowSubject? subject) || subject == null)
                {
                    break;
                }

                if (!IsWorthFollowing(subject, isPaused: false, out SubjectState state))
                {
                    continue;
                }

                float pitch = DrawPitch(request);
                var heading = new TrailingHeading(DrawHeadingOffset(), m_Profile.HeadingSmoothingSeconds);
                float distance = DrawViewDistance(request, state);
                shot = new FollowShot(subject, heading, m_Clearance, m_Ground, distance, pitch, request.DurationSeconds);
                return true;
            }

            return false;
        }

        private bool TryCreateCircling(in ShotRequest request, out IShot? shot)
        {
            // Circling the first subject drawn is the fallback when no subject stays in sight.
            shot = null;
            for (int attempt = 0; attempt < MaxPickAttempts; attempt++)
            {
                if (!m_Subjects.TryPickSubject(m_Random, out IFollowSubject? subject) || subject == null)
                {
                    break;
                }

                if (!IsWorthFollowing(subject, isPaused: true, out SubjectState state))
                {
                    continue;
                }

                float pitch = DrawPitch(request);
                CirclingHeading circling = DrawCircling();
                float distance = DrawViewDistance(request, state);
                var framing = new FollowFraming(distance, pitch);
                if (TryFindStartInSight(state.Center, framing, circling, request.DurationSeconds, out CirclingHeading inSight))
                {
                    shot = new FollowShot(subject, inSight, m_Clearance, m_Ground, distance, pitch, request.DurationSeconds);
                    return true;
                }

                shot ??= new FollowShot(subject, circling, m_Clearance, m_Ground, distance, pitch, request.DurationSeconds);
            }

            return shot != null;
        }

        /// <summary>
        /// While the game is paused nothing moves, so a subject standing still is as good as any other.
        /// </summary>
        private bool IsWorthFollowing(IFollowSubject subject, bool isPaused, out SubjectState state) =>
            subject.TryGetState(out state)
            && (isPaused || state.SpeedMetersPerSecond >= m_Profile.MinStartSpeedMetersPerSecond)
            && !UndergroundCheck.IsUnderground(m_Ground, state.BasePosition);

        /// <summary>
        /// Tries the drawn starting point on the circle first, then the others, evenly spread, keeping the direction
        /// and speed of the circle.
        /// </summary>
        private bool TryFindStartInSight(
            Vector3 subjectCenter,
            FollowFraming framing,
            CirclingHeading drawn,
            float durationSeconds,
            out CirclingHeading inSight)
        {
            float sweep = drawn.SpeedDegreesPerSecond * durationSeconds;
            for (int i = 0; i < CirclingStartAttempts; i++)
            {
                float start = drawn.StartHeadingDegrees + (FullTurnDegrees * i / CirclingStartAttempts);
                if (m_SightCheck.IsInSight(subjectCenter, framing, start, sweep))
                {
                    inSight = i == 0 ? drawn : new CirclingHeading(start, drawn.SpeedDegreesPerSecond);
                    return true;
                }
            }

            inSight = drawn;
            return false;
        }

        private float DrawPitch(in ShotRequest request) =>
            m_Random.NextInRange(request.IsMiniatureModeActive ? ShotPerspective.PitchDegrees : FreePitchDegrees);

        private float DrawViewDistance(in ShotRequest request, in SubjectState state)
        {
            float viewHeight = m_Profile.ViewHeightMeters.Clamp(
                state.SizeMeters * m_Random.NextInRange(m_Profile.ViewHeightPerSubjectSize));
            return CameraGeometry.DistanceForViewHeight(viewHeight, request.VerticalFieldOfViewDegrees);
        }

        private CirclingHeading DrawCircling()
        {
            float startHeading = m_Random.NextFraction() * FullTurnDegrees;
            float speed = m_Random.NextSign() * m_Random.NextInRange(PausedCirclingDegreesPerSecond);
            return new CirclingHeading(startHeading, speed);
        }

        private float DrawHeadingOffset()
        {
            float draw = m_Random.NextFraction();
            return draw < BehindShare ? BehindHeadingOffsetDegrees
                : draw < BehindShare + AheadShare ? AheadHeadingOffsetDegrees
                : m_Random.NextSign() * BesideHeadingOffsetDegrees;
        }
    }
}
