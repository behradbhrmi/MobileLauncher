import { inventoryLegacySnapshots } from "./legacy-dom-inventory.mjs";
import { buildLegacySidecar } from "./legacy-sidecar.mjs";

export const LEGACY_LAYOUT_KEY = "metro-fluent-home-layout-v2";
export const LEGACY_BACKUP_KEY = "metro-fluent-home-layout-v2:backup:v1";
export const LEGACY_SIDECAR_KEY = "metro-fluent-home-layout-v2:sidecar:v1";

function getDefaultStorage() {
  try { return globalThis.localStorage; }
  catch { return null; }
}

/**
 * Backup-first migration coordinator. It never removes or overwrites the
 * original legacy key and verifies each write by reading it back.
 */
export function migrateLegacyStorage({ storage = getDefaultStorage(), DOMParserImpl = globalThis.DOMParser } = {}) {
  if (!storage || typeof storage.getItem !== "function" || typeof storage.setItem !== "function") {
    throw new Error("A readable and writable storage implementation is required.");
  }
  const legacyValue = storage.getItem(LEGACY_LAYOUT_KEY);
  if (legacyValue === null) return { status: "not-needed" };

  const inventory = inventoryLegacySnapshots(legacyValue, DOMParserImpl);
  const { backup, sidecar } = buildLegacySidecar({ legacyValue, inventory });
  const backupValue = JSON.stringify({ backupVersion: 1, ...backup });
  const sidecarValue = JSON.stringify(sidecar);

  const existingBackup = storage.getItem(LEGACY_BACKUP_KEY);
  if (existingBackup !== null && existingBackup !== backupValue) {
    throw new Error("A different legacy backup already exists; refusing to overwrite it.");
  }
  if (existingBackup === null) storage.setItem(LEGACY_BACKUP_KEY, backupValue);
  if (storage.getItem(LEGACY_BACKUP_KEY) !== backupValue) {
    throw new Error("Legacy backup read-back verification failed; original layout remains untouched.");
  }

  const existingSidecar = storage.getItem(LEGACY_SIDECAR_KEY);
  if (existingSidecar !== null && existingSidecar !== sidecarValue) {
    throw new Error("A different migration sidecar already exists; refusing to overwrite it.");
  }
  if (existingSidecar === null) {
    storage.setItem(LEGACY_SIDECAR_KEY, sidecarValue);
    if (storage.getItem(LEGACY_SIDECAR_KEY) !== sidecarValue) {
      // Remove only the sidecar we attempted to create; keep source and backup.
      if (typeof storage.removeItem === "function" && storage.getItem(LEGACY_SIDECAR_KEY) !== null) {
        storage.removeItem(LEGACY_SIDECAR_KEY);
      }
      throw new Error("Sidecar read-back verification failed; original layout remains untouched.");
    }
  } else if (existingSidecar !== sidecarValue) {
    throw new Error("A different migration sidecar already exists; refusing to overwrite it.");
  }

  return { status: existingSidecar === null ? "migrated" : "already-migrated", groupCount: sidecar.groups.length, tileCount: sidecar.groups.reduce((n, group) => n + group.tiles.length, 0) };
}
