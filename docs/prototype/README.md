# Metro Fluent Home Prototype

Open `metro-fluent-home.html` directly in a modern browser. The prototype is framework-neutral and does not require a build step.

## Included

- Responsive mobile-first Metro Fluent Canvas with dark / light theme selection.
- Mixed compact, standard, wide, and large tile treatments across Favorites and Daily groups.
- Floating Home / Search / Apps / Customize dock, with working Home / App Library / Customize navigation and Search overlay (Ctrl/Cmd + K).
- A separate, explicit ten-entry demo app catalog with alphabetical App Library listing and category filters.
- Local Search against app names, categories, and descriptions, including match counts and no-results feedback.
- Five selectable experience packs with separate browser persistence; pack changes affect presentation without changing Home layout data.
- Three Home composition modes (Canvas, List and Wide) plus three independent density settings.
- Long-press entry into edit mode.
- Pointer/touch drag-and-drop between tiles and across the Favorites / Daily groups, with a visible drop target.
- Keyboard tile reordering while editing: Left / Up and Right / Down move among neighboring tiles; Alt + Up / Down can move a tile between groups when there is no adjacent tile in that direction.
- Add and resize tiles.
- Undo / redo history for layout changes (up to 30 in-session operations).
- Legacy HTML-snapshot layout persistence in browser local storage, including added tiles and their positions / sizes. A structured-state migration is being developed separately; this prototype has not yet switched storage formats.
- Reduced-motion preference support.

## Try it

1. Open the HTML file in a modern browser.
2. Long-press a tile, then release.
3. Press and drag a tile to another tile or into the other group.
4. Use Undo / Redo to move through recent layout changes.
5. Refresh the page; the last saved tile layout should be restored.
6. While editing, focus a tile with the keyboard and use the arrow keys to reorder it. Use Alt + Up / Down at a group boundary to move it to the other group.

## Current limitations

This is an interaction prototype, not an Android launcher. Search and App Library operate on the included sample catalog only; they do not enumerate or launch installed apps. Tile and app-entry actions remain demonstrations; native installed-app discovery and launching are not implemented. Layout persistence uses browser local storage and is not synchronized across devices or experience packs. History is session-only and limited to 30 operations. The keyboard interaction is a prototype-level baseline and still needs screen-reader and assistive-technology testing.

GitHub Actions run #113 has passed the automated Chromium suite for migration, structured rendering, App Library/Search accessibility, all five experience-pack preservation, and 45 viewport/layout/density combinations. This is not physical Android device validation or full manual cross-browser / assistive-technology testing. Do not treat this prototype as production-ready.

## State validation

Run `npm test` from the repository root. The dependency-free Node test suite validates the version-1 state contract, stable identity, typed references, group membership and layout/presentation enums. This does not yet migrate the browser prototype's legacy HTML snapshots.

## Validation

Use the [Home Prototype Validation Matrix](VALIDATION_MATRIX.md) to record viewport, interaction, keyboard, and accessibility checks. The matrix records the automated CI cases completed in run #113 separately from manual checks that remain outstanding.

## Next steps

Run the documented browser viewport and interaction matrix, verify App Library / Search / experience-pack behavior, and complete keyboard and screen-reader checks. Physical Android validation remains necessary before choosing the native implementation architecture.


## Browser migration smoke test

Serve the repository root over HTTP (for example, run `py -m http.server 8000` from the repository root on Windows), then open `http://localhost:8000/docs/prototype/browser-migration-smoke.html` in a modern browser and run the checks. ES module imports are not expected to work from a `file://` URL. It exercises the real browser `DOMParser`, Web Crypto SHA-256, inert script parsing, backup preservation and migration idempotency using an in-memory storage adapter; it does not touch the page's actual `localStorage`.

## Native v0.3.1 screenshot review

Four Android screenshots are stored in [test-results/v0.3.1](../test-results/v0.3.1). They document Home, Search, Apps and Customize. The visual review found App Library icon/label spacing, Customize bottom-dock clearance, Home unused vertical space, and theme/surface consistency as follow-up areas. Search visibly returned local audio matches for the tested query.

These are screenshots of a device session, not prototype-browser evidence and not proof of end-to-end control behavior. Track native fixes and manual interaction results separately in [VALIDATION_MATRIX.md](VALIDATION_MATRIX.md).
