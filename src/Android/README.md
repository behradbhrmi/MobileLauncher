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

This is an early shell, not yet a production launcher. App catalog results are cached for the Activity lifetime; package install/uninstall broadcasts and refresh are not wired yet. The initial Home tiles remain preview content. Persistent user layout, experience-pack switching, shortcuts, widgets, full App Library navigation, default-launcher onboarding, and physical-device validation remain outstanding.

## Build

Install the .NET 11 Android workload and Android SDK, then run:

```sh
dotnet workload install android
dotnet publish src/Android/Launcher.Android.csproj -c Release -f net11.0-android -p:AndroidPackageFormat=apk
```

The Android validation workflow builds the APK, runs the platform-neutral core smoke test, and installs/launches the APK in an Android 35 emulator. Successful builds are automatically published to the repository's GitHub Releases page as the prerelease v0.1.0, with the APK, SHA-256 checksum, and build metadata attached. The Actions artifact remains as a short-term backup.

The release is a development preview, not a Play Store-signed production release. See the platform adapter contract in docs/architecture/ANDROID_PLATFORM_ADAPTER.md for capability and privacy boundaries.
