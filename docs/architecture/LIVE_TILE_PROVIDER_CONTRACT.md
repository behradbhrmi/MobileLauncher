# Metro Live Tile and Glance Provider Contract

## Product rule

The primary Home is a user-owned Metro Start canvas. Live information belongs inside tiles and user-arranged groups. Do not turn Glance into a conventional vertically scrolling feed that displaces the Start canvas.

The Home surface combines:
- App/shortcut tiles that launch destinations.
- Live information tiles that show current, actionable summaries.
- User-created tiles and local notes.
- Optional native Android widgets where the platform integration is stable.

A tile must never display fabricated live data. Prototype fixtures must be labeled as sample data.

## Provider contract

Each tile content reference identifies a provider and provider-owned key. A provider returns a snapshot with:
- Title and concise summary/detail.
- Optional metric or structured content appropriate to the tile type.
- State: loading, ready, stale, offline, permission-required, hidden, or error.
- Last-updated timestamp and optional next-refresh hint.
- Optional primary action and safe secondary actions.
- Privacy classification and a redacted/private presentation.
- A stable source identifier for deduplication and search integration.

Provider errors are isolated. A failing weather provider must not prevent the clock, battery, media, or app tiles from rendering.

## Initial provider roadmap

### P0 — Local, low-permission providers
- **App shortcut:** launch an installed package or show an unresolved-app recovery action if it is missing.
- **Clock/date:** local device time and date; update efficiently and respect locale/time format.
- **Battery/device status:** Android-provided battery and charging state; no extra runtime permission.
- **Launcher notes:** local notes and pinned quick actions, stored with launcher state.
- **Media glance:** recent accessible photos/audio/video through the same permission-aware MediaStore layer as Search.

### P1 — Explicit opt-in providers
- **Calendar:** today's next events and agenda; ask for calendar permission only when enabled.
- **Tasks/reminders:** local tasks first; optional provider integrations only after explicit selection.
- **Weather:** manually selected location by default; optional location permission with a clear fallback.
- **Notification summary:** only with user-enabled notification access and an obvious privacy mode.
- **Native widgets:** AppWidgetHost integration with lifecycle, resize, configuration and battery safeguards.

### Later
- Context-aware tile suggestions and automation, always user-controlled.
- More provider adapters and user-created tile templates.
- Optional cloud integrations; local functionality remains independent.

## Refresh and lifecycle

- Refresh on launcher resume, explicit user refresh, or provider-defined bounded schedules.
- Avoid continuous polling and background work solely for decorative animations.
- Use cache and freshness metadata so the Home screen can render immediately.
- Respect Android background execution limits and battery saver.
- Cancel stale requests when the Home screen is disposed or a provider is disabled.
- A stale snapshot remains visible with a freshness indicator until a valid replacement arrives.

## Layout and visual behavior

- Support compact, standard, wide and large semantic tile sizes.
- Tile size changes composition, not the underlying provider data.
- Keep group order, tile order and tile sizes user-controlled and persistent.
- Allow app tiles and information tiles to coexist in a coherent Metro grid.
- Tile color, motion and typography come from the selected experience pack; provider logic is presentation-independent.
- Avoid placing every tile in a rounded card: use the Metro grid, color blocks, typography and intentional negative space.
- Tile updates should be subtle and stable; never move the user's layout because content changed.

## Privacy and accessibility

- Sensitive content can be hidden on demand or when device privacy mode is active.
- Ask for contacts, calendar, notification, location and media access only at the feature's point of use.
- Permission denial produces a useful explanation and a working fallback.
- Do not upload local content or queries by default.
- All actions need accessible names and at least 48dp touch targets.
- Support system font scaling, high contrast, screen readers and reduced motion.

## Search integration

Where possible, providers expose a searchable document or action in addition to a tile snapshot. Search must not require Home tiles to be pinned to find local content. Search and Home share source adapters but retain independent presentation and ranking.

## Acceptance criteria

1. Home is visibly a Metro Start canvas, not an app catalog or generic feed.
2. App shortcuts and information tiles have different, correct action semantics.
3. Tile snapshots expose loading, stale, offline, permission-required, hidden and error states.
4. Provider failure is isolated.
5. Refresh is bounded and does not cause continuous background polling.
6. Tile layout never shifts automatically when content updates.
7. Content survives process recreation and experience-pack switching.
8. Tests cover provider state transitions, cancellation, privacy redaction, missing app targets and refresh failures.
9. Screenshots cover compact, standard and tall phone frames.
