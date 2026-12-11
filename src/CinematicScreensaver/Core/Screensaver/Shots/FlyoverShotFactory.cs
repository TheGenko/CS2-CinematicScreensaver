using System;
using System.Numerics;
using CinematicScreensaver.Core.Units;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Creates flyovers: the camera glides past a randomly chosen building, or sometimes travels forward towards it or
    /// backward away from it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Sideways movement shows the most change at a slow speed, especially through a long lens, which hardly shows
    /// movement towards the subject. The speed is drawn from the user's range (<see cref="ShotRequest.Speed"/>).
    /// </para>
    /// <para>
    /// With the miniature mode the camera always looks down at an oblique angle, keeping the horizon out of the image
    /// as in a photo of a model. Without it the view may be flat, up to a panorama. Flat views bring the camera close
    /// to the rooftops, so several perspectives are drawn and the one that needs the least lift is shown.
    /// </para>
    /// </remarks>
    public sealed class FlyoverShotFactory : IShotFactory
    {
        /// <summary>The share of flyovers that travel forward towards their subject.</summary>
        public const float ForwardTravelShare = 0.2f;

        /// <summary>The share of flyovers that travel backward away from their subject.</summary>
        public const float BackwardTravelShare = 0.2f;

        /// <summary>
        /// How many perspectives are drawn for one flyover at most. The first that needs no raising is taken, otherwise
        /// the one that needs the least.
        /// </summary>
        public const int PlanAttempts = 4;

        /// <summary>A full turn of the compass in degrees.</summary>
        private const float FullTurnDegrees = 360f;

        /// <summary>Half a turn of the compass in degrees: the opposite direction.</summary>
        private const float HalfTurnDegrees = 180f;

        /// <summary>A sideways glide shows the subject in the center of the image halfway through.</summary>
        private const float SidewaysSubjectProgress = 0.5f;

        /// <summary>
        /// A forward flight arrives at the subject's framing at the end, so the subject never passes below the camera.
        /// </summary>
        private const float ForwardSubjectProgress = 1f;

        /// <summary>A backward flight starts at the subject's framing and pulls away from it.</summary>
        private const float BackwardSubjectProgress = 0f;

        /// <summary>
        /// The range of heights the image covers at the subject, in meters: from a few blocks to a whole quarter.
        /// </summary>
        public static readonly FloatRange ViewHeightMeters = new FloatRange(120f, 400f);

        /// <summary>
        /// The range of angles between the view direction and the direction of a sideways glide, to either side.
        /// </summary>
        public static readonly FloatRange SidewaysTravelAngleDegrees = new FloatRange(60f, 120f);

        /// <summary>
        /// The range of angles between the view direction and the direction of a forward flight, to either side; a
        /// backward flight deviates as much from the opposite direction. A small angle lets the city drift slowly across
        /// the image.
        /// </summary>
        public static readonly FloatRange DepthTravelAngleDegrees = new FloatRange(0f, 20f);

        /// <summary>
        /// The range of pitches of a sideways glide without the miniature mode: from a flat panorama with the horizon
        /// in the upper part of the image up to the oblique views of the miniature mode.
        /// </summary>
        public static readonly FloatRange PanoramaPitchDegrees = new FloatRange(8f, 50f);

        /// <summary>
        /// The range of pitches of a forward or backward flight without the miniature mode. Flat, so the subject stays
        /// in the image while the camera approaches it or pulls away at a constant height.
        /// </summary>
        public static readonly FloatRange DepthTravelPitchDegrees = new FloatRange(8f, 25f);

        private readonly IShotTargetSource m_Targets;
        private readonly PathClearance m_Clearance;
        private readonly IRandomSource m_Random;

        /// <summary>
        /// Creates the factory.
        /// </summary>
        /// <param name="targets">The subjects the camera flies past.</param>
        /// <param name="clearance">Keeps the camera above the ground and the buildings.</param>
        /// <param name="random">The random source for subject and perspective.</param>
        public FlyoverShotFactory(IShotTargetSource targets, PathClearance clearance, IRandomSource random)
        {
            m_Targets = targets ?? throw new ArgumentNullException(nameof(targets));
            m_Clearance = clearance ?? throw new ArgumentNullException(nameof(clearance));
            m_Random = random ?? throw new ArgumentNullException(nameof(random));
        }

        /// <inheritdoc />
        public ShotType Type => ShotType.Flyover;

        /// <inheritdoc />
        public bool IsAvailable(in ShotRequest request) => m_Targets.HasTargets();

        /// <inheritdoc />
        public float GetWeightFactor(in ShotRequest request) => WeightedSelection.NeutralWeightFactor;

        /// <inheritdoc />
        public bool TryCreate(in ShotRequest request, out IShot? shot)
        {
            shot = null;
            if (!request.IsValid || !m_Targets.TryPickTarget(m_Random, out ShotTarget target))
            {
                return false;
            }

            // The subject stays the same for all attempts, so every building remains equally likely to be shown.
            FlightPath best = default;
            float bestLift = 0f;
            for (int attempt = 0; attempt < PlanAttempts; attempt++)
            {
                FlightPath path = DrawPath(target, request);
                float lift = m_Clearance.LiftForSegment(path.Start, path.End);
                if (attempt == 0 || lift < bestLift)
                {
                    best = path;
                    bestLift = lift;
                }

                if (lift <= 0f)
                {
                    break;
                }
            }

            shot = best.Raise(bestLift, target.AimPoint).ToShot(request.DurationSeconds);
            return true;
        }

        private FlightPath DrawPath(in ShotTarget target, in ShotRequest request)
        {
            TravelDirection direction = DrawDirection();
            bool isDepthTravel = direction != TravelDirection.Sideways;
            FloatRange pitchRange = request.IsMiniatureModeActive ? ShotPerspective.PitchDegrees
                : isDepthTravel ? DepthTravelPitchDegrees
                : PanoramaPitchDegrees;

            float pitch = m_Random.NextInRange(pitchRange);
            float heading = m_Random.NextFraction() * FullTurnDegrees;
            float viewHeight = m_Random.NextInRange(ViewHeightMeters);
            float travelAngle = m_Random.NextInRange(isDepthTravel ? DepthTravelAngleDegrees : SidewaysTravelAngleDegrees);
            float travelHeading = heading
                + (direction == TravelDirection.Backward ? HalfTurnDegrees : 0f)
                + (m_Random.NextSign() * travelAngle);
            float speed = m_Random.NextInRange(request.Speed) * SpeedConversion.MetersPerSecondPerKilometerPerHour;
            float subjectProgress = direction == TravelDirection.Forward ? ForwardSubjectProgress
                : direction == TravelDirection.Backward ? BackwardSubjectProgress
                : SidewaysSubjectProgress;

            // The subject is in the center of the image at the subject's point of the path.
            float distance = CameraGeometry.DistanceForViewHeight(viewHeight, request.VerticalFieldOfViewDegrees);
            Vector3 subjectView = target.AimPoint - (CameraGeometry.ViewDirection(pitch, heading) * distance);
            Vector3 travel = CameraGeometry.HorizontalDirection(travelHeading) * (speed * request.DurationSeconds);
            Vector3 start = subjectView - (travel * subjectProgress);
            return new FlightPath(start, start + travel, pitch, heading, subjectProgress);
        }

        private TravelDirection DrawDirection()
        {
            float draw = m_Random.NextFraction();
            return draw < ForwardTravelShare ? TravelDirection.Forward
                : draw < ForwardTravelShare + BackwardTravelShare ? TravelDirection.Backward
                : TravelDirection.Sideways;
        }

        /// <summary>How the camera moves relative to the direction it looks in.</summary>
        private enum TravelDirection
        {
            Sideways,
            Forward,
            Backward,
        }

        /// <summary>
        /// A planned flyover: a level, straight path with a fixed view direction.
        /// </summary>
        private readonly struct FlightPath
        {
            public FlightPath(Vector3 start, Vector3 end, float pitchDegrees, float headingDegrees, float subjectProgress)
            {
                Start = start;
                End = end;
                PitchDegrees = pitchDegrees;
                HeadingDegrees = headingDegrees;
                SubjectProgress = subjectProgress;
            }

            public Vector3 Start { get; }

            public Vector3 End { get; }

            public float PitchDegrees { get; }

            public float HeadingDegrees { get; }

            /// <summary>Gets the fraction of the path at which the subject is in the center of the image.</summary>
            public float SubjectProgress { get; }

            /// <summary>
            /// Raises the whole path, which keeps the movement level, and looks down more steeply so the subject is
            /// still in the center of the image at its point of the path.
            /// </summary>
            public FlightPath Raise(float liftMeters, Vector3 aimPoint)
            {
                if (liftMeters <= 0f)
                {
                    return this;
                }

                var lift = new Vector3(0f, liftMeters, 0f);
                Vector3 subjectView = Vector3.Lerp(Start, End, SubjectProgress) + lift;
                float horizontalDistance = new Vector2(aimPoint.X - subjectView.X, aimPoint.Z - subjectView.Z).Length();
                float pitch = CameraGeometry.PitchTowards(subjectView.Y - aimPoint.Y, horizontalDistance);
                return new FlightPath(Start + lift, End + lift, pitch, HeadingDegrees, SubjectProgress);
            }

            public FlyoverShot ToShot(float durationSeconds) =>
                new FlyoverShot(Start, End, PitchDegrees, HeadingDegrees, durationSeconds);
        }
    }
}
