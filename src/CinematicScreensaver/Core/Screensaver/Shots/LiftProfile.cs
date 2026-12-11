using System;
using System.Collections.Generic;
using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// How far a camera on a planned, winding path is raised at each point of its travel to keep clear of the city.
    /// </summary>
    /// <remarks>
    /// A straight path can be raised as a whole (<see cref="PathClearance"/>); a long, winding one would then fly high
    /// above everything for the sake of a single bridge. The lift is therefore planned piece by piece, and the camera
    /// rises ahead of an obstacle and sinks back slowly after it, at limited slopes, so the height changes smoothly.
    /// </remarks>
    public sealed class LiftProfile
    {
        /// <summary>
        /// The steepest climb of the camera ahead of an obstacle, in meters of height per meter of travel.
        /// </summary>
        public const float MaxRiseSlope = 0.35f;

        /// <summary>
        /// The steepest descent of the camera after an obstacle, in meters of height per meter of travel. Gentler than
        /// the climb, so the camera does not dip between buildings standing close together.
        /// </summary>
        public const float MaxFallSlope = 0.15f;

        private readonly float[] m_Lifts;
        private readonly float m_SpacingMeters;

        private LiftProfile(float[] lifts, float spacingMeters)
        {
            m_Lifts = lifts;
            m_SpacingMeters = spacingMeters;
        }

        /// <summary>
        /// Plans the lift along a camera path.
        /// </summary>
        /// <param name="positions">
        /// The camera positions before any raising, at equal distances along the travel; at least one.
        /// </param>
        /// <param name="spacingMeters">The distance of travel between two positions.</param>
        /// <param name="clearance">Tells how far each piece of the path must be raised.</param>
        /// <param name="obstacleRadiusMeters">How far from the path, horizontally, obstacles are taken into account.</param>
        /// <returns>The lift profile.</returns>
        /// <exception cref="ArgumentException">Thrown if no position is given.</exception>
        public static LiftProfile Plan(
            IReadOnlyList<Vector3> positions, float spacingMeters, PathClearance clearance, float obstacleRadiusMeters)
        {
            if (positions == null)
            {
                throw new ArgumentNullException(nameof(positions));
            }

            if (positions.Count == 0)
            {
                throw new ArgumentException("A lift profile needs at least one position.", nameof(positions));
            }

            if (clearance == null)
            {
                throw new ArgumentNullException(nameof(clearance));
            }

            int count = positions.Count;
            var lifts = new float[count];
            if (count == 1)
            {
                lifts[0] = clearance.LiftForSegment(positions[0], positions[0], obstacleRadiusMeters);
                return new LiftProfile(lifts, spacingMeters);
            }

            // Both ends of a piece get its lift, so the straight line between them keeps the clearance as well.
            for (int i = 0; i < count - 1; i++)
            {
                float lift = clearance.LiftForSegment(positions[i], positions[i + 1], obstacleRadiusMeters);
                lifts[i] = Math.Max(lifts[i], lift);
                lifts[i + 1] = Math.Max(lifts[i + 1], lift);
            }

            // Both passes only ever raise the lift, so the clearance found above is kept everywhere.
            float maxRise = MaxRiseSlope * spacingMeters;
            for (int i = count - 2; i >= 0; i--)
            {
                lifts[i] = Math.Max(lifts[i], lifts[i + 1] - maxRise);
            }

            float maxFall = MaxFallSlope * spacingMeters;
            for (int i = 1; i < count; i++)
            {
                lifts[i] = Math.Max(lifts[i], lifts[i - 1] - maxFall);
            }

            return new LiftProfile(lifts, spacingMeters);
        }

        /// <summary>
        /// Returns the lift at a point of the travel.
        /// </summary>
        /// <param name="travelMeters">The distance travelled since the first position.</param>
        /// <returns>The height to add to the camera in meters.</returns>
        public float LiftAt(float travelMeters)
        {
            int last = m_Lifts.Length - 1;
            if (last == 0 || m_SpacingMeters <= 0f || travelMeters <= 0f)
            {
                return m_Lifts[0];
            }

            float index = travelMeters / m_SpacingMeters;
            if (index >= last)
            {
                return m_Lifts[last];
            }

            int lower = (int)index;
            float t = index - lower;
            return m_Lifts[lower] + ((m_Lifts[lower + 1] - m_Lifts[lower]) * t);
        }
    }
}
