/**
 * The field component of the game's options pages.
 *
 * Every field the game generates for a settings page (toggles, sliders, dropdowns) is drawn through this component, so
 * extending it is the one place to add something to the fields of the mod's options page. Not part of the public
 * cs2/ui API (verified against game version 1.7.0f1).
 */
import { ReactNode } from "react";

/** The module that exports the field component. */
export const OPTION_FIELD_MODULE = "game-ui/menu/widgets/field/field.tsx";

/** The export name of the field component. */
export const OPTION_FIELD_EXPORT = "OptionField";

/** Props of the game's option field that we rely on. */
export interface OptionFieldProps {
  /** The field's path, e.g. "Mod.Id.ModSettings.Property"; not set for every field. */
  id?: unknown;
  /** The field's control, drawn to the right of its label. */
  children?: ReactNode;
}
