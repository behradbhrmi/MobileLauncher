using MobileLauncher.Core;
using System.Text;

var state = LauncherDefaults.Create();
var errors = LauncherStateValidator.Validate(state);
if (errors.Count != 0)
    throw new InvalidOperationException(string.Join(Environment.NewLine, errors));

var tiles = state.Groups.SelectMany(group => group.Tiles).ToArray();
if (tiles.Length != 5)
    throw new InvalidOperationException($"Expected five sample tiles; got {tiles.Length}.");
if (tiles.Select(tile => tile.Id).Distinct(StringComparer.Ordinal).Count() != tiles.Length)
    throw new InvalidOperationException("Sample tile identities are not unique.");

var invalid = state with { Groups = state.Groups.Concat([state.Groups[0]]).ToArray() };
if (LauncherStateValidator.Validate(invalid).Count == 0)
    throw new InvalidOperationException("Duplicate group identity was not rejected.");

Console.WriteLine("Launcher Core smoke checks passed: schema, references, five sample tiles, unique identity and duplicate rejection.");


var archiveTaskbar = TaskbarConfiguration.CreateDefault() with
{
    QuickActionIds = Array.Empty<string>()
};
archiveTaskbar = archiveTaskbar
    .Pin("com.example.calendar")
    .PinQuickAction("internet");
var archive = LauncherProfileArchiveCodec.Export(
    state, "default", "Default", DateTimeOffset.UnixEpoch, archiveTaskbar);
var imported = LauncherProfileArchiveCodec.Import(archive);
if (!imported.Success || imported.Document is null)
    throw new InvalidOperationException("A valid profile archive did not round-trip: " + string.Join(" ", imported.Errors));
if (imported.Document.ProfileId != "default" || imported.Document.ProfileName != "Default")
    throw new InvalidOperationException("Profile metadata was not preserved.");
if (!imported.Document.Taskbar.PinnedAppIds.SequenceEqual(["com.example.calendar"], StringComparer.Ordinal) ||
    !imported.Document.Taskbar.QuickActionIds.SequenceEqual(["internet"], StringComparer.Ordinal))
    throw new InvalidOperationException("Taskbar configuration was not preserved in the profile archive.");
if (!imported.Document.State.Groups.Select(group => group.Id)
    .SequenceEqual(state.Groups.Select(group => group.Id), StringComparer.Ordinal))
    throw new InvalidOperationException("Profile group layout was not preserved.");

var futureArchive = Encoding.UTF8.GetString(archive)
    .Replace("\"formatVersion\": 1", "\"formatVersion\": 99", StringComparison.Ordinal);
var futureImport = LauncherProfileArchiveCodec.Import(Encoding.UTF8.GetBytes(futureArchive));
if (futureImport.Success || futureImport.Errors.Count == 0)
    throw new InvalidOperationException("A future profile archive version was not rejected safely.");

var corruptImport = LauncherProfileArchiveCodec.Import(Encoding.UTF8.GetBytes("{"));
if (corruptImport.Success || corruptImport.Errors.Count == 0)
    throw new InvalidOperationException("A corrupt profile archive was not rejected safely.");

Console.WriteLine("Profile archive smoke checks passed: round-trip, metadata, future-version rejection and corrupt-input recovery.");


// Named-profile catalog checks: independent snapshots, switching, renaming and safe deletion.
var catalogTaskbar = TaskbarConfiguration.CreateDefault().Pin("com.example.default");
var catalog = LauncherProfileManager.CreateDefault(state, DateTimeOffset.UnixEpoch, catalogTaskbar);
var alternateState = state with { Preferences = state.Preferences with { ThemeMode = "light" } };
catalog = LauncherProfileManager.Create(catalog, "work", "Work", alternateState, DateTimeOffset.UnixEpoch);
if (LauncherProfileManager.Validate(catalog).Count != 0)
    throw new InvalidOperationException("A valid two-profile catalog was rejected.");
if (catalog.Profiles.Count != 2 || catalog.ActiveProfileId != "default")
    throw new InvalidOperationException("Creating a profile changed the active profile unexpectedly.");
if (!catalog.Profiles.Single(x => x.Id == "default").Taskbar.PinnedAppIds.Contains("com.example.default"))
    throw new InvalidOperationException("The default profile lost its taskbar pins.");
catalog = LauncherProfileManager.Switch(catalog, "work");
if (catalog.Profiles.Single(x => x.Id == "work").Taskbar.PinnedAppIds.Count != 0)
    throw new InvalidOperationException("A newly created profile inherited another profile's taskbar pins.");
var workTaskbar = TaskbarConfiguration.CreateDefault().Pin("com.example.work");
catalog = LauncherProfileManager.UpdateActiveTaskbarConfiguration(catalog, workTaskbar);
if (!catalog.Profiles.Single(x => x.Id == "work").Taskbar.PinnedAppIds.Contains("com.example.work") ||
    !catalog.Profiles.Single(x => x.Id == "default").Taskbar.PinnedAppIds.Contains("com.example.default"))
    throw new InvalidOperationException("Updating active taskbar preferences contaminated another profile.");
if (LauncherProfileManager.GetActiveState(catalog).Preferences.ThemeMode != "light")
    throw new InvalidOperationException("Switching profiles did not load the selected profile state.");
catalog = LauncherProfileManager.UpdateActiveState(catalog, state);
if (catalog.Profiles.Single(x => x.Id == "default").State.Preferences.ThemeMode != "dark")
    throw new InvalidOperationException("Updating the active profile contaminated another profile.");
catalog = LauncherProfileManager.Rename(catalog, "work", "Work phone");
if (catalog.Profiles.Single(x => x.Id == "work").Name != "Work phone")
    throw new InvalidOperationException("Profile rename was not persisted in the catalog.");
bool duplicateRejected = false;
try { _ = LauncherProfileManager.Create(catalog, "work2", "work phone", state); }
catch (InvalidOperationException) { duplicateRejected = true; }
if (!duplicateRejected) throw new InvalidOperationException("Case-insensitive duplicate profile names were accepted.");
catalog = LauncherProfileManager.Delete(catalog, "work");
if (catalog.ActiveProfileId != "default" || catalog.Profiles.Count != 1)
    throw new InvalidOperationException("Deleting the active profile did not recover to a remaining profile.");
bool lastDeleteRejected = false;
try { _ = LauncherProfileManager.Delete(catalog, "default"); }
catch (InvalidOperationException) { lastDeleteRejected = true; }
if (!lastDeleteRejected) throw new InvalidOperationException("The final profile could be deleted.");
Console.WriteLine("Named profile catalog checks passed: create, switch, independent state, rename, duplicate rejection and safe delete.");

var nullProfilesRejected = LauncherProfileManager.Validate(
    new LauncherProfileCatalog(1, "default", null!));
if (nullProfilesRejected.Count == 0)
    throw new InvalidOperationException("A null profile collection was not rejected safely.");
var nullEntryRejected = LauncherProfileManager.Validate(
    new LauncherProfileCatalog(1, "default", [null!]));
if (nullEntryRejected.Count == 0)
    throw new InvalidOperationException("A null profile entry was not rejected safely.");
bool emptyIdRejected = false;
try { _ = LauncherProfileManager.Create(catalog, "", "Invalid", state); }
catch (ArgumentException) { emptyIdRejected = true; }
if (!emptyIdRejected) throw new InvalidOperationException("An empty profile ID was accepted.");
Console.WriteLine("Corrupt catalog and empty profile ID checks passed.");

// Mobile Fluent Taskbar configuration: capacity, stable pin identity, ordering and quick actions.
var taskbar = TaskbarConfiguration.CreateDefault();
if (taskbar.Capacity != TaskbarPinCapacity.Balanced || taskbar.PinnedAppIds.Count != 0)
    throw new InvalidOperationException("Taskbar defaults are not Balanced with no implicit app pins.");
if (!taskbar.QuickActionIds.SequenceEqual(
    ["internet", "bluetooth", "display-settings", "sound-settings"], StringComparer.Ordinal))
    throw new InvalidOperationException("Taskbar defaults do not include the supported starter quick actions.");
taskbar = taskbar with { QuickActionIds = Array.Empty<string>() };
taskbar = taskbar.Pin("com.example.alpha").Pin("com.example.beta").Pin("com.example.gamma");
if (!taskbar.PinnedAppIds.SequenceEqual(
    ["com.example.alpha", "com.example.beta", "com.example.gamma"], StringComparer.Ordinal))
    throw new InvalidOperationException("Taskbar pin order was not preserved.");
var duplicatePin = taskbar.Pin("com.example.beta");
if (duplicatePin.PinnedAppIds.Count != 3)
    throw new InvalidOperationException("Duplicate taskbar pins were not idempotent.");
taskbar = taskbar.MovePin("com.example.gamma", 0);
if (!taskbar.PinnedAppIds.SequenceEqual(
    ["com.example.gamma", "com.example.alpha", "com.example.beta"], StringComparer.Ordinal))
    throw new InvalidOperationException("Taskbar pin reordering failed.");
taskbar = taskbar.Unpin("com.example.alpha");
if (taskbar.PinnedAppIds.Contains("com.example.alpha", StringComparer.Ordinal))
    throw new InvalidOperationException("Taskbar unpin failed.");
taskbar = taskbar.PinQuickAction("internet").PinQuickAction("sound").PinQuickAction("internet");
if (!taskbar.QuickActionIds.SequenceEqual(["internet", "sound"], StringComparer.Ordinal))
    throw new InvalidOperationException("Taskbar quick-action identity or de-duplication failed.");
taskbar = taskbar.WithCapacity(TaskbarPinCapacity.Expanded)
    .Pin("com.example.delta").Pin("com.example.epsilon").Pin("com.example.zeta");
if (TaskbarConfiguration.Validate(taskbar).Count != 0)
    throw new InvalidOperationException("A valid expanded taskbar configuration was rejected.");
bool capacityReductionRejected = false;
try { _ = taskbar.WithCapacity(TaskbarPinCapacity.Minimal); }
catch (InvalidOperationException) { capacityReductionRejected = true; }
if (!capacityReductionRejected)
    throw new InvalidOperationException("Taskbar capacity reduction did not guard existing pins.");
var invalidTaskbar = taskbar with { PinnedAppIds = ["duplicate", "duplicate"] };
if (TaskbarConfiguration.Validate(invalidTaskbar).Count == 0)
    throw new InvalidOperationException("Duplicate taskbar app IDs were accepted.");
Console.WriteLine("Taskbar configuration checks passed: defaults, identity, capacity, reorder, unpin and quick-action deduplication.");

// Taskbar quick-action capability catalog: conservative public-API classification.
if (TaskbarQuickActionCatalog.Validate().Count != 0)
    throw new InvalidOperationException("Taskbar quick-action catalog metadata is invalid.");
var internetAction = TaskbarQuickActionCatalog.Find("internet")
    ?? throw new InvalidOperationException("Internet quick action is missing.");
if (internetAction.Capability != TaskbarQuickActionCapability.SystemPanel ||
    internetAction.MinimumApiLevel != 29)
    throw new InvalidOperationException("Internet action must use the public Android system panel.");
var flashlightAction = TaskbarQuickActionCatalog.Find("flashlight")
    ?? throw new InvalidOperationException("Flashlight quick action is missing.");
if (flashlightAction.Capability != TaskbarQuickActionCapability.DirectPublicApi ||
    flashlightAction.RequiredPermission != "android.permission.CAMERA")
    throw new InvalidOperationException("Flashlight action must declare public API and camera permission requirements.");
var airplaneAction = TaskbarQuickActionCatalog.Find("airplane-mode")
    ?? throw new InvalidOperationException("Airplane mode destination is missing.");
if (airplaneAction.Capability != TaskbarQuickActionCapability.SettingsDestination)
    throw new InvalidOperationException("Airplane mode must remain a settings destination, not a fake toggle.");
var mobileDataAction = TaskbarQuickActionCatalog.Find("mobile-data")
    ?? throw new InvalidOperationException("Mobile data capability declaration is missing.");
if (mobileDataAction.Capability != TaskbarQuickActionCapability.Unavailable)
    throw new InvalidOperationException("Mobile data must not be presented as a supported direct toggle.");
if (TaskbarQuickActionCatalog.Find("not-a-real-action") is not null ||
    TaskbarQuickActionCatalog.Find(" ") is not null)
    throw new InvalidOperationException("Unknown or blank quick actions should not resolve.");
Console.WriteLine("Taskbar quick-action catalog checks passed: public API, system panel, settings destination and unavailable capability.");

var displayDefaults = TaskbarConfiguration.CreateDefault();
if (displayDefaults.Density != TaskbarDensity.Comfortable || !displayDefaults.ShowAppLabels)
    throw new InvalidOperationException("Taskbar display defaults should be Comfortable with labels enabled.");
displayDefaults = displayDefaults.WithDensity(TaskbarDensity.Compact).WithAppLabels(false);
if (displayDefaults.Density != TaskbarDensity.Compact || displayDefaults.ShowAppLabels)
    throw new InvalidOperationException("Taskbar density or label preferences did not update.");
if (TaskbarConfiguration.Validate(displayDefaults).Count != 0)
    throw new InvalidOperationException("Valid taskbar display preferences were rejected.");
var invalidDensity = displayDefaults with { Density = (TaskbarDensity)999 };
if (TaskbarConfiguration.Validate(invalidDensity).Count == 0)
    throw new InvalidOperationException("Unsupported taskbar density was accepted.");
Console.WriteLine("Taskbar display preference checks passed: density presets, label visibility and invalid values.");

var nullTaskbarProfileRejected = LauncherProfileManager.Validate(
    catalog with
    {
        Profiles = catalog.Profiles.Select(profile => profile with { Taskbar = null! }).ToArray()
    });
if (nullTaskbarProfileRejected.Count == 0)
    throw new InvalidOperationException("A profile with a missing taskbar configuration was accepted.");
var nullTaskbarArchive = Encoding.UTF8.GetString(archive)
    .Replace("\"taskbar\": {", "\"taskbar\": null", StringComparison.Ordinal);
var nullTaskbarImport = LauncherProfileArchiveCodec.Import(Encoding.UTF8.GetBytes(nullTaskbarArchive));
if (nullTaskbarImport.Success || nullTaskbarImport.Errors.Count == 0)
    throw new InvalidOperationException("An archive with a null taskbar configuration was accepted.");
Console.WriteLine("Taskbar backup corruption checks passed: missing profile and archive taskbar settings rejected.");


// Taskbar experience and Workspace settings are isolated per profile and included in backups.
var workspaceDefaults = WorkspaceSectionConfiguration.CreateDefault();
if (WorkspaceSectionConfiguration.Validate(workspaceDefaults).Count != 0)
    throw new InvalidOperationException("Default Workspace section configuration is invalid.");
var profileExperience = TaskbarExperienceProfile.CreateDefault().UseContextualActions();
var profileWorkspace = workspaceDefaults
    .SetVisibility(WorkspaceSectionKind.Calendar, false)
    .SetVisibility(WorkspaceSectionKind.Notes, true)
    .Move(WorkspaceSectionKind.Notes, 0);
var settingsCatalog = LauncherProfileManager.CreateDefault(
    state, DateTimeOffset.UnixEpoch, TaskbarConfiguration.CreateDefault(),
    profileExperience, profileWorkspace);
if (LauncherProfileManager.Validate(settingsCatalog).Count != 0)
    throw new InvalidOperationException("A profile with valid taskbar experience and Workspace settings was rejected.");
var alternateSettings = LauncherProfileManager.Create(
    settingsCatalog, "minimal", "Minimal", state);
settingsCatalog = LauncherProfileManager.Switch(alternateSettings, "default");
settingsCatalog = LauncherProfileManager.UpdateActiveTaskbarExperienceProfile(
    settingsCatalog, TaskbarExperienceProfile.CreateDefault().WithCompactPins(["com.example.mail"]));
settingsCatalog = LauncherProfileManager.UpdateActiveWorkspaceConfiguration(
    settingsCatalog, workspaceDefaults.SetVisibility(WorkspaceSectionKind.Media, false));
if (settingsCatalog.Profiles.Single(profile => profile.Id == "default").TaskbarExperience.Kind !=
    TaskbarExperienceProfileKind.PinnedAppShortcuts)
    throw new InvalidOperationException("Taskbar experience profile changes were not persisted.");
if (settingsCatalog.Profiles.Single(profile => profile.Id == "default").Workspace.Sections
    .Single(section => section.Kind == WorkspaceSectionKind.Media).IsVisible)
    throw new InvalidOperationException("Workspace section visibility was not persisted.");
if (settingsCatalog.Profiles.Single(profile => profile.Id == "minimal").TaskbarExperience.Kind !=
    TaskbarExperienceProfileKind.BalancedAdaptive)
    throw new InvalidOperationException("Changing one profile's taskbar experience contaminated another profile.");
var settingsArchive = LauncherProfileArchiveCodec.Export(
    state, "settings", "Settings", DateTimeOffset.UnixEpoch,
    taskbarExperience: profileExperience, workspace: profileWorkspace);
var settingsImport = LauncherProfileArchiveCodec.Import(settingsArchive);
if (!settingsImport.Success || settingsImport.Document is null ||
    settingsImport.Document.TaskbarExperience.Kind != TaskbarExperienceProfileKind.ContextualActions ||
    !settingsImport.Document.Workspace.Sections.Any(section =>
        section.Kind == WorkspaceSectionKind.Notes && section.IsVisible))
    throw new InvalidOperationException("Taskbar experience or Workspace settings did not survive backup/restore.");
var invalidWorkspaceCatalog = settingsCatalog with
{
    Profiles = settingsCatalog.Profiles.Select(profile => profile.Id == "default"
        ? profile with { Workspace = profileWorkspace with { Sections = [] } }
        : profile).ToArray()
};
if (LauncherProfileManager.Validate(invalidWorkspaceCatalog).Count == 0)
    throw new InvalidOperationException("An invalid Workspace configuration was accepted in a profile.");
Console.WriteLine("Taskbar profile and Workspace settings checks passed: defaults, validation, profile isolation and backup/restore.");


// Home tile geometry: presets, legacy migration defaults and profile archive persistence.
if (HomeTileGeometry.ValidateCatalog().Count != 0)
    throw new InvalidOperationException("The Home tile geometry catalog is invalid.");
if (HomeTileGeometry.FromLegacySize(LauncherTileSize.Compact) != HomeTileGeometryPreset.OneByOne ||
    HomeTileGeometry.FromLegacySize(LauncherTileSize.Standard) != HomeTileGeometryPreset.TwoByTwo ||
    HomeTileGeometry.FromLegacySize(LauncherTileSize.Wide) != HomeTileGeometryPreset.FourByTwo ||
    HomeTileGeometry.FromLegacySize(LauncherTileSize.Large) != HomeTileGeometryPreset.FourByFour)
    throw new InvalidOperationException("Legacy tile sizes did not map to compatible geometry defaults.");
var geometryState = state with
{
    Groups = state.Groups.Select((group, groupIndex) => groupIndex == 0
        ? group with
        {
            Tiles = group.Tiles.Select((tile, tileIndex) => tileIndex == 0
                ? tile with { Geometry = HomeTileGeometryPreset.OneByOne }
                : tile).ToArray()
        }
        : group).ToArray()
};
var geometryArchive = LauncherProfileArchiveCodec.Export(geometryState, "geometry", "Geometry");
var geometryImport = LauncherProfileArchiveCodec.Import(geometryArchive);
if (!geometryImport.Success || geometryImport.Document is null ||
    geometryImport.Document.State.Groups[0].Tiles[0].Geometry != HomeTileGeometryPreset.OneByOne)
    throw new InvalidOperationException("Explicit Home tile geometry did not survive profile backup and restore.");
var legacyJson = System.Text.Json.JsonSerializer.Serialize(state);
var legacyRoundTrip = System.Text.Json.JsonSerializer.Deserialize<LauncherState>(legacyJson);
if (legacyRoundTrip?.Groups[0].Tiles[0].Geometry is not null)
    throw new InvalidOperationException("Legacy tile state unexpectedly acquired an explicit geometry override.");
Console.WriteLine("Home tile geometry checks passed: all presets, legacy mapping and profile archive persistence.");
