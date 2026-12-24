# Native Android launcher shell

This is the first native vertical slice, built with .NET for Android and platform-native Android views (not .NET MAUI).

## Implemented

- Installable Android application targeting .NET 11 / Android API 24+.
- Declares the supported HOME intent filter so Android can offer it as a Home app.
- Renders a dedicated Metro Fluent Home tile canvas, separate App Library, Search and Customize destinations.
- Discovers activities that opt into the standard MAIN / LAUNCHER intent, with alphabetical search.
- Filters the discovered app catalog by app label and launches selected apps through Android's package manager.
- Declares narrow package visibility for launcher activities rather than requesting broad package inventory access.

## Current limitations

This is an early shell, not yet a production launcher. The current v0.3.0 branch implements basic app pinning, tile resize, move up/down, removal, group creation and layout persistence. Drag-and-drop placement, adaptive multi-column tile packing, real app icons on tiles, group-specific app pinning, full experience-pack switching, shortcuts, widgets, default-launcher onboarding and physical-device validation remain outstanding. Android emulator validation is pending for this branch.

## Build

Install the .NET 11 Android workload and Android SDK, then run:

```sh
dotnet workload install android
dotnet publish src/Android/Launcher.Android.csproj -c Release -f net11.0-android -p:AndroidPackageFormat=apk
```

The Android validation workflow builds the APK, runs the platform-neutral core smoke test, and installs/launches the APK in an Android 35 emulator. The latest published development preview is [v0.3.1](https://github.com/behradbhrmi/MobileLauncher/releases/tag/v0.3.1), with `MobileLauncher-0.3.1.apk`, `SHA256SUMS.txt`, and `BUILD-INFO.txt` attached. The Actions artifact remains a short-term backup; it is not a substitute for the GitHub Release.

The release is a development preview, not a Play Store-signed production release. See the platform adapter contract in docs/architecture/ANDROID_PLATFORM_ADAPTER.md for capability and privacy boundaries.

## v0.3.1 device screenshot review follow-up

The user-provided screenshots under `docs/test-results/v0.3.1` show the native Home, Search, Apps and Customize destinations. Follow-up native UI work is tracked in the root roadmap:
- App Library: separate icon and label columns; safe long-label wrapping/ellipsizing.
- Customize: scroll content must clear the floating dock and Android system navigation.
- Home: tune tile density and clock prominence to use the viewport intentionally without synthetic data.
- Search: validate actual result activation and permission/provider states, not only visible matching rows.

Do not treat screenshot review as a substitute for Android build, emulator interaction, or physical-device accessibility validation.
