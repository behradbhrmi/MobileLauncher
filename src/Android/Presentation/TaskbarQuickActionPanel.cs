using Android.App;
using Android.Content;
using Android.Graphics;
using Android.Views;
using Android.Widget;
using MobileLauncher.Core;

namespace MobileLauncher.Android.Presentation;

/// <summary>
/// Builds safe, actionable taskbar shortcuts. These buttons open Android-owned panels or
/// Settings destinations; they do not pretend to toggle restricted system state.
/// </summary>
public static class TaskbarQuickActionPanel
{
    private static readonly IReadOnlyDictionary<string, string[]> IntentActions =
        new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["internet"] =
            [
                "android.settings.panel.action.INTERNET_CONNECTIVITY",
                "android.settings.WIFI_SETTINGS"
            ],
            ["bluetooth"] =
            [
                "android.settings.panel.action.BLUETOOTH",
                "android.settings.BLUETOOTH_SETTINGS"
            ],
            ["display-settings"] = ["android.settings.DISPLAY_SETTINGS"],
            ["sound-settings"] = ["android.settings.SOUND_SETTINGS"],
            ["airplane-mode"] = ["android.settings.AIRPLANE_MODE_SETTINGS"],
            ["do-not-disturb"] = ["android.settings.NOTIFICATION_POLICY_ACCESS_SETTINGS"]
        };

    /// <summary>
    /// Creates a two-column quick-action surface. A null selection shows all supported
    /// panel/settings destinations; an empty selection deliberately shows none; unsupported and permission-gated actions are
    /// deliberately omitted until a dedicated runtime permission flow exists.
    /// </summary>
    public static LinearLayout Create(
        Activity activity,
        IReadOnlyCollection<string>? configuredActionIds = null)
    {
        ArgumentNullException.ThrowIfNull(activity);

        var selected = configuredActionIds is null
            ? TaskbarQuickActionCatalog.All
            : configuredActionIds
                .Select(TaskbarQuickActionCatalog.Find)
                .Where(item => item is not null)
                .Cast<TaskbarQuickActionDescriptor>();

        var actions = selected
            .Where(item => item.Capability is TaskbarQuickActionCapability.SystemPanel
                or TaskbarQuickActionCapability.SettingsDestination)
            .Where(item => IntentActions.ContainsKey(item.Id))
            .ToArray();

        var root = new LinearLayout(activity) { Orientation = Orientation.Vertical };
        var padding = Dp(activity, 4);
        root.SetPadding(padding, padding, padding, padding);

        for (var index = 0; index < actions.Length; index += 2)
        {
            var row = new LinearLayout(activity) { Orientation = Orientation.Horizontal };
            root.AddView(row, new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));

            AddActionButton(activity, row, actions[index]);
            if (index + 1 < actions.Length)
                AddActionButton(activity, row, actions[index + 1]);
            else
                row.AddView(new View(activity), new LinearLayout.LayoutParams(0, Dp(activity, 56), 1));
        }

        return root;
    }

    private static void AddActionButton(
        Activity activity,
        LinearLayout row,
        TaskbarQuickActionDescriptor descriptor)
    {
        var button = new Button(activity)
        {
            Text = descriptor.Title,
            ContentDescription = $"Open {descriptor.Title} system controls"
        };
        button.SetAllCaps(false);
        button.SetMinHeight(Dp(activity, 48));
        button.SetTextColor(Color.White);
        button.SetBackgroundColor(Color.Rgb(42, 58, 73));
        button.SetPadding(Dp(activity, 12), Dp(activity, 8), Dp(activity, 12), Dp(activity, 8));
        button.Click += (_, _) => Launch(activity, descriptor);

        var layout = new LinearLayout.LayoutParams(0, Dp(activity, 56), 1);
        layout.SetMargins(Dp(activity, 4), Dp(activity, 4), Dp(activity, 4), Dp(activity, 4));
        row.AddView(button, layout);
    }

    private static void Launch(Activity activity, TaskbarQuickActionDescriptor descriptor)
    {
        foreach (var action in IntentActions[descriptor.Id])
        {
            try
            {
                activity.StartActivity(new Intent(action));
                return;
            }
            catch (ActivityNotFoundException)
            {
                // Try the public Settings fallback for OEMs without the newer system panel.
            }
            catch (global::Java.Lang.SecurityException)
            {
                // A restricted destination is never represented as a successful toggle.
            }
        }

        Toast.MakeText(activity,
            $"{descriptor.Title} controls are unavailable on this device.",
            ToastLength.Short)?.Show();
    }

    private static int Dp(Activity activity, float value) =>
        (int)Math.Round(value * activity.Resources!.DisplayMetrics!.Density);
}
