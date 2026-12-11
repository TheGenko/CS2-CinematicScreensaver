using Colossal.Logging;

namespace CinematicScreensaver
{
    /// <summary>
    /// Provides the mod's logger.
    /// </summary>
    /// <remarks>
    /// The game writes it to <c>Logs/CinematicScreensaver.log</c> in the user data folder. Errors are not shown as
    /// in-game popups, because a cosmetic mod should never interrupt the player.
    /// </remarks>
    internal static class ModLog
    {
        /// <summary>Gets the logger shared by all parts of the mod.</summary>
        public static ILog Logger { get; } = LogManager.GetLogger(ModInfo.Id).SetShowsErrorsInUI(false);
    }
}
