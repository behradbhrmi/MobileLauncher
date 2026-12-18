import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { validateLauncherState, assertValidLauncherState } from "../../src/state/validate-launcher-state.mjs";

const valid = JSON.parse(await readFile(new URL("../fixtures/launcher-state.v1.valid.json", import.meta.url), "utf8"));
test("accepts a valid version-1 state", () => assert.equal(validateLauncherState(valid).length, 0));
test("returns the original state from assert helper", () => assert.equal(assertValidLauncherState(valid), valid));
test("rejects unsupported schema versions", () => {
  const state = structuredClone(valid); state.schemaVersion = 2;
  assert.ok(validateLauncherState(state).some(x => x.path === "$.schemaVersion"));
});
test("rejects duplicate IDs across entity collections", () => {
  const state = structuredClone(valid); state.content.groups[0].id = "app-weather";
  assert.ok(validateLauncherState(state).some(x => x.path === "$.content"));
});
test("rejects tiles that reference missing groups", () => {
  const state = structuredClone(valid); state.content.tiles[0].groupId = "missing";
  assert.ok(validateLauncherState(state).some(x => x.path.endsWith(".groupId")));
});
test("rejects tiles that reference missing content", () => {
  const state = structuredClone(valid); state.content.tiles[0].contentRef.refId = "missing";
  assert.ok(validateLauncherState(state).some(x => x.path.endsWith(".contentRef.refId")));
});
test("rejects unknown tile sizes", () => {
  const state = structuredClone(valid); state.content.tiles[0].size = "huge";
  assert.ok(validateLauncherState(state).some(x => x.path.endsWith(".size")));
});
test("rejects negative layout revisions", () => {
  const state = structuredClone(valid); state.layout.revision = -1;
  assert.ok(validateLauncherState(state).some(x => x.path.endsWith(".revision")));
});
test("allows unresolved platform provider keys to remain null", () => {
  const state = structuredClone(valid); state.content.appReferences[0].providerKey = null;
  assert.equal(validateLauncherState(state).length, 0);
});
test("does not mutate the caller's document", () => {
  const state = structuredClone(valid); const before = JSON.stringify(state);
  validateLauncherState(state);
  assert.equal(JSON.stringify(state), before);
});
