import test from "node:test";
import assert from "node:assert/strict";
import { buildLegacySidecar } from "../../src/state/legacy-sidecar.mjs";

const legacyValue = JSON.stringify(["<div>Favorites</div>", "<div>Daily</div>"]);
const inventory = [
  { title: "Favorites", tiles: [{ label: "Weather", size: "wide" }] },
  { title: "Daily", tiles: [{ label: "Calendar", size: "standard" }] }
];

test("creates a backup byte-for-byte and a structured sidecar", async () => {
  const result = await buildLegacySidecar({ legacyValue, inventory });
  assert.equal(result.backup.legacyValue, legacyValue);
  assert.equal(result.backup.sourceKey, "metro-fluent-home-layout-v2");
  assert.match(result.sidecar.sourceChecksum, /^[a-f0-9]{64}$/);
  assert.equal(result.sidecar.groups[0].tiles[0].label, "Weather");
  assert.equal(result.sidecar.groups[1].tiles[0].label, "Calendar");
  assert.equal(result.sidecar.groups[0].tiles[0].kind, "generic");
});

test("generates deterministic IDs across repeated migrations", async () => {
  const first = await buildLegacySidecar({ legacyValue, inventory });
  const second = await buildLegacySidecar({ legacyValue, inventory });
  assert.deepEqual(first.sidecar, second.sidecar);
});

test("preserves explicit IDs and legacy markup for recovery", async () => {
  const source = [{ title: "Favorites", id: "group-a", tiles: [{ id: "tile-a", label: "Weather", legacyMarkup: "<b>Weather</b>" }] },
    { title: "Daily", id: "group-b", tiles: [] }];
  const result = await buildLegacySidecar({ legacyValue, inventory: source });
  assert.equal(result.sidecar.groups[0].tiles[0].id, "tile-a");
  assert.equal(result.sidecar.groups[0].tiles[0].legacyMarkup, "<b>Weather</b>");
});

test("rejects malformed JSON without producing a backup", async () => {
  await assert.rejects(() => buildLegacySidecar({ legacyValue: "{", inventory }), /valid JSON/);
});

test("rejects unexpected legacy group count", async () => {
  await assert.rejects(() => buildLegacySidecar({ legacyValue: JSON.stringify(["only one"]), inventory }), /exactly two/);
});

test("rejects duplicate IDs rather than silently merging tiles", async () => {
  const duplicate = [
    { id: "same", title: "Favorites", tiles: [{ id: "same", label: "Weather" }] },
    { id: "group-b", title: "Daily", tiles: [] }
  ];
  await assert.rejects(() => buildLegacySidecar({ legacyValue, inventory: duplicate }), /Duplicate/);
});

test("does not mutate the supplied inventory", async () => {
  const source = structuredClone(inventory);
  await buildLegacySidecar({ legacyValue, inventory: source });
  assert.deepEqual(source, inventory);
});


test("uses the standard SHA-256 digest for the exact source string", async () => {
  const exactSource = JSON.stringify(["abc", "def"]);
  const result = await buildLegacySidecar({ legacyValue: exactSource, inventory });
  assert.equal(result.sidecar.sourceChecksum, "994970bcad8e14dc8e88c32a3898b3f058d80f70ae949f8fcf3bc982bfae13ec");
});

test("fails closed when Web Crypto is unavailable", async () => {
  await assert.rejects(
    buildLegacySidecar({ legacyValue, inventory, cryptoProvider: null }),
    /Web Crypto SHA-256 is required/
  );
});


test("preserves semantic tile fields independently of the original markup", async () => {
  const semanticInventory = [
    { title: "Favorites", tiles: [{ kind: "weather", label: "Yazd", glyph: "☀", metric: "24°", detail: "Sunny", footer: "Weather", size: "wide", legacyMarkup: "<button>...</button>" }] },
    { title: "Daily", tiles: [] }
  ];
  const result = await buildLegacySidecar({ legacyValue, inventory: semanticInventory });
  const tile = result.sidecar.groups[0].tiles[0];
  assert.equal(tile.kind, "weather");
  assert.equal(tile.glyph, "☀");
  assert.equal(tile.metric, "24°");
  assert.equal(tile.detail, "Sunny");
  assert.equal(tile.footer, "Weather");
  assert.equal(tile.legacyMarkup, "<button>...</button>");
});
