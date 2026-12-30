namespace MobileLauncher.Core;

/// <summary>A locally stored, independently switchable launcher configuration.</summary>
public sealed record LauncherProfile(
    string Id,
    string Name,
    LauncherState State,
    DateTimeOffset UpdatedAtUtc)
{
    public TaskbarConfiguration Taskbar { get; init; } = TaskbarConfiguration.CreateDefault();
    public TaskbarExperienceProfile TaskbarExperience { get; init; } = TaskbarExperienceProfile.CreateDefault();
    public WorkspaceSectionConfiguration Workspace { get; init; } = WorkspaceSectionConfiguration.CreateDefault();
}

/// <summary>Versioned profile catalog. The active profile is always an existing entry.</summary>
public sealed record LauncherProfileCatalog(
    int SchemaVersion,
    string ActiveProfileId,
    IReadOnlyList<LauncherProfile> Profiles);

/// <summary>
/// Pure profile-catalog operations. Persistence is deliberately supplied by the platform
/// adapter so Android can commit the complete catalog atomically in app-private storage.
/// </summary>
public static class LauncherProfileManager
{
    public const int CurrentSchemaVersion = 1;
    public const int MaximumProfiles = 20;
    public const int MaximumNameLength = 40;

    public static LauncherProfileCatalog CreateDefault(
        LauncherState state, DateTimeOffset? now = null, TaskbarConfiguration? taskbar = null,
        TaskbarExperienceProfile? taskbarExperience = null,
        WorkspaceSectionConfiguration? workspace = null)
    {
        ArgumentNullException.ThrowIfNull(state);
        EnsureValidState(state);
        var selectedTaskbar = taskbar ?? TaskbarConfiguration.CreateDefault();
        var selectedExperience = taskbarExperience ?? TaskbarExperienceProfile.CreateDefault();
        var selectedWorkspace = workspace ?? WorkspaceSectionConfiguration.CreateDefault();
        EnsureValidTaskbar(selectedTaskbar);
        EnsureValidTaskbarExperience(selectedExperience);
        EnsureValidWorkspace(selectedWorkspace);
        var profile = new LauncherProfile("default", "Default", state,
            (now ?? DateTimeOffset.UtcNow).ToUniversalTime())
        {
            Taskbar = selectedTaskbar,
            TaskbarExperience = selectedExperience,
            Workspace = selectedWorkspace
        };
        return new LauncherProfileCatalog(CurrentSchemaVersion, profile.Id, [profile]);
    }

    public static IReadOnlyList<string> Validate(LauncherProfileCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        var errors = new List<string>();
        if (catalog.SchemaVersion != CurrentSchemaVersion)
            errors.Add($"Unsupported profile catalog schema {catalog.SchemaVersion}.");
        if (catalog.Profiles is null)
        {
            errors.Add("The profile catalog has no profile collection.");
            return errors;
        }
        if (catalog.Profiles.Count is < 1 or > MaximumProfiles)
            errors.Add($"A profile catalog must contain between 1 and {MaximumProfiles} profiles.");

        var ids = new HashSet<string>(StringComparer.Ordinal);
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var profile in catalog.Profiles)
        {
            if (profile is null)
            {
                errors.Add("The profile catalog contains a null profile entry.");
                continue;
            }
            if (string.IsNullOrWhiteSpace(profile.Id) || !ids.Add(profile.Id))
                errors.Add($"Profile ID is empty or duplicated: '{profile.Id}'.");
            if (string.IsNullOrWhiteSpace(profile.Name) || profile.Name.Length > MaximumNameLength)
                errors.Add($"Profile '{profile.Id}' has an invalid name.");
            else if (!names.Add(profile.Name.Trim()))
                errors.Add($"Profile name is duplicated: '{profile.Name}'.");
            if (profile.State is null)
                errors.Add($"Profile '{profile.Id}' has no launcher state.");
            else
                errors.AddRange(LauncherStateValidator.Validate(profile.State)
                    .Select(error => $"Profile '{profile.Id}': {error}"));

            if (profile.Taskbar is null)
                errors.Add($"Profile '{profile.Id}' has no taskbar configuration.");
            else
                errors.AddRange(TaskbarConfiguration.Validate(profile.Taskbar)
                    .Select(error => $"Profile '{profile.Id}' taskbar: {error}"));
            if (profile.TaskbarExperience is null)
                errors.Add($"Profile '{profile.Id}' has no taskbar experience profile.");
            else
                errors.AddRange(TaskbarExperienceProfile.Validate(profile.TaskbarExperience)
                    .Select(error => $"Profile '{profile.Id}' taskbar experience: {error}"));
            if (profile.Workspace is null)
                errors.Add($"Profile '{profile.Id}' has no Workspace configuration.");
            else
                errors.AddRange(WorkspaceSectionConfiguration.Validate(profile.Workspace)
                    .Select(error => $"Profile '{profile.Id}' Workspace: {error}"));
        }

        if (string.IsNullOrWhiteSpace(catalog.ActiveProfileId) || !ids.Contains(catalog.ActiveProfileId))
            errors.Add("The active profile ID does not exist in the catalog.");
        return errors;
    }

    public static LauncherProfileCatalog Create(
        LauncherProfileCatalog catalog, string id, string name, LauncherState state,
        DateTimeOffset? now = null,
        TaskbarConfiguration? taskbar = null,
        TaskbarExperienceProfile? taskbarExperience = null,
        WorkspaceSectionConfiguration? workspace = null)
    {
        EnsureValidCatalog(catalog);
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("A profile ID is required.", nameof(id));
        EnsureValidName(name);
        if (catalog.Profiles.Count >= MaximumProfiles)
            throw new InvalidOperationException($"A maximum of {MaximumProfiles} profiles is supported.");
        if (catalog.Profiles.Any(x => StringComparer.Ordinal.Equals(x.Id, id)))
            throw new InvalidOperationException("A profile with this ID already exists.");
        if (catalog.Profiles.Any(x => StringComparer.OrdinalIgnoreCase.Equals(x.Name, name.Trim())))
            throw new InvalidOperationException("A profile with this name already exists.");
        EnsureValidState(state);
        var selectedTaskbar = taskbar ?? TaskbarConfiguration.CreateDefault();
        var selectedExperience = taskbarExperience ?? TaskbarExperienceProfile.CreateDefault();
        var selectedWorkspace = workspace ?? WorkspaceSectionConfiguration.CreateDefault();
        EnsureValidTaskbar(selectedTaskbar);
        EnsureValidTaskbarExperience(selectedExperience);
        EnsureValidWorkspace(selectedWorkspace);
        var profile = new LauncherProfile(id, name.Trim(), state,
            (now ?? DateTimeOffset.UtcNow).ToUniversalTime())
        {
            Taskbar = selectedTaskbar,
            TaskbarExperience = selectedExperience,
            Workspace = selectedWorkspace
        };
        return catalog with { Profiles = catalog.Profiles.Append(profile).ToArray() };
    }

    public static LauncherProfileCatalog Switch(LauncherProfileCatalog catalog, string profileId)
    {
        EnsureValidCatalog(catalog);
        if (!catalog.Profiles.Any(x => StringComparer.Ordinal.Equals(x.Id, profileId)))
            throw new KeyNotFoundException("The selected profile does not exist.");
        return catalog with { ActiveProfileId = profileId };
    }

    public static LauncherProfileCatalog Rename(LauncherProfileCatalog catalog, string profileId, string newName)
    {
        EnsureValidCatalog(catalog);
        EnsureValidName(newName);
        if (catalog.Profiles.Any(x => !StringComparer.Ordinal.Equals(x.Id, profileId) &&
            StringComparer.OrdinalIgnoreCase.Equals(x.Name, newName.Trim())))
            throw new InvalidOperationException("A profile with this name already exists.");
        var found = false;
        var profiles = catalog.Profiles.Select(profile =>
        {
            if (!StringComparer.Ordinal.Equals(profile.Id, profileId)) return profile;
            found = true;
            return profile with { Name = newName.Trim(), UpdatedAtUtc = DateTimeOffset.UtcNow };
        }).ToArray();
        if (!found) throw new KeyNotFoundException("The selected profile does not exist.");
        return catalog with { Profiles = profiles };
    }

    public static LauncherProfileCatalog Delete(LauncherProfileCatalog catalog, string profileId)
    {
        EnsureValidCatalog(catalog);
        if (catalog.Profiles.Count == 1)
            throw new InvalidOperationException("The last remaining profile cannot be deleted.");
        if (!catalog.Profiles.Any(x => StringComparer.Ordinal.Equals(x.Id, profileId)))
            throw new KeyNotFoundException("The selected profile does not exist.");
        var remaining = catalog.Profiles.Where(x => !StringComparer.Ordinal.Equals(x.Id, profileId)).ToArray();
        var activeId = StringComparer.Ordinal.Equals(catalog.ActiveProfileId, profileId)
            ? remaining[0].Id : catalog.ActiveProfileId;
        return catalog with { ActiveProfileId = activeId, Profiles = remaining };
    }

    public static LauncherProfileCatalog UpdateActiveState(
        LauncherProfileCatalog catalog, LauncherState state, DateTimeOffset? now = null)
    {
        EnsureValidCatalog(catalog);
        EnsureValidState(state);
        var updatedAt = (now ?? DateTimeOffset.UtcNow).ToUniversalTime();
        return catalog with
        {
            Profiles = catalog.Profiles.Select(profile =>
                StringComparer.Ordinal.Equals(profile.Id, catalog.ActiveProfileId)
                    ? profile with { State = state, UpdatedAtUtc = updatedAt }
                    : profile).ToArray()
        };
    }


    public static LauncherProfileCatalog UpdateActiveTaskbarConfiguration(
        LauncherProfileCatalog catalog, TaskbarConfiguration taskbar, DateTimeOffset? now = null)
    {
        EnsureValidCatalog(catalog);
        EnsureValidTaskbar(taskbar);
        var updatedAt = (now ?? DateTimeOffset.UtcNow).ToUniversalTime();
        return catalog with
        {
            Profiles = catalog.Profiles.Select(profile =>
                StringComparer.Ordinal.Equals(profile.Id, catalog.ActiveProfileId)
                    ? profile with { Taskbar = taskbar, UpdatedAtUtc = updatedAt }
                    : profile).ToArray()
        };
    }

    public static LauncherProfileCatalog UpdateActiveTaskbarExperienceProfile(
        LauncherProfileCatalog catalog, TaskbarExperienceProfile experience, DateTimeOffset? now = null)
    {
        EnsureValidCatalog(catalog);
        EnsureValidTaskbarExperience(experience);
        var updatedAt = (now ?? DateTimeOffset.UtcNow).ToUniversalTime();
        return catalog with
        {
            Profiles = catalog.Profiles.Select(profile =>
                StringComparer.Ordinal.Equals(profile.Id, catalog.ActiveProfileId)
                    ? profile with { TaskbarExperience = experience, UpdatedAtUtc = updatedAt }
                    : profile).ToArray()
        };
    }

    public static LauncherProfileCatalog UpdateActiveWorkspaceConfiguration(
        LauncherProfileCatalog catalog, WorkspaceSectionConfiguration workspace, DateTimeOffset? now = null)
    {
        EnsureValidCatalog(catalog);
        EnsureValidWorkspace(workspace);
        var updatedAt = (now ?? DateTimeOffset.UtcNow).ToUniversalTime();
        return catalog with
        {
            Profiles = catalog.Profiles.Select(profile =>
                StringComparer.Ordinal.Equals(profile.Id, catalog.ActiveProfileId)
                    ? profile with { Workspace = workspace, UpdatedAtUtc = updatedAt }
                    : profile).ToArray()
        };
    }

    public static LauncherState GetActiveState(LauncherProfileCatalog catalog)
    {
        EnsureValidCatalog(catalog);
        return catalog.Profiles.Single(x => StringComparer.Ordinal.Equals(x.Id, catalog.ActiveProfileId)).State;
    }

    private static void EnsureValidCatalog(LauncherProfileCatalog catalog)
    {
        var errors = Validate(catalog);
        if (errors.Count != 0) throw new ArgumentException(string.Join(" ", errors), nameof(catalog));
    }

    private static void EnsureValidTaskbar(TaskbarConfiguration taskbar)
    {
        var errors = TaskbarConfiguration.Validate(taskbar);
        if (errors.Count != 0)
            throw new ArgumentException(string.Join(" ", errors), nameof(taskbar));
    }

    private static void EnsureValidTaskbarExperience(TaskbarExperienceProfile experience)
    {
        var errors = TaskbarExperienceProfile.Validate(experience);
        if (errors.Count != 0)
            throw new ArgumentException(string.Join(" ", errors), nameof(experience));
    }

    private static void EnsureValidWorkspace(WorkspaceSectionConfiguration workspace)
    {
        var errors = WorkspaceSectionConfiguration.Validate(workspace);
        if (errors.Count != 0)
            throw new ArgumentException(string.Join(" ", errors), nameof(workspace));
    }

    private static void EnsureValidState(LauncherState state)
    {
        var errors = LauncherStateValidator.Validate(state);
        if (errors.Count != 0) throw new ArgumentException(string.Join(" ", errors), nameof(state));
    }

    private static void EnsureValidName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > MaximumNameLength)
            throw new ArgumentException($"Profile names must contain 1–{MaximumNameLength} characters.", nameof(name));
    }
}
