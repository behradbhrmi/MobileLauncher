namespace MobileLauncher.Core;

/// <summary>Preset profiles for the compact taskbar and its optional secondary slot.</summary>
public enum TaskbarExperienceProfileKind
{
    BalancedAdaptive,
    ContextualActions,
    PinnedAppShortcuts
}

public enum TaskbarExpansionGesture
{
    HandleOnly,
    HandleAndUpwardSwipe
}

/// <summary>
/// User preferences for the adaptive taskbar. BalancedAdaptive is the default; contextual
/// actions and compact pinned shortcuts are opt-in profiles.
/// </summary>
public sealed record TaskbarExperienceProfile(
    int SchemaVersion,
    TaskbarExperienceProfileKind Kind,
    bool ShowLabels,
    bool ShowContextualSlot,
    IReadOnlyList<string> CompactPinnedAppIds,
    TaskbarExpansionGesture ExpansionGesture)
{
    public const int CurrentSchemaVersion = 1;
    public const int MaximumCompactPins = 3;

    public static TaskbarExperienceProfile CreateDefault() => new(
        CurrentSchemaVersion,
        TaskbarExperienceProfileKind.BalancedAdaptive,
        true,
        false,
        Array.Empty<string>(),
        TaskbarExpansionGesture.HandleAndUpwardSwipe);

    public static IReadOnlyList<string> Validate(TaskbarExperienceProfile value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var errors = new List<string>();
        if (value.SchemaVersion != CurrentSchemaVersion)
            errors.Add($"Unsupported taskbar profile schema version {value.SchemaVersion}.");
        if (!Enum.IsDefined(value.Kind))
            errors.Add("Taskbar experience profile is not supported.");
        if (!Enum.IsDefined(value.ExpansionGesture))
            errors.Add("Taskbar expansion gesture is not supported.");
        if (value.CompactPinnedAppIds is null)
            errors.Add("Compact pinned app collection is missing.");
        else
        {
            if (value.CompactPinnedAppIds.Count > MaximumCompactPins)
                errors.Add($"Compact taskbar supports at most {MaximumCompactPins} pinned apps.");
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var id in value.CompactPinnedAppIds)
                if (string.IsNullOrWhiteSpace(id) || !ids.Add(id))
                    errors.Add($"Compact pinned app ID is empty or duplicated: '{id}'.");
        }
        if (value.Kind == TaskbarExperienceProfileKind.BalancedAdaptive &&
            value.ShowContextualSlot)
            errors.Add("BalancedAdaptive keeps the secondary contextual slot disabled by default.");
        if (value.Kind == TaskbarExperienceProfileKind.ContextualActions &&
            !value.ShowContextualSlot)
            errors.Add("ContextualActions requires the secondary action slot to be enabled.");
        if (value.Kind != TaskbarExperienceProfileKind.PinnedAppShortcuts &&
            value.CompactPinnedAppIds is { Count: > 0 })
            errors.Add("Compact app pins are only enabled in the PinnedAppShortcuts profile.");
        return errors;
    }

    public TaskbarExperienceProfile WithCompactPins(IEnumerable<string> appIds)
    {
        EnsureValid();
        ArgumentNullException.ThrowIfNull(appIds);
        var ids = appIds.Select(id =>
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Pinned app IDs cannot be empty.", nameof(appIds));
            return id.Trim();
        }).Distinct(StringComparer.Ordinal).ToArray();
        if (ids.Length > MaximumCompactPins)
            throw new InvalidOperationException($"Compact taskbar supports at most {MaximumCompactPins} pinned apps.");
        return this with
        {
            Kind = TaskbarExperienceProfileKind.PinnedAppShortcuts,
            ShowContextualSlot = false,
            CompactPinnedAppIds = ids
        };
    }

    public TaskbarExperienceProfile UseContextualActions()
    {
        EnsureValid();
        return this with
        {
            Kind = TaskbarExperienceProfileKind.ContextualActions,
            ShowContextualSlot = true,
            CompactPinnedAppIds = Array.Empty<string>()
        };
    }

    public TaskbarExperienceProfile UseBalancedAdaptive()
    {
        EnsureValid();
        return CreateDefault() with
        {
            ShowLabels = ShowLabels,
            ExpansionGesture = ExpansionGesture
        };
    }

    private void EnsureValid()
    {
        var errors = Validate(this);
        if (errors.Count != 0)
            throw new InvalidOperationException("Taskbar profile is invalid: " + string.Join(" ", errors));
    }
}
