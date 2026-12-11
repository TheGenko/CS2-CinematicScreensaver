/**
 * Typed access to the game's bare checkbox, the box that the game's toggle field draws at the right end of its row.
 *
 * Not part of the public cs2/ui API; taken from the game's internal module registry (verified against game version
 * 1.7.0f1).
 */
import { getModule } from "cs2/modding";
import { ComponentType } from "react";

const CHECKBOX_MODULE = "game-ui/common/input/toggle/checkbox/checkbox.tsx";

/** Props of the game's checkbox. */
export interface CheckboxProps {
  checked: boolean;
  disabled?: boolean;
  className?: string;
  /** Called with the new state when the box is clicked or activated with the gamepad. */
  onChange: (checked: boolean) => void;
}

/** A checkbox in the game's style, without a label. */
export const Checkbox: ComponentType<CheckboxProps> = getModule(CHECKBOX_MODULE, "Checkbox");
