using CinematicScreensaver.Core.Screensaver.Shots;
using Game.Simulation;
using Unity.Jobs;
using Unity.Mathematics;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Reads the height of the terrain and the water surface from the game's simulation data.
    /// </summary>
    /// <remarks>
    /// Samples the same data the game's cinematic camera samples every frame to stay above ground. Called while a shot
    /// is planned, and once per frame by a follow shot to tell whether its subject has gone underground.
    /// </remarks>
    internal sealed class GroundHeightProbe : IGroundHeightProbe
    {
        private readonly TerrainSystem m_TerrainSystem;
        private readonly WaterSystem m_WaterSystem;

        /// <summary>
        /// Creates the probe.
        /// </summary>
        /// <param name="terrainSystem">The game's terrain system.</param>
        /// <param name="waterSystem">The game's water system.</param>
        public GroundHeightProbe(TerrainSystem terrainSystem, WaterSystem waterSystem)
        {
            m_TerrainSystem = terrainSystem;
            m_WaterSystem = waterSystem;
        }

        /// <inheritdoc />
        public float GetGroundHeight(float x, float z)
        {
            TerrainHeightData terrain = m_TerrainSystem.GetHeightData();
            if (!terrain.isCreated)
            {
                return 0f;
            }

            var position = new float3(x, 0f, z);
            if (m_WaterSystem.Loaded)
            {
                // The water surface is written by jobs; wait for them before reading on the main thread.
                WaterSurfaceData<SurfaceWater> water = m_WaterSystem.GetSurfaceData(out JobHandle dependency);
                dependency.Complete();
                if (water.isCreated)
                {
                    return WaterUtils.SampleHeight(ref water, ref terrain, position);
                }
            }

            return TerrainUtils.SampleHeight(ref terrain, position);
        }
    }
}
