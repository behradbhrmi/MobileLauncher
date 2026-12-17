# Metro Fluent Home Prototype

Open `metro-fluent-home.html` directly in a modern browser.

## Included

- Responsive mobile-first Metro Fluent Canvas.
- Dark and light theme toggle.
- Mixed compact, standard, and wide tile examples.
- Favorites and Daily groups.
- Floating Home / Search / Apps / Customize dock.
- Search overlay and keyboard shortcut (Ctrl/Cmd + K).
- Long-press entry into edit mode; release, then press and drag a tile to rearrange it within its current group.
- Visible drop-target preview while dragging.
- Add tile, resize selected tile, undo the last resize/reorder, and finish editing.

## Current limitations

This is a framework-neutral visual and interaction scaffold, not an Android launcher. Search is illustrative and does not enumerate installed apps. Apps and Customize dock destinations are placeholders. Cross-group drag-and-drop, robust multi-step undo/redo history, and persisted layout storage are not implemented yet. The current drag interaction is limited to reordering within a single tile group. Tile actions are demonstrations.

## Next steps

Harden touch and pointer interactions, implement placement previews and persistent layout state, then validate compact / standard / tall viewports and accessibility before choosing the Android implementation architecture.
