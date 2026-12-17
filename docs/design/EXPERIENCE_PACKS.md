# Experience Packs — Architecture Contract

## Objective

Allow the launcher to change its visual language and presentation without changing application identity, user-created content, or core interaction behavior. The shell remains Metro Fluent Mobile by default; experience packs are interchangeable presentation profiles, not separate launcher implementations.

## Approved pack families

| Pack | Design character |
|---|---|
| Metro Fluent | Default: Windows Phone live-tile composition refined with Windows 11 Fluent surfaces and materials. |
| Fluent Mobile | Quieter, card-oriented dashboard with stronger Fluent surface language. |
| Modern Metro | More faithful Windows Phone expression, adapted to current devices and accessibility expectations. |
| Classic Mobile | Windows Mobile-inspired information panels and compact utility surfaces. |
| XP Nostalgia | XP-era color, gradient and icon character adapted to touch-first layouts. |

## Separation of concerns

- Shell: navigation, lifecycle, app discovery, permissions, input handling and accessibility behavior.
- User content: app shortcuts, tile assignments, groups, ordering, sizes, widgets and personal settings.
- Experience pack: design tokens, surface treatments, typography, icon presentation, tile/card rendering, transitions and optional layout composition.
- Platform adapter: Android / Windows APIs and device-specific capabilities.

An experience pack must not own the user's application catalog, tile identity, or persisted user content. Pack changes must not delete or silently rewrite those records.

## Stable content model

Use stable identifiers for apps, shortcuts, groups, widgets and tiles. Visual packs may map those identifiers to different renderers and layout rules, but must preserve identity and user configuration wherever the target pack supports the content type.

Pack migration should be explicit and reversible. If a pack cannot represent a feature, retain the underlying data and explain the temporary presentation fallback rather than deleting it.

## Customization dimensions

Future customization may allow users to mix layout family, visual pack, icon pack, accent color, typography, tile treatment and motion where combinations remain coherent. The default experience should remain curated; advanced combinations belong in Customize Studio.

## Interaction invariants

- Android Back and system edge navigation retain priority over launcher gestures.
- Every essential action has a visible touch-accessible control; no hover-only behavior.
- Reduced motion, contrast, text scaling and screen-reader behavior are shell-level requirements, not optional pack features.
- Experience packs may change presentation, never the meaning of core navigation or destructive actions.

## Implementation sequence

1. Define a versioned, platform-neutral content and layout contract.
2. Define pack metadata and design-token bundles.
3. Implement pack preview and reversible switching in the HTML prototype.
4. Test that groups, tiles, sizes and app assignments survive repeated pack changes.
5. Carry the contract into the native Android shell; evaluate Windows companion reuse separately.