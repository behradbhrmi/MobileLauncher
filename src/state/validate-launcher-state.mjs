export const TILE_SIZES = new Set(["compact", "standard", "wide", "large"]);
export const DENSITIES = new Set(["spacious", "balanced", "compact"]);
export const THEMES = new Set(["system", "light", "dark"]);
export const LAYOUT_PROFILES = new Set(["phone", "tablet", "desktop"]);

const isObject = value => value !== null && typeof value === "object" && !Array.isArray(value);
const isId = value => typeof value === "string" && value.length > 0 && value.length <= 128 && /^[A-Za-z0-9][A-Za-z0-9._:-]*$/.test(value);

export function validateLauncherState(state) {
  const errors = [];
  const fail = (path, message) => errors.push({ path, message });
  if (!isObject(state)) return [{ path: "$", message: "Expected an object." }];
  if (state.schemaVersion !== 1) fail("$.schemaVersion", "Only schema version 1 is writable by this validator.");
  if (!isObject(state.content)) fail("$.content", "Expected content object.");
  if (!isObject(state.layout)) fail("$.layout", "Expected layout object.");
  if (!isObject(state.presentation)) fail("$.presentation", "Expected presentation object.");
  if (errors.length) return errors;

  const { appReferences, groups, tiles, shortcuts, widgets } = state.content;
  for (const [name, value] of Object.entries({ appReferences, groups, tiles, shortcuts, widgets })) {
    if (!Array.isArray(value)) fail("$.content." + name, "Expected an array.");
  }
  if (errors.length) return errors;

  const collections = [
    ["appReferences", appReferences], ["groups", groups], ["tiles", tiles],
    ["shortcuts", shortcuts], ["widgets", widgets]
  ];
  for (const [name, entries] of collections) {
    const seen = new Set();
    entries.forEach((entry, index) => {
      if (!isObject(entry) || !isId(entry.id)) {
        fail("$.content." + name + "[" + index + "].id", "Expected a stable non-empty ID.");
        return;
      }
      if (seen.has(entry.id)) fail("$.content." + name + "[" + index + "].id", "Duplicate ID in collection.");
      seen.add(entry.id);
    });
  }

  const groupIds = new Set(groups.filter(isObject).map(x => x.id));
  const appIds = new Set(appReferences.filter(isObject).map(x => x.id));
  const shortcutIds = new Set(shortcuts.filter(isObject).map(x => x.id));
  const widgetIds = new Set(widgets.filter(isObject).map(x => x.id));
  const allIds = collections.flatMap(([, entries]) => entries.filter(isObject).map(x => x.id));
  if (new Set(allIds).size !== allIds.length) fail("$.content", "Entity IDs must be globally unique across collections.");

  groups.forEach((g, i) => {
    if (!isObject(g)) return;
    if (typeof g.title !== "string" || g.title.length > 80) fail("$.content.groups[" + i + "].title", "Expected a title up to 80 characters.");
    if (!Number.isInteger(g.sortOrder)) fail("$.content.groups[" + i + "].sortOrder", "Expected an integer.");
    if (typeof g.isVisible !== "boolean") fail("$.content.groups[" + i + "].isVisible", "Expected a boolean.");
  });

  tiles.forEach((tile, i) => {
    if (!isObject(tile)) return;
    const path = "$.content.tiles[" + i + "]";
    if (!groupIds.has(tile.groupId)) fail(path + ".groupId", "Referenced group does not exist.");
    if (!TILE_SIZES.has(tile.size)) fail(path + ".size", "Unknown tile size.");
    if (!Number.isInteger(tile.sortOrder)) fail(path + ".sortOrder", "Expected an integer.");
    const ref = tile.contentRef;
    if (!isObject(ref) || typeof ref.refId !== "string") {
      fail(path + ".contentRef", "Expected a typed content reference.");
    } else {
      const targets = { app: appIds, shortcut: shortcutIds, widget: widgetIds };
      if (targets[ref.kind] && !targets[ref.kind].has(ref.refId)) fail(path + ".contentRef.refId", "Referenced entity does not exist.");
      if (!["app", "shortcut", "widget", "system-action"].includes(ref.kind)) fail(path + ".contentRef.kind", "Unknown content reference kind.");
    }
  });

  appReferences.forEach((app, i) => {
    if (!isObject(app) || typeof app.provider !== "string" || !app.provider || !(typeof app.providerKey === "string" || app.providerKey === null))
      fail("$.content.appReferences[" + i + "]", "App reference requires provider and nullable providerKey.");
  });
  shortcuts.forEach((shortcut, i) => {
    if (!isObject(shortcut) || typeof shortcut.label !== "string" || !shortcut.label.trim()) fail("$.content.shortcuts[" + i + "].label", "Shortcut label is required.");
    if (isObject(shortcut) && (!isObject(shortcut.target) || typeof shortcut.target.refId !== "string")) fail("$.content.shortcuts[" + i + "].target", "Shortcut target is required.");
  });
  widgets.forEach((widget, i) => {
    if (!isObject(widget) || typeof widget.providerRef !== "string" || !widget.providerRef || !Number.isInteger(widget.configurationVersion) || widget.configurationVersion < 1 || !isObject(widget.configuration))
      fail("$.content.widgets[" + i + "]", "Widget provider, positive configuration version and object configuration are required.");
  });

  if (!LAYOUT_PROFILES.has(state.layout.profile)) fail("$.layout.profile", "Unknown layout profile.");
  if (!Number.isInteger(state.layout.revision) || state.layout.revision < 0) fail("$.layout.revision", "Revision must be a non-negative integer.");
  if (typeof state.presentation.experiencePackId !== "string" || !state.presentation.experiencePackId) fail("$.presentation.experiencePackId", "Experience pack ID is required.");
  if (!THEMES.has(state.presentation.themeMode)) fail("$.presentation.themeMode", "Unknown theme mode.");
  if (!DENSITIES.has(state.presentation.homeDensity)) fail("$.presentation.homeDensity", "Unknown Home density.");
  return errors;
}

export function assertValidLauncherState(state) {
  const errors = validateLauncherState(state);
  if (errors.length) {
    const error = new Error("Launcher state validation failed: " + errors.map(x => x.path + " " + x.message).join("; "));
    error.validationErrors = errors;
    throw error;
  }
  return state;
}
