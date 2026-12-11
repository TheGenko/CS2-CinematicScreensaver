namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Tells how high the ground is anywhere in the world, so shots keep the camera above it.
    /// </summary>
    public interface IGroundHeightProbe
    {
        /// <summary>
        /// Returns the height of the surface below a point: the terrain, or the water surface where it is higher.
        /// </summary>
        /// <param name="x">The world X coordinate in meters.</param>
        /// <param name="z">The world Z coordinate in meters.</param>
        /// <returns>The surface height in meters.</returns>
        float GetGroundHeight(float x, float z);
    }
}
