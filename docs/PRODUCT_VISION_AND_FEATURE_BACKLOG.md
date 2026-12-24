# Product Vision and Future Feature Backlog

> Status: planning baseline. This document records product direction and candidate capabilities for future implementation. Items are not commitments to ship every feature; scope is selected by priority, feasibility, Android platform constraints, privacy, and user feedback.

## 1. Product vision

Build a touch-first Android launcher with the character of Windows Phone / Windows 10 Mobile and the refinement of Windows 11 Fluent design. It should feel like a native mobile experience, not a desktop shell squeezed onto a phone.

The product's approved direction is **Metro Fluent Mobile**:
- Windows Phone live-tile identity, strong Metro typography, glanceable information, and direct manipulation.
- Windows 11-inspired Fluent refinement: depth, subtle translucency/materials, rounded geometry, motion, and a polished dark Mica-inspired default.
- A complete light theme as a first-class alternative.
- Android is the primary platform. A Windows companion is a secondary/experimental direction.
- Preserve Android system navigation and expected platform behavior.

## 2. Experience architecture

One shared launcher core, with replaceable visual experience packs. Switching packs must not change the user's content, tile data, app organization, or core behavior.

Approved/default packs:
1. Metro Fluent Mobile (default)
2. Fluent Mobile
3. Modern Metro
4. Classic Mobile
5. XP Nostalgia

Future optional visual directions to evaluate:
- Windows Aero nostalgia
- Minimal Fluent

Packs should be token- and component-driven (palette, typography, spacing, shape, materials, motion, tile treatments), not separate implementations of launcher behavior.

## 3. Core navigation and information architecture

The primary floating mobile dock has four destinations:
- **Home** — personal, configurable live-tile canvas; not an app catalog.
- **Search** — universal search across permitted local content and explicit web search.
- **Apps** — complete installed-app library and organization.
- **Customize** — preview-led personalization and experience-pack editor.

The full app list belongs in Apps. Home should be a personal dashboard with pinned, glanceable, actionable tiles and widgets.

Android Back, edge navigation, system gesture navigation, and accessibility expectations take priority over custom launcher gestures.

## 4. Feature backlog

### P0 — Core experience and release quality

#### Home / live-tile canvas
- Replace the sparse placeholder/app-list-like Home with a substantial, customizable Metro live-tile canvas.
- Support tile sizes (compact, standard, wide, large), grouping, drag-and-drop ordering, and persistent layout.
- Add meaningful tile types and content providers rather than decorative static blocks.
- Add tile folders/groups and user-defined sections.
- Support multiple Home pages or profiles, with a clear page-switching model.
- Add tile context actions and an edit mode with obvious affordances.
- Provide responsive layouts for compact, standard, and tall phones.
- Define useful empty, loading, error, and offline states.
- Add subtle, configurable tile animations; respect reduced-motion settings.
- Explore native Android widget integration without compromising stability or battery life.

#### Universal Search
Search should go beyond installed apps. Implement a provider-based architecture with grouped, ranked results and explicit permission boundaries.

Candidate searchable sources:
- Installed apps and launcher shortcuts
- Home tiles, groups, and launcher settings
- Files and folders that Android makes available under scoped-storage rules
- Photos and videos through MediaStore
- Audio and other media through MediaStore
- Contacts only after a clear user opt-in and runtime permission
- Calendar items only with explicit opt-in and appropriate permission
- Device settings and supported settings destinations
- Notifications only where platform access is explicitly enabled by the user
- Web search, initiated explicitly by the user
- User-created shortcuts and launcher actions

Search quality and interaction:
- Debounced input, cancellation, stale-result protection, deterministic ranking, and provider-level failure isolation.
- Clear category filters, grouped results, useful icons/metadata, and actionable result rows.
- Quick actions, calculator/unit conversions, and command-like shortcuts as later enhancements.
- Optional voice input, spelling tolerance, and on-device semantic search only after privacy, latency, and resource costs are assessed.
- Do not silently upload local content or queries to external services.

#### Apps / App Library
- Complete alphabetical list and optional grid layouts.
- Search, category/group organization, favorites, recently used, and hidden-app controls.
- Long-press/context actions, multi-select, and shortcuts where Android supports them.
- Reliable app refresh after install, update, uninstall, and package changes.

#### Customize Studio
- Build a visual, preview-led customization experience.
- Experience-pack selection with clear previews.
- Theme, accent, wallpaper, icon, tile color, tile size, density, layout, and dock options.
- Preview changes before applying; support reset and safe defaults.
- Keep personalization controls discoverable and usable on phone screens.

#### Quality and release readiness
- Test every dock destination, tile action, app launch, settings route, and customization control.
- Validate persistence, migration, process recreation, permissions, and package-change behavior.
- Add accessibility labels, touch-target checks, contrast checks, and reduced-motion behavior.
- Keep browser prototype, native Android behavior, and documented specs aligned.
- Distinguish build, unit, browser, emulator, and physical-device validation.
- Publish installable APKs through GitHub Releases; Actions artifacts alone are not a user-facing release.

### P1 — System surfaces and deeper interaction

#### Notification Center and Quick Settings
- Explore a launcher-owned notification overview and quick controls.
- Use only Android-supported APIs and explicit user-granted notification access where required.
- Do not imply that a third-party launcher can freely replace privileged system UI.
- Provide clear permission education, graceful fallback, and revocation handling.

#### Fluent Control Center
- Design a touch-friendly panel for launcher-level controls and supported Android settings shortcuts.
- Avoid duplicating or fighting the device's native Quick Settings gestures.

#### Gesture system
- Make supported launcher gestures configurable (for example: swipe actions, double tap, or tile-specific gestures).
- Preserve Android Back, Home, Recents, and edge-navigation gestures.
- Provide conflict detection, discoverable hints, and an easy reset.

#### Widgets and dashboard
- Add a dedicated widget/dashboard composition option.
- Investigate Android AppWidgetHost integration, resize behavior, widget configuration, and lifecycle/battery implications.

#### Tile Studio
- Let users create and edit tiles with icon, label, color, size, action, and supported data source.
- Provide safe action choices and clear permission boundaries.

### P2 — Personalization and automation

- Multiple launcher profiles and backup/restore.
- Advanced icon/tile studio and user-defined tile templates.
- Tile badges and glanceable status where data is legitimately available.
- Wallpaper effects such as parallax, with performance and accessibility controls.
- Optional automation rules and contextual layouts, always transparent and user-controlled.
- Theme/experience-pack sharing or a curated theme catalog, subject to security and review.
- A lightweight file-browsing surface only if it adds value beyond Android's existing file tools.

### P3 — Exploratory directions

#### External display / Continuum-inspired mode
- Evaluate an optional external-display experience for keyboard, mouse, and larger screens.
- This is secondary to the phone-first launcher and must not drive the primary UI architecture.

#### Windows companion
- Explore shared design contracts, settings synchronization, and companion workflows.
- Do not let companion requirements compromise Android-first delivery.

#### Advanced search
- Evaluate local semantic indexing, natural-language commands, and cross-source ranking after the privacy and resource model is proven.

## 5. Design and engineering principles

- **Phone-first:** optimize for one-handed reach, touch targets, portrait use, and mobile performance.
- **Metro clarity:** strong hierarchy, typography, purposeful color, glanceable information, and direct interaction.
- **Fluent restraint:** materials and effects support content; they do not obscure it.
- **One core, many skins:** experience packs change presentation, not user data or business logic.
- **Composable modules:** Home, Search, Apps, Customize, widgets, and system surfaces use clear contracts and shared state/providers.
- **Privacy by default:** local-first indexing; ask before accessing contacts, calendar, notifications, or other sensitive sources.
- **Platform honesty:** respect Android permission, scoped-storage, background-execution, and system-UI limitations.
- **Accessibility and performance:** contrast, semantics, reduced motion, battery, memory, and older-device behavior are release criteria.
- **No cosmetic-only completion:** a screen is not complete until its controls, navigation, persistence, and error states work.

## 6. Suggested delivery sequence

1. **Stabilize the release pipeline and current native shell.** Keep installable GitHub Releases as the user testing gate.
2. **Rebuild Home as the real live-tile canvas.** Make the Home/App distinction unmistakable.
3. **Expand Search in parallel.** Prioritize MediaStore files/photos/videos/audio, then opt-in Contacts and other sources.
4. **Complete Apps and Customize.** Deliver the full app library and preview-led experience-pack editor.
5. **Raise quality.** Navigation, gestures, persistence, accessibility, migration, emulator and physical-device validation.
6. **Add P1 system surfaces and widgets.**
7. **Add P2 personalization/automation.**
8. **Evaluate P3 external-display and Windows companion directions.**

Work may proceed in parallel when modules are independent, but merge only focused changes with validation. Keep release blockers visible and do not treat a green build as proof that the product vision is complete.

## 7. Competitive review — Microsoft Launcher for Android

A structured review is a planned research task, not yet a completed product audit. Use the current Google Play listing, Microsoft's official support/documentation, and hands-on testing of the current app version where available.

Review these areas:
- Home/feed composition, app grid, folders, widgets, and personalization
- Search scope, result presentation, and integration with Microsoft services
- Dock, gestures, app drawer, notification badges, and contextual actions
- Wallpaper, icon packs, themes, and layout backup/restore
- Performance, onboarding, permission requests, privacy disclosures, and accessibility
- Strengths, friction points, and gaps relative to Metro Fluent Mobile

For each observed feature, record: behavior, evidence/source, user benefit, limitations, and decision (adopt the idea, adapt it, deliberately differ, or defer). Do not copy Microsoft's branding or assume a feature is available without verifying the current app version.

The goal is to learn from Microsoft's mature Android launcher while preserving this project's distinct Windows Phone live-tile identity and touch-first Metro Fluent direction.

## 8. Decision log

- Approved product direction: Metro Fluent Mobile.
- Android is primary; Windows companion is secondary/experimental.
- Default Home: Metro Fluent Canvas with Windows Phone-inspired live tiles and Windows 11 Fluent refinement.
- Default theme: dark Mica-inspired; full light theme required.
- Primary dock: Home / Search / Apps / Customize.
- Home is a customizable dashboard; Apps is the full app catalog.
- Search must cover more than installed apps, subject to Android APIs and explicit permissions.
- Preserve Android system navigation gestures.
- Experience packs must preserve user content and core behavior.
- Fresh installable APK must be published through GitHub Releases before user device testing.

## 9. Working checklist

- [ ] Complete the Microsoft Launcher competitive review and add evidence-based findings here.
- [ ] Translate P0 items into focused implementation issues/PRs.
- [ ] Track each feature as planned, in progress, implemented, and validated separately.
- [ ] Keep this document updated when priorities or product decisions change.


## 10. Microsoft Launcher — initial desk research (24 December 2026)

> Review status: **initial public-source review completed; hands-on device audit still outstanding.** Feature availability can vary by app version, region, account, and Android version. Recheck before implementation.

### Verified capabilities and observations

| Area | Publicly documented behavior | Product implication |
|---|---|---|
| Glance/feed | Personalized feed can surface Outlook calendar, To Do, Sticky Notes, recent Microsoft 365 documents, and recent activity. | Treat Home as a useful personal dashboard, not merely a grid of app shortcuts. Keep our live-tile canvas visually distinct and provider-based. |
| Setup/migration | Users can start fresh or import an existing home-screen layout. | Provide a safe import/onboarding path and explain what will and will not migrate. |
| Personalization | Custom icon packs/adaptive icons, wallpapers including daily Bing imagery, and dark theme are listed. | Our Customize Studio should offer coherent theme, icon, wallpaper, tile and layout previews. |
| Backup/restore | Backups can be stored locally or in OneDrive for transfer between phones or trying layouts. | Prioritize reliable local backup/restore first; evaluate optional cloud export later with explicit user choice. |
| Gestures | Swipe, pinch, double-tap and other Home-surface gestures are advertised. Some optional actions use Accessibility Service permission. | Build configurable gestures, but preserve Android system navigation and explain sensitive permissions. |
| Permission model | Public listing identifies optional microphone, photos/video, notifications, contacts, location, phone, camera and calendar permissions for particular functions. Microsoft says the launcher remains usable without them, with some feature limitations. | Use granular opt-in permissions and graceful feature fallbacks; never request all permissions at first launch. |
| Feed/account/privacy | Microsoft's privacy statement says Glance data can sync across signed-in devices; News Feed can be personalized and include advertisements; weather can use location or a supplied postal code. | Make cloud sync and external content integrations optional and transparent. Keep local-first launcher functionality independent of account sign-in. |
| Work profile | Microsoft describes support for Android work-profile separation. | Consider profile-aware app presentation only after core launcher behavior is stable and Android's profile boundaries are respected. |
| Frequently used apps | Microsoft Support says the Frequently Used Apps order is automatically generated from usage and cannot be manually reordered or populated directly. | Preserve explicit user control: pinning, manual sorting, favorites and groups should not be overridden by usage ranking. |

### Strengths worth learning from

- A productivity-oriented feed brings together tasks, calendar, notes and recent work.
- Setup supports both a fresh start and importing a previous launcher layout.
- Backup/restore treats the Home layout as user data worth protecting.
- Broad personalization and gesture support make the launcher adaptable.
- Optional permissions and feature degradation are documented rather than making every permission a hard prerequisite.

### Differentiation opportunities for Metro Fluent Mobile

- Make the Home canvas genuinely tile-first, with meaningful live content and user-arranged tile sizes/groups; don't simply reproduce a feed page.
- Keep the four-destination Home / Search / Apps / Customize navigation model.
- Give users direct control over app ordering and tile composition.
- Build universal Search across permitted local sources, not only around a vendor account/ecosystem.
- Make experience packs switchable without changing content or behavior.
- Keep Microsoft-account/cloud integrations optional; prioritize local functionality and privacy.
- Preserve Android system gestures and avoid relying on Accessibility Service for core navigation.

### Evidence and references

- [Microsoft Support — Using Microsoft Launcher on Android](https://support.microsoft.com/en-us/office/using-microsoft-launcher-on-android) — setup, importing layouts, launcher behavior and frequently used apps.
- [Google Play — Microsoft Launcher](https://play.google.com/store/apps/details?id=com.microsoft.launcher) — current public feature description, gestures, backup/restore and optional permissions. Listing observed 24 December 2026; recheck current version before relying on details.
- [Microsoft Privacy Statement — Microsoft Launcher](https://www.microsoft.com/en-gb/privacyoobe/oobeprivacystatementblue) — Glance, News Feed, weather, backup and work-profile data practices.

### Remaining hands-on audit

- [ ] Install the current Google Play version on a test Android device and record the exact version/build.
- [ ] Capture Home, Glance/feed, app drawer, search, folders, widgets, dock and Customize screens.
- [ ] Exercise gestures and note any conflicts with Android system navigation.
- [ ] Test onboarding with and without Microsoft account sign-in.
- [ ] Decline optional permissions one by one and record which features degrade.
- [ ] Test backup/restore and imported layout behavior.
- [ ] Measure cold start, Home interaction smoothness, memory and battery behavior under comparable conditions.
- [ ] Update this section with screenshots, reproducible observations, and adopt/adapt/differ/defer decisions.


## 11. Product decisions — selected Microsoft Launcher inspirations (24 December 2026)

The user reviewed the Microsoft Launcher-inspired feature ideas and selected **four** concepts as worthwhile. These are approved product-direction inputs, not a commitment to clone Microsoft Launcher or reproduce its UI.

### Selected inspirations

1. **Glance — adapt strongly.** Evolve this into the Metro live-tile canvas: glanceable, actionable information integrated into user-arranged tiles. It must not become a conventional feed that displaces the Start screen. Candidate content includes calendar, tasks, notes, weather, reminders, recent media, and device status, subject to opt-in data providers and Android permissions.
2. **Universal Search — adapt strongly.** Treat Search as a system-wide discovery and action surface, not an app-only search box. Search permitted local content and launcher data (apps, files, photos, videos, audio, settings, Home tiles, and opt-in contacts/calendar/notifications), plus explicit web search. Support useful quick actions as the provider architecture matures.
3. **Backup, Restore & Profiles — approved.** Treat launcher configuration as user-owned data. Prioritize reliable local backup and restore, export/import, validation, versioned migrations, and multiple named profiles. Optional cloud synchronization may be evaluated later, with explicit provider choice and consent; core backup must not require a Microsoft account or any cloud account.
4. **Productivity Dashboard — approved as optional secondary surface.** Provide a separate, optional dashboard/page reachable by horizontal swipe or another discoverable navigation affordance. It may compose calendar, tasks, notes, weather, reminders, and other selected information. It must not replace or dilute the primary Metro Start/live-tile canvas, and users must be able to disable it.

### Explicitly not selected for feature parity

The user did not find the other Microsoft Launcher suggestions compelling enough to prioritize as standalone features. Do not add them merely to match Microsoft Launcher. In particular, do not elevate its gesture set, conventional app-organization model, or generic customization/backup-adjacent features solely because Microsoft offers them. Existing launcher requirements (Apps destination, Customize destination, Android navigation compatibility, and theme/experience-pack architecture) remain independently valid.

### Priority and implementation guidance

- **P0:** Continue building the real Metro live-tile Home and universal Search; these remain the two defining product pillars.
- **P1:** Design the optional Productivity Dashboard as a separate page/surface sharing the same provider/data contracts as Glance and Search.
- **P1/P2:** Promote backup/restore and named profiles ahead of generic automation: first implement local versioned backup/restore and export/import; then add multiple profiles; only later consider optional cloud sync.
- Keep all four concepts modular and provider-based. Respect permissions, scoped storage, privacy, accessibility, battery use, and graceful degradation.

### Decision summary

The selected Microsoft Launcher inspirations are **Glance, Universal Search, Backup/Restore & Profiles, and an optional Productivity Dashboard**. The first two are the strongest/core inspirations. Backup/profiles and the secondary productivity surface are approved supporting capabilities. Metro Fluent Mobile must retain its own Windows Phone live-tile identity rather than becoming a Microsoft Launcher clone.

## Native UI hardening from v0.3.1 device review (25 December 2026)

Treat the following as P0/P1 quality work within the existing P0 core-experience scope:

- **P0 — App Library row geometry:** enforce a dedicated icon column and text gap; constrain long labels to the remaining width; test narrow screens, large font scale, RTL and TalkBack.
- **P0 — Customize dock-safe scrolling:** ensure the final setting is not covered by the floating dock or Android navigation area and can be fully reached and activated.
- **P1 — Home composition:** improve short-content vertical balance and clock-tile prominence while preserving user tile sizes and avoiding fabricated glance data.
- **P1 — Theme coherence:** define consistent top-bar, background, card and dock surface tokens for both light and dark themes.
- **P1 — Universal Search validation:** verify audio result activation and provider-specific result actions, categories, counts, empty/error states, and permission-denied/revoked behavior.

The evidence is four user-provided v0.3.1 screenshots. These establish visible layout observations only, not functional correctness. Track execution and device evidence in [the roadmap](ROADMAP.md) and [validation matrix](prototype/VALIDATION_MATRIX.md).
