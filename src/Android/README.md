# Native Android launcher shell

This is the first native vertical slice, built with .NET for Android and platform-native Android views (not .NET MAUI).

## Implemented

- Installable Android application targeting .NET 11 / Android API 24+.
- Declares the supported HOME intent filter so Android can offer it as a Home app.
- Renders an initial touch-friendly Metro Fluent-inspired Home surface from the platform-neutral core defaults.
- Discovers activities that opt into the standard MAIN / LAUNCHER intent.
- Filters the discovered app catalog by app label and launches selected apps through Android's package manager.
- Declares narrow package visibility for launcher activities rather than requesting broad package inventory access.

## Current limitations

This is an early shell, not yet a production launcher. App catalog results are cached for the Activity lifetime; package install/uninstall broadcasts and refresh are not wired yet. The initial Home tiles remain preview content. Persistent user layout, experience-pack switching, shortcuts, widgets, full App Library navigation, default-launcher onboarding, and emulator/device validation remain outstanding. Android's system chooser/settings remain responsible for selecting the default Home app.

## Build

Install the .NET 11 Android workload and Android SDK, then run:

```sh
dotnet workload install android
dotnet publish src/Android/Launcher.Android.csproj -c Release -f net11.0-android -p:AndroidPackageFormat=apk
```

The CI workflow publishes `MobileLauncher-0.1.0.apk` as the `MobileLauncher-Android-APK` artifact after a successful Release publish. Download it from the Android validation run's Artifacts section. The artifact includes a SHA-256 checksum and build metadata. This is a CI build for testing, not a Play Store-signed release.

See the platform adapter contract in docs/architecture/ANDROID_PLATFORM_ADAPTER.md for capability and privacy boundaries.
