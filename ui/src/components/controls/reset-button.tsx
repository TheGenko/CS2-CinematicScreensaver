import { Tooltip } from "cs2/ui";
import { MouseEvent } from "react";
import { GameIconButton, resetIcon } from "game-ui/icon-button";
import styles from "./controls.module.scss";

interface ResetButtonProps {
  /** Text of the tooltip. */
  tooltip: string;
  /** Whether the value is already at its default; the button is then greyed out. */
  isDefault: boolean;
  onReset: () => void;
}

// The button sits inside fields that react to clicks themselves (a checkbox row toggles when clicked anywhere), so the
// click must not reach them.
const stopPropagation = (event: MouseEvent) => event.stopPropagation();

/**
 * The reset button behind a value, the same as photo mode's: a circular arrow, greyed out while the value is at its
 * default.
 */
export const ResetButton = ({ tooltip, isDefault, onReset }: ResetButtonProps) => (
  <div className={styles.reset} onClick={stopPropagation}>
    <Tooltip tooltip={tooltip}>
      <GameIconButton src={resetIcon} disabled={isDefault} className={styles.resetButton} onSelect={onReset} />
    </Tooltip>
  </div>
);
