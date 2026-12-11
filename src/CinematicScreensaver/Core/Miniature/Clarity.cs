using System;

namespace CinematicScreensaver.Core.Miniature
{
    /// <summary>
    /// Local contrast for the miniature look: crisp detail sets the sharp area further apart from the blur.
    /// </summary>
    /// <remarks>
    /// Clarity changes brightness only and keeps each pixel's color ratios, so the game's color grading (which
    /// follows daytime and weather) stays untouched. Global saturation or contrast boosts would amplify its warm tint.
    /// </remarks>
    public readonly struct Clarity
    {
        /// <summary>
        /// Creates a clarity.
        /// </summary>
        /// <param name="amount">
        /// Amount of local contrast added to fine and medium detail, from 0 (none) to 1 (strongest); clamped.
        /// </param>
        public Clarity(float amount)
        {
            Amount = float.IsNaN(amount) ? 0f : Math.Max(0f, Math.Min(1f, amount));
        }

        /// <summary>Gets a clarity that leaves the image unchanged.</summary>
        public static Clarity None => new Clarity(0f);

        /// <summary>Gets the amount of local contrast, from 0 to 1.</summary>
        public float Amount { get; }

        /// <summary>Gets whether the clarity leaves the image unchanged.</summary>
        public bool IsNone => Amount == 0f;
    }
}
