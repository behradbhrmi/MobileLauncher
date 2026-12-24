# Windows Mobile Launcher

A mobile-first launcher and interaction-design learning project inspired by Windows Phone, Windows 10 Mobile, and Windows 11 Fluent Design.

**Design direction:** Metro Fluent Mobile  
**Primary platform:** Android  
**Companion target:** Windows  
**Project intent:** personal learning and experimentation

> Windows 11 is the visual inspiration; mobile is the design constraint.

## Start here

- [Design documentation](docs/design/README.md)
- [Design direction](docs/design/DESIGN_DIRECTION.md)
- [Start screen specification](docs/design/START_SCREEN.md)
- [Fluent-inspired design system](docs/design/FLUENT_DESIGN_SYSTEM.md)
- [Core wireframes](docs/design/CORE_WIREFRAMES.md)
- [Content and layout model contract](docs/design/CONTENT_LAYOUT_MODEL.md)
- [Roadmap](docs/ROADMAP.md)
- [Typed launcher state schema](docs/schemas/launcher-state.schema.json)
- [State persistence and migration plan](docs/architecture/STATE_PERSISTENCE_AND_MIGRATIONS.md)
- [Legacy prototype migration plan](docs/prototype/LEGACY_STATE_MIGRATION.md)

## Interactive prototype

Open [Metro Fluent Home prototype](docs/prototype/metro-fluent-home.html) in a browser. It is a framework-neutral UI exploration, not an installed Android launcher. It includes responsive tile layouts, dark/light theme switching, independent Home density modes, search overlay, navigation states, five visual experience packs, and a Home edit-mode demonstration.

## Native Android implementation

The .NET 11 native Android project declares Android HOME intent handling. The published v0.3.1 development preview includes the Metro tile Home canvas, App Library, Search and Customize destinations, installed-app discovery, and persistent Home/profile capabilities. Four user-provided device screenshots are documented under `docs/test-results/v0.3.1`; physical-device interaction and accessibility validation must still be tracked separately from screenshot review.

- [Native Android source](src/Android/README.md)
- [Android technology decision](docs/architecture/ANDROID_TECH_STACK_DECISION.md)
- [Android validation workflow](https://github.com/behradbhrmi/MobileLauncher/actions/workflows/android-validation.yml)
- [GitHub Actions](https://github.com/behradbhrmi/MobileLauncher/actions)

## Experience packs

- Metro Fluent (default)
- Fluent Mobile
- Modern Metro
- Classic Mobile
- XP Nostalgia

Experience packs change presentation while preserving user content and core behavior.

## Scope

Android is the first implementation target; Windows is a companion/experimental target. This project does not attempt to install, port, or boot Windows OS on Android devices. The launcher will use supported platform APIs and clearly communicate platform limitations.

## Latest device screenshot review (v0.3.1)

Four user-provided Android screenshots are recorded in [docs/test-results/v0.3.1](docs/test-results/v0.3.1). They show Home, Search, Apps and Customize. The review confirms the intended four-destination structure and a real Home tile canvas, while identifying follow-up UI work: App Library icon/label spacing and long-name handling; Customize bottom-content clearance above the dock; Home vertical-space and tile-density tuning; and consistent light/dark surface treatment. Search already demonstrates local audio-file matches, but the full provider/action matrix still requires validation.

These screenshots are visual evidence only. They do not prove every control, profile operation, search-result action, or permission flow works. See the [roadmap](docs/ROADMAP.md) and [validation matrix](docs/prototype/VALIDATION_MATRIX.md) for tracked follow-up work.
