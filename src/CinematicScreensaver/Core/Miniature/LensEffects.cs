using System;

namespace CinematicScreensaver.Core.Miniature
{
    /// <summary>
    /// Imperfections of a real camera lens that make a picture read as a close-up photo: darker image corners
    /// (vignetting) and out-of-focus highlights that bloom into bright discs (bokeh).
    /// </summary>
    public readonly struct LensEffects
    {
        /// <summary>
        /// Creates lens effects.
        /// </summary>
        /// <param name="vignette">
        /// How much the image corners are darkened, from 0 (not at all) to 1 (black corners); clamped.
        /// </param>
        /// <param name="highlightBoost">
        /// How strongly bright spots dominate the blur, from 0 (like any other pixel) to 1 (strongest); clamped.
        /// </param>
        public LensEffects(float vignette, float highlightBoost)
        {
            Vignette = Clamp01(vignette);
            HighlightBoost = Clamp01(highlightBoost);
        }

        /// <summary>Gets lens effects that leave the image unchanged.</summary>
        public static LensEffects None => new LensEffects(0f, 0f);

        /// <summary>Gets how much the image corners are darkened, from 0 to 1.</summary>
        public float Vignette { get; }

        /// <summary>Gets how strongly bright spots dominate the blur, from 0 to 1.</summary>
        public float HighlightBoost { get; }

        /// <summary>Gets whether the effects leave the image unchanged.</summary>
        public bool IsNone => Vignette == 0f && HighlightBoost == 0f;

        private static float Clamp01(float value) =>
            float.IsNaN(value) ? 0f : Math.Max(0f, Math.Min(1f, value));
    }
}
