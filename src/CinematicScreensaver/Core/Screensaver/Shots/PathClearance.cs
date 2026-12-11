using System;
using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Keeps camera paths clear of the ground, the water surface and everything built in the city.
    /// </summary>
    /// <remarks>
    /// Shots are planned first and then raised as a whole where needed, so the movement stays smooth instead of
    /// following every roof and hill. Obstacles are judged by the highest point of their bounding boxes, which is
    /// cautious for odd shapes but never lets the camera pass through a building.
    /// </remarks>
    public sealed class PathClearance
    {
        /// <summary>
        /// The smallest height the camera keeps above the ground or water surface, in meters. Enough to stay clear of
        /// trees, street lights and low buildings the obstacle check might miss between its samples.
        /// </summary>
        public const float MinGroundClearanceMeters = 20f;

        /// <summary>The smallest height the camera keeps above the top of anything built near its path, in meters.</summary>
        public const float MinObstacleClearanceMeters = 15f;

        /// <summary>
        /// How far from the camera's path, horizontally, obstacles are taken into account, in meters. Keeps the camera
        /// from grazing a facade and from passing between objects that stand close together.
        /// </summary>
        public const float ObstacleRadiusMeters = 40f;

        /// <summary>The largest distance between two points at which the ground height is sampled, in meters.</summary>
        public const float GroundSampleSpacingMeters = 50f;

        /// <summary>The most ground samples taken along one path, which bounds the work for very long paths.</summary>
        public const int MaxGroundSamples = 64;

        private readonly IGroundHeightProbe m_Ground;
        private readonly IObstacleHeightProbe m_Obstacles;

        /// <summary>
        /// Creates the clearance check with the clearances of camera paths above the city:
        /// <see cref="MinGroundClearanceMeters"/> and <see cref="MinObstacleClearanceMeters"/>.
        /// </summary>
        /// <param name="ground">The height of the terrain and water surface.</param>
        /// <param name="obstacles">The height of everything built.</param>
        public PathClearance(IGroundHeightProbe ground, IObstacleHeightProbe obstacles)
            : this(ground, obstacles, MinGroundClearanceMeters, MinObstacleClearanceMeters)
        {
        }

        /// <summary>
        /// Creates the clearance check with clearances of its own, e.g. for a camera that flies low along a street.
        /// </summary>
        /// <param name="ground">The height of the terrain and water surface.</param>
        /// <param name="obstacles">The height of everything built.</param>
        /// <param name="groundClearanceMeters">The smallest height the camera keeps above the ground or water surface.</param>
        /// <param name="obstacleClearanceMeters">The smallest height the camera keeps above the top of an obstacle.</param>
        public PathClearance(
            IGroundHeightProbe ground,
            IObstacleHeightProbe obstacles,
            float groundClearanceMeters,
            float obstacleClearanceMeters)
        {
            m_Ground = ground ?? throw new ArgumentNullException(nameof(ground));
            m_Obstacles = obstacles ?? throw new ArgumentNullException(nameof(obstacles));
            GroundClearanceMeters = groundClearanceMeters;
            ObstacleClearanceMeters = obstacleClearanceMeters;
        }

        /// <summary>Gets the smallest height the camera keeps above the ground or water surface, in meters.</summary>
        public float GroundClearanceMeters { get; }

        /// <summary>Gets the smallest height the camera keeps above the top of an obstacle, in meters.</summary>
        public float ObstacleClearanceMeters { get; }

        /// <summary>
        /// Returns how far a straight camera path must be raised to keep its clearance everywhere along it.
        /// </summary>
        /// <param name="from">The camera position at the start of the path.</param>
        /// <param name="to">The camera position at the end of the path.</param>
        /// <returns>The height to add to the whole path in meters; zero if it is high enough.</returns>
        public float LiftForSegment(Vector3 from, Vector3 to) => LiftForSegment(from, to, ObstacleRadiusMeters);

        /// <summary>
        /// Returns how far a straight camera path must be raised to keep its clearance everywhere along it, taking only
        /// obstacles within a given distance of the path into account.
        /// </summary>
        /// <remarks>
        /// A camera that keeps to a corridor free of buildings, e.g. above a street, may pass closer to the buildings
        /// beside it than <see cref="ObstacleRadiusMeters"/>.
        /// </remarks>
        /// <param name="from">The camera position at the start of the path.</param>
        /// <param name="to">The camera position at the end of the path.</param>
        /// <param name="obstacleRadiusMeters">How far from the path, horizontally, obstacles are taken into account.</param>
        /// <returns>The height to add to the whole path in meters; zero if it is high enough.</returns>
        public float LiftForSegment(Vector3 from, Vector3 to, float obstacleRadiusMeters)
        {
            float lift = LiftForGround(from, to);
            if (m_Obstacles.TryGetHighestTop(from, to, obstacleRadiusMeters, out float top))
            {
                // Measured from the lower end, so a sloped path is never too low anywhere along it.
                float lowestAllowed = top + ObstacleClearanceMeters;
                lift = Math.Max(lift, lowestAllowed - Math.Min(from.Y, to.Y));
            }

            return lift;
        }

        private float LiftForGround(Vector3 from, Vector3 to)
        {
            float horizontalLength = new Vector2(to.X - from.X, to.Z - from.Z).Length();
            int samples = (int)Math.Ceiling(horizontalLength / GroundSampleSpacingMeters) + 1;
            samples = Math.Min(Math.Max(samples, 2), MaxGroundSamples);

            float lift = 0f;
            for (int i = 0; i < samples; i++)
            {
                Vector3 point = Vector3.Lerp(from, to, i / (float)(samples - 1));
                float lowestAllowed = m_Ground.GetGroundHeight(point.X, point.Z) + GroundClearanceMeters;
                lift = Math.Max(lift, lowestAllowed - point.Y);
            }

            return lift;
        }
    }
}
