# Expandable Action Panel

Status: Proposed product feature / design specification  
Date: 26 December 2026  
Inspiration: User-provided screenshot of Microsoft Launcher v5 expanded dock action panel.

## Product intent

Add an optional, expandable **Action Panel** attached to the existing floating dock. It provides a second layer of frequently used app shortcuts and supported quick actions without permanently occupying the Home canvas.

This is an interaction inspiration, not a pixel-for-pixel recreation of Microsoft Launcher v5. The feature must feel native to **Metro Fluent Mobile**, remain touch-first, and adapt its appearance to all four experience packs.

The Action Panel is a shared launcher capability. Experience packs change its visual treatment, not its core behavior or available capabilities.

## Reference observations

The supplied Microsoft Launcher v5 screenshot shows:

- A translucent, expanded surface rising above the bottom dock.
- A small chevron/handle indicating expand/collapse.
- A settings affordance for panel configuration.
- Two rows of pinned application shortcuts.
- A central app-drawer shortcut among the first row.
- A row of quick system-action icons.
- A brightness slider with an automatic-brightness indication.
- The panel coexisting with Android's system navigation bar.

The reusable idea is the **expandable dock as a contextual quick-access surface**, combining pinned apps and system shortcuts in one reachable place.

## Placement and relationship to existing navigation

- Preserve the four existing dock destinations: Home, Search, Apps and Customize.
- Add a subtle expansion handle to the dock; the handle is not a fifth destination.
- The collapsed state retains the current dock footprint and behavior.
- Expanding opens the Action Panel above the dock. The dock remains visible and stable at the bottom of the launcher content.
- The Action Panel must not replace Home tiles, Universal Search, Apps, Android's notification shade, or Android system navigation.
- Do not display the panel over Android's navigation gesture area or obscure the system navigation affordance.

## Interaction model

### Collapsed state

- Show a discoverable but visually quiet chevron/handle associated with the dock.
- Tap the handle or swipe upward from the dock region to expand.
- Keep existing dock destination taps unchanged.
- Avoid accidental expansion when the user is tapping a dock destination.

### Expanded state

- Show a bottom-anchored, vertically scrollable surface above the dock.
- Include a drag handle, optional panel title, and settings/customize affordance.
- Present user-pinned app shortcuts first, followed by configured quick actions and optional controls such as brightness.
- Use a responsive grid sized for phone width; default to five columns on common phone widths where labels fit, otherwise adapt.
- Keep the app drawer shortcut available as a clear route to the full Apps destination; do not make it an unconfigurable duplicate if the user chooses another layout.
- Permit tapping a shortcut to launch its app. Close the panel after launch by default, with a future preference to keep it open where Android activity behavior permits.
- Quick actions execute only when the platform grants the required capability; unsupported actions open the relevant Android system settings or panel instead.

### Dismissal and navigation

- Swipe downward on the panel or tap the handle to collapse.
- Tapping outside the panel collapses it when the touch is not on the dock.
- Android Back collapses the expanded panel before navigating away from the launcher.
- Preserve Android system Back/Home/Recents and edge gestures.
- Handle rotation, window resizing, keyboard visibility and app resume without leaving the panel in an invalid state.

## Panel content and customization

### Pinned apps

- Users can add, remove and reorder app shortcuts.
- Use each installed app's real launcher icon and label.
- Provide an accessible long-press/context menu: Open, Remove from panel, App info, and (where appropriate) Pin to Home.
- Support one or more configurable rows; begin with a sensible default rather than filling the panel with every installed app.
- If an app is uninstalled or disabled, gracefully remove or mark the stale shortcut and allow repair.
- Keep panel shortcuts independent from Home tile ordering unless the user explicitly chooses a shared shortcut source.

### Quick actions

- Users can choose, reorder and hide supported quick actions.
- Candidate actions include Wi-Fi/Internet settings, Bluetooth settings, airplane-mode settings, flashlight, screen rotation settings, sound/vibration settings, location settings, battery saver settings and other actions supported by the Android version/device.
- Each action must declare its capability type: direct supported action, Android system panel, settings deep link, or unavailable.
- Do not display an action as an active toggle when the launcher cannot read or change its state.
- Show a clear state indicator only when the state is reliably available.
- Permission denial, missing hardware, unsupported OS versions and OEM restrictions must result in a safe fallback, not a dead control.

### Brightness

- Brightness control is optional and user-configurable.
- Prefer the Android system brightness panel/control when direct adjustment is not permitted.
- Direct brightness adjustment must request and explain any required special permission (such as write system settings) before use.
- Respect automatic brightness. Do not silently disable it; show the current mode and offer the system brightness settings when changing modes is restricted.
- Never imply that a slider is controlling brightness if it is only opening a system panel.

### Profiles and context

- In a later phase, support named Action Panel profiles such as Home, Work and Travel.
- Profile switching must be explicit or based on an opt-in user rule; do not infer sensitive context or silently replace pinned shortcuts.
- A future contextual/recent suggestions row may be offered as optional. Manual pins always take precedence and must never be displaced without consent.

### Home tile integration

- A future option may allow selected Home tiles to appear as panel shortcuts.
- Initially, panel shortcuts should be independent to avoid unexpected changes to Home layout.
- Do not duplicate live tile data or imply that a static shortcut is a live tile.

## Visual design and experience packs

Shared layout rules:
- Bottom-anchored, rounded surface with a clear drag handle.
- Fluent layered surface and subtle elevation; use blur/translucency only where performance and platform support allow.
- Strong contrast for icon and label states, with visible pressed, focused, selected, disabled and unavailable states.
- Comfortable touch targets (aim for at least 48dp).
- Consistent icon sizing, label truncation and spacing.
- Respect light/dark theme, display cutouts, gesture navigation and edge-to-edge insets.
- Avoid excessive card nesting or oversized blue blocks.

Pack expression:
- **Fluent Mobile:** restrained Mica-like surface, layered translucency, subtle accent, refined motion.
- **Modern Metro:** bold accent blocks and crisp typography with a clear tile-like grid.
- **Classic Mobile:** simpler high-contrast surfaces and compact shortcut treatment.
- **XP Nostalgia:** distinctive nostalgic colors and icon framing, without forcing every panel section into identical saturated cards.

The active pack changes colors, typography, surface, corner treatment and motion tokens only. It must not change shortcut order, panel semantics, system capability, or interaction behavior.

## Accessibility, privacy and resilience

- Provide meaningful TalkBack labels for app shortcuts, quick actions, brightness controls and panel state.
- Expose expanded/collapsed state and accessible expand/collapse actions.
- Support large font scale, RTL, keyboard navigation where available and high-contrast system settings.
- Do not expose notification contents or sensitive app data in this panel.
- Optional recent suggestions must be opt-in, explain their data source and offer a disable/clear control.
- Preserve pinned items across process restart and profile backup/restore.
- Handle missing permissions, removed apps, unavailable hardware and Android-version restrictions without crashes.
- Do not use accessibility-service privileges to simulate restricted system toggles.

## Android platform constraints

An ordinary launcher app cannot assume unrestricted control of Android system settings. In particular, airplane mode and Wi-Fi state changes are restricted on modern Android versions; OEM and API-level behavior also varies for other toggles.

Implementation must classify each quick action and use only supported public APIs:
1. Direct operation only when the app is authorized and the API supports it.
2. Open the corresponding Android system panel when available.
3. Otherwise deep-link to the relevant Settings screen.
4. If no reliable destination exists, omit the action from the selectable list.

Do not request device-admin, accessibility-service, root or other elevated privileges merely to imitate a system quick-settings shade. Any exceptional permission must be justified, optional and clearly explained.

## Persistence and data model

Persist a versioned Action Panel configuration alongside launcher preferences:
- ordered pinned app package identifiers and user labels (with labels refreshed from PackageManager);
- ordered quick-action identifiers;
- selected row/grid density and optional label visibility;
- optional brightness-control visibility;
- optional per-profile configurations in a later phase.

Store stable identifiers, not drawable/bitmap instances. Resolve current app icons at render time. Migrate missing or obsolete entries safely and preserve user order where possible. Include configuration in launcher profile backup/restore, with graceful handling when imported packages are not installed.

## Motion and performance

- Use a short, interruptible expand/collapse animation with reduced-motion support.
- Avoid expensive real-time blur on low-end devices; use a translucent fallback surface.
- Do not repeatedly enumerate all installed apps during panel animation.
- Cache only safe app metadata and refresh it when package state changes.
- Avoid keeping the panel expanded over a launched app or after launcher teardown.

## Phased delivery

### Phase 1 — Dock expansion and pinned shortcuts
- Expand/collapse handle and gesture.
- Bottom-anchored panel with pack-aware surface.
- Configurable pinned app shortcuts and app drawer route.
- Persistence, accessibility labels and lifecycle handling.

### Phase 2 — Quick actions
- Capability registry for direct actions, system panels and settings links.
- User selection/reordering/hiding of supported actions.
- Accurate state indicators and safe unsupported-action fallbacks.
- Tests across supported Android API levels and emulator/device variants.

### Phase 3 — Brightness and advanced customization
- Optional brightness control with permission and automatic-brightness handling.
- Configurable density, rows, labels and panel sections.
- Backup/restore integration.

### Phase 4 — Profiles and contextual enhancements
- Optional Home/Work/Travel panel profiles.
- Opt-in suggestions and optional Home tile shortcuts.
- Privacy controls and clear/disable options.

## Acceptance criteria

- Existing four dock destinations continue to work exactly as before.
- The handle expands and collapses the panel by tap and swipe; Back collapses it first.
- Panel does not cover Android system navigation or become trapped under the keyboard/cutout.
- App shortcuts display real icons, launch the correct app, can be reordered/removed, and persist after process restart.
- App drawer route opens Apps.
- Quick actions show only supported operations and route unsupported/restricted actions to the correct system UI.
- No fake toggle state, hidden permission escalation or accessibility-service workaround.
- Brightness control respects automatic mode and permissions, or opens the system control.
- Layout passes narrow-screen, RTL, large-font, light/dark and all four experience-pack checks.
- Reduced-motion and low-performance fallback work.
- Profile backup/restore preserves configuration and handles missing packages.
- Automated emulator tests and physical-device acceptance are reported separately.

## Relationship to current refinement work

The Action Panel is a new feature track. It should be planned alongside the v0.4.1 Search/Home/Apps/Customize polish, but should not delay critical Search correctness or tile usability fixes. Implement it in independently reviewable phases and keep the first release focused on dock expansion plus pinned app shortcuts.
