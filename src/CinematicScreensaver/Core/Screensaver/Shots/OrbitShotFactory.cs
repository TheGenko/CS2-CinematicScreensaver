using System;
using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Creates orbits: the camera circles slowly around a randomly chosen building, framed by the building's size.
    /// </summary>
    /// <remarks>
    /// The turning speed of each orbit is drawn from the user's range in degrees per second
    /// (<see cref="ShotRequest.Speed"/>), in a random direction.
    /// </remarks>
    public sealed class OrbitShotFactory : IShotFactory
    {
        /// <summary>
        /// The number of straight pieces the circular path is checked in for clearance. Twelve pieces of a full circle
        /// stray from it by less than 4 % of the radius; only orbits so wide that the camera is far above any building
        /// stray by more than <see cref="PathClearance.ObstacleRadiusMeters"/>.
        /// </summary>
        public const int PathSegmentCount = 12;

        /// <summary>A full turn of the compass in degrees.</summary>
        private const float FullTurnDegrees = 360f;

        /// <summary>
        /// The range of image heights at the subject, in multiples of the subject's size. The building fills a third to
        /// a half of the image and its neighborhood stays visible.
        /// </summary>
        public static readonly FloatRange ViewHeightPerSubjectSize = new FloatRange(2.5f, 4f);

        /// <summary>
        /// The image height at the subject in meters. Small buildings are not framed closer than a small group of
        /// houses, large ones not wider than a quarter.
        /// </summary>
        public static readonly FloatRange ViewHeightMeters = new FloatRange(60f, 400f);

        private readonly IShotTargetSource m_Targets;
        private readonly PathClearance m_Clearance;
        private readonly IRandomSource m_Random;

        /// <summary>
        /// Creates the factory.
        /// </summary>
        /// <param name="targets">The subjects the camera circles around.</param>
        /// <param name="clearance">Keeps the camera above the ground and the buildings.</param>
        /// <param name="random">The random source for subject and perspective.</param>
        public OrbitShotFactory(IShotTargetSource targets, PathClearance clearance, IRandomSource random)
        {
            m_Targets = targets ?? throw new ArgumentNullException(nameof(targets));
            m_Clearance = clearance ?? throw new ArgumentNullException(nameof(clearance));
            m_Random = random ?? throw new ArgumentNullException(nameof(random));
        }

        /// <inheritdoc />
        public ShotType Type => ShotType.Orbit;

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

            float pitch = m_Random.NextInRange(ShotPerspective.PitchDegrees);
            float startHeading = m_Random.NextFraction() * FullTurnDegrees;
            float headingSpeed = m_Random.NextSign() * m_Random.NextInRange(request.Speed);
            float viewHeight = ViewHeightMeters.Clamp(target.SizeMeters * m_Random.NextInRange(ViewHeightPerSubjectSize));

            float distance = CameraGeometry.DistanceForViewHeight(viewHeight, request.VerticalFieldOfViewDegrees);
            double pitchRadians = CameraGeometry.ToRadians(pitch);
            float radius = (float)(distance * Math.Cos(pitchRadians));
            float height = (float)(distance * Math.Sin(pitchRadians));

            var planned = new OrbitShot(target.AimPoint, radius, height, startHeading, headingSpeed, request.DurationSeconds);
            float lift = LiftForPath(planned);

            // A raised camera looks down more steeply, so the subject stays in the center of the image.
            shot = lift > 0f
                ? new OrbitShot(target.AimPoint, radius, height + lift, startHeading, headingSpeed, request.DurationSeconds)
                : planned;
            return true;
        }

        private float LiftForPath(OrbitShot orbit)
        {
            float sweep = orbit.HeadingSpeedDegreesPerSecond * orbit.DurationSeconds;
            float lift = 0f;
            Vector3 previous = orbit.PositionAt(orbit.StartHeadingDegrees);
            for (int i = 1; i <= PathSegmentCount; i++)
            {
                Vector3 next = orbit.PositionAt(orbit.StartHeadingDegrees + (sweep * i / PathSegmentCount));
                lift = Math.Max(lift, m_Clearance.LiftForSegment(previous, next));
                previous = next;
            }

            return lift;
        }
    }
}
