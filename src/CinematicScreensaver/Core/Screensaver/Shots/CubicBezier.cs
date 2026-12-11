using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// A cubic Bézier curve in world space, the shape the game gives every road section.
    /// </summary>
    public readonly struct CubicBezier
    {
        /// <summary>Directions shorter than this, in meters, are treated as no direction at all.</summary>
        private const float MinDirectionLengthMeters = 0.001f;

        /// <summary>
        /// Creates a curve.
        /// </summary>
        /// <param name="start">Where the curve starts.</param>
        /// <param name="startControl">The control point that sets the direction at the start.</param>
        /// <param name="endControl">The control point that sets the direction at the end.</param>
        /// <param name="end">Where the curve ends.</param>
        public CubicBezier(Vector3 start, Vector3 startControl, Vector3 endControl, Vector3 end)
        {
            Start = start;
            StartControl = startControl;
            EndControl = endControl;
            End = end;
        }

        /// <summary>Gets where the curve starts.</summary>
        public Vector3 Start { get; }

        /// <summary>Gets the control point that sets the direction at the start.</summary>
        public Vector3 StartControl { get; }

        /// <summary>Gets the control point that sets the direction at the end.</summary>
        public Vector3 EndControl { get; }

        /// <summary>Gets where the curve ends.</summary>
        public Vector3 End { get; }

        /// <summary>
        /// Gets the length of the control polygon, which is never shorter than the curve itself.
        /// </summary>
        public float ControlPolygonLengthMeters =>
            Vector3.Distance(Start, StartControl) + Vector3.Distance(StartControl, EndControl) + Vector3.Distance(EndControl, End);

        /// <summary>
        /// Gets the direction in which the curve leaves its start; not normalized. Zero only for a curve that is a point.
        /// </summary>
        public Vector3 StartDirection => FirstDirection(StartControl - Start, EndControl - Start, End - Start);

        /// <summary>
        /// Gets the direction in which the curve arrives at its end; not normalized. Zero only for a curve that is a point.
        /// </summary>
        public Vector3 EndDirection => FirstDirection(End - EndControl, End - StartControl, End - Start);

        /// <summary>
        /// Returns a point on the curve.
        /// </summary>
        /// <param name="t">The curve parameter, from 0 at the start to 1 at the end.</param>
        /// <returns>The point in world space.</returns>
        public Vector3 Position(float t)
        {
            float u = 1f - t;
            return (u * u * u * Start)
                + (3f * u * u * t * StartControl)
                + (3f * u * t * t * EndControl)
                + (t * t * t * End);
        }

        /// <summary>
        /// Returns the same curve run in the opposite direction.
        /// </summary>
        /// <returns>A curve from <see cref="End"/> to <see cref="Start"/>.</returns>
        public CubicBezier Reversed() => new CubicBezier(End, EndControl, StartControl, Start);

        /// <summary>
        /// A control point may lie on top of its end point, e.g. for a straight section; the direction then comes from
        /// the next control point.
        /// </summary>
        private static Vector3 FirstDirection(Vector3 first, Vector3 second, Vector3 third) =>
            first.Length() >= MinDirectionLengthMeters ? first
            : second.Length() >= MinDirectionLengthMeters ? second
            : third;
    }
}
