# Navigation and Accessibility Interaction Contract

## Navigation semantics

- The floating dock is the primary in-prototype navigation surface.
- The active destination receives aria-current="page" as well as a visual active state.
- Changing between Home and Apps must not reset Home tile data or its undo/redo history.
- Search is an overlay task, not a separate content page; closing it returns focus to the control that opened it.

## Mobile Fluent Taskbar

- The compact taskbar exposes exactly four primary destinations: Home, Search, Apps and Customize.
- The expansion handle is a separate control, not a fifth destination; it exposes an accessible name and expanded/collapsed state.
- The expanded workspace follows a logical focus order from the compact navigation to the handle and then pinned apps and quick actions.
- Every app shortcut and icon-only quick action has a meaningful TalkBack label, role and state.
- App shortcut reorder supports non-drag alternatives; drag is never the only interaction.
- Android Back collapses the expanded workspace before other launcher navigation.
- The expanded surface respects system-navigation, keyboard and display-cutout insets and never steals Android edge gestures.
- Optional suggestions, notification indicators and usage-derived signals are off by default and expose clear/disable controls.
- Quick actions announce only states the launcher can reliably read; unsupported actions route to system UI or are omitted.

## Search dialog

- Search is exposed as a modal dialog with an accessible name and aria-modal semantics.
- Opening Search moves focus to the query field.
- Escape and the close control dismiss the dialog.
- Closing Search restores focus to its invoking control when that control remains available.
- Tab and Shift+Tab remain within the dialog while it is open.
- Result updates are announced through a polite live region; result controls remain ordinary keyboard-focusable buttons.

## App Library

- The App Library heading receives focus when navigating to Apps so the destination change is communicated to keyboard and assistive-technology users.
- Category filters expose their selected state through aria-pressed.
- The app list announces updated contents politely.
- Application entries have a meaningful accessible name through their visible name and description.

## Remaining verification

These are implementation intentions and baseline semantics, not a claim of completed assistive-technology testing. Verify with keyboard-only navigation, TalkBack / NVDA, zoom and text scaling, and real touch interaction. Check focus restoration when an opener becomes unavailable and test dialog behavior on mobile browsers.

## v0.3.1 screenshot review — native UI checks

The device screenshots identify two layout risks that must be included in manual accessibility checks:

- App Library: icon and label separation must remain clear at default and enlarged font sizes; long labels must not overlap icons or adjacent controls.
- Customize: the scroll viewport must include a bottom inset at least sufficient for the floating dock and Android navigation area, so the final setting can be fully scrolled into view and activated.

Also verify focus order and screen-reader labels for the four dock destinations, tile context actions, profile actions and Search results. A screenshot cannot establish activation or accessibility behavior; record actual TalkBack/device results separately.
