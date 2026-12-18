import assert from "node:assert/strict";
import { chromium } from "playwright";

const browser = await chromium.launch({ headless: true });
const page = await browser.newPage({ viewport: { width: 412, height: 915 } });
const errors = [];
page.on("pageerror", error => errors.push(error.message));
try {
  await page.goto("http://127.0.0.1:4173/docs/prototype/browser-migration-smoke.html", { waitUntil: "networkidle" });
  const result = await page.evaluate(async () => {
    const [{ projectHomeViewModel }, { renderHomeElement }] = await Promise.all([
      import("../../src/render/tile-view-model.mjs"),
      import("../../src/render/dom-renderer.mjs")
    ]);
    const sidecar = {
      sidecarVersion: 1,
      groups: [{ id: "favorites", title: "Favorites", sortOrder: 0, tiles: [
        { id: "weather", kind: "weather", label: "Yazd", glyph: "☀", metric: "24°", detail: "Sunny", footer: "Weather", size: "wide", sortOrder: 0 },
        { id: "unsafe", kind: "generic", label: '<img src=x onerror="window.__xss=1">', detail: "Literal text", legacyMarkup: '<img src=x onerror="window.__xss=1">' , size: "standard", sortOrder: 1 }
      ] }]
    };
    const vm = projectHomeViewModel(sidecar);
    const host = document.createElement("main");
    host.append(renderHomeElement(document, vm));
    const tiles = [...host.querySelectorAll(".tile")];
    return {
      groupCount: host.querySelectorAll(".group").length,
      tileCount: tiles.length,
      labels: tiles.map(tile => tile.querySelector(".name")?.textContent),
      weatherClasses: [...tiles[0].classList],
      weatherMetric: tiles[0].querySelector(".metric")?.textContent,
      weatherDetail: tiles[0].querySelector(".detail")?.textContent,
      weatherFooter: tiles[0].querySelector(".tile-foot")?.textContent,
      fallbackFlag: tiles[1].dataset.legacyFallback,
      injectedImages: host.querySelectorAll("img").length,
      literalLabel: tiles[1].querySelector(".name")?.textContent
    };
  });
  assert.equal(result.groupCount, 1);
  assert.equal(result.tileCount, 2);
  assert.deepEqual(result.labels, ["Yazd", '<img src=x onerror="window.__xss=1">']);
  assert.ok(result.weatherClasses.includes("weather") && result.weatherClasses.includes("wide"));
  assert.equal(result.weatherMetric, "24°");
  assert.equal(result.weatherDetail, "Sunny");
  assert.equal(result.weatherFooter, "Weather");
  assert.equal(result.fallbackFlag, "true");
  assert.equal(result.injectedImages, 0, "Untrusted legacy markup must never become live DOM");
  assert.equal(result.literalLabel, '<img src=x onerror="window.__xss=1">');
  assert.deepEqual(errors, []);
  await page.screenshot({ path: "artifacts/structured-renderer-smoke.png", fullPage: true });
  console.log("Structured DOM renderer checks passed:", JSON.stringify(result));
} finally {
  await browser.close();
}
