# Windows Mobile Launcher — Roadmap

Last reconciled: 26 December 2026 — v0.4.1 release preparation

## Product direction

**Metro Fluent Mobile** remains the primary direction: a touch-first Android launcher combining Windows Phone / Windows 10 Mobile Start tiles with Windows 11 Fluent refinement. Home is a customizable tile canvas, not an app catalog or generic feed.

- Android is primary; Windows is a companion/experimental target.
- Default experience: dark Mica-inspired theme, with a complete light theme.
- Four-destination floating dock: Home, Search, Apps, Customize.
- Preserve Android system navigation and touch ergonomics.
- Experience packs change presentation, not content or behavior.
- Glance/live information belongs in tiles. The optional Productivity Dashboard is a secondary page and must never replace Start.
- Local-first behavior is the default. Cloud sync and external account connections remain optional.

## Verified baseline on main

Main includes:
- Native Android HOME intent, installed-app catalog and app launch.
- Metro Start canvas with editable/persisted tile layout, groups, sizing and drag/reorder interactions.
- Dedicated Search, Apps and Customize destinations.
- Search across installed apps, pinned Home tiles, permission-aware Photos/Videos/Audio, user-selected SAF document folders, opt-in Contacts and Calendar, Android settings and explicit browser search.
- Clock/date and battery Glance tiles.
- Versioned local profile archive export/import through Android Storage Access Framework, validation, bounded import and explicit restore confirmation.
- Named profile catalog and native profile UI: create, switch, rename and delete, with independent profile state and a Default-profile migration path.
- Dashboard prototype in the browser/prototype surface; it is not yet a native Android Dashboard page.

Important distinctions:
- MediaStore search is not a general file-system crawler. Document search requires a user-selected SAF folder or another permission-appropriate provider.
- Contacts and Calendar providers are implemented but remain disabled until the user explicitly grants their individual Android permissions. They are never queried by default.
- Clock and battery are the first Glance tiles, not a complete provider-driven live-tile system.
- Profile backup/restore and named profile switching are distinct capabilities: both are present, but cloud sync is not part of this milestone.
- A prototype or green build does not prove a feature is complete on a physical device.

## Current release and implementation baseline

- Latest published preview: [v0.4.0](https://github.com/behradbhrmi/MobileLauncher/releases/tag/v0.4.0). It is a prerelease with an installable APK, SHA-256 file and build metadata.
- Five user-provided device screenshots for v0.4.0 are present on current `main` under `docs/test-results/v0.4.0`. They are review evidence, not proof that every interaction has been physically tested.
- The screenshots show Home, Search, Apps and Customize. They are visual evidence only; they do not prove all controls or workflows function.
- The earlier PR #46 entry is no longer an active integration item. This documentation reconciliation is carried by [PR #50](https://github.com/behradbhrmi/MobileLauncher/pull/50).
- Profile archive export/import and named profile management are recorded as implemented in the existing project baseline. Cloud sync remains optional/future.
- Dashboard remains a prototype/secondary page; native Dashboard is not a release blocker for the current UI-hardening pass.

## Screenshot review findings (25 December 2026)

**P0 disposition:** App Library row spacing/label constraints and Customize bottom scroll clearance were implemented in PR #51. The Android Release build and emulator interaction smoke passed on commit `bf68db8`; PR #51, including the version-independent APK discovery workflow adjustment, was squash-merged as `ca0117c`. Physical-device re-verification remains pending.

| Priority | Finding | Required outcome | Validation gate |
|---|---|---|---|
| P0 | App Library icon/label spacing is too tight and may overlap | Stable icon column, deliberate gap, constrained label width; wrap/ellipsize long names | Long labels, narrow viewport, large fonts, RTL, TalkBack |
| P0 | Customize content is obscured by the floating dock | Scroll viewport includes dock/system-navigation clearance; final setting fully reachable | Scroll to bottom and activate last controls on device |
| P1 | Home leaves substantial unused vertical space with the current tile set | Tune responsive density and clock prominence without fabricating content or overriding tile sizes | Compact/standard/tall device layouts |
| P1 | Light theme uses a dark top app bar while content is light | Define coherent theme surface tokens and deliberate contrast hierarchy | Full light/dark screen review |
| P1 | Search demonstrates audio matches but not complete Universal Search behavior | Validate provider coverage, grouped counts, result activation, errors and permission states | Per-provider tests and physical-device actions |
| P1 | Large rounded cards and vertical spacing reduce information density | Tune Apps/Customize spacing while retaining accessible touch targets | Font scaling and touch-target checks |

## Immediate execution sequence

1. PR #55 (native dock selected-state semantics and expanded Search accessibility guidance) is merged. Its Android Release build, emulator interaction smoke, Core/state tests and Chromium migration checks passed on the PR head.
2. PR #56 (roadmap and validation-matrix reconciliation) is merged; its prototype validation passed.
3. Prepare v0.3.2 in parallel with a focused profile/theme correctness fix:
   - PR #57 bumps Android version to 0.3.2 (version code 5), emits the matching APK/build metadata/SHA-256 artifact, and installs that exact APK in emulator smoke.
   - PR #58 reapplies system-bar colors and glyph contrast when restoring, switching or deleting profiles and when changing experience packs. This closes a theme-switch path missed by the earlier system-bar work.
4. Require green Android Release build, emulator interaction smoke, Core/state tests and Chromium migration checks on the final PR heads before merging.
5. After merge, run fresh main validation and use its successful Android validation run ID for the manual release workflow. The GitHub Release remains the only user-facing installable release; an Actions artifact is not a published release.
6. Physical-device acceptance remains required for TalkBack, touch targets, theme/profile switching, font scaling, RTL, permissions and real-world launcher behavior.

## Current hardening status — 25 December 2026

- PR #53 (theme-aware system bars), #54 (Contacts/Calendar relevance), #55 (dock/Search accessibility), and #56 (documentation reconciliation) are merged.
- PR #55 Android Release build and emulator interaction smoke passed; Core/state and Chromium migration checks passed.
- PR #56 prototype validation passed.
- PR #57 prepares the 0.3.2 release artifact and is awaiting final Android/prototype validation.
- PR #58 fixes system-bar state synchronization across profile and experience-pack changes and is awaiting Android/prototype validation.
- Current published release is still v0.3.1. No v0.3.2 GitHub Release has been published.
- The manual publishing workflow requires a successful Android validation run ID from main. Do not mark the release complete until its assets are visible on the GitHub Releases page.

## Parallel work rules

- Keep Search, Home/Glance, Dashboard, docs and release preparation isolated where possible.
- Avoid simultaneous edits to `MainActivity.cs`; queue or cherry-pick UI changes deliberately.
- Every PR must pass relevant Android build, Core smoke, prototype/Chromium checks and emulator interaction coverage before merge.
- Report compile, browser, emulator and physical-device validation separately.
- Never request Contacts, Calendar, Location or Notification access by default.
- Never claim local files are globally searchable without a supported Android access mechanism.
- Demo dashboard content must be clearly marked as sample data; native providers must not fabricate live values.
- Publish installable APKs through GitHub Releases; Actions artifacts alone are not user-facing releases.

## Release status

- Latest published release: **v0.3.1** — [GitHub Release](https://github.com/behradbhrmi/MobileLauncher/releases/tag/v0.3.1).
- v0.3.2 preparation is tracked in [PR #57](https://github.com/behradbhrmi/MobileLauncher/pull/57): Android version code 5, display version 0.3.2, matching APK filename and build metadata.
- PR #57 must pass final Android Release build and emulator interaction smoke before merge.
- Publishing remains a separate manual workflow_dispatch using the successful main Android validation run ID.
- Do not report an Actions artifact as a GitHub Release.

## Status vocabulary

- **Planned** — accepted scope, no implementation branch.
- **In progress** — implementation or tests actively running.
- **Implemented** — code exists, not yet validated.
- **Validated** — relevant automated checks and emulator evidence passed.
- **Released** — published, installable APK exists in GitHub Releases.

An issue, branch, successful compile or prototype alone never makes a feature validated or released.


## v0.4.0 screenshot-driven follow-up — 25 December 2026

The published v0.4.0 preview supersedes the older release-status entries above. See [v0.4.0](https://github.com/behradbhrmi/MobileLauncher/releases/tag/v0.4.0). The v0.4.0 screenshots are stored in `docs/test-results/v0.4.0/` and are review evidence, not proof that every interaction has been physically tested.

### Follow-up implementation

- [PR #65](https://github.com/behradbhrmi/MobileLauncher/pull/65) is merged. It adds category-aware Search result cards, literal-safe MediaStore filename matching, and alphabetical Apps sections in Grid and List modes; Android Release build, emulator interaction smoke and prototype validation passed on the exact PR head.
- [PR #67](https://github.com/behradbhrmi/MobileLauncher/pull/67) is merged. Search supports bounded incremental provider offsets, category-level Load more navigation, stable page ordering and result-ID deduplication. Android validation (including Search pagination smoke and emulator interaction smoke) and prototype validation passed on the exact head. Large-corpus behavior of actual Android content providers still needs fixture/device validation; the 2,500-candidate scan bound is intentional.
- [PR #68](https://github.com/behradbhrmi/MobileLauncher/pull/68) is merged. Android emulator smoke exercises Apps with enlarged font scale and RTL, and checks that the final Customize setting remains above the dock. These automated checks do not replace physical-device acceptance.
- [PR #70](https://github.com/behradbhrmi/MobileLauncher/pull/70) is merged. Home now uses responsive 2/3/4-column tile layout, accent/count group headers, grouped Fluent Customize surfaces and corrected scroll-tail spacing. Exact-head Android Release build, emulator interaction smoke and prototype validation passed.
- [PR #72](https://github.com/behradbhrmi/MobileLauncher/pull/72) is merged. SearchResult and MediaStore now expose optional thumbnail URIs plus compact size, duration and dimensions metadata. Exact-head Android Release build, emulator interaction smoke and prototype validation passed. The UI rendering is tracked separately in [PR #73](https://github.com/behradbhrmi/MobileLauncher/pull/73).
- [PR #73](https://github.com/behradbhrmi/MobileLauncher/pull/73) is open and under exact-head validation. It renders Photos/Videos thumbnails asynchronously on Android 10+ with category-glyph fallback and stale-view/activity guards, and displays compact media metadata.
- Home density still needs visual review across realistic tile counts and screen heights; do not fabricate glance data to fill empty space. Physical-device review remains with the user after a new GitHub Release.
- Apps still needs large-catalog validation, long-label checks, RTL/font-scale verification, and review of both Grid and List modes.
- Search still needs real Android large-corpus provider fixtures/device validation. Provider scans are bounded to 2,500 candidates.

### Validation discipline

Report Android build, emulator interaction, prototype/browser validation and physical-device acceptance separately. The user performs physical-device acceptance after a new GitHub Release is published. Publish a new installable APK only after the latest main-branch Android validation succeeds; an Actions artifact is not a release.


## Current execution snapshot — 26 December 2026

This section supersedes earlier dated status entries above where they conflict.

### v0.4.0 screenshot follow-up

- PRs #65–#72 are merged.
- [PR #73](https://github.com/behradbhrmi/MobileLauncher/pull/73) is now merged as commit `49a1092`. It adds asynchronous Photos/Videos thumbnail rendering on Android 10+ with category-glyph fallback, lifecycle/stale-row guards, and compact media metadata.
- Exact PR-head validation passed: Android Release APK build, Core smoke, Search pagination/provider-isolation smoke, Android emulator interaction smoke, and prototype/Chromium validation.
- The emulator smoke exercised Home, Search, Apps, Customize, theme switching, RTL/font scaling, profile create/switch/delete, Customize dock clearance, app pinning, tile resize, and layout persistence.
- Physical-device acceptance is still pending and belongs to the user after a new GitHub Release.

### v0.4.1 release preparation

- Current published release remains [v0.4.0](https://github.com/behradbhrmi/MobileLauncher/releases/tag/v0.4.0); no v0.4.1 release has been published yet.
- Release preparation is on branch `release/v0.4.1-prep`: Android display version `0.4.1`, version code `7`, and the Android validation artifact/metadata names are aligned to `MobileLauncher-0.4.1.apk` and `0.4.1 (7)`.
- The manual publishing workflow `.github/workflows/publish-android-release.yml` requires a successful **main-branch** Android validation run ID. It creates a non-overwriting prerelease with APK, SHA-256 and build metadata.
- Do not publish from a PR artifact or call an Actions artifact a release. Merge release preparation only after its exact-head Android build, Search smoke, emulator interaction smoke and prototype validation pass. Then validate the merged main commit and publish using that successful main run ID.

### Remaining product validation

- Search thumbnail UI is implemented, but verify varied Photos/Videos, missing/revoked media access, and long metadata on a physical device.
- Search provider large-corpus behavior still needs Android fixture/device validation; local scans are intentionally bounded.
- Review Home density at realistic tile counts and different phone heights; do not fabricate glance data.
- Validate Apps with large catalogs, long labels, RTL, font scaling, and both Grid/List layouts.
- Automated emulator validation is not a substitute for user physical-device acceptance.


## v0.4.1 device screenshot review — 26 December 2026

Five new screenshots are recorded in `docs/test-results/v0.4.1/`. The detailed review and acceptance criteria are in [V0_4_1_SCREENSHOT_POLISH.md](design/V0_4_1_SCREENSHOT_POLISH.md).

- Search Apps results must show each installed app's actual launcher icon rather than a repeated category glyph.
- Every Search result row must preview its available actions in place: Open and Pin for apps; Open and Options for Home tiles; Open and Share for files/media. Other categories expose only actions they actually support.
- Home tiles need a coherent content hierarchy, predictable sizing and spacing, and user-selectable Compact/Balanced/Comfortable density that does not alter saved tile size/order.
- Apps grid density and Customize surface weight remain follow-up polish items. Verify Customize's final profile actions remain reachable above the dock.
- The active XP Nostalgia pack in the screenshots should have its own intentional identity; do not make all packs share identical large blue cards.
- Follow-on tile work includes per-tile accent controls, richer real-data providers, freshness/privacy states, better edit previews, undo, and optional secondary dashboard. These remain planned until implemented and validated.
- Physical-device acceptance remains pending; screenshots are visual evidence, not automated interaction proof.

- The Apps catalog now remembers Grid/List mode, adapts grid columns on wider screens, and exposes Launch / Pin to Home / App info from a long-press context surface. Emulator smoke coverage is extended for the Search app icon/actions, app context actions and Home tile density.


### Detailed v0.4.1 screenshot findings (26 Dec)

The five images in `docs/test-results/v0.4.1/` have now been reviewed at full resolution and the specific observations are documented in [V0_4_1_SCREENSHOT_POLISH.md](design/V0_4_1_SCREENSHOT_POLISH.md).

- Search: repeated generic icons for installed apps; no visible row actions; verify full result-list and Load more reachability.
- Apps: real icons and alphabetic grouping work for 170 apps, but grid cells are tall; compact density and final-row reachability remain follow-up.
- Home: sparse two-tile edit mode leaves large blank canvas; do not fabricate glance content. Compare sparse and populated mixed-size layouts.
- Customize: Restore profile is only partly visible in the screenshot; verify full scroll reachability and clickability rather than assuming dock overlap.
- Theme: screenshot's XP Nostalgia saturated-blue treatment must remain pack-specific and consistent across destinations.


- Apps grid follow-up: tightened phone grid cells from 104dp to 96dp and app icon frames from 44dp to 40dp after reviewing the 170-app screenshot; retain List mode and verify font-scale/RTL accessibility.


## Mobile Fluent Taskbar — accepted design track (26 December 2026)

The accepted direction is one **Mobile Fluent Taskbar** with a compact navigation state and an expanded quick-access workspace. The earlier Action Panel proposal is consolidated into the expanded state; there is no separate dock-attached component.

- Full specification: `docs/design/MOBILE_FLUENT_TASKBAR.md`.
- Preserve Home, Search, Apps and Customize as the four compact destinations. The expansion handle is separate, not a fifth destination.
- Keep pinned app shortcuts out of the compact navigation row; pins and supported quick actions belong in the expanded workspace.
- Use an adaptive four-column phone baseline, reducing columns on narrow screens and increasing only when touch targets remain comfortable.
- Balanced pin capacity defaults to 8; alternatives are 4, 6 and 12.
- Search, Apps and Taskbar share app identity/pin state while Home tile placement remains independent.
- No fake toggles, hidden APIs, process enumeration or Usage Access requirement for the MVP. Running indicators, badges, suggestions, brightness and auto-hide remain deferred.
- Delivery phases: compact foundation; pinned-app workspace; supported quick actions; advanced customization/backup; optional intelligence.
- PR #76 Search/Home polish is merged. The taskbar runtime implementation remains a separate workstream.


### Implementation and validation update — 26 December 2026

The taskbar work is now split into independently reviewable tracks. PR #82 (configuration model) and PR #83 (quick-action capability catalog) are merged. The following work remains under review:

- [PR #81](https://github.com/behradbhrmi/MobileLauncher/pull/81): Android expanded taskbar with pinned-app workspace, real app icons, launch, pin/unpin and stale-package handling. Its Android Release build passed; its first emulator interaction run did not reach the app because the test attempted a MAIN/LAUNCHER intent while this launcher declares a MAIN/HOME entry point. The test harness correction is in PR #85 and must be rerun before acceptance.
- [PR #84](https://github.com/behradbhrmi/MobileLauncher/pull/84): Core configuration adds Compact/Comfortable density and app-label visibility preferences.
- [PR #85](https://github.com/behradbhrmi/MobileLauncher/pull/85): emulator startup now launches the declared HOME intent explicitly. The corrected exact-head emulator run is pending.
- [PR #86](https://github.com/behradbhrmi/MobileLauncher/pull/86): reusable Android quick-action panel for Internet, Bluetooth, Display, Sound, Airplane mode and Do Not Disturb. It routes to Android-owned panels/Settings and deliberately omits permission-gated flashlight until a dedicated permission flow exists.
- [PR #87](https://github.com/behradbhrmi/MobileLauncher/pull/87): Customize UI for 4/6/8/12 pin capacity, Compact/Comfortable density and app-label visibility.
- [PR #88](https://github.com/behradbhrmi/MobileLauncher/pull/88): accessible long-press actions for launch, move earlier/later, unpin and App info.
- [PR #89](https://github.com/behradbhrmi/MobileLauncher/pull/89): emulator interaction coverage for taskbar pinning, expansion, capacity, density and labels.
- [PR #90](https://github.com/behradbhrmi/MobileLauncher/pull/90): taskbar settings are added to independent profile state and portable profile archive export/import, with isolation and corruption tests.

The Core configuration and quick-action catalog tracks passed their exact-head Android build and emulator interaction checks before merge. Other tracks remain pending their current exact-head checks. Do not describe the expanded taskbar as release-ready until the Android emulator flow passes on the merged main commit. Physical-device acceptance remains with the user after a new GitHub Release. The current published APK remains v0.4.1; no taskbar release has been published.


- [PR #92](https://github.com/behradbhrmi/MobileLauncher/pull/92): taskbar interaction coverage is now based on the runtime branch, so its APK includes the actual taskbar controls. It verifies app pinning, expansion, capacity presets, density and labels. PR #89 was closed because it was based on main without the taskbar runtime it attempted to test.
- [PR #93](https://github.com/behradbhrmi/MobileLauncher/pull/93): integrates the Android quick-action panel into the expanded taskbar below pinned apps, with a scrollable workspace and assertions for the supported system actions. Exact-head validation is pending.
- The Search smoke sequence was corrected: pin to Taskbar first while Search remains visible, then perform the separate Pin-to-Home action, which navigates to Home. This removes a false failure caused by trying to access a Search-row action after navigating away.


### Consolidated taskbar implementation — 26 December 2026

The parallel runtime branches have been consolidated to avoid competing MainActivity changes and redundant emulator runs.

- [PR #82](https://github.com/behradbhrmi/MobileLauncher/pull/82) and [PR #83](https://github.com/behradbhrmi/MobileLauncher/pull/83) are merged: versioned configuration model and safe quick-action capability catalog.
- [PR #85](https://github.com/behradbhrmi/MobileLauncher/pull/85) is merged: emulator launches the app through its declared HOME intent; main-branch Android smoke passed after this change.
- [PR #96](https://github.com/behradbhrmi/MobileLauncher/pull/96): adds Compact/Comfortable density and app-label preferences to the Core configuration model.
- [PR #97](https://github.com/behradbhrmi/MobileLauncher/pull/97): implements per-profile taskbar configuration and profile archive round-trip/corruption tests; it was merged into the stacked feature branch, not directly into `main`. [PR #99](https://github.com/behradbhrmi/MobileLauncher/pull/99) promotes this dependency into `main`.
- [PR #98](https://github.com/behradbhrmi/MobileLauncher/pull/98): consolidated Android implementation—expanded taskbar, real app pins, 4/6/8/12 capacity, density and labels, accessible reorder/unpin/app-info actions, quick-action panel and visibility/order customization, plus active-profile and backup/restore integration.

The earlier runtime PRs #81, #87, #88, #92, #93, #94 and #95 were closed as superseded by the consolidated #98 branch. The older #84 and #90 drafts were likewise superseded by #96 and #97. PR #97 was merged into its stacked feature base; PR #99 is the promotion PR that brings its profile/archive changes into `main`. Their work is carried forward in #98 or the replacement Core PRs.

Validation gate: exact-head Android Release build, Core/prototype tests and emulator interaction smoke must all pass on #98 before merging. The test covers app pinning from Search and Apps, expansion/collapse, capacity/density/labels, quick-action visibility/order and app restart persistence. The current published APK remains v0.4.1; no new taskbar APK has been released.


### Follow-up review — 26 December 2026

A code review of the consolidated taskbar found that the pinned-app cell's long-press handler removed the pin immediately, bypassing the implemented action sheet. PR #98 now routes long-press to the action sheet and its emulator test explicitly verifies Launch, Unpin and App info before removing the pin. This is required for the Move earlier/later actions to be reachable as well.

Dependency correction: PR #97 is merged into `feat/taskbar-display-preferences-v2`, not directly into `main`. PR #99 promotes the profile/archive foundation to `main`; after it lands, PR #98 must be retargeted to `main` so its Android runtime can merge without losing the profile dependency.


### Emulator smoke diagnostics and startup hardening — 26 December 2026

The v0.5.0 candidate's first fully instrumented emulator run confirmed that the launcher activity itself was healthy and resumed, but the emulator's background HOME app (Pixel/Nexus Launcher) raised a system ANR dialog. That unrelated dialog stole UI-automator focus and caused the smoke startup helper to retry until failure; the test had not yet reached Search or taskbar actions.

- The diagnostic artifact now preserves the UI hierarchy, screenshots, logcat, input-method state, activity stack and window state on every emulator-smoke exit.
- The startup helper now checks the exact `topResumedActivity` before responding to a system HOME ANR. It dismisses the unrelated HOME process only when MobileLauncher is confirmed as the resumed activity; otherwise it waits and retries.
- Search input is reset deterministically and verified as exactly `settings` before result assertions.
- Inline Search actions and taskbar pinning emit structured log markers so failures can be assigned to UI dispatch, callback entry, pin validation/persistence or workspace refresh.
- The emulator diagnostics are uploaded even when the smoke test fails. The Android Release build and prototype/Chromium validation are independent gates and have passed on the preceding exact head; the new startup fix requires fresh exact-head validation before merge.
- The v0.5.0 candidate APK is a CI artifact only. Do not publish a GitHub Release until exact-head Android emulator interaction smoke and prototype validation pass.

A subsequent exact-head run passed the startup stage and reached Search. Its saved screenshots/XML proved the remaining apparent Taskbar-click failure was also a test-coordinate issue: the software keyboard still covered the lower result row, so the scripted tap landed on the keyboard's `m` key and changed `settings` to `settingsm`. The previous assertion accepted this because it checked for a substring rather than exact equality. The smoke sequence now requires the EditText value to equal exactly `settings`, dismisses the IME, confirms it is hidden and rechecks the query before locating or tapping inline result actions. This makes the tap target visible and the query assertion fail closed.

The next run confirmed the Back key successfully hid the keyboard and left the Search result actions visible. The test's hidden-keyboard assertion was itself too broad: matching `isInputViewShown=true` also matched the stale service diagnostic `mIsInputViewShown=true`, even while `mInputShown=false` and the IME window was not visible. The guard now checks the authoritative `mInputShown` / `mShowInputRequested` flags, avoiding that false positive.

With the IME hidden and the exact query preserved, the next emulator run successfully tapped the Search Taskbar action and verified the expanded workspace, pinned Settings app and four quick actions. It then exposed a separate test assumption: Android Back cleared Search-field focus but did not collapse the expanded taskbar. The script now uses the explicit Collapse taskbar control and asserts the resulting compact state, rather than relying on Back to perform a taskbar-specific action.

The next run confirmed the Search Taskbar action and expanded taskbar state, but showed that refreshing Search after pinning can bring the IME back while the Search field retains focus. The IME switcher then occupies the same lower-right interaction area as the taskbar expansion handle. The smoke sequence now hides the IME again, navigates to Home to clear Search focus, verifies the IME stays hidden, and only then collapses the taskbar. This avoids treating the Android input-method chooser as a taskbar-control failure.

The full interaction run then reached the App Library and exposed a real runtime defect: App-grid long-press was incorrectly wired to the taskbar-only action sheet. That sheet returns immediately for apps that are not already pinned, so users could not reach Pin to Home / Pin to Taskbar / App info from an unpinned app. The handler now routes App Library long-press to the general installed-app action sheet; taskbar-pin long-press remains on its dedicated reorder/unpin sheet.

After the App Library handler correction, the app-action sheet became reachable and its Launch / Pin to Home / Pin to Taskbar / App info assertions passed. The remaining failure was in the test itself: it attempted to recover the selected app's label from the accessibility tree after the dialog had replaced the grid. The script now selects a fully visible app cell and records its label and coordinates before long-pressing, avoiding partially clipped bottom-row targets and reading the label from a dialog-only hierarchy.

The next run successfully opened the App Library action sheet, pinned an app to the taskbar, and completed the label-visibility menu assertions up to Customize navigation. It then showed that the test assumed all Customize settings were in the initial viewport, while Taskbar and profile controls are below the fold. A bounded scroll-to-element helper now searches down and back up before tapping these off-screen settings, including taskbar capacity/density, labels, quick actions, tile density, profiles and restore.

The scroll helper reached the App labels row and toggled the preference successfully. The follow-up assertion then failed because the preference update rebuilds Customize and resets its scroll position to the top; the new value was simply off-screen. A separate scroll-until-visible assertion helper now verifies post-update values without tapping or toggling the setting again.

A later settings pass verified Home/App Library label toggling, capacity selection and density selection, then caught one remaining unconverted direct tap in the script: the second App labels control used the old non-scrolling helper. It now uses the same scroll-to-element path as the other off-screen Customize controls.

The final settings pass had a duplicate App labels sequence later in the script that still used direct taps/assertions after Customize rerender. Both occurrences now use the scroll-aware action and visibility helpers, not only the first pass.

The next pass successfully validated taskbar density and label visibility in both directions. It then hit another post-rerender viewport assumption: the Quick actions summary is below the initial Customize viewport. Its assertion now scrolls to the visible summary before opening the ordering/visibility editor.

The quick-action visibility/order checks now pass, including saving five enabled actions and restoring the four-action selection. The following Home tile-density check exposed a clipped-target edge case: the scroll helper accepted a matching row whose bounds were only a few pixels tall at the viewport edge. The helper now requires a usable, fully visible target rectangle before tapping and keeps scrolling otherwise.

The full settings flow now passes capacity, density, labels, quick-action visibility/order, Home tile density, and profile creation/switch/restart/deletion. The final dock-clearance assertion then caught a test-helper mistake: it used the tap helper on Restore profile, opening the restore flow before measuring the row. It now scrolls the row into view without activating it, then measures its bounds against the Customize dock.
