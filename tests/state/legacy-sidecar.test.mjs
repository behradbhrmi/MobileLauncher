import test from "node:test";
import assert from "node:assert/strict";
import { buildLegacySidecar } from "../../src/state/legacy-sidecar.mjs";

const legacyValue = JSON.stringify(["<div>Favorites</div>", "<div>Daily</div>"]);
const inventory = [
  { title: "Favorites", tiles: [{ label: "Weather", size: "wide" }] },
  { title: "Daily", tiles: [{ label: "Calendar", size: "standard" }] }
];

test("creates a backup byte-for-byte and a structured sidecar", () => {
  const result = buildLegacySidecar({ legacyValue, inventory });
  assert.equal(result.backup.legacyValue, legacyValue);
  assert.equal(result.backup.sourceKey, "metro-fluent-home-layout-v2");
  assert.equal(result.sidecar.groups[0].tiles[0].label, "Weather");
  assert.equal(result.sidecar.groups[1].tiles[0].label, "Calendar");
});

test("generates deterministic IDs across repeated migrations", () => {
  const first = buildLegacySidecar({ legacyValue, inventory });
  const second = buildLegacySidecar({ legacyValue, inventory });
  assert.deepEqual(first.sidecar, second.sidecar);
});

test("preserves explicit IDs and legacy markup for recovery", () => {
  const source = [{ title: "Favorites", id: "group-a", tiles: [{ id: "tile-a", label: "Weather", legacyMarkup: "<b>Weather</b>" }] },
    { title: "Daily", id: "group-b", tiles: [] }];
  const result = buildLegacySidecar({ legacyValue, inventory: source });
  assert.equal(result.sidecar.groups[0].tiles[0].id, "tile-a");
  assert.equal(result.sidecar.groups[0].tiles[0].legacyMarkup, "<b>Weather</b>");
});

test("rejects malformed JSON without producing a backup", () => {
  assert.throws(() => buildLegacySidecar({ legacyValue: "{", inventory }), /valid JSON/);
});

test("rejects unexpected legacy group count", () => {
  assert.throws(() => buildLegacySidecar({ legacyValue: JSON.stringify(["only one"]), inventory }), /exactly two/);
});

test("rejects duplicate IDs rather than silently merging tiles", () => {
  const duplicate = [
    { id: "same", title: "Favorites", tiles: [{ id: "same", label: "Weather" }] },
    { id: "group-b", title: "Daily", tiles: [] }
  ];
  assert.throws(() => buildLegacySidecar({ legacyValue, inventory: duplicate }), /Duplicate/);
});

test("does not mutate the supplied inventory", () => {
  const source = structuredClone(inventory);
  buildLegacySidecar({ legacyValue, inventory: source });
  assert.deepEqual(source, inventory);
});
