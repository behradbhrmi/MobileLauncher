# Windows Mobile Launcher Roadmap

## Current status

The Metro Fluent Mobile design foundation, interactive browser prototype, typed state/migration foundation, safe structured DOM renderer, and first native Android vertical slice are implemented. The v0.3.0 redesign branch now replaces the app-list-first Home with a dedicated Metro tile canvas, App Library, Search and Customize destinations, plus native layout persistence and tile controls. CI validation is pending.

The [v0.1.0 Android APK](https://github.com/behradbhrmi/MobileLauncher/releases/tag/v0.1.0) is published. Android Release build, browser validation, and the Android API 35 emulator install/launch smoke test have passed on main. The emulator test confirms package installation, HOME intent visibility, app launch, and the key Home/search UI labels. See [Actions](https://github.com/behradbhrmi/MobileLauncher/actions).

A user-reported interaction defect is being addressed in [PR #2](https://github.com/behradbhrmi/MobileLauncher/pull/2): the native Home had clickable-looking tiles without actions and lacked a working navigation dock. The PR wires Home/Search/Apps/Theme controls, tile launch/fallback behavior, and app-catalog refresh. Its Android CI is still pending. The native Android app remains an early shell, not a production launcher; emulator validation is not physical-device validation.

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
- [x] Add user-selectable spacious, balanced, and compact Home density treatments.
- [x] Add Canvas, List and Wide Home composition modes.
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

- [x] Create first framework-neutral Home prototype.
- [x] Demonstrate theme switching, tile editing, search, dock, and layout persistence.
- [x] Implement pointer/touch and keyboard tile reordering.
- [x] Add bounded undo/redo history.
- [x] Validate Canvas, List and Wide layouts across 45 Chromium viewport/layout/density combinations.
- [x] Implement five independently persisted experience packs and verify content preservation in Chromium.
- [x] Implement App Library filtering and local demo-catalog search.
- [x] Add safe structured renderer and adversarial markup browser checks.
- [x] Add legacy-state backup and sidecar migration with browser integration coverage.
- [ ] Validate touch reach, accessibility, and performance on physical Android hardware.

## Phase 4 — Platform implementation

- [x] Select .NET for Android with native Android APIs/views; keep domain logic platform-neutral.
- [x] Add initial Android HOME intent integration.
- [x] Add installed-app discovery, search, and launch through Android package APIs.
- [x] Validate installation, HOME intent visibility, launch, and initial UI in Android emulator CI.
- [ ] Add native persistent user layout and preferences.
- [ ] Bring native Home tile rendering into parity with the approved prototype.
- [x] Refresh the installed-app catalog when the launcher resumes.\n- [ ] Add package-change broadcasts and app shortcuts.
- [ ] Add permitted widget-host integration.
- [ ] Explore Windows companion UI and shared design contracts.
- [ ] Add tablet/landscape adaptation after phone validation.

## Immediate next milestone

1. Complete PR #2 interaction wiring and require Android CI to pass before merging.
2. Extend emulator smoke coverage to exercise Home, Search, Apps, Theme, and tile interactions—not just install and initial rendering.
3. Add native persistent Home layout and preferences, then bring tile rendering closer to the approved Metro Fluent Canvas.
4. Preserve the browser prototype as the design/interaction reference.
5. Continue to distinguish compile, browser, emulator, and physical-device results; physical-device validation remains outstanding.


## Current execution board — 24 December 2026

The product direction and approved Microsoft Launcher inspirations are recorded in [PRODUCT_VISION_AND_FEATURE_BACKLOG.md](PRODUCT_VISION_AND_FEATURE_BACKLOG.md). Four workstreams have been opened so they can proceed independently:

| Workstream | Tracking | Priority | Dependency / gate |
|---|---|---|---|
| Metro Live Tile Home + Glance providers | [#18](https://github.com/behradbhrmi/MobileLauncher/issues/18) | P0 | Shared tile/provider contracts; native interaction and visual validation |
| Universal Search + Android MediaStore | [#19](https://github.com/behradbhrmi/MobileLauncher/issues/19) | P0 | Scoped-storage and runtime-permission behavior; provider/action tests |
| Local-first backup, restore + profiles | [#20](https://github.com/behradbhrmi/MobileLauncher/issues/20) | P1 | Versioned state schema, atomic persistence and migration tests |
| Optional Productivity Dashboard | [#21](https://github.com/behradbhrmi/MobileLauncher/issues/21) | P1 | Reuse Glance/provider contracts; remain separate from primary Start canvas |

### Parallel delivery rules

- Home/Glance, Search/MediaStore, and state backup/profile work may proceed on isolated branches in parallel. Dashboard design and provider contracts can proceed in parallel, but its final integration should reuse the Home/Search contracts rather than inventing a second data system.
- Keep PRs small and focused. Merge only after Android build, prototype/state tests, and relevant emulator coverage pass.
- Do not let a new feature branch change release versioning or the release workflow unless required and reviewed separately.
- Treat a green build as compile evidence, not proof of correct device behavior. Capture emulator evidence for supported flows; physical-device testing remains the user's final acceptance step.
- Keep optional contacts/calendar/notification access opt-in. Media search must use scoped Android APIs and work gracefully when permission is denied.
- Productivity Dashboard is optional and secondary; it must never replace the Metro Start/live-tile Home.
- Backup/restore starts local-first. Cloud synchronization is a later optional capability, not a dependency.

### Release gate

- PR #16 (emulator smoke assertions) was merged to main as `b6702f9b` on 24 December 2026. Its Android validation and prototype validation checks had passed before merge.
- PR #17 (product vision and feature backlog) was merged to main as `679c04eb` on 24 December 2026. Its prototype validation passed before merge.
- Post-merge Android validation run #90 (`51630736710`) and prototype validation run #219 (`51630761867`) were still running at the time this board was updated.
- The last downstream Android emulator smoke run (#14, `51627769811`) failed on stale Home/Search UI assertions. The corrected workflow has merged; the next downstream run must confirm the fix before the release gate is considered green.
- v0.3.0 remains the latest published release in the recorded state. v0.3.1 must not be announced as available until the Android validation artifact has been verified and the manual release workflow has successfully published the APK to GitHub Releases.

### Immediate execution sequence (parallel where safe)

1. Watch post-merge Android and prototype validation; diagnose and fix any failures immediately.
2. Confirm the corrected downstream emulator smoke workflow completes successfully.
3. Publish v0.3.1 through the existing guarded manual workflow only after a successful main Android validation run; verify the APK asset on the Release page.
4. In parallel, deliver the P0 Home/Glance and Search/MediaStore workstreams, with tests and updated screenshots.
5. In parallel, implement the local-first profile/backup repository and design the optional secondary Productivity Dashboard against shared provider contracts.
6. Integrate and validate all four streams, then proceed through remaining P1/P2/P3 roadmap items without sacrificing phone-first quality or release stability.

### Status vocabulary

Track each stream independently as **planned**, **in progress**, **implemented**, **validated**, and **released**. Do not mark an item complete merely because its issue exists, a branch was created, or a build passed.
