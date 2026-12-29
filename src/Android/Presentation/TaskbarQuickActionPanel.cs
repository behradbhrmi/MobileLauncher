using Android.App;
using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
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
        IReadOnlyCollection<string>? configuredActionIds = null,
        Color? surfaceColor = null,
        Color? accentColor = null,
        Color? foregroundColor = null)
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

        var surface = surfaceColor ?? Color.Rgb(32, 50, 66);
        var accent = accentColor ?? Color.Rgb(53, 184, 176);
        var foreground = foregroundColor ?? Color.White;
        var root = new LinearLayout(activity) { Orientation = Orientation.Vertical };

        for (var index = 0; index < actions.Length; index += 2)
        {
            var row = new LinearLayout(activity) { Orientation = Orientation.Horizontal };
            root.AddView(row, new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));

            AddActionButton(activity, row, actions[index], surface, accent, foreground);
            if (index + 1 < actions.Length)
                AddActionButton(activity, row, actions[index + 1], surface, accent, foreground);
            else
                row.AddView(new View(activity), new LinearLayout.LayoutParams(0, Dp(activity, 48), 1));
        }

        return root;
    }

    private static void AddActionButton(
        Activity activity,
        LinearLayout row,
        TaskbarQuickActionDescriptor descriptor,
        Color surface,
        Color accent,
        Color foreground)
    {
        var control = new LinearLayout(activity)
        {
            Orientation = Orientation.Horizontal,
            Clickable = true,
            Focusable = true,
            ContentDescription = $"Open {descriptor.Title} system controls"
        };
        control.SetGravity(GravityFlags.CenterVertical);
        control.SetPadding(Dp(activity, 10), 0, Dp(activity, 8), 0);

        var surfaceDelta = foreground.R > 180 ? 8 : -8;
        var controlSurface = Color.Rgb(
            Math.Clamp((int)surface.R + surfaceDelta, 0, 255),
            Math.Clamp((int)surface.G + surfaceDelta, 0, 255),
            Math.Clamp((int)surface.B + surfaceDelta, 0, 255));
        var background = new GradientDrawable();
        background.SetColor(controlSurface);
        background.SetCornerRadius(Dp(activity, 12));
        background.SetStroke(Dp(activity, 1),
            Color.Argb(72, accent.R, accent.G, accent.B));
        control.Background = background;

        var glyph = new TextView(activity)
        {
            Text = GlyphFor(descriptor.Id),
            TextSize = 18,
            Gravity = GravityFlags.Center,
            Clickable = false,
            Focusable = false
        };
        glyph.SetTextColor(accent);
        control.AddView(glyph, new LinearLayout.LayoutParams(Dp(activity, 28), Dp(activity, 40)));

        var label = new TextView(activity)
        {
            Text = descriptor.Title,
            TextSize = 12,
            Gravity = GravityFlags.CenterVertical,
            Ellipsize = global::Android.Text.TextUtils.TruncateAt.End,
            Clickable = false,
            Focusable = false
        };
        label.SetMaxLines(1);
        label.SetTextColor(foreground);
        label.SetPadding(Dp(activity, 6), 0, 0, 0);
        control.AddView(label, new LinearLayout.LayoutParams(
            0, ViewGroup.LayoutParams.WrapContent, 1));

        control.Click += (_, _) => Launch(activity, descriptor);
        control.SetMinimumHeight(Dp(activity, 56));
        control.SetMinimumWidth(Dp(activity, 56));
        var layout = new LinearLayout.LayoutParams(0, Dp(activity, 56), 1);
        layout.SetMargins(Dp(activity, 4), Dp(activity, 4), Dp(activity, 4), Dp(activity, 4));
        row.AddView(control, layout);
    }

    private static string GlyphFor(string id) => id switch
    {
        "internet" => "◉",
        "bluetooth" => "ᛒ",
        "display-settings" => "☼",
        "sound-settings" => "♫",
        "airplane-mode" => "✈",
        "do-not-disturb" => "◐",
        _ => "•"
    };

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
