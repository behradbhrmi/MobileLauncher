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
- Copy the exact original legacy string to a dedicated backup key with a timestamp and source-key marker.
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

The pure migration helper is available at `src/state/legacy-sidecar.mjs` with tests in `tests/state/legacy-sidecar.test.mjs`.

Implemented now:
- Requires the exact original stored string and validates the expected two-snapshot envelope.
- Requires a two-group inventory supplied by a future inert-DOM browser adapter.
- Produces an unchanged-source backup payload and a structured sidecar without writing storage.
- Preserves explicit IDs and optional original tile markup; generates deterministic IDs when absent.
- Rejects malformed JSON, unexpected group counts, malformed inventory and duplicate IDs.

Not implemented yet:
- DOM parsing/inventory of the actual HTML snapshots.
- Browser storage writes, backup read-back verification and interrupted-write recovery.
- Full JSON Schema validation of the sidecar envelope and renderer parity checks.

The sidecar's current 32-bit FNV-1a source fingerprint is only a deterministic change-detection token, not a cryptographic integrity guarantee. Replace it with Web Crypto SHA-256 before relying on it for durable backup integrity.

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
