/**
 * Typed access to form controls of the game's own UI.
 *
 * The public cs2/ui API has no slider, toggle, dropdown field or collapsible group, so these are taken from the game's
 * internal module registry (the editor's field widgets, which many mods use). Internal modules may change with game
 * updates; keeping such lookups in the `game-ui` folder limits the blast radius to one place. The prop types below
 * describe the subset of props we rely on (verified against game version 1.7.0f1).
 */
import { getModule } from "cs2/modding";
import { LocalizedStringElement } from "localization/localized-string";
import { ComponentType, ReactNode } from "react";

const FIELDS_MODULE = "game-ui/editor/widgets/fields/number-slider-field.tsx";
const TOGGLE_MODULE = "game-ui/editor/widgets/fields/toggle-field.tsx";
const ENUM_MODULE = "game-ui/editor/widgets/fields/enum-field.tsx";
const GROUP_MODULE = "game-ui/editor/widgets/group/editor-group.tsx";

/** Props of the game's integer slider field. */
export interface IntSliderFieldProps {
  label: ReactNode;
  value: number;
  min: number;
  max: number;
  disabled?: boolean;
  /** Rendered by the game's localization renderer, so it must be a localization element, not a string. */
  tooltip?: LocalizedStringElement;
  onChange: (value: number) => void;
}

/** Props of the game's decimal slider field. */
export interface FloatSliderFieldProps extends IntSliderFieldProps {
  /** Decimal places the value is rounded to; the game's default is 3. */
  fractionDigits?: number;
}

/** Props of the game's toggle (checkbox) field. */
export interface ToggleFieldProps {
  label: ReactNode;
  value: boolean;
  disabled?: boolean;
  /** Rendered by the game's localization renderer, so it must be a localization element, not a string. */
  tooltip?: LocalizedStringElement;
  onChange: (value: boolean) => void;
}

/** One entry of the game's dropdown field. */
export interface EnumMember {
  value: number;
  /** Rendered by the game's localization renderer, so it must be a localization element, not a string. */
  displayName: LocalizedStringElement;
}

/** Props of the game's dropdown field, a labelled row with a dropdown. */
export interface EnumFieldProps {
  label: ReactNode;
  value: number;
  enumMembers: EnumMember[];
  disabled?: boolean;
  /** Rendered by the game's localization renderer, so it must be a localization element, not a string. */
  tooltip?: LocalizedStringElement;
  onChange: (value: number) => void;
}

/** Props of the game's collapsible group, a header row with an arrow above its content. */
export interface ExpandableEditorGroupProps {
  label: ReactNode;
  expanded: boolean;
  /** Rendered by the game's localization renderer, so it must be a localization element, not a string. */
  tooltip?: LocalizedStringElement;
  onExpandedChange: (expanded: boolean) => void;
  children?: ReactNode;
}

/** A labelled integer slider in the game's style. */
export const IntSliderField: ComponentType<IntSliderFieldProps> = getModule(FIELDS_MODULE, "IntSliderField");

/** A labelled decimal slider in the game's style. */
export const FloatSliderField: ComponentType<FloatSliderFieldProps> = getModule(FIELDS_MODULE, "FloatSliderField");

/** A labelled checkbox in the game's style. */
export const ToggleField: ComponentType<ToggleFieldProps> = getModule(TOGGLE_MODULE, "ToggleField");

/** A labelled dropdown in the game's style. */
export const EnumField: ComponentType<EnumFieldProps> = getModule(ENUM_MODULE, "EnumField");

/** A collapsible group in the game's style. */
export const ExpandableEditorGroup: ComponentType<ExpandableEditorGroupProps> = getModule(
  GROUP_MODULE,
  "ExpandableEditorGroup",
);
