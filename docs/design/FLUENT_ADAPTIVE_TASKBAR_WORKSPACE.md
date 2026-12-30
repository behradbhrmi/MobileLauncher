# Fluent Adaptive Mobile Taskbar & Workspace

**Status:** Approved product direction; implementation and device validation are pending.  
**Decision date:** 30 December 2026  
**Scope:** Android-first Metro Fluent Mobile shell, with architecture kept compatible with a future Windows companion.

## 1. Product decision

Adopt a combined **Windows-style Adaptive Taskbar (Concept C) + Adaptive Contextual Dock (Concept D)**. The taskbar is a compact, stable navigation foundation with an optional context-aware secondary action area and an expandable Command Center / Productivity Hub workspace.

This is not a desktop taskbar transplanted onto a phone and not a duplicate Android Quick Settings shade. It must remain touch-first, fit narrow screens, preserve Android system navigation, and provide launcher-specific value.

### Default compact layout

The recommended default is **Layout A — Balanced Adaptive Taskbar**:

- Home — opens the Metro live-tile canvas.
- Search — opens Universal Search.
- Apps — opens the full app library.
- Workspace — expands/collapses the Command Center workspace (use a clear upward/downward chevron or handle treatment).

Use compact icon + label treatment for Home, Search and Apps where it fits without crowding. Workspace may use a compact label or a clearly discoverable expansion handle. Validate both icon-only and icon-plus-label treatments on narrow devices, large font scales and RTL layouts. Do not make Customize a permanent primary destination; expose it through Workspace / Settings.

Primary navigation must remain stable and recognizable in all launcher contexts. Contextual actions must never replace Home, Search or Apps.

## 2. Layout profiles

These are profiles over one architecture, not separate implementations:

### A — Balanced Adaptive Taskbar (default)

Three permanent destinations plus Workspace control. Secondary actions stay out of the compact row and appear in context or the expanded workspace.

**Strengths:** clear, learnable, compact, predictable.  
**Risks:** fewer one-tap contextual actions.  
**Mitigation:** expose context actions in a separate contextual toolbar/action region and make the Workspace one tap or swipe away.

### B — Contextual Action Slot (advanced option)

Adds one secondary slot in a stable position. Its action may change with context (e.g. Add on Home, Select in Apps, Filter in Search, Edit sections in Workspace).

**Strengths:** faster access to frequent contextual commands.  
**Risks:** changing meaning can surprise users and cause accidental activation.  
**Mitigation:** keep the slot position fixed, show a clear label/accessibility description, use consistent iconography, animate state changes gently, and allow users to disable it. Never alter primary destinations.

### C — Pinned-App Taskbar (optional profile)

Adds a configurable pinned/favorite app shortcut in the compact row, with the full pinned-app collection in Workspace.

**Strengths:** Windows-taskbar familiarity and faster app launching.  
**Risks:** steals scarce navigation width and may visually demote primary destinations.  
**Mitigation:** optional only; reserve a bounded slot, support user-selected shortcut, and fall back to Workspace when width/accessibility constraints make it unsuitable.

Start implementation and usability validation with A. Build shared extension points so B and C can be added without branching the navigation model.

## 3. Workspace: Command Center + Productivity Hub

The expanded workspace opens **above** the fixed compact taskbar. The taskbar remains visible and does not become part of the workspace scroll view.

Suggested sections, all independently configurable:

1. Quick actions / system shortcuts — route to supported Android-owned panels or APIs; do not imply that ordinary apps can silently toggle restricted system settings.
2. Pinned apps — user-controlled shortcuts, separate from primary navigation.
3. Media — playback state and supported media actions.
4. Notifications and recent activity — only with explicit permissions and clear privacy behavior.
5. Productivity — optional calendar, tasks, notes, reminders and selected information providers.
6. Widgets / status — user-selected glanceable information, not fabricated data.
7. Workspace customization — reorder, show/hide, size/density and shortcut management.

The Workspace is not a second Home screen:
- Home is the personal live-tile canvas and primary app-launching surface.
- Apps is the complete app catalog.
- Search is universal discovery and command entry.
- Workspace is quick access, system controls, pinned shortcuts, recent activity and optional productivity information.

Provide three expansion states: **closed, peek and expanded**. Peek should expose a small, useful subset (for example pinned shortcuts and essential actions); expanded shows the full configurable vertical workspace. Preserve Home/Apps/Search context when opening and closing.

## 4. Contextual actions

Context changes may update only the secondary action region. The primary navigation remains unchanged.

| Context | Example secondary actions |
|---|---|
| Home | Add tile, Edit, Organize |
| Home editing | Add, Resize, Move, Done |
| Apps | Sort, Filter, Select |
| Apps multi-select | Select all, Pin, Group, More |
| Search | Filters, View options |
| Workspace | Edit sections, Add widget |
| Media | Play/Pause, Next, Output |

Actions must be real, state-aware commands. Do not show unavailable or unsupported actions as active controls. Destructive actions require confirmation where appropriate. Provide accessible names and keyboard/mouse equivalents for future Windows support.

## 5. Interaction, layout and accessibility requirements

- Minimum interactive target: 48dp; aim for approximately 56dp for primary taskbar controls.
- The full target region must be clickable; decorative glyphs and overlays must not intercept touches.
- Keep the taskbar at a measured, fixed height. Respect Android gesture/navigation insets and display cutouts.
- Workspace content must have bottom clearance above the taskbar and system navigation area.
- Workspace scrolling must be independent; avoid nested or competing scroll containers.
- Provide a dedicated expansion handle/control. Support tap and carefully arbitrated swipe gestures; do not steal normal content scrolling or Android edge-navigation gestures.
- Android Back should close topmost overlays first, then collapse an expanded workspace, then follow normal navigation.
- Define deterministic closed/peek/expanded transitions and avoid layout jumps when keyboard/IME appears.
- Preserve scroll position and current screen context when appropriate.
- Support RTL, font scaling, TalkBack, keyboard and mouse input.
- Respect reduced-motion/accessibility settings; motion should be purposeful and brief.
- Maintain coherent Fluent surfaces, elevation, spacing, iconography and light/dark theme behavior.

## 6. Risks and mitigations

| Risk / criticism | Required solution |
|---|---|
| Compact row becomes overcrowded | Keep only Home, Search, Apps and Workspace in default mode; move pins and most controls into Workspace. |
| Workspace duplicates Android Quick Settings | Prefer launcher-specific shortcuts, pinned apps and productivity; route system actions through supported Android APIs/panels and avoid pretending to own system controls. |
| Expansion gestures conflict with scrolling or system navigation | Dedicated handle, explicit tap, bounded swipe zones, three snap states and emulator/device gesture tests. |
| Contextual actions make navigation unpredictable | Primary destinations are immutable; contextual controls have a separate region and stable slot. |
| Productivity Hub becomes a second Home screen | Optional sections, prioritization, hide/reorder, peek state and independent vertical scrolling. |
| Small controls are hard to touch | 48dp minimum / 56dp target, adequate spacing, full hitboxes and accessibility tests. |
| Pinned apps displace navigation | Keep pins in Workspace by default; optional compact pinned profile only. |
| Dynamic content drains battery or leaks data | Provider-based opt-in updates, lifecycle-aware refresh, privacy disclosure, permission denial/revocation handling and local-first defaults. |
| Customization creates too many combinations | Ship A as default; expose B/C as profiles only after stable shared architecture and test coverage. |

## 7. Customization model

Users should eventually be able to configure:
- Taskbar profile (A default, B contextual slot, C pinned-app variant).
- Contextual action slot visibility and preferred actions.
- Pinned apps and ordering.
- Workspace sections: show/hide, order, size/density and widget arrangement.
- Compact labels and density, subject to accessibility minimums.
- Expansion behavior and optional gestures.

Do not expose every low-level setting at once. Use sensible presets and progressive disclosure. Store preferences in versioned, per-profile launcher configuration and include them in backup/restore.

## 8. Suggested architecture boundaries

Use the existing project architecture as the source of truth; do not perform a broad rewrite just to match these conceptual names. The implementation should progressively separate:

- Navigation state and stable primary destinations.
- Context/action registry and context-to-action mapping.
- Taskbar profile/configuration.
- Workspace section model, ordering and visibility.
- Platform capability adapters for Android system actions, media, notifications and data providers.
- Shared Fluent presentation primitives and accessibility semantics.

Keep platform-specific APIs behind adapters. Preserve the possibility of a future Windows companion, but do not assume Android implementations can be reused as a Windows shell.

## 9. Parallel delivery tracks

Run these tracks independently where file ownership permits; coordinate shared UI entry points to avoid competing edits to the same activity/layout files.

1. **Taskbar interaction and visual foundation:** audit current compact/expanded dock, document measured layout/insets, implement stable A layout and target sizing; retain existing touch-hitbox fixes.
2. **Workspace structure and content:** inspect existing expanded panel; fix fixed-taskbar/independent-scroll/bottom-clearance architecture; organize pinned apps, quick actions and optional productivity sections.
3. **Contextual action framework:** map current screens and multi-select states to actions; define stable secondary slot, command availability and accessible labels; prototype profile B without replacing primary navigation.
4. **Configuration and profile persistence:** assess current taskbar settings/profile/archive implementation; design migration-safe settings for A/B/C, contextual actions and workspace sections.
5. **Performance and validation:** measure Apps navigation and workspace open/close; test cold/warm navigation, scroll, IME, Android Back, rotation/configuration, RTL, font scale, TalkBack and narrow screen layouts.

Merge only after exact-head CI and relevant emulator interaction tests pass. Avoid parallel branches editing the same high-conflict UI file; consolidate or stack dependencies deliberately.

## 10. Acceptance criteria

- Default compact taskbar visibly and consistently exposes Home, Search, Apps and Workspace.
- Primary navigation remains stable during Home editing, Apps multi-select, Search and Workspace contexts.
- Workspace expands above the taskbar; the taskbar remains fixed and usable.
- No workspace content is obscured by the taskbar or Android system navigation area.
- Workspace and Home content scroll independently without gesture conflicts.
- Expansion/collapse works by explicit control; swipe behavior is bounded and does not break Android navigation.
- All controls meet touch-target requirements and have accessible labels.
- Contextual actions are correct for each context and unavailable commands are not shown as active.
- Profile/configuration changes persist across process restart and backup/restore with safe schema migration.
- A/B/C profiles are visually and functionally distinguishable; A remains the default.
- Android Release build, Core tests and emulator interaction smoke pass on the exact commit before merge.
- Device acceptance is requested only when a meaningful installable build is available.

## 11. Decision status

**Approved:** C + D combined architecture; Layout A default; B and C as optional profiles; stable Home/Search/Apps primary navigation; Workspace expansion control; integrated Command Center + optional Productivity Hub; critique/mitigation requirements above.

**Not yet approved as final pixel geometry:** exact spacing, icon sizes, labels, surface treatment, contextual slot placement and peek-state composition. Validate with screenshots and real-device interaction before freezing those details.
