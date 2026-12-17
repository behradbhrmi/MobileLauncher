# Screen and State Inventory

This inventory defines the minimum screen coverage for the first interactive prototype.

## Home

- Default populated canvas
- Sparse / first-run canvas
- Dense canvas
- Scrolled canvas
- Group expanded and collapsed
- Tile selected
- Edit mode
- Dragging with placement preview
- Resize chooser
- Multi-select
- Undo available / undo unavailable
- Loading, updating, offline, stale, private-content-hidden, and error tile states

## App Library

- Alphabetical list (default)
- Optional adaptive icon grid
- Fast alphabet navigation
- Empty / no apps state
- App context actions
- Search/filter active
- Large font and narrow screen layout

## Search

- Idle / prompt
- Focused with keyboard
- Typing
- Grouped results: Apps, Settings, Contacts, and supported content providers
- No results
- Loading
- Provider unavailable / error
- Keyboard dismissed with results retained

Search providers must expose only data and actions permitted by Android APIs and user permissions.

## Navigation

- Four-destination dock: Home, Search, Apps, Customize
- Selected destination
- Contextual dock visibility / compact mode
- Back navigation
- System edge gesture coexistence
- Contextual bottom command surface
- Keyboard-aware layout

## Quick Panel and Notifications

- Quick Panel open / closed
- Notification list and empty state
- Notification detail / supported action
- Permission unavailable / denied
- No notifications access
- Unsupported system control

The launcher must not pretend to replace Android's system shade or expose privileged controls it does not possess.

## App Switcher

- Recent app cards
- Empty / unavailable state
- App card selected
- Return to app
- Lifecycle refresh / stale task information

Respect Android task and lifecycle APIs. Do not promise arbitrary force-stop behavior.

## Customize Studio

- Appearance
- Experience pack selection
- Layout
- Materials
- Icons
- Gestures
- Accessibility
- Live preview
- Unsaved changes
- Apply / cancel
- Experience-pack switch confirmation when layout changes need reconciliation

## Global states

- First launch / onboarding
- Permission rationale and denied state
- Loading
- Offline
- Recoverable error
- Empty state
- Destructive action confirmation
- Accessibility / large text
- Reduced motion
- Low-power / material fallback
