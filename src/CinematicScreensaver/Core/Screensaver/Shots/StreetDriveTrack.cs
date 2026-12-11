using System;
using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// The course of a street drive along a route: where on the road the camera is, which way it looks and how steep
    /// the road ahead is, smoothed and sampled every <see cref="SampleSpacingMeters"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Straight-looking roads are often made of sections meeting at a slight angle, and every joint would swing the
    /// camera sideways. The route is therefore straightened where it deviates less than
    /// <see cref="StraighteningToleranceMeters"/> from a straight line, then smoothed: slightly for the position, so
    /// the camera stays on the road through crossings, and more for the view direction.
    /// </para>
    /// <para>
    /// The camera looks <see cref="LookAheadMeters"/> ahead along the road, as a driver looks into a bend. The course
    /// is planned before the shot starts, so reading it costs nothing per frame.
    /// </para>
    /// </remarks>
    public sealed class StreetDriveTrack
    {
        /// <summary>The distance along the road between two samples of the course, in meters.</summary>
        public const float SampleSpacingMeters = 2f;

        /// <summary>
        /// How far to the side a point of the road may deviate from a straight line and still be treated as lying on
        /// it, in meters. Well below the width of a lane, so bends and corners keep their shape.
        /// </summary>
        public const float StraighteningToleranceMeters = 1.5f;

        /// <summary>
        /// How far the road is averaged before and after each point to round off the position, in meters, in each of
        /// two passes. Rounds a right-angled corner off by a few meters, so the camera stays above the crossing.
        /// </summary>
        public const float PositionSmoothingMeters = 10f;

        /// <summary>
        /// How far the road's height is averaged before and after each point, in meters, in each of two passes. Turns
        /// the kinks at the start and end of a ramp into gentle climbs.
        /// </summary>
        public const float HeightSmoothingMeters = 25f;

        /// <summary>How far ahead along the road the camera looks, in meters.</summary>
        public const float LookAheadMeters = 30f;

        /// <summary>
        /// How far the view direction is averaged before and after each point, in meters, in each of two passes.
        /// Removes the slight swings at joints between road sections.
        /// </summary>
        public const float HeadingSmoothingMeters = 20f;

        private readonly float[] m_X;
        private readonly float[] m_Y;
        private readonly float[] m_Z;
        private readonly float[] m_Headings;
        private readonly float[] m_Slopes;

        private StreetDriveTrack(float[] x, float[] y, float[] z, float[] headings, float[] slopes)
        {
            m_X = x;
            m_Y = y;
            m_Z = z;
            m_Headings = headings;
            m_Slopes = slopes;
        }

        /// <summary>Gets the number of samples of the course.</summary>
        public int SampleCount => m_X.Length;

        /// <summary>Gets how far the camera can travel along the course, in meters.</summary>
        public float LengthMeters => (SampleCount - 1) * SampleSpacingMeters;

        /// <summary>
        /// Plans the course along a route. The camera can travel the route up to <see cref="LookAheadMeters"/> before
        /// its end, so it never looks beyond it.
        /// </summary>
        /// <param name="route">The road to travel along.</param>
        /// <param name="track">The course.</param>
        /// <returns><c>false</c> if the route is too short to travel at all.</returns>
        public static bool TryCreate(RoutePath route, out StreetDriveTrack? track)
        {
            if (route == null)
            {
                throw new ArgumentNullException(nameof(route));
            }

            track = null;
            route = route.Simplified(StraighteningToleranceMeters);
            int count = (int)Math.Floor((route.LengthMeters - LookAheadMeters) / SampleSpacingMeters) + 1;
            if (count < 2)
            {
                return false;
            }

            int positionHalfWidth = ToSamples(PositionSmoothingMeters);
            int heightHalfWidth = ToSamples(HeightSmoothingMeters);
            int headingHalfWidth = ToSamples(HeadingSmoothingMeters);
            int lookAhead = ToSamples(LookAheadMeters);

            // Each smoothing pass reaches its half width beyond a sample, so the samples are taken that far beyond both
            // ends of the course; the route continues straight there.
            int margin = (2 * Math.Max(positionHalfWidth, heightHalfWidth)) + (2 * headingHalfWidth);
            int total = count + lookAhead + (2 * margin);
            var x = new float[total];
            var y = new float[total];
            var z = new float[total];
            for (int i = 0; i < total; i++)
            {
                Vector3 point = route.PointAt((i - margin) * SampleSpacingMeters);
                x[i] = point.X;
                y[i] = point.Y;
                z[i] = point.Z;
            }

            x = MovingAverage.ApplyTwice(x, positionHalfWidth);
            z = MovingAverage.ApplyTwice(z, positionHalfWidth);
            y = MovingAverage.ApplyTwice(y, heightHalfWidth);

            var headings = new float[total - lookAhead];
            var slopes = new float[total - lookAhead];
            for (int i = 0; i < headings.Length; i++)
            {
                var ahead = new Vector3(x[i + lookAhead] - x[i], y[i + lookAhead] - y[i], z[i + lookAhead] - z[i]);
                float heading = CameraGeometry.HeadingOf(ahead);

                // Unwrapped, so a turn through south does not jump from 180° to -180° before it is averaged.
                headings[i] = i == 0 ? heading : headings[i - 1] + ExponentialSmoothing.HeadingDifference(headings[i - 1], heading);
                slopes[i] = CameraGeometry.PitchTowards(ahead.Y, new Vector2(ahead.X, ahead.Z).Length());
            }

            headings = MovingAverage.ApplyTwice(headings, headingHalfWidth);
            slopes = MovingAverage.ApplyTwice(slopes, headingHalfWidth);

            track = new StreetDriveTrack(
                Slice(x, margin, count),
                Slice(y, margin, count),
                Slice(z, margin, count),
                Slice(headings, margin, count),
                Slice(slopes, margin, count));
            return true;
        }

        /// <summary>
        /// Returns the course at a distance travelled.
        /// </summary>
        /// <param name="distanceMeters">The distance from the start; limited to the course.</param>
        /// <param name="position">The point on the road below the camera.</param>
        /// <param name="headingDegrees">The direction the camera looks in, clockwise from +Z, from 0° to 360°.</param>
        /// <param name="slopeDegrees">How steeply the road ahead climbs; negative where it falls.</param>
        public void Sample(float distanceMeters, out Vector3 position, out float headingDegrees, out float slopeDegrees)
        {
            Locate(distanceMeters, out int lower, out float t);
            int upper = Math.Min(lower + 1, SampleCount - 1);
            position = new Vector3(Lerp(m_X, lower, upper, t), Lerp(m_Y, lower, upper, t), Lerp(m_Z, lower, upper, t));
            headingDegrees = ExponentialSmoothing.NormalizeHeading(Lerp(m_Headings, lower, upper, t));
            slopeDegrees = Lerp(m_Slopes, lower, upper, t);
        }

        /// <summary>
        /// Returns how fast the view direction turns at each sample, in degrees per meter travelled. A shot that turns
        /// this much at a high speed would spin the image, so the speed is limited where it is large.
        /// </summary>
        /// <returns>A new array with one value per sample.</returns>
        public float[] GetTurnPerMeter()
        {
            var turns = new float[SampleCount];
            for (int i = 0; i < SampleCount; i++)
            {
                int before = Math.Max(i - 1, 0);
                int after = Math.Min(i + 1, SampleCount - 1);
                turns[i] = Math.Abs(m_Headings[after] - m_Headings[before]) / ((after - before) * SampleSpacingMeters);
            }

            return turns;
        }

        private static int ToSamples(float meters) => (int)Math.Round(meters / SampleSpacingMeters);

        private static float[] Slice(float[] values, int start, int count)
        {
            var slice = new float[count];
            Array.Copy(values, start, slice, 0, count);
            return slice;
        }

        private static float Lerp(float[] values, int lower, int upper, float t) =>
            values[lower] + ((values[upper] - values[lower]) * t);

        private void Locate(float distanceMeters, out int lower, out float t)
        {
            float index = distanceMeters / SampleSpacingMeters;
            if (index <= 0f)
            {
                lower = 0;
                t = 0f;
                return;
            }

            int last = SampleCount - 1;
            if (index >= last)
            {
                lower = last;
                t = 0f;
                return;
            }

            lower = (int)index;
            t = index - lower;
        }
    }
}
