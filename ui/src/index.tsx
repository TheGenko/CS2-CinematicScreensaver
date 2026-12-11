import { ModRegistrar } from "cs2/modding";
import { ModMenuButton } from "components/mod-menu-button";
import { ModPanel } from "components/mod-panel";
import { withOptionReset } from "components/options/option-field-reset";
import { OPTION_FIELD_EXPORT, OPTION_FIELD_MODULE } from "game-ui/option-field";
import menuIcon from "images/menu-icon.svg";
import { preloadImages } from "utils/preload-images";

/**
 * Entry point of the UI module, called once by the game when the UI loads.
 */
const register: ModRegistrar = (moduleRegistry) => {
  // Load the menu icon now, long before the user opens the mod menu, to avoid a white flash on first display.
  preloadImages(menuIcon);

  // The button lives in the game's universal mod menu; the panel is rendered on the in-game screen.
  moduleRegistry.append("UniversalModMenu", ModMenuButton);
  moduleRegistry.append("Game", ModPanel);

  // The game generates the options page and has no reset per option, so its field is extended.
  moduleRegistry.extend(OPTION_FIELD_MODULE, OPTION_FIELD_EXPORT, withOptionReset);
};

export default register;
