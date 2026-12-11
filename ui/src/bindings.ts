/**
 * Bindings shared with the C# side.
 *
 * The names must match src/CinematicScreensaver/UI/BindingNames.cs. Value bindings deliver state from C#;
 * the functions at the bottom send user actions back. The fallback values are only shown for the brief moment
 * before C# has published the real values.
 *
 * The panel's controls are described entirely by C# (labels, value, default, limits, unit), so the UI module draws
 * them without knowing which setting a control belongs to.
 */
import { bindValue, trigger } from "cs2/api";
import mod from "mod.json";

const group = mod.id;

/** The parts every control of the panel has. */
interface ControlBase {
  /** Identifies the control when it is changed or reset. */
  id: string;
  labelKey: string;
  tooltipKey: string | null;
  /** A hint shown with the control while it applies, e.g. why a shot type is skipped. */
  hintKey: string | null;
  /** Whether the control's value is its default; for groups, whether everything in them is. */
  isDefault: boolean;
  /** Controls shown below this one: the settings of a checkbox (only while ticked) or the content of a group. */
  children: Control[];
}

/** A checkbox. */
export interface ToggleControl extends ControlBase {
  kind: "toggle";
  value: boolean;
}

/** A slider. Value and limits are in the displayed unit. */
export interface SliderControl extends ControlBase {
  kind: "slider";
  value: number;
  min: number;
  max: number;
  /** Decimal places the slider offers; 0 for whole numbers. */
  fractionDigits: number;
  /** Localization key of the unit, shown after the label, or null for a plain number. */
  unitKey: string | null;
}

/** One value of a dropdown. */
export interface ChoiceOption {
  value: number;
  labelKey: string;
}

/** A dropdown. */
export interface ChoiceControl extends ControlBase {
  kind: "choice";
  value: number;
  options: ChoiceOption[];
}

/** A collapsible group of controls. */
export interface GroupControl extends ControlBase {
  kind: "group";
}

/** The entry of a visual style with all its settings. */
export interface StyleControl extends ControlBase {
  kind: "style";
  /** Numeric value of the C# VisualStyle enum. */
  style: number;
  activeInGame: boolean;
  activeInScreensaver: boolean;
}

/** Any control of the panel. */
export type Control = ToggleControl | SliderControl | ChoiceControl | GroupControl | StyleControl;

/** The reset state of a field on the mod's options page. */
export interface OptionReset {
  /** The field's path, which the game also uses as the field's id. */
  path: string;
  isDefault: boolean;
}

/** Identifier of the control that chooses the visual style of the game. */
export const styleInGameControlId = "style.inGame";

export const canStartScreensaver$ = bindValue<boolean>(group, "canStartScreensaver", false);
/** Whether every setting of the panel is at its default, so resetting the panel would change nothing. */
export const panelAtDefault$ = bindValue<boolean>(group, "panelAtDefault", true);
export const screensaverControls$ = bindValue<Control[]>(group, "screensaverControls", []);
export const shotTypeControls$ = bindValue<Control[]>(group, "shotTypeControls", []);
export const styleSelectionControls$ = bindValue<Control[]>(group, "styleSelectionControls", []);
export const styleControls$ = bindValue<StyleControl[]>(group, "styleControls", []);
export const optionResets$ = bindValue<OptionReset[]>(group, "optionResets", []);

export const setToggle = (id: string, value: boolean) => trigger(group, "setToggle", id, value);
export const setNumber = (id: string, value: number) => trigger(group, "setNumber", id, value);
export const setChoice = (id: string, value: number) => trigger(group, "setChoice", id, value);
export const resetControl = (id: string) => trigger(group, "resetControl", id);
export const startScreensaver = () => trigger(group, "startScreensaver");
export const resetToDefaults = () => trigger(group, "resetToDefaults");
export const resetOption = (path: string) => trigger(group, "resetOption", path);
