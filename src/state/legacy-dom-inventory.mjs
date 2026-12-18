const isElement = value => value && typeof value === "object" && typeof value.querySelector === "function";

/**
 * Parse saved group HTML in an inert document and extract the small semantic
 * inventory needed by the sidecar builder. Scripts in parsed HTML are never
 * executed by DOMParser's text/html parsing mode.
 */
export function inventoryLegacySnapshots(legacyValue, DOMParserImpl = globalThis.DOMParser) {
  if (typeof legacyValue !== "string") throw new TypeError("Legacy value must be the exact stored string.");
  if (typeof DOMParserImpl !== "function") throw new Error("DOMParser is unavailable; legacy state was left untouched.");
  let snapshots;
  try { snapshots = JSON.parse(legacyValue); }
  catch { throw new Error("Legacy snapshot is not valid JSON."); }
  if (!Array.isArray(snapshots) || snapshots.length !== 2 || snapshots.some(x => typeof x !== "string")) {
    throw new Error("Expected exactly two legacy HTML group snapshots.");
  }

  return snapshots.map((markup, groupIndex) => {
    const doc = new DOMParserImpl().parseFromString(markup, "text/html");
    if (!doc || !doc.body || typeof doc.body.querySelectorAll !== "function") {
      throw new Error("Unable to parse legacy group " + groupIndex + ".");
    }
    const tiles = [...doc.body.querySelectorAll(".tile")].map((tile, sortOrder) => {
      if (!isElement(tile)) throw new Error("Invalid tile node in legacy group " + groupIndex + ".");
      const label = tile.querySelector(".name")?.textContent?.trim();
      if (!label) throw new Error("A legacy tile has no visible .name label.");
      const size = tile.dataset?.size || ["compact", "standard", "wide", "large"].find(x => tile.classList?.contains(x)) || "standard";
      const text = selector => tile.querySelector(selector)?.textContent?.trim() || null;
      const classes = String(tile.getAttribute?.("class") || "").split(/\\s+/).filter(Boolean);
      const knownKinds = ["weather", "calendar", "music", "photos", "notes"];
      const kind = knownKinds.find(candidate => classes.includes(candidate)) || "generic";
      return {
        id: tile.dataset?.tileId || tile.getAttribute?.("data-tile-id") || undefined,
        kind,
        label,
        glyph: text(".glyph"),
        metric: text(".metric"),
        detail: text(".detail"),
        footer: text(".tile-foot"),
        size,
        sortOrder,
        legacyMarkup: tile.outerHTML
      };
    });
    const heading = groupIndex === 0 ? "Favorites" : "Daily";
    return {
      id: groupIndex === 0 ? "legacy-favorites" : "legacy-daily",
      title: heading || (groupIndex === 0 ? "Favorites" : "Daily"),
      tiles
    };
  });
}
