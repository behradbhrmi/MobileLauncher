import assert from "node:assert/strict";
import { chromium } from "playwright";

const browser = await chromium.launch({ headless: true });
const page = await browser.newPage({ viewport: { width: 393, height: 852 } });
const errors = [];
page.on("pageerror", error => errors.push(error.message));
try {
  await page.goto("http://127.0.0.1:4173/docs/prototype/metro-fluent-home.html", { waitUntil: "networkidle" });

  await page.locator('[data-page="Apps"]').click();
  await page.waitForFunction(() => document.activeElement?.id === "libraryTitle", null, { timeout: 3000 });
  assert.deepEqual(errors, [], "Apps navigation should not raise browser errors");
  assert.equal(await page.locator("#libraryTitle").evaluate(el => document.activeElement === el), true, "Apps navigation should move focus to its heading");
  const allNames = await page.locator("#appList .app-name").allTextContents();
  assert.deepEqual(allNames, ["Calendar", "Camera", "Clock", "Files", "Maps", "Music", "Notes", "Photos", "Settings", "Weather"]);
  assert.equal(await page.locator("#appCount").textContent(), "10 apps");

  await page.locator(".filter-chip").filter({ hasText: "Productivity" }).click();
  assert.equal(await page.locator("#appCount").textContent(), "3 apps");
  assert.deepEqual(await page.locator("#appList .app-name").allTextContents(), ["Calendar", "Files", "Notes"]);
  assert.equal(await page.locator(".filter-chip").filter({ hasText: "Productivity" }).getAttribute("aria-pressed"), "true");
  await page.locator(".filter-chip").filter({ hasText: "Media" }).click();
  assert.deepEqual(await page.locator("#appList .app-name").allTextContents(), ["Camera", "Music", "Photos"]);
  await page.locator(".filter-chip").filter({ hasText: "All" }).click();

  await page.locator('[data-page="Search"]').click();
  assert.equal(await page.locator("#searchOverlay").getAttribute("aria-hidden"), "false");
  assert.equal(await page.locator("#query").evaluate(el => document.activeElement === el), true);
  await page.locator("#query").fill("travel");
  assert.deepEqual(await page.locator("#results .app-name").allTextContents(), ["Maps"]);
  await page.locator("#query").fill("capture");
  assert.deepEqual(await page.locator("#results .app-name").allTextContents(), ["Camera", "Notes"]);
  await page.locator("#query").fill("no-such-app-xyz");
  assert.match(await page.locator("#results").textContent(), /No matching sample apps/);

  await page.keyboard.press("Shift+Tab");
  assert.equal(await page.locator("#closeSearch").evaluate(el => document.activeElement === el), true, "Search focus should wrap within the dialog");
  await page.keyboard.press("Tab");
  assert.equal(await page.locator("#query").evaluate(el => document.activeElement === el), true);
  await page.keyboard.press("Escape");
  assert.equal(await page.locator("#searchOverlay").getAttribute("aria-hidden"), "true");
  assert.equal(await page.locator('[data-page="Search"]').evaluate(el => document.activeElement === el), true, "Closing Search should restore focus to its opener");

  const navState = await page.locator(".nav[aria-current='page']").evaluateAll(elements => elements.map(element => element.dataset.page));
  assert.deepEqual(navState, ["Home"], "Closing Search returns to Home with exactly one current destination");

  await page.keyboard.press("Control+k");
  assert.equal(await page.locator("#query").evaluate(el => document.activeElement === el), true, "Keyboard shortcut should open and focus Search");
  await page.keyboard.press("Escape");
  assert.deepEqual(errors, []);
  console.log("App Library, Search and keyboard accessibility checks passed:", JSON.stringify({
    alphabeticalEntries: allNames.length,
    categoryFilters: ["Productivity", "Media"],
    searchCases: ["category", "description", "no-results"],
    focusManagement: "passed",
    navState: "one current destination"
  }));
} finally {
  await browser.close();
}
