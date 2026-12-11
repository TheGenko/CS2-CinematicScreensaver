/**
 * Typed access to the game's tab bar.
 *
 * Not part of the public cs2/ui API; taken from the game's internal module registry (verified against game version
 * 1.7.0f1).
 */
import { getModule } from "cs2/modding";
import { ComponentType, ReactNode } from "react";

const TABS_MODULE = "game-ui/common/tabs/tabs.tsx";

/** Props of the game's tab bar, the row that holds the tabs. */
export interface TabBarProps {
  className?: string;
  children?: ReactNode;
}

/** Props of a single tab. */
export interface TabProps {
  id: string;
  /** The id of the selected tab; the tab is drawn as selected if it matches its own id. */
  selectedId: string;
  disabled?: boolean;
  className?: string;
  children?: ReactNode;
  onSelect: (id: string) => void;
}

/** A row of tabs in the game's style. */
export const TabBar: ComponentType<TabBarProps> = getModule(TABS_MODULE, "TabBar");

/** A tab in the game's style. */
export const Tab: ComponentType<TabProps> = getModule(TABS_MODULE, "Tab");
