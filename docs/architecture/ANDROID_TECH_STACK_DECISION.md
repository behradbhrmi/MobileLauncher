# Android technology decision

**Status:** Selected and implemented as initial native vertical slice  
**Decision:** Use .NET for Android with native Android APIs and native Android views for the launcher shell. Do not use .NET MAUI for the launcher surface at this stage.

## Why this choice

- The project owner works primarily in C# and has a .NET 11 toolchain.
- A launcher is a system-integrated Android application: HOME intent handling, package/activity discovery, shortcuts, widgets, insets, lifecycle and Back behavior all require direct Android API integration.
- .NET for Android provides C# while retaining direct access to Android framework APIs and avoids introducing a cross-platform UI abstraction before the Android shell is proven.
- The existing product/domain contracts remain platform-neutral. Android SDK types stay inside src/Android and its future platform adapter.

## Consequences

- Android is the first executable target; Windows remains a companion/experimental target.
- Use native Android lifecycle, intent, package manager, role, shortcut and widget APIs through .NET bindings.
- Keep domain/application logic separate from Activities and Android Views as the project grows.
- Add an automated Android build in GitHub Actions immediately; add emulator/device validation before claiming runtime compatibility.
- Revisit MAUI only if a real Windows companion or shared UI requirement later outweighs the system-integration trade-offs.

## First vertical-slice boundary

The initial app declares the HOME intent and renders a touch-first Home preview. It does not yet claim to enumerate or launch installed apps, persist the user's layout, host widgets, or complete default-launcher onboarding. Those features will be added behind explicit platform adapter interfaces and tested incrementally.
