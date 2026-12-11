import { useValue } from "cs2/api";
import { screensaverControls$, shotTypeControls$ } from "bindings";
import { LocaleKeys } from "localization/keys";
import { useTranslate } from "localization/use-translate";
import { ControlList } from "components/controls/control-list";
import { Section } from "components/panel-section";

/**
 * The tab with the screensaver's settings: shot duration, transition and the shot types with their frequency and
 * speeds.
 */
export const ScreensaverTab = () => {
  const translate = useTranslate();
  const screensaverControls = useValue(screensaverControls$);
  const shotTypeControls = useValue(shotTypeControls$);

  return (
    <>
      <Section>
        <ControlList controls={screensaverControls} />
      </Section>
      <Section title={translate(LocaleKeys.shotTypesSection)}>
        <ControlList controls={shotTypeControls} />
      </Section>
    </>
  );
};
