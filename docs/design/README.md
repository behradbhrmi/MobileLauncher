# Mobile Launcher Design Documentation

This directory contains the product-independent design foundation for the Windows Mobile Launcher learning project.

## Approved direction

**Metro Fluent Mobile** combines Windows Phone's touch-first live-tile language and typographic hierarchy with Windows 11-inspired Fluent surfaces, materials, geometry, iconography, and motion.

The governing principle is: **Windows 11 is the visual inspiration; mobile is the design constraint.**

## Experience architecture

The launcher is one shell with interchangeable experience packs. Switching a pack must preserve user content, app organization, and core behavior.

- **Metro Fluent** — default; tile-first composition with Fluent materials.
- **Fluent Mobile** — quieter, card-oriented dashboard.
- **Modern Metro** — contemporary Windows Phone expression.
- **Classic Mobile** — Windows Mobile-inspired information panels.
- **XP Nostalgia** — XP-era color and icon character adapted for touch.

## Platform scope

- Android is the primary platform.
- Windows is a companion/experimental target.
- This is an internal learning project, not a commercial product.
- Installing, porting, or booting Windows OS on Android devices is out of scope.

## Approved shell defaults

- Home: Metro Fluent Canvas, combining live tiles and widgets.
- Appearance: dark Mica-inspired default, with a complete light theme.
- Navigation: four-destination floating dock — Home, Search, Apps, Customize.
- Gestures: preserve Android Back and system edge navigation.
- Core actions must remain discoverable through visible controls; gestures are shortcuts.

## Design documents

The design work is organized around these documents:

1. [Design direction](DESIGN_DIRECTION.md)
2. [Start screen](START_SCREEN.md)
3. [Fluent design system](FLUENT_DESIGN_SYSTEM.md)
4. [Screen state inventory](SCREEN_STATE_INVENTORY.md)
5. [Component inventory](COMPONENT_INVENTORY.md)
6. [Core wireframes](CORE_WIREFRAMES.md)
7. [Project roadmap](../ROADMAP.md)
8. [v0.5.0 screenshot-driven visual rebase](V0_5_0_VISUAL_REBASE.md)

Documents will be added and refined incrementally as the prototype is validated.

- [App Library and Search contract](APP_LIBRARY_SEARCH.md)
- [Navigation and accessibility interaction contract](ACCESSIBILITY_INTERACTION.md)
- [Experience Packs architecture contract](EXPERIENCE_PACKS.md)
- [Typed state and migration plan](../architecture/STATE_PERSISTENCE_AND_MIGRATIONS.md)
- [JSON state schema](../schemas/launcher-state.schema.json)
- [Typed reference interfaces](../architecture/launcher-model.ts)

## Screenshot review follow-up

The v0.3.1 device screenshots and their review findings are tracked in [the roadmap](../ROADMAP.md) and [validation matrix](../prototype/VALIDATION_MATRIX.md). Design contracts now include explicit requirements for App Library row geometry, Customize dock-safe scrolling, Home canvas density, theme-surface consistency, and actionable grouped Search results.
