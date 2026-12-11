using System;
using CinematicScreensaver.Core.Miniature;
using Game.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace CinematicScreensaver.Rendering
{
    /// <summary>
    /// Thins out the atmospheric haze through a fog volume that belongs to the mod alone.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The game's weather sets the fog's mean free path in its climate volume. The mod reads it every frame and blends
    /// its own volume on top with a lengthened path, so the reduction follows the weather. Whether fog is rendered at
    /// all stays with the game's fog quality option.
    /// </para>
    /// <para>
    /// Releasing sets the volume's weight to zero; no game state is modified. Fog set up in photo mode still wins.
    /// </para>
    /// </remarks>
    internal sealed class HazeOverride : IDisposable
    {
        /// <summary>Above the game's climate volume (50), below the photo mode volume (2000).</summary>
        private const int VolumePriority = 1000;

        /// <summary>The mean free path the game itself assumes when its climate volume does not set one.</summary>
        private const float GameDefaultMeanFreePathMeters = 8000f;

        private const string VolumeName = ModInfo.Id + "HazeVolume";

        private const float ReleasedWeight = 0f;
        private const float AppliedWeight = 1f;

        private readonly Volume m_Volume;
        private readonly Fog m_Fog;

        /// <summary>
        /// Creates the override volume in its released state.
        /// </summary>
        public HazeOverride()
        {
            m_Volume = VolumeHelper.CreateVolume(VolumeName, VolumePriority);
            m_Volume.weight = ReleasedWeight;

            Fog? fog = null;
            VolumeHelper.GetOrCreateVolumeComponent(m_Volume, ref fog);
            m_Fog = fog ?? throw new InvalidOperationException("The fog component could not be created.");

            // The helper also overrides the quality level of components that have one; for fog that would change the
            // volumetric fog quality. Own the mean free path only.
            m_Fog.SetAllOverridesTo(false);
            m_Fog.meanFreePath.overrideState = true;
        }

        /// <summary>Gets whether the override currently thins out the haze.</summary>
        public bool IsApplied { get; private set; }

        /// <summary>
        /// Thins out the game's current fog.
        /// </summary>
        /// <param name="climateVolume">The game's climate volume, which holds the weather's fog; may be <c>null</c>.</param>
        /// <param name="reductionFraction">How much of the fog to remove, from 0 to 1.</param>
        public void Apply(Volume? climateVolume, float reductionFraction)
        {
            if (m_Volume == null)
            {
                // Destroyed by the game during shutdown.
                return;
            }

            m_Fog.meanFreePath.value =
                HazeReduction.MeanFreePathMeters(ReadGameMeanFreePath(climateVolume), reductionFraction);
            m_Volume.weight = AppliedWeight;
            IsApplied = true;
        }

        /// <summary>
        /// Hands the fog back to the game.
        /// </summary>
        public void Release()
        {
            if (m_Volume != null)
            {
                m_Volume.weight = ReleasedWeight;
            }

            IsApplied = false;
        }

        /// <summary>
        /// Destroys the override volume.
        /// </summary>
        public void Dispose()
        {
            IsApplied = false;

            // The game destroys all volumes created through its helper when it shuts down; Unity's null check
            // detects that.
            if (m_Volume != null)
            {
                VolumeHelper.DestroyVolume(m_Volume);
            }
        }

        private static float ReadGameMeanFreePath(Volume? climateVolume)
        {
            if (climateVolume != null
                && climateVolume.profile != null
                && climateVolume.profile.TryGet(out Fog fog)
                && fog.meanFreePath.overrideState)
            {
                return fog.meanFreePath.value;
            }

            return GameDefaultMeanFreePathMeters;
        }
    }
}
