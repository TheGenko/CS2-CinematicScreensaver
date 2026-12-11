import { useLocalization } from "cs2/l10n";
import { useCallback } from "react";

/**
 * Returns a function that resolves a localization key to the text in the active game language.
 *
 * If a key is missing, the key itself is shown, which makes the gap obvious instead of rendering nothing.
 */
export function useTranslate(): (key: string) => string {
  const { translate } = useLocalization();
  return useCallback((key: string) => translate(key) ?? key, [translate]);
}
