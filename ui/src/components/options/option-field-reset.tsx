import { useValue } from "cs2/api";
import { FocusDisabled } from "cs2/input";
import { ComponentType } from "react";
import { optionResets$, resetOption } from "bindings";
import { ResetButton } from "components/controls/reset-button";
import { OptionFieldProps } from "game-ui/option-field";
import { LocaleKeys } from "localization/keys";
import { useTranslate } from "localization/use-translate";
import styles from "./option-field-reset.module.scss";

/**
 * Extends the game's option field so that the fields of the mod's options page get a reset button behind their
 * control, like the values in the mod's panel. Fields of the game and of other mods are drawn unchanged.
 *
 * @param OptionField The game's option field.
 * @returns The extended field.
 */
export const withOptionReset = (OptionField: ComponentType<OptionFieldProps>) => {
  const OptionFieldWithReset = (props: OptionFieldProps) => {
    const translate = useTranslate();
    const resets = useValue(optionResets$);
    const reset = typeof props.id === "string" ? resets.find((entry) => entry.path === props.id) : undefined;

    if (!reset) {
      return <OptionField {...props} />;
    }

    return (
      <OptionField {...props}>
        <div className={styles.control}>
          {props.children}
          {/* The field's focus node hosts exactly one child, its own control; a second focusable element inside it
              makes the game log a focus error. The button is for the mouse only. */}
          <FocusDisabled>
            <ResetButton
              tooltip={translate(LocaleKeys.resetValueTooltip)}
              isDefault={reset.isDefault}
              onReset={() => resetOption(reset.path)}
            />
          </FocusDisabled>
        </div>
      </OptionField>
    );
  };

  return OptionFieldWithReset;
};
