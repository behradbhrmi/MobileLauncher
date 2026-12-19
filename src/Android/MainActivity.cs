using Android.App;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Views;
using Android.Widget;
using MobileLauncher.Core;
using MobileLauncher.Android.Platform;

namespace MobileLauncher.Android;

[Activity(
    Label = "Metro Fluent",
    MainLauncher = true,
    Exported = true,
    LaunchMode = global::Android.Content.PM.LaunchMode.SingleTask)]
[IntentFilter(
    new[] { global::Android.Content.Intent.ActionMain },
    Categories = new[] { global::Android.Content.Intent.CategoryHome, global::Android.Content.Intent.CategoryDefault })]
public sealed class MainActivity : Activity
{
    private readonly Color _canvas = Color.ParseColor("#101820");
    private readonly Color _surface = Color.ParseColor("#1B2A38");
    private readonly Color _primary = Color.ParseColor("#F4F7FA");
    private readonly Color _muted = Color.ParseColor("#A9BAC8");
    private readonly Color _accent = Color.ParseColor("#35B8B0");
    private InstalledAppCatalog? _appCatalog;
    private LinearLayout? _appResults;
    private string _searchQuery = string.Empty;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        Window?.SetStatusBarColor(_canvas);
        Window?.SetNavigationBarColor(_canvas);
        _appCatalog = new InstalledAppCatalog(PackageManager!);

        var content = new LinearLayout(this) { Orientation = Orientation.Vertical };
        content.SetPadding(Dp(22), Dp(28), Dp(22), Dp(28));
        content.SetBackgroundColor(_canvas);

        var scroll = new ScrollView(this) { FillViewport = true };
        scroll.AddView(content);

        AddText(content, "METRO FLUENT  /  HOME", 12, _accent, true, 0, 18);
        AddText(content, "Your space.", 32, _primary, true, 0, 4);
        AddText(content, "A calm place for the things you use every day.", 14, _muted, false, 0, 22);

        var search = new EditText(this)
        {
            Hint = "Search installed apps",
            TextSize = 16,
            InputType = global::Android.Text.InputTypes.ClassText
        };
        search.SetSingleLine(true);
        search.SetTextColor(_primary);
        search.SetHintTextColor(_muted);
        search.SetPadding(Dp(16), Dp(8), Dp(16), Dp(8));
        search.Background = RoundedSurface(_surface, 18);
        content.AddView(search, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, Dp(54)) { BottomMargin = Dp(14) });

        AddText(content, "YOUR APPS", 12, _muted, true, 0, 8);
        _appResults = new LinearLayout(this) { Orientation = Orientation.Vertical };
        content.AddView(_appResults, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
        search.TextChanged += (_, _) =>
        {
            _searchQuery = search.Text ?? string.Empty;
            RenderAppResults(_searchQuery);
        };
        RenderAppResults(_searchQuery);

        var state = LauncherDefaults.Create();
        foreach (var group in state.Groups.OrderBy(group => group.Order))
        {
            AddText(content, group.Title.ToUpperInvariant(), 12, _muted, true,
                group.Order == 0 ? 0 : 18, 12);
            foreach (var tile in group.Tiles.OrderBy(tile => tile.Order))
                AddTile(content, tile.Title, tile.Detail, tile.Glyph);
        }

        AddText(content, "Native Android foundation · Preview build", 11, _muted, false, 20, 0);
        SetContentView(scroll);
    }

    protected override void OnResume()
    {
        base.OnResume();
        // Returning from an app is a natural refresh boundary: packages may have
        // been installed, removed, renamed, or updated while the launcher was away.
        _appCatalog?.Refresh();
        RenderAppResults(_searchQuery);
    }

    private void RenderAppResults(string query)
    {
        if (_appResults is null || _appCatalog is null) return;
        _appResults.RemoveAllViews();
        var apps = _appCatalog.Search(query);
        if (apps.Count == 0)
        {
            AddText(_appResults, "No matching launchable apps.", 13, _muted, false, 4, 12);
            return;
        }

        foreach (var app in apps.Take(8))
        {
            var row = new TextView(this)
            {
                Text = "▣   " + app.Label,
                TextSize = 15,
                Gravity = GravityFlags.CenterVertical,
                Clickable = true,
                Focusable = true,
                ContentDescription = "Launch " + app.Label
            };
            row.SetTextColor(_primary);
            row.SetPadding(Dp(14), Dp(12), Dp(14), Dp(12));
            row.Background = RoundedSurface(_surface, 14);
            row.Click += (_, _) => LaunchApp(app.PackageName);
            _appResults.AddView(row, new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent)
            { BottomMargin = Dp(6) });
        }
    }

    private void LaunchApp(string packageName)
    {
        try
        {
            var launchIntent = PackageManager?.GetLaunchIntentForPackage(packageName);
            if (launchIntent is null)
            {
                Toast.MakeText(this, "This app is not currently launchable.", ToastLength.Short)?.Show();
                return;
            }
            StartActivity(launchIntent);
        }
        catch (global::Android.Content.ActivityNotFoundException)
        {
            Toast.MakeText(this, "This app is no longer available.", ToastLength.Short)?.Show();
        }
        catch (global::Java.Lang.SecurityException)
        {
            Toast.MakeText(this, "Android blocked this launch.", ToastLength.Short)?.Show();
        }
    }

    private void AddText(LinearLayout parent, string value, float size, Color color,
        bool bold, int topMargin, int bottomMargin)
    {
        var label = new TextView(this)
        {
            Text = value,
            TextSize = size,
            Typeface = bold ? Typeface.DefaultBold : Typeface.Default
        };
        label.SetTextColor(color);
        label.SetPadding(0, Dp(topMargin), 0, Dp(bottomMargin));
        parent.AddView(label, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
    }

    private void AddTile(LinearLayout parent, string title, string detail, string glyph)
    {
        var tile = new LinearLayout(this)
        {
            Orientation = Orientation.Horizontal,
            Background = RoundedSurface(_surface, 20),
            Clickable = true,
            Focusable = true,
            ContentDescription = $"{title}. {detail}. Preview tile."
        };
        tile.SetGravity(GravityFlags.CenterVertical);
        tile.SetPadding(Dp(18), Dp(16), Dp(18), Dp(16));

        var symbol = new TextView(this)
        {
            Text = glyph,
            TextSize = 25,
            Gravity = GravityFlags.Center
        };
        symbol.SetTextColor(_accent);
        tile.AddView(symbol, new LinearLayout.LayoutParams(Dp(42), Dp(48)));

        var labels = new LinearLayout(this) { Orientation = Orientation.Vertical };
        labels.SetPadding(Dp(14), 0, 0, 0);
        var heading = new TextView(this) { Text = title, TextSize = 17, Typeface = Typeface.DefaultBold };
        heading.SetTextColor(_primary);
        var description = new TextView(this) { Text = detail, TextSize = 13 };
        description.SetTextColor(_muted);
        labels.AddView(heading);
        labels.AddView(description);
        tile.AddView(labels, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1));

        var parameters = new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent)
        { BottomMargin = Dp(10) };
        parent.AddView(tile, parameters);
    }

    private GradientDrawable RoundedSurface(Color color, int radiusDp)
    {
        var shape = new GradientDrawable();
        shape.SetColor(color);
        shape.SetCornerRadius(Dp(radiusDp));
        return shape;
    }

    private int Dp(int value) => (int)(value * Resources!.DisplayMetrics!.Density + 0.5f);
}
