import test from "node:test";
import assert from "node:assert/strict";
import { renderTileElement } from "../../src/render/dom-renderer.mjs";

test("renderer module exports a DOM-only renderer without HTML parsing sinks", async () => {
  const { readFile } = await import("node:fs/promises");
  const source = await readFile(new URL("../../src/render/dom-renderer.mjs", import.meta.url), "utf8");
  assert.doesNotMatch(source, /\.innerHTML\s*=|insertAdjacentHTML|DOMParser/);
  assert.match(source, /textContent\s*=/);
});

test("tile renderer validates inputs before creating elements", () => {
  assert.throws(() => renderTileElement(null, {}), /document and valid tile/);
});
