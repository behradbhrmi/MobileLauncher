# Windows Mobile Launcher Roadmap

## Current status

The design foundation and framework-neutral Home prototype are committed to `main`.

**Latest verified CI: run #113 passed** ([GitHub Actions](https://github.com/behradbhrmi/MobileLauncher/actions/runs/50389952552)). It includes the Node state/migration suite, real Chromium legacy-migration integration, structured-renderer safety checks, App Library/Search accessibility checks, five-pack content-preservation checks, and a 45-combination viewport matrix (five viewport sizes × three Home layouts × three density settings). The Chromium suites run in parallel. The prototype remains a browser demo, not a complete native launcher. Physical Android validation, assistive-technology testing, and production native integration remain outstanding.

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
- [ ] Validate drag, keyboard, persistence, and history behavior on physical Android hardware; CI currently covers renderer, navigation, Search, pack preservation and responsive viewports.
- [x] Document compact, standard, tall, narrow, and wide viewport test cases in the validation matrix.
- [x] Implement independently persisted Home density selection (spacious / balanced / compact) without changing tile content or layout storage.
- [x] Validate Canvas, List and Wide Home composition modes across 45 automated Chromium viewport/layout/density combinations.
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
- [x] Validate that tile identity, groups, ordering, sizes and semantic tile content survive repeated pack changes and reloads in Chromium.
- [ ] Validate touch reach, accessibility, and performance on Android hardware.

## Phase 4 — Platform implementation

- [x] Select .NET for Android with native Android APIs/views; keep domain logic platform-neutral.
- [x] Add initial Android HOME intent integration.
- [ ] Validate installed-app discovery/search/launch adapter in CI and on emulator; then add shortcuts and permitted controls.
- [ ] Explore Windows companion UI and shared design contracts.
- [ ] Add tablet/landscape adaptation after phone validation.

## Immediate next milestone

1. [x] Run automated Chromium viewport, navigation, Search, experience-pack and renderer suites in CI (run #113); continue manual cross-browser and physical-device interaction checks.
2. [x] Execute the browser migration smoke harness in Chromium and validate the asynchronous Web Crypto SHA-256 path in CI.
3. [x] Implement the initial safe DOM renderer from the [structured Home projection](prototype/STRUCTURED_RENDERER.md); validate representative semantic output and adversarial markup handling in Chromium. Extend to all six tiles and visual/interaction parity before structured-state cutover.
4. [x] Exercise responsive behavior across 45 viewport/layout/density combinations; refine sparse / dense Home compositions from further visual review.
5. Verify keyboard-only operation, focus order, Search dialog behavior, and screen-reader feedback.
6. [x] Validate App Library filtering, alphabetical order, Search matching, no-results behavior, and keyboard focus management in Chromium CI.
7. [x] Verify all five experience packs preserve Home content and persist independently from theme and layout in Chromium CI.
8. Record physical Android touch, reachability, performance, and accessibility results before selecting the native architecture.

Keep the prototype framework-neutral until interaction and layout behavior have been validated. Do not prematurely lock in the Android implementation stack.
