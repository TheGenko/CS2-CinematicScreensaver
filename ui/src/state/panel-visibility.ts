import { bindLocalValue } from "cs2/api";

/**
 * Whether the mod's panel is open.
 *
 * This is pure UI state shared between the menu button and the panel, so it lives in a local binding
 * instead of round-tripping through C#. It is intentionally not persisted: the panel starts closed.
 */
export const panelVisible$ = bindLocalValue(false);

export const togglePanel = () => panelVisible$.update(!panelVisible$.value);
export const closePanel = () => panelVisible$.update(false);
