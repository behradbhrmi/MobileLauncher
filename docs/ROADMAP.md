# Windows Mobile Launcher — Roadmap

Last reconciled: 25 December 2026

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

- Latest published preview: [v0.3.1](https://github.com/behradbhrmi/MobileLauncher/releases/tag/v0.3.1). It is a prerelease with an installable APK, SHA-256 file and build metadata.
- Four user-provided device screenshots for v0.3.1 are present on current `main` under `docs/test-results/v0.3.1`. The screenshots were uploaded after the v0.3.1 tag was created, so they are review evidence on main, not necessarily contents of the tagged source.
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

1. P0 native layout fixes are implemented in PR #51; Android build and emulator interaction smoke passed on the source-fix commit. PR #51 is merged as `ca0117c`.
2. Home density refinement is merged in PR #52 (merge commit `6a296d0`): reduced nonessential vertical gaps and clock prominence while preserving user-selected tile sizes and avoiding synthetic content. Android build, emulator interaction, state/migration and Chromium checks passed on the PR head; post-merge main validation is running.
3. PR #53 merged the theme-aware status/navigation bar colors and glyphs. Full screen-surface consistency and physical contrast checks remain open.
4. PR #54 merged relevance guards for Contacts and Calendar wildcard matches. Continue validating result activation, permission denial/revocation, provider failure/empty states and selected-folder traversal limits.
5. PR #55 adds explicit selected-state semantics to the native dock and expands Search accessibility guidance; Android validation is pending. Continue TalkBack, enlarged-font, RTL, focus-order and touch-target checks.
6. Reconcile this validation matrix with current Android CI evidence; keep the Dashboard optional and secondary.
7. Only then prepare the next release candidate, with fresh main validation, version metadata and GitHub Release assets verified.

## Current hardening status — 25 December 2026

- PR #53 (theme-aware system bars) and PR #54 (Contacts/Calendar search relevance guard) are merged to `main`.
- Post-merge Android Release builds passed for both merge commits; their emulator interaction jobs were still running at the last status check. See [#53 main validation](https://github.com/behradbhrmi/MobileLauncher/actions/runs/51745943256) and [#54 main validation](https://github.com/behradbhrmi/MobileLauncher/actions/runs/51745948630).
- Post-merge prototype/state and Chromium migration validations passed: [#53](https://github.com/behradbhrmi/MobileLauncher/actions/runs/51745943246), [#54](https://github.com/behradbhrmi/MobileLauncher/actions/runs/51745948644).
- PR #55 adds native dock selected-state semantics and clearer Search source/accessibility copy; its Android and prototype validations are pending.
- No v0.3.2 release has been published. The latest installable GitHub Release remains v0.3.1.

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
- The release page contains `MobileLauncher-0.3.1.apk`, `SHA256SUMS.txt` and `BUILD-INFO.txt`.
- It is a prerelease/development preview, not a Play Store production release.
- The four screenshot files currently on main were uploaded after the v0.3.1 tag; do not imply they are part of the tagged release source.
- Do not report an Actions artifact as a GitHub Release.

## Status vocabulary

- **Planned** — accepted scope, no implementation branch.
- **In progress** — implementation or tests actively running.
- **Implemented** — code exists, not yet validated.
- **Validated** — relevant automated checks and emulator evidence passed.
- **Released** — published, installable APK exists in GitHub Releases.

An issue, branch, successful compile or prototype alone never makes a feature validated or released.
