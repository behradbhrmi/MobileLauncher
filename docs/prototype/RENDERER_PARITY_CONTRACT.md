# Structured Renderer Parity Contract

## Purpose

This contract defines what must remain visually and semantically equivalent before the prototype can stop rendering its legacy HTML tile snapshots. It is a gate, not permission to cut over. Unknown tile markup must remain recoverable in the preserved source backup.

## Current legacy tile inventory

The current Home prototype contains six representative tile treatments. The inventory adapter now extracts type, glyph, metric, detail and footer fields in addition to label, size, order and exact original markup:

| Legacy class/type | Visible name | Size | Data fields that must survive |
|---|---|---|---|
| `weather` | Yazd | Wide | Glyph, location/name, temperature metric, condition/detail, footer label, accent/surface treatment |
| `calendar` | Calendar | Standard | Glyph, day metric, month/event detail, accent |
| `music` | Now playing | Standard | Glyph, title, descriptive detail, footer label, accent |
| `photos` | Photos | Standard | Glyph, title, descriptive detail, accent |
| `notes` | Notes | Standard | Glyph, title, descriptive detail, accent |
| `compact` | Screen time | Wide | Glyph, title, descriptive detail, compact treatment |

The prototype also supports semantic size classes: Compact, Standard, Wide and Large. The tile class list can contain both a semantic type and presentation modifiers.

## Required structured representation

Before structured rendering, each tile record must preserve:

- Stable tile ID and content/provider identity where known.
- Group ID and explicit order.
- Semantic size, independent from content type.
- Tile kind/type identifier (for example `weather`, `calendar`, `music`, `photos`, `notes`, or a generic/unknown kind).
- Glyph/icon token, not just a hard-coded HTML glyph.
- Primary label, optional metric, detail text and optional footer text.
- Accent/surface variant token, not raw CSS copied as the permanent theme model.
- Original legacy markup for unsupported/unknown types until a lossless adapter exists.

Do not infer a real installed app, provider, or live data source from a sample tile label.

## Parity checks

A structured renderer is eligible for cutover only when the following pass for every known tile and each supported size:

1. **Identity:** IDs, group membership and order are identical before and after reload.
2. **Content:** label, glyph, metric, detail and footer text match.
3. **Geometry:** semantic size and responsive span/min-height behavior match at compact, standard and tall phone widths.
4. **Presentation:** type/accent treatment remains coherent in both dark and light themes and across all five experience packs.
5. **Interaction:** tile selection, edit mode, reorder, resize, undo/redo and navigation remain functional.
6. **Recovery:** unknown or malformed records keep the untouched legacy snapshot and do not silently become generic empty tiles.
7. **Persistence:** write/read-back, reload and repeat migration preserve the same state and IDs.

## Structured projection milestone

The first projection layer is implemented in `src/render/tile-view-model.mjs`. It converts version-1 sidecar groups into immutable renderer-neutral view data, preserves identity/order/content/size, maps known kinds to semantic accent tokens, and retains unsupported original markup with an explicit `legacy-fallback` render mode. Unit tests cover the six representative tiles, unknown-kind fallback, immutability, duplicate IDs and safe size defaults. This is not yet a DOM renderer and does not authorize cutover.

## Test fixture plan

Create a fixture from the six actual tile examples in `metro-fluent-home.html`, including every available field. For each fixture tile, assert:

- The inert inventory adapter captures its exact `outerHTML`.
- The sidecar retains the original markup.
- The typed adapter extracts every field listed above.
- The renderer's normalized output matches the fixture's expected semantic values.
- Unknown markup is retained and flagged as unsupported rather than discarded.

Use a browser-based test for actual `DOMParser` behavior; the current fake-parser unit tests are not evidence of browser integration.

## Cutover rule

No live renderer cutover until all known fixture cases pass, unsupported cases remain recoverable, and browser viewport/interaction validation is recorded. Keep the legacy key and verified backup through the cutover and recovery window.
