import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";

const html = await readFile(new URL("../../docs/prototype/metro-fluent-home.html", import.meta.url), "utf8");
const scriptStart = html.indexOf("<script>") + "<script>".length;
const scriptEnd = html.indexOf("</script>", scriptStart);
const script = scriptStart >= "<script>".length && scriptEnd > scriptStart ? html.slice(scriptStart, scriptEnd) : null;

test("prototype has an inline script", () => assert.ok(script));
test("prototype JavaScript parses", () => assert.doesNotThrow(() => new Function(script)));
test("all three Home composition choices are present", () => {
  for (const mode of ["canvas", "list", "wide"]) assert.ok(html.includes('data-home-layout-choice="' + mode + '"'));
});
test("Home composition uses a separate preference key", () => assert.ok(script.includes("metro-fluent-home-layout-mode-v1")));
test("Home composition changes only a root presentation attribute", () => {
  assert.ok(script.includes('document.documentElement.dataset.homeLayout=value'));
  assert.ok(!script.includes("HOME_LAYOUT_STORAGE_KEY") || script.includes('localStorage.setItem(HOME_LAYOUT_STORAGE_KEY,value)'));
});
