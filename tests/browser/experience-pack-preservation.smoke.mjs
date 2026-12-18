import assert from "node:assert/strict";
import { chromium } from "playwright";

const browser = await chromium.launch({ headless: true });
const page = await browser.newPage({ viewport: { width: 393, height: 852 } });
const errors = [];
page.on("pageerror", error => errors.push(error.message));
const packs = ["Metro Fluent", "Fluent Mobile", "Modern Metro", "Classic Mobile", "XP Nostalgia"];

async function captureHome() {
  return page.evaluate(() => ({
    groups: [...document.querySelectorAll("#homeView .group")].map(group => ({
      title: group.querySelector("h2")?.textContent,
      tiles: [...group.querySelectorAll(".tile")].map(tile => ({
        id: tile.dataset.tileId,
        name: tile.querySelector(".name")?.textContent,
        size: tile.dataset.size,
        markup: tile.outerHTML
      }))
    })),
    persistedLayout: localStorage.getItem("metro-fluent-home-layout-v2"),
    theme: localStorage.getItem("metro-fluent-theme"),
    density: localStorage.getItem("metro-fluent-home-density-v1"),
    layoutMode: localStorage.getItem("metro-fluent-home-layout-mode-v1")
  }));
}

try {
  await page.goto("http://127.0.0.1:4173/docs/prototype/metro-fluent-home.html", { waitUntil: "networkidle" });
  await page.locator("#theme").click();
  await page.locator('[data-page="Customize"]').evaluate(button => button.click());
  await page.locator('[data-page="Customize"]').waitFor({ state: "attached" });
  await page.waitForFunction(() => document.querySelector('[data-page="Customize"]')?.getAttribute("aria-current") === "page");
  assert.deepEqual(errors, [], "Customize navigation should not raise browser errors");
  await page.locator("#customizeView").waitFor({ state: "visible" });
  await page.locator('[data-home-layout-choice="list"]').evaluate(button => button.click());
  await page.locator('[data-density-choice="compact"]').evaluate(button => button.click());
  await page.locator(".pack-option").nth(1).evaluate(button => button.click());
  await page.locator('[data-page="Home"]').click();
  await page.locator("#edit").click();
  await page.locator("#add").click();
  await page.locator("#done").click();

  const baseline = await captureHome();
  assert.equal(baseline.groups.reduce((n, group) => n + group.tiles.length, 0), 7, "Added tile should be part of the persisted Home state");
  assert.ok(baseline.persistedLayout, "Home layout snapshot should be persisted");
  assert.equal(baseline.theme, "light");
  assert.equal(baseline.density, "compact");
  assert.equal(baseline.layoutMode, "list");

  await page.locator('[data-page="Customize"]').evaluate(button => button.click());
  await page.waitForFunction(() => document.querySelector('[data-page="Customize"]')?.getAttribute("aria-current") === "page");
  await page.locator("#customizeView").waitFor({ state: "visible" });
  assert.deepEqual(errors, [], "Returning to Customize should not raise browser errors");
  const observations = [];
  for (const packName of packs) {
    const option = page.locator(".pack-option").filter({ hasText: packName });
    await option.evaluate(button => button.click());
    const selected = await option.getAttribute("aria-pressed");
    assert.equal(selected, "true", `${packName} should expose selected state`);
    const current = await captureHome();
    assert.deepEqual(current, baseline, `${packName} must not change Home content or independent preferences`);
    observations.push({ pack: packName, selected });
  }

  await page.reload({ waitUntil: "networkidle" });
  const afterReload = await captureHome();
  assert.deepEqual(afterReload, baseline, "Home content and non-pack preferences should survive reload");
  const persistedPack = await page.evaluate(() => ({
    rootPack: document.documentElement.dataset.pack,
    storedPack: localStorage.getItem("metro-fluent-experience-pack-v1")
  }));
  assert.deepEqual(persistedPack, { rootPack: "xp-nostalgia", storedPack: "xp-nostalgia" });
  assert.deepEqual(errors, []);
  console.log("Experience-pack preservation checks passed:", JSON.stringify({
    packSwitches: observations,
    groupCount: baseline.groups.length,
    tileCount: baseline.groups.reduce((n, group) => n + group.tiles.length, 0),
    persistedPreferences: { theme: baseline.theme, density: baseline.density, layoutMode: baseline.layoutMode },
    reload: "passed"
  }));
} finally {
  await browser.close();
}
