# Windows Mobile Launcher Roadmap

## Current status

The design foundation is committed to `main`. The framework-neutral Home prototype is at [docs/prototype/metro-fluent-home.html](prototype/metro-fluent-home.html).

The Home prototype now includes cross-group pointer/touch movement between Favorites and Daily, keyboard reordering, browser-local layout persistence, and bounded undo/redo history. A non-destructive legacy migration pipeline is implemented: DOM inventory adapter, exact-source backup, verified sidecar write, idempotency and failure-path tests. It does not replace the legacy renderer. The last completed CI run predates the latest storage-failure and asynchronous SHA-256 changes; those newest commits still need a fresh CI result. The migration checksum has been upgraded to Web Crypto SHA-256, with deterministic FNV-1a retained only for generated identity suffixes. The migration inventory now extracts tile type, glyph, metric, detail and footer as separate sidecar fields while retaining exact markup. A standalone real-browser migration smoke harness is committed but not yet executed; browser/device behavior still needs hands-on validation. The prototype is not yet a complete launcher.

## Phase 0 — Design foundation

- [x] Select Metro Fluent Mobile.
- [x] Define Windows Phone + Windows 11 + modern mobile principles.
- [x] Define one-shell / multiple-experience-packs architecture.
- [x] Define initial Fluent-inspired design tokens.
- [x] Select Metro Fluent Canvas.
- [x] Select dark Mica-inspired default and complete light theme.
- [x] Select four-destination floating dock.
- [x] Define screen-state and component inventories.
- [ ] Validate designs on compact, standard, and tall phone frames.

## Phase 1 — Core wireframes

- [x] Start: default and edit-mode structural wireframes.
- [x] App Library: alphabetical list and optional grid direction.
- [x] Search: keyboard-aware grouped-result direction.
- [x] Navigation: dock, contextual command surface, and gestures.
- [x] Quick Panel and Notifications constraints.
- [x] App Switcher constraints.
- [x] Customize Studio and experience-pack switching direction.
- [x] Add user-selectable spacious, balanced, and compact Home density treatments (presentation-only).
- [x] Add Canvas, List and Wide Home composition modes with independent presentation persistence.
- [ ] Refine sparse, dense, and scrolling Home variants.
- [ ] Define detailed empty/error/loading states for each screen.

## Phase 2 — Visual system

- [x] Initial semantic surface and geometry direction.
- [x] Initial light/dark semantic palette roles.
- [x] Initial typography and icon rules.
- [x] Initial motion and accessibility principles.
- [ ] Finalize actual light/dark color values and contrast checks.
- [ ] Validate Mica/Acrylic-inspired treatments and opaque fallbacks.
- [ ] Define reusable tile, card, button, sheet, and navigation specs.
- [ ] Define motion tokens and reduced-motion behavior.

## Phase 3 — Interaction prototype

- [x] Create first framework-neutral Home prototype scaffold.
- [x] Demonstrate dark/light theme switching.
- [x] Demonstrate tile sizes and basic edit-mode interactions.
- [x] Demonstrate Search overlay and four-destination dock states.
- [x] Implement same-group and cross-group pointer/touch tile reordering with drop previews.
- [x] Add keyboard-based tile reordering between adjacent positions and groups.
- [x] Add browser-local layout persistence for group order, added tiles, and sizes.
- [x] Add bounded in-session undo/redo history for layout changes.
- [ ] Validate drag, keyboard, persistence, and history behavior in real browsers and on physical Android hardware.
- [x] Document compact, standard, tall, narrow, and wide viewport test cases in the validation matrix.
- [x] Implement independently persisted Home density selection (spacious / balanced / compact) without changing tile content or layout storage.
- [ ] Validate Canvas, List and Wide Home composition modes across compact, standard and tall viewports.
- [ ] Refine sparse, dense, and scrolling Home composition variants.
- [x] Implement alphabetical App Library over a separate ten-entry demo catalog, with category filters.
- [x] Implement local search across demo app names, categories, and descriptions, including empty / no-results states.
- [ ] Connect App Library and Search to real installed-app discovery through a native Android adapter.
- [x] Define a platform-neutral content/layout contract, identity rules, presentation separation, versioning and migration requirements.
- [x] Add a versioned JSON Schema and typed reference interfaces for the platform-neutral state model.
- [x] Add dependency-free state integrity validation and automated Node tests.
- [x] Add GitHub Actions validation workflow for pushes and pull requests.
- [x] Document deterministic migrations, atomic persistence, backups, referential integrity and conflict recovery.
- [x] Implement five visual experience-pack choices with independent persistence and no changes to Home layout storage.
- [ ] Validate that tile identity, groups, ordering, and sizes survive repeated pack changes.
- [ ] Validate touch reach, accessibility, and performance on Android hardware.

## Phase 4 — Platform implementation

- [ ] Confirm Android architecture after prototype validation.
- [ ] Implement launcher integration using supported APIs.
- [ ] Add adapters for app discovery, shortcuts, and permitted controls.
- [ ] Explore Windows companion UI and shared design contracts.
- [ ] Add tablet/landscape adaptation after phone validation.

## Immediate next milestone

1. Run the documented viewport and interaction matrix in real desktop browsers.
2. [x] Execute the browser migration smoke harness in Chromium and validate the asynchronous Web Crypto SHA-256 path in CI.
3. Implement a safe DOM renderer from the [structured Home projection](prototype/STRUCTURED_RENDERER.md) and verify visual/interaction parity for all six existing tile examples before structured-state cutover.
4. Refine responsive behavior and sparse / dense Home compositions from observed results.
5. Verify keyboard-only operation, focus order, Search dialog behavior, and screen-reader feedback.
6. Validate App Library filtering, alphabetical order, Search matching, and no-results behavior.
7. Verify all five experience packs preserve Home content and persist independently from theme and layout.
8. Record physical Android touch, reachability, performance, and accessibility results before selecting the native architecture.

Keep the prototype framework-neutral until interaction and layout behavior have been validated. Do not prematurely lock in the Android implementation stack.
