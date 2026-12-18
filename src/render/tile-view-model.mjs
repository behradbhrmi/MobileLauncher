const TILE_KINDS = new Set(["weather", "calendar", "music", "photos", "notes", "generic"]);
const TILE_SIZES = new Set(["compact", "standard", "wide", "large"]);
const ACCENT_TOKENS = Object.freeze({
  weather: "sky",
  calendar: "rose",
  music: "violet",
  photos: "amber",
  notes: "green",
  generic: "default"
});

/**
 * Project a recoverable migration sidecar into renderer-neutral Home data.
 * This is intentionally a projection, not a DOM renderer or storage migration.
 * Unknown tile kinds retain their exact legacy markup and are marked for fallback.
 */
export function projectHomeViewModel(sidecar) {
  if (!sidecar || sidecar.sidecarVersion !== 1 || !Array.isArray(sidecar.groups)) {
    throw new TypeError("Expected a version-1 launcher sidecar with groups.");
  }

  const ids = new Set();
  const groups = sidecar.groups.map((group, groupIndex) => {
    if (!group || typeof group.id !== "string" || !group.id ||
        typeof group.title !== "string" || !Array.isArray(group.tiles)) {
      throw new TypeError(`Invalid Home group at index ${groupIndex}.`);
    }
    if (ids.has(group.id)) throw new Error("Duplicate Home entity ID: " + group.id);
    ids.add(group.id);

    const tiles = group.tiles.map((tile, tileIndex) => {
      if (!tile || typeof tile.id !== "string" || !tile.id ||
          typeof tile.label !== "string" || !tile.label.trim()) {
        throw new TypeError(`Invalid Home tile at ${groupIndex}:${tileIndex}.`);
      }
      if (ids.has(tile.id)) throw new Error("Duplicate Home entity ID: " + tile.id);
      ids.add(tile.id);

      const knownKind = TILE_KINDS.has(tile.kind);
      const kind = knownKind ? tile.kind : "generic";
      const size = TILE_SIZES.has(tile.size) ? tile.size : "standard";
      const supported = knownKind && kind !== "generic";
      return Object.freeze({
        id: tile.id,
        groupId: group.id,
        groupTitle: group.title,
        order: Number.isInteger(tile.sortOrder) ? tile.sortOrder : tileIndex,
        kind,
        size,
        label: tile.label.trim(),
        glyph: typeof tile.glyph === "string" ? tile.glyph : null,
        metric: typeof tile.metric === "string" ? tile.metric : null,
        detail: typeof tile.detail === "string" ? tile.detail : null,
        footer: typeof tile.footer === "string" ? tile.footer : null,
        accentToken: ACCENT_TOKENS[kind],
        renderMode: supported ? "structured" : (tile.legacyMarkup ? "legacy-fallback" : "generic"),
        legacyMarkup: typeof tile.legacyMarkup === "string" ? tile.legacyMarkup : null
      });
    });

    return Object.freeze({
      id: group.id,
      title: group.title,
      order: Number.isInteger(group.sortOrder) ? group.sortOrder : groupIndex,
      tiles: Object.freeze(tiles)
    });
  });

  return Object.freeze({
    version: 1,
    groups: Object.freeze(groups),
    tileCount: groups.reduce((count, group) => count + group.tiles.length, 0),
    fallbackCount: groups.reduce((count, group) =>
      count + group.tiles.filter(tile => tile.renderMode === "legacy-fallback").length, 0)
  });
}
