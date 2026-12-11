/**
 * Typed access to the small icon button of the game's photo mode, which it uses e.g. for resetting a single value.
 *
 * Not part of the public cs2/ui API; taken from the game's internal module registry (verified against game version
 * 1.7.0f1).
 */
import { getModule } from "cs2/modding";
import { ComponentType } from "react";

const ICON_BUTTON_MODULE = "game-ui/game/widgets/icon-button/icon-button.tsx";

/** The icon of photo mode's reset buttons. */
export const resetIcon = "Media/Glyphs/ArrowCircular.svg";

/** Props of the game's icon button. */
export interface GameIconButtonProps {
  /** Path of the icon, drawn tinted in the current text color. */
  src: string;
  selected?: boolean;
  disabled?: boolean;
  className?: string;
  onSelect: () => void;
}

/** A small tinted icon button in the style of photo mode. */
export const GameIconButton: ComponentType<GameIconButtonProps> = getModule(ICON_BUTTON_MODULE, "GameIconButton");
