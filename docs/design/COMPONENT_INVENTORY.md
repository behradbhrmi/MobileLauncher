# Component Inventory

Reusable components for the Metro Fluent Mobile shell. Components should expose semantic states and accessibility behavior rather than encoding a single experience pack's styling.

## Shell and navigation

- LauncherRoot
- HomeCanvas
- MobileFluentTaskbar
- CompactTaskbarNavigation
- TaskbarExpansionHandle
- ExpandedTaskbarWorkspace
- TaskbarPinnedAppGrid
- TaskbarQuickAction
- TaskbarSectionHeader
- NavigationDestination
- ContextualCommandSurface
- ScreenHeader
- SearchEntrySurface

## Home composition

- TileGroup
- TileGroupHeader
- Tile
- CompactTile
- StandardTile
- WideTile
- LargeTile
- WidgetContent
- TilePlacementPreview
- TileResizeChooser
- MultiSelectToolbar
- EmptyGroupPlaceholder

## Shared surfaces and controls

- FluentSurface
- ElevatedCard
- OverlayPanel
- BottomSheet
- IconButton
- PrimaryButton
- SecondaryButton
- SearchField
- SectionHeader
- InlineStatus
- LoadingPlaceholder
- EmptyState
- ErrorState
- PermissionPrompt
- UndoSnackbar

## Library and search

- AppListItem
- AppGridItem
- AlphabetIndexer
- SearchResultGroup
- SearchResultItem
- SearchFilterChip
- NoResultsState

## Customization

- ExperiencePackCard
- ThemeSelector
- AccentSelector
- LayoutPreview
- MaterialPreview
- IconPackPreview
- GestureSettingRow
- AccessibilitySettingRow
- LivePreviewFrame

## Component contract

Each interactive component should define:
1. Purpose and supported actions.
2. Minimum touch target and focus behavior.
3. Semantic state model (loading, disabled, selected, error, etc.).
4. TalkBack label, role, and state announcements.
5. Light/dark theme behavior.
6. Reduced-motion and low-power fallback.
7. Experience-pack styling hooks without changing core behavior.
