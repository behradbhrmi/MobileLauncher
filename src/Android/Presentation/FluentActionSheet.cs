using Android.App;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Views;
using Android.Widget;

namespace MobileLauncher.Android.Presentation;

public sealed record FluentMenuAction(
    string Id,
    string Label,
    string? Description = null,
    bool IsDestructive = false,
    bool RequiresConfirmation = false);

/// <summary>
/// Shared touch-first Fluent action surface for context menus and action sheets.
/// Rows keep a 56dp minimum hit target and destructive operations require an explicit
/// confirmation when the descriptor requests it.
/// </summary>
public static class FluentActionSheet
{
    public static Dialog Show(
        Activity activity,
        string title,
        IReadOnlyList<FluentMenuAction> actions,
        Action<string> onSelected,
        Color surface,
        Color foreground,
        Color accent,
        Color muted)
    {
        ArgumentNullException.ThrowIfNull(activity);
        ArgumentNullException.ThrowIfNull(actions);
        ArgumentNullException.ThrowIfNull(onSelected);

        var panel = new LinearLayout(activity) { Orientation = Orientation.Vertical };
        panel.SetPadding(Dp(activity, 18), Dp(activity, 14), Dp(activity, 18), Dp(activity, 12));
        panel.Background = Rounded(surface, Dp(activity, 22));

        var heading = new TextView(activity)
        {
            Text = title,
            TextSize = 18,
            Typeface = Typeface.DefaultBold,
            Gravity = GravityFlags.CenterVertical
        };
        heading.SetTextColor(foreground);
        heading.SetPadding(Dp(activity, 4), 0, Dp(activity, 4), Dp(activity, 12));
        panel.AddView(heading, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));

        foreach (var action in actions.Where(item => !string.IsNullOrWhiteSpace(item.Id) &&
                     !string.IsNullOrWhiteSpace(item.Label)))
        {
            var row = new LinearLayout(activity)
            {
                Orientation = Orientation.Vertical,
                Clickable = true,
                Focusable = true,
                MinimumHeight = Dp(activity, 56),
                ContentDescription = string.IsNullOrWhiteSpace(action.Description)
                    ? action.Label
                    : action.Label + ". " + action.Description
            };
            row.SetGravity(GravityFlags.CenterVertical);
            row.SetPadding(Dp(activity, 12), Dp(activity, 8), Dp(activity, 12), Dp(activity, 8));
            row.Background = Rounded(Color.Argb(18, foreground.R, foreground.G, foreground.B),
                Dp(activity, 12));

            var label = new TextView(activity)
            {
                Text = action.Label,
                TextSize = 14,
                Typeface = Typeface.DefaultBold,
                Gravity = GravityFlags.CenterVertical
            };
            label.SetTextColor(action.IsDestructive
                ? Color.ParseColor("#E56B6F")
                : foreground);
            row.AddView(label, new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));

            if (!string.IsNullOrWhiteSpace(action.Description))
            {
                var detail = new TextView(activity)
                {
                    Text = action.Description,
                    TextSize = 11,
                    Gravity = GravityFlags.CenterVertical
                };
                detail.SetTextColor(muted);
                row.AddView(detail, new LinearLayout.LayoutParams(
                    ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
            }

            row.Click += (_, _) =>
            {
                if (action.RequiresConfirmation || action.IsDestructive)
                {
                    new AlertDialog.Builder(activity)
                        .SetTitle(action.Label + "?")
                        .SetMessage(action.Description ?? "Are you sure you want to continue?")
                        .SetNegativeButton("Cancel", (_, _) => { })
                        .SetPositiveButton(action.IsDestructive ? "Continue" : "Confirm",
                            (_, _) => onSelected(action.Id))
                        .Show();
                }
                else
                {
                    onSelected(action.Id);
                }
            };
            panel.AddView(row, new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent)
            { BottomMargin = Dp(activity, 5) });
        }

        var close = new TextView(activity)
        {
            Text = "Cancel",
            TextSize = 14,
            Gravity = GravityFlags.Center,
            Clickable = true,
            Focusable = true
        };
        close.SetTextColor(accent);
        close.SetMinimumHeight(Dp(activity, 52));
        close.Click += (_, _) => dialog?.Dismiss();

        Dialog? dialog = null;
        panel.AddView(close, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, Dp(activity, 52)));
        dialog = new AlertDialog.Builder(activity).SetView(panel).Create();
        dialog.SetOnShowListener(new DialogShowListener(() =>
        {
            dialog.Window?.SetBackgroundDrawable(new ColorDrawable(Color.Transparent));
            dialog.Window?.SetLayout(
                ViewGroup.LayoutParams.MatchParent,
                ViewGroup.LayoutParams.WrapContent);
        }));
        dialog.Show();
        return dialog;
    }

    private static GradientDrawable Rounded(Color color, float radius)
    {
        var shape = new GradientDrawable();
        shape.SetColor(color);
        shape.SetCornerRadius(radius);
        return shape;
    }

    private static int Dp(Activity activity, float value) =>
        (int)Math.Round(value * (activity.Resources?.DisplayMetrics?.Density ?? 1f));

    private sealed class DialogShowListener(Action callback) : Java.Lang.Object, IDialogInterfaceOnShowListener
    {
        public void OnShow(IDialogInterface? dialog) => callback();
    }
}
