# Native Metro Fluent Visual Redesign

## Design goal

The native Android shell must stop looking like a generic list of rounded Android cards. It should read immediately as a modern Windows Phone Start experience, refined with Windows 11 Fluent material discipline and designed for a portrait phone.

## Home canvas

- Home is a personal glanceable canvas, never the full app catalog.
- Use an asymmetric Metro tile composition with compact, standard, wide and large tiles. Avoid rendering every tile as the same horizontal row.
- Tile color, icon, image and live-information treatments are content-aware and pack-aware. Strong color blocks are a deliberate Metro option, not the default for every tile.
- Use editorial date/time and greeting hierarchy, but reduce oversized empty header areas.
- Keep group headings compact and allow horizontal/vertical rhythm to emerge from tile size.
- Empty Home should show a useful setup canvas and a direct add action, not a generic placeholder card.
- Support edit mode with visible affordances, drag reorder, resize, move between groups, pin and remove.
- Preserve group and tile identity, order and size when changing visual packs.

## Shell and navigation

- Four destinations remain Home, Search, Apps and Customize.
- Dock is compact, floating, thumb-reachable and visually distinct from content. Selected destination has a clear label and indicator.
- Respect Android gesture navigation and safe insets; do not imitate desktop taskbars.
- Screen transitions should preserve query and scroll state where practical.

## Search

- Search has a prominent unified input, recent-query/quick-action state, grouped results, source icons, category counts and clear empty/error/permission states.
- Search results must not look like the Apps catalog repeated under another heading.
- Result rows expose primary action and secondary action where available.
- Search provider latency must not block typing or render.

## Customize Studio

- Replace generic settings rows with a preview-led studio.
- Show pack previews, theme previews, density controls, tile layout choices and icon treatments.
- Switching packs previews before applying and never changes content identity.
- Advanced options can be grouped into Appearance, Home layout, Tiles and Behavior.

## Visual tokens

Native implementation should use ExperiencePackTokens for pack-specific geometry, color and typography. Shared semantic roles remain consistent: canvas, surface, elevated surface, primary text, secondary text, accent, outline, focus, selected and destructive.

## Quality gates

- Validate on 360dp-wide and larger phones, compact and expanded font scale, light and dark.
- No horizontal overflow or clipped controls.
- Minimum 48dp touch targets.
- TalkBack labels and visible keyboard focus.
- Home canvas must look intentionally composed with 0, 3, 6 and 12 tiles.
- All dock destinations and tile actions must work, not merely appear clickable.
- Measure first render and scroll performance on mid-range Android hardware.
