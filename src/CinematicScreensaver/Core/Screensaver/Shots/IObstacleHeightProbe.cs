using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Tells how high the things built in the city reach, so shots keep the camera above them.
    /// </summary>
    public interface IObstacleHeightProbe
    {
        /// <summary>
        /// Finds the highest point of anything built near a straight path: buildings, trees, props, roads and bridges.
        /// </summary>
        /// <param name="from">The start of the path; only its horizontal position is used.</param>
        /// <param name="to">The end of the path; only its horizontal position is used.</param>
        /// <param name="radiusMeters">How far from the path, horizontally, obstacles are taken into account.</param>
        /// <param name="topHeight">The height of the highest obstacle in meters, if there is one.</param>
        /// <returns><c>false</c> if there is nothing built near the path.</returns>
        bool TryGetHighestTop(Vector3 from, Vector3 to, float radiusMeters, out float topHeight);
    }
}
