using System;
using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Geometry of boxes aligned with the world axes, the shape the game's spatial search trees describe objects with.
    /// </summary>
    public static class AxisAlignedBox
    {
        /// <summary>
        /// Tells whether a straight line segment touches or passes through a box.
        /// </summary>
        /// <param name="min">The box's corner with the smallest coordinates.</param>
        /// <param name="max">The box's corner with the largest coordinates.</param>
        /// <param name="from">One end of the segment.</param>
        /// <param name="to">The other end of the segment.</param>
        /// <returns><c>true</c> if any point of the segment lies in the box or on its surface.</returns>
        public static bool IntersectsSegment(Vector3 min, Vector3 max, Vector3 from, Vector3 to)
        {
            // The segment runs from 0 to 1; each axis narrows the part of it that lies between the box's two faces.
            float enter = 0f;
            float exit = 1f;
            Vector3 delta = to - from;
            return ClipToSlab(from.X, delta.X, min.X, max.X, ref enter, ref exit)
                && ClipToSlab(from.Y, delta.Y, min.Y, max.Y, ref enter, ref exit)
                && ClipToSlab(from.Z, delta.Z, min.Z, max.Z, ref enter, ref exit);
        }

        private static bool ClipToSlab(float start, float delta, float min, float max, ref float enter, ref float exit)
        {
            if (delta == 0f)
            {
                // Parallel to both faces: the segment is either between them all along or nowhere.
                return start >= min && start <= max;
            }

            float atMin = (min - start) / delta;
            float atMax = (max - start) / delta;
            enter = Math.Max(enter, Math.Min(atMin, atMax));
            exit = Math.Min(exit, Math.Max(atMin, atMax));
            return enter <= exit;
        }
    }
}
