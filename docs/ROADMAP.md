# Windows Mobile Launcher Roadmap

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

- [ ] Build interactive Home canvas and responsive tile layout.
- [ ] Implement tile tap, long press, drag, and resize.
- [ ] Implement App Library and search flows.
- [ ] Implement navigation and gesture arbitration.
- [ ] Implement layout persistence and undo.
- [ ] Implement experience-pack switching without losing content.
- [ ] Validate touch reach, accessibility, and performance on Android hardware.

## Phase 4 — Platform implementation

- [ ] Confirm Android architecture after prototype validation.
- [ ] Implement launcher integration using supported APIs.
- [ ] Add adapters for app discovery, shortcuts, and permitted controls.
- [ ] Explore Windows companion UI and shared design contracts.
- [ ] Add tablet/landscape adaptation after phone validation.

## Immediate next milestone

Create an interactive, responsive Home prototype with:
- Metro Fluent Canvas layout.
- Mixed compact, standard, wide, and large tile examples.
- Group headers and vertical scrolling.
- Floating four-destination dock.
- Long-press/edit-mode affordance, placement preview, resize chooser, and undo.
- Dark/light theme preview.
- Compact, standard, and tall viewport validation.

Keep it framework-neutral until interaction and layout behavior have been validated. Do not prematurely lock in the Android implementation stack.
