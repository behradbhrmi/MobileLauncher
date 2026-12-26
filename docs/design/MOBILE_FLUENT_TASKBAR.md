# Mobile Fluent Taskbar

Status: Accepted design specification; implementation not started
Date: 26 December 2026
Product: Metro Fluent Mobile

## Vision

Evolve the existing floating navigation dock into a **Mobile Fluent Taskbar**: a compact, touch-first launcher control that keeps core navigation immediately reachable and reveals a richer quick-access workspace on demand.

The inspiration is the usefulness and hierarchy of a Windows taskbar, adapted to a phone rather than miniaturizing a desktop taskbar. It combines ideas from Windows 11, Windows Phone, Android launchers and Microsoft Launcher v5, but remains native to Android interaction, screen constraints and system ownership.

The taskbar is one shared launcher capability. The four experience packs may restyle it, but must not change its information architecture, behavior or Android capability rules.

## Core design decision: one taskbar, two states

The Action Panel is not a second feature or a separate component competing with the dock. It is the expanded state of this taskbar.

1. **Compact state:** the existing four navigation destinations remain visible and unchanged.
2. **Expanded state:** a panel rises above the compact bar and presents pinned apps, supported quick actions and optional controls.
3. **Customization state:** users configure the expanded content and taskbar behavior from Customize.

Do not add pinned app icons to the compact navigation row. Keeping navigation and app shortcuts in separate layers protects touch targets and prevents the compact bar becoming crowded on narrow phones.

## Compact taskbar

- Preserve exactly four primary destinations: Home, Search, Apps and Customize.
- Preserve their existing order, selected state, accessibility semantics and navigation behavior.
- Add a visually quiet expansion handle/chevron that is clearly separate from the four destinations; it is not a fifth destination.
- Keep the compact bar height and horizontal padding appropriate for small phones. Each interactive target must remain at least 48dp where platform layout permits.
- Use an adaptive layout for narrow widths, display cutouts, gesture-navigation insets, RTL and large font settings. Never shrink hit targets to fit.
- The default collapsed state remains visible; auto-hide is an optional later setting and is off by default.
- The taskbar must not cover Android's system navigation or compete with edge-back gestures.

## Expanded taskbar workspace

A bottom-anchored surface opens above the compact taskbar. The compact bar remains stable and visible as the panel's navigation anchor.

Recommended content order:

1. **Pinned apps** — manually selected favorites with real launcher icons and short labels.
2. **Quick actions** — only actions that have a valid, declared Android implementation or a reliable Settings/system-panel destination.
3. **Optional controls** — brightness or other controls only after platform capability, permission and state semantics are verified.
4. **Optional suggestions** — a later, opt-in area; never displace manual pins.

The panel uses a responsive grid, not a fixed desktop-like taskbar row. Start with up to four columns on common phone widths and reduce columns on narrower windows when needed to preserve comfortable touch targets. Wider devices may gain columns. Do not hard-code five columns.

Pinned-app capacity is a user preference, not a requirement to fill every visible cell:
- Minimal: 4 pins
- Compact: 6 pins
- Balanced: 8 pins (default)
- Expanded: 12 pins

The panel may scroll when content exceeds its available height. It must have a sensible maximum height, preserve system-navigation clearance and avoid covering the keyboard. On small screens, prioritize pinned apps and let quick actions scroll below them.

## App shortcuts and unified pinning

- Use the installed app's real launcher icon and current label, resolving icon data at render time.
- Allow pin/unpin from Search results, Apps and the taskbar's own customization/context menu.
- Support manual reorder, including drag-and-drop where touch interaction is reliable; provide accessible move up/down alternatives.
- Long-press or an explicit overflow action offers: Open, Pin/Unpin, App info, Add to Home/Remove from Home where applicable, and shortcut settings.
- Launching an app closes the expanded taskbar by default.
- Missing, disabled or uninstalled packages are handled safely; stale pins can be removed or repaired without crashing.
- Keep one stable app identity (package/component) and a shared shortcut repository where practical, while keeping placement independent. Pinning an app to Home must not silently pin it to the taskbar, and removing it from one surface must not unexpectedly remove it from another.
- Search and Apps should reflect the same pin state immediately after changes.

## Quick actions and Android capability registry

Each quick action must declare one of these capability classes:
- Direct operation: public Android API supports the operation for an ordinary launcher app.
- System panel: open the platform-provided panel.
- Settings destination: open a reliable Settings screen.
- Unavailable: do not offer the action.

Candidate actions include Internet/Wi-Fi settings, Bluetooth settings, flashlight, rotation settings, sound settings, location settings and battery settings. The final selectable list must be based on verified API/device support, not this aspirational list.

Rules:
- Never render a fake toggle or claim a state that the launcher cannot reliably read.
- Restricted actions route to the relevant Android system UI instead of attempting hidden APIs.
- No accessibility-service, device-admin, root or other elevated privilege workaround to imitate Quick Settings.
- Ask for a permission only when a chosen feature genuinely requires it, explain why, and offer a safe fallback.
- Missing hardware, denied permissions, OEM restrictions and unsupported Android versions must produce a clear disabled/omitted state or a safe destination.

## Taskbar intelligence: realistic Android boundaries

The design may show a subtle running/active indicator only when a reliable supported signal exists. It must not promise a Windows-style list of all running windows or process management.

- Android owns Recents and task/window switching; the launcher does not replace that system surface.
- Do not enumerate processes or infer running state from unreliable background-service assumptions.
- Do not request Usage Access solely to imitate desktop taskbar indicators.
- If a future implementation uses an approved signal, document its accuracy, permission requirements, privacy impact and API-level coverage. Otherwise omit the indicator.
- Notification badges are optional future work and must be permission-aware; never expose notification contents in the taskbar.
- Recent/frequent app suggestions are opt-in, explain their data source and offer disable/clear controls. Manual pins always take priority.

## Brightness and optional system controls

Brightness is not part of the first implementation phase.

If added later:
- Prefer opening the Android brightness/system panel where available.
- Direct adjustment requires the correct public API and any special permission, requested only after an explanation and explicit user action.
- Respect automatic brightness. Do not silently disable it or misrepresent a Settings shortcut as a working slider.
- Show automatic/manual state only when it can be read reliably.

## Gestures, dismissal and navigation

- Tap the expansion handle to expand/collapse.
- Swipe upward from a clearly defined taskbar handle region may expand; do not steal normal Home/Back/edge gestures.
- Swipe down on the panel or tap the handle to collapse.
- Tapping outside the panel collapses it when the tap is not on a dock destination.
- Android Back collapses the panel first.
- Selecting a destination continues to navigate normally and closes the panel unless a later tested interaction requires otherwise.
- Handle rotation, window resize, keyboard visibility, process recreation and app resume without leaving stale expanded state.
- Opening Search from the taskbar preserves existing Search behavior and focus semantics.

## Appearance and experience packs

Shared behavior:
- Compact bar remains visually calm and legible.
- Expanded workspace uses a single coherent surface with clear section hierarchy, not nested cards for every icon.
- Provide pressed, focused, selected, disabled, unavailable and expanded/collapsed states.
- Use subtle, interruptible motion and support reduced motion.
- Use blur/translucency only when platform support and performance allow; provide an opaque/translucent fallback.
- Respect light/dark themes, accent colors, display cutouts, insets and contrast settings.

Pack expression:
- Fluent Mobile: restrained Mica-like layered surface and subtle accent.
- Modern Metro: crisp typography and bold but controlled accent blocks.
- Classic Mobile: compact, high-contrast surfaces.
- XP Nostalgia: nostalgic framing and palette without changing layout semantics.

## Customization

Expose taskbar settings in Customize, grouped under a dedicated Taskbar section:
- Expanded panel pin capacity (Minimal / Compact / Balanced / Expanded).
- Pinned app management and reorder.
- Quick-action visibility and order, limited to supported actions.
- Optional labels/density controls where legibility remains acceptable.
- Optional auto-hide (later; default off).
- Optional recent suggestions and notification indicators (later; both off by default).
- Reset taskbar layout with confirmation.

Provide a live preview, but do not make the preview imply a capability unsupported on the device.

## Persistence, profiles and backup

Persist a versioned taskbar configuration:
- ordered stable app identifiers;
- ordered quick-action identifiers;
- capacity/density and label preferences;
- optional behavior preferences;
- schema version.

Resolve icons and labels at render time. Include taskbar configuration in the existing local profile backup/restore format. Import must tolerate missing packages and unknown future action IDs without failing the whole profile. Named profiles may later have separate taskbar layouts, but default migration must preserve existing pins and avoid silently changing the user's compact navigation.

## Accessibility, privacy and resilience

- Every icon-only control has a meaningful TalkBack label and role.
- Expose expanded/collapsed state and explicit expand/collapse accessibility actions.
- Maintain logical focus order from compact destinations to handle and then panel content.
- Support large font scale, RTL, keyboard navigation where applicable, high contrast and reduced motion.
- Provide non-drag reorder alternatives.
- Do not expose notification content or sensitive app usage by default.
- Suggestions and usage-derived features are opt-in, transparent and clearable.
- Never request Contacts, Calendar, Location, Notifications or Usage Access as a prerequisite for basic taskbar use.

## Delivery phases

### Phase 0 — Design and architecture (this PR)
- Establish one taskbar concept and explicitly fold the Action Panel into its expanded state.
- Define component boundaries, data ownership, accessibility contract, Android capability boundaries and acceptance matrix.
- No runtime behavior changes.

### Phase 1 — Compact taskbar foundation
- Refine compact bar spacing, selected state, expansion affordance and insets.
- Preserve four destinations and existing navigation behavior.
- Add component-level and emulator coverage for narrow widths, RTL and large fonts.

### Phase 2 — Pinned app workspace
- Add expanded/collapsed state and responsive panel.
- Add pin/unpin, reorder, launch, real icons, persistence and stale-package handling.
- Integrate Search and Apps pin state without coupling Home tile placement.

### Phase 3 — Supported quick actions
- Implement capability registry and only verified direct/system-panel/Settings actions.
- Add permission-denial, unavailable-hardware and fallback tests.

### Phase 4 — Advanced controls and customization
- Add taskbar settings, profile backup/restore integration and optional brightness only if platform constraints permit.
- Consider optional auto-hide after gesture/navigation validation.

### Phase 5 — Optional intelligence
- Evaluate reliable active-app indicators, notification badges and opt-in suggestions.
- Omit any feature that needs misleading process inference or excessive permissions.

## Acceptance criteria

- Four compact navigation destinations remain visible, stable and independently operable.
- Expansion handle is visually and semantically distinct from navigation.
- Panel expands/collapses by handle and Android Back, without stealing system gestures.
- No panel content overlaps Android system navigation, keyboard or display cutouts.
- Four-column phone default adapts down on narrow screens and up on wider screens while retaining 48dp targets.
- Pinned app icons and labels are real, correct, launchable, reorderable and persistent.
- Search, Apps and taskbar expose consistent pin state while Home placement remains independent.
- Missing packages, permission denial, unavailable hardware and process recreation are safe.
- Quick actions never show fake state or invoke restricted hidden APIs.
- Brightness and intelligence features remain deferred until their permissions and accuracy are justified.
- Layout works in RTL, large font scale, light/dark themes and all experience packs.
- Automated build, emulator interaction and physical-device acceptance are reported separately.

## Relationship to prior Action Panel proposal

The earlier `EXPANDABLE_ACTION_PANEL.md` proposal is consolidated into this specification. There is no separate Action Panel component or competing lifecycle. Its pinned apps, quick actions, optional brightness, profile and visual ideas are retained here, with the compact/expanded taskbar as the single product model. This specification supersedes the earlier five-column default with an adaptive four-column phone baseline and explicitly preserves navigation/app-shortcut separation.
