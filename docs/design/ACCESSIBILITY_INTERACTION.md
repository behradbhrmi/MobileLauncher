# Navigation and Accessibility Interaction Contract

## Navigation semantics

- The floating dock is the primary in-prototype navigation surface.
- The active destination receives aria-current="page" as well as a visual active state.
- Changing between Home and Apps must not reset Home tile data or its undo/redo history.
- Search is an overlay task, not a separate content page; closing it returns focus to the control that opened it.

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