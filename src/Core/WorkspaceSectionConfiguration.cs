namespace MobileLauncher.Core;

/// <summary>Sections that can appear in the expanded Command Center + Productivity Hub.</summary>
public enum WorkspaceSectionKind
{
    QuickActions,
    PinnedApps,
    Media,
    Notifications,
    Calendar,
    Tasks,
    Notes,
    Widgets,
    RecentActivity
}

public enum WorkspaceSectionSize
{
    Compact,
    Standard,
    Expanded
}

public sealed record WorkspaceSectionSetting(
    WorkspaceSectionKind Kind,
    bool IsVisible,
    int Order,
    WorkspaceSectionSize Size);

/// <summary>
/// Persistable section layout. The workspace scrolls independently from the fixed taskbar;
/// section ordering and visibility are user-controlled and do not alter primary navigation.
/// </summary>
public sealed record WorkspaceSectionConfiguration(
    int SchemaVersion,
    IReadOnlyList<WorkspaceSectionSetting> Sections,
    bool EnablePeekState,
    bool PreserveScrollPosition)
{
    public const int CurrentSchemaVersion = 1;

    public static WorkspaceSectionConfiguration CreateDefault() => new(
        CurrentSchemaVersion,
        [
            new(WorkspaceSectionKind.QuickActions, true, 0, WorkspaceSectionSize.Standard),
            new(WorkspaceSectionKind.PinnedApps, true, 1, WorkspaceSectionSize.Standard),
            new(WorkspaceSectionKind.Media, true, 2, WorkspaceSectionSize.Standard),
            new(WorkspaceSectionKind.Notifications, true, 3, WorkspaceSectionSize.Standard),
            new(WorkspaceSectionKind.Calendar, true, 4, WorkspaceSectionSize.Standard),
            new(WorkspaceSectionKind.Tasks, false, 5, WorkspaceSectionSize.Standard),
            new(WorkspaceSectionKind.Notes, false, 6, WorkspaceSectionSize.Standard),
            new(WorkspaceSectionKind.Widgets, true, 7, WorkspaceSectionSize.Expanded),
            new(WorkspaceSectionKind.RecentActivity, false, 8, WorkspaceSectionSize.Standard)
        ],
        true,
        true);

    public static IReadOnlyList<string> Validate(WorkspaceSectionConfiguration value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var errors = new List<string>();
        if (value.SchemaVersion != CurrentSchemaVersion)
            errors.Add($"Unsupported workspace schema version {value.SchemaVersion}.");
        if (value.Sections is null)
            return errors.Append("Workspace sections are missing.").ToArray();

        var kinds = new HashSet<WorkspaceSectionKind>();
        var orders = new HashSet<int>();
        foreach (var section in value.Sections)
        {
            if (!Enum.IsDefined(section.Kind) || !kinds.Add(section.Kind))
                errors.Add($"Workspace section kind is unsupported or duplicated: '{section.Kind}'.");
            if (section.Order < 0 || !orders.Add(section.Order))
                errors.Add($"Workspace section order is negative or duplicated: {section.Order}.");
            if (!Enum.IsDefined(section.Size))
                errors.Add($"Workspace section '{section.Kind}' has an unsupported size.");
        }
        if (!value.Sections.Any(section => section.IsVisible))
            errors.Add("At least one workspace section must remain visible.");
        return errors;
    }

    public WorkspaceSectionConfiguration SetVisibility(WorkspaceSectionKind kind, bool visible)
    {
        EnsureValid();
        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind));
        var updated = Sections.Select(section =>
            section.Kind == kind ? section with { IsVisible = visible } : section).ToArray();
        if (!updated.Any(section => section.IsVisible))
            throw new InvalidOperationException("At least one workspace section must remain visible.");
        return this with { Sections = updated };
    }

    public WorkspaceSectionConfiguration Move(WorkspaceSectionKind kind, int newOrder)
    {
        EnsureValid();
        if (newOrder < 0 || newOrder >= Sections.Count)
            throw new ArgumentOutOfRangeException(nameof(newOrder));
        var ordered = Sections.OrderBy(section => section.Order).ToList();
        var index = ordered.FindIndex(section => section.Kind == kind);
        if (index < 0)
            throw new ArgumentException("The workspace section does not exist.", nameof(kind));
        var item = ordered[index];
        ordered.RemoveAt(index);
        ordered.Insert(newOrder, item);
        return this with
        {
            Sections = ordered.Select((section, order) => section with { Order = order }).ToArray()
        };
    }

    public WorkspaceSectionConfiguration Resize(WorkspaceSectionKind kind, WorkspaceSectionSize size)
    {
        EnsureValid();
        if (!Enum.IsDefined(size))
            throw new ArgumentOutOfRangeException(nameof(size));
        if (!Sections.Any(section => section.Kind == kind))
            throw new ArgumentException("The workspace section does not exist.", nameof(kind));
        return this with
        {
            Sections = Sections.Select(section =>
                section.Kind == kind ? section with { Size = size } : section).ToArray()
        };
    }

    private void EnsureValid()
    {
        var errors = Validate(this);
        if (errors.Count != 0)
            throw new InvalidOperationException("Workspace configuration is invalid: " + string.Join(" ", errors));
    }
}
