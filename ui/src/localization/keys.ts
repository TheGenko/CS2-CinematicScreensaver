/**
 * Localization keys of the UI module's own texts.
 *
 * The translations themselves are registered by the C# side; the keys must match
 * src/CinematicScreensaver/Localization/LocaleKeys.cs. The keys of the panel's controls arrive with the controls.
 */
import mod from "mod.json";

const prefix = `${mod.id}.`;

export const LocaleKeys = {
  menuButtonTooltip: `${prefix}MenuButton.Tooltip`,
  panelTitle: `${prefix}Panel.Title`,

  screensaverTab: `${prefix}Tabs.Screensaver`,
  visualStyleTab: `${prefix}Tabs.VisualStyle`,
  resetValueTooltip: `${prefix}Controls.ResetValue`,
  resetStyleTooltip: `${prefix}Controls.ResetStyle`,

  screensaverStart: `${prefix}Screensaver.Start`,
  screensaverStartUnavailable: `${prefix}Screensaver.StartUnavailable`,
  shotTypesSection: `${prefix}ShotTypes.Section`,

  stylesSection: `${prefix}VisualStyle.Styles`,
  styleActiveInGame: `${prefix}VisualStyle.ActiveInGame`,
  styleActiveInScreensaver: `${prefix}VisualStyle.ActiveInScreensaver`,
  stylePreviewHint: `${prefix}VisualStyle.PreviewHint`,
  stylePreviewButton: `${prefix}VisualStyle.PreviewButton`,

  resetPanelTooltip: `${prefix}Reset.PanelTooltip`,
  resetConfirmTitle: `${prefix}Reset.ConfirmTitle`,
  resetConfirmMessage: `${prefix}Reset.ConfirmMessage`,
  resetConfirm: `${prefix}Reset.Confirm`,
  resetCancel: `${prefix}Reset.Cancel`,
} as const;
