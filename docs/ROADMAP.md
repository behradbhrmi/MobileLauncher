# Windows Mobile Launcher — Roadmap

Last reconciled: 24 December 2026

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
- Search across installed apps, pinned Home tiles, permission-aware Photos/Videos/Audio, Android settings and explicit browser search.
- Clock/date and battery Glance tiles.
- Versioned local profile archive export/import through Android Storage Access Framework, validation, bounded import and explicit restore confirmation.
- Named profile catalog and native profile UI: create, switch, rename and delete, with independent profile state and a Default-profile migration path.
- Dashboard prototype in the browser/prototype surface; it is not yet a native Android Dashboard page.

Important distinctions:
- MediaStore search is not a general file-system crawler. Document search requires a user-selected SAF folder or another permission-appropriate provider.
- Contacts and Calendar are not searched by default. Any such provider must be explicitly enabled and permission-gated.
- Clock and battery are the first Glance tiles, not a complete provider-driven live-tile system.
- Profile backup/restore and named profile switching are distinct capabilities: both are present, but cloud sync is not part of this milestone.
- A prototype or green build does not prove a feature is complete on a physical device.

## Active integration board

| Workstream | Tracking | Current state | Next gate |
|---|---|---|---|
| Local backup/restore | [PR #38](https://github.com/behradbhrmi/MobileLauncher/pull/38) | Merged | Keep archive compatibility covered by tests |
| Named profile domain and native UI | [PR #40](https://github.com/behradbhrmi/MobileLauncher/pull/40) | Merged; Android Release build and emulator interaction smoke passed | Continue hardening migration, recovery and profile backup behavior |
| Optional Dashboard prototype | [PR #41](https://github.com/behradbhrmi/MobileLauncher/pull/41) | Merged as prototype work | Native implementation remains separate; keep optional and secondary |
| Universal Search | [PR #46](https://github.com/behradbhrmi/MobileLauncher/pull/46) | Fresh integration branch based on current main; Android and prototype validation running | Pass emulator smoke, verify opt-in permission flows and SAF folder selection |
| Glance / Live Tile Home | [Issue #18](https://github.com/behradbhrmi/MobileLauncher/issues/18) | Clock and battery tiles are live; broader provider surface outstanding | Add honest provider states, useful data sources, refresh behavior and accessibility |
| Native Productivity Dashboard | [Issue #21](https://github.com/behradbhrmi/MobileLauncher/issues/21) | Prototype only | Define native provider contracts; add only real or explicitly user-entered data |
| Release v0.3.1 | [Releases](https://github.com/behradbhrmi/MobileLauncher/releases) | Not published; latest is v0.3.0 | Validate integrated main APK, run guarded release workflow and verify GitHub Release assets |

## Immediate execution sequence

1. Finish PR #46's Android Release build, prototype checks and emulator interaction smoke. Fix any failures; merge only after all required checks pass.
2. Run integrated main validation after the Search merge. Verify APK build metadata and installable APK artifact.
3. Publish v0.3.1 through the guarded manual release workflow. The release is complete only when the GitHub Releases page contains the APK, build information and checksum file.
4. Continue Issue #18 in focused increments: typed provider contracts, clock refresh, battery refresh, and real calendar/media/weather sources with explicit opt-in and honest unavailable states.
5. Turn the Dashboard prototype into a native secondary page only after shared provider contracts stabilize. It must remain optional, disabled by default, and must not replace the Metro Start canvas.
6. Continue Apps and Customize quality work: app organization, preview-led customization, accessibility, responsive layouts and reliable persistence.
7. Run integrated Android build, Core smoke, browser/prototype validation and emulator interaction tests before each release candidate.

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

- Latest published release: **v0.3.0**.
- Project version is prepared for **v0.3.1** (`ApplicationDisplayVersion=0.3.1`, `ApplicationVersion=4`).
- v0.3.1 is **not published** until a release page contains the installable APK and its build/checksum metadata.
- Main Android validation creates the APK artifact; the separate guarded release workflow must publish it.
- Do not report an Actions artifact as a GitHub Release.

## Status vocabulary

- **Planned** — accepted scope, no implementation branch.
- **In progress** — implementation or tests actively running.
- **Implemented** — code exists, not yet validated.
- **Validated** — relevant automated checks and emulator evidence passed.
- **Released** — published, installable APK exists in GitHub Releases.

An issue, branch, successful compile or prototype alone never makes a feature validated or released.
