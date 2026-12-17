# Windows Mobile Launcher Roadmap

## Current status

The design foundation is committed to `main`. A first framework-neutral Home interaction prototype is also committed at [docs/prototype/metro-fluent-home.html](prototype/metro-fluent-home.html).

The prototype is an early visual/interaction scaffold. It demonstrates responsive tile composition, theme switching, a search overlay, dock navigation states, and basic edit/resize/add/undo interactions. It is not yet a complete launcher; drag-and-drop currently supports basic reordering within one tile group and still needs broader device validation.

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
- [x] Implement basic same-group pointer/touch tile reordering with a visible drop target.
- [ ] Extend drag-and-drop across groups and validate touch behavior on physical devices.
- [ ] Implement robust layout persistence and undo/redo.
- [ ] Implement App Library and functional local search flows.
- [ ] Implement experience-pack switching without losing content.
- [ ] Validate touch reach, accessibility, and performance on Android hardware.

## Phase 4 — Platform implementation

- [ ] Confirm Android architecture after prototype validation.
- [ ] Implement launcher integration using supported APIs.
- [ ] Add adapters for app discovery, shortcuts, and permitted controls.
- [ ] Explore Windows companion UI and shared design contracts.
- [ ] Add tablet/landscape adaptation after phone validation.

## Immediate next milestone

Harden the Home prototype before selecting a platform implementation stack:
1. Extend drag-and-drop across groups and improve keyboard-accessible reordering.
2. Add deterministic undo/redo history and persistent layout state.
3. Add sparse, dense, compact, standard, and tall viewport test cases.
4. Refine tile content hierarchy and spacing against the approved tokens.
5. Validate touch behavior, keyboard access, and screen-reader announcements.

Keep it framework-neutral until interaction and layout behavior have been validated. Do not prematurely lock in the Android implementation stack.
