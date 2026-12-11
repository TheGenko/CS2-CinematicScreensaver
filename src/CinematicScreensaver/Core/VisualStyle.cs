namespace CinematicScreensaver.Core
{
    /// <summary>
    /// The looks the mod can give the image. One style is chosen for the screensaver and one for the game; styles are
    /// never combined.
    /// </summary>
    /// <remarks>
    /// The numeric values are stored in the settings file and identify styles in the UI module. Append new values at
    /// the end and never renumber existing ones.
    /// </remarks>
    public enum VisualStyle
    {
        /// <summary>The game's own image, unchanged.</summary>
        None = 0,

        /// <summary>The city looks like a photo of a model: tilt-shift blur, long lens, clarity, clear air.</summary>
        Miniature = 1,
    }
}
