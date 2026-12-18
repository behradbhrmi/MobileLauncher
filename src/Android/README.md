# Native Android launcher shell

This is the first native vertical slice, built with .NET for Android and platform-native Android views (not .NET MAUI).

## Current scope

- Installable Android application targeting .NET 11 / Android.
- Declares the supported HOME intent filter so Android can offer it as a Home app.
- Renders an initial touch-friendly Metro Fluent-inspired Home surface.
- Uses a simple native search field and sample tile groups.

## Deliberate limitations

This is an early shell scaffold. The search field and tiles are presentation-only: installed-app discovery, app launching, persistent user layout, experience-pack switching, widgets, shortcuts, and default-launcher onboarding are not implemented yet. Android's system chooser/settings remain responsible for selecting the default Home app.

## Build

Install the .NET 11 Android workload and Android SDK, then run:

```sh
dotnet workload install android
dotnet build src/Android/Launcher.Android.csproj -c Release
```

See the platform adapter contract in docs/architecture/ANDROID_PLATFORM_ADAPTER.md for capability and privacy boundaries.
