const TILE_KINDS = new Set(["weather", "calendar", "music", "photos", "notes", "generic"]);
const TILE_SIZES = new Set(["compact", "standard", "wide", "large"]);

/** Create a safe DOM node for one projected tile. Never parses legacy markup. */
export function renderTileElement(document, tile) {
  if (!document?.createElement || !tile || typeof tile.label !== "string") {
    throw new TypeError("A document and valid tile view model are required.");
  }
  const kind = TILE_KINDS.has(tile.kind) ? tile.kind : "generic";
  const size = TILE_SIZES.has(tile.size) ? tile.size : "standard";
  const button = document.createElement("button");
  button.type = "button";
  button.classList.add("tile", kind, size);
  button.dataset.tileId = String(tile.id);
  button.dataset.size = size;
  button.dataset.renderMode = tile.renderMode === "legacy-fallback" ? "legacy-fallback" : "structured";
  button.setAttribute("aria-label", [tile.label, tile.metric, tile.detail].filter(Boolean).join(". "));
  button.setAttribute("aria-roledescription", "Home tile");

  if (tile.glyph) {
    const glyph = document.createElement("span");
    glyph.className = "glyph";
    glyph.setAttribute("aria-hidden", "true");
    glyph.textContent = tile.glyph;
    button.append(glyph);
  }

  const name = document.createElement("div");
  name.className = "name";
  name.textContent = tile.label;
  button.append(name);

  if (tile.metric) {
    const metric = document.createElement("div");
    metric.className = "metric";
    metric.textContent = tile.metric;
    button.append(metric);
  }

  if (tile.detail) {
    const detail = document.createElement("div");
    detail.className = "detail";
    detail.textContent = tile.detail;
    button.append(detail);
  }

  if (tile.footer) {
    const footer = document.createElement("span");
    footer.className = "tile-foot";
    footer.textContent = tile.footer;
    button.append(footer);
  }

  // Original markup is deliberately not injected. Fallback remains recoverable
  // in the sidecar while the renderer displays a safe generic representation.
  if (tile.renderMode === "legacy-fallback") {
    button.dataset.legacyFallback = "true";
    button.title = "This tile uses a safe fallback; its original data is preserved.";
  }
  return button;
}

/** Render a Home view model into a detached, accessible DOM fragment. */
export function renderHomeElement(document, viewModel) {
  if (!document?.createDocumentFragment || !viewModel || !Array.isArray(viewModel.groups)) {
    throw new TypeError("A document and Home view model are required.");
  }
  const fragment = document.createDocumentFragment();
  for (const group of viewModel.groups) {
    const section = document.createElement("section");
    section.className = "group";
    section.dataset.groupId = String(group.id);
    const header = document.createElement("div");
    header.className = "group-head";
    const heading = document.createElement("h2");
    heading.textContent = group.title;
    header.append(heading);
    section.append(header);
    const tiles = document.createElement("div");
    tiles.className = "tiles";
    for (const tile of group.tiles) tiles.append(renderTileElement(document, tile));
    section.append(tiles);
    fragment.append(section);
  }
  return fragment;
}
