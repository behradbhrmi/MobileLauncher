import test from "node:test";
import assert from "node:assert/strict";
import { projectHomeViewModel } from "../../src/render/tile-view-model.mjs";

const sidecar = {
  sidecarVersion: 1,
  groups: [
    { id: "favorites", title: "Favorites", sortOrder: 0, tiles: [
      { id: "weather", kind: "weather", label: "Yazd", glyph: "☀", metric: "24°", detail: "Sunny", footer: "Weather", size: "wide", sortOrder: 0 },
      { id: "calendar", kind: "calendar", label: "Calendar", glyph: "▦", metric: "18", detail: "December", size: "standard", sortOrder: 1 },
      { id: "music", kind: "music", label: "Now playing", glyph: "♫", detail: "Your music", footer: "Music", size: "standard", sortOrder: 2 }
    ]},
    { id: "daily", title: "Daily", sortOrder: 1, tiles: [
      { id: "photos", kind: "photos", label: "Photos", glyph: "▧", detail: "Memories", size: "standard", sortOrder: 0 },
      { id: "notes", kind: "notes", label: "Notes", glyph: "✎", detail: "Capture an idea", size: "standard", sortOrder: 1 },
      { id: "screen-time", kind: "generic", label: "Screen time", glyph: "◷", detail: "More room", size: "wide", sortOrder: 2 }
    ]}
  ]
};

test("projects all six known legacy tile examples without losing semantic fields", () => {
  const view = projectHomeViewModel(sidecar);
  assert.equal(view.tileCount, 6);
  assert.deepEqual(view.groups.map(group => group.title), ["Favorites", "Daily"]);
  const tiles = view.groups.flatMap(group => group.tiles);
  assert.deepEqual(tiles.map(tile => tile.label), ["Yazd", "Calendar", "Now playing", "Photos", "Notes", "Screen time"]);
  assert.deepEqual(tiles.map(tile => tile.size), ["wide", "standard", "standard", "standard", "standard", "wide"]);
  assert.equal(tiles[0].glyph, "☀");
  assert.equal(tiles[0].metric, "24°");
  assert.equal(tiles[0].detail, "Sunny");
  assert.equal(tiles[0].footer, "Weather");
  assert.equal(tiles[0].accentToken, "sky");
  assert.equal(tiles[0].renderMode, "structured");
});

test("unknown kinds preserve original markup and are explicitly marked for fallback", () => {
  const unknown = structuredClone(sidecar);
  unknown.groups[0].tiles[0].kind = "third-party-weather";
  unknown.groups[0].tiles[0].legacyMarkup = '<button class="tile">Legacy</button>';
  const tile = projectHomeViewModel(unknown).groups[0].tiles[0];
  assert.equal(tile.kind, "generic");
  assert.equal(tile.renderMode, "legacy-fallback");
  assert.equal(tile.legacyMarkup, '<button class="tile">Legacy</button>');
});

test("projection does not mutate sidecar and returns frozen view data", () => {
  const input = structuredClone(sidecar);
  const before = structuredClone(input);
  const view = projectHomeViewModel(input);
  assert.deepEqual(input, before);
  assert.ok(Object.isFrozen(view) && Object.isFrozen(view.groups[0].tiles[0]));
});

test("rejects malformed sidecars and duplicate IDs", () => {
  assert.throws(() => projectHomeViewModel({ sidecarVersion: 2, groups: [] }), /version-1/);
  const duplicate = structuredClone(sidecar);
  duplicate.groups[1].tiles[0].id = "weather";
  assert.throws(() => projectHomeViewModel(duplicate), /Duplicate Home entity ID/);
});

test("unknown presentation sizes safely fall back to standard", () => {
  const input = structuredClone(sidecar);
  input.groups[0].tiles[0].size = "giant";
  assert.equal(projectHomeViewModel(input).groups[0].tiles[0].size, "standard");
});
