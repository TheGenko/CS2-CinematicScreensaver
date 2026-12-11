import { useValue } from "cs2/api";
import { Button } from "cs2/ui";
import { setChoice, styleControls$, StyleControl, styleInGameControlId, styleSelectionControls$ } from "bindings";
import { LocaleKeys } from "localization/keys";
import { useTranslate } from "localization/use-translate";
import { CollapsibleControl, ControlList } from "components/controls/control-list";
import { Section } from "components/panel-section";
import styles from "./visual-style-tab.module.scss";

/**
 * The tab with the visual styles: which style is applied in the game and in the screensaver, and below that one
 * collapsible entry per style with its settings.
 */
export const VisualStyleTab = () => {
  const translate = useTranslate();
  const selectionControls = useValue(styleSelectionControls$);
  const styleControls = useValue(styleControls$);

  return (
    <>
      <Section>
        <ControlList controls={selectionControls} />
      </Section>
      <Section title={translate(LocaleKeys.stylesSection)}>
        {styleControls.map((style) => (
          <StyleEntry key={style.id} style={style} />
        ))}
      </Section>
    </>
  );
};

/**
 * The entry of one style. Its title is marked with the places the style is applied; while it is not applied in the
 * game, changes cannot be seen, so the entry offers to apply it.
 */
const StyleEntry = ({ style }: { style: StyleControl }) => {
  const translate = useTranslate();
  const label = (
    <div className={styles.title}>
      <span>{translate(style.labelKey)}</span>
      {style.activeInGame && <span className={styles.badge}>{translate(LocaleKeys.styleActiveInGame)}</span>}
      {style.activeInScreensaver && (
        <span className={styles.badge}>{translate(LocaleKeys.styleActiveInScreensaver)}</span>
      )}
    </div>
  );

  return (
    <CollapsibleControl control={style} label={label} resetTooltipKey={LocaleKeys.resetStyleTooltip}>
      {!style.activeInGame && (
        <div className={styles.preview}>
          <div className={styles.previewHint}>{translate(LocaleKeys.stylePreviewHint)}</div>
          <Button variant="flat" onSelect={() => setChoice(styleInGameControlId, style.style)}>
            {translate(LocaleKeys.stylePreviewButton)}
          </Button>
        </div>
      )}
      <ControlList controls={style.children} />
    </CollapsibleControl>
  );
};
