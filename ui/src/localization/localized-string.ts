/**
 * The game's serialized form of a localizable text (C# `Game.UI.Localization.LocalizedString`).
 *
 * Some game widgets, such as the tooltips of the editor field widgets, render their text through the game's
 * localization renderer. It only accepts these typed elements and shows "<INVALID TYPE>" for plain strings.
 * (The `LocElement` typing in `cs2/l10n` uses an ambient enum for `__Type` that has no runtime value, so this
 * mod declares the one variant it needs itself.)
 */
export interface LocalizedStringElement {
  __Type: "Game.UI.Localization.LocalizedString";
  id: string | null;
  value: string | null;
  args: null;
}

/**
 * Creates an element that the game resolves through its localization dictionary in the active language.
 *
 * Like `useTranslate`, the game shows the key itself if it is missing.
 */
export function localizedString(id: string): LocalizedStringElement {
  return { __Type: "Game.UI.Localization.LocalizedString", id, value: null, args: null };
}
