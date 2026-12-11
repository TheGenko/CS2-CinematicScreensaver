import { PanelSection } from "cs2/ui";
import { PropsWithChildren } from "react";
import styles from "./panel-sections.module.scss";

interface SectionProps {
  /** The section's title, or none for an untitled block. */
  title?: string;
}

/**
 * A group of controls inside the mod's panel, optionally with a title.
 */
export const Section = ({ title, children }: PropsWithChildren<SectionProps>) => (
  <PanelSection>
    {title && <div className={styles.title}>{title}</div>}
    {children}
  </PanelSection>
);
