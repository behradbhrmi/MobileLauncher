# Content and Layout Model Contract

## Purpose

Define the platform-neutral contract between user-owned launcher content and the presentation layer. The browser prototype remains a demonstration; this document is the target architecture contract for a future Android implementation and Windows companion.

## Non-negotiable separation

The launcher has four distinct concerns:

1. **Content** — apps, shortcuts, groups, tiles, widgets and user labels.
2. **Layout** — ordering, group membership, tile size and placement.
3. **Presentation** — experience pack, theme, density, typography, icon treatment and materials.
4. **Platform adapters** — installed-app discovery, launch intents, shortcuts, widget hosting and permitted system integrations.

Changing presentation must never rewrite content or layout. Changing platform adapters must not change stable content identity. Experience packs are not data migrations.

## Canonical entities

All IDs are opaque, stable strings. Generate them once when an entity is created; never derive them from display names, array positions, package labels or localized text.

| Entity | Required identity | Core fields |
|---|---|---|
| App reference | `appRefId` | platform-neutral app identity, provider key, optional display override |
| Shortcut | `shortcutId` | target reference, label, icon reference, creation metadata |
| Group | `groupId` | title, sort order, visibility |
| Tile | `tileId` | content reference, group ID, semantic size, sort order |
| Widget | `widgetId` | provider reference, configuration reference, host metadata |
| Experience pack | `packId` | presentation package identifier and supported schema range |

### App reference

An app reference describes an app without assuming that a platform package name is globally portable.

- `id`: stable launcher-owned ID.
- `provider`: adapter namespace, such as `android` or `windows`.
- `providerKey`: opaque platform-specific identity, nullable until resolved.
- `displayNameOverride`: optional user-owned label.
- `iconRef`: optional reference managed by the platform adapter.

### Group

- `id`, `title`, `sortOrder`, `isVisible`.
- Group identity survives rename, reorder and experience-pack changes.
- Deleting a group requires an explicit policy for its tiles; never silently discard them.

### Tile

- `id`, `groupId`, `contentRef`, `size`, `sortOrder`.
- Semantic sizes: `compact`, `standard`, `wide`, `large`.
- Tile content is a typed reference, not embedded arbitrary HTML.
- Missing providers render a recoverable unavailable state while preserving the tile and its configuration.

### Widget

- `id`, `providerRef`, `configurationRef`, `size`, `sortOrder`.
- Widget configuration is provider-owned, versioned data.
- The core shell stores references and lifecycle metadata; it does not interpret provider-private configuration.

## Presentation preferences

Presentation preferences are independent keys, not fields embedded into content entities:

- `experiencePackId`
- `themeMode` (`system`, `light`, `dark`)
- `homeDensity` (`spacious`, `balanced`, `compact`)
- `accentId`, `iconPackId`, `motionPreference`

The prototype's separate local-storage keys for Home layout, experience pack, theme and density are a stepping stone, not the final persistence schema.

## Persistence envelope and versioning

Future persisted documents should use an explicit envelope:

```json
{
  "schemaVersion": 1,
  "content": {
    "groups": [],
    "tiles": [],
    "shortcuts": [],
    "widgets": []
  },
  "layout": {
    "profile": "phone",
    "revision": 0
  },
  "presentation": {
    "experiencePackId": "metro-fluent",
    "themeMode": "system",
    "homeDensity": "balanced"
  }
}
```

- Increment `schemaVersion` only when the persisted contract changes incompatibly.
- Migrations must be deterministic, ordered and testable.
- Preserve unknown optional fields where feasible so newer clients do not erase data written by another client.
- Write migrations atomically: either the new document is fully committed or the old document remains usable.
- Keep a recoverable backup before destructive migrations.
- Do not use the browser prototype's `innerHTML` snapshots as the production data format.

## Experience-pack compatibility

An experience pack may define:

- layout templates and responsive breakpoints;
- tile/card rendering styles;
- typography, icon and material tokens;
- motion and transition profiles.

An experience pack must not:

- create, delete, rename or reorder user groups or tiles;
- change app/shortcut targets;
- rewrite widget configuration;
- own user content or persistence;
- assume every platform supports the same material or motion capability.

Unsupported pack features must fall back to a legible platform-neutral treatment.

## Platform adapter boundary

The core model must not directly depend on Android package APIs, Windows app identity APIs, launcher intents, notification listeners or widget host classes.

Adapters expose normalized capabilities and stable references. A missing capability is represented explicitly; it must not be simulated with misleading controls.

## Deletion, backup and recovery

- Deleting a tile does not delete its underlying app or shortcut target.
- Removing an app from the device marks matching references unresolved; it does not erase unrelated user content.
- Group deletion requires explicit move-to-default, move-to-another-group or delete-tiles confirmation.
- Import/export must include schema version and validate IDs, references and size enums.
- Corrupt or unsupported data must produce a recoverable error, not a silent reset.

## Prototype mapping

| Current prototype | Contract direction |
|---|---|
| DOM tile nodes and generated `data-tile-id` | Stable persisted `tileId` |
| Favorites / Daily containers | Group entities with stable IDs |
| HTML snapshots in local storage | Versioned structured persistence document |
| Experience pack local-storage key | Presentation preference |
| Theme local-storage key | Presentation preference |
| Home density local-storage key | Presentation preference |
| Static demo app catalog | Platform adapter-backed app references |

## Acceptance criteria

- Switching any experience pack leaves every content ID, group ID, group membership, order and size unchanged.
- Switching Home density leaves all content and layout records unchanged.
- Theme and presentation preferences can be changed without rewriting content.
- A missing app/widget provider does not delete its tile.
- Exported documents declare a schema version and can be migrated deterministically.
- Android and Windows adapters can resolve the same launcher-owned references without leaking platform types into the core model.
