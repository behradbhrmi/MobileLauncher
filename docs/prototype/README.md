# Metro Fluent Home Prototype

Open `metro-fluent-home.html` directly in a modern browser.

## Included

- Responsive mobile-first Metro Fluent Canvas.
- Dark and light theme toggle.
- Mixed compact, standard, and wide tile examples.
- Favorites and Daily groups.
- Floating Home / Search / Apps / Customize dock.
- Search overlay and keyboard shortcut (Ctrl/Cmd + K).
- Long-press entry into a basic edit mode.
- Add tile, resize selected tile, undo last resize, and finish editing.

## Current limitations

This is a framework-neutral visual and interaction scaffold, not an Android launcher. Search is illustrative and does not enumerate installed apps. Apps and Customize dock destinations are placeholders. Cross-group drag-and-drop, robust undo/redo history, and persisted layout storage are not implemented yet. The current drag interaction is limited to reordering within a single tile group. Tile actions are demonstrations.

## Next steps

Harden touch and pointer interactions, implement placement previews and persistent layout state, then validate compact / standard / tall viewports and accessibility before choosing the Android implementation architecture.
