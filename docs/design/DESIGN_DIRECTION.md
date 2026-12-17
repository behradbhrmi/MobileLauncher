# Design Direction

## Product intent

Windows Mobile Launcher is an internal learning and experimentation project exploring a modern, touch-first launcher inspired by the strongest interaction ideas from Windows Phone, Windows 10 Mobile, Windows 11, and contemporary Android.

It is one adaptable shell with multiple interchangeable experience packs, not several separate launcher implementations.

## Chosen direction: Metro Fluent Mobile

Blend:
- Windows Phone: live tiles, typography-led hierarchy, glanceable information, direct manipulation, and strong personality.
- Windows 11: Fluent materials, Mica-inspired tonal backgrounds, selective Acrylic-inspired overlays, rounded geometry, modern iconography, subtle depth, and contextual command surfaces.
- Modern mobile UX: thumb reach, adaptive portrait layouts, accessible touch targets, progressive disclosure, and coexistence with Android system navigation.

**Principle: Windows 11 is the visual inspiration; mobile is the design constraint.**

## Platforms and boundaries

- Android is the primary platform and first implementation target.
- Windows is a companion/experimental target.
- The project is for internal learning, not a commercial product.
- Windows OS installation, porting, or booting on Android hardware is explicitly out of scope.

## Shell architecture

Keep user data and core behavior independent from visual experience packs. A pack may change presentation, layout grammar, icon treatment, materials, and motion; it must not erase or silently reorganize user content.

### Experience packs

1. **Metro Fluent (default):** tile-first Metro composition with Fluent materials.
2. **Fluent Mobile:** quieter, card-oriented dashboard with stronger Windows 11 surface language.
3. **Modern Metro:** more faithful Windows Phone expression updated for current screens.
4. **Classic Mobile:** Windows Mobile-inspired information panels.
5. **XP Nostalgia:** XP-era color, gradients, and icon character adapted for touch.

Longer term, allow controlled mixing of layout family, visual pack, icon pack, accent, typography, tile treatment, and motion where combinations remain coherent.

## Approved defaults

- Home: Metro Fluent Canvas, combining live tiles and widgets.
- Appearance: dark Mica-inspired default and a complete light theme.
- Navigation: four-destination floating dock — Home, Search, Apps, Customize — shown contextually.
- Gestures: preserve Android Back and system edge navigation.
- Android first; Windows companion second.

## Design principles

1. Touch first: primary targets are comfortably reachable and at least 48dp.
2. Glanceable: important information is visible without opening every tile.
3. Personal: users control groups, tile sizes, order, and appearance.
4. Predictable: visible controls accompany gestures.
5. Resilient: offline, stale, loading, error, and privacy states are designed explicitly.
6. Accessible: typography scales; contrast and assistive navigation are first-class.
7. Performant: materials and motion degrade gracefully on constrained hardware.
8. Reversible: editing supports preview, undo, and cancellation.

## Non-goals

- Replacing Android's system notification shade, lock screen, or task switcher APIs.
- Promising controls that Android does not expose to third-party launchers.
- Desktop-style taskbar behavior on a phone.
- Prematurely selecting implementation architecture before validating the interaction prototype.

## Design validation

Validate compact, standard, and tall phone frames; portrait first. Landscape and tablet adaptation follow phone validation. Check thumb reach, font scaling, TalkBack semantics, reduced motion, and opaque fallbacks for every translucent surface.
