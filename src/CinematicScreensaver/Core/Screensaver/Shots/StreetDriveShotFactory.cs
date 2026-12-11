using System;
using System.Numerics;
using CinematicScreensaver.Core.Units;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Creates street drives: like an action camera in a film, the camera rushes along the streets of the city, low
    /// between the buildings, and looks ahead along the road.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The drawn speed is the cruising speed on the straight, from the user's range in kilometers per hour
    /// (<see cref="ShotRequest.Speed"/>). Before a bend the camera brakes so the image never turns faster than
    /// <see cref="MaxTurnDegreesPerSecond"/>, and it speeds up again after it.
    /// </para>
    /// <para>
    /// Street drives never run with the miniature mode: a fast, low view towards the horizon is the opposite of a
    /// photo of a model, and the telephoto lens magnifies every turn of the camera.
    /// </para>
    /// <para>
    /// The camera keeps clear only of what stands above the road, such as bridges, signs and tree crowns, not of the
    /// buildings along it, so it can travel between them.
    /// </para>
    /// </remarks>
    public sealed class StreetDriveShotFactory : IShotFactory
    {
        /// <summary>
        /// The fastest the image may turn, in degrees per second: a right-angled turn then takes a little over two
        /// seconds, which feels fast without spinning the image.
        /// </summary>
        public const float MaxTurnDegreesPerSecond = 40f;

        /// <summary>How quickly the camera slows down before a bend, in meters per second squared: a car braking firmly.</summary>
        public const float BrakingMetersPerSecondSquared = 4f;

        /// <summary>How quickly the camera speeds up after a bend, in meters per second squared.</summary>
        public const float AccelerationMetersPerSecondSquared = 2.5f;

        /// <summary>The smallest height the camera keeps above the terrain, in meters, e.g. next to a lowered road.</summary>
        public const float GroundClearanceMeters = 4f;

        /// <summary>
        /// The smallest height the camera keeps above anything standing over the road, in meters: enough to pass
        /// above traffic lights and overhead signs without grazing them.
        /// </summary>
        public const float ObstacleClearanceMeters = 3f;

        /// <summary>
        /// How far from the camera's path, horizontally, obstacles are taken into account, in meters: the middle of the
        /// road. The obstacle probe should leave buildings out, whose bounding boxes can reach over diagonal streets.
        /// </summary>
        public const float ObstacleRadiusMeters = 4f;

        /// <summary>The distance of travel between two points at which the clearance is checked, in meters.</summary>
        public const float LiftSampleSpacingMeters = 20f;

        /// <summary>The most points at which the clearance is checked for one drive, which bounds the work for fast drives.</summary>
        public const int MaxLiftSamples = 128;

        /// <summary>
        /// How often a slower cruising speed is tried when no route is long enough, before another shot type is shown.
        /// </summary>
        public const int SpeedFitAttempts = 3;

        /// <summary>
        /// The range of heights above the road, in meters: above buses, street lights and traffic lights, below the
        /// roofs of most buildings.
        /// </summary>
        public static readonly FloatRange HeightAboveRoadMeters = new FloatRange(8f, 15f);

        /// <summary>
        /// The range of pitches on level road, in degrees: almost level, with the street ahead in the lower part of the
        /// image and the skyline above it.
        /// </summary>
        public static readonly FloatRange PitchDegrees = new FloatRange(2f, 10f);

        private readonly RoadRoutePlanner m_Planner;
        private readonly PathClearance m_Clearance;
        private readonly IRandomSource m_Random;

        /// <summary>
        /// Creates the factory.
        /// </summary>
        /// <param name="roads">The roads the camera travels along.</param>
        /// <param name="ground">The height of the terrain and water surface; also tells which roads are in tunnels.</param>
        /// <param name="obstacles">The height of everything built.</param>
        /// <param name="random">The random source for route and perspective.</param>
        public StreetDriveShotFactory(
            IRoadNetwork roads, IGroundHeightProbe ground, IObstacleHeightProbe obstacles, IRandomSource random)
        {
            m_Random = random ?? throw new ArgumentNullException(nameof(random));
            m_Planner = new RoadRoutePlanner(roads, ground, random);
            m_Clearance = new PathClearance(ground, obstacles, GroundClearanceMeters, ObstacleClearanceMeters);
        }

        /// <inheritdoc />
        public ShotType Type => ShotType.StreetDrive;

        /// <inheritdoc />
        public bool IsAvailable(in ShotRequest request) => !request.IsMiniatureModeActive && m_Planner.HasRoads();

        /// <inheritdoc />
        public float GetWeightFactor(in ShotRequest request) => WeightedSelection.NeutralWeightFactor;

        /// <inheritdoc />
        public bool TryCreate(in ShotRequest request, out IShot? shot)
        {
            shot = null;
            if (!request.IsValid || request.IsMiniatureModeActive)
            {
                return false;
            }

            float pitch = m_Random.NextInRange(PitchDegrees);
            float height = m_Random.NextInRange(HeightAboveRoadMeters);
            float cruise = Math.Max(
                m_Random.NextInRange(request.Speed) * SpeedConversion.MetersPerSecondPerKilometerPerHour,
                SpeedProfile.MinSpeedMetersPerSecond);

            // Braking only adds time, so a route long enough at the cruising speed is long enough for the shot.
            float requiredLength = (cruise * request.DurationSeconds) + StreetDriveTrack.LookAheadMeters;
            if (!m_Planner.TryPlan(requiredLength, out RoutePath? route)
                || route == null
                || !StreetDriveTrack.TryCreate(route, out StreetDriveTrack? track)
                || track == null
                || !TryPlanSpeed(track, cruise, request, out SpeedProfile? speed)
                || speed == null)
            {
                return false;
            }

            float travel = speed.DistanceAt(request.DurationSeconds);
            shot = new StreetDriveShot(track, speed, PlanLift(track, height, travel), height, pitch, request.DurationSeconds);
            return true;
        }

        /// <summary>
        /// Plans the speed; if the route is too short for the whole shot, a slower cruising speed is tried, as long as
        /// the user's slowest speed allows it.
        /// </summary>
        private static bool TryPlanSpeed(StreetDriveTrack track, float cruise, in ShotRequest request, out SpeedProfile? speed)
        {
            float slowest = request.Speed.Min * SpeedConversion.MetersPerSecondPerKilometerPerHour;
            float[] turnPerMeter = track.GetTurnPerMeter();
            for (int attempt = 0; attempt <= SpeedFitAttempts; attempt++)
            {
                speed = SpeedProfile.Plan(
                    turnPerMeter,
                    StreetDriveTrack.SampleSpacingMeters,
                    cruise,
                    MaxTurnDegreesPerSecond,
                    BrakingMetersPerSecondSquared,
                    AccelerationMetersPerSecondSquared);
                if (speed.TotalSeconds >= request.DurationSeconds)
                {
                    return true;
                }

                // The time grows about in proportion as the cruising speed falls.
                cruise *= speed.TotalSeconds / request.DurationSeconds;
                if (cruise < slowest || cruise < SpeedProfile.MinSpeedMetersPerSecond)
                {
                    break;
                }
            }

            speed = null;
            return false;
        }

        private LiftProfile PlanLift(StreetDriveTrack track, float heightAboveRoadMeters, float travelMeters)
        {
            int samples = (int)Math.Ceiling(travelMeters / LiftSampleSpacingMeters) + 1;
            samples = Math.Min(Math.Max(samples, 2), MaxLiftSamples);
            float spacing = travelMeters / (samples - 1);

            // Allocates once per shot, not per frame.
            var positions = new Vector3[samples];
            for (int i = 0; i < samples; i++)
            {
                track.Sample(i * spacing, out Vector3 road, out _, out _);
                positions[i] = road + new Vector3(0f, heightAboveRoadMeters, 0f);
            }

            return LiftProfile.Plan(positions, spacing, m_Clearance, ObstacleRadiusMeters);
        }
    }
}
