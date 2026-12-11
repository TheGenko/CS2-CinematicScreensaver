using System.Numerics;

namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Tells whether a subject is underground, e.g. in a tunnel or a subway, where the camera cannot show it.
    /// </summary>
    /// <remarks>
    /// The game cuts the terrain down for lowered roads but leaves it in place above tunnels, so a subject well below
    /// the surface is in a tunnel, whatever kind of road, track or station it uses.
    /// </remarks>
    public static class UndergroundCheck
    {
        /// <summary>
        /// How far below the terrain or water surface a subject must be to count as underground, in meters. The game's
        /// height data is coarser than a road cut, so a car on a lowered road may appear a little below the surface.
        /// </summary>
        public const float MinDepthMeters = 5f;

        /// <summary>
        /// Returns whether a point is underground.
        /// </summary>
        /// <param name="ground">The height of the terrain and water surface.</param>
        /// <param name="basePosition">The point a subject stands or drives on.</param>
        /// <returns><c>true</c> if the point is too far below the surface to be seen.</returns>
        public static bool IsUnderground(IGroundHeightProbe ground, Vector3 basePosition) =>
            basePosition.Y < ground.GetGroundHeight(basePosition.X, basePosition.Z) - MinDepthMeters;
    }
}
