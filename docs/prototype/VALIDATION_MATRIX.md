# Home Prototype Validation Matrix

This matrix separates browser prototype checks, Android compilation, emulator checks, and physical-device checks. Do not treat historical run numbers below as current evidence; use the dated CI evidence section for current commits. Emulator and physical-device checks remain separate.

## Viewport coverage

| Profile | Reference viewport | Primary checks |
|---|---:|---|
| Compact phone | 360 × 720 CSS px | No horizontal overflow; dock and edit bar do not obscure important content; tile labels remain readable. |
| Standard phone | 393 × 852 CSS px | Default composition, group spacing, search overlay, and dock clearance. |
| Tall phone | 432 × 960 CSS px | Comfortable vertical rhythm; no excessive empty gaps; lower group remains reachable. |
| Narrow browser | 320 × 640 CSS px | Graceful wrapping and usable controls at a constrained width. |
| Wide browser | 620 × 900 CSS px | Content remains centered and does not expand beyond the intended canvas width. |

## Interaction cases

- [ ] Enter edit mode using a long press, release, then drag a tile.
- [ ] Reorder two tiles within Favorites.
- [ ] Move a tile from Favorites to Daily and back.
- [ ] Drop into unused space in a destination group.
- [ ] Confirm the drop target is visible and the source tile returns to normal after release or cancellation.
- [ ] Add a tile, resize it, then undo and redo each operation.
- [ ] Perform more than one layout change and verify undo / redo order.
- [ ] Refresh the page and verify the last layout, added tile, group, and size persist.
- [ ] Verify theme preference survives refresh.
- [ ] Switch through Canvas, List and Wide Home layout modes; verify composition changes without changing tile identity, group membership, order or size.
- [ ] Switch through Spacious, Balanced and Compact Home density; verify spacing and tile scale change without changing tile identity, group membership, order or size.
- [ ] Refresh after selecting each Home layout mode and verify it persists independently of theme, density, experience pack and tile layout.
- [ ] Refresh after selecting each density and verify the preference persists independently of theme, experience pack and Home layout.
- [ ] Exit edit mode and verify selection styling is cleared.
- [ ] With a keyboard, focus a tile, enter edit mode, reorder using arrow keys, and move between groups with Alt + Up / Down at a group boundary.
- [ ] Verify Search opens with Ctrl/Cmd + K, accepts input, and closes with Escape.
- [ ] Open Apps from the dock and verify the App Library replaces Home without layout loss.
- [ ] Verify the App Library is alphabetical and category filters show the correct entries.
- [ ] Search by app name, category, and description; verify matching entries and result counts.
- [ ] Search for an unknown term and verify the no-results state.
- [ ] Open Search from the dock while on the App Library and verify results are based on the shared demo catalog.
- [ ] Verify app catalog entries remain independent of Home tile additions, ordering, resizing, undo, and redo.
- [ ] Open Customize and switch through all five experience packs; verify the selected state is clear.
- [ ] Refresh after selecting a pack and verify the selection persists.
- [ ] Switch packs repeatedly and verify Home groups, tile order, sizes, and added tiles remain unchanged.
- [ ] Verify theme selection, experience-pack selection and Home density persist independently.
- [ ] Verify the reduced-motion preference suppresses nonessential transitions.

## Accessibility checks

- [ ] Inspect accessible names and focus order for the dock, search, edit controls, and tiles.
- [ ] Verify the active native dock destination exposes selected state to TalkBack and updates when navigating between all four destinations.
- [ ] Verify the dock exposes exactly one aria-current destination and all four destinations respond to activation.
- [ ] Verify Search dialog focus enters the query field, remains within the dialog, and returns to its opener after Escape or Close.
- [ ] Verify App Library navigation moves focus to its heading and category filters announce their pressed state.
- [ ] Confirm edit-mode and tile-movement feedback is announced by a screen reader.
- [ ] Verify text scaling / browser zoom does not clip tile content or controls.
- [ ] Check contrast in both themes.
- [ ] Verify native system-bar glyph contrast in light and dark modes after repeated theme changes.
- [ ] Confirm touch targets remain comfortably usable and no action depends on hover.

## State-model validation

- [ ] Run `npm test` and verify all launcher-state integrity tests pass.
- [ ] Verify CI runs the same test suite on pushes and pull requests.
- [ ] Add legacy snapshot migration tests before enabling any storage cutover.

## Exit criteria

A viewport / input combination is considered validated only after the relevant checks are executed in a real browser. Physical Android validation must be recorded separately from desktop browser testing. Fixes should be linked to the exact case and browser/device where the issue occurred.


## Migration browser integration

- [ ] Serve the repository root over HTTP (for example `py -m http.server 8000`), then open `/docs/prototype/browser-migration-smoke.html` in Chromium, Firefox and Safari (where available).
- [ ] Confirm all real-DOMParser and SHA-256 checks pass.
- [ ] Confirm parsed legacy scripts remain inert.
- [ ] Record browser/version and any failures before considering browser integration validated.


## Automated Chromium CI evidence — run #113

<https://github.com/behradbhrmi/MobileLauncher/actions/runs/50389952552>

- [x] Legacy migration browser smoke: real DOMParser, SHA-256, inert script parsing, backup preservation and idempotency.
- [x] Structured renderer: all six sample tiles, semantic output, accessibility attributes, keyboard focus, adversarial markup safety, and 360 / 393 / 432 px viewport checks.
- [x] App Library and Search: alphabetical ten-entry demo catalog, category filters, name/category/description matching, no-results state, dialog focus trap, Escape restoration, Ctrl/Cmd+K, and dock current-state behavior.
- [x] Experience-pack preservation: all five packs, Home content and tile identity, group/order/size, added tile, theme, density and layout preferences across pack changes and reload.
- [x] Home viewport matrix: 45 combinations across 320×640, 360×720, 393×852, 432×960 and 620×900; Canvas / List / Wide; Spacious / Balanced / Compact. No horizontal overflow or out-of-bounds dock/canvas detected.

These are automated Chromium checks, not a claim of full manual interaction, cross-browser, assistive-technology, performance, or physical Android validation.


## Native Android validation

- [x] .NET 11 Android Release build and platform-neutral core smoke test — [run #7](https://github.com/behradbhrmi/MobileLauncher/actions/runs/50391762765).
- [ ] Installed-app discovery, search, and launch implementation — [run #8](https://github.com/behradbhrmi/MobileLauncher/actions/runs/50393625874).
- [ ] APK artifact installation and launcher startup on an Android emulator.
- [ ] Verify package visibility, app-label search, and app launching on emulator.
- [ ] Verify default Home selection and recovery to another launcher.
- [ ] Physical-device touch, insets, font scaling, lifecycle, and accessibility checks.

## Native Android device screenshot review — v0.3.1 (25 December 2026)

Evidence: four user-provided screenshots in `docs/test-results/v0.3.1` (Home, Search, Apps, Customize). These were visually reviewed. They are not automated test evidence and do not prove that controls activate correctly.

### Observed findings — reproduce and close

- [ ] **P0 App Library:** verify icon/label collision risk; correct row spacing and long-label constraints.
- [ ] **P0 Customize:** scroll to the very bottom; verify the final profile/export controls are not covered by the dock or Android navigation area.
- [ ] **P1 Home:** assess unused vertical space and clock-tile height on compact, standard and tall phones; preserve tile-size preferences.
- [ ] **P1 Theme:** verify the dark top bar in light mode is intentional and maintain coherent surface/contrast tokens across all destinations.
- [ ] **P1 Search:** activate an audio result; verify destination behavior, grouped categories/counts, long filenames, empty/error states and permission transitions.
- [ ] Verify all four dock destinations and Android Back/system gestures.
- [ ] Verify profile create/switch/rename/delete/export/import actions and recovery behavior.
- [ ] Run TalkBack, enlarged font, RTL label, contrast and touch-target checks.

### Evidence classification

| Evidence | Status | What it establishes |
|---|---|---|
| Four v0.3.1 screenshots | Reviewed visually | Visible layout and content at one device/session state |
| Android build / CI | Must be recorded against exact run | Compilation and automated checks only |
| Emulator interaction | Pending for these findings | Repeatable control/navigation behavior in emulator |
| Physical-device interaction | Pending for these findings | Real touch, insets, font scale, lifecycle and accessibility behavior |

Do not mark any checkbox complete from screenshot evidence alone. Record device model, Android version, build/version, steps and outcome when executing each check.


## Native light/dark system-bar validation

- [ ] In light mode, verify status-bar and navigation-bar glyphs remain dark and legible against the light canvas.
- [ ] In dark mode, verify system-bar glyphs return to the light appearance and remain legible against the dark canvas.
- [ ] Toggle themes repeatedly from Customize and verify both system bars update immediately without restarting the launcher.
- [ ] Verify all four destinations retain consistent canvas/surface contrast after theme changes.
- [ ] Repeat on API 26+ and the minimum supported Android API; record device/emulator API level separately.

These checks are not complete until executed on the Android emulator and a physical device. A successful build alone is not visual validation.


## Current native hardening CI evidence — 25 December 2026

### Merged changes

- [x] PR #53 — theme-aware Android status/navigation bar colors and glyph flags.
- [x] PR #54 — Contacts and Calendar search relevance guards.
- [x] PR #55 — native dock selected-state semantics and expanded Search accessibility guidance. Android Release build, emulator interaction smoke, Core/state tests and Chromium migration checks passed on the PR head.
- [x] PR #56 — roadmap and validation-matrix reconciliation. Prototype validation passed.

### Current parallel work

- [ ] [PR #57 — prepare v0.3.2 release artifact](https://github.com/behradbhrmi/MobileLauncher/pull/57): version code 5 / display version 0.3.2, exact artifact filename, matching build metadata and emulator installation path. Final Android/prototype validation is running.
- [ ] [PR #58 — profile/experience-pack system-bar synchronization](https://github.com/behradbhrmi/MobileLauncher/pull/58): ensure system-bar colors and light/dark glyph flags are reapplied after profile restore/switch/delete and experience-pack changes. Android/prototype validation is running.

### Device acceptance still required

- [ ] TalkBack announces exactly one selected dock destination and updates on navigation.
- [ ] Verify Search hint and source guidance with TalkBack and enlarged text.
- [ ] Verify light/dark system-bar contrast after theme toggles and profile switching.
- [ ] Verify permission denial/revocation and result activation for MediaStore, Contacts, Calendar and SAF documents.
- [ ] Verify RTL labels, font scaling, touch targets, Android Back/system gestures and Home/Apps/Customize interactions.
- [ ] Record device model, Android version, build version, steps and results. CI/emulator success does not satisfy this gate.

The latest published release remains v0.3.1 until a new GitHub Release is visible. A successful Actions artifact alone is not a release.
