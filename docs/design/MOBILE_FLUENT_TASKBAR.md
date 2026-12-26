# Mobile Fluent Taskbar

Status: Accepted design specification; implementation in progress separately
Date: 26 December 2026
Product: Metro Fluent Mobile

## Vision and core model

Evolve the floating navigation dock into a mobile-first taskbar inspired by Windows 11, Windows Phone and Microsoft Launcher v5, adapted for touch, narrow screens and Android system ownership. This is one shared launcher capability across all experience packs.

The former Action Panel is the expanded state of this taskbar—not a second feature.

- **Compact:** exactly four destinations: Home, Search, Apps and Customize.
- **Expanded:** a panel above the compact bar containing pinned apps and supported quick actions.
- **Customize:** configure pins, capacity and supported actions.

Keep app shortcuts out of the compact navigation row. The expansion handle is visually and semantically separate, not a fifth destination.

## Compact taskbar

- Preserve the four destinations, order, selected state and existing navigation behavior.
- Add an accessible expansion handle/chevron separate from destination controls.
- Keep 48dp minimum touch targets wherever platform layout permits; never shrink targets to fit.
- Adapt to narrow widths, RTL, display cutouts, gesture-navigation insets and large fonts.
- Compact bar remains visible by default. Auto-hide is deferred and off by default.
- Never cover Android system navigation or compete with edge-back gestures.

## Expanded workspace

A bottom-anchored panel opens above the compact bar, which remains stable and visible.

Content order:
1. Pinned apps with real launcher icons and labels.
2. Supported quick actions.
3. Optional controls only after platform capability is verified.
4. Suggestions only in a later opt-in phase.

Responsive grid: up to four columns on common phone widths; reduce on narrow screens and increase on wider screens only while preserving comfortable touch targets. No fixed five-column grid.

Pin capacity options: Minimal 4, Compact 6, Balanced 8 (default), Expanded 12. The panel scrolls within a sensible maximum height, preserves system insets and avoids the keyboard. Pinned apps take priority on small screens.

## App shortcuts and pinning

- Use real installed-app icons and current labels.
- Pin/unpin from Search, Apps and Taskbar.
- Support reorder by drag where reliable and accessible move-up/down alternatives.
- Context actions: Open, Pin/Unpin, App info, Add to Home/Remove from Home where applicable.
- Launch closes the expanded panel by default.
- Handle removed/disabled packages safely.
- Use stable package/component identity and shared pin state across Search and Apps. Home placement remains independent: pinning to Home must not silently pin to Taskbar and vice versa.
- Keep icon/label resolution dynamic rather than persisting bitmaps.

## Android quick-action capability boundaries

Each action must be classified as direct public API, system panel, Settings destination or unavailable. Candidate actions include Wi-Fi/Internet, Bluetooth, flashlight, rotation, sound, location and battery settings; only verified supported actions may ship.

- No fake toggles or unverified state.
- Restricted operations route to platform UI.
- No hidden APIs, root, device-admin or accessibility-service workaround.
- Request permissions only when necessary, with explanation and safe fallback.
- Missing hardware, denied permissions and OEM restrictions must be handled safely.

## Intelligence and optional controls

Android owns Recents and task/window switching. Do not enumerate processes or infer active state unreliably. Do not request Usage Access for MVP indicators. Running indicators may be added only with a documented reliable signal and justified privacy/permission profile.

Notification badges are later, optional and permission-aware; never expose notification contents. Recent/frequent suggestions are opt-in, transparent and clearable; manual pins always win.

Brightness is deferred. Prefer opening Android's system brightness panel. Direct adjustment requires verified public API behavior and any special permission; respect auto-brightness and never present a Settings shortcut as a slider.

## Gestures and navigation

- Tap handle to expand/collapse.
- Optional upward swipe only from a clearly defined handle region; do not steal system gestures.
- Swipe down on panel or tap handle to collapse.
- Outside tap collapses when not selecting a destination.
- Android Back collapses panel first.
- Destination selection navigates normally and closes panel.
- Handle rotation, resize, keyboard visibility, process recreation and resume safely.
- Search opened from taskbar preserves current query/focus semantics.

## Appearance and experience packs

Shared behavior: calm compact bar; one coherent expanded surface; clear pressed/focused/selected/disabled/expanded states; subtle interruptible motion; reduced-motion support; translucency only when performant with opaque fallback; light/dark, contrast, accent, RTL and insets respected.

- Fluent Mobile: restrained Mica-like surface.
- Modern Metro: crisp typography and controlled bold accents.
- Classic Mobile: compact, high-contrast surfaces.
- XP Nostalgia: nostalgic styling without changing behavior or semantics.

## Customization and persistence

Customize section:
- Capacity preset (4/6/8/12).
- Pin management and reorder.
- Supported quick-action visibility/order.
- Optional labels/density.
- Auto-hide, suggestions and badges only when later implemented; off by default.
- Reset with confirmation and live preview that does not imply unsupported capabilities.

Persist a versioned config: ordered stable app IDs, quick-action IDs, capacity/density, optional behavior preferences and schema version. Include it in local profile backup/restore. Unknown actions and missing packages must not break import. Existing compact navigation and current Home layout must survive migration.

## Accessibility, privacy and resilience

- TalkBack labels/roles and expanded/collapsed state.
- Logical focus order from navigation to handle to panel.
- Non-drag reorder alternatives.
- RTL, large font scale, keyboard, high contrast and reduced motion support.
- Do not expose notification content or app usage by default.
- Suggestions and usage-derived features opt-in, transparent and clearable.
- No Contacts, Calendar, Location, Notifications or Usage Access permission required for basic taskbar use.

## Delivery phases

1. Compact taskbar foundation: visual refinement, expansion affordance, insets and accessibility.
2. Pinned-app workspace: expanded state, responsive grid, pin/unpin, reorder, launch, real icons, persistence and stale-package handling.
3. Supported quick actions: capability registry and fallback/permission tests.
4. Advanced customization and profile backup/restore; brightness only if platform constraints permit.
5. Optional intelligence only where accuracy and privacy justify it.

## Acceptance criteria

- Four compact destinations remain stable and independently operable.
- Handle is separate from navigation and accessible.
- Expand/collapse and Android Back work without stealing system gestures.
- No overlap with system navigation, keyboard or cutouts.
- Responsive grid retains comfortable targets.
- Pins are real, launchable, reorderable and persistent.
- Search and Apps pin state is consistent; Home placement remains independent.
- Missing packages, denied permissions and unsupported hardware are safe.
- No fake toggles, hidden APIs or process inference.
- RTL, large font, themes and all experience packs remain supported.
- Build, emulator and physical-device acceptance are reported separately.


## Implementation status and current acceptance gaps — 26 December 2026

- Core taskbar configuration and quick-action capability catalog are merged. The config supports ordered stable app IDs, quick-action IDs and the four capacity presets.
- Android expanded workspace, pinning, capacity/density/label controls, non-drag reorder actions and quick-action panel are being implemented in separate PRs. These are not yet a single integrated release.
- Quick-action panel currently routes only to public Android panels or Settings destinations. Flashlight remains excluded from the panel until a user-explained runtime permission and hardware-capability flow exists.
- Taskbar capacity/density/label preferences have both a platform-neutral model and an Android UI implementation under review; reconcile these paths into one persisted configuration before release.
- Profile backup/restore is being extended to preserve taskbar configuration independently per profile. Android export/import wiring must pass the active profile's taskbar config to the archive codec.
- Emulator startup uses the declared HOME intent filter. A passing build alone is insufficient: the taskbar pin/expand/customize/reorder smoke checks must pass before release.


## Consolidated runtime implementation

The Android implementation is now consolidated in PR #98 rather than spread across competing MainActivity branches. It includes:
- Pinned-app workspace and 4/6/8/12 capacity selection.
- Compact/Comfortable density and app-label visibility.
- Long-press actions for launch, move earlier/later, unpin and App info.
- Scrollable quick-action area with safe Android panel/Settings destinations.
- Customize controls for quick-action visibility and order.
- Per-profile taskbar state, with backup export/import carrying pins and quick-action IDs.

The current acceptance gate is exact-head Android Release build plus emulator interaction coverage. Physical-device acceptance still follows a published GitHub Release.


## Runtime review follow-up

The pinned-app long-press now opens the action sheet (Launch, Move earlier/later, Unpin, App info) instead of immediately unpinning. The emulator acceptance script checks the menu and explicitly selects Unpin. This keeps reorder and App info reachable from the expanded taskbar.
