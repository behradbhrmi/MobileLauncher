import assert from "node:assert/strict";
import { chromium } from "playwright";

const browser = await chromium.launch({ headless: true });
const page = await browser.newPage({ viewport: { width: 393, height: 852 } });
const errors = [];
page.on("pageerror", error => errors.push(error.message));
const viewports = [
  { width: 320, height: 640 },
  { width: 360, height: 720 },
  { width: 393, height: 852 },
  { width: 432, height: 960 },
  { width: 620, height: 900 }
];
const layouts = ["canvas", "list", "wide"];
const densities = ["spacious", "balanced", "compact"];

try {
  await page.goto("http://127.0.0.1:4173/docs/prototype/metro-fluent-home.html", { waitUntil: "networkidle" });
  await page.evaluate(() => showPage("Customize"));
  const observations = [];
  for (const viewport of viewports) {
    await page.setViewportSize(viewport);
    for (const layout of layouts) {
      await page.locator(`[data-home-layout-choice="${layout}"]`).click();
      for (const density of densities) {
        await page.locator(`[data-density-choice="${density}"]`).click();
        await page.evaluate(() => showPage("Home"));
        const metrics = await page.evaluate(() => {
          const app = document.querySelector(".app").getBoundingClientRect();
          const dock = document.querySelector(".dock").getBoundingClientRect();
          const tiles = [...document.querySelectorAll("#homeView .tile")].map(tile => {
            const rect = tile.getBoundingClientRect();
            return { left: rect.left, right: rect.right, width: rect.width, height: rect.height };
          });
          return {
            viewportWidth: document.documentElement.clientWidth,
            scrollWidth: document.documentElement.scrollWidth,
            app: { left: app.left, right: app.right, width: app.width },
            dock: { left: dock.left, right: dock.right, width: dock.width },
            tileCount: tiles.length,
            tiles
          };
        });
        assert.equal(metrics.scrollWidth, metrics.viewportWidth, `Horizontal document overflow at ${viewport.width}px / ${layout} / ${density}`);
        assert.ok(metrics.dock.left >= 0 && metrics.dock.right <= viewport.width, "Dock must remain inside viewport");
        assert.ok(metrics.app.left >= 0 && metrics.app.right <= viewport.width, "Home canvas must remain inside viewport");
        assert.equal(metrics.tileCount, 6);
        for (const tile of metrics.tiles) {
          assert.ok(tile.left >= metrics.app.left - 1 && tile.right <= metrics.app.right + 1, "Tile must remain inside Home canvas");
        }
        observations.push({ viewport: viewport.width + "x" + viewport.height, layout, density, appWidth: Math.round(metrics.app.width), dockWidth: Math.round(metrics.dock.width) });
        if (layout === "canvas" && density === "balanced") {
          await page.screenshot({ path: `artifacts/home-${viewport.width}x${viewport.height}.png`, fullPage: true });
        }
        await page.evaluate(() => showPage("Customize"));
      }
    }
  }
  // Optional secondary Dashboard: disabled by default, swipe navigation, and clean opt-out.
  await page.evaluate(() => showPage("Customize"));
  assert.equal(await page.locator("#toggleDashboard").textContent(), "Enable");
  await page.locator("#toggleDashboard").click();
  assert.equal(await page.locator("#toggleDashboard").textContent(), "Disable");
  await page.evaluate(() => showPage("Home"));
  await page.mouse.move(280, 390);
  await page.mouse.down();
  await page.mouse.move(90, 390, { steps: 8 });
  await page.mouse.up();
  await page.locator("#dashboardView").waitFor({ state: "visible" });
  assert.match(await page.locator("#dashboardView").innerText(), /SAMPLE CONTENT/);
  assert.equal(await page.locator("#homeView").isVisible(), false);
  await page.mouse.move(90, 390);
  await page.mouse.down();
  await page.mouse.move(280, 390, { steps: 8 });
  await page.mouse.up();
  await page.locator("#homeView").waitFor({ state: "visible" });
  assert.equal(await page.locator("#dashboardView").isVisible(), false);
  await page.evaluate(() => showPage("Customize"));
  await page.locator("#toggleDashboard").click();
  assert.equal(await page.locator("#toggleDashboard").textContent(), "Enable");
  assert.deepEqual(errors, []);
  console.log("Optional Dashboard checks passed: opt-in, Start-preserving swipe navigation, sample labeling and disable.");
  assert.deepEqual(errors, []);
  console.log("Home viewport matrix passed:", JSON.stringify({
    combinations: observations.length,
    viewports: viewports.map(v => v.width + "x" + v.height),
    layouts,
    densities
  }));
} finally {
  await browser.close();
}
