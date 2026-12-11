/**
 * Access to the game's modal dialog stack.
 *
 * The game renders dialogs such as `ConfirmationDialog` from a stack at the root of its UI, above all panels. A
 * dialog rendered inline instead ends up inside its parent: its full-screen backdrop is confined to that element and
 * the dialog is laid out at the wrong size. The stack is not part of the public cs2/ui API, so it is taken from the
 * game's internal module registry (verified against game version 1.7.0f1).
 */
import { getModule } from "cs2/modding";
import { Context, ReactElement, useContext } from "react";

const DIALOG_MODULE = "game-ui/common/panel/dialog/dialog.tsx";

/** The subset of the game's dialog stack context we rely on. */
interface DialogStack {
  /** Shows a dialog on top of everything else; the game's dialogs close themselves when answered. */
  showDialog: (dialog: ReactElement) => void;
}

const DialogStackContext: Context<DialogStack> = getModule(DIALOG_MODULE, "DialogStack");

/**
 * Returns a function that shows a dialog, e.g. a `ConfirmationDialog`, on the game's modal dialog stack.
 */
export function useShowDialog(): (dialog: ReactElement) => void {
  return useContext(DialogStackContext).showDialog;
}
