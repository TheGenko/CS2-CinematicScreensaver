namespace CinematicScreensaver.Core.Screensaver.Shots
{
    /// <summary>
    /// Perspective rules shared by the shots.
    /// </summary>
    public static class ShotPerspective
    {
        /// <summary>
        /// The range of pitches shots are drawn from: an oblique view that shows facades and roofs at once and suits
        /// the miniature look best. Without the miniature mode, flyovers may look flatter.
        /// </summary>
        public static readonly FloatRange PitchDegrees = new FloatRange(30f, 50f);
    }
}
