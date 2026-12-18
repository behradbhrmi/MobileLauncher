# Typed State, Persistence and Migration Plan

## Status

Architecture contract for implementation. The browser prototype still stores HTML snapshots in local storage; it has **not** been migrated to this schema yet.

- JSON Schema: [launcher-state.schema.json](../schemas/launcher-state.schema.json)
- TypeScript reference contracts: [launcher-model.ts](launcher-model.ts)
- Existing separation rules: [CONTENT_LAYOUT_MODEL.md](../design/CONTENT_LAYOUT_MODEL.md)

## Persistence boundaries

Persist user content (groups, tiles, shortcuts and widget references/configuration), layout (profile and monotonically increasing revision), and presentation (experience pack, theme, density, accent, icon pack and motion preference) as logically independent concerns.

A presentation-only change must not rewrite user-content records. A layout operation may update layout revision but must retain stable entity IDs.

## Migration pipeline

1. Read raw document without mutating it.
2. Parse schemaVersion; reject missing, malformed or unsupported future versions into a recoverable read-only state.
3. Validate against the schema for that version.
4. Create a durable backup of the original bytes.
5. Apply one deterministic migration at a time (v1 -> v2, etc.).
6. Validate the migrated document against the destination schema.
7. Atomically replace the active document; retain the backup until a later successful launch.
8. On any failure, keep the old document and expose restore/export actions.

Never silently reset a corrupt or future-version document. Never treat a theme or experience-pack switch as a schema migration.

## Referential integrity

- IDs are stable opaque strings, unique within their entity collection.
- Every tile groupId must resolve to a group.
- Every tile contentRef must resolve to the appropriate typed record.
- Missing installed apps/providers are unresolved references, not deletion instructions.
- Deleting a group requires an explicit tile disposition.
- Deleting a tile never deletes the referenced app or shortcut target.
- Sort order is explicit and independent of array position.

## Conflict and recovery

- Repository writes accept an expected revision to detect stale edits.
- A conflict is surfaced; never overwrite newer state silently.
- Backup restore is explicit and reports its timestamp/source.
- Export includes schema version and is validated before import.
- Unknown future schema versions are preserved untouched; the current client must not write over them.

## Test vectors

| Case | Expected result |
|---|---|
| Valid empty state | Accept |
| Valid state with groups and tiles | Accept |
| Duplicate IDs | Reject |
| Tile references missing group | Reject |
| Unknown tile size | Reject |
| Missing provider/app | Preserve as unresolved runtime reference |
| Invalid JSON / truncated file | Keep original, expose recovery |
| Future schema version | Open read-only / offer export; never overwrite |
| Migration throws | Restore prior document |
| Concurrent save with stale revision | Conflict; retain newer state |
| Pack/theme/density change | Content and layout records unchanged |

## Implementation sequence

1. Add schema validation and fixture tests in a shared core module.
2. Implement repository abstraction with atomic write + backup.
3. Implement ordered migration registry and failure recovery.
4. Replace prototype HTML snapshots with a structured, versioned demo serializer.
5. Implement Android adapter and launcher integration only after repository tests pass.
