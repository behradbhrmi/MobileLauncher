namespace MobileLauncher.Core;

/// <summary>How a taskbar quick action can be implemented without hidden APIs or privileged workarounds.</summary>
public enum TaskbarQuickActionCapability
{
    DirectPublicApi,
    SystemPanel,
    SettingsDestination,
    Unavailable
}

/// <summary>Platform-neutral declaration for a taskbar quick action.</summary>
public sealed record TaskbarQuickActionDescriptor(
    string Id,
    string Title,
    TaskbarQuickActionCapability Capability,
    string Description,
    string? RequiredPermission = null,
    int? MinimumApiLevel = null);

/// <summary>
/// Conservative catalog of quick actions. Platform adapters must still verify runtime
/// capability and permission before invoking an action; unavailable actions are never rendered
/// as interactive toggles.
/// </summary>
public static class TaskbarQuickActionCatalog
{
    private static readonly IReadOnlyList<TaskbarQuickActionDescriptor> Items =
    [
        new("internet", "Internet", TaskbarQuickActionCapability.SystemPanel,
            "Open Android's public Internet connectivity panel.", MinimumApiLevel: 29),
        new("bluetooth", "Bluetooth", TaskbarQuickActionCapability.SystemPanel,
            "Open Android's public Bluetooth panel.", MinimumApiLevel: 29),
        new("flashlight", "Flashlight", TaskbarQuickActionCapability.DirectPublicApi,
            "Toggle the camera torch using CameraManager after checking device support and permission.",
            RequiredPermission: "android.permission.CAMERA", MinimumApiLevel: 23),
        new("display-settings", "Display settings", TaskbarQuickActionCapability.SettingsDestination,
            "Open Android display settings; does not silently change brightness."),
        new("sound-settings", "Sound settings", TaskbarQuickActionCapability.SettingsDestination,
            "Open Android sound settings; does not silently change volume."),
        new("airplane-mode", "Airplane mode", TaskbarQuickActionCapability.SettingsDestination,
            "Open the system destination; direct toggling is not claimed or attempted."),
        new("do-not-disturb", "Do Not Disturb", TaskbarQuickActionCapability.SettingsDestination,
            "Open the system destination; changing policy requires user-granted notification policy access."),
        new("mobile-data", "Mobile data", TaskbarQuickActionCapability.Unavailable,
            "No direct toggle is exposed because a safe, general public API is not available to ordinary apps.")
    ];

    public static IReadOnlyList<TaskbarQuickActionDescriptor> All => Items;

    public static TaskbarQuickActionDescriptor? Find(string id) =>
        string.IsNullOrWhiteSpace(id)
            ? null
            : Items.FirstOrDefault(item => StringComparer.Ordinal.Equals(item.Id, id));

    public static IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in Items)
        {
            if (string.IsNullOrWhiteSpace(item.Id) || !seen.Add(item.Id))
                errors.Add($"Quick action ID is empty or duplicated: '{item.Id}'.");
            if (string.IsNullOrWhiteSpace(item.Title) || string.IsNullOrWhiteSpace(item.Description))
                errors.Add($"Quick action '{item.Id}' is missing display metadata.");
            if (!Enum.IsDefined(item.Capability))
                errors.Add($"Quick action '{item.Id}' has an unsupported capability.");
            if (item.MinimumApiLevel is <= 0)
                errors.Add($"Quick action '{item.Id}' has an invalid minimum API level.");
            if (item.Capability == TaskbarQuickActionCapability.DirectPublicApi &&
                string.IsNullOrWhiteSpace(item.RequiredPermission))
                errors.Add($"Direct action '{item.Id}' must declare its permission or explicitly use no permission.");
        }
        return errors;
    }
}
