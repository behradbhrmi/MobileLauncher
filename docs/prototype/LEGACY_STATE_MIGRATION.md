# Legacy Prototype Layout Migration — Execution Plan

## Current storage format

The prototype currently stores a two-element array of HTML strings under `metro-fluent-home-layout-v2`. Each string is the inner HTML of one group. This format is useful for a visual demo but is not a safe long-term content model.

The new version-1 state contract lives in:
- [JSON Schema](../schemas/launcher-state.schema.json)
- [Typed model](../architecture/launcher-model.ts)
- [Validation rules](../../src/state/validate-launcher-state.mjs)

## Non-destructive migration strategy

Do not replace the legacy key in one step. Use a staged, recoverable migration:

### Stage 0 — Observe and inventory
- Read the legacy value without modifying or deleting it.
- Validate that it is JSON containing exactly the expected group snapshots.
- Parse each snapshot in an inert DOM context; never execute imported markup or scripts.
- Inventory each tile's stable ID, group, order, semantic size, visible label and known demo identity.
- If parsing is incomplete or ambiguous, retain legacy mode and report a recoverable migration warning.

### Stage 1 — Backup and sidecar
- Copy the exact original legacy string to a dedicated backup key with a source-key marker.
- Create a structured sidecar document containing schema version, group/tile IDs, group membership, order, size and the legacy snapshot checksum.
- Do not change the renderer or remove the original storage key.
- Validate the sidecar before writing it.
- Write the sidecar only after the backup is confirmed to exist.

### Stage 2 — Renderer parity
- Build structured rendering for the prototype's supported tile types.
- Compare the rendered result against the preserved legacy snapshot for labels, icon/glyph, metrics, detail text, tile size, ordering and group membership.
- Keep the legacy snapshot as the fallback source until parity checks pass.
- Do not migrate unknown tile types into a lossy generic tile.

### Stage 3 — Cutover
- Write the structured state to the new key and read it back.
- Verify IDs, ordering, sizes, labels and group membership.
- Switch the renderer to structured state only after verification succeeds.
- Keep the legacy key and backup for at least one successful reload cycle.
- If read-back or rendering fails, fall back to the untouched legacy key.

### Stage 4 — Retirement
- Only after repeated successful loads and explicit export/recovery availability may the old key be retired.
- Never delete the only known-good copy during migration.

## Implementation status

The migration is split into three small modules: `src/state/legacy-sidecar.mjs`, `src/state/legacy-dom-inventory.mjs`, and `src/state/legacy-storage-migration.mjs`. Tests live in `tests/state/`.

Implemented now:
- Parses the exact two-snapshot envelope and inventories `.tile` nodes from stored group innerHTML using an injected inert `DOMParser`.
- Extracts visible labels, IDs, type, glyph, metric, detail, footer, size and original tile markup; assigns Favorites/Daily group identities by snapshot order.
- Builds a deterministic structured sidecar, computes a SHA-256 source checksum with Web Crypto, and preserves the exact original string in a separate backup.
- Writes and reads back the backup before writing the sidecar; never deletes or overwrites the original key.
- Refuses to overwrite a different existing backup or sidecar and is idempotent when the expected sidecar already exists.
- Covers malformed envelopes, missing labels, idempotency, backup mismatch, backup read-back failure, backup write failure and sidecar write/read-back failures.
- Handles unavailable default browser storage with a clear error.
- Preserves a mismatched sidecar value for explicit recovery rather than deleting it, since another tab may have written it; the original and verified backup remain intact.

Not implemented yet:
- Execute the real-browser smoke harness at `browser-migration-smoke.html` in supported browsers (the harness is committed; it has not yet been run).
- Full JSON Schema validation of the sidecar envelope and renderer parity checks.
- Renderer cutover, export/recovery UI, and end-user migration warning surfaces.

The sidecar source checksum now uses Web Crypto SHA-256 over the exact stored string. Deterministic generated tile IDs continue to use a separate FNV-1a token only as an identity suffix; it is not used as an integrity checksum.

## Migration invariants

1. Migration never deletes or overwrites the original legacy key.
2. Migration is idempotent: rerunning it produces the same structured IDs and ordering.
3. Tile IDs are deterministic when a legacy tile already has a data-tile-id; generated IDs use a stable namespace and content fingerprint, not random values on each load.
4. Unknown or ambiguous markup remains recoverable in the legacy backup.
5. The migration does not infer a real installed app from a sample label.
6. Experience pack, theme, density and Home composition preferences remain independent from content migration.
7. A failed migration leaves the old prototype fully usable.

## Required tests before cutover

- No legacy key: first-run default state remains unchanged.
- Valid legacy snapshots: backup is byte-for-byte identical to source.
- Malformed JSON: no writes or deletion; show recovery warning.
- Unexpected group count: no destructive migration.
- Duplicate or missing tile IDs: deterministic collision-safe IDs.
- Unknown tile markup: retain backup and report unsupported item.
- Interrupted sidecar write: old layout still loads.
- Sidecar schema failure: old layout still loads.
- Reload after successful sidecar write: same IDs and order.
- Renderer parity mismatch: do not cut over.

## Decision

The first implementation should be **backup + validated sidecar**, not an immediate replacement of the HTML snapshot renderer. The current schema does not yet describe every visual field used by the demo weather/calendar/media tiles, so a direct conversion would risk losing visible content. Extend the typed tile/widget content contract before renderer cutover.
