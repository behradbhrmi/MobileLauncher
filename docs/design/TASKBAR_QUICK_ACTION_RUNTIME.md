# Taskbar quick-action runtime contract

Status: Android panel component implemented; integration into the expanded taskbar is the next UI step.

## Supported actions in this component

- Internet: Android Internet connectivity panel, falling back to Wi-Fi Settings.
- Bluetooth: Android Bluetooth panel, falling back to Bluetooth Settings.
- Display and Sound: open their respective Settings destinations.
- Airplane mode and Do Not Disturb: open system-owned Settings destinations.

The component only renders catalog entries classified as `SystemPanel` or `SettingsDestination` and for which it has an explicit intent mapping.

## Deliberately excluded from this first component

- Flashlight: the catalog records the public CameraManager capability, but this component does not request CAMERA permission. Add it only with a separate permission explanation, hardware check and runtime permission flow.
- Mobile data: unavailable as a direct action for ordinary apps.
- Brightness/volume sliders: not represented as direct controls.
- Any hidden API, root, device-admin or accessibility-service workaround.

## Interaction and layout

- Two-column phone-friendly action grid.
- Minimum 48dp button height.
- Configured action IDs preserve user order within each row.
- Missing or unsupported IDs are ignored safely.
- Newer panel intents have public Settings fallbacks where available.
- A missing destination displays a clear unavailable message; no false state is shown.

## Integration requirement

The expanded taskbar should call `TaskbarQuickActionPanel.Create(activity, configuration.QuickActionIds)` below pinned apps. The compact navigation row must remain unchanged.
