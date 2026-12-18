# Android platform adapter — architecture contract

## Status and scope

This document defines the boundary between the platform-neutral launcher model and Android system services. The initial implementation choice is .NET for Android with native Android views, targeting API 24+; see [ANDROID_TECH_STACK_DECISION.md](ANDROID_TECH_STACK_DECISION.md). Keep domain and application logic independent of Android SDK types.

Android is the primary target. The launcher must use supported public Android APIs and must not imitate privileged system behavior it cannot own.

## Architectural boundary

Keep product state and behavior independent of Android SDK types:

- **Domain:** groups, tile identity/order/size, content references, experience-pack identifiers, presentation preferences, validation and migrations.
- **Application:** use cases for loading/saving Home, organizing tiles, searching the catalog, switching experience packs, resolving references, and launching content.
- **Platform adapter:** app discovery, launch intents, shortcuts, widgets, wallpaper/system appearance where permitted, lifecycle, and Android navigation integration.
- **Presentation:** touch-first screens and reusable components. Presentation consumes view models and application use cases; it does not call PackageManager or persist domain state directly.

The existing `docs/architecture/launcher-model.ts` is the conceptual contract, not production Android code. Equivalent native interfaces should be introduced only when the Android module and language are selected.

## Android capabilities and boundaries

### Home role and onboarding

- Integrate as a launcher through the platform's HOME intent handling and supported default-home selection flow.
- Explain the value and consequences before asking the user to select the app as their default Home app.
- Never silently replace the user's default launcher or repeatedly nag after dismissal.
- Provide an in-app route to Android's supported default-home settings/role flow where available.
- Handle cancellation, OEM variation, and the case where another launcher remains selected.
- Keep a recoverable path back to the existing launcher; never make setup destructive.

### Installed-app catalog

- Treat Android package identifiers and activity components as platform references, not user-facing identity.
- Query only the app information needed for a launcher catalog, honor Android package-visibility rules, and avoid requesting broad package visibility unless a documented feature truly requires it.
- Reconcile renamed, disabled, uninstalled, suspended, and unavailable apps without deleting the user's tile placement.
- Keep unresolved references visible as recoverable placeholders; do not silently repoint a tile to a different app.
- Launch through supported package/activity launch APIs and report unavailable or permission-denied outcomes explicitly.
- Search and category filtering should operate over a stable catalog snapshot, not trigger repeated full package scans on every keystroke.

### Shortcuts and widgets

- Treat app shortcuts and widgets as distinct content types with separate lifecycle and permission flows.
- Use supported shortcut discovery/pinning APIs; user confirmation must remain under system control.
- Widgets require a real Android widget-host lifecycle, provider binding, sizing, restore and deletion behavior. They are not equivalent to rendering arbitrary HTML cards.
- A widget that cannot be restored must leave its tile placement intact and show an actionable unavailable state.
- Do not promise arbitrary live-tile updates from apps that do not expose a supported provider.

### System surfaces and gestures

- The launcher may provide its own glanceable panel, but it cannot claim to replace Android's privileged notification shade or Quick Settings.
- Preserve Android Back, predictive Back where supported, and system edge navigation. Avoid edge gestures that compete with OS navigation.
- Provide visible controls for actions that also have gesture shortcuts.
- Respect status/navigation bar insets, cutouts, IME resizing, display size, font scaling, and accessibility services.

## Persistence and recovery

- Persist user-owned organization separately from ephemeral platform discovery results.
- Keep stable content references even when a package is temporarily unavailable.
- Use explicit schema versions and deterministic migrations; validate before committing migrated state.
- Back up before destructive migrations and verify writes before considering a migration complete.
- Treat theme, experience pack, density, icon treatment, and Home composition as presentation preferences. Changing them must never rewrite tile identity, membership, order, or size.
- Platform-specific identifiers must be namespaced by provider/platform so they cannot collide with future Windows companion references.

## Privacy and permissions

- Request only permissions required by a user-visible feature, at the point that feature is enabled.
- Do not collect contacts, notification contents, usage statistics, location, or other sensitive data as a prerequisite for the basic launcher.
- Make optional integrations independently disableable and explain what data they expose.
- Avoid logging package inventories, notification contents, search queries, or user layout contents.

## Native implementation gates

Before expanding the native Android module:

1. Prototype browser checks pass for navigation, search, experience-pack preservation, and viewport combinations.
2. Keep the selected .NET for Android / native-view implementation aligned with the API 24+ minimum.
3. Define launcher onboarding and fallback behavior.
4. Validate the implemented app discovery and launch vertical slice, including package visibility, on at least one emulator/device.
5. Add persistence and migration tests before wiring user state to the UI.
6. Add widget hosting only after app catalog and launch flows are stable.

## First native vertical slice

The first runnable Android milestone should be deliberately small:

- Installable app with HOME intent handling and a user-controlled default-launcher selection flow.
- Home screen showing the persisted group/tile model.
- Real installed-app catalog with search and launch.
- Stable tile references and graceful missing-app state.
- Dark/light theme and experience-pack selection backed by independent presentation preferences.
- Automated build and unit tests in GitHub Actions.

Do not include widget hosting, notification access, Quick Settings replacement, Windows companion synchronization, or broad permissions in this first slice.
