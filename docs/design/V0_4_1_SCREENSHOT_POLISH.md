# v0.4.1 Screenshot-Driven UI Polish

Date: 26 December 2026  
Evidence: five device screenshots in `docs/test-results/v0.4.1/`.

This pass responds to the actual v0.4.1 screenshots. It keeps **Metro Fluent Mobile** as the product direction: touch-first, Windows Phone tile composition with Fluent refinement. The active XP Nostalgia pack in the screenshots is a visual theme choice, not a reason to flatten every screen into the same large blue card.

## Screenshot review

### Search

Observed in `Screenshot_2026-12-26-13-25-32-077_...`:

- The Apps group returns Ginger, GitHub and Magisk, but all three rows use the same generic grid glyph instead of their installed application icons.
- Result rows are visually passive. The primary action is implicit in tapping the row and secondary actions are not discoverable.
- Media thumbnails and metadata are already visible, but the row treatment should be consistent with app rows and preserve enough width for long titles.

Required:
- Resolve installed-app icons from the package key in each Apps result; use a category glyph only when a package has disappeared or its icon cannot be loaded.
- Put the primary action and useful secondary action directly on every row. Apps: Open and Pin. Home tiles: Open and Options. Files/media: Open and Share. Categories with no secondary operation show Open only.
- Keep the entire row tappable, but make action chips independently accessible and prevent duplicate activation.
- Preserve category identity, metadata, thumbnails, query state, pagination and permission boundaries.
- Keep long labels readable on narrow screens, large fonts and RTL.

### Home and tiles

Observed in `Screenshot_2026-12-26-13-25-34-678_...` and `Screenshot_2026-12-26-13-26-48-189_...`:

- The small tile set leaves a large blank lower canvas. Do not invent glance data to fill it.
- Clock, battery and app tiles use different content but their sizing and hierarchy can be more deliberate.
- Tile density should be user-controllable without changing the saved semantic tile sizes.
- App tiles must retain real app icons; system tiles must show accurate system data and a graceful unavailable state.

Required:
- Offer Compact, Balanced and Comfortable tile density. Density adjusts tile height and spacing only; it does not rewrite user-selected tile sizes or order.
- Use consistent icon sizing, readable title/detail hierarchy, line limits and ellipsizing.
- Preserve responsive columns, wide/large spanning behavior, group identity, drag/reorder, resize and long-press options.
- Define tile presentation by content type and size: glance data should be prominent; app shortcuts should be immediately recognizable; compact tiles should avoid excess copy.
- Keep Home sparse when the user has few tiles. Future glance providers must use real data and declare refresh, stale, offline, error and privacy behavior.

Future tile capabilities to design and phase:
- Per-tile accent/color selection with accessible contrast and pack-aware defaults.
- Tile-specific content/layout variants and configurable information density.
- Optional notification/badge summaries only when backed by supported Android APIs and explicit user control.
- Group collapse/reorder and clearer drag placement previews.
- Undo for tile removal, resize and rearrangement.
- Provider freshness and privacy controls; hide sensitive tile content on demand.
- Optional secondary Start/dashboard page, never replacing the primary tile canvas.

### Apps

Observed in `Screenshot_2026-12-26-13-25-17-410_...`:

- The three-column grid has real icons and alphabetic sections, but cells are large and use substantial vertical space.
- Keep Grid/List selection, but refine density, label balance, long-name behavior and app launch/pin discoverability.
- Consider a compact app context surface with Launch, Pin to Home and App info. Do not clutter every grid cell with permanent buttons.

### Customize

Observed in `Screenshot_2026-12-26-13-25-08-940_...`:

- Settings sections are tall and visually heavy, particularly with XP Nostalgia's blue surfaces.
- The Restore profile row is only partly visible at the bottom of the captured viewport; confirm that scrolling always reaches and activates the final setting above the dock.
- Reduce card weight and improve settings scanability without shrinking touch targets below 48dp.
- Add a dedicated Home appearance/density area as controls grow; avoid an ever-growing undifferentiated list.

### Shared visual system

- Each experience pack must have a recognizable and coherent identity across Home, Search, Apps and Customize.
- Do not use the same oversized card for every content type. Use hierarchy, spacing, surface roles and category-specific layouts.
- Keep semantic colors and complete light/dark contrast. XP Nostalgia may use saturated tile colors, while Fluent Mobile should use calmer layered surfaces.
- Add consistent pressed, focused, selected, disabled and loading states.
- Preserve system navigation and the floating four-destination dock.

## Implementation in this pass

- Search app rows resolve the installed package icon, with safe fallback when the package is unavailable.
- Search rows expose visible action chips: Open plus Pin for Apps, Options for Home tiles, Share for Files/Photos/Videos/Audio.
- Search row titles, descriptions and metadata have explicit line limits.
- Home adds a persisted Compact/Balanced/Comfortable tile-density choice; it adjusts tile heights and gaps without changing tile size/order.
- Tile icon sizing, title/detail hierarchy and truncation are refined.
- Apps Grid/List selection now persists across launcher restarts; grid density adapts to wider screens.
- Long-pressing an Apps grid cell or list row exposes Launch, Pin to Home and App info.
- Emulator smoke now checks Search app icon/action visibility and pinning, Apps long-press actions, and tile-density selection/persistence paths.

## Validation gates

- Android Release build and all existing Core/Search smoke tests.
- Emulator Search checks: app icon appears for installed package; missing package falls back; Open launches; Pin creates one Home tile; duplicate pin is safely rejected; Home Options opens the tile menu; media Share opens the Android chooser.
- Emulator Home checks: density selection persists after restart/profile switch; tile order and semantic size remain unchanged; all sizes render at compact/balanced/comfortable; app icons and clock/battery data remain correct.
- Regression checks: 360dp and wider layouts, font scale 1.3, RTL, scroll-to-bottom Customize, touch targets, TalkBack descriptions, and dock/system navigation clearance.
- Physical-device acceptance remains the user's step after a new GitHub Release. Emulator success must not be reported as physical-device verification.

## Follow-on phases

1. **P0 Search identity and actions:** actual app icons and visible row actions; validate all action paths.
2. **P0 Home tile quality:** density, semantic sizing, icon/content hierarchy and edit affordances.
3. **P1 Apps and Customize:** compact catalog cells, improved settings surfaces, persistent presentation preferences and bottom-scroll verification.
4. **P1 Fluent system pass:** pack-aware surfaces, typography, spacing, focus/pressed states and light/dark audit across all four destinations.
5. **P2 Tile capabilities:** configurable colors, richer real-data providers, privacy/freshness states, group management, undo and optional secondary dashboard.
