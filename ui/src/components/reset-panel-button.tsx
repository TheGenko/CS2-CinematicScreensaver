import { useValue } from "cs2/api";
import { ConfirmationDialog } from "cs2/ui";
import { panelAtDefault$, resetToDefaults } from "bindings";
import { useShowDialog } from "game-ui/dialogs";
import { LocaleKeys } from "localization/keys";
import { useTranslate } from "localization/use-translate";
import { ResetButton } from "./controls/reset-button";

/**
 * Resets all settings of the panel, on every tab, after asking for confirmation. Drawn like the reset buttons behind
 * single values, as the top of the same hierarchy: value, group, style, whole panel.
 */
export const ResetPanelButton = () => {
  const translate = useTranslate();
  const showDialog = useShowDialog();
  const isDefault = useValue(panelAtDefault$);

  // Shown on the game's dialog stack rather than inside the panel, so it is laid out like the game's own dialogs.
  const askForConfirmation = () =>
    showDialog(
      <ConfirmationDialog
        title={translate(LocaleKeys.resetConfirmTitle)}
        message={translate(LocaleKeys.resetConfirmMessage)}
        confirm={translate(LocaleKeys.resetConfirm)}
        cancel={translate(LocaleKeys.resetCancel)}
        onConfirm={() => resetToDefaults()}
      />,
    );

  return (
    <ResetButton tooltip={translate(LocaleKeys.resetPanelTooltip)} isDefault={isDefault} onReset={askForConfirmation} />
  );
};
