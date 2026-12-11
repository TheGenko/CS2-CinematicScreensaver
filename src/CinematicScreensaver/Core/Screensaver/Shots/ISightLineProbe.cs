using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Tells whether buildings stand between the camera and what it films, so shots keep their subject in sight.
    /// </summary>
    public interface ISightLineProbe
    {
        /// <summary>
        /// Tells whether a building blocks the straight line between two points.
        /// </summary>
        /// <param name="from">One end of the line, in world space.</param>
        /// <param name="to">The other end of the line, in world space.</param>
        /// <returns><c>true</c> if a building stands in the way.</returns>
        bool IsBlocked(Vector3 from, Vector3 to);
    }
}
