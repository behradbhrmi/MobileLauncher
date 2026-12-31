using System.Text.Json;
using Android.App;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Views;
using Android.Views.InputMethods;
using Android.Widget;
using MobileLauncher.Core;
using MobileLauncher.Android.Platform;
using MobileLauncher.Android.Platform.Search;
using MobileLauncher.Android.Presentation;

namespace MobileLauncher.Android;

[Activity(
    Label = "Metro Fluent",
    MainLauncher = true,
    Exported = true,
    LaunchMode = global::Android.Content.PM.LaunchMode.SingleTask)]
[IntentFilter(
    new[] { global::Android.Content.Intent.ActionMain },
    Categories = new[] { global::Android.Content.Intent.CategoryHome, global::Android.Content.Intent.CategoryDefault })]
public sealed class MainActivity : Activity
{
    private const string PreferencesName = "launcher-preferences";
    private const string StateKey = "launcher-state-v1";
    private const string ProfileCatalogKey = "launcher-profile-catalog-v1";
    private LauncherProfileCatalog? _profileCatalog;
    private Color _canvas = Color.ParseColor("#101820");
    private Color _surface = Color.ParseColor("#1B2A38");
    private Color _primary = Color.ParseColor("#F4F7FA");
    private Color _muted = Color.ParseColor("#A9BAC8");
    private Color _accent = Color.ParseColor("#35B8B0");
    private InstalledAppCatalog? _appCatalog;
    private Task<IReadOnlyList<InstalledApp>>? _appCatalogWarmupTask;
    private SearchCoordinator? _searchCoordinator;
    private CancellationTokenSource? _searchCancellation;
    private LinearLayout? _root;
    private LinearLayout? _contentHost;
    private EditText? _searchInput;
    private LauncherState _state = CreateInitialState();
    private string _screen = "home";
    private string _searchQuery = string.Empty;
    private SearchCategory? _searchGroup;
    private int _searchGroupOffset;
    private bool _searchGroupHasMore = true;
    private IReadOnlyList<SearchResult> _lastSearchResults = Array.Empty<SearchResult>();
    private bool _lightTheme;
    private ExperiencePackTokens _experiencePack = ExperiencePackTokens.Resolve("metro-fluent");
    private bool _editMode;
    private bool _appsGridView = true;
    private bool _taskbarExpanded;
    private bool _taskbarPeek;
    private List<string> _taskbarPinnedPackages = [];
    private const string TaskbarPinsKey = "taskbar-pinned-apps-v1";
    private const string TaskbarCapacityKey = "taskbar-pin-capacity-v1";
    private const string TaskbarDensityKey = "taskbar-density-v1";
    private const string TaskbarLabelsKey = "taskbar-show-labels-v1";
    private const string TaskbarQuickActionsKey = "taskbar-quick-actions-v1";
    private List<string> _taskbarQuickActionIds = ["internet", "bluetooth", "display-settings", "sound-settings"];
    private int _taskbarPinCapacity = 8;
    private bool _taskbarCompactDensity;
    private bool _taskbarShowLabels = true;
    private TaskbarExperienceProfile _taskbarExperience = TaskbarExperienceProfile.CreateDefault();
    private WorkspaceSectionConfiguration _workspaceConfiguration = WorkspaceSectionConfiguration.CreateDefault();

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        RequestWindowFeature(WindowFeatures.NoTitle);
        base.OnCreate(savedInstanceState);
        var preferences = GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private);
        _lightTheme = preferences?.GetBoolean("light-theme", false) ?? false;
        _appsGridView = preferences?.GetBoolean("apps-grid-view", true) ?? true;
        _taskbarPinCapacity = preferences?.GetInt(TaskbarCapacityKey, 8) ?? 8;
        if (_taskbarPinCapacity is not (4 or 6 or 8 or 12)) _taskbarPinCapacity = 8;
        _taskbarCompactDensity = StringComparer.Ordinal.Equals(
            preferences?.GetString(TaskbarDensityKey, "comfortable"), "compact");
        _taskbarShowLabels = preferences?.GetBoolean(TaskbarLabelsKey, true) ?? true;
        LoadTaskbarQuickActions(preferences);
        LoadTaskbarPins(preferences);
        _appCatalog = new InstalledAppCatalog(PackageManager!);
        _searchCoordinator = new SearchCoordinator([
            new InstalledAppsSearchProvider(_appCatalog),
            new LauncherHomeSearchProvider(() => _state),
            new MediaStoreSearchProvider(ContentResolver!, SearchCategory.Photos,
                () => HasMediaPermission(SearchCategory.Photos)),
            new MediaStoreSearchProvider(ContentResolver!, SearchCategory.Videos,
                () => HasMediaPermission(SearchCategory.Videos)),
            new MediaStoreSearchProvider(ContentResolver!, SearchCategory.Audio,
                () => HasMediaPermission(SearchCategory.Audio)),
            new ContactsSearchProvider(ContentResolver!, HasContactsPermission),
            new CalendarSearchProvider(ContentResolver!, HasCalendarPermission),
            new DocumentsTreeSearchProvider(ContentResolver!, GetSelectedDocumentTree),
            new AndroidSettingsSearchProvider(),
            new ExplicitWebSearchProvider()
        ]);
        LoadState();
        ApplyThemeColors();
        ApplySystemBars();

        _root = new LinearLayout(this) { Orientation = Orientation.Vertical };
        _root.SetBackgroundColor(_canvas);
        _contentHost = new LinearLayout(this) { Orientation = Orientation.Vertical };
        _root.AddView(_contentHost, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, 0, 1));
        _root.AddView(CreateDock(), new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, GetDockHeightPx()));
        SetContentView(_root);
        ShowScreen("home");
    }

    protected override void OnResume()
    {
        base.OnResume();
        _appCatalog?.Refresh();
        _appCatalogWarmupTask = null;
        _ = WarmAppCatalogAsync();
        if (_screen is "home" or "search") ShowScreen(_screen);
    }

    private async Task WarmAppCatalogAsync()
    {
        var catalog = _appCatalog;
        if (catalog is null) return;
        var timer = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var task = _appCatalogWarmupTask ??= catalog.GetSnapshotAsync();
            var installed = await task;
            if (IsFinishing || IsDestroyed) return;
            PruneTaskbarPins(installed);
            global::Android.Util.Log.Info("ML.Performance",
                $"app_catalog_warmup_ms={timer.ElapsedMilliseconds} app_count={installed.Count}");
            if (_screen == "apps") ShowScreen("apps");
        }
        catch (Exception ex)
        {
            global::Android.Util.Log.Warn("ML.Performance",
                $"app_catalog_warmup_failed type={ex.GetType().Name}");
        }
    }

    protected override void OnActivityResult(
        int requestCode,
        global::Android.App.Result resultCode,
        global::Android.Content.Intent? data)
    {
        base.OnActivityResult(requestCode, resultCode, data);
        if (resultCode != global::Android.App.Result.Ok || data?.Data is null)
            return;

        try
        {
            if (requestCode == 4203)
            {
                var flags = data.Flags & (global::Android.Content.ActivityFlags.GrantReadUriPermission | global::Android.Content.ActivityFlags.GrantWriteUriPermission);
                ContentResolver?.TakePersistableUriPermission(data.Data, flags);
                GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private)
                    ?.Edit()?.PutString("search-document-tree-uri", data.Data.ToString())?.Commit();
                Toast.MakeText(this, "Document folder added to Search.", ToastLength.Short)?.Show();
                ShowScreen("search");
            }
            else if (requestCode == 4201)
            {
                var activeProfile = _profileCatalog?.Profiles.FirstOrDefault(x => StringComparer.Ordinal.Equals(x.Id, _profileCatalog.ActiveProfileId));
                var archive = LauncherProfileArchiveCodec.Export(_state,
                    activeProfile?.Id ?? "default", activeProfile?.Name ?? "Default",
                    taskbar: GetTaskbarConfiguration(),
                    taskbarExperience: activeProfile?.TaskbarExperience ?? _taskbarExperience,
                    workspace: activeProfile?.Workspace ?? _workspaceConfiguration);
                using var output = ContentResolver?.OpenOutputStream(data.Data);
                if (output is null) throw new IOException("The selected destination could not be opened.");
                output.Write(archive, 0, archive.Length);
                Toast.MakeText(this, "Launcher profile exported.", ToastLength.Short)?.Show();
            }
            else if (requestCode == 4202)
            {
                using var input = ContentResolver?.OpenInputStream(data.Data);
                if (input is null) throw new IOException("The selected profile could not be opened.");
                using var memory = new MemoryStream();
                var buffer = new byte[81920];
                int read;
                while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    if (memory.Length + read > 5 * 1024 * 1024)
                        throw new IOException("The profile file is larger than the supported 5 MB limit.");
                    memory.Write(buffer, 0, read);
                }

                var imported = LauncherProfileArchiveCodec.Import(memory.ToArray());
                if (!imported.Success || imported.Document is null)
                {
                    Toast.MakeText(this, imported.Errors.FirstOrDefault() ?? "This profile file is invalid.", ToastLength.Long)?.Show();
                    return;
                }

                var importedState = imported.Document.State;
                new AlertDialog.Builder(this)
                    .SetTitle("Restore launcher profile?")
                    .SetMessage("This replaces the current Home layout, experience and taskbar configuration with the selected backup.")
                    .SetPositiveButton("Restore", (_, _) =>
                    {
                        _state = importedState;
                        ApplyTaskbarConfiguration(imported.Document.Taskbar);
                        _taskbarExperience = imported.Document.TaskbarExperience;
                        _workspaceConfiguration = imported.Document.Workspace;
                        if (_profileCatalog is null)
                            _profileCatalog = LauncherProfileManager.CreateDefault(
                                _state, taskbar: GetTaskbarConfiguration(),
                taskbarExperience: _taskbarExperience, workspace: _workspaceConfiguration);
                        else
                            _profileCatalog = LauncherProfileManager.UpdateActiveTaskbarConfiguration(
                                _profileCatalog, GetTaskbarConfiguration());
                        _profileCatalog = LauncherProfileManager.UpdateActiveTaskbarExperienceProfile(
                            _profileCatalog, _taskbarExperience);
                        _profileCatalog = LauncherProfileManager.UpdateActiveWorkspaceConfiguration(
                            _profileCatalog, _workspaceConfiguration);
                        _lightTheme = StringComparer.OrdinalIgnoreCase.Equals(_state.Preferences.ThemeMode, "light");
                        GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private)
                            ?.Edit()?.PutBoolean("light-theme", _lightTheme)?.Apply();
                        SaveState();
                        ApplyThemeColors();
                        ApplySystemBars();
                        ShowScreen("home");
                        Toast.MakeText(this, "Launcher profile restored.", ToastLength.Short)?.Show();
                    })
                    .SetNegativeButton("Cancel", (_, _) => { })
                    .Show();
            }
        }
        catch (Exception)
        {
            Toast.MakeText(this, "The profile file could not be read or written.", ToastLength.Long)?.Show();
        }
    }

    private void ExportProfile()
    {
        var intent = new global::Android.Content.Intent(global::Android.Content.Intent.ActionCreateDocument);
        intent.AddCategory(global::Android.Content.Intent.CategoryOpenable);
        intent.SetType("application/json");
        intent.PutExtra(global::Android.Content.Intent.ExtraTitle, "MetroFluent-Profile.json");
        StartActivityForResult(intent, 4201);
    }

    private void RestoreProfile()
    {
        var intent = new global::Android.Content.Intent(global::Android.Content.Intent.ActionOpenDocument);
        intent.AddCategory(global::Android.Content.Intent.CategoryOpenable);
        intent.SetType("application/json");
        StartActivityForResult(intent, 4202);
    }

    public override void OnRequestPermissionsResult(
        int requestCode,
        string[] permissions,
        global::Android.Content.PM.Permission[] grantResults)
    {
        base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        if ((requestCode is 4102 or 4103 or 4104) && _screen == "search")
            ShowScreen("search");
    }

    private bool HasMediaPermission(SearchCategory category)
    {
        var permission = (int)Build.VERSION.SdkInt >= 33
            ? category switch
            {
                SearchCategory.Photos => global::Android.Manifest.Permission.ReadMediaImages,
                SearchCategory.Videos => global::Android.Manifest.Permission.ReadMediaVideo,
                SearchCategory.Audio => global::Android.Manifest.Permission.ReadMediaAudio,
                _ => global::Android.Manifest.Permission.ReadExternalStorage
            }
            : global::Android.Manifest.Permission.ReadExternalStorage;

        if (CheckSelfPermission(permission) == global::Android.Content.PM.Permission.Granted)
            return true;

        // Android 14+ may grant access only to user-selected photos and videos.
        return category is SearchCategory.Photos or SearchCategory.Videos
            && (int)Build.VERSION.SdkInt >= 34
            && CheckSelfPermission(global::Android.Manifest.Permission.ReadMediaVisualUserSelected)
                == global::Android.Content.PM.Permission.Granted;
    }

    private global::Android.Net.Uri? GetSelectedDocumentTree()
    {
        var value = GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private)
            ?.GetString("search-document-tree-uri", null);
        return string.IsNullOrWhiteSpace(value) ? null : global::Android.Net.Uri.Parse(value);
    }

    private void ChooseDocumentFolder()
    {
        var intent = new global::Android.Content.Intent(global::Android.Content.Intent.ActionOpenDocumentTree);
        intent.AddFlags(global::Android.Content.ActivityFlags.GrantReadUriPermission |
            global::Android.Content.ActivityFlags.GrantPersistableUriPermission);
        StartActivityForResult(intent, 4203);
    }

    private bool HasContactsPermission() =>
        CheckSelfPermission(global::Android.Manifest.Permission.ReadContacts)
            == global::Android.Content.PM.Permission.Granted;

    private bool HasCalendarPermission() =>
        CheckSelfPermission(global::Android.Manifest.Permission.ReadCalendar)
            == global::Android.Content.PM.Permission.Granted;

    private void RequestContactsSearchPermission() =>
        RequestPermissions([global::Android.Manifest.Permission.ReadContacts], 4103);

    private void RequestCalendarSearchPermission() =>
        RequestPermissions([global::Android.Manifest.Permission.ReadCalendar], 4104);

    private void RequestMediaSearchPermissions()
    {
        var permissions = (int)Build.VERSION.SdkInt >= 34
            ? new[]
            {
                global::Android.Manifest.Permission.ReadMediaImages,
                global::Android.Manifest.Permission.ReadMediaVideo,
                global::Android.Manifest.Permission.ReadMediaAudio,
                global::Android.Manifest.Permission.ReadMediaVisualUserSelected
            }
            : (int)Build.VERSION.SdkInt >= 33
                ? new[]
                {
                    global::Android.Manifest.Permission.ReadMediaImages,
                    global::Android.Manifest.Permission.ReadMediaVideo,
                    global::Android.Manifest.Permission.ReadMediaAudio
                }
                : new[] { global::Android.Manifest.Permission.ReadExternalStorage };
        RequestPermissions(permissions, 4102);
    }

    public override void OnBackPressed()
    {
        if (_taskbarExpanded || _taskbarPeek)
        {
            _taskbarExpanded = false;
            _taskbarPeek = false;
            RefreshDock();
            return;
        }
        if (_editMode)
        {
            _editMode = false;
            ShowScreen("home");
            return;
        }
        if (_screen != "home")
        {
            ShowScreen("home");
            return;
        }
        base.OnBackPressed();
    }

    private static LauncherState CreateInitialState() => new(
        1,
        [
            new LauncherGroup("favorites", "At a glance", 0,
            [
                new LauncherTile("clock", "favorites", 0, LauncherTileSize.Standard,
                    "Time", "Local time and date", "◷", new TileContentReference("system", "clock")),
                new LauncherTile("battery", "favorites", 1, LauncherTileSize.Standard,
                    "Battery", "Device charge level", "▰", new TileContentReference("system", "battery"))
            ])
        ],
        new LauncherPreferences("metro-fluent", "dark", "balanced", "canvas"));

    private void LoadState()
    {
        var preferences = GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private);
        var raw = preferences?.GetString(StateKey, null);
        if (!string.IsNullOrWhiteSpace(raw))
        {
            try
            {
                var restored = JsonSerializer.Deserialize<LauncherState>(raw);
                if (restored is not null && LauncherStateValidator.Validate(restored).Count == 0)
                    _state = restored;
            }
            catch (JsonException)
            {
                Toast.MakeText(this, "Saved Home layout could not be read; your default layout is available.", ToastLength.Long)?.Show();
            }
        }

        var catalogJson = preferences?.GetString(ProfileCatalogKey, null);
        if (!string.IsNullOrWhiteSpace(catalogJson))
        {
            try
            {
                var catalog = JsonSerializer.Deserialize<LauncherProfileCatalog>(catalogJson);
                if (catalog is not null && LauncherProfileManager.Validate(catalog).Count == 0)
                {
                    _profileCatalog = catalog;
                    _state = LauncherProfileManager.GetActiveState(catalog);
                    var activeProfile = catalog.Profiles.First(profile =>
                        StringComparer.Ordinal.Equals(profile.Id, catalog.ActiveProfileId));
                    _taskbarExperience = activeProfile.TaskbarExperience ?? TaskbarExperienceProfile.CreateDefault();
                    _workspaceConfiguration = activeProfile.Workspace ?? WorkspaceSectionConfiguration.CreateDefault();
                    var defaultTaskbar = TaskbarConfiguration.CreateDefault();
                    var hasLegacyTaskbarPreferences = preferences is not null &&
                        (preferences.Contains(TaskbarPinsKey) || preferences.Contains(TaskbarCapacityKey) ||
                         preferences.Contains(TaskbarDensityKey) || preferences.Contains(TaskbarLabelsKey) ||
                         preferences.Contains(TaskbarQuickActionsKey));
                    var activeTaskbarIsDefault =
                        activeProfile.Taskbar.Capacity == defaultTaskbar.Capacity &&
                        activeProfile.Taskbar.PinnedAppIds.Count == 0 &&
                        activeProfile.Taskbar.QuickActionIds.SequenceEqual(defaultTaskbar.QuickActionIds, StringComparer.Ordinal) &&
                        activeProfile.Taskbar.Density == defaultTaskbar.Density &&
                        activeProfile.Taskbar.ShowAppLabels == defaultTaskbar.ShowAppLabels;
                    if (hasLegacyTaskbarPreferences && activeTaskbarIsDefault)
                    {
                        _profileCatalog = LauncherProfileManager.UpdateActiveTaskbarConfiguration(
                            _profileCatalog, GetTaskbarConfiguration());
                        PersistProfileCatalog();
                    }
                    else
                    {
                        ApplyTaskbarConfiguration(activeProfile.Taskbar);
                    }
                    return;
                }
            }
            catch (JsonException) { }
            Toast.MakeText(this, "Saved profiles could not be read. Your current Home layout is preserved.", ToastLength.Long)?.Show();
        }

        // One-time migration: preserve the existing single-profile state as Default.
        _profileCatalog = LauncherProfileManager.CreateDefault(
            _state, taskbar: GetTaskbarConfiguration(),
            taskbarExperience: _taskbarExperience, workspace: _workspaceConfiguration);
        PersistProfileCatalog();
    }

    private void SaveState()
    {
        if (_profileCatalog is null)
            _profileCatalog = LauncherProfileManager.CreateDefault(
                _state, taskbar: GetTaskbarConfiguration(),
                taskbarExperience: _taskbarExperience, workspace: _workspaceConfiguration);
        else
        {
            _profileCatalog = LauncherProfileManager.UpdateActiveState(_profileCatalog, _state);
            _profileCatalog = LauncherProfileManager.UpdateActiveTaskbarConfiguration(
                _profileCatalog, GetTaskbarConfiguration());
            _profileCatalog = LauncherProfileManager.UpdateActiveTaskbarExperienceProfile(
                _profileCatalog, _taskbarExperience);
            _profileCatalog = LauncherProfileManager.UpdateActiveWorkspaceConfiguration(
                _profileCatalog, _workspaceConfiguration);
        }
        PersistProfileCatalog();
    }

    private TaskbarConfiguration GetTaskbarConfiguration() =>
        new(TaskbarConfiguration.CurrentSchemaVersion,
            (TaskbarPinCapacity)_taskbarPinCapacity,
            _taskbarPinnedPackages.ToArray(),
            _taskbarQuickActionIds.ToArray())
        {
            Density = _taskbarCompactDensity ? TaskbarDensity.Compact : TaskbarDensity.Comfortable,
            ShowAppLabels = _taskbarShowLabels
        };

    private void ApplyTaskbarConfiguration(TaskbarConfiguration configuration)
    {
        var errors = TaskbarConfiguration.Validate(configuration);
        if (errors.Count != 0)
            throw new ArgumentException("Invalid taskbar profile: " + string.Join(" ", errors));

        _taskbarPinCapacity = (int)configuration.Capacity;
        _taskbarPinnedPackages = configuration.PinnedAppIds.ToList();
        _taskbarQuickActionIds = configuration.QuickActionIds.ToList();
        _taskbarCompactDensity = configuration.Density == TaskbarDensity.Compact;
        _taskbarShowLabels = configuration.ShowAppLabels;
        _taskbarExpanded = false;
        _taskbarPeek = false;

        GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private)
            ?.Edit()
            ?.PutString(TaskbarPinsKey, JsonSerializer.Serialize(_taskbarPinnedPackages))
            ?.PutInt(TaskbarCapacityKey, _taskbarPinCapacity)
            ?.PutString(TaskbarDensityKey, _taskbarCompactDensity ? "compact" : "comfortable")
            ?.PutBoolean(TaskbarLabelsKey, _taskbarShowLabels)
            ?.PutString(TaskbarQuickActionsKey, JsonSerializer.Serialize(_taskbarQuickActionIds))
            ?.Commit();
    }

    private void PersistTaskbarProfile()
    {
        if (_profileCatalog is null) return;
        _profileCatalog = LauncherProfileManager.UpdateActiveTaskbarConfiguration(
            _profileCatalog, GetTaskbarConfiguration());
        _profileCatalog = LauncherProfileManager.UpdateActiveTaskbarExperienceProfile(
            _profileCatalog, _taskbarExperience);
        _profileCatalog = LauncherProfileManager.UpdateActiveWorkspaceConfiguration(
            _profileCatalog, _workspaceConfiguration);
        PersistProfileCatalog();
    }

    private void PersistProfileCatalog()
    {
        if (_profileCatalog is null) return;
        var preferences = GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private);
        var editor = preferences?.Edit();
        editor?.PutString(ProfileCatalogKey, JsonSerializer.Serialize(_profileCatalog));
        editor?.PutString(StateKey, JsonSerializer.Serialize(_state));
        editor?.Commit();
    }

    private void RenderProfiles(LinearLayout body)
    {
        AddText(body, "PROFILES", 12, _accent, true, 0, 8);
        AddText(body, "Your launcher, your setups.", 27, _primary, true, 0, 10);
        AddText(body, "Each profile keeps its own Home layout, appearance, pinned apps and quick actions. Switching never merges or overwrites another profile.", 13, _muted, false, 0, 18);
        var actions = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        AddSmallButton(actions, "New profile", CreateProfileDialog);
        AddSmallButton(actions, "Back", () => ShowScreen("customize"));
        body.AddView(actions, MatchWrap(bottom: 14));

        if (_profileCatalog is null) return;
        foreach (var profile in _profileCatalog.Profiles)
        {
            var isActive = StringComparer.Ordinal.Equals(profile.Id, _profileCatalog.ActiveProfileId);
            var row = new LinearLayout(this)
            {
                Orientation = Orientation.Vertical,
                Background = RoundedSurface(_surface, 14)
            };
            row.SetPadding(Dp(14), Dp(12), Dp(14), Dp(12));
            AddText(row, profile.Name + (isActive ? "  ·  ACTIVE" : ""), 16, isActive ? _accent : _primary, true, 0, 4);
            AddText(row, $"{profile.State.Groups.Sum(x => x.Tiles.Count)} tiles · {profile.Taskbar.PinnedAppIds.Count} taskbar pins · Updated {profile.UpdatedAtUtc.ToLocalTime():g}", 12, _muted, false, 0, 8);
            var rowActions = new LinearLayout(this) { Orientation = Orientation.Horizontal };
            if (!isActive) AddSmallButton(rowActions, "Switch", () => SwitchProfile(profile.Id));
            AddSmallButton(rowActions, "Rename", () => RenameProfileDialog(profile.Id));
            AddSmallButton(rowActions, "Delete", () => ConfirmDeleteProfile(profile.Id));
            row.AddView(rowActions, MatchWrap());
            body.AddView(row, MatchWrap(bottom: 10));
        }
    }

    private void CreateProfileDialog()
    {
        var input = new EditText(this) { Hint = "Profile name", InputType = global::Android.Text.InputTypes.ClassText };
        input.SetPadding(Dp(16), Dp(10), Dp(16), Dp(10));
        new AlertDialog.Builder(this).SetTitle("Create profile")
            .SetMessage("A copy of your current Home layout, appearance, taskbar pins and quick actions will be saved.")
            .SetView(input)
            .SetPositiveButton("Create", (_, _) =>
            {
                try
                {
                    var name = input.Text ?? "";
                    var id = Guid.NewGuid().ToString("N");
                    _profileCatalog = LauncherProfileManager.Create(
                        _profileCatalog!, id, name, _state, taskbar: GetTaskbarConfiguration(),
                        taskbarExperience: _taskbarExperience, workspace: _workspaceConfiguration);
                    PersistProfileCatalog();
                    ShowScreen("profiles");
                }
                catch (Exception ex) { Toast.MakeText(this, ex.Message, ToastLength.Long)?.Show(); }
            })
            .SetNegativeButton("Cancel", (_, _) => { }).Show();
    }

    private void RenameProfileDialog(string profileId)
    {
        var current = _profileCatalog?.Profiles.FirstOrDefault(x => x.Id == profileId);
        if (current is null) return;
        var input = new EditText(this) { Text = current.Name, InputType = global::Android.Text.InputTypes.ClassText };
        input.SetPadding(Dp(16), Dp(10), Dp(16), Dp(10));
        new AlertDialog.Builder(this).SetTitle("Rename profile").SetView(input)
            .SetPositiveButton("Save", (_, _) =>
            {
                try
                {
                    _profileCatalog = LauncherProfileManager.Rename(_profileCatalog!, profileId, input.Text ?? "");
                    PersistProfileCatalog();
                    ShowScreen("profiles");
                }
                catch (Exception ex) { Toast.MakeText(this, ex.Message, ToastLength.Long)?.Show(); }
            })
            .SetNegativeButton("Cancel", (_, _) => { }).Show();
    }

    private void SwitchProfile(string profileId)
    {
        try
        {
            _profileCatalog = LauncherProfileManager.Switch(_profileCatalog!, profileId);
            _state = LauncherProfileManager.GetActiveState(_profileCatalog);
            var selectedProfile = _profileCatalog.Profiles.First(profile =>
                StringComparer.Ordinal.Equals(profile.Id, _profileCatalog.ActiveProfileId));
            ApplyTaskbarConfiguration(selectedProfile.Taskbar);
            _taskbarExperience = selectedProfile.TaskbarExperience;
            _workspaceConfiguration = selectedProfile.Workspace;
            _lightTheme = StringComparer.OrdinalIgnoreCase.Equals(_state.Preferences.ThemeMode, "light");
            GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private)
                ?.Edit()?.PutBoolean("light-theme", _lightTheme)?.Commit();
            PersistProfileCatalog();
            ApplyThemeColors();
            ApplySystemBars();
            ShowScreen("home");
            Toast.MakeText(this, "Profile switched.", ToastLength.Short)?.Show();
        }
        catch (Exception ex) { Toast.MakeText(this, ex.Message, ToastLength.Long)?.Show(); }
    }

    private void ConfirmDeleteProfile(string profileId)
    {
        var profile = _profileCatalog?.Profiles.FirstOrDefault(x => x.Id == profileId);
        if (profile is null) return;
        new AlertDialog.Builder(this).SetTitle("Delete profile?")
            .SetMessage($"Delete “{profile.Name}”? Its saved Home layout and taskbar settings will be removed.")
            .SetPositiveButton("Delete", (_, _) =>
            {
                try
                {
                    var wasActive = StringComparer.Ordinal.Equals(_profileCatalog!.ActiveProfileId, profileId);
                    _profileCatalog = LauncherProfileManager.Delete(_profileCatalog, profileId);
                    if (wasActive)
                    {
                        _state = LauncherProfileManager.GetActiveState(_profileCatalog);
                        var selectedProfile = _profileCatalog.Profiles.First(profile =>
                            StringComparer.Ordinal.Equals(profile.Id, _profileCatalog.ActiveProfileId));
                        ApplyTaskbarConfiguration(selectedProfile.Taskbar);
                        _taskbarExperience = selectedProfile.TaskbarExperience;
                        _workspaceConfiguration = selectedProfile.Workspace;
                        _lightTheme = StringComparer.OrdinalIgnoreCase.Equals(_state.Preferences.ThemeMode, "light");
                        ApplyThemeColors();
                        ApplySystemBars();
                    }
                    PersistProfileCatalog();
                    ShowScreen("profiles");
                }
                catch (Exception ex) { Toast.MakeText(this, ex.Message, ToastLength.Long)?.Show(); }
            })
            .SetNegativeButton("Cancel", (_, _) => { }).Show();
    }

    private void ApplyThemeColors()
    {
        _experiencePack = ExperiencePackTokens.Resolve(_state.Preferences.ExperiencePackId);
        _canvas = _experiencePack.Canvas(_lightTheme);
        _surface = _experiencePack.Surface(_lightTheme);
        _primary = Color.ParseColor(_lightTheme ? "#17232D" : "#F4F7FA");
        _muted = Color.ParseColor(_lightTheme ? "#526575" : "#A9BAC8");
        _accent = _experiencePack.Accent(_lightTheme);
    }

    private void ApplySystemBars()
    {
        var window = Window;
        if (window is null) return;

        window.SetStatusBarColor(_canvas);
        window.SetNavigationBarColor(_canvas);

        var decor = window.DecorView;
        if (decor is null) return;

        var lightFlags = SystemUiFlags.LightStatusBar;
        if ((int)Build.VERSION.SdkInt >= 26)
            lightFlags |= SystemUiFlags.LightNavigationBar;

        // Light system bars need dark glyphs; dark surfaces retain the platform's light glyphs.
        decor.SystemUiVisibility = _lightTheme
            ? (StatusBarVisibility)lightFlags
            : StatusBarVisibility.Visible;
    }

    private void ShowScreen(string screen)
    {
        var renderTimer = System.Diagnostics.Stopwatch.StartNew();
        _screen = screen;
        _searchCancellation?.Cancel();
        _searchCancellation?.Dispose();
        _searchCancellation = null;
        _searchInput = null;
        if (_contentHost is null) return;
        if (_root is not null)
            RefreshDock();
        _contentHost.RemoveAllViews();
        _contentHost.SetBackgroundColor(_canvas);

        var scroll = new ScrollView(this) { FillViewport = true };
        var body = new LinearLayout(this) { Orientation = Orientation.Vertical };
        // Reserve enough scroll space for the expanded workspace so the final controls
        // on Home, Search, Apps and Customize can always be brought above the dock.
        var gutter = Dp(_experiencePack.ScreenGutterDp);
        var dockClearance = 24;
        body.SetPadding(gutter, Dp(14), gutter, Dp(dockClearance));
        body.SetBackgroundColor(_canvas);
        scroll.AddView(body);
        _contentHost.AddView(scroll, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));

        switch (screen)
        {
            case "home": RenderHome(body); break;
            case "search": RenderSearch(body); break;
            case "search-group": RenderSearchGroup(body); break;
            case "apps": RenderApps(body); break;
            case "customize": RenderCustomize(body); break;
            case "profiles": RenderProfiles(body); break;
            default: RenderHome(body); break;
        }
        global::Android.Util.Log.Info("ML.Performance",
            $"screen_render screen={screen} elapsed_ms={renderTimer.ElapsedMilliseconds}");
    }

    private void RenderHome(LinearLayout body)
    {
        AddText(body, DateTime.Now.ToString("dddd, MMMM d").ToUpperInvariant(),
            10, _accent, true, 0, 12);

        var search = CreateHomeSearchEntry();
        search.Click += (_, _) => ShowScreen("search");
        body.AddView(search, MatchFixed(52, bottom: 10));

        foreach (var group in _state.Groups.OrderBy(x => x.Order))
        {
            var header = new LinearLayout(this) { Orientation = Orientation.Horizontal };
            header.SetGravity(GravityFlags.CenterVertical);
            var marker = new View(this);
            marker.SetBackgroundColor(_accent);
            header.AddView(marker, new LinearLayout.LayoutParams(Dp(3), Dp(16)) { RightMargin = Dp(9) });
            var groupTitle = new TextView(this)
            {
                Text = group.Title.ToUpperInvariant(),
                TextSize = 12,
                Typeface = Typeface.DefaultBold
            };
            groupTitle.SetTextColor(_muted);
            header.AddView(groupTitle, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1));
            var groupCount = new TextView(this)
            {
                Text = $"{group.Tiles.Count} {(group.Tiles.Count == 1 ? "TILE" : "TILES")}",
                TextSize = 10,
                Gravity = GravityFlags.CenterVertical
            };
            groupCount.SetTextColor(_muted);
            header.AddView(groupCount, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent));
            var addToGroup = new TextView(this)
            {
                Text = "+",
                TextSize = 23,
                Gravity = GravityFlags.Center,
                Clickable = true,
                Focusable = true,
                ContentDescription = "Add app to " + group.Title
            };
            addToGroup.SetTextColor(_accent);
            addToGroup.Background = RoundedSurface(_surface, 14);
            addToGroup.Click += (_, _) => ShowAppPicker(group.Id);
            header.AddView(addToGroup, new LinearLayout.LayoutParams(Dp(48), Dp(48))
            { LeftMargin = Dp(8) });
            body.AddView(header, MatchWrap(top: 5, bottom: 7));

            if (group.Tiles.Count == 0)
            {
                var empty = CreateActionSurface("+", "Pin your first app", "Build a Start screen that is yours");
                empty.Click += (_, _) => ShowAppPicker(group.Id);
                body.AddView(empty, MatchWrap(bottom: 10));
            }
            else
            {
                RenderTileGrid(body, group.Tiles);
            }
        }

        var homeTileCount = _state.Groups.Sum(group => group.Tiles.Count);
        if (!_editMode && homeTileCount < 4)
        {
            var addTile = CreateActionSurface("+", "Add to Home", "Pin apps and build your Start canvas");
            addTile.Click += (_, _) => ShowAppPicker(_state.Groups.OrderBy(x => x.Order).First().Id);
            body.AddView(addTile, MatchWrap(top: 6, bottom: 8));
        }

        if (_editMode)
        {
            var actions = new LinearLayout(this) { Orientation = Orientation.Horizontal };
            AddSmallButton(actions, "Add apps", ShowGroupPickerForAddingApps);
            AddSmallButton(actions, "New group", CreateGroup);
            AddSmallButton(actions, "Done", () => { _editMode = false; ShowScreen("home"); });
            AddText(body, "Long-press a tile, then drag it onto another tile to change its position.", 12, _muted, false, 12, 0);
            body.AddView(actions, MatchWrap(top: 8));
        }

    }

    private int GetHomeTileColumnCount()
    {
        var density = Resources?.DisplayMetrics?.Density ?? 1f;
        var widthDp = (Resources?.DisplayMetrics?.WidthPixels ?? 0) / density;
        return widthDp >= 840 ? 4 : widthDp >= 600 ? 3 : 2;
    }

    private void RenderTileGrid(LinearLayout body, IReadOnlyList<LauncherTile> source)
    {
        var tiles = source.OrderBy(x => x.Order).ToArray();
        var columns = GetHomeTileColumnCount();
        var tileGap = GetTileGapDp();
        var index = 0;
        while (index < tiles.Length)
        {
            var geometry = HomeTileGeometry.Get(
                tiles[index].Geometry ?? HomeTileGeometry.FromLegacySize(tiles[index].Size));
            var span = Math.Min(columns, geometry.Columns);
            if (span >= columns)
            {
                body.AddView(CreateTile(tiles[index]), MatchWrap(bottom: tileGap));
                index++;
                continue;
            }

            var row = new LinearLayout(this) { Orientation = Orientation.Horizontal };
            row.SetGravity(GravityFlags.Top);
            var usedColumns = 0;
            while (index < tiles.Length && usedColumns < columns)
            {
                var nextGeometry = HomeTileGeometry.Get(
                    tiles[index].Geometry ?? HomeTileGeometry.FromLegacySize(tiles[index].Size));
                var nextSpan = Math.Min(columns, nextGeometry.Columns);
                if (nextSpan >= columns || usedColumns + nextSpan > columns)
                    break;

                if (usedColumns > 0)
                    row.AddView(new View(this), new LinearLayout.LayoutParams(Dp(tileGap), Dp(1)));
                row.AddView(CreateTile(tiles[index]), new LinearLayout.LayoutParams(
                    0, ViewGroup.LayoutParams.WrapContent, nextSpan));
                usedColumns += nextSpan;
                index++;
            }

            if (usedColumns == 0)
            {
                body.AddView(CreateTile(tiles[index]), MatchWrap(bottom: tileGap));
                index++;
                continue;
            }

            if (usedColumns < columns)
                row.AddView(new View(this), new LinearLayout.LayoutParams(
                    0, Dp(1), columns - usedColumns));
            body.AddView(row, MatchWrap(bottom: tileGap));
        }
    }

    private void RenderSearch(LinearLayout body)
    {
        AddText(body, "SEARCH", 12, _accent, true, 0, 8);
        AddText(body, "Find anything.", 30, _primary, true, 0, 16);
        _searchInput = new EditText(this)
        {
            Hint = "Apps, photos, videos, audio, files, contacts, calendar, settings or web…",
            Text = _searchQuery,
            ContentDescription = "Search apps, media, selected documents, optional contacts and calendar, Android settings, and the web",
            TextSize = 16,
            InputType = global::Android.Text.InputTypes.ClassText
        };
        StyleInput(_searchInput);
        body.AddView(_searchInput, MatchFixed(56, bottom: 16));
        var mediaPermissions = new[]
        {
            SearchCategory.Photos, SearchCategory.Videos, SearchCategory.Audio
        };
        var pendingSources = mediaPermissions.Any(category => !HasMediaPermission(category))
            || GetSelectedDocumentTree() is null
            || !HasContactsPermission()
            || !HasCalendarPermission();
        if (pendingSources)
        {
            var sourceCount = mediaPermissions.Count(category => !HasMediaPermission(category))
                + (GetSelectedDocumentTree() is null ? 1 : 0)
                + (!HasContactsPermission() ? 1 : 0)
                + (!HasCalendarPermission() ? 1 : 0);
            var sources = CreateActionSurface("☷", "Search sources",
                $"{sourceCount} optional sources · Choose what Search can access");
            sources.Click += (_, _) => ShowSearchSourcesDialog();
            body.AddView(sources, MatchWrap(bottom: 10));
        }
        var results = new LinearLayout(this) { Orientation = Orientation.Vertical };
        body.AddView(results, MatchWrap());
        async void Update()
        {
            _searchCancellation?.Cancel();
            _searchCancellation?.Dispose();
            _searchCancellation = new CancellationTokenSource();
            var token = _searchCancellation.Token;
            results.RemoveAllViews();
            var query = _searchQuery.Trim();
            if (query.Length < 2)
            {
                AddText(results, "Search installed apps, Home tiles, photos, videos and audio. You can also search a folder you select, optionally enable on-device Contacts or Calendar, find Android settings, or send a query to your browser.", 14, _muted, false, 4, 8);
                return;
            }

            AddText(results, "SEARCHING YOUR PHONE…", 11, _muted, true, 0, 8);
            IReadOnlyList<SearchResult> matches;
            try
            {
                matches = await (_searchCoordinator?.SearchAsync(query, 50, token)
                    ?? Task.FromResult<IReadOnlyList<SearchResult>>(Array.Empty<SearchResult>()));
            }
            catch (System.OperationCanceledException) { return; }
            if (token.IsCancellationRequested || !StringComparer.Ordinal.Equals(query, _searchQuery.Trim())) return;

            _lastSearchResults = matches;
            _searchGroupOffset = 0;
            results.RemoveAllViews();
            if (matches.Count == 0)
            {
                AddText(results, "No matches found. Try another word or search the web.", 14, _muted, false, 8, 8);
                return;
            }

            foreach (var group in matches.GroupBy(x => x.Category))
            {
                var category = group.Key;
                var items = group.ToArray();
                var header = new LinearLayout(this) { Orientation = Orientation.Horizontal };
                header.SetGravity(GravityFlags.CenterVertical);
                var identity = new TextView(this)
                {
                    Text = SearchCategoryGlyph(category),
                    TextSize = 19,
                    Gravity = GravityFlags.Center,
                    Background = RoundedSurface(_surface, 10),
                    ContentDescription = category.ToString() + " category"
                };
                identity.SetTextColor(_accent);
                header.AddView(identity, new LinearLayout.LayoutParams(Dp(38), Dp(38)));
                var heading = new LinearLayout(this) { Orientation = Orientation.Vertical };
                heading.SetPadding(Dp(10), 0, 0, 0);
                AddText(heading, category.ToString(), 14, _primary, true, 0, 0);
                AddText(heading, $"{items.Length} results", 11, _muted, false, 0, 0);
                header.AddView(heading, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1));
                results.AddView(header, MatchWrap(top: 12, bottom: 8));
                foreach (var result in items.Take(3))
                    results.AddView(CreateSearchResultRow(result), MatchWrap(bottom: 6));
                if (items.Length > 3)
                {
                    var more = new TextView(this)
                    {
                        Text = $"View all {items.Length} {category} results  →",
                        TextSize = 13,
                        Gravity = GravityFlags.CenterVertical,
                        Clickable = true,
                        Focusable = true
                    };
                    more.SetTextColor(_accent);
                    more.SetPadding(Dp(8), Dp(10), Dp(8), Dp(10));
                    more.Click += (_, _) =>
                    {
                        _searchGroup = category;
                        _searchGroupOffset = 0;
                        _searchGroupHasMore = items.Length >= 50;
                        ShowScreen("search-group");
                    };
                    results.AddView(more, MatchWrap(bottom: 8));
                }
            }
        }
        _searchInput.TextChanged += (_, _) => { _searchQuery = _searchInput.Text ?? ""; Update(); };
        Update();
        _searchInput.RequestFocus();
        _searchInput.Post(() =>
        {
            var input = (InputMethodManager?)GetSystemService(global::Android.Content.Context.InputMethodService);
            input?.ShowSoftInput(_searchInput, ShowFlags.Implicit);
        });
    }

    private static string SearchCategoryGlyph(SearchCategory category) => category switch
    {
        SearchCategory.Apps => "▦",
        SearchCategory.Files => "▤",
        SearchCategory.Photos => "▧",
        SearchCategory.Videos => "▶",
        SearchCategory.Audio => "♫",
        SearchCategory.Contacts => "♙",
        SearchCategory.Calendar => "▣",
        SearchCategory.Settings => "⚙",
        SearchCategory.Home => "⌂",
        SearchCategory.Web => "◎",
        _ => "•"
    };

    private void ShowSearchSourcesDialog()
    {
        var actions = new List<(string Label, Action Run)>();
        if (new[] { SearchCategory.Photos, SearchCategory.Videos, SearchCategory.Audio }
            .Any(category => !HasMediaPermission(category)))
            actions.Add(("Photos, videos and audio", RequestMediaSearchPermissions));
        if (GetSelectedDocumentTree() is null)
            actions.Add(("Choose a documents folder", ChooseDocumentFolder));
        if (!HasContactsPermission())
            actions.Add(("Enable contacts search", RequestContactsSearchPermission));
        if (!HasCalendarPermission())
            actions.Add(("Enable calendar search", RequestCalendarSearchPermission));

        if (actions.Count == 0)
        {
            Toast.MakeText(this, "All optional Search sources are already configured.", ToastLength.Short)?.Show();
            return;
        }

        var description = new TextView(this)
        {
            Text = "Choose optional sources to add. Android permissions are requested only when you select a source.",
            TextSize = 14
        };
        description.SetTextColor(_muted);
        description.SetPadding(Dp(24), Dp(8), Dp(24), Dp(12));

        // AlertDialog.SetMessage and SetItems are mutually exclusive on Android:
        // SetMessage suppresses the selectable list. Use a custom view for the
        // explanatory copy so the source choices remain visible and accessible.
        new AlertDialog.Builder(this)
            .SetTitle("Search sources")
            .SetView(description)
            .SetItems(actions.Select(item => item.Label).ToArray(), (_, args) =>
                actions[args.Which].Run())
            .SetNegativeButton("Close", (_, _) => { })
            .Show();
    }

    private void RenderSearchGroup(LinearLayout body)
    {
        var category = _searchGroup;
        if (category is null)
        {
            ShowScreen("search");
            return;
        }

        var matches = _lastSearchResults.Where(x => x.Category == category).ToArray();
        var header = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        header.SetGravity(GravityFlags.CenterVertical);
        AddSmallButton(header, "← Back", () => ShowScreen("search"));
        body.AddView(header, MatchWrap(bottom: 12));
        AddText(body, SearchCategoryGlyph(category.Value) + "  " + category.Value, 26, _primary, true, 0, 4);
        AddText(body, $"{matches.Length} results for “{_searchQuery}”", 13, _muted, false, 0, 14);
        if (matches.Length == 0)
        {
            AddText(body, "No results in this group. Return to Search to try another query.", 14, _muted, false, 0, 8);
            return;
        }

        foreach (var result in matches)
            body.AddView(CreateSearchResultRow(result), MatchWrap(bottom: 8));

        if (_searchGroupHasMore)
        {
            var loadMore = new TextView(this)
            {
                Text = "Load more results",
                TextSize = 14,
                Gravity = GravityFlags.Center,
                Clickable = true,
                Focusable = true
            };
            loadMore.SetTextColor(_accent);
            loadMore.SetPadding(Dp(12), Dp(14), Dp(12), Dp(14));
            loadMore.Background = RoundedSurface(_surface, 14);
            loadMore.Click += async (_, _) =>
            {
                loadMore.Text = "Loading more…";
                loadMore.Enabled = false;
                var nextOffset = _searchGroupOffset + 50;
                IReadOnlyList<SearchResult> nextPage;
                try
                {
                    nextPage = await (_searchCoordinator?.SearchAsync(
                        _searchQuery, 50, CancellationToken.None, nextOffset)
                        ?? Task.FromResult<IReadOnlyList<SearchResult>>(Array.Empty<SearchResult>()));
                }
                catch
                {
                    loadMore.Text = "Could not load more — tap to retry";
                    loadMore.Enabled = true;
                    return;
                }

                var categoryPage = nextPage.Where(x => x.Category == category.Value).ToArray();
                if (categoryPage.Length == 0)
                {
                    _searchGroupHasMore = false;
                    loadMore.Visibility = ViewStates.Gone;
                    AddText(body, "You’ve reached the end of these results.", 12, _muted, false, 4, 8);
                    return;
                }

                _lastSearchResults = _lastSearchResults.Concat(nextPage)
                    .GroupBy(x => x.Id, StringComparer.Ordinal)
                    .Select(group => group.First())
                    .ToArray();
                _searchGroupOffset = nextOffset;
                _searchGroupHasMore = categoryPage.Length >= 50;
                ShowScreen("search-group");
            };
            body.AddView(loadMore, MatchWrap(top: 8, bottom: 12));
        }
    }

    private View CreateSearchResultRow(SearchResult result)
    {
        var row = new LinearLayout(this)
        {
            Orientation = Orientation.Horizontal,
            Background = RoundedSurface(_surface, 12),
            Clickable = true,
            Focusable = true,
            ContentDescription = result.Title + ". " + result.Description
        };
        row.SetGravity(GravityFlags.CenterVertical);
        row.SetPadding(Dp(8), Dp(6), Dp(4), Dp(6));
        row.Click += (_, _) => OpenSearchResult(result);

        var hasIdentityIcon = false;
        if (result.Category == SearchCategory.Apps && !string.IsNullOrWhiteSpace(result.ActionKey))
        {
            try
            {
                var drawable = PackageManager?.GetApplicationIcon(result.ActionKey);
                if (drawable is not null)
                {
                    var appIcon = new ImageView(this) { ContentDescription = result.Title + " app icon" };
                    appIcon.SetImageDrawable(drawable);
                    appIcon.SetScaleType(ImageView.ScaleType.FitCenter);
                    row.AddView(appIcon, new LinearLayout.LayoutParams(Dp(44), Dp(44))
                    { RightMargin = Dp(10) });
                    hasIdentityIcon = true;
                }
            }
            catch (global::Android.Content.PM.PackageManager.NameNotFoundException)
            {
                // A package can be removed between indexing and rendering; use the category fallback.
            }
        }

        if (!hasIdentityIcon && !string.IsNullOrWhiteSpace(result.ThumbnailUri) &&
            (result.Category is SearchCategory.Photos or SearchCategory.Videos))
        {
            var thumbnailFrame = new FrameLayout(this)
            {
                Background = RoundedSurface(_canvas, 9),
                ClipToOutline = true
            };
            var thumbnail = new ImageView(this)
            {
                ContentDescription = result.Title + " thumbnail",
                Visibility = ViewStates.Invisible,
                Tag = result.ThumbnailUri
            };
            thumbnail.SetScaleType(global::Android.Widget.ImageView.ScaleType.CenterCrop);
            var placeholder = new TextView(this)
            {
                Text = SearchCategoryGlyph(result.Category),
                TextSize = 17,
                Gravity = GravityFlags.Center
            };
            placeholder.SetTextColor(_accent);
            thumbnailFrame.AddView(placeholder, new FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
            thumbnailFrame.AddView(thumbnail, new FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
            row.AddView(thumbnailFrame, new LinearLayout.LayoutParams(Dp(44), Dp(44))
            { RightMargin = Dp(10) });
            LoadSearchThumbnailAsync(thumbnail, placeholder, result.ThumbnailUri);
            hasIdentityIcon = true;
        }

        if (!hasIdentityIcon)
        {
            var identity = new TextView(this)
            {
                Text = SearchCategoryGlyph(result.Category),
                TextSize = 17,
                Gravity = GravityFlags.Center,
                ContentDescription = result.Category.ToString()
            };
            identity.SetTextColor(_accent);
            identity.Background = RoundedSurface(_canvas, 9);
            row.AddView(identity, new LinearLayout.LayoutParams(Dp(40), Dp(40))
            { RightMargin = Dp(10) });
        }

        var labels = new LinearLayout(this) { Orientation = Orientation.Vertical };
        labels.SetGravity(GravityFlags.CenterVertical);
        var title = new TextView(this)
        {
            Text = result.Title,
            TextSize = 14,
            Typeface = Typeface.DefaultBold,
            Ellipsize = global::Android.Text.TextUtils.TruncateAt.End
        };
        title.SetMaxLines(2);
        title.SetTextColor(_primary);
        labels.AddView(title);

        if (!string.IsNullOrWhiteSpace(result.Description))
        {
            var description = new TextView(this)
            {
                Text = result.Description,
                TextSize = 11,
                Ellipsize = global::Android.Text.TextUtils.TruncateAt.End
            };
            description.SetMaxLines(1);
            description.SetTextColor(_muted);
            labels.AddView(description);
        }

        if (!string.IsNullOrWhiteSpace(result.Metadata))
        {
            var metadata = new TextView(this)
            {
                Text = result.Metadata,
                TextSize = 10,
                Ellipsize = global::Android.Text.TextUtils.TruncateAt.End
            };
            metadata.SetMaxLines(1);
            metadata.SetTextColor(_muted);
            labels.AddView(metadata);
        }

        row.ContentDescription = result.Title + ". " + result.Description +
            (string.IsNullOrWhiteSpace(result.Metadata) ? string.Empty : ". " + result.Metadata);
        row.AddView(labels, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1));

        var hasContextActions =
            (result.Category == SearchCategory.Apps && !string.IsNullOrWhiteSpace(result.ActionKey)) ||
            result.Category == SearchCategory.Home ||
            result.Category is SearchCategory.Files or SearchCategory.Photos or SearchCategory.Videos or SearchCategory.Audio;
        if (hasContextActions)
        {
            var more = new Button(this)
            {
                Text = "⋯",
                TextSize = 20,
                Gravity = GravityFlags.Center,
                Clickable = true,
                Focusable = true,
                ContentDescription = "More actions for " + result.Title
            };
            more.SetAllCaps(false);
            more.SetMinHeight(Dp(48));
            more.SetMinimumHeight(Dp(48));
            more.SetMinimumWidth(Dp(48));
            more.SetTextColor(_accent);
            more.SetPadding(0, 0, 0, 0);
            more.Background = RoundedSurface(_canvas, 10);
            more.Click += (_, _) => ShowSearchResultActions(result);
            row.AddView(more, new LinearLayout.LayoutParams(Dp(48), Dp(48))
            { LeftMargin = Dp(4) });
        }

        return row;
    }

    private void ShowSearchResultActions(SearchResult result)
    {
        var actions = new List<(string Label, Action Execute)>();
        switch (result.Category)
        {
            case SearchCategory.Apps when !string.IsNullOrWhiteSpace(result.ActionKey):
                actions.Add(("Pin to Home", () =>
                {
                    var group = _state.Groups.OrderBy(x => x.Order).FirstOrDefault();
                    if (group is not null)
                        PinApp(new InstalledApp(result.ActionKey!, result.Title), group.Id);
                }));
                actions.Add(("Pin to Taskbar", () =>
                    PinAppToTaskbar(new InstalledApp(result.ActionKey!, result.Title))));
                break;
            case SearchCategory.Home:
                actions.Add(("Tile options", () =>
                {
                    var tile = _state.Groups.SelectMany(x => x.Tiles)
                        .FirstOrDefault(x => StringComparer.Ordinal.Equals(x.Id, result.ActionKey));
                    if (tile is not null) ShowTileOptions(tile);
                }));
                break;
            case SearchCategory.Files:
            case SearchCategory.Photos:
            case SearchCategory.Videos:
            case SearchCategory.Audio:
                actions.Add(("Share", () => ShareSearchResult(result)));
                break;
        }

        if (actions.Count == 0) return;
        new AlertDialog.Builder(this)
            .SetTitle(result.Title)
            .SetItems(actions.Select(x => x.Label).ToArray(),
                (_, args) => actions[args.Which].Execute())
            .SetNegativeButton("Cancel", (_, _) => { })
            .Show();
    }

    private void ShareSearchResult(SearchResult result)
    {
        if (string.IsNullOrWhiteSpace(result.ActionKey)) return;
        try
        {
            var share = new global::Android.Content.Intent(global::Android.Content.Intent.ActionSend);
            share.SetType(string.IsNullOrWhiteSpace(result.Icon) ? "*/*" : result.Icon);
            share.PutExtra(global::Android.Content.Intent.ExtraStream,
                global::Android.Net.Uri.Parse(result.ActionKey));
            share.PutExtra(global::Android.Content.Intent.ExtraSubject, result.Title);
            share.AddFlags(global::Android.Content.ActivityFlags.GrantReadUriPermission);
            StartActivity(global::Android.Content.Intent.CreateChooser(share, "Share " + result.Title));
        }
        catch (global::Android.Content.ActivityNotFoundException)
        {
            Toast.MakeText(this, "No app can share this item.", ToastLength.Short)?.Show();
        }
    }

    private void LoadSearchThumbnailAsync(ImageView image, TextView placeholder, string uriText)
    {
        if (global::Android.OS.Build.VERSION.SdkInt < global::Android.OS.BuildVersionCodes.Q)
            return;

        _ = Task.Run(() =>
        {
            global::Android.Graphics.Bitmap? bitmap = null;
            try
            {
                var uri = global::Android.Net.Uri.Parse(uriText);
                if (uri is not null)
                    bitmap = ContentResolver?.LoadThumbnail(
                        uri,
                        new global::Android.Util.Size(Dp(96), Dp(96)),
                        null);
            }
            catch
            {
                // Keep the category glyph when access is revoked or the media item disappears.
            }

            if (bitmap is null)
                return;

            var posted = image.Post(() =>
            {
                if (!StringComparer.Ordinal.Equals(image.Tag?.ToString(), uriText) ||
                    IsFinishing || IsDestroyed)
                {
                    bitmap.Recycle();
                    return;
                }

                image.SetImageBitmap(bitmap);
                image.Visibility = ViewStates.Visible;
                placeholder.Visibility = ViewStates.Gone;
            });

            if (!posted)
                bitmap.Recycle();
        });
    }

    private void OpenSearchResult(SearchResult result)
    {
        switch (result.Category)
        {
            case SearchCategory.Apps:
                if (!string.IsNullOrWhiteSpace(result.ActionKey)) LaunchApp(result.ActionKey);
                break;
            case SearchCategory.Home:
                var tile = _state.Groups.SelectMany(x => x.Tiles)
                    .FirstOrDefault(x => StringComparer.Ordinal.Equals(x.Id, result.ActionKey));
                if (tile is not null) OpenTile(tile);
                break;
            case SearchCategory.Settings:
                if (!AndroidSettingsSearchProvider.TryOpen(this, result))
                    Toast.MakeText(this, "This Android setting is not available on this device.", ToastLength.Short)?.Show();
                break;
            case SearchCategory.Web:
                if (!ExplicitWebSearchProvider.TryOpen(this, result))
                    Toast.MakeText(this, "No browser search activity is available.", ToastLength.Short)?.Show();
                break;
            case SearchCategory.Contacts:
            case SearchCategory.Calendar:
                if (!string.IsNullOrWhiteSpace(result.ActionKey))
                {
                    try { StartActivity(new global::Android.Content.Intent(global::Android.Content.Intent.ActionView, global::Android.Net.Uri.Parse(result.ActionKey))); }
                    catch (global::Android.Content.ActivityNotFoundException)
                    {
                        Toast.MakeText(this, "No app can open this item.", ToastLength.Short)?.Show();
                    }
                }
                break;
            case SearchCategory.Files:
            case SearchCategory.Photos:
            case SearchCategory.Videos:
            case SearchCategory.Audio:
                if (!string.IsNullOrWhiteSpace(result.ActionKey))
                {
                    try
                    {
                        var intent = new global::Android.Content.Intent(global::Android.Content.Intent.ActionView);
                        intent.SetDataAndType(global::Android.Net.Uri.Parse(result.ActionKey), result.Icon ?? "*/*");
                        intent.AddFlags(global::Android.Content.ActivityFlags.GrantReadUriPermission);
                        StartActivity(intent);
                    }
                    catch (global::Android.Content.ActivityNotFoundException)
                    {
                        Toast.MakeText(this, "No app can open this media item.", ToastLength.Short)?.Show();
                    }
                }
                break;
            default:
                Toast.MakeText(this, "This search result is not available yet.", ToastLength.Short)?.Show();
                break;
        }
    }

    private void RenderApps(LinearLayout body)
    {
        AddText(body, "APP LIBRARY", 12, _accent, true, 0, 8);
        AddText(body, "All your apps.", 30, _primary, true, 0, 12);
        var input = new EditText(this) { Hint = "Search installed apps", TextSize = 16 };
        StyleInput(input);
        body.AddView(input, MatchFixed(54, bottom: 8));

        var indexScroll = new HorizontalScrollView(this)
        {
            HorizontalScrollBarEnabled = false,
            FillViewport = false
        };
        var index = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        indexScroll.AddView(index, new ViewGroup.LayoutParams(
            ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent));
        body.AddView(indexScroll, MatchFixed(42, bottom: 8));

        var results = new LinearLayout(this) { Orientation = Orientation.Vertical };
        body.AddView(results, MatchWrap());

        void Update()
        {
            results.RemoveAllViews();
            index.RemoveAllViews();
            if (_appCatalog?.CachedSnapshot is null)
            {
                AddText(results, "Preparing your app library…", 14, _muted, false, 8, 8);
                _ = WarmAppCatalogAsync();
                return;
            }
            var updateTimer = System.Diagnostics.Stopwatch.StartNew();
            var installed = _appCatalog.Search(input.Text);
            var byId = installed.ToDictionary(app => app.PackageName, StringComparer.Ordinal);
            var projection = installed.Select(app =>
                new AppLibraryEntry(app.PackageName, app.Label)).ToArray();
            var sections = AppLibraryPresentation.BuildAlphabeticalSections(projection);
            AddText(results, $"{installed.Count} APPS", 11, _muted, true, 0, 8);

            var sectionTargets = new Dictionary<string, int>(StringComparer.CurrentCultureIgnoreCase);
            foreach (var section in sections)
            {
                var heading = new TextView(this)
                {
                    Text = section.Heading,
                    TextSize = 12,
                    Gravity = GravityFlags.CenterVertical,
                    Typeface = Typeface.DefaultBold,
                    ContentDescription = $"Apps beginning with {section.Heading}"
                };
                heading.SetTextColor(_accent);
                heading.SetPadding(Dp(2), Dp(8), Dp(2), Dp(5));
                sectionTargets[section.Heading] = results.ChildCount;
                results.AddView(heading, MatchWrap(top: 4, bottom: 4));

                var sectionApps = section.Apps
                    .Where(entry => byId.ContainsKey(entry.StableId))
                    .Select(entry => byId[entry.StableId]).ToArray();
                if (_appsGridView)
                {
                    var columns = GetAppLibraryColumnCount();
                    for (var offset = 0; offset < sectionApps.Length; offset += columns)
                    {
                        var gridRow = new LinearLayout(this) { Orientation = Orientation.Horizontal };
                        gridRow.SetGravity(GravityFlags.Top);
                        for (var column = 0; column < columns; column++)
                        {
                            var appIndex = offset + column;
                            if (appIndex < sectionApps.Length)
                                gridRow.AddView(CreateAppGridCell(sectionApps[appIndex]),
                                    new LinearLayout.LayoutParams(0, Dp(96), 1)
                                    { LeftMargin = Dp(3), RightMargin = Dp(3), BottomMargin = Dp(8) });
                            else
                                gridRow.AddView(new View(this), new LinearLayout.LayoutParams(0, 1, 1));
                        }
                        results.AddView(gridRow, MatchWrap(bottom: 2));
                    }
                }
                else
                {
                    foreach (var app in sectionApps)
                        results.AddView(CreateAppRow(app, false), MatchWrap(bottom: 5));
                }
            }

            foreach (var section in sections)
            {
                var letter = new TextView(this)
                {
                    Text = section.Heading,
                    TextSize = 12,
                    Gravity = GravityFlags.Center,
                    Clickable = true,
                    Focusable = true,
                    ContentDescription = $"Jump to {section.Heading}"
                };
                letter.SetTextColor(_primary);
                letter.Background = RoundedSurface(_surface, 10);
                letter.SetMinimumWidth(Dp(36));
                letter.SetMinimumHeight(Dp(36));
                letter.SetPadding(Dp(7), 0, Dp(7), 0);
                letter.Click += (_, _) =>
                {
                    var targetIndex = sectionTargets[section.Heading];
                    var target = results.GetChildAt(targetIndex);
                    var scroll = body.Parent as ScrollView;
                    if (target is not null && scroll is not null)
                        scroll.SmoothScrollTo(0, body.Top + results.Top + target.Top);
                };
                index.AddView(letter, new LinearLayout.LayoutParams(
                    ViewGroup.LayoutParams.WrapContent, Dp(36))
                { RightMargin = Dp(5) });
            }

            if (installed.Count == 0)
                AddText(results, "No launchable apps found.", 14, _muted, false, 8, 8);
            global::Android.Util.Log.Info("ML.Performance",
                $"app_library_render_ms={updateTimer.ElapsedMilliseconds} app_count={installed.Count} layout={(_appsGridView ? "grid" : "list")}");
        }

        var controls = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        controls.SetGravity(GravityFlags.CenterVertical);
        AddText(controls, "View", 12, _muted, true, 0, 0);
        controls.AddView(new View(this), new LinearLayout.LayoutParams(0, 1, 1));
        AddSmallButton(controls, _appsGridView ? "✓ Grid" : "Grid", () =>
        {
            _appsGridView = true;
            GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private)
                ?.Edit()?.PutBoolean("apps-grid-view", true)?.Apply();
            Update();
        });
        AddSmallButton(controls, !_appsGridView ? "✓ List" : "List", () =>
        {
            _appsGridView = false;
            GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private)
                ?.Edit()?.PutBoolean("apps-grid-view", false)?.Apply();
            Update();
        });
        body.AddView(controls, MatchWrap(bottom: 8));
        // Keep the search and view controls above the alphabet index.
        body.RemoveView(indexScroll);
        body.AddView(indexScroll, body.IndexOfChild(controls) + 1,
            MatchFixed(42, bottom: 8));
        input.TextChanged += (_, _) => Update();
        Update();
    }

    private int GetAppLibraryColumnCount()
    {
        var density = Resources?.DisplayMetrics?.Density ?? 1f;
        var widthDp = (Resources?.DisplayMetrics?.WidthPixels ?? 0) / density;
        return widthDp >= 600 ? 4 : 3;
    }

    private View CreateAppGridCell(InstalledApp app)
    {
        var cell = new LinearLayout(this)
        {
            Orientation = Orientation.Vertical,
            Background = RoundedSurface(_surface, 16),
            Clickable = true,
            Focusable = true,
            LongClickable = true,
            ContentDescription = "Launch " + app.Label + ". Long press for app actions."
        };
        cell.SetGravity(GravityFlags.Center);
        cell.SetPadding(Dp(5), Dp(7), Dp(5), Dp(6));
        var icon = new ImageView(this) { ContentDescription = app.Label };
        try { icon.SetImageDrawable(PackageManager?.GetApplicationIcon(app.PackageName)); }
        catch (global::Android.Content.PM.PackageManager.NameNotFoundException) { }
        icon.SetScaleType(ImageView.ScaleType.FitCenter);
        var iconSize = _taskbarCompactDensity ? 30 : 40;
        cell.AddView(icon, new LinearLayout.LayoutParams(Dp(iconSize), Dp(iconSize)) { BottomMargin = Dp(4) });
        if (_taskbarShowLabels)
        {
            var label = new TextView(this)
            {
                Text = app.Label,
                TextSize = _taskbarCompactDensity ? 9 : 11,
                Gravity = GravityFlags.Center,
                Ellipsize = global::Android.Text.TextUtils.TruncateAt.End
            };
            label.SetMaxLines(2);
            label.SetTextColor(_primary);
            cell.AddView(label, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, 0, 1));
        }
        cell.Click += (_, _) => LaunchApp(app.PackageName);
        cell.LongClick += (_, args) =>
        {
            args.Handled = true;
            ShowAppActions(app);
        };
        return cell;
    }

    private void RenderCustomize(LinearLayout body)
    {
        AddText(body, "CUSTOMIZE", 11, _accent, true, 0, 5);
        AddText(body, "Make it yours.", 27, _primary, true, 0, 6);
        AddText(body, "Personalize your Start screen and launcher.", 13, _muted, false, 0, 14);

        AddSettingSection(body, "APPEARANCE",
            ("Theme", _lightTheme ? "Light" : "Dark", (Action)ToggleTheme),
            ("Experience pack", _experiencePack.DisplayName, (Action)ShowExperiencePackPicker));

        AddSettingSection(body, "HOME & TILES",
            ("Manage Home", "Add apps, groups and tile layout", (Action)(() =>
            {
                _editMode = true;
                ShowScreen("home");
            })),
            ("Tile density", GetTileDensityLabel(), (Action)ShowTileDensityPicker),
            ("Add apps to Home", "Choose installed apps to pin", (Action)(() =>
                ShowAppPicker(_state.Groups.OrderBy(x => x.Order).First().Id))),
            ("Create group", "Organize your Start screen", (Action)CreateGroup));

        AddSettingSection(body, "TASKBAR",
            ("Pinned app capacity", GetTaskbarCapacityLabel(), (Action)ShowTaskbarCapacityPicker),
            ("Taskbar density", _taskbarCompactDensity ? "Compact" : "Comfortable", (Action)ShowTaskbarDensityPicker),
            ("App labels", _taskbarShowLabels ? "Shown" : "Icons only", (Action)ToggleTaskbarLabels),
            ("Taskbar profile", GetTaskbarExperienceLabel(), (Action)ShowTaskbarExperiencePicker),
            ("Workspace sections", $"{_workspaceConfiguration.Sections.Count(section => section.IsVisible)} visible · Configure sections", (Action)ShowWorkspaceSectionPicker),
            ("Quick actions", $"{_taskbarQuickActionIds.Count} enabled · Choose and reorder", (Action)ShowTaskbarQuickActionPicker));

        AddSettingSection(body, "PROFILES & BACKUP",
            ("Profiles", _profileCatalog is null ? "Manage launcher configurations" : $"{_profileCatalog.Profiles.Count} saved profiles", (Action)(() => ShowScreen("profiles"))),
            ("Export profile", "Save a local backup of your Home layout and preferences", (Action)ExportProfile),
            ("Restore profile", "Import a validated launcher backup", (Action)RestoreProfile));
    }

    private string GetTaskbarExperienceLabel() => _taskbarExperience.Kind switch
    {
        TaskbarExperienceProfileKind.BalancedAdaptive => "A · Balanced adaptive",
        TaskbarExperienceProfileKind.ContextualActions => "B · Contextual actions",
        TaskbarExperienceProfileKind.PinnedAppShortcuts => "C · Pinned app shortcuts",
        _ => "A · Balanced adaptive"
    };

    private void ShowTaskbarExperiencePicker()
    {
        var labels = new[]
        {
            "A · Balanced adaptive (default)",
            "B · Contextual action slot",
            "C · Pinned app shortcuts"
        };
        new AlertDialog.Builder(this)
            .SetTitle("Taskbar profile")
            .SetItems(labels, (_, args) =>
            {
                try
                {
                    _taskbarExperience = args.Which switch
                    {
                        0 => _taskbarExperience.UseBalancedAdaptive(),
                        1 => _taskbarExperience.UseContextualActions(),
                        2 when _taskbarPinnedPackages.Count > 0 =>
                            _taskbarExperience.WithCompactPins(_taskbarPinnedPackages.Take(
                                TaskbarExperienceProfile.MaximumCompactPins)),
                        2 => throw new InvalidOperationException(
                            "Pin at least one app in Workspace before enabling the pinned-app taskbar profile."),
                        _ => _taskbarExperience
                    };
                    PersistTaskbarProfile();
                    ShowScreen("customize");
                }
                catch (Exception ex)
                {
                    Toast.MakeText(this, ex.Message, ToastLength.Long)?.Show();
                }
            })
            .SetNegativeButton("Cancel", (_, _) => { })
            .Show();
    }

    private void ShowWorkspaceSectionPicker()
    {
        var sections = _workspaceConfiguration.Sections.OrderBy(section => section.Order).ToArray();
        var labels = sections.Select(section => section.Kind switch
        {
            WorkspaceSectionKind.QuickActions => "Quick actions",
            WorkspaceSectionKind.PinnedApps => "Pinned apps",
            WorkspaceSectionKind.Media => "Media",
            WorkspaceSectionKind.Notifications => "Notifications",
            WorkspaceSectionKind.Calendar => "Calendar",
            WorkspaceSectionKind.Tasks => "Tasks",
            WorkspaceSectionKind.Notes => "Notes",
            WorkspaceSectionKind.Widgets => "Widgets",
            WorkspaceSectionKind.RecentActivity => "Recent activity",
            _ => section.Kind.ToString()
        }).ToArray();
        var selected = sections.Select(section => section.IsVisible).ToArray();
        new AlertDialog.Builder(this)
            .SetTitle("Workspace sections")
            .SetMultiChoiceItems(labels, selected, (_, args) => selected[args.Which] = args.IsChecked)
            .SetPositiveButton("Save", (_, _) =>
            {
                if (!selected.Any(value => value))
                {
                    Toast.MakeText(this, "Keep at least one Workspace section visible.", ToastLength.Short)?.Show();
                    return;
                }
                _workspaceConfiguration = _workspaceConfiguration with
                {
                    Sections = sections.Select((section, index) =>
                        section with { IsVisible = selected[index] }).ToArray()
                };
                PersistTaskbarProfile();
                ShowScreen("customize");
            })
            .SetNegativeButton("Cancel", (_, _) => { })
            .Show();
    }

    private void AddSettingSection(
        LinearLayout parent,
        string heading,
        params (string Title, string Detail, Action Action)[] settings)
    {
        AddText(parent, heading, 10, _accent, true, 10, 6);
        var section = new LinearLayout(this)
        {
            Orientation = Orientation.Vertical,
            Background = RoundedSurface(_surface, 18)
        };
        section.SetPadding(Dp(10), Dp(3), Dp(10), Dp(3));

        for (var index = 0; index < settings.Length; index++)
        {
            var item = settings[index];
            var row = new LinearLayout(this)
            {
                Orientation = Orientation.Horizontal,
                Clickable = true,
                Focusable = true,
                ContentDescription = $"{item.Title}. {item.Detail}"
            };
            row.SetGravity(GravityFlags.CenterVertical);
            row.SetPadding(Dp(8), Dp(11), Dp(8), Dp(11));
            var labels = new LinearLayout(this) { Orientation = Orientation.Vertical };
            AddText(labels, item.Title, 14, _primary, true, 0, 2);
            AddText(labels, item.Detail, 11, _muted, false, 0, 0);
            row.AddView(labels, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1));
            var chevron = new TextView(this) { Text = "›", TextSize = 24, Gravity = GravityFlags.Center };
            chevron.SetTextColor(_muted);
            row.AddView(chevron, new LinearLayout.LayoutParams(Dp(28), Dp(36)));
            row.Click += (_, _) => item.Action();
            section.AddView(row, MatchWrap());

            if (index < settings.Length - 1)
            {
                var divider = new View(this);
                divider.SetBackgroundColor(Color.Argb(42, _muted.R, _muted.G, _muted.B));
                section.AddView(divider, new LinearLayout.LayoutParams(
                    ViewGroup.LayoutParams.MatchParent, Dp(1))
                { LeftMargin = Dp(8), RightMargin = Dp(8) });
            }
        }

        parent.AddView(section, MatchWrap(bottom: 4));
    }

    private View CreateTile(LauncherTile tile)
    {
        var tileColor = GetTileSurfaceColor(tile);
        var tileForeground = _experiencePack.UseStrongTileColor ? Color.White : _primary;
        var (displayTitle, displayDetail) = GetTilePresentation(tile);
        var isAppTile = tile.Content.Provider == "android";
        var isClockTile = tile.Content.Provider == "system" && tile.Content.Key == "clock";
        var isBatteryTile = tile.Content.Provider == "system" && tile.Content.Key == "battery";
        var card = new LinearLayout(this)
        {
            Orientation = isAppTile ? Orientation.Vertical : Orientation.Horizontal,
            Background = RoundedSurface(tileColor, _experiencePack.TileRadiusDp),
            Clickable = true,
            Focusable = true,
            LongClickable = true,
            ContentDescription = _editMode
                ? $"{displayTitle}. {displayDetail}. Long press and drag to reorder."
                : $"{displayTitle}. {displayDetail}. Long press for tile options."
        };
        var geometry = HomeTileGeometry.Get(
            tile.Geometry ?? HomeTileGeometry.FromLegacySize(tile.Size));
        var compactTile = geometry.Columns == 1 && geometry.Rows == 1;
        card.SetGravity(isAppTile ? GravityFlags.Center : GravityFlags.CenterVertical);
        var tileHeight = GetTileHeight(tile.Size, geometry);
        card.SetMinimumHeight(Dp(tileHeight));
        card.SetPadding(Dp(compactTile ? 7 : isAppTile ? 10 : 16),
            Dp(compactTile ? 7 : isAppTile ? 10 : 8),
            Dp(compactTile ? 7 : isAppTile ? 10 : 14),
            Dp(compactTile ? 7 : isAppTile ? 10 : 8));

        if (isAppTile)
        {
            var appIcon = new ImageView(this) { ContentDescription = tile.Title };
            try { appIcon.SetImageDrawable(PackageManager?.GetApplicationIcon(tile.Content.Key)); }
            catch (global::Android.Content.PM.PackageManager.NameNotFoundException) { }
            appIcon.SetScaleType(ImageView.ScaleType.FitCenter);
            var iconSize = compactTile ? 38 : geometry.Columns >= 4 ? 58 : 48;
            card.AddView(appIcon, new LinearLayout.LayoutParams(Dp(iconSize), Dp(iconSize))
            { BottomMargin = Dp(8) });

            if (geometry.ShowAppLabel)
            {
                var appTitle = new TextView(this)
                {
                    Text = displayTitle,
                    TextSize = geometry.Columns == 1 ? 11 : 13,
                    Typeface = Typeface.DefaultBold,
                    Gravity = GravityFlags.Center,
                    Ellipsize = global::Android.Text.TextUtils.TruncateAt.End
                };
                appTitle.SetMaxLines(2);
                appTitle.SetTextColor(tileForeground);
                card.AddView(appTitle, new LinearLayout.LayoutParams(
                    ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
            }
        }
        else
        {
            var labels = new LinearLayout(this) { Orientation = Orientation.Vertical };
            labels.SetGravity(GravityFlags.CenterVertical);

            var title = new TextView(this)
            {
                Text = displayTitle,
                TextSize = isClockTile ? (geometry.Rows >= 4 ? 30 : 24) : isBatteryTile ? 26 : geometry.Rows == 1 ? 15 : 18,
                Typeface = Typeface.DefaultBold,
                Ellipsize = global::Android.Text.TextUtils.TruncateAt.End
            };
            title.SetMaxLines(1);
            title.SetTextColor(tileForeground);
            labels.AddView(title);

            if (geometry.Rows > 1 && !string.IsNullOrWhiteSpace(displayDetail))
            {
                var detail = new TextView(this)
                {
                    Text = displayDetail,
                    TextSize = isClockTile ? 12 : 11,
                    Ellipsize = global::Android.Text.TextUtils.TruncateAt.End
                };
                detail.SetMaxLines(isClockTile ? 1 : 2);
                detail.SetTextColor(_experiencePack.UseStrongTileColor
                    ? Color.Argb(220, 255, 255, 255)
                    : _muted);
                labels.AddView(detail);
            }

            card.AddView(labels, new LinearLayout.LayoutParams(
                0, ViewGroup.LayoutParams.WrapContent, 1));
        }

        card.Click += (_, _) => OpenTile(tile);
        card.LongClick += (_, args) =>
        {
            args.Handled = true;
            if (!_editMode)
            {
                ShowTileOptions(tile);
                return;
            }

            var payload = global::Android.Content.ClipData.NewPlainText("launcher-tile", tile.Id);
            card.StartDragAndDrop(payload, new View.DragShadowBuilder(card), null, 0);
        };
        card.SetOnDragListener(new TileDropListener(this, tile));
        return card;
    }

    private sealed class TileDropListener : Java.Lang.Object, View.IOnDragListener
    {
        private readonly MainActivity _activity;
        private readonly LauncherTile _target;

        public TileDropListener(MainActivity activity, LauncherTile target)
        {
            _activity = activity;
            _target = target;
        }

        public bool OnDrag(View? view, DragEvent? e)
        {
            if (e is null) return false;
            switch (e.Action)
            {
                case DragAction.Started:
                    return e.ClipDescription?.HasMimeType("text/plain") ?? false;
                case DragAction.Entered:
                    if (view is not null) view.Alpha = 0.72f;
                    return true;
                case DragAction.Exited:
                    if (view is not null) view.Alpha = 1f;
                    return true;
                case DragAction.Drop:
                    if (view is not null) view.Alpha = 1f;
                    var draggedId = e.ClipData?.GetItemAt(0)?.Text?.ToString();
                    if (!string.IsNullOrWhiteSpace(draggedId))
                        _activity.MoveTileBefore(draggedId, _target.Id);
                    return true;
                case DragAction.Ended:
                    if (view is not null) view.Alpha = 1f;
                    return true;
                default:
                    return true;
            }
        }
    }

    private void MoveTileBefore(string draggedId, string targetId)
    {
        var group = _state.Groups.FirstOrDefault(x => x.Tiles.Any(t => t.Id == draggedId));
        if (group is null || !group.Tiles.Any(t => t.Id == targetId) || draggedId == targetId)
            return;

        var ordered = group.Tiles.OrderBy(x => x.Order).ToList();
        var sourceIndex = ordered.FindIndex(x => x.Id == draggedId);
        var targetIndex = ordered.FindIndex(x => x.Id == targetId);
        var dragged = ordered[sourceIndex];
        ordered.RemoveAt(sourceIndex);
        targetIndex = ordered.FindIndex(x => x.Id == targetId);
        ordered.Insert(targetIndex, dragged);

        var reordered = ordered.Select((tile, index) => tile with { Order = index }).ToArray();
        _state = _state with
        {
            Groups = _state.Groups.Select(x => x.Id == group.Id
                ? x with { Tiles = reordered }
                : x).ToArray()
        };
        SaveState();
        ShowScreen("home");
    }

    private (string Title, string Detail) GetTilePresentation(LauncherTile tile)
    {
        if (tile.Content.Provider != "system")
            return (tile.Title, tile.Detail);

        if (tile.Content.Key == "clock")
        {
            var now = DateTime.Now;
            return (now.ToString("HH:mm"), now.ToString("dddd, MMMM d"));
        }

        if (tile.Content.Key == "battery")
        {
            // Android BATTERY_PROPERTY_CAPACITY; available without a runtime permission.
            var manager = GetSystemService(BatteryService) as BatteryManager;
            var level = manager?.GetIntProperty(4) ?? -1;
            return level is >= 0 and <= 100
                ? ($"{level}%", "Current device battery")
                : ("Battery", "Battery status unavailable");
        }

        return (tile.Title, tile.Detail);
    }

    private void OpenTile(LauncherTile tile)
    {
        if (tile.Content.Provider == "android")
        {
            LaunchApp(tile.Content.Key);
            return;
        }

        if (tile.Content.Provider == "system")
        {
            var action = tile.Content.Key switch
            {
                "clock" => "android.intent.action.SHOW_ALARMS",
                "battery" => "android.settings.BATTERY_SAVER_SETTINGS",
                _ => null
            };
            if (action is not null)
            {
                try { StartActivity(new global::Android.Content.Intent(action)); }
                catch (global::Android.Content.ActivityNotFoundException)
                {
                    Toast.MakeText(this, "This device does not expose that destination.", ToastLength.Short)?.Show();
                }
            }
            return;
        }

        Toast.MakeText(this, $"{tile.Title} is not available yet.", ToastLength.Short)?.Show();
    }

    private View CreateAppRow(InstalledApp app, bool showPin)
    {
        var row = new LinearLayout(this)
        {
            Orientation = Orientation.Horizontal,
            Background = RoundedSurface(_surface, 14),
            Clickable = true,
            Focusable = true,
            LongClickable = true,
            ContentDescription = "Launch " + app.Label + ". Long press for app actions."
        };
        row.SetGravity(GravityFlags.CenterVertical);
        row.SetPadding(Dp(14), Dp(10), Dp(10), Dp(10));
        var icon = new ImageView(this) { ContentDescription = app.Label };
        try { icon.SetImageDrawable(PackageManager?.GetApplicationIcon(app.PackageName)); }
        catch (global::Android.Content.PM.PackageManager.NameNotFoundException) { }
        icon.SetScaleType(ImageView.ScaleType.FitCenter);
        // Reserve a fixed icon column and explicit gap so labels never begin beneath the icon.
        row.AddView(icon, new LinearLayout.LayoutParams(Dp(40), Dp(42))
        { RightMargin = Dp(14) });
        var label = new TextView(this)
        {
            Text = app.Label,
            TextSize = 15,
            Gravity = GravityFlags.CenterVertical,
        };
        label.SetMaxLines(2);
        label.Ellipsize = global::Android.Text.TextUtils.TruncateAt.End;
        label.SetTextColor(_primary);
        row.AddView(label, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.MatchParent, 1));
        row.Click += (_, _) => LaunchApp(app.PackageName);
        row.LongClick += (_, args) =>
        {
            args.Handled = true;
            ShowAppActions(app);
        };
        if (showPin)
        {
            var pin = new TextView(this) { Text = "+", TextSize = 24, Gravity = GravityFlags.Center, ContentDescription = "Pin " + app.Label };
            pin.SetTextColor(_accent);
            row.AddView(pin, new LinearLayout.LayoutParams(Dp(42), Dp(42)));
            pin.Click += (_, _) => ShowAppPickerForSingle(app);
        }
        return row;
    }

    private void ShowAppActions(InstalledApp app)
    {
        var isTaskbarPinned = _taskbarPinnedPackages.Contains(app.PackageName, StringComparer.Ordinal);
        var options = isTaskbarPinned
            ? new[] { "Launch", "Pin to Home", "Unpin from Taskbar", "App info" }
            : new[] { "Launch", "Pin to Home", "Pin to Taskbar", "App info" };
        new AlertDialog.Builder(this)
            .SetTitle(app.Label)
            .SetItems(options, (_, args) =>
            {
                switch (args.Which)
                {
                    case 0:
                        LaunchApp(app.PackageName);
                        break;
                    case 1:
                        var group = _state.Groups.OrderBy(x => x.Order).FirstOrDefault();
                        if (group is not null) PinApp(app, group.Id);
                        break;
                    case 2:
                        if (isTaskbarPinned) RemoveTaskbarPin(app.PackageName);
                        else PinAppToTaskbar(app);
                        break;
                    case 3:
                        try
                        {
                            var intent = new global::Android.Content.Intent(
                                "android.settings.APPLICATION_DETAILS_SETTINGS",
                                global::Android.Net.Uri.Parse("package:" + app.PackageName));
                            StartActivity(intent);
                        }
                        catch (global::Android.Content.ActivityNotFoundException)
                        {
                            Toast.MakeText(this, "App details are not available on this device.", ToastLength.Short)?.Show();
                        }
                        break;
                }
            })
            .SetNegativeButton("Cancel", (_, _) => { })
            .Show();
    }

    private void ShowGroupPickerForAddingApps()
    {
        var groups = _state.Groups.OrderBy(group => group.Order).ToArray();
        if (groups.Length == 0)
        {
            CreateGroup();
            return;
        }

        var labels = groups.Select(group => $"{group.Title}  ·  {group.Tiles.Count}").ToArray();
        new AlertDialog.Builder(this)
            .SetTitle("Choose a Home group")
            .SetItems(labels, (_, args) => ShowAppPicker(groups[args.Which].Id))
            .SetNegativeButton("Cancel", (_, _) => { })
            .Show();
    }

    private void ShowAppPicker(string groupId)
    {
        var group = _state.Groups.FirstOrDefault(item => item.Id == groupId);
        if (group is null)
        {
            Toast.MakeText(this, "That Home group is no longer available.", ToastLength.Short)?.Show();
            return;
        }

        var pinnedPackages = _state.Groups.SelectMany(item => item.Tiles)
            .Where(tile => tile.Content.Provider == "android")
            .Select(tile => tile.Content.Key)
            .ToHashSet(StringComparer.Ordinal);
        var apps = (_appCatalog?.Search("") ?? Array.Empty<InstalledApp>())
            .Where(app => !pinnedPackages.Contains(app.PackageName))
            .OrderBy(app => app.Label, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();
        if (apps.Length == 0)
        {
            Toast.MakeText(this, "All launchable apps are already on Home.", ToastLength.Short)?.Show();
            return;
        }

        var names = apps.Select(app => app.Label).ToArray();
        var dialog = new AlertDialog.Builder(this);
        dialog.SetTitle("Add app to " + group.Title);
        dialog.SetItems(names, (_, args) => PinApp(apps[args.Which], groupId));
        dialog.SetNegativeButton("Cancel", (_, _) => { });
        dialog.Show();
    }

    private void ShowAppPickerForSingle(InstalledApp app)
    {
        var group = _state.Groups.OrderBy(x => x.Order).First();
        PinApp(app, group.Id);
    }

    private void PinApp(InstalledApp app, string groupId)
    {
        if (_state.Groups.SelectMany(x => x.Tiles).Any(x => x.Content.Provider == "android" && x.Content.Key == app.PackageName))
        {
            Toast.MakeText(this, "This app is already pinned.", ToastLength.Short)?.Show();
            return;
        }
        var groups = _state.Groups.Select(group =>
        {
            if (group.Id != groupId) return group;
            var tile = new LauncherTile(
                Guid.NewGuid().ToString("N"), group.Id, group.Tiles.Count, LauncherTileSize.Standard,
                app.Label, "Tap to open", "▣", new TileContentReference("android", app.PackageName));
            return group with { Tiles = group.Tiles.Append(tile).ToArray() };
        }).ToArray();
        _state = _state with { Groups = groups };
        SaveState();
        ShowScreen("home");
    }

    private void ShowTileOptions(LauncherTile tile)
    {
        FluentActionSheet.Show(this, tile.Title,
        [
            new FluentMenuAction("resize", "Resize", "Choose a Home tile size."),
            new FluentMenuAction("up", "Move up", "Move this tile earlier in its group."),
            new FluentMenuAction("down", "Move down", "Move this tile later in its group."),
            new FluentMenuAction("remove", "Remove from Home", "This only removes the tile; the app remains installed.", true, true)
        ],
        action =>
        {
            switch (action)
            {
                case "resize": ShowResizeOptions(tile); break;
                case "up": MoveTile(tile, -1); break;
                case "down": MoveTile(tile, 1); break;
                case "remove": RemoveTile(tile); break;
            }
        }, _surface, _primary, _accent, _muted);
    }

    private void ShowResizeOptions(LauncherTile tile)
    {
        var presets = HomeTileGeometry.All;
        var current = tile.Geometry ?? HomeTileGeometry.FromLegacySize(tile.Size);
        var labels = presets.Select(item =>
            $"{item.Columns}×{item.Rows}" +
            (item.Preset == current ? "  ✓" : "") +
            (item.PreferIconOnly ? " · Icon" : "")).ToArray();
        new AlertDialog.Builder(this)
            .SetTitle("Tile size")
            .SetItems(labels, (_, args) =>
            {
                var preset = presets[args.Which].Preset;
                UpdateTile(tile, tile with { Geometry = preset });
            })
            .SetNegativeButton("Cancel", (_, _) => { })
            .Show();
    }


    private string GetTaskbarCapacityLabel() => _taskbarPinCapacity switch
    {
        4 => "Minimal · 4 apps",
        6 => "Compact · 6 apps",
        8 => "Balanced · 8 apps",
        12 => "Expanded · 12 apps",
        _ => "Balanced · 8 apps"
    };

    private void ShowTaskbarCapacityPicker()
    {
        var capacities = new[] { 4, 6, 8, 12 };
        var labels = new[] { "Minimal · 4 apps", "Compact · 6 apps", "Balanced · 8 apps", "Expanded · 12 apps" };
        new AlertDialog.Builder(this)
            .SetTitle("Pinned app capacity")
            .SetItems(labels, (_, args) =>
            {
                var capacity = capacities[args.Which];
                if (_taskbarPinnedPackages.Count > capacity)
                {
                    Toast.MakeText(this,
                        $"Unpin {_taskbarPinnedPackages.Count - capacity} app(s) before reducing capacity.",
                        ToastLength.Short)?.Show();
                    return;
                }
                _taskbarPinCapacity = capacity;
                GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private)
                    ?.Edit()?.PutInt(TaskbarCapacityKey, capacity)?.Apply();
                PersistTaskbarProfile();
                RefreshDock();
                ShowScreen("customize");
            })
            .SetNegativeButton("Cancel", (_, _) => { })
            .Show();
    }

    private void ShowTaskbarDensityPicker()
    {
        var values = new[] { "Comfortable", "Compact" };
        new AlertDialog.Builder(this)
            .SetTitle("Taskbar density")
            .SetItems(values, (_, args) =>
            {
                _taskbarCompactDensity = args.Which == 1;
                GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private)
                    ?.Edit()?.PutString(TaskbarDensityKey, _taskbarCompactDensity ? "compact" : "comfortable")?.Apply();
                PersistTaskbarProfile();
                RefreshDock();
                ShowScreen("customize");
            })
            .SetNegativeButton("Cancel", (_, _) => { })
            .Show();
    }


    private void LoadTaskbarQuickActions(global::Android.Content.ISharedPreferences? preferences)
    {
        var raw = preferences?.GetString(TaskbarQuickActionsKey, null);
        if (string.IsNullOrWhiteSpace(raw)) return;

        try
        {
            var saved = JsonSerializer.Deserialize<List<string>>(raw) ?? [];
            _taskbarQuickActionIds = saved
                .Select(TaskbarQuickActionCatalog.Find)
                .Where(item => item is not null &&
                    item.Capability is TaskbarQuickActionCapability.SystemPanel
                        or TaskbarQuickActionCapability.SettingsDestination)
                .Cast<TaskbarQuickActionDescriptor>()
                .Select(item => item.Id)
                .Distinct(StringComparer.Ordinal)
                .ToList();
        }
        catch (JsonException)
        {
            // Keep the safe built-in defaults if preferences are corrupt.
        }
    }

    private void ShowTaskbarQuickActionPicker()
    {
        var catalogActions = TaskbarQuickActionCatalog.All
            .Where(item => item.Capability is TaskbarQuickActionCapability.SystemPanel
                or TaskbarQuickActionCapability.SettingsDestination)
            .ToList();
        var selected = new HashSet<string>(_taskbarQuickActionIds, StringComparer.Ordinal);
        var actions = _taskbarQuickActionIds
            .Select(TaskbarQuickActionCatalog.Find)
            .Where(item => item is not null &&
                catalogActions.Any(available => StringComparer.Ordinal.Equals(available.Id, item.Id)))
            .Cast<TaskbarQuickActionDescriptor>()
            .Concat(catalogActions.Where(item => !selected.Contains(item.Id)))
            .ToList();
        var container = new LinearLayout(this) { Orientation = Orientation.Vertical };
        container.SetPadding(Dp(8), Dp(4), Dp(8), Dp(4));

        void RebuildRows()
        {
            container.RemoveAllViews();
            for (var index = 0; index < actions.Count; index++)
            {
                var rowIndex = index;
                var action = actions[rowIndex];
                var row = new LinearLayout(this) { Orientation = Orientation.Horizontal };
                row.SetGravity(GravityFlags.CenterVertical);
                var check = new CheckBox(this)
                {
                    Text = action.Title,
                    Checked = selected.Contains(action.Id),
                    ContentDescription = $"Show {action.Title} in the taskbar"
                };
                check.SetTextColor(_primary);
                check.CheckedChange += (_, args) =>
                {
                    if (args.IsChecked) selected.Add(action.Id);
                    else selected.Remove(action.Id);
                };
                row.AddView(check, new LinearLayout.LayoutParams(0, Dp(48), 1));

                var up = new Button(this) { Text = "↑", ContentDescription = $"Move {action.Title} earlier" };
                up.SetAllCaps(false);
                up.Enabled = rowIndex > 0;
                up.Click += (_, _) =>
                {
                    if (rowIndex <= 0) return;
                    (actions[rowIndex - 1], actions[rowIndex]) = (actions[rowIndex], actions[rowIndex - 1]);
                    RebuildRows();
                };
                row.AddView(up, new LinearLayout.LayoutParams(Dp(48), Dp(48)));

                var down = new Button(this) { Text = "↓", ContentDescription = $"Move {action.Title} later" };
                down.SetAllCaps(false);
                down.Enabled = rowIndex < actions.Count - 1;
                down.Click += (_, _) =>
                {
                    if (rowIndex >= actions.Count - 1) return;
                    (actions[rowIndex + 1], actions[rowIndex]) = (actions[rowIndex], actions[rowIndex + 1]);
                    RebuildRows();
                };
                row.AddView(down, new LinearLayout.LayoutParams(Dp(48), Dp(48)));
                container.AddView(row, MatchWrap(bottom: 2));
            }
        }

        RebuildRows();
        var scroll = new ScrollView(this) { FillViewport = false };
        scroll.AddView(container, new global::Android.Widget.FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
        new AlertDialog.Builder(this)
            .SetTitle("Taskbar quick actions")
            .SetMessage("Choose visible actions and use the arrows to set their order.")
            .SetView(scroll)
            .SetPositiveButton("Save", (_, _) =>
            {
                _taskbarQuickActionIds = actions
                    .Where(item => selected.Contains(item.Id))
                    .Select(item => item.Id)
                    .ToList();
                var json = JsonSerializer.Serialize(_taskbarQuickActionIds);
                GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private)
                    ?.Edit()?.PutString(TaskbarQuickActionsKey, json)?.Apply();
                PersistTaskbarProfile();
                RefreshDock();
                ShowScreen("customize");
            })
            .SetNegativeButton("Cancel", (_, _) => { })
            .Show();
    }

    private void ToggleTaskbarLabels()
    {
        _taskbarShowLabels = !_taskbarShowLabels;
        GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private)
            ?.Edit()?.PutBoolean(TaskbarLabelsKey, _taskbarShowLabels)?.Apply();
        PersistTaskbarProfile();
        RefreshDock();
        ShowScreen("customize");
    }

    private void ShowTileDensityPicker()
    {
        var values = new[] { "Compact", "Balanced", "Comfortable" };
        new AlertDialog.Builder(this)
            .SetTitle("Home tile density")
            .SetItems(values, (_, args) =>
            {
                var density = values[args.Which].ToLowerInvariant();
                _state = _state with
                {
                    Preferences = _state.Preferences with { Density = density }
                };
                SaveState();
                ShowScreen("customize");
            })
            .SetNegativeButton("Cancel", (_, _) => { })
            .Show();
    }

    private string GetTileDensityLabel()
    {
        var value = _state.Preferences.Density;
        return string.IsNullOrWhiteSpace(value)
            ? "Balanced"
            : char.ToUpperInvariant(value[0]) + value[1..].ToLowerInvariant();
    }

    private int GetTileGapDp() => _state.Preferences.Density.ToLowerInvariant() switch
    {
        "compact" => Math.Max(4, _experiencePack.TileGapDp - 2),
        "comfortable" => _experiencePack.TileGapDp + 4,
        _ => _experiencePack.TileGapDp
    };

    private int GetTileHeight(LauncherTileSize size, HomeTileGeometry geometry)
    {
        var baseHeight = 72 + Math.Max(0, geometry.Rows - 1) * 52;
        var adjustment = _state.Preferences.Density.ToLowerInvariant() switch
        {
            "compact" => -10,
            "comfortable" => 12,
            _ => 0
        };
        return Math.Max(56, baseHeight + adjustment);
    }

    private void MoveTile(LauncherTile tile, int direction)
    {
        var group = _state.Groups.First(x => x.Id == tile.GroupId);
        var ordered = group.Tiles.OrderBy(x => x.Order).ToList();
        var index = ordered.FindIndex(x => x.Id == tile.Id);
        var next = index + direction;
        if (index < 0 || next < 0 || next >= ordered.Count) return;
        (ordered[index], ordered[next]) = (ordered[next], ordered[index]);
        var reordered = ordered.Select((x, i) => x with { Order = i }).ToArray();
        _state = _state with { Groups = _state.Groups.Select(x => x.Id == group.Id ? x with { Tiles = reordered } : x).ToArray() };
        SaveState();
        ShowScreen("home");
    }

    private void RemoveTile(LauncherTile tile)
    {
        _state = _state with
        {
            Groups = _state.Groups.Select(group => group.Id == tile.GroupId
                ? group with { Tiles = group.Tiles.Where(x => x.Id != tile.Id).Select((x, i) => x with { Order = i }).ToArray() }
                : group).ToArray()
        };
        SaveState();
        ShowScreen("home");
    }

    private void UpdateTile(LauncherTile oldTile, LauncherTile newTile)
    {
        _state = _state with
        {
            Groups = _state.Groups.Select(group => group.Id == oldTile.GroupId
                ? group with { Tiles = group.Tiles.Select(x => x.Id == oldTile.Id ? newTile : x).ToArray() }
                : group).ToArray()
        };
        SaveState();
        ShowScreen("home");
    }

    private void CreateGroup()
    {
        var input = new EditText(this) { Hint = "Group name" };
        var dialog = new AlertDialog.Builder(this);
        dialog.SetTitle("New Home group");
        dialog.SetView(input);
        dialog.SetPositiveButton("Create", (_, _) =>
        {
            var name = input.Text?.Trim();
            if (string.IsNullOrWhiteSpace(name)) return;
            var group = new LauncherGroup(Guid.NewGuid().ToString("N"), name, _state.Groups.Count, Array.Empty<LauncherTile>());
            _state = _state with { Groups = _state.Groups.Append(group).ToArray() };
            SaveState();
            ShowScreen("home");
        });
        dialog.SetNegativeButton("Cancel", (_, _) => { });
        dialog.Show();
    }

    private Color GetTileSurfaceColor(LauncherTile tile)
    {
        if (!_experiencePack.UseStrongTileColor) return _surface;
        var palette = _experiencePack.Id switch
        {
            "metro-fluent" => new[] { "#155E75", "#164E63", "#1E4976", "#245B5B" },
            "xp-nostalgia" => new[] { "#0078D4", "#008272", "#6B2D91", "#C239B3", "#D83B01", "#498205", "#8764B8", "#CA5010" },
            _ => new[] { "#0078D4", "#008272", "#1E4976", "#245B5B" }
        };
        var key = tile.Content.Provider == "android" ? tile.Content.Key : tile.Id;
        var index = (key ?? tile.Id).Aggregate(0, (sum, character) => sum + character) % palette.Length;
        return Color.ParseColor(palette[index]);
    }

    private void ShowExperiencePackPicker()
    {
        var packs = ExperiencePackTokens.All;
        var labels = packs.Select(x => x.DisplayName + (x.Id == _state.Preferences.ExperiencePackId ? "  ✓" : "")).ToArray();
        var dialog = new AlertDialog.Builder(this);
        dialog.SetTitle("Choose your experience");
        dialog.SetItems(labels, (_, args) =>
        {
            var selected = packs[args.Which];
            _state = _state with { Preferences = _state.Preferences with { ExperiencePackId = selected.Id } };
            SaveState();
            ApplyThemeColors();
            ApplySystemBars();
            ShowScreen("customize");
        });
        dialog.SetNegativeButton("Cancel", (_, _) => { });
        dialog.Show();
    }

    private void ToggleTheme()
    {
        _lightTheme = !_lightTheme;
        GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private)
            ?.Edit()?.PutBoolean("light-theme", _lightTheme)?.Apply();
        _state = _state with { Preferences = _state.Preferences with { ThemeMode = _lightTheme ? "light" : "dark" } };
        SaveState();
        ApplyThemeColors();
        ApplySystemBars();
        ShowScreen(_screen);
    }

    private void LaunchApp(string packageName)
    {
        try
        {
            var intent = PackageManager?.GetLaunchIntentForPackage(packageName);
            if (intent is null)
            {
                Toast.MakeText(this, "This app is not currently launchable.", ToastLength.Short)?.Show();
                return;
            }
            if (_taskbarExpanded || _taskbarPeek)
            {
                _taskbarExpanded = false;
                _taskbarPeek = false;
                RefreshDock();
            }
            StartActivity(intent);
        }
        catch (global::Android.Content.ActivityNotFoundException)
        {
            Toast.MakeText(this, "This app is no longer available.", ToastLength.Short)?.Show();
        }
        catch (global::Java.Lang.SecurityException)
        {
            Toast.MakeText(this, "Android blocked this launch.", ToastLength.Short)?.Show();
        }
    }

    private LinearLayout CreateDock()
    {
        var dock = new LinearLayout(this) { Orientation = Orientation.Vertical };
        dock.SetGravity(GravityFlags.Center);
        dock.SetBackgroundColor(_canvas);

        if (_taskbarExpanded || _taskbarPeek)
        {
            var workspace = new LinearLayout(this) { Orientation = Orientation.Vertical };
            workspace.SetPadding(Dp(14), Dp(8), Dp(14), Dp(4));
            var workspaceBackground = RoundedSurface(_surface, 20);
            workspaceBackground.SetStroke(Dp(1),
                Color.ParseColor(_lightTheme ? "#D5E0E7" : "#3A5062"));
            workspace.Background = workspaceBackground;
            workspace.Elevation = Dp(12);
            var grip = new TextView(this)
            {
                Text = "━━━━",
                TextSize = 15,
                Gravity = GravityFlags.Center,
                Clickable = true,
                Focusable = true,
                ContentDescription = "Swipe up to expand Workspace or down to peek"
            };
            grip.SetTextColor(_muted);
            grip.SetMinimumHeight(Dp(32));
            grip.SetOnTouchListener(new WorkspaceGripTouchListener(this));
            workspace.AddView(grip, new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent, Dp(32)));

            var heading = new TextView(this)
            {
                Text = "PINNED APPS",
                TextSize = 10,
                Gravity = GravityFlags.CenterVertical,
                ContentDescription = "Pinned apps"
            };
            heading.SetTypeface(null, global::Android.Graphics.TypefaceStyle.Bold);
            heading.SetTextColor(_accent);
            workspace.AddView(heading, new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent, Dp(22)));

            var available = _appCatalog?.Search("") ?? Array.Empty<InstalledApp>();
            var pinned = _taskbarPinnedPackages
                .Select(packageName => available.FirstOrDefault(app =>
                    StringComparer.Ordinal.Equals(app.PackageName, packageName)))
                .Where(app => app is not null)
                .Cast<InstalledApp>()
                .Take(_taskbarPinCapacity)
                .ToArray();
            if (pinned.Length == 0)
            {
                var empty = new TextView(this)
                {
                    Text = "No pinned apps yet. Long-press an app in Apps to add it here.",
                    TextSize = 12,
                    Gravity = GravityFlags.CenterVertical,
                    ContentDescription = "No pinned apps yet"
                };
                empty.SetTextColor(_muted);
                workspace.AddView(empty, new LinearLayout.LayoutParams(
                    ViewGroup.LayoutParams.MatchParent, Dp(66)));
            }
            else
            {
                for (var offset = 0; offset < pinned.Length; offset += 4)
                {
                    var gridRow = new LinearLayout(this) { Orientation = Orientation.Horizontal };
                    for (var column = 0; column < 4; column++)
                    {
                        var index = offset + column;
                        if (index < pinned.Length)
                            gridRow.AddView(CreateTaskbarAppCell(pinned[index]),
                                new LinearLayout.LayoutParams(0, Dp(_taskbarCompactDensity ? 72 : 80), 1)
                                { LeftMargin = Dp(2), RightMargin = Dp(2) });
                        else
                            gridRow.AddView(new View(this), new LinearLayout.LayoutParams(0, Dp(1), 1));
                    }
                    workspace.AddView(gridRow, MatchWrap(bottom: 2));
                }
            }
            var quickActionHeading = new TextView(this)
            {
                Text = "QUICK ACTIONS",
                TextSize = 10,
                Gravity = GravityFlags.CenterVertical,
                ContentDescription = "Quick actions"
            };
            quickActionHeading.SetTypeface(null, global::Android.Graphics.TypefaceStyle.Bold);
            quickActionHeading.SetTextColor(_accent);
            workspace.AddView(quickActionHeading, new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent, Dp(24)) { TopMargin = Dp(8) });
            workspace.AddView(TaskbarQuickActionPanel.Create(
                this, _taskbarQuickActionIds, _surface, _accent, _primary),
                new LinearLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));

            var settingsAction = CreateActionSurface("⚙", "Workspace settings", "Customize sections and launcher behavior");
            settingsAction.Click += (_, _) => { _taskbarExpanded = false; _taskbarPeek = false; ShowScreen("customize"); };
            workspace.AddView(settingsAction, MatchWrap(top: 10, bottom: 12));

            var scroll = new ScrollView(this)
            {
                FillViewport = false,
                VerticalScrollBarEnabled = true
            };
            scroll.SetClipToPadding(false);
            scroll.SetPadding(0, 0, 0, Dp(14));
            scroll.AddView(workspace, new global::Android.Widget.FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
            dock.AddView(scroll, new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent, 0, 1));
        }

        // A single floating surface makes the four destinations read as one mobile dock.
        var navigation = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        navigation.SetGravity(GravityFlags.Center);
        navigation.SetPadding(Dp(6), Dp(4), Dp(6), Dp(4));
        navigation.Background = RoundedSurface(Color.ParseColor(_lightTheme ? "#E8EEF3" : "#1B2936"), 24);
        navigation.Elevation = Dp(8);

        AddDockButton(navigation, "⌂", "Home", "home");
        AddDockButton(navigation, "⌕", "Search", "search");
        AddDockButton(navigation, "▦", "Apps", "apps");
        AddDockButton(navigation, "▤", "Workspace", "workspace");

        var navigationFrame = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        navigationFrame.SetGravity(GravityFlags.Center);
        navigationFrame.AddView(navigation, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, Dp(68))
        { LeftMargin = Dp(12), RightMargin = Dp(12), TopMargin = Dp(2), BottomMargin = Dp(4) });
        dock.AddView(navigationFrame, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, Dp(76)));
        return dock;
    }

    private sealed class WorkspaceGripTouchListener(MainActivity activity)
        : Java.Lang.Object, View.IOnTouchListener
    {
        private float _downY;

        public bool OnTouch(View? view, MotionEvent? motionEvent)
        {
            if (motionEvent is null) return false;
            switch (motionEvent.ActionMasked)
            {
                case MotionEventActions.Down:
                    view?.Parent?.RequestDisallowInterceptTouchEvent(true);
                    _downY = motionEvent.GetY();
                    return true;
                case MotionEventActions.Up:
                    var delta = motionEvent.GetY() - _downY;
                    if (Math.Abs(delta) >= activity.Dp(28))
                    {
                        if (delta < 0)
                        {
                            activity._taskbarPeek = false;
                            activity._taskbarExpanded = true;
                        }
                        else if (activity._taskbarExpanded)
                        {
                            activity._taskbarExpanded = false;
                            activity._taskbarPeek = true;
                        }
                        else
                        {
                            activity._taskbarExpanded = false;
                            activity._taskbarPeek = false;
                        }
                        activity.RefreshDock();
                    }
                    view?.Parent?.RequestDisallowInterceptTouchEvent(false);
                    return true;
                case MotionEventActions.Cancel:
                    view?.Parent?.RequestDisallowInterceptTouchEvent(false);
                    return true;
                default:
                    return true;
            }
        }
    }

    private View CreateTaskbarAppCell(InstalledApp app)
    {
        var cell = new LinearLayout(this)
        {
            Orientation = Orientation.Vertical,
            Clickable = true,
            Focusable = true,
            LongClickable = true,
            ContentDescription = "Launch " + app.Label + " from taskbar"
        };
        cell.SetGravity(GravityFlags.Center);
        var icon = new ImageView(this) { ContentDescription = app.Label, Clickable = false, Focusable = false };
        try { icon.SetImageDrawable(PackageManager?.GetApplicationIcon(app.PackageName)); }
        catch (global::Android.Content.PM.PackageManager.NameNotFoundException) { }
        icon.SetScaleType(ImageView.ScaleType.FitCenter);
        cell.AddView(icon, new LinearLayout.LayoutParams(Dp(40), Dp(40)));
        if (_taskbarShowLabels)
        {
            var label = new TextView(this)
            {
                Text = app.Label,
                TextSize = 10,
                Gravity = GravityFlags.Center,
                Ellipsize = global::Android.Text.TextUtils.TruncateAt.End,
                Clickable = false,
                Focusable = false
            };
            label.SetMaxLines(1);
            label.SetTextColor(_primary);
            cell.AddView(label, new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent, Dp(22)));
        }
        cell.Click += (_, _) => LaunchApp(app.PackageName);
        cell.LongClick += (_, args) =>
        {
            args.Handled = true;
            ShowTaskbarPinActions(app);
        };
        return cell;
    }


    private void ShowTaskbarPinActions(InstalledApp app)
    {
        var currentIndex = _taskbarPinnedPackages.FindIndex(
            packageName => StringComparer.Ordinal.Equals(packageName, app.PackageName));
        if (currentIndex < 0) return;

        var options = new List<string> { "Launch" };
        if (currentIndex > 0) options.Add("Move earlier");
        if (currentIndex < _taskbarPinnedPackages.Count - 1) options.Add("Move later");
        options.Add("Unpin from Taskbar");
        options.Add("App info");

        new AlertDialog.Builder(this)
            .SetTitle(app.Label)
            .SetItems(options.ToArray(), (_, args) =>
            {
                switch (options[args.Which])
                {
                    case "Launch":
                        LaunchApp(app.PackageName);
                        break;
                    case "Move earlier":
                        MoveTaskbarPin(app.PackageName, -1);
                        break;
                    case "Move later":
                        MoveTaskbarPin(app.PackageName, 1);
                        break;
                    case "Unpin from Taskbar":
                        RemoveTaskbarPin(app.PackageName);
                        break;
                    case "App info":
                        OpenTaskbarAppInfo(app.PackageName);
                        break;
                }
            })
            .SetNegativeButton("Cancel", (_, _) => { })
            .Show();
    }

    private void MoveTaskbarPin(string packageName, int direction)
    {
        var currentIndex = _taskbarPinnedPackages.FindIndex(
            value => StringComparer.Ordinal.Equals(value, packageName));
        var nextIndex = currentIndex + direction;
        if (currentIndex < 0 || nextIndex < 0 || nextIndex >= _taskbarPinnedPackages.Count)
            return;

        (_taskbarPinnedPackages[currentIndex], _taskbarPinnedPackages[nextIndex]) =
            (_taskbarPinnedPackages[nextIndex], _taskbarPinnedPackages[currentIndex]);
        PersistTaskbarPins();
        RefreshDock();
    }

    private void OpenTaskbarAppInfo(string packageName)
    {
        try
        {
            var intent = new global::Android.Content.Intent(
                "android.settings.APPLICATION_DETAILS_SETTINGS",
                global::Android.Net.Uri.Parse("package:" + packageName));
            StartActivity(intent);
        }
        catch (global::Android.Content.ActivityNotFoundException)
        {
            Toast.MakeText(this, "App details are not available on this device.", ToastLength.Short)?.Show();
        }
    }

    private void LoadTaskbarPins(global::Android.Content.ISharedPreferences? preferences)
    {
        var raw = preferences?.GetString(TaskbarPinsKey, null);
        if (string.IsNullOrWhiteSpace(raw)) return;
        try
        {
            _taskbarPinnedPackages = JsonSerializer.Deserialize<List<string>>(raw) ?? [];
        }
        catch (JsonException)
        {
            _taskbarPinnedPackages = [];
        }
        _taskbarPinnedPackages = _taskbarPinnedPackages
            .Where(packageName => !string.IsNullOrWhiteSpace(packageName))
            .Distinct(StringComparer.Ordinal)
            .Take(_taskbarPinCapacity)
            .ToList();
    }

    private void PersistTaskbarPins()
    {
        var json = JsonSerializer.Serialize(_taskbarPinnedPackages);
        GetSharedPreferences(PreferencesName, global::Android.Content.FileCreationMode.Private)
            ?.Edit()?.PutString(TaskbarPinsKey, json)?.Apply();
        PersistTaskbarProfile();
    }

    private void PinAppToTaskbar(InstalledApp app)
    {
        global::Android.Util.Log.Info("ML.TaskbarSmoke",
            $"PIN_BEGIN package={app.PackageName} label={app.Label} screen={_screen} query={_searchQuery} pins={_taskbarPinnedPackages.Count} expanded={_taskbarExpanded}");
        if (_taskbarPinnedPackages.Contains(app.PackageName, StringComparer.Ordinal))
        {
            global::Android.Util.Log.Info("ML.TaskbarSmoke",
                $"PIN_ALREADY_PRESENT package={app.PackageName} pins={_taskbarPinnedPackages.Count}");
            Toast.MakeText(this, app.Label + " is already pinned to the taskbar.", ToastLength.Short)?.Show();
            _taskbarExpanded = true;
            _taskbarPeek = false;
            ShowScreen(_screen);
            return;
        }
        if (_taskbarPinnedPackages.Count >= _taskbarPinCapacity)
        {
            global::Android.Util.Log.Warn("ML.TaskbarSmoke",
                $"PIN_REJECTED_CAPACITY package={app.PackageName} pins={_taskbarPinnedPackages.Count} capacity={_taskbarPinCapacity}");
            Toast.MakeText(this, $"Taskbar is full ({_taskbarPinCapacity} apps). Increase capacity or remove a pin.", ToastLength.Short)?.Show();
            return;
        }
        _taskbarPinnedPackages.Add(app.PackageName);
        PersistTaskbarPins();
        Toast.MakeText(this, app.Label + " pinned to taskbar.", ToastLength.Short)?.Show();
        _taskbarExpanded = true;
        _taskbarPeek = false;
        global::Android.Util.Log.Info("ML.TaskbarSmoke",
            $"PIN_COMMIT package={app.PackageName} pins={_taskbarPinnedPackages.Count} expanded={_taskbarExpanded} screen={_screen}");
        ShowScreen(_screen);
    }

    private void RemoveTaskbarPin(string packageName)
    {
        _taskbarPinnedPackages.RemoveAll(value => StringComparer.Ordinal.Equals(value, packageName));
        PersistTaskbarPins();
        RefreshDock();
        Toast.MakeText(this, "Removed from taskbar.", ToastLength.Short)?.Show();
    }

    private void PruneTaskbarPins(IReadOnlyList<InstalledApp> installedApps)
    {
        var installed = installedApps.Select(app => app.PackageName)
            .ToHashSet(StringComparer.Ordinal);
        var before = _taskbarPinnedPackages.Count;
        _taskbarPinnedPackages.RemoveAll(packageName => !installed.Contains(packageName));
        if (_taskbarPinnedPackages.Count != before)
        {
            PersistTaskbarPins();
            RefreshDock();
        }
    }

    private int GetDockHeightPx()
    {
        if (_taskbarPeek) return Dp(220);
        if (!_taskbarExpanded) return Dp(76);
        var density = Resources?.DisplayMetrics?.Density ?? 1f;
        var heightDp = (Resources?.DisplayMetrics?.HeightPixels ?? 800) / density;
        var workspaceHeight = Math.Clamp((int)Math.Round(heightDp * 0.58f), 240, 520);
        return Dp(workspaceHeight + 76);
    }

    private void RefreshDock()
    {
        if (_root is null) return;
        var timer = System.Diagnostics.Stopwatch.StartNew();
        while (_root.ChildCount > 1)
            _root.RemoveViewAt(1);
        var height = GetDockHeightPx();
        _root.AddView(CreateDock(), new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, height));
        global::Android.Util.Log.Info("ML.Performance",
            $"workspace_transition expanded={_taskbarExpanded} dock_height_px={height} elapsed_ms={timer.ElapsedMilliseconds}");
    }

    private void AddDockButton(LinearLayout dock, string glyph, string label, string destination)
    {
        var isWorkspace = StringComparer.Ordinal.Equals(destination, "workspace");
        var selected = isWorkspace ? (_taskbarExpanded || _taskbarPeek) : _screen == destination;
        var button = new LinearLayout(this) { Orientation = Orientation.Vertical };
        button.SetGravity(GravityFlags.Center);
        button.Clickable = true;
        button.Focusable = true;
        button.ContentDescription = isWorkspace
            ? (_taskbarExpanded ? "Workspace, expanded. Tap to collapse." : _taskbarPeek ? "Workspace, peek. Tap to expand." : "Workspace, collapsed. Tap to expand.")
            : selected ? $"{label}, selected" : label;
        button.Selected = selected;
        button.SetPadding(Dp(3), Dp(4), Dp(3), Dp(4));
        button.Background = RoundedSurface(
            selected
                ? Color.ParseColor(_lightTheme ? "#D2E5EC" : "#294653")
                : Color.Transparent, 17);

        var icon = new TextView(this)
        {
            Text = glyph,
            TextSize = 22,
            Gravity = GravityFlags.Center,
            Clickable = false,
            Focusable = false
        };
        icon.SetTextColor(selected ? _accent : _muted);
        button.AddView(icon, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, Dp(28)));

        var title = new TextView(this)
        {
            Text = label,
            TextSize = 10,
            Gravity = GravityFlags.Center,
            Clickable = false,
            Focusable = false
        };
        title.SetSingleLine(true);
        title.SetTypeface(null, selected
            ? global::Android.Graphics.TypefaceStyle.Bold
            : global::Android.Graphics.TypefaceStyle.Normal);
        title.SetTextColor(selected ? _primary : _muted);
        button.AddView(title, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, Dp(18)));

        button.Click += (_, _) =>
        {
            if (isWorkspace)
            {
                global::Android.Util.Log.Info("ML.Workspace",
                    $"workspace_navigation_clicked expanded={_taskbarExpanded} peek={_taskbarPeek}");
            {
                if (_taskbarPeek)
                {
                    _taskbarPeek = false;
                    _taskbarExpanded = true;
                }
                else if (_taskbarExpanded)
                {
                    _taskbarExpanded = false;
                    _taskbarPeek = false;
                }
                else
                {
                    _taskbarExpanded = true;
                    _taskbarPeek = false;
                }
                RefreshDock();
                return;
            }
            _taskbarExpanded = false;
            _taskbarPeek = false;
            ShowScreen(destination);
        };
        dock.AddView(button, new LinearLayout.LayoutParams(0, Dp(56), 1)
        { LeftMargin = Dp(2), RightMargin = Dp(2) });
    }

    private View CreateActionSurface(string glyph, string title, string detail)
    {
        var surface = new LinearLayout(this)
        {
            Orientation = Orientation.Horizontal,
            Background = RoundedSurface(_surface, 18),
            Clickable = true,
            Focusable = true
        };
        surface.SetGravity(GravityFlags.CenterVertical);
        surface.SetPadding(Dp(16), Dp(14), Dp(16), Dp(14));
        var icon = new TextView(this) { Text = glyph, TextSize = 25, Gravity = GravityFlags.Center };
        icon.SetTextColor(_accent);
        surface.AddView(icon, new LinearLayout.LayoutParams(Dp(42), Dp(44)));
        var labels = new LinearLayout(this) { Orientation = Orientation.Vertical };
        labels.SetPadding(Dp(10), 0, 0, 0);
        AddText(labels, title, 15, _primary, true, 0, 2);
        AddText(labels, detail, 12, _muted, false, 0, 0);
        surface.AddView(labels, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1));
        return surface;
    }

    private View CreateHomeSearchEntry()
    {
        var entry = new LinearLayout(this)
        {
            Orientation = Orientation.Horizontal,
            Background = RoundedSurface(_surface, 16),
            Clickable = true,
            Focusable = true,
            ContentDescription = "Search apps, settings, contacts, media and more"
        };
        entry.SetGravity(GravityFlags.CenterVertical);
        entry.SetPadding(Dp(12), Dp(2), Dp(14), Dp(2));

        var icon = new TextView(this)
        {
            Text = "⌕",
            TextSize = 25,
            Gravity = GravityFlags.Center
        };
        icon.SetTextColor(_accent);
        entry.AddView(icon, new LinearLayout.LayoutParams(Dp(34), Dp(44)));

        var prompt = new TextView(this)
        {
            Text = "Search apps, settings and more",
            TextSize = 14,
            Gravity = GravityFlags.CenterVertical
        };
        prompt.SetTextColor(_muted);
        entry.AddView(prompt, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.MatchParent, 1));

        var arrow = new TextView(this) { Text = "›", TextSize = 22, Gravity = GravityFlags.Center };
        arrow.SetTextColor(_muted);
        entry.AddView(arrow, new LinearLayout.LayoutParams(Dp(20), Dp(44)));
        return entry;
    }

    private void AddSetting(LinearLayout parent, string title, string detail, Action action)
    {
        var setting = CreateActionSurface("›", title, detail);
        setting.Click += (_, _) => action();
        parent.AddView(setting, MatchWrap(bottom: 10));
    }

    private void AddSmallButton(LinearLayout parent, string label, Action action)
    {
        var button = new TextView(this) { Text = label, TextSize = 12, Gravity = GravityFlags.Center, Clickable = true, Focusable = true };
        button.SetTextColor(_primary);
        button.SetPadding(Dp(10), Dp(12), Dp(10), Dp(12));
        button.Background = RoundedSurface(_surface, 12);
        button.Click += (_, _) => action();
        parent.AddView(button, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1)
        { LeftMargin = Dp(3), RightMargin = Dp(3) });
    }

    private void StyleInput(EditText input)
    {
        input.SetSingleLine(true);
        input.SetTextColor(_primary);
        input.SetHintTextColor(_muted);
        input.SetPadding(Dp(16), Dp(8), Dp(16), Dp(8));
        input.Background = RoundedSurface(_surface, 16);
    }

    private void AddText(LinearLayout parent, string value, float size, Color color,
        bool bold, int topMargin, int bottomMargin)
    {
        var label = new TextView(this)
        {
            Text = value,
            TextSize = size,
            Typeface = bold ? Typeface.DefaultBold : Typeface.Default
        };
        label.SetTextColor(color);
        label.SetPadding(0, Dp(topMargin), 0, Dp(bottomMargin));
        parent.AddView(label, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
    }

    private LinearLayout.LayoutParams MatchWrap(int top = 0, int bottom = 0) =>
        new(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent)
        { TopMargin = Dp(top), BottomMargin = Dp(bottom) };

    private LinearLayout.LayoutParams MatchFixed(int height, int bottom = 0) =>
        new(ViewGroup.LayoutParams.MatchParent, Dp(height)) { BottomMargin = Dp(bottom) };

    private GradientDrawable RoundedSurface(Color color, int radiusDp)
    {
        var shape = new GradientDrawable();
        shape.SetColor(color);
        shape.SetCornerRadius(Dp(radiusDp));
        return shape;
    }

    private int Dp(int value) => (int)(value * Resources!.DisplayMetrics!.Density + 0.5f);
}
