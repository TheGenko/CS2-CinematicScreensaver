using System;

namespace CinematicScreensaver.Core.Screensaver
{
    /// <summary>
    /// Converts a fade level into the darkening applied to the rendered image.
    /// </summary>
    /// <remarks>
    /// The fade darkens the image by scaling its light linearly, before the game's tone mapping. The eye perceives
    /// linear light roughly through a power curve, so scaling the light linearly would keep the image bright for most
    /// of the fade and drop to black at the end. Applying the display gamma makes the fade look even.
    /// </remarks>
    public static class FadeCurve
    {
        /// <summary>The usual display gamma, which approximates the eye's response to linear light.</summary>
        public const double DisplayGamma = 2.2d;

        /// <summary>
        /// Returns how much of the image's light to take away for a fade level.
        /// </summary>
        /// <param name="fadeLevel">0 for the unchanged image, 1 for black; values outside are limited.</param>
        /// <returns>The share of light removed, from 0 (none) to 1 (all).</returns>
        public static float ToLightReduction(float fadeLevel)
        {
            float level = fadeLevel < 0f ? 0f : fadeLevel > 1f ? 1f : fadeLevel;
            double remainingBrightness = Math.Pow(1d - level, DisplayGamma);
            return (float)(1d - remainingBrightness);
        }
    }
}
