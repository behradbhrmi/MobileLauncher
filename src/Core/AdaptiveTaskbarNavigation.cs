namespace MobileLauncher.Core;

/// <summary>The permanent destinations in the compact launcher taskbar.</summary>
public enum TaskbarDestination
{
    Home,
    Search,
    Apps,
    Workspace
}

/// <summary>Optional presentation strategy for the secondary taskbar region.</summary>
public enum TaskbarSecondarySlotMode
{
    None,
    ContextualAction,
    PinnedApp
}

/// <summary>
/// Platform-neutral navigation contract. Primary destinations are intentionally fixed and
/// ordered; optional actions and app pins belong in a separate secondary slot or Workspace.
/// </summary>
public sealed record AdaptiveTaskbarNavigation(
    int SchemaVersion,
    IReadOnlyList<TaskbarDestination> PrimaryDestinations,
    TaskbarSecondarySlotMode SecondarySlotMode,
    bool ShowPrimaryLabels)
{
    public const int CurrentSchemaVersion = 1;

    public static AdaptiveTaskbarNavigation CreateDefault() => new(
        CurrentSchemaVersion,
        [TaskbarDestination.Home, TaskbarDestination.Search,
         TaskbarDestination.Apps, TaskbarDestination.Workspace],
        TaskbarSecondarySlotMode.None,
        true);

    public static IReadOnlyList<string> Validate(AdaptiveTaskbarNavigation value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var errors = new List<string>();
        if (value.SchemaVersion != CurrentSchemaVersion)
            errors.Add($"Unsupported adaptive navigation schema version {value.SchemaVersion}.");
        if (value.PrimaryDestinations is null)
            errors.Add("Primary destinations are missing.");
        else
        {
            TaskbarDestination[] required =
                [TaskbarDestination.Home, TaskbarDestination.Search,
                 TaskbarDestination.Apps, TaskbarDestination.Workspace];
            if (!value.PrimaryDestinations.SequenceEqual(required))
                errors.Add("Primary destinations must remain Home, Search, Apps, Workspace in that order.");
        }
        if (!Enum.IsDefined(value.SecondarySlotMode))
            errors.Add("Secondary slot mode is not supported.");
        return errors;
    }

    public AdaptiveTaskbarNavigation WithSecondarySlot(TaskbarSecondarySlotMode mode)
    {
        EnsureValid();
        if (!Enum.IsDefined(mode))
            throw new ArgumentOutOfRangeException(nameof(mode));
        return this with { SecondarySlotMode = mode };
    }

    public AdaptiveTaskbarNavigation WithPrimaryLabels(bool show)
    {
        EnsureValid();
        return this with { ShowPrimaryLabels = show };
    }

    private void EnsureValid()
    {
        var errors = Validate(this);
        if (errors.Count != 0)
            throw new InvalidOperationException("Adaptive navigation is invalid: " + string.Join(" ", errors));
    }
}
