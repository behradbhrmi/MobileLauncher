import assert from "node:assert/strict";
import { chromium } from "playwright";

const browser = await chromium.launch({ headless: true });
const page = await browser.newPage({ viewport: { width: 412, height: 915 } });
const pageErrors = [];
page.on("pageerror", error => pageErrors.push(error.message));

try {
  await page.goto("http://127.0.0.1:4173/docs/prototype/browser-migration-smoke.html", { waitUntil: "networkidle" });
  await page.getByRole("button", { name: "Run browser checks" }).click();
  await page.waitForFunction(() => {
    const summary = document.querySelector("#summary")?.textContent ?? "";
    return summary.startsWith("All browser smoke checks passed.") || summary.startsWith("Browser smoke test failed:");
  }, null, { timeout: 15000 });

  await page.screenshot({ path: "artifacts/browser-migration-smoke.png", fullPage: true });
  const summary = await page.locator("#summary").textContent();
  const results = await page.locator("#results li").allTextContents();
  assert.match(summary ?? "", /^All browser smoke checks passed\./, results.join("\\n"));
  assert.equal(results.length, 9, "Expected all nine browser assertions to run");
  assert.deepEqual(pageErrors, [], "Browser page raised uncaught errors");
  console.log(results.join("\\n"));
  console.log(summary);
} finally {
  await browser.close();
}
