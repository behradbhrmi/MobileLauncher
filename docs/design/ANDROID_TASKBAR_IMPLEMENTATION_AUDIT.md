# Android Taskbar / Workspace Implementation Audit

**Audit base:** `main` at `1d6c82bfe29b83f591a97867c761e2e485b0c65a6c4f002d767eeb12690638c6`  
**Date:** 30 December 2026  
**Purpose:** Translate the approved Fluent Adaptive Mobile Taskbar specification into concrete Android implementation work. This is an inspection record, not a claim that the UI has already been redesigned.

## Confirmed current implementation

Inspection of `src/Android/MainActivity.cs` and `src/Android/Presentation/TaskbarQuickActionPanel.cs` shows:

- The activity creates a vertical root with a flexible content host and a dock whose height is selected as a fixed `76dp` compact or `236dp` expanded value.
- The compact navigation currently includes **Home, Search, Apps and Customize**, followed by a separate expansion handle. This does not yet match approved Layout A, which requires Home, Search, Apps and Workspace as the four stable primary controls; Customize belongs inside Workspace / Settings.
- The expansion handle changes `_taskbarExpanded` and calls `RefreshDock()`.
- Expanded Workspace content is built inside the dock. A `ScrollView` wraps the workspace content and is inserted above the navigation row, so the current implementation has a useful fixed-navigation starting point, but it is still coupled to the dock's fixed expanded height.
- The Workspace currently contains pinned-app rows and a Quick Actions heading/panel. Productivity, media, recent activity/notifications and configurable section ordering are not yet represented as a complete Workspace experience.
- `TaskbarQuickActionPanel` uses two-column action rows and 56dp-high clickable controls. It correctly routes actions to Android-owned system panels or Settings destinations rather than pretending to toggle restricted system state.
- Navigation, dock, workspace and much of the screen construction remain concentrated in the large `MainActivity` class. This increases merge conflicts and makes parallel visual work risky unless file ownership is explicit.

## Product gaps to close

1. **Primary navigation:** replace permanent Customize with a clearly named Workspace control while preserving Home/Search/Apps positions and stable semantics.
2. **Workspace geometry:** remove the assumption that expanded content is represented by a fixed 236dp dock. Use a measured fixed taskbar/navigation region and a separately constrained Workspace surface above it.
3. **Expansion states:** implement closed / peek / expanded states rather than a single boolean, while preserving explicit tap control and bounded gestures.
4. **Scroll and insets:** ensure Workspace scrolls independently, respects system navigation/gesture insets, and never hides the final item behind the taskbar or system bar.
5. **Context actions:** keep contextual actions out of the primary destinations; use the approved secondary action region and state-aware registry.
6. **App Library UI:** connect the new Core list/grid and alphabetical presentation models to real Android rendering, with an alphabet index and usable sort/layout controls.
7. **Home tile geometry:** connect the new Core size presets to resize/edit affordances and persisted per-tile geometry, including true 1×1 and 4×4.
8. **Accessibility and responsiveness:** validate full hitboxes, 48dp minimum / ~56dp preferred targets, labels, large font scale, RTL and narrow screens.

## Parallel file-ownership plan

To avoid multiple branches editing the same high-conflict activity file:

| Track | Primary ownership | Integration contract |
|---|---|---|
| Taskbar navigation | `MainActivity.cs` taskbar creation and navigation handlers | Own the compact primary row only; keep screen content APIs unchanged. |
| Workspace surface | New `Presentation/WorkspaceHostView.cs` (or equivalent) | Own Workspace states, content scroll and insets; expose a single host view to the activity. |
| Contextual actions | Core action registry + new presentation component | Do not modify primary navigation; consume current screen/selection state. |
| App Library | New `Presentation/AppLibraryView.cs` and Core projection | Keep screen routing API stable; avoid edits to dock code. |
| Home tile editing | New tile presentation/control files + Core geometry model | Keep existing Home data model and stable tile identity; do not edit taskbar. |
| Profiles/performance | Profile/configuration and test files | Persist taskbar/workspace state through existing versioned archive/configuration paths. |

If a track cannot avoid a shared activity edit, integrate it as a small adapter call rather than independently rewriting the activity's large view-construction methods.

## Recommended implementation order

1. Extract the Workspace host and its closed/peek/expanded state + fixed bottom navigation geometry.
2. Change compact navigation to the approved Home / Search / Apps / Workspace layout.
3. Connect the contextual action registry to the stable secondary region.
4. Connect App Library list/grid/alphabetical presentation and Home tile resizing.
5. Persist all new settings through versioned profile configuration and backup/restore.
6. Run exact-head Android Release build, Core tests and emulator interaction tests for scrolling, insets, Back, IME, RTL and font scaling.

## Merge gates

- No merge based only on Core model tests where the feature's user-facing UI is still missing.
- Require exact-head Android Release build and relevant emulator interaction smoke.
- Verify that the installed APK launches and that primary navigation, Workspace expansion, scrolling and taskbar touch targets work.
- Preserve the existing dock hitbox improvements.
- Update this audit when the actual Android view implementation changes; do not treat this document as feature completion.
