namespace CinematicScreensaver.UI
{
    /// <summary>
    /// Names of the bindings shared with the UI module.
    /// </summary>
    /// <remarks>
    /// The UI module refers to the same names in <c>ui/src/bindings.ts</c>. Keep both files in sync.
    /// Value bindings push state to the UI; triggers carry user actions back to C#.
    /// </remarks>
    internal static class BindingNames
    {
        /// <summary>The binding group, shared by all bindings of the mod.</summary>
        public const string Group = ModInfo.Id;

        /// <summary>Value: whether the screensaver can be started.</summary>
        public const string CanStartScreensaver = "canStartScreensaver";

        /// <summary>Value: whether every setting of the panel is at its default.</summary>
        public const string PanelAtDefault = "panelAtDefault";

        /// <summary>Value: the controls of the general screensaver settings.</summary>
        public const string ScreensaverControls = "screensaverControls";

        /// <summary>Value: one control per shot type, with its settings below it.</summary>
        public const string ShotTypeControls = "shotTypeControls";

        /// <summary>Value: the controls that choose the visual style for the game and for the screensaver.</summary>
        public const string StyleSelectionControls = "styleSelectionControls";

        /// <summary>Value: one control per visual style, with all its settings below it.</summary>
        public const string StyleControls = "styleControls";

        /// <summary>Trigger: ticks or unticks a checkbox. Arguments: control identifier, value.</summary>
        public const string SetToggle = "setToggle";

        /// <summary>Trigger: sets a slider. Arguments: control identifier, value in the displayed unit.</summary>
        public const string SetNumber = "setNumber";

        /// <summary>Trigger: chooses a dropdown value. Arguments: control identifier, value.</summary>
        public const string SetChoice = "setChoice";

        /// <summary>Trigger: resets a control, or everything in a group. Argument: control identifier.</summary>
        public const string ResetControl = "resetControl";

        /// <summary>Trigger: starts the screensaver.</summary>
        public const string StartScreensaver = "startScreensaver";

        /// <summary>Trigger: resets all settings of the panel to their defaults.</summary>
        public const string ResetToDefaults = "resetToDefaults";

        /// <summary>Value: the options page fields that have a reset button, and whether each is at its default.</summary>
        public const string OptionResets = "optionResets";

        /// <summary>Trigger: resets a field of the options page. Argument: the field's path on the options page.</summary>
        public const string ResetOption = "resetOption";
    }
}
