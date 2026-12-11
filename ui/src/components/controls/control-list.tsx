import { Tooltip } from "cs2/ui";
import { ReactNode, useState } from "react";
import {
  ChoiceControl,
  Control,
  resetControl,
  setChoice,
  setNumber,
  setToggle,
  SliderControl,
  ToggleControl,
} from "bindings";
import { Checkbox } from "game-ui/checkbox";
import { EnumField, ExpandableEditorGroup, FloatSliderField, IntSliderField, ToggleField } from "game-ui/fields";
import { LocaleKeys } from "localization/keys";
import { localizedString } from "localization/localized-string";
import { useTranslate } from "localization/use-translate";
import styles from "./controls.module.scss";
import { ResetButton } from "./reset-button";

interface ControlListProps {
  controls: Control[];
}

/**
 * Draws a list of panel controls as described by C#, each with its reset button, and the controls below them.
 */
export const ControlList = ({ controls }: ControlListProps) => (
  <>
    {controls.map((control) => (
      <ControlView key={control.id} control={control} />
    ))}
  </>
);

const ControlView = ({ control }: { control: Control }) => {
  switch (control.kind) {
    case "toggle":
      return <ToggleView control={control} />;
    case "slider":
      return <SliderView control={control} />;
    case "choice":
      return <ChoiceView control={control} />;
    case "group":
    case "style":
      return (
        <CollapsibleControl control={control}>
          <ControlList controls={control.children} />
        </CollapsibleControl>
      );
  }
};

const tooltipOf = (control: Control) => (control.tooltipKey ? localizedString(control.tooltipKey) : undefined);

/** A field in a row with its reset button behind it. */
const ControlRow = ({ control, children }: { control: Control; children: ReactNode }) => {
  const translate = useTranslate();
  return (
    <>
      <div className={styles.row}>
        <div className={styles.field}>{children}</div>
        <ResetButton
          tooltip={translate(LocaleKeys.resetValueTooltip)}
          isDefault={control.isDefault}
          onReset={() => resetControl(control.id)}
        />
      </div>
      {control.hintKey && <div className={styles.hint}>{translate(control.hintKey)}</div>}
    </>
  );
};

const ToggleView = ({ control }: { control: ToggleControl }) => {
  if (control.children.length === 0) {
    return <PlainToggleView control={control} />;
  }

  return (
    <>
      <SwitchHeader control={control} />
      {control.value && (
        <div className={styles.children}>
          <ControlList controls={control.children} />
        </div>
      )}
    </>
  );
};

/** A checkbox on its own, drawn as the game draws it: the label on the left, the box at the right edge. */
const PlainToggleView = ({ control }: { control: ToggleControl }) => {
  const translate = useTranslate();
  return (
    <ControlRow control={control}>
      <ToggleField
        label={translate(control.labelKey)}
        tooltip={tooltipOf(control)}
        value={control.value}
        onChange={(value) => setToggle(control.id, value)}
      />
    </ControlRow>
  );
};

/**
 * The header of a checkbox with settings below it, e.g. a shot type: the box in front of the bold label. At the right
 * edge, the game's box would stand in one column with the sliders below it and be hard to find; in front of the label
 * it marks the start of each switchable block. A click on the label toggles as well.
 */
const SwitchHeader = ({ control }: { control: ToggleControl }) => {
  const translate = useTranslate();
  const toggle = () => setToggle(control.id, !control.value);
  const label = <div className={styles.switchLabel}>{translate(control.labelKey)}</div>;

  return (
    <ControlRow control={control}>
      <div className={styles.switchHeader}>
        <Checkbox checked={control.value} onChange={(value) => setToggle(control.id, value)} />
        <div className={styles.switchLabelArea} onClick={toggle}>
          {control.tooltipKey ? <Tooltip tooltip={translate(control.tooltipKey)}>{label}</Tooltip> : label}
        </div>
      </div>
    </ControlRow>
  );
};

const SliderView = ({ control }: { control: SliderControl }) => {
  const translate = useTranslate();
  const label = control.unitKey
    ? `${translate(control.labelKey)} (${translate(control.unitKey)})`
    : translate(control.labelKey);
  const onChange = (value: number) => setNumber(control.id, value);

  return (
    <ControlRow control={control}>
      {control.fractionDigits === 0 ? (
        <IntSliderField
          label={label}
          tooltip={tooltipOf(control)}
          value={control.value}
          min={control.min}
          max={control.max}
          onChange={onChange}
        />
      ) : (
        <FloatSliderField
          label={label}
          tooltip={tooltipOf(control)}
          value={control.value}
          min={control.min}
          max={control.max}
          fractionDigits={control.fractionDigits}
          onChange={onChange}
        />
      )}
    </ControlRow>
  );
};

const ChoiceView = ({ control }: { control: ChoiceControl }) => {
  const translate = useTranslate();
  return (
    <ControlRow control={control}>
      <EnumField
        label={translate(control.labelKey)}
        tooltip={tooltipOf(control)}
        value={control.value}
        enumMembers={control.options.map((option) => ({
          value: option.value,
          displayName: localizedString(option.labelKey),
        }))}
        onChange={(value) => setChoice(control.id, value)}
      />
    </ControlRow>
  );
};

interface CollapsibleControlProps {
  control: Control;
  /** The group's title; the control's label if not given. */
  label?: ReactNode;
  /** Localization key of the reset button's tooltip; the one for a single value if not given. */
  resetTooltipKey?: string;
  children: ReactNode;
}

/**
 * A collapsible group, collapsed at first, with a reset button for everything in it.
 *
 * Only the header comes from the game's group. The game's group sizes its content to the height measured when it opens
 * and clips anything that grows later, such as a nested group being opened or a row appearing after a setting changed.
 * The content is therefore drawn here, below the header, at its natural height.
 */
export const CollapsibleControl = ({ control, label, resetTooltipKey, children }: CollapsibleControlProps) => {
  const translate = useTranslate();
  const [isExpanded, setExpanded] = useState(false);

  return (
    <div className={styles.group}>
      <div className={styles.groupHeader}>
        <ExpandableEditorGroup
          label={label ?? translate(control.labelKey)}
          tooltip={tooltipOf(control)}
          expanded={isExpanded}
          onExpandedChange={setExpanded}
        />
        <ResetButton
          tooltip={translate(resetTooltipKey ?? LocaleKeys.resetValueTooltip)}
          isDefault={control.isDefault}
          onReset={() => resetControl(control.id)}
        />
      </div>
      {isExpanded && <div className={styles.groupContent}>{children}</div>}
    </div>
  );
};
