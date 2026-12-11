import { useValue } from "cs2/api";
import { Panel, Scrollable } from "cs2/ui";
import { useState } from "react";
import { Tab, TabBar } from "game-ui/tabs";
import { LocaleKeys } from "localization/keys";
import { useTranslate } from "localization/use-translate";
import { closePanel, panelVisible$ } from "state/panel-visibility";
import styles from "./mod-panel.module.scss";
import { ResetPanelButton } from "./reset-panel-button";
import { StartSection } from "./start-section";
import { ScreensaverTab } from "./tabs/screensaver-tab";
import { VisualStyleTab } from "./tabs/visual-style-tab";

const screensaverTabId = "screensaver";
const visualStyleTabId = "visualStyle";

/**
 * The mod's settings and control panel, opened from the universal mod menu: the start button and one tab per topic.
 * The reset of all settings sits in the title bar, next to the panel's name, because it resets all tabs.
 */
export const ModPanel = () => {
  const translate = useTranslate();
  const isVisible = useValue(panelVisible$);
  const [selectedTab, setSelectedTab] = useState(screensaverTabId);

  if (!isVisible) {
    return null;
  }

  const header = (
    <div className={styles.header}>
      <span>{translate(LocaleKeys.panelTitle)}</span>
      <ResetPanelButton />
    </div>
  );

  return (
    <Panel className={styles.panel} contentClassName={styles.content} header={header} onClose={closePanel}>
      <StartSection />
      <TabBar className={styles.tabBar}>
        <Tab id={screensaverTabId} selectedId={selectedTab} onSelect={setSelectedTab}>
          {translate(LocaleKeys.screensaverTab)}
        </Tab>
        <Tab id={visualStyleTabId} selectedId={selectedTab} onSelect={setSelectedTab}>
          {translate(LocaleKeys.visualStyleTab)}
        </Tab>
      </TabBar>
      <Scrollable className={styles.tabContent} vertical trackVisibility="scrollable">
        {selectedTab === screensaverTabId ? <ScreensaverTab /> : <VisualStyleTab />}
      </Scrollable>
    </Panel>
  );
};
