namespace MobileLauncher.Core;

/// <summary>Maximum number of manually pinned app shortcuts in the expanded taskbar.</summary>
public enum TaskbarPinCapacity
{
    Minimal = 4,
    Compact = 6,
    Balanced = 8,
    Expanded = 12
}

/// <summary>
/// Platform-neutral, versioned taskbar configuration. App IDs are stable package/component
/// identifiers; Android adapters resolve labels and icons dynamically at render time.
/// </summary>
public enum TaskbarDensity
{
    Compact,
    Comfortable
}

public sealed record TaskbarConfiguration(
    int SchemaVersion,
    TaskbarPinCapacity Capacity,
    IReadOnlyList<string> PinnedAppIds,
    IReadOnlyList<string> QuickActionIds)
{
    public TaskbarDensity Density { get; init; } = TaskbarDensity.Comfortable;
    public bool ShowAppLabels { get; init; } = true;

    public const int CurrentSchemaVersion = 1;

    public static TaskbarConfiguration CreateDefault() =>
        new(CurrentSchemaVersion, TaskbarPinCapacity.Balanced,
            Array.Empty<string>(), ["internet", "bluetooth", "display-settings", "sound-settings"]);

    public static IReadOnlyList<string> Validate(TaskbarConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var errors = new List<string>();
        if (configuration.SchemaVersion != CurrentSchemaVersion)
            errors.Add($"Unsupported taskbar schema version {configuration.SchemaVersion}.");
        if (!Enum.IsDefined(configuration.Capacity))
            errors.Add("Taskbar pin capacity is not supported.");
        if (!Enum.IsDefined(configuration.Density))
            errors.Add("Taskbar density is not supported.");
        if (configuration.PinnedAppIds is null)
            errors.Add("Taskbar app pins are missing.");
        else
        {
            if (configuration.PinnedAppIds.Count > (int)configuration.Capacity)
                errors.Add("Taskbar app pins exceed the selected capacity.");
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var id in configuration.PinnedAppIds)
                if (string.IsNullOrWhiteSpace(id) || !seen.Add(id))
                    errors.Add($"Taskbar app ID is empty or duplicated: '{id}'.");
        }
        if (configuration.QuickActionIds is null)
            errors.Add("Taskbar quick-action collection is missing.");
        else
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var id in configuration.QuickActionIds)
                if (string.IsNullOrWhiteSpace(id) || !seen.Add(id))
                    errors.Add($"Taskbar quick-action ID is empty or duplicated: '{id}'.");
        }
        return errors;
    }

    public TaskbarConfiguration Pin(string appId)
    {
        EnsureValid();
        var id = NormalizeId(appId, nameof(appId));
        if (PinnedAppIds.Contains(id, StringComparer.Ordinal)) return this;
        if (PinnedAppIds.Count >= (int)Capacity)
            throw new InvalidOperationException("The taskbar has reached its selected pin capacity.");
        return this with { PinnedAppIds = PinnedAppIds.Append(id).ToArray() };
    }

    public TaskbarConfiguration Unpin(string appId)
    {
        EnsureValid();
        var id = NormalizeId(appId, nameof(appId));
        return this with
        {
            PinnedAppIds = PinnedAppIds.Where(value =>
                !StringComparer.Ordinal.Equals(value, id)).ToArray()
        };
    }

    public TaskbarConfiguration MovePin(string appId, int newIndex)
    {
        EnsureValid();
        var id = NormalizeId(appId, nameof(appId));
        var pins = PinnedAppIds.ToList();
        var oldIndex = pins.FindIndex(value => StringComparer.Ordinal.Equals(value, id));
        if (oldIndex < 0) throw new ArgumentException("The app is not pinned to the taskbar.", nameof(appId));
        if (newIndex < 0 || newIndex >= pins.Count)
            throw new ArgumentOutOfRangeException(nameof(newIndex));
        pins.RemoveAt(oldIndex);
        pins.Insert(newIndex, id);
        return this with { PinnedAppIds = pins };
    }

    public TaskbarConfiguration WithCapacity(TaskbarPinCapacity capacity)
    {
        EnsureValid();
        if (!Enum.IsDefined(capacity))
            throw new ArgumentOutOfRangeException(nameof(capacity));
        if (PinnedAppIds.Count > (int)capacity)
            throw new InvalidOperationException("Remove taskbar pins before reducing capacity.");
        return this with { Capacity = capacity };
    }

    public TaskbarConfiguration WithDensity(TaskbarDensity density)
    {
        EnsureValid();
        if (!Enum.IsDefined(density))
            throw new ArgumentOutOfRangeException(nameof(density));
        return this with { Density = density };
    }

    public TaskbarConfiguration WithAppLabels(bool show)
    {
        EnsureValid();
        return this with { ShowAppLabels = show };
    }

    public TaskbarConfiguration PinQuickAction(string actionId)
    {
        EnsureValid();
        var id = NormalizeId(actionId, nameof(actionId));
        if (QuickActionIds.Contains(id, StringComparer.Ordinal)) return this;
        return this with { QuickActionIds = QuickActionIds.Append(id).ToArray() };
    }

    public TaskbarConfiguration UnpinQuickAction(string actionId)
    {
        EnsureValid();
        var id = NormalizeId(actionId, nameof(actionId));
        return this with
        {
            QuickActionIds = QuickActionIds.Where(value =>
                !StringComparer.Ordinal.Equals(value, id)).ToArray()
        };
    }

    private void EnsureValid()
    {
        var errors = Validate(this);
        if (errors.Count != 0)
            throw new InvalidOperationException("Taskbar configuration is invalid: " + string.Join(" ", errors));
    }

    private static string NormalizeId(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("A stable non-empty ID is required.", parameterName);
        return value.Trim();
    }
}
