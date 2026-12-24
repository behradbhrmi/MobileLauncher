# Windows Mobile Launcher — Roadmap

Last reconciled: 24 December 2026

## Product direction

**Metro Fluent Mobile** remains the primary direction: a touch-first Android launcher combining Windows Phone / Windows 10 Mobile Start tiles with Windows 11 Fluent refinement. The primary Home is a customizable Metro canvas, not an app catalog or generic feed.

- Android is the primary platform; Windows is a companion/experimental target.
- Default experience: dark Mica-inspired theme, with a complete light theme.
- Four-destination floating dock: Home, Search, Apps, Customize.
- Preserve Android system navigation and touch ergonomics.
- Experience packs change presentation, not content or behavior.
- Glance/live information belongs in tiles. The optional Productivity Dashboard is a secondary page and must never replace Start.
- Local-first behavior is the default. Cloud sync and external account connections remain optional.

## Verified baseline on main

Main currently includes:
- Metro Start tile canvas with editable/persisted layout.
- Native Android HOME intent, installed-app catalog and app launch.
- Search across installed apps, pinned Home tiles, permission-aware Photos/Videos/Audio, Android settings, and explicit browser search.
- Clock/date and battery Glance tiles.
- Local profile export/import using Android Storage Access Framework, a versioned archive codec, validation, a bounded 5 MB import read, and confirmation before replacing the current Home state.

Important distinctions:
- MediaStore search is not a general file-system crawler. Modern Android scoped storage limits broad document access; document search needs a user-selected SAF source or another permission-appropriate provider.
- Contacts, Calendar, and notification content are not searched by default. Any such provider must be explicitly enabled and permission-gated.
- Clock and battery are the first Glance tiles, not a complete live-tile provider system.
- Export/restore currently handles one selected launcher state. Named profiles and switching are separate work.
- The productivity dashboard design/prototype is not yet a native Android feature.

## Active integration board

| Workstream | Tracking | Current state | Next gate |
|---|---|---|---|
| Clock and battery Glance tiles | [PR #36](https://github.com/behradbhrmi/MobileLauncher/pull/36) | Merged | Extend provider-backed tiles |
| Backup and restore | [PR #38](https://github.com/behradbhrmi/MobileLauncher/pull/38) | Merged | Verify combined main emulator flow |
| Named profile catalog/domain | [PR #39](https://github.com/behradbhrmi/MobileLauncher/pull/39) | Validation running after smoke-test correction | Green Android validation and emulator coverage |
| Native named-profile screen/persistence | [PR #40](https://github.com/behradbhrmi/MobileLauncher/pull/40) | Depends on #39; Android build fix submitted, fresh CI running | Verify migration, create/switch/rename/delete, restart persistence |
| Optional Dashboard prototype | [PR #41](https://github.com/behradbhrmi/MobileLauncher/pull/41) | Chromium validation running | Validate navigation, opt-in and disabled behavior |
| Universal Search expansion | [Issue #19](https://github.com/behradbhrmi/MobileLauncher/issues/19) | Existing app/Home/media/settings/web providers; more sources outstanding | Add opt-in Contacts/Calendar and user-selected document sources |
| Glance provider expansion | [Issue #18](https://github.com/behradbhrmi/MobileLauncher/issues/18) | Clock and battery slice merged | Provider states, media/calendar/weather/notes, refresh and privacy contracts |
| Productivity Dashboard native page | [Issue #21](https://github.com/behradbhrmi/MobileLauncher/issues/21) | Design contract + prototype in progress | Reuse shared providers; remain optional and secondary |

### Parallel work rules

- Keep profile domain, native profile UI, dashboard prototype, and search providers on isolated branches.
- Avoid simultaneous edits to `MainActivity.cs`; queue or cherry-pick those changes deliberately.
- Every PR must pass the relevant Android build, Core smoke tests, prototype/Chromium checks, and emulator interaction coverage before merge.
- A green build is not proof of correct device behavior. Report compile, browser, emulator, and physical-device validation separately.
- Never request Contacts, Calendar, Location, or Notification access by default.
- Never claim local files are globally searchable without a supported Android access mechanism.
- Demo dashboard content must be clearly marked as sample data; native providers must not fabricate live values.

## Immediate execution sequence

1. Finish PR #39's profile catalog validation; fix any real implementation/test failures before merge.
2. Finish PR #40's Android build and emulator validation. Verify old single-profile state migrates into Default without loss; verify each profile stays isolated across app restart and export/restore.
3. Merge the profile domain and native UI in dependency order.
4. Finish PR #41 Chromium validation; merge only if the optional page is disabled by default, preserves the Start canvas and four-item dock, and has no navigation regressions.
5. Extend Universal Search with opt-in Contacts and Calendar providers, plus SAF-selected documents. Keep permission denial and empty states useful.
6. Extend Glance incrementally with real provider-backed calendar, media, weather and notes tiles. Do not ship fake live content.
7. Implement the native optional Dashboard after provider contracts stabilize; support card configuration and graceful empty/error states.
8. Run full Android build, Core smoke, browser suite and emulator interaction suite on the integrated main branch.
9. Publish v0.3.1 only after the APK artifact is verified and the guarded manual release workflow has published the APK to GitHub Releases.

## Release status

- Latest published release: **v0.3.0**.
- Android project version is prepared for **v0.3.1** (`ApplicationDisplayVersion=0.3.1`, `ApplicationVersion=4`).
- v0.3.1 is **not published** until a release page contains the installable APK and its build/checksum metadata.
- Main Android validation creates the APK artifact; the separate guarded release workflow must publish it.
- Do not report an Actions artifact as a GitHub Release.

## Status vocabulary

Use these independently for each deliverable:
- **Planned** — accepted scope, no implementation branch.
- **In progress** — implementation or tests actively running.
- **Implemented** — code exists, not yet validated.
- **Validated** — relevant automated checks and emulator evidence passed.
- **Released** — published, installable APK exists in GitHub Releases.

An issue, branch, or successful compile alone never makes a feature validated or released.
