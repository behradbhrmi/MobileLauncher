/** Platform-neutral contracts. No Android or Windows SDK types belong here. */
export type EntityId = string;
export type TileSize = "compact" | "standard" | "wide" | "large";
export type ThemeMode = "system" | "light" | "dark";
export type HomeDensity = "spacious" | "balanced" | "compact";
export type MotionPreference = "system" | "reduced" | "full";
export type ContentKind = "app" | "shortcut" | "widget" | "system-action";

export interface ContentReference { kind: ContentKind; refId: EntityId; }
export interface LauncherGroup { id: EntityId; title: string; sortOrder: number; isVisible: boolean; }
export interface LauncherTile { id: EntityId; groupId: EntityId; contentRef: ContentReference; size: TileSize; sortOrder: number; labelOverride?: string | null; }
export interface LauncherShortcut { id: EntityId; target: ContentReference; label: string; iconRef?: string | null; createdAt: string; }
export interface LauncherWidget { id: EntityId; providerRef: string; configurationVersion: number; configuration: Record<string, unknown>; size?: TileSize; }
export interface AppReference { id: EntityId; provider: string; providerKey: string | null; displayNameOverride?: string | null; iconRef?: string | null; }
export interface LauncherContent { appReferences: AppReference[]; groups: LauncherGroup[]; tiles: LauncherTile[]; shortcuts: LauncherShortcut[]; widgets: LauncherWidget[]; }
export interface LauncherLayout { profile: "phone" | "tablet" | "desktop"; revision: number; }
export interface LauncherPresentation { experiencePackId: string; themeMode: ThemeMode; homeDensity: HomeDensity; accentId?: string | null; iconPackId?: string | null; motionPreference?: MotionPreference; }
export interface LauncherStateV1 { schemaVersion: 1; content: LauncherContent; layout: LauncherLayout; presentation: LauncherPresentation; }

/** Platform adapters resolve references; unresolved references remain persisted. */
export interface AppCatalogAdapter { readonly platformId: string; discoverApps(): Promise<readonly ResolvedApp[]>; resolveApp(reference: ContentReference): Promise<ResolvedApp | null>; launch(reference: ContentReference): Promise<LaunchResult>; }
export interface ResolvedApp { reference: ContentReference; displayName: string; iconToken?: string; }
export type LaunchResult = { status: "launched" } | { status: "unavailable"; reason: "not-installed" | "unsupported" | "permission-denied" } | { status: "failed"; message: string };
export interface StateRepository { load(): Promise<LauncherStateV1 | null>; save(state: LauncherStateV1, expectedRevision?: number): Promise<void>; createBackup(): Promise<string>; }
export interface StateMigration<From extends number, To extends number> { readonly fromVersion: From; readonly toVersion: To; migrate(input: unknown): unknown; }
