import { useValue } from "cs2/api";
import { Button, Tooltip } from "cs2/ui";
import menuIcon from "images/menu-icon.svg";
import { LocaleKeys } from "localization/keys";
import { useTranslate } from "localization/use-translate";
import { panelVisible$, togglePanel } from "state/panel-visibility";

/**
 * The mod's entry in the game's universal mod menu. It opens and closes the mod's panel.
 */
export const ModMenuButton = () => {
  const translate = useTranslate();
  const isPanelVisible = useValue(panelVisible$);

  return (
    <Tooltip tooltip={translate(LocaleKeys.menuButtonTooltip)}>
      <Button variant="floating" src={menuIcon} tinted selected={isPanelVisible} onSelect={togglePanel} />
    </Tooltip>
  );
};
