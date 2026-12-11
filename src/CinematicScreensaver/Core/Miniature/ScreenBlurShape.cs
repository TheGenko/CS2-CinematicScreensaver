using System;

namespace CinematicScreensaver.Core.Miniature
{
    /// <summary>
    /// The shape of the screen-space tilt-shift blur: a sharp horizontal band, with a lens blur that grows linearly
    /// from each edge of the band to the top and bottom edge of the image.
    /// </summary>
    /// <remarks>
    /// <para>
    /// With the camera tilted down, the top of the image shows what lies behind the focal plane (the background) and
    /// the bottom what lies in front of it (the foreground). The two sides can be blurred differently.
    /// </para>
    /// <para>
    /// Strengths are fractions of the largest blur radius the renderer uses. Vertical positions are fractions of the
    /// image height, counted from the bottom edge. The band is always kept inside the image with room for a blur
    /// ramp on both sides, so a blur never starts abruptly at an image edge.
    /// </para>
    /// </remarks>
    public readonly struct ScreenBlurShape
    {
        /// <summary>Largest height of the sharp band, as a fraction of the image height.</summary>
        public const float MaxBandHeight = 0.5f;

        /// <summary>
        /// Smallest height of the blur ramp between the band and either image edge, as a fraction of the image height.
        /// Keeps the blur from jumping to full strength right at the band's edge.
        /// </summary>
        public const float MinRampHeight = 0.1f;

        /// <summary>Number of aperture blades used when the given count is too small to form a polygon.</summary>
        public const int MinApertureBladeCount = 3;

        private const float HalfOf = 0.5f;

        /// <summary>
        /// Creates a shape.
        /// </summary>
        /// <param name="bandCenter">
        /// Vertical center of the sharp band, from the bottom edge; moved inwards if the band and its ramps do not fit.
        /// </param>
        /// <param name="bandHeight">Height of the sharp band; clamped to 0 to <see cref="MaxBandHeight"/>.</param>
        /// <param name="backgroundStrength">Blur at the top edge, from 0 (none) to 1 (largest radius); clamped.</param>
        /// <param name="foregroundStrength">Blur at the bottom edge, from 0 (none) to 1 (largest radius); clamped.</param>
        /// <param name="apertureBladeCount">
        /// Number of aperture blades, which shapes out-of-focus highlights; at least <see cref="MinApertureBladeCount"/>.
        /// </param>
        public ScreenBlurShape(
            float bandCenter,
            float bandHeight,
            float backgroundStrength,
            float foregroundStrength,
            int apertureBladeCount)
        {
            BandHalfHeight = Clamp(bandHeight, 0f, MaxBandHeight) * HalfOf;
            BandCenter = Clamp(bandCenter, BandHalfHeight + MinRampHeight, 1f - BandHalfHeight - MinRampHeight);
            BackgroundStrength = Clamp(backgroundStrength, 0f, 1f);
            ForegroundStrength = Clamp(foregroundStrength, 0f, 1f);
            ApertureBladeCount = Math.Max(MinApertureBladeCount, apertureBladeCount);
        }

        /// <summary>Gets a shape without any blur.</summary>
        public static ScreenBlurShape None => new ScreenBlurShape(HalfOf, 0f, 0f, 0f, MinApertureBladeCount);

        /// <summary>Gets the vertical center of the sharp band, as a fraction of the image height from the bottom.</summary>
        public float BandCenter { get; }

        /// <summary>Gets half the height of the sharp band, as a fraction of the image height.</summary>
        public float BandHalfHeight { get; }

        /// <summary>Gets the blur at the top edge (behind the focal plane), from 0 to 1.</summary>
        public float BackgroundStrength { get; }

        /// <summary>Gets the blur at the bottom edge (in front of the focal plane), from 0 to 1.</summary>
        public float ForegroundStrength { get; }

        /// <summary>Gets the number of aperture blades.</summary>
        public int ApertureBladeCount { get; }

        /// <summary>Gets whether the shape blurs anything at all.</summary>
        public bool IsVisible => BackgroundStrength > 0f || ForegroundStrength > 0f;

        /// <summary>
        /// Gets the height over which the blur grows from the band's upper edge to the top of the image, as a fraction
        /// of the image height. Never below <see cref="MinRampHeight"/>.
        /// </summary>
        public float BackgroundRampHeight => 1f - (BandCenter + BandHalfHeight);

        /// <summary>
        /// Gets the height over which the blur grows from the band's lower edge to the bottom of the image, as a
        /// fraction of the image height. Never below <see cref="MinRampHeight"/>.
        /// </summary>
        public float ForegroundRampHeight => BandCenter - BandHalfHeight;

        /// <summary>
        /// Creates the shape for the user's settings.
        /// </summary>
        /// <param name="strength">Overall blur strength, from 0 to 1; the background side gets all of it.</param>
        /// <param name="foregroundShare">The foreground's blur as a fraction of the background's, from 0 to 1.</param>
        /// <param name="bandCenter">Vertical center of the sharp band, as a fraction of the image height from the bottom.</param>
        /// <param name="bandHeight">Height of the sharp band, as a fraction of the image height.</param>
        /// <param name="apertureBladeCount">Number of aperture blades.</param>
        /// <returns>The shape.</returns>
        public static ScreenBlurShape Create(
            float strength,
            float foregroundShare,
            float bandCenter,
            float bandHeight,
            int apertureBladeCount)
        {
            float background = Clamp(strength, 0f, 1f);
            return new ScreenBlurShape(
                bandCenter, bandHeight, background, background * Clamp(foregroundShare, 0f, 1f), apertureBladeCount);
        }

        private static float Clamp(float value, float min, float max) =>
            float.IsNaN(value) ? min : Math.Max(min, Math.Min(max, value));
    }
}
