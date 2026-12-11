using Game.Rendering;
using Game.Rendering.CinematicCamera;

namespace CinematicScreensaver.Rendering
{
    /// <summary>
    /// Tells whether photo mode is in use and whether the user has set up depth of field by hand there.
    /// </summary>
    /// <remarks>
    /// Photo mode exposes its settings as a public property list. Its depth-of-field mode counts as set by hand once
    /// the user ticks its checkbox, which enables that override in photo mode's own volume.
    /// </remarks>
    internal sealed class PhotoModeProbe
    {
        /// <summary>The id photo mode derives for its depth-of-field mode property from the bound member.</summary>
        private const string FocusModePropertyId = "DepthOfField.focusMode";

        private readonly PhotoModeRenderSystem m_PhotoMode;
        private PhotoModeProperty? m_FocusModeProperty;
        private bool m_IsLookupDone;

        /// <summary>
        /// Creates a probe for the given photo mode system.
        /// </summary>
        /// <param name="photoMode">The game's photo mode system.</param>
        public PhotoModeProbe(PhotoModeRenderSystem photoMode)
        {
            m_PhotoMode = photoMode;
        }

        /// <summary>
        /// Returns whether photo mode is open or blending in or out.
        /// </summary>
        /// <returns><c>true</c> while photo mode affects the image.</returns>
        public bool IsPhotoModeActive() => m_PhotoMode.Enabled;

        /// <summary>
        /// Returns whether photo mode is in use and its depth of field is set up by hand.
        /// </summary>
        /// <returns><c>true</c> if the user's photo mode settings should determine the depth of field.</returns>
        public bool IsManualDepthOfFieldActive()
        {
            // The system is enabled while photo mode is active and while blending to or from it.
            if (!IsPhotoModeActive())
            {
                return false;
            }

            PhotoModeProperty? property = GetFocusModeProperty();
            return property?.isEnabled != null && property.isEnabled();
        }

        /// <summary>
        /// Forgets the cached property. Photo mode rebuilds its property list whenever a game is loaded.
        /// </summary>
        public void Reset()
        {
            m_FocusModeProperty = null;
            m_IsLookupDone = false;
        }

        private PhotoModeProperty? GetFocusModeProperty()
        {
            if (m_IsLookupDone)
            {
                return m_FocusModeProperty;
            }

            m_IsLookupDone = true;
            if (m_PhotoMode.photoModeProperties != null &&
                m_PhotoMode.photoModeProperties.TryGetValue(FocusModePropertyId, out PhotoModeProperty property))
            {
                m_FocusModeProperty = property;
            }
            else
            {
                ModLog.Logger.WarnFormat(
                    "Photo mode has no property '{0}'; manual photo mode depth of field cannot be detected.",
                    FocusModePropertyId);
            }

            return m_FocusModeProperty;
        }
    }
}
