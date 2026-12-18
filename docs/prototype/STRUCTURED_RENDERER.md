# Structured Home Renderer — First Projection Milestone

## Scope

The first renderer milestone converts a version-1 migration sidecar into immutable, renderer-neutral Home view data. It does not create DOM nodes, interpret HTML, change persistence, or switch the running prototype away from its legacy markup.

## Projection contract

`projectHomeViewModel(sidecar)`:

- Validates the sidecar version and minimum group/tile identity fields.
- Preserves group identity/title/order and tile identity/group/order.
- Preserves kind, label, glyph, metric, detail, footer and semantic size.
- Maps known tile kinds to stable accent tokens; it never stores CSS colors in content records.
- Marks known non-generic kinds for structured rendering.
- Marks unknown kinds with retained original markup as `legacy-fallback`; it never silently discards unsupported markup.
- Returns frozen view data and does not mutate the source sidecar.
- Uses safe defaults for missing/unknown size values.

## Deliberate boundaries

This module is a pure projection layer. A future DOM renderer must use DOM APIs and text nodes/textContent for user-provided strings; it must not inject labels, metrics, or unknown legacy markup through unsanitized `innerHTML`. Legacy fallback must remain isolated and gated until a sanitization/compatibility policy is specified.

The existing prototype remains the reference renderer. No storage cutover is authorized by this milestone.

## Verification

The Node test suite covers all six representative tile examples, field preservation, identity and group ordering, immutable output, duplicate-ID rejection, unknown-kind fallback retention, and safe size defaults. Browser parity must additionally compare the projection against the actual inert DOM inventory and exercise all themes, experience packs, and viewport sizes before cutover.


## Safe DOM renderer milestone

`src/render/dom-renderer.mjs` now creates detached Home group and tile elements using `createElement`, `classList`, `dataset`, attributes and `textContent`. It never assigns `innerHTML`, invokes an HTML parser, or inserts retained legacy markup. Unsupported tiles receive a safe generic representation with a fallback marker while their original markup remains only in the recoverable sidecar. A Chromium smoke test checks group/tile structure, semantic fields, and a hostile-looking label/markup string remains inert literal text. The renderer is not yet wired into the live prototype; parity and interaction work remains a gate before cutover.
