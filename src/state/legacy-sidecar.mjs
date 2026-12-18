const SOURCE_KEY = "metro-fluent-home-layout-v2";
const isRecord = value => value !== null && typeof value === "object" && !Array.isArray(value);
const stableIdHash = value => {
  // FNV-1a 32-bit: deterministic identity only, not a security checksum.
  let result = 0x811c9dc5;
  for (let i = 0; i < value.length; i++) {
    result ^= value.charCodeAt(i);
    result = Math.imul(result, 0x01000193);
  }
  return (result >>> 0).toString(16).padStart(8, "0");
};

async function sha256Hex(value, cryptoProvider = globalThis.crypto) {
  if (!cryptoProvider?.subtle?.digest) {
    throw new Error("Web Crypto SHA-256 is required to create a migration sidecar.");
  }
  const bytes = new TextEncoder().encode(value);
  const digest = await cryptoProvider.subtle.digest("SHA-256", bytes);
  return [...new Uint8Array(digest)].map(byte => byte.toString(16).padStart(2, "0")).join("");
}

/**
 * Build a recoverable sidecar from a previously inventoried legacy snapshot.
 * This function never writes storage and never modifies the source value.
 * The browser adapter is responsible for inert DOM parsing and inventory.
 */
export async function buildLegacySidecar({ legacyValue, inventory, cryptoProvider = globalThis.crypto }) {
  if (typeof legacyValue !== "string") throw new TypeError("Legacy value must be the exact stored string.");
  let snapshots;
  try { snapshots = JSON.parse(legacyValue); }
  catch { throw new Error("Legacy snapshot is not valid JSON."); }
  if (!Array.isArray(snapshots) || snapshots.length !== 2 || snapshots.some(x => typeof x !== "string")) {
    throw new Error("Expected exactly two legacy HTML group snapshots.");
  }
  if (!Array.isArray(inventory) || inventory.length !== 2) {
    throw new Error("Expected an inventory for both legacy groups.");
  }

  const ids = new Set();
  const groups = inventory.map((group, groupIndex) => {
    if (!isRecord(group) || typeof group.title !== "string" || !Array.isArray(group.tiles)) {
      throw new Error(`Invalid inventory group at index ${groupIndex}.`);
    }
    const groupId = typeof group.id === "string" && group.id ? group.id : `legacy-group-${groupIndex}`;
    if (ids.has(groupId)) throw new Error("Duplicate generated or supplied entity ID.");
    ids.add(groupId);
    const tiles = group.tiles.map((tile, sortOrder) => {
      if (!isRecord(tile) || typeof tile.label !== "string" || !tile.label.trim()) {
        throw new Error(`Invalid tile inventory at group ${groupIndex}, index ${sortOrder}.`);
      }
      const fingerprint = `${groupIndex}| ${sortOrder}|${tile.label.trim().toLowerCase()}`;
      const id = typeof tile.id === "string" && tile.id ? tile.id : `legacy-tile-${stableIdHash(fingerprint)}`;
      if (ids.has(id)) throw new Error("Duplicate generated or supplied entity ID.");
      ids.add(id);
      return {
        id,
        kind: typeof tile.kind === "string" && tile.kind ? tile.kind : "generic",
        label: tile.label.trim(),
        glyph: typeof tile.glyph === "string" ? tile.glyph : null,
        metric: typeof tile.metric === "string" ? tile.metric : null,
        detail: typeof tile.detail === "string" ? tile.detail : null,
        footer: typeof tile.footer === "string" ? tile.footer : null,
        size: ["compact", "standard", "wide", "large"].includes(tile.size) ? tile.size : "standard",
        sortOrder,
        legacyMarkup: typeof tile.legacyMarkup === "string" ? tile.legacyMarkup : null
      };
    });
    return { id: groupId, title: group.title, sortOrder: groupIndex, tiles };
  });

  const sourceChecksum = await sha256Hex(legacyValue, cryptoProvider);
  return {
    backup: { sourceKey: SOURCE_KEY, legacyValue },
    sidecar: {
      sidecarVersion: 1,
      sourceKey: SOURCE_KEY,
      sourceChecksum,
      groups
    }
  };
}
