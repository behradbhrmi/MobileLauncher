# App Library and Search — Prototype Contract

## Purpose

Provide a navigable application-discovery experience in the framework-neutral Metro Fluent prototype while keeping sample application metadata independent from Home tile customization.

## Demo application catalog

The prototype defines a small immutable catalog of ten illustrative entries:

| App | Category | Searchable description |
|---|---|---|
| Calendar | Productivity | Events, schedules and reminders |
| Camera | Media | Capture photos and videos |
| Clock | Utilities | Alarms, timers and world time |
| Files | Productivity | Browse documents and downloads |
| Maps | Travel | Places, routes and navigation |
| Music | Media | Your library and now playing |
| Notes | Productivity | Capture thoughts and quick lists |
| Photos | Media | Memories, albums and moments |
| Settings | Utilities | Personalize your experience |
| Weather | Utilities | Forecasts and current conditions |

These are demonstration records, not a representation of installed applications. The prototype must not imply that selecting one launches a real app.

## Separation of responsibilities

- App catalog: immutable sample metadata (id, name, category, description, glyph, accent).
- Home layout: user-customizable tile markup, group membership, ordering and size; persisted separately in browser local storage.
- Experience pack: future visual treatment and layout presentation; must not own or duplicate application identity.
- Platform adapter: future native implementation responsible for querying installed apps, launch intents, icons and supported shortcuts.

Catalog records are intentionally not serialized into the Home layout snapshot. A native adapter can later provide catalog records with the same conceptual contract without coupling application discovery to tile arrangement.

## App Library behavior

- Apps dock destination switches to a dedicated App Library view.
- Entries are alphabetically ordered by display name.
- Category chips filter the same catalog; the All category restores the full list.
- Each entry exposes its name, short description and category.
- A visible note identifies the catalog as sample data.
- Home and Apps navigation preserve the current Home layout and its edit history.

## Search behavior

- Search opens from the Home search surface, dock Search destination, or Ctrl/Cmd + K.
- Matching is case-insensitive and covers app name, category and description.
- Results are alphabetically ordered and show a count.
- Empty query guidance and a no-results state are provided.
- Search result selection is explicitly demonstrative and does not claim to launch an installed application.
- Escape closes Search.

## Validation still required

The HTML JavaScript syntax check is not a substitute for browser testing. Verify navigation, filtering, result matching, focus behavior, responsive layout, and independence from Home persistence in supported browsers and on physical Android hardware.

## v0.3.1 screenshot review — App Library layout

The device screenshot shows the app icon and label nearly touching/overlapping visually. Treat this as a high-priority native layout defect to verify and correct.

- Use a stable icon column with explicit spacing between icon and label.
- Constrain label width to the remaining row width; wrap or ellipsize long names without drawing beneath the icon.
- Keep row height and icon alignment consistent across different font scales and localized names.
- Preserve a comfortable touch target without making every row unnecessarily tall.
- Validate with long names, narrow screens, large text, RTL labels, and TalkBack.

The screenshot shows 170 installed apps, but does not establish that package refresh, app launch, or all context actions work. Those remain interaction-test items.
