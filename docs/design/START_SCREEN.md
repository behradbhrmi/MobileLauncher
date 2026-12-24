# Start Screen — Metro Fluent Canvas

## Composition

The default Home experience is **Metro Fluent Canvas**: a responsive, vertically scrollable canvas combining Windows Phone-inspired live tiles with Fluent-inspired widgets and surfaces.

### Main regions

1. **Header:** compact date/time and optional greeting; avoid consuming excessive vertical space.
2. **Search entry:** prominent, full-width entry surface that opens the dedicated Search experience.
3. **User groups:** configurable sections such as Favorites, Daily, Work, and Media.
4. **Tile canvas:** mixed app tiles, shortcuts, and glanceable widgets.
5. **Floating dock:** Home, Search, Apps, Customize. Contextually visible and never a desktop taskbar.
6. **Contextual edit surface:** bottom command surface while editing; offers add, arrange, resize, group, undo, and done actions.

## Responsive references

Use portrait design frames:
- Compact: 360 × 720dp
- Standard: 393 × 852dp
- Tall: 432 × 960dp

Use adaptive one- or two-column arrangements according to available width and minimum tile size. Do not shrink content below comfortable readability to preserve a fixed grid.

## Tile sizing

Semantic sizes:
- **Compact:** small glanceable status or shortcut.
- **Standard:** app tile or concise widget.
- **Wide:** horizontally expanded content tile.
- **Large:** richer widget with multiple information elements.

Tile size is semantic, not a promise of a fixed pixel grid. Preserve sensible minimum dimensions and content hierarchy.

## Tile behavior

- Tap: open the associated app, shortcut, or widget destination.
- Long press: enter Home edit mode.
- Drag: move with a clear placement preview.
- Resize: use an explicit size chooser or accessible handles.
- Multi-select: support bulk move/group/remove where appropriate.
- Undo: reverse the most recent layout operation.
- Edit exit: explicit Done and Cancel paths; avoid accidental destructive changes.

## Tile states

Every live tile/widget must define:
- Normal
- Loading
- Updating
- Offline
- Stale data
- Private content hidden
- Error

Do not use animation as the only indication of progress. Show timestamps or stale status where freshness matters. Privacy mode should suppress sensitive previews without removing the tile.

## Layout behavior

- Vertical scrolling is the default overflow behavior.
- Groups may be reordered and collapsed.
- Empty groups offer an obvious add action.
- A sparse Home should feel intentional, not broken.
- Dense layouts must retain clear group hierarchy and touch spacing.
- Keep primary interactions within comfortable thumb reach where possible.

## Editing safeguards

- Show a placement preview before committing a drag.
- Make resize choices explicit.
- Provide undo for rearrangement and removal.
- Preserve app shortcuts and user content when changing experience packs.
- Never silently reset a user's Home layout during a visual pack switch.

## Accessibility and performance

- Minimum touch target: 48dp.
- Support system font scaling and screen readers.
- Respect reduced-motion and low-power settings.
- Use opaque fallbacks where blur/translucency is unavailable or expensive.
- Keep tile updates bounded; avoid continuous background work solely for decorative animation.

## v0.3.1 device-review findings and follow-up

The 25 December 2026 screenshots show the Home canvas with a full-width clock tile, two smaller glance/app tiles, and substantial unused vertical space below the visible group. This is a useful baseline, not a final composition.

- Add a content-aware vertical layout/density policy so short tile sets do not leave an unnecessarily large dead zone.
- Preserve user-selected tile sizes; offer balanced/compact density and responsive placement rather than arbitrarily stretching tiles.
- Evaluate clock tile height and prominence against the available viewport.
- Keep the dock visually separate from scrollable Home content and ensure the last tile remains reachable above system navigation.
- Verify compact, standard and tall phones, font scaling and landscape where supported.

Do not fill unused space with fabricated widgets or sample data. Additional glance content must have a real provider or be explicitly user-entered.
