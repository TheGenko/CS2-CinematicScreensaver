import { useValue } from "cs2/api";
import { Button } from "cs2/ui";
import { canStartScreensaver$, startScreensaver } from "bindings";
import { LocaleKeys } from "localization/keys";
import { useTranslate } from "localization/use-translate";
import styles from "./panel-sections.module.scss";

/**
 * Starts the screensaver. Shown above the tabs, so it is at hand whichever tab is open.
 */
export const StartSection = () => {
  const translate = useTranslate();
  const canStart = useValue(canStartScreensaver$);

  return (
    <div className={styles.actions}>
      <Button variant="primary" disabled={!canStart} onSelect={startScreensaver}>
        {translate(LocaleKeys.screensaverStart)}
      </Button>
      {!canStart && <div className={styles.hint}>{translate(LocaleKeys.screensaverStartUnavailable)}</div>}
    </div>
  );
};
