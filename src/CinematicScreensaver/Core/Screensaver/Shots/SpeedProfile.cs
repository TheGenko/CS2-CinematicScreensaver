using System;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// How fast a camera travels at each point of a planned course: at a cruising speed on the straight, slower where
    /// the view turns, with gentle braking before a bend and acceleration after it, like a driver.
    /// </summary>
    /// <remarks>
    /// The speed in a bend follows from the fastest turn of the image the viewer should see
    /// (<c>speed = turn rate / turn per meter</c>). A fast turn of the whole image is what makes a moving camera
    /// unpleasant to watch, much more than a fast movement straight ahead.
    /// </remarks>
    public sealed class SpeedProfile
    {
        /// <summary>The slowest speed the profile uses, in meters per second, so the camera never stands still.</summary>
        public const float MinSpeedMetersPerSecond = 1f;

        private readonly float[] m_Speeds;
        private readonly float[] m_Times;
        private readonly float m_SpacingMeters;

        private SpeedProfile(float[] speeds, float[] times, float spacingMeters)
        {
            m_Speeds = speeds;
            m_Times = times;
            m_SpacingMeters = spacingMeters;
        }

        /// <summary>Gets how long the camera takes for the whole course, in seconds.</summary>
        public float TotalSeconds => m_Times[m_Times.Length - 1];

        /// <summary>
        /// Plans the speed along a course.
        /// </summary>
        /// <param name="turnPerMeter">How fast the view turns at each sample, in degrees per meter; at least one sample.</param>
        /// <param name="spacingMeters">The distance between two samples.</param>
        /// <param name="cruiseMetersPerSecond">The speed on the straight.</param>
        /// <param name="maxTurnDegreesPerSecond">The fastest the view may turn.</param>
        /// <param name="brakingMetersPerSecondSquared">How quickly the camera slows down before a bend.</param>
        /// <param name="accelerationMetersPerSecondSquared">How quickly the camera speeds up after a bend.</param>
        /// <returns>The speed profile.</returns>
        public static SpeedProfile Plan(
            float[] turnPerMeter,
            float spacingMeters,
            float cruiseMetersPerSecond,
            float maxTurnDegreesPerSecond,
            float brakingMetersPerSecondSquared,
            float accelerationMetersPerSecondSquared)
        {
            if (turnPerMeter == null)
            {
                throw new ArgumentNullException(nameof(turnPerMeter));
            }

            if (turnPerMeter.Length == 0)
            {
                throw new ArgumentException("A speed profile needs at least one sample.", nameof(turnPerMeter));
            }

            int count = turnPerMeter.Length;
            float cruise = Math.Max(cruiseMetersPerSecond, MinSpeedMetersPerSecond);
            var speeds = new float[count];
            for (int i = 0; i < count; i++)
            {
                float limit = turnPerMeter[i] > 0f ? maxTurnDegreesPerSecond / turnPerMeter[i] : cruise;
                speeds[i] = Math.Max(Math.Min(cruise, limit), MinSpeedMetersPerSecond);
            }

            // Braking ahead of a slow point, then accelerating after it: v² changes by at most 2·a·s per step.
            for (int i = count - 2; i >= 0; i--)
            {
                speeds[i] = Math.Min(speeds[i], ReachableSpeed(speeds[i + 1], brakingMetersPerSecondSquared, spacingMeters));
            }

            for (int i = 1; i < count; i++)
            {
                speeds[i] = Math.Min(speeds[i], ReachableSpeed(speeds[i - 1], accelerationMetersPerSecondSquared, spacingMeters));
            }

            var times = new float[count];
            for (int i = 1; i < count; i++)
            {
                times[i] = times[i - 1] + (2f * spacingMeters / (speeds[i - 1] + speeds[i]));
            }

            return new SpeedProfile(speeds, times, spacingMeters);
        }

        /// <summary>
        /// Returns how far the camera has travelled after a time.
        /// </summary>
        /// <param name="seconds">The time since the start; limited to the course.</param>
        /// <returns>The distance from the start in meters.</returns>
        public float DistanceAt(float seconds)
        {
            int last = m_Times.Length - 1;
            if (seconds <= 0f || last == 0)
            {
                return 0f;
            }

            if (seconds >= m_Times[last])
            {
                return last * m_SpacingMeters;
            }

            int index = Array.BinarySearch(m_Times, seconds);
            if (index >= 0)
            {
                return index * m_SpacingMeters;
            }

            // Without an exact match, BinarySearch returns the complement of the next later sample's index.
            int lower = ~index - 1;
            float t = (seconds - m_Times[lower]) / (m_Times[lower + 1] - m_Times[lower]);
            return (lower + t) * m_SpacingMeters;
        }

        /// <summary>
        /// Returns the speed at a distance travelled.
        /// </summary>
        /// <param name="distanceMeters">The distance from the start; limited to the course.</param>
        /// <returns>The speed in meters per second.</returns>
        public float SpeedAt(float distanceMeters)
        {
            int index = (int)Math.Round(distanceMeters / m_SpacingMeters);
            return m_Speeds[Math.Min(Math.Max(index, 0), m_Speeds.Length - 1)];
        }

        private static float ReachableSpeed(float neighborSpeed, float acceleration, float spacingMeters) =>
            (float)Math.Sqrt((neighborSpeed * neighborSpeed) + (2f * acceleration * spacingMeters));
    }
}
