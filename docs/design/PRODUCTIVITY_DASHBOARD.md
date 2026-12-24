# Optional Productivity Dashboard — Design Contract

## Product role

The Productivity Dashboard is an **optional secondary Home page**. The Metro Fluent Start/live-tile canvas remains the primary Home identity and must never be replaced by a conventional feed.

The dashboard is a calm, user-composed overview of selected information. It is not a news feed, advertising surface, or vendor-account landing page.

## Navigation and visibility

- Default preference: disabled until the user enables it.
- When enabled, it is the secondary page adjacent to Start.
- Preferred navigation: horizontal paging between Start and Dashboard, with a visible page indicator and an accessible explicit page action.
- Do not capture Android Back, Home, Recents, or system edge-navigation gestures.
- Keep the four-destination dock (Home, Search, Apps, Customize) unchanged.
- Provide an obvious way to disable the dashboard and return to Start.

## Card system

Cards are independent provider-backed modules. Each card defines its data source, permission requirements, refresh policy, loading/empty/error/offline states, privacy behavior, and supported actions.

Initial candidates:
- **Calendar:** next events and today's agenda. Explicit calendar permission; no event details shown on a locked/private surface.
- **Tasks:** user-selected task provider or local launcher tasks. External account integration is optional.
- **Notes:** launcher-local quick notes, with explicit edit/open actions.
- **Weather:** optional location or manually selected location; never require location permission for the dashboard to function.
- **Reminders:** local reminders and user-enabled integrations.
- **Device overview:** battery and connectivity indicators only where Android APIs permit.
- **Recent media/files:** optional, permission-aware, and privacy-hidden when requested.

No card may fabricate live values. Demo/sample content must be clearly marked as sample content in prototypes.

## Layout and interaction

- One-column phone-first stack by default; allow compact/wide card variants where useful.
- Users can add, remove, reorder, and collapse cards.
- Each card has a concise title, freshness indicator when relevant, and a clear primary action.
- Refresh is user-initiated or bounded by an efficient provider policy; no continuous polling for decorative updates.
- Empty states explain how to enable or configure a provider without nagging.
- Card errors are isolated; one unavailable provider must not break the page.
- Keep the Start canvas's tile groups and layout independent from dashboard card ordering.

## Shared provider architecture

- Reuse provider contracts and permission-aware data adapters from Glance and Universal Search where the data semantics match.
- A provider may expose a tile summary, dashboard card model, and search document without duplicating data access.
- Do not couple the dashboard to Microsoft accounts, Microsoft 365, or a single cloud provider.
- Local functionality must remain useful without sign-in or cloud connectivity.

## Privacy and platform constraints

- Calendar, contacts, location, notifications, and external task providers require explicit opt-in and graceful denial behavior.
- Do not upload local data or search queries by default.
- Respect Android scoped storage and work-profile boundaries.
- Allow users to hide sensitive card content and disable cards individually.
- Avoid privileged-system-UI claims; this is a launcher-owned surface.

## Visual direction

- Use the Metro Fluent Mobile design tokens and card components.
- Keep information hierarchy strong and content-dense enough to be useful without becoming cluttered.
- Use Fluent surfaces/materials sparingly; maintain contrast and opaque fallbacks.
- Respect dynamic type/font scaling, 48dp touch targets, screen readers, and reduced motion.
- Use subtle entrance/page transitions; no parallax or animated metrics by default.

## Acceptance criteria

1. Start remains the primary Home page and retains its live-tile identity.
2. Dashboard can be disabled completely without affecting Start, Search, Apps, or Customize.
3. Enabling/disabling and card order persist across process recreation and profile switching.
4. Permission denial produces a useful explanation or empty state, never a crash or repeated prompt.
5. Provider failures are isolated and do not block other cards.
6. Horizontal paging does not conflict with Android system navigation.
7. Tests cover disabled state, page switching, reorder, provider loading/empty/error, and permission denial.
8. Screenshots are captured at compact, standard, and tall phone dimensions before calling the design validated.

## Delivery order

- Design and provider contracts can proceed in parallel with Home/Glance and Universal Search.
- Implement the dashboard shell after shared provider contracts stabilize.
- Add individual cards incrementally; do not ship a dashboard full of placeholder cards.
- Keep cloud/account integrations and advanced automation outside the initial dashboard milestone.
