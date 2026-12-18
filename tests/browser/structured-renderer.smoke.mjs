import assert from "node:assert/strict";
import { chromium } from "playwright";

const browser = await chromium.launch({ headless: true });
const page = await browser.newPage({ viewport: { width: 393, height: 852 } });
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
      groups: [
        { id: "favorites", title: "Favorites", sortOrder: 0, tiles: [
          { id: "weather", kind: "weather", label: "Yazd", glyph: "☀", metric: "24°", detail: "Sunny", footer: "Weather", size: "wide", sortOrder: 0 },
          { id: "calendar", kind: "calendar", label: "Calendar", glyph: "▦", metric: "2 events", detail: "Next: Meeting", footer: "Today", size: "standard", sortOrder: 1 },
          { id: "music", kind: "music", label: "Now playing", glyph: "♫", metric: "Track title", detail: "Artist", footer: "Music", size: "large", sortOrder: 2 },
          { id: "photos", kind: "photos", label: "Memories", glyph: "▧", detail: "Recently added", footer: "Photos", size: "compact", sortOrder: 3 }
        ] },
        { id: "daily", title: "Daily", sortOrder: 1, tiles: [
          { id: "notes", kind: "notes", label: "Quick note", glyph: "✎", metric: "Remember this", detail: "Draft", footer: "Notes", size: "standard", sortOrder: 0 },
          { id: "unsafe", kind: "unrecognized-widget", label: '<img src=x onerror="window.__xss=1">', detail: "Legacy fallback", legacyMarkup: '<img src=x onerror="window.__xss=1">', size: "wide", sortOrder: 1 }
        ] }
      ]
    };
    const vm = projectHomeViewModel(sidecar);
    const host = document.createElement("main");
    host.id = "renderer-host";
    host.append(renderHomeElement(document, vm));
    document.body.append(host);
    const style = document.createElement("style");
    style.textContent = `
      body { margin: 0; padding: 16px; font: 16px system-ui; }
      #renderer-host { max-width: 720px; margin: auto; }
      .group { margin-block: 0 24px; }
      .group-head h2 { margin: 0 0 12px; }
      .tiles { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 12px; }
      .tile { min-width: 0; min-height: 104px; padding: 14px; text-align: left; border: 1px solid #8888; border-radius: 18px; }
      .tile.wide, .tile.large { grid-column: span 2; }
      .glyph, .name, .metric, .detail, .tile-foot { display: block; overflow-wrap: anywhere; }
      .glyph { margin-bottom: 8px; }
      @media (max-width: 380px) { body { padding: 10px; } .tiles { gap: 8px; } .tile { padding: 10px; } }
    `;
    document.head.append(style);
    const tiles = [...host.querySelectorAll(".tile")];
    return {
      groupIds: [...host.querySelectorAll(".group")].map(group => group.dataset.groupId),
      groupTitles: [...host.querySelectorAll(".group h2")].map(node => node.textContent),
      tileIds: tiles.map(tile => tile.dataset.tileId),
      tileClasses: Object.fromEntries(tiles.map(tile => [tile.dataset.tileId, [...tile.classList]])),
      labels: tiles.map(tile => tile.querySelector(".name")?.textContent),
      weatherMetric: tiles[0].querySelector(".metric")?.textContent,
      weatherDetail: tiles[0].querySelector(".detail")?.textContent,
      weatherFooter: tiles[0].querySelector(".tile-foot")?.textContent,
      sizes: Object.fromEntries(tiles.map(tile => [tile.dataset.tileId, tile.dataset.size])),
      ariaLabels: tiles.map(tile => tile.getAttribute("aria-label")),
      roleDescriptions: tiles.map(tile => tile.getAttribute("aria-roledescription")),
      hiddenGlyph: tiles[0].querySelector(".glyph")?.getAttribute("aria-hidden"),
      fallbackFlag: tiles[5].dataset.legacyFallback,
      injectedImages: host.querySelectorAll("img").length,
      literalLabel: tiles[5].querySelector(".name")?.textContent,
      tileCount: vm.tileCount,
      fallbackCount: vm.fallbackCount
    };
  });

  assert.deepEqual(result.groupIds, ["favorites", "daily"]);
  assert.deepEqual(result.groupTitles, ["Favorites", "Daily"]);
  assert.deepEqual(result.tileIds, ["weather", "calendar", "music", "photos", "notes", "unsafe"]);
  assert.deepEqual(result.labels, ["Yazd", "Calendar", "Now playing", "Memories", "Quick note", '<img src=x onerror="window.__xss=1">']);
  assert.deepEqual(result.sizes, { weather: "wide", calendar: "standard", music: "large", photos: "compact", notes: "standard", unsafe: "wide" });
  for (const [id, kind] of Object.entries({ weather: "weather", calendar: "calendar", music: "music", photos: "photos", notes: "notes", unsafe: "generic" })) {
    assert.ok(result.tileClasses[id].includes(kind), `${id} should render as ${kind}`);
  }
  assert.equal(result.weatherMetric, "24°");
  assert.equal(result.weatherDetail, "Sunny");
  assert.equal(result.weatherFooter, "Weather");
  assert.ok(result.ariaLabels.every(label => typeof label === "string" && label.length > 0));
  assert.ok(result.roleDescriptions.every(description => description === "Home tile"));
  assert.equal(result.hiddenGlyph, "true");
  assert.equal(result.fallbackFlag, "true");
  assert.equal(result.injectedImages, 0, "Untrusted legacy markup must never become live DOM");
  assert.equal(result.literalLabel, '<img src=x onerror="window.__xss=1">');
  assert.equal(result.tileCount, 6);
  assert.equal(result.fallbackCount, 1);

  const viewportResults = [];
  for (const viewport of [{ width: 360, height: 720 }, { width: 393, height: 852 }, { width: 432, height: 960 }]) {
    await page.setViewportSize(viewport);
    await page.evaluate(() => window.scrollTo(0, 0));
    const metrics = await page.evaluate(() => ({
      viewportWidth: document.documentElement.clientWidth,
      scrollWidth: document.documentElement.scrollWidth,
      hostWidth: document.querySelector("#renderer-host").getBoundingClientRect().width,
      tileCount: document.querySelectorAll("#renderer-host .tile").length
    }));
    assert.equal(metrics.scrollWidth, metrics.viewportWidth, `Horizontal overflow at ${viewport.width}px`);
    assert.equal(metrics.tileCount, 6);
    viewportResults.push({ ...metrics, height: viewport.height });
    await page.screenshot({ path: `artifacts/structured-renderer-${viewport.width}x${viewport.height}.png`, fullPage: true });
  }

  const focusResult = await page.evaluate(() => {
    const first = document.querySelector("#renderer-host .tile");
    first.focus();
    return {
      focusedTileId: document.activeElement?.dataset?.tileId ?? null,
      isButton: document.activeElement?.tagName === "BUTTON"
    };
  });
  assert.equal(focusResult.focusedTileId, "weather");
  assert.equal(focusResult.isButton, true);
  await page.keyboard.press("Tab");
  const nextFocus = await page.evaluate(() => document.activeElement?.dataset?.tileId ?? null);
  assert.equal(nextFocus, "calendar", "Tab should advance through rendered tiles in DOM order");
  assert.deepEqual(errors, []);
  console.log("Structured DOM renderer checks passed:", JSON.stringify({ ...result, viewportResults, focusResult }));
} finally {
  await browser.close();
}
