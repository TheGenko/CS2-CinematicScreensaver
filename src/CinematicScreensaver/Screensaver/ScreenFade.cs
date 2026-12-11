using System;
using CinematicScreensaver.Core.Screensaver;
using Game.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace CinematicScreensaver.Screensaver
{
    /// <summary>
    /// Fades the rendered image to black through a color adjustments volume that belongs to the mod alone.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The volume overrides only the color filter, with black. Raising its weight blends the game's own color filter
    /// towards black, so the game's color grading is kept at every step of the fade. The interface is hidden during
    /// the screensaver, so only the rendered image needs to fade.
    /// </para>
    /// <para>
    /// A weight of zero leaves the image untouched; no game state is modified.
    /// </para>
    /// </remarks>
    internal sealed class ScreenFade : IDisposable
    {
        /// <summary>
        /// Above every volume the game blends in during play, including photo mode (2000) and water (5000), so nothing
        /// can brighten the black screen; below the debug volumes (10000).
        /// </summary>
        private const int VolumePriority = 9000;

        private const string VolumeName = ModInfo.Id + "FadeVolume";

        private const float ClearWeight = 0f;

        private readonly Volume m_Volume;

        /// <summary>
        /// Creates the fade volume with the image untouched.
        /// </summary>
        public ScreenFade()
        {
            m_Volume = VolumeHelper.CreateVolume(VolumeName, VolumePriority);
            m_Volume.weight = ClearWeight;

            ColorAdjustments? colorAdjustments = null;
            VolumeHelper.GetOrCreateVolumeComponent(m_Volume, ref colorAdjustments);
            if (colorAdjustments == null)
            {
                throw new InvalidOperationException("The color adjustments component could not be created.");
            }

            colorAdjustments.SetAllOverridesTo(false);
            colorAdjustments.colorFilter.Override(Color.black);
        }

        /// <summary>
        /// Darkens the image.
        /// </summary>
        /// <param name="fadeLevel">0 for the unchanged image, 1 for black.</param>
        public void SetLevel(float fadeLevel)
        {
            // Destroyed by the game during shutdown; Unity's null check detects that.
            if (m_Volume != null)
            {
                m_Volume.weight = FadeCurve.ToLightReduction(fadeLevel);
            }
        }

        /// <summary>
        /// Shows the unchanged image at once.
        /// </summary>
        public void Clear()
        {
            if (m_Volume != null)
            {
                m_Volume.weight = ClearWeight;
            }
        }

        /// <summary>
        /// Destroys the fade volume.
        /// </summary>
        public void Dispose()
        {
            if (m_Volume != null)
            {
                VolumeHelper.DestroyVolume(m_Volume);
            }
        }
    }
}
