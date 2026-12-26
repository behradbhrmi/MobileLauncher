# v0.5.0 Visual Rebase — Metro Fluent Mobile

Status: Active implementation on `redesign/metro-fluent-visual-overhaul`
Evidence: four device screenshots in `docs/test-results/v0.5.0/`
Baseline: v0.5.0

## Decision

The v0.5.0 screenshots are not accepted as a faithful implementation of the approved Metro Fluent Mobile direction. This is a composition and component-system problem, not a minor spacing pass. The visual rebase must restore Windows Phone / Windows 10 Mobile Start identity, then refine it with Windows 11 Fluent materials and mobile ergonomics.

The approved design contract remains authoritative:
- `METRO_FLUENT_MOBILE_2_UI_REFINEMENT.md`
- `START_SCREEN.md`
- `FLUENT_DESIGN_SYSTEM.md`
- `CORE_WIREFRAMES.md`

## Screenshot findings

### Shared shell
- The generic Android title/action bar repeats “Metro Fluent” above every destination and wastes valuable phone viewport height.
- The four-destination dock is recognizable, but its selected state and expanded workspace need to feel like one launcher-owned navigation system.

### Home
- The current screen is still a header + search card + generic tile cards, not a deliberate Start canvas.
- The oversized “Start.” hero and subtitle repeat the destination identity and push the tile canvas down; the approved wireframe calls for a compact date/time header.
- The default Metro Fluent pack uses a hash-selected eight-color palette, producing unrelated orange, magenta and purple tiles. This contradicts the approved coherent theme palette.
- Tiles use the same horizontal icon-and-copy composition regardless of content type. Clock, battery and app shortcuts need distinct content hierarchy and size-aware layouts.
- The clock tile dominates while the remaining tiles do not form a recognizable, balanced tile mosaic.

### Universal Search
- Every result row reserves space for multiple large text buttons. App results show Open, Pin and Taskbar simultaneously, compressing the actual result content.
- Search rows should be compact and content-first. Tapping the row performs the primary action; less frequent actions belong in one contextual overflow menu.
- Media thumbnails and metadata are useful and must be retained.

### Expanded taskbar
- The expanded workspace reads as a large generic sheet with default Android rectangular buttons.
- Quick actions should use compact Fluent controls with consistent iconography, tonal surfaces and 48dp touch targets.
- Pinned apps should remain a compact launcher workspace, not a second app catalog.

## Implementation scope

1. Remove the redundant native title/action bar while preserving Android status/navigation bars and system gesture behavior.
2. Replace the oversized Home hero with the compact date header defined in the Start Screen wireframe; apply the active experience pack's screen-gutter token instead of a fixed oversized page inset.
3. Replace the arbitrary Metro Fluent tile palette with a coordinated blue/teal family; keep XP Nostalgia's distinct palette isolated to that pack.
4. Give clock, battery and app tiles content-specific layouts and restore a recognizable compact/wide/large tile mosaic. Preserve saved tile IDs, order, groups and semantic sizes.
5. Make Search rows compact and tappable. Move Pin to Home, Pin to Taskbar, tile Options and Share into a single contextual action surface. Keep category identity, app icons, thumbnails, metadata, query state and pagination.
6. Replace default rectangular taskbar quick-action buttons with compact, rounded Fluent controls; retain capability-aware Android destinations and existing pin behavior.
7. Keep the four destinations, profile/backup features, Android navigation, touch targets, accessibility labels, RTL and large-font behavior.

## Acceptance gates

- New screenshots for Home, Search (top and lower results), expanded taskbar, Apps and Customize.
- Home must visibly read as a Windows Phone-inspired tile canvas, not a stack of generic horizontal cards.
- Default Metro Fluent colors must be coherent and pack-consistent; no arbitrary magenta/orange/purple palette.
- Search result content must have more width than its contextual controls; app rows must not show three permanent large buttons.
- Expanded taskbar must use compact launcher-native quick-action controls and preserve usable Home viewport.
- Android Release build, existing tests and emulator interaction smoke must pass.
- Review 360dp/393dp/432dp layouts, light/dark, RTL, font scale 1.3, dock clearance and 48dp touch targets.
- Do not call the visual rebase complete from compilation alone. Compare fresh screenshots against the accepted design contracts.
- Physical-device acceptance remains the user's responsibility after a new GitHub Release.
