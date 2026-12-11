using System;
using CinematicScreensaver.Core.Miniature;
using Game.Rendering;
using Game.Rendering.CinematicCamera;

namespace CinematicScreensaver.Rendering
{
    /// <summary>
    /// Writes the miniature lens into photo mode's own lens settings and puts their previous values back.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Photo mode exposes its settings as a public property list, the same one its panel uses. Writing a value through
    /// a property enables the setting and applies it to photo mode's camera, so the user sees and can change it there.
    /// </para>
    /// <para>
    /// If a property is missing, e.g. after a game update, the handover is disabled with a warning; the rest of the
    /// miniature mode keeps working.
    /// </para>
    /// </remarks>
    internal sealed class PhotoModeLensSettings
    {
        // The ids photo mode derives from the members its lens properties are bound to.
        private const string FocalLengthPropertyId = "PhotoModeRenderSystem.focalLength";
        private const string HorizontalShiftPropertyId = "PhotoModeRenderSystem.lensShift/x";
        private const string VerticalShiftPropertyId = "PhotoModeRenderSystem.lensShift/y";
        private const string BladeCountPropertyId = "PhotoModeRenderSystem.bladeCount";

        private const int FocalLengthIndex = 0;
        private const int HorizontalShiftIndex = 1;
        private const int VerticalShiftIndex = 2;
        private const int BladeCountIndex = 3;
        private const int PropertyCount = 4;

        private static readonly string[] s_PropertyIds =
        {
            FocalLengthPropertyId,
            HorizontalShiftPropertyId,
            VerticalShiftPropertyId,
            BladeCountPropertyId,
        };

        private readonly PhotoModeRenderSystem m_PhotoMode;
        private readonly PhotoModeProperty[] m_Properties = new PhotoModeProperty[PropertyCount];
        private readonly float[] m_OriginalValues = new float[PropertyCount];
        private readonly bool[] m_OriginalEnabledStates = new bool[PropertyCount];
        private bool m_IsLookupDone;
        private bool m_IsAvailable;
        private bool m_HasOriginals;

        /// <summary>
        /// Creates the lens settings access for the given photo mode system.
        /// </summary>
        /// <param name="photoMode">The game's photo mode system.</param>
        public PhotoModeLensSettings(PhotoModeRenderSystem photoMode)
        {
            m_PhotoMode = photoMode;
        }

        /// <summary>
        /// Remembers photo mode's lens settings and sets them to the miniature lens.
        /// </summary>
        /// <param name="lens">The focal length and lens shift to write.</param>
        /// <param name="apertureBladeCount">
        /// The aperture blade count to write, so photo mode's own depth of field has the same bokeh shape.
        /// </param>
        /// <returns><c>true</c> if the settings were written.</returns>
        public bool TrySeed(MiniatureLens lens, int apertureBladeCount)
        {
            if (!LookUpProperties())
            {
                return false;
            }

            try
            {
                for (int i = 0; i < PropertyCount; i++)
                {
                    m_OriginalValues[i] = m_Properties[i].getValue();
                    m_OriginalEnabledStates[i] = m_Properties[i].isEnabled();
                }

                m_HasOriginals = true;

                // Photo mode converts the focal length to a field of view on its own sensor size.
                m_Properties[FocalLengthIndex].setValue(lens.FocalLengthMillimeters);
                m_Properties[HorizontalShiftIndex].setValue(lens.HorizontalShift);
                m_Properties[VerticalShiftIndex].setValue(lens.VerticalShift);
                m_Properties[BladeCountIndex].setValue(apertureBladeCount);
                return true;
            }
            catch (Exception exception)
            {
                Disable(exception);
                return false;
            }
        }

        /// <summary>
        /// Puts back the lens settings photo mode had before <see cref="TrySeed"/>. Does nothing if nothing was seeded.
        /// </summary>
        /// <remarks>
        /// A setting that was not enabled before takes its value from the game camera's lens as it is at this moment,
        /// so the miniature lens must not be on the game camera when this is called.
        /// </remarks>
        /// <returns><c>true</c> if settings were restored.</returns>
        public bool Restore()
        {
            if (!m_HasOriginals)
            {
                return false;
            }

            m_HasOriginals = false;
            try
            {
                // Writing a value enables the setting, so its previous state is set afterwards. The two lens shift
                // properties share one setting; each restores its own component.
                for (int i = 0; i < PropertyCount; i++)
                {
                    m_Properties[i].setValue(m_OriginalValues[i]);
                    m_Properties[i].setEnabled(m_OriginalEnabledStates[i]);
                }

                return true;
            }
            catch (Exception exception)
            {
                Disable(exception);
                return false;
            }
        }

        /// <summary>
        /// Forgets the cached properties and any remembered values. Photo mode rebuilds its property list and resets
        /// its lens settings whenever a game is loaded.
        /// </summary>
        public void Reset()
        {
            Array.Clear(m_Properties, 0, PropertyCount);
            m_IsLookupDone = false;
            m_IsAvailable = false;
            m_HasOriginals = false;
        }

        private bool LookUpProperties()
        {
            if (m_IsLookupDone)
            {
                return m_IsAvailable;
            }

            m_IsLookupDone = true;
            for (int i = 0; i < PropertyCount; i++)
            {
                if (!TryGetProperty(s_PropertyIds[i], out PhotoModeProperty property))
                {
                    ModLog.Logger.WarnFormat(
                        "Photo mode has no usable lens property '{0}'; the miniature lens is not handed to photo mode.",
                        s_PropertyIds[i]);
                    return false;
                }

                m_Properties[i] = property;
            }

            m_IsAvailable = true;
            return true;
        }

        private bool TryGetProperty(string id, out PhotoModeProperty property)
        {
            if (m_PhotoMode.photoModeProperties != null &&
                m_PhotoMode.photoModeProperties.TryGetValue(id, out property) &&
                property != null &&
                property.getValue != null &&
                property.setValue != null &&
                property.isEnabled != null &&
                property.setEnabled != null)
            {
                return true;
            }

            property = null!;
            return false;
        }

        private void Disable(Exception exception)
        {
            // A game update may have changed how the properties behave. Stop touching them until the next load.
            ModLog.Logger.Error(
                exception, "Photo mode lens settings failed; the miniature lens is no longer handed to photo mode.");
            m_IsLookupDone = true;
            m_IsAvailable = false;
            m_HasOriginals = false;
        }
    }
}
