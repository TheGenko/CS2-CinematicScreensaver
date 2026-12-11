using System;
using System.Collections.Generic;
using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// A route through the world as a line of points, measured by the distance travelled along it.
    /// </summary>
    /// <remarks>
    /// Before its start and after its end the route continues straight in the direction of its first and last piece,
    /// so points can be asked for anywhere and smoothing works the same at the ends as in the middle
    /// (see <see cref="StreetDriveTrack"/>).
    /// </remarks>
    public sealed class RoutePath
    {
        /// <summary>Points closer than this to the previous one, in meters, are left out.</summary>
        public const float MinPointSpacingMeters = 0.01f;

        private readonly Vector3[] m_Points;
        private readonly float[] m_Distances;

        /// <summary>
        /// Creates a route through the given points.
        /// </summary>
        /// <param name="points">The points in the order they are travelled.</param>
        /// <exception cref="ArgumentException">Thrown if fewer than two distinct points are given.</exception>
        public RoutePath(IReadOnlyList<Vector3> points)
        {
            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }

            var kept = new List<Vector3>(points.Count);
            var distances = new List<float>(points.Count);
            float distance = 0f;
            foreach (Vector3 point in points)
            {
                if (kept.Count > 0)
                {
                    float step = Vector3.Distance(kept[kept.Count - 1], point);
                    if (step < MinPointSpacingMeters)
                    {
                        continue;
                    }

                    distance += step;
                }

                kept.Add(point);
                distances.Add(distance);
            }

            if (kept.Count < 2)
            {
                throw new ArgumentException("A route needs at least two distinct points.", nameof(points));
            }

            m_Points = kept.ToArray();
            m_Distances = distances.ToArray();
        }

        /// <summary>Gets the length of the route in meters.</summary>
        public float LengthMeters => m_Distances[m_Distances.Length - 1];

        /// <summary>
        /// Returns the point at a distance along the route.
        /// </summary>
        /// <param name="distanceMeters">The distance from the start; may lie before the start or after the end.</param>
        /// <returns>The point in world space.</returns>
        public Vector3 PointAt(float distanceMeters)
        {
            int segment = FindSegment(distanceMeters);
            float segmentStart = m_Distances[segment];
            float segmentLength = m_Distances[segment + 1] - segmentStart;
            float t = (distanceMeters - segmentStart) / segmentLength;
            return Vector3.Lerp(m_Points[segment], m_Points[segment + 1], t);
        }

        /// <summary>
        /// Returns the route with every point left out that lies less than a tolerance to the side of the line through
        /// its neighbors (Ramer–Douglas–Peucker). Small zigzags disappear entirely, while bends and corners keep their
        /// shape to within the tolerance.
        /// </summary>
        /// <param name="toleranceMeters">How far to the side, horizontally, a point may lie and still be left out.</param>
        /// <returns>A new, simplified route with the same start and end.</returns>
        public RoutePath Simplified(float toleranceMeters)
        {
            int last = m_Points.Length - 1;
            var keep = new bool[m_Points.Length];
            keep[0] = true;
            keep[last] = true;

            // An explicit stack instead of recursion, since a long route has thousands of points. A list serves as the
            // stack: the game's references contain Stack<T> twice, which makes it ambiguous in the mod.
            var pending = new List<(int First, int Last)> { (0, last) };
            while (pending.Count > 0)
            {
                (int first, int end) = pending[pending.Count - 1];
                pending.RemoveAt(pending.Count - 1);
                int farthest = -1;
                float farthestDistance = toleranceMeters;
                for (int i = first + 1; i < end; i++)
                {
                    float distance = HorizontalDistanceToLine(m_Points[i], m_Points[first], m_Points[end]);
                    if (distance > farthestDistance)
                    {
                        farthest = i;
                        farthestDistance = distance;
                    }
                }

                if (farthest >= 0)
                {
                    keep[farthest] = true;
                    pending.Add((first, farthest));
                    pending.Add((farthest, end));
                }
            }

            var kept = new List<Vector3>();
            for (int i = 0; i <= last; i++)
            {
                if (keep[i])
                {
                    kept.Add(m_Points[i]);
                }
            }

            return new RoutePath(kept);
        }

        private static float HorizontalDistanceToLine(Vector3 point, Vector3 lineStart, Vector3 lineEnd)
        {
            var start = new Vector2(lineStart.X, lineStart.Z);
            Vector2 line = new Vector2(lineEnd.X, lineEnd.Z) - start;
            Vector2 offset = new Vector2(point.X, point.Z) - start;
            float length = line.Length();
            if (length < MinPointSpacingMeters)
            {
                return offset.Length();
            }

            // The cross product of the offset with the line's unit direction is the distance to the side.
            return Math.Abs((offset.X * line.Y) - (offset.Y * line.X)) / length;
        }

        /// <summary>
        /// Finds the piece of the route that holds a distance; the first or last piece for distances outside the
        /// route, which extends them in a straight line.
        /// </summary>
        private int FindSegment(float distanceMeters)
        {
            int last = m_Distances.Length - 2;
            if (distanceMeters <= m_Distances[0])
            {
                return 0;
            }

            if (distanceMeters >= m_Distances[last])
            {
                return last;
            }

            int index = Array.BinarySearch(m_Distances, distanceMeters);

            // Without an exact match, BinarySearch returns the complement of the next larger element's index.
            return index >= 0 ? index : ~index - 1;
        }
    }
}
