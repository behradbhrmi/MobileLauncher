namespace MobileLauncher.Core;

public enum TaskbarContext
{
    Home,
    HomeEditing,
    Apps,
    AppsSelection,
    Search,
    Workspace,
    Media
}

public enum TaskbarActionAvailability
{
    Always,
    OnlyWhenEditing,
    OnlyWithSelection,
    OnlyWhenMediaSessionAvailable
}

public sealed record ContextualTaskbarAction(
    string Id,
    string Label,
    TaskbarActionAvailability Availability,
    string AccessibilityDescription);

/// <summary>
/// Maps the secondary action slot to the current screen context. The caller supplies live
/// state so unavailable commands are omitted instead of rendered as inert controls.
/// </summary>
public static class ContextualTaskbarActionCatalog
{
    private static readonly IReadOnlyDictionary<TaskbarContext, IReadOnlyList<ContextualTaskbarAction>> Actions =
        new Dictionary<TaskbarContext, IReadOnlyList<ContextualTaskbarAction>>
        {
            [TaskbarContext.Home] =
            [
                new("home.add-tile", "Add", TaskbarActionAvailability.Always, "Add an app or widget to Home."),
                new("home.edit", "Edit", TaskbarActionAvailability.Always, "Edit Home tiles and groups.")
            ],
            [TaskbarContext.HomeEditing] =
            [
                new("home.add", "Add", TaskbarActionAvailability.OnlyWhenEditing, "Add a tile while Home editing is active."),
                new("home.organize", "Organize", TaskbarActionAvailability.OnlyWhenEditing, "Organize tiles and groups."),
                new("home.done", "Done", TaskbarActionAvailability.OnlyWhenEditing, "Finish editing Home.")
            ],
            [TaskbarContext.Apps] =
            [
                new("apps.sort", "Sort", TaskbarActionAvailability.Always, "Change app-library sorting."),
                new("apps.filter", "Filter", TaskbarActionAvailability.Always, "Filter the app library."),
                new("apps.select", "Select", TaskbarActionAvailability.Always, "Select apps for batch actions.")
            ],
            [TaskbarContext.AppsSelection] =
            [
                new("apps.pin", "Pin", TaskbarActionAvailability.OnlyWithSelection, "Pin selected apps to Home or Workspace."),
                new("apps.group", "Group", TaskbarActionAvailability.OnlyWithSelection, "Add selected apps to a Home group."),
                new("apps.more", "More", TaskbarActionAvailability.OnlyWithSelection, "Open actions for selected apps.")
            ],
            [TaskbarContext.Search] =
            [
                new("search.filters", "Filters", TaskbarActionAvailability.Always, "Filter universal search results."),
                new("search.view", "View", TaskbarActionAvailability.Always, "Change search result presentation.")
            ],
            [TaskbarContext.Workspace] =
            [
                new("workspace.edit", "Edit sections", TaskbarActionAvailability.Always, "Customize Workspace sections."),
                new("workspace.add-widget", "Add widget", TaskbarActionAvailability.Always, "Add a supported Workspace widget.")
            ],
            [TaskbarContext.Media] =
            [
                new("media.play-pause", "Play/Pause", TaskbarActionAvailability.OnlyWhenMediaSessionAvailable, "Control the active media session."),
                new("media.next", "Next", TaskbarActionAvailability.OnlyWhenMediaSessionAvailable, "Skip to the next media item."),
                new("media.output", "Output", TaskbarActionAvailability.OnlyWhenMediaSessionAvailable, "Choose an available media output.")
            ]
        };

    public static IReadOnlyList<ContextualTaskbarAction> Resolve(
        TaskbarContext context,
        bool isEditing = false,
        bool hasSelection = false,
        bool hasMediaSession = false)
    {
        if (!Enum.IsDefined(context))
            return Array.Empty<ContextualTaskbarAction>();
        if (!Actions.TryGetValue(context, out var actions))
            return Array.Empty<ContextualTaskbarAction>();

        return actions.Where(action => action.Availability switch
        {
            TaskbarActionAvailability.Always => true,
            TaskbarActionAvailability.OnlyWhenEditing => isEditing,
            TaskbarActionAvailability.OnlyWithSelection => hasSelection,
            TaskbarActionAvailability.OnlyWhenMediaSessionAvailable => hasMediaSession,
            _ => false
        }).ToArray();
    }

    public static IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var action in Actions.Values.SelectMany(value => value))
        {
            if (string.IsNullOrWhiteSpace(action.Id) || !ids.Add(action.Id))
                errors.Add($"Contextual action ID is empty or duplicated: '{action.Id}'.");
            if (string.IsNullOrWhiteSpace(action.Label) ||
                string.IsNullOrWhiteSpace(action.AccessibilityDescription))
                errors.Add($"Contextual action '{action.Id}' is missing accessible display metadata.");
            if (!Enum.IsDefined(action.Availability))
                errors.Add($"Contextual action '{action.Id}' has an unsupported availability rule.");
        }
        return errors;
    }
}
