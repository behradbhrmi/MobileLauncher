import test from "node:test";
import assert from "node:assert/strict";
import { inventoryLegacySnapshots } from "../../src/state/legacy-dom-inventory.mjs";
import { migrateLegacyStorage, LEGACY_LAYOUT_KEY, LEGACY_BACKUP_KEY, LEGACY_SIDECAR_KEY } from "../../src/state/legacy-storage-migration.mjs";

function fakeParser(markup) {
  const tiles = [...markup.matchAll(/<button class="([^"]*)"([^>]*)>([\\s\\S]*?)<\\/button>/g)]
    .filter(match => match[1].split(/\\s+/).includes("tile"))
    .map(match => {
      const classes = match[1].split(/\\s+/);
      const attrs = match[2];
      const id = attrs.match(/data-tile-id="([^"]+)"/)?.[1] ?? null;
      const size = attrs.match(/data-size="([^"]+)"/)?.[1] ?? classes.find(x => ["compact","standard","wide","large"].includes(x));
      const read = selector => {
        const className = selector.slice(1);
        const node = [...match[3].matchAll(/<(div|span) class="([^"]+)">([\\s\\S]*?)<\\/\\1>/g)]
          .find(item => item[2] === className);
        return node?.[3].replace(/<[^>]*>/g, "").trim() ?? null;
      };
      return {
        dataset: { tileId: id, size },
        classList: { contains: value => classes.includes(value) },
        querySelector: selector => read(selector) === null ? null : { textContent: read(selector) },
        getAttribute: name => name === "data-tile-id" ? id : name === "class" ? match[1] : null,
        outerHTML: match[0]
      };
    });
  return { body: { querySelectorAll: selector => selector === ".tile" ? tiles : [] } };
}
class TestDOMParser { parseFromString(markup) { return fakeParser(markup); } }

const raw = JSON.stringify([
  '<button class="tile weather wide" data-size="wide"><span class="glyph">☀</span><div class="name">Weather</div><div class="metric">24°</div><div class="detail">Sunny</div><span class="tile-foot">Weather</span></button>',
  '<button class="tile calendar" data-size="standard" data-tile-id="calendar-1"><span class="glyph">▦</span><div class="name">Calendar</div></button>'
]);

test("inert inventory maps the prototype's stored innerHTML snapshots", async () => {
  const groups = inventoryLegacySnapshots(raw, TestDOMParser);
  assert.equal(groups[0].title, "Favorites");
  assert.equal(groups[0].tiles[0].label, "Weather");
  assert.equal(groups[0].tiles[0].size, "wide");
  assert.equal(groups[0].tiles[0].kind, "weather");
  assert.equal(groups[0].tiles[0].glyph, "☀");
  assert.equal(groups[0].tiles[0].metric, "24°");
  assert.equal(groups[0].tiles[0].detail, "Sunny");
  assert.equal(groups[0].tiles[0].footer, "Weather");
  assert.equal(groups[1].tiles[0].id, "calendar-1");
});

test("inventory rejects malformed envelopes and missing labels", async () => {
  assert.throws(() => inventoryLegacySnapshots("not-json", TestDOMParser), /valid JSON/);
  assert.throws(() => inventoryLegacySnapshots(JSON.stringify(["<button></button>"]), TestDOMParser), /exactly two/);
  assert.throws(() => inventoryLegacySnapshots(JSON.stringify(['<button class="tile"></button>', ""]), TestDOMParser), /no visible/);
});

test("storage migration backs up exact source, writes sidecar, and preserves original", async () => {
  const values = new Map([[LEGACY_LAYOUT_KEY, raw]]);
  const storage = {
    getItem: key => values.has(key) ? values.get(key) : null,
    setItem: (key, value) => values.set(key, value)
  };
  const result = await migrateLegacyStorage({ storage, DOMParserImpl: TestDOMParser });
  assert.equal(result.status, "migrated");
  assert.equal(result.groupCount, 2);
  assert.equal(result.tileCount, 2);
  assert.equal(values.get(LEGACY_LAYOUT_KEY), raw);
  assert.ok(JSON.parse(values.get(LEGACY_BACKUP_KEY)).legacyValue === raw);
  assert.equal(JSON.parse(values.get(LEGACY_SIDECAR_KEY)).groups[1].tiles[0].label, "Calendar");
});

test("migration is idempotent and refuses to replace a different backup", async () => {
  const values = new Map([[LEGACY_LAYOUT_KEY, raw]]);
  const storage = { getItem: key => values.get(key) ?? null, setItem: (key, value) => values.set(key, value) };
  assert.equal((await migrateLegacyStorage({ storage, DOMParserImpl: TestDOMParser })).status, "migrated");
  assert.equal((await migrateLegacyStorage({ storage, DOMParserImpl: TestDOMParser })).status, "already-migrated");
  values.set(LEGACY_BACKUP_KEY, "different");
  await assert.rejects(() => migrateLegacyStorage({ storage, DOMParserImpl: TestDOMParser }), /refusing to overwrite/);
  assert.equal(values.get(LEGACY_LAYOUT_KEY), raw);
});

test("backup read-back failure prevents sidecar write", async () => {
  const values = new Map([[LEGACY_LAYOUT_KEY, raw]]);
  const storage = {
    getItem: key => values.get(key) ?? null,
    setItem: (key, value) => { if (key === LEGACY_BACKUP_KEY) values.set(key, "corrupt"); else values.set(key, value); }
  };
  await assert.rejects(() => migrateLegacyStorage({ storage, DOMParserImpl: TestDOMParser }), /backup read-back/);
  assert.equal(values.has(LEGACY_SIDECAR_KEY), false);
  assert.equal(values.get(LEGACY_LAYOUT_KEY), raw);
});

test("missing legacy storage is a no-op", async () => {
  const storage = { getItem: () => null, setItem: () => assert.fail("must not write") };
  assert.deepEqual(await migrateLegacyStorage({ storage, DOMParserImpl: TestDOMParser }), { status: "not-needed" });
});


test("sidecar write failure preserves original and verified backup and permits retry", async () => {
  const values = new Map([[LEGACY_LAYOUT_KEY, raw]]);
  let fail = true;
  const storage = {
    getItem: key => values.get(key) ?? null,
    setItem: (key, value) => {
      if (key === LEGACY_SIDECAR_KEY && fail) throw new Error("quota exceeded");
      values.set(key, value);
    },
    removeItem: key => values.delete(key)
  };
  await assert.rejects(() => migrateLegacyStorage({ storage, DOMParserImpl: TestDOMParser }), /quota exceeded/);
  assert.equal(values.get(LEGACY_LAYOUT_KEY), raw);
  assert.equal(JSON.parse(values.get(LEGACY_BACKUP_KEY)).legacyValue, raw);
  assert.equal(values.has(LEGACY_SIDECAR_KEY), false);
  fail = false;
  assert.equal((await migrateLegacyStorage({ storage, DOMParserImpl: TestDOMParser })).status, "migrated");
});

test("mismatched sidecar read-back is preserved for explicit recovery", async () => {
  const values = new Map([[LEGACY_LAYOUT_KEY, raw]]);
  const storage = {
    getItem: key => values.get(key) ?? null,
    setItem: (key, value) => values.set(key, key === LEGACY_SIDECAR_KEY ? "corrupt" : value),
    removeItem: key => values.delete(key)
  };
  await assert.rejects(() => migrateLegacyStorage({ storage, DOMParserImpl: TestDOMParser }), /[Ss]idecar read-back/);
  assert.equal(values.get(LEGACY_SIDECAR_KEY), "corrupt");
  assert.equal(values.get(LEGACY_LAYOUT_KEY), raw);
  assert.equal(JSON.parse(values.get(LEGACY_BACKUP_KEY)).legacyValue, raw);
});

test("unavailable default browser storage fails with a clear error", async () => {
  await assert.rejects(() => migrateLegacyStorage({ DOMParserImpl: TestDOMParser }), /storage implementation is required/);
});


test("backup write failure never attempts sidecar creation or alters legacy source", async () => {
  const values = new Map([[LEGACY_LAYOUT_KEY, raw]]);
  const storage = {
    getItem: key => values.get(key) ?? null,
    setItem: (key, value) => {
      if (key === LEGACY_BACKUP_KEY) throw new Error("storage full");
      values.set(key, value);
    }
  };
  await assert.rejects(() => migrateLegacyStorage({ storage, DOMParserImpl: TestDOMParser }), /storage full/);
  assert.equal(values.get(LEGACY_LAYOUT_KEY), raw);
  assert.equal(values.has(LEGACY_SIDECAR_KEY), false);
});
