using Android.App;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Views;
using Android.Views.InputMethods;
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
    private ScrollView? _scroll;
    private EditText? _search;
    private string _searchQuery = string.Empty;
    private bool _showAllApps;
    private bool _lightTheme;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        Window?.SetStatusBarColor(_canvas);
        Window?.SetNavigationBarColor(_canvas);
        _appCatalog = new InstalledAppCatalog(PackageManager!);

        var root = new LinearLayout(this) { Orientation = Orientation.Vertical };
        root.SetBackgroundColor(_canvas);
        var content = new LinearLayout(this) { Orientation = Orientation.Vertical };
        content.SetPadding(Dp(22), Dp(28), Dp(22), Dp(28));
        content.SetBackgroundColor(_canvas);
        _scroll = new ScrollView(this) { FillViewport = true };
        _scroll.AddView(content);
        root.AddView(_scroll, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, 0, 1));

        AddText(content, "METRO FLUENT  /  HOME", 12, _accent, true, 0, 18);
        AddText(content, "Your space.", 32, _primary, true, 0, 4);
        AddText(content, "A calm place for the things you use every day.", 14, _muted, false, 0, 22);

        _search = new EditText(this)
        {
            Hint = "Search installed apps",
            TextSize = 16,
            InputType = global::Android.Text.InputTypes.ClassText
        };
        _search.SetSingleLine(true);
        _search.SetTextColor(_primary);
        _search.SetHintTextColor(_muted);
        _search.SetPadding(Dp(16), Dp(8), Dp(16), Dp(8));
        _search.Background = RoundedSurface(_surface, 18);
        content.AddView(_search, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, Dp(54)) { BottomMargin = Dp(14) });

        AddText(content, "YOUR APPS", 12, _muted, true, 0, 8);
        _appResults = new LinearLayout(this) { Orientation = Orientation.Vertical };
        content.AddView(_appResults, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
        _search.TextChanged += (_, _) =>
        {
            _searchQuery = _search.Text ?? string.Empty;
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
        root.AddView(CreateDock(), new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, Dp(72)));
        SetContentView(root);
    }

    protected override void OnResume()
    {
        base.OnResume();
        _appCatalog?.Refresh();
        RenderAppResults(_searchQuery);
    }

    private LinearLayout CreateDock()
    {
        var dock = new LinearLayout(this) { Orientation = Orientation.Horizontal };
        dock.SetGravity(GravityFlags.Center);
        dock.SetPadding(Dp(8), Dp(6), Dp(8), Dp(8));
        dock.SetBackgroundColor(_canvas);
        dock.AddView(CreateDockButton("⌂", "Home", () =>
        {
            _showAllApps = false;
            RenderAppResults(_searchQuery);
            _scroll?.SmoothScrollTo(0, 0);
        }));
        dock.AddView(CreateDockButton("⌕", "Search", () =>
        {
            _search?.RequestFocus();
            _search?.Post(() =>
            {
                var input = (InputMethodManager?)GetSystemService(InputMethodService);
                input?.ShowSoftInput(_search, ShowFlags.Implicit);
            });
        }));
        dock.AddView(CreateDockButton("▦", "Apps", () =>
        {
            _showAllApps = true;
            RenderAppResults(_searchQuery);
            _scroll?.SmoothScrollTo(0, 0);
        }));
        dock.AddView(CreateDockButton("◐", "Theme", ToggleTheme));
        return dock;
    }

    private View CreateDockButton(string glyph, string label, Action action)
    {
        var button = new TextView(this)
        {
            Text = glyph + "\\n" + label,
            TextSize = 12,
            Gravity = GravityFlags.Center,
            Clickable = true,
            Focusable = true,
            ContentDescription = label
        };
        button.SetTextColor(_primary);
        button.SetPadding(Dp(8), Dp(5), Dp(8), Dp(5));
        button.SetBackground(RoundedSurface(_surface, 14));
        button.Click += (_, _) => action();
        dockButtonLayout(button);
        return button;

        void dockButtonLayout(View view) => dock.AddView(view,
            new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.MatchParent, 1)
            { LeftMargin = Dp(3), RightMargin = Dp(3) });
    }

    private void ToggleTheme()
    {
        _lightTheme = !_lightTheme;
        var canvas = Color.ParseColor(_lightTheme ? "#EDF2F6" : "#101820");
        var surface = Color.ParseColor(_lightTheme ? "#FFFFFF" : "#1B2A38");
        var foreground = Color.ParseColor(_lightTheme ? "#17232D" : "#F4F7FA");
        var muted = Color.ParseColor(_lightTheme ? "#526575" : "#A9BAC8");
        Window?.SetStatusBarColor(canvas);
        Window?.SetNavigationBarColor(canvas);
        _scroll?.SetBackgroundColor(canvas);
        if (_scroll?.GetChildAt(0) is View content) content.SetBackgroundColor(canvas);
        _search?.SetTextColor(foreground);
        _search?.SetHintTextColor(muted);
        if (_search is not null) _search.Background = RoundedSurface(surface, 18);
        if (_appResults is not null)
            for (var i = 0; i < _appResults.ChildCount; i++)
                if (_appResults.GetChildAt(i) is TextView row)
                {
                    row.SetTextColor(foreground);
                    row.Background = RoundedSurface(surface, 14);
                }
        Toast.MakeText(this, _lightTheme ? "Light theme preview" : "Dark theme preview", ToastLength.Short)?.Show();
    }

    private void RenderAppResults(string query)
    {
        if (_appResults is null || _appCatalog is null) return;
        _appResults.RemoveAllViews();
        var apps = _appCatalog.Search(query);
        var visible = _showAllApps ? apps : apps.Take(8).ToArray();
        if (!visible.Any())
        {
            AddText(_appResults, "No matching launchable apps.", 13, _muted, false, 4, 12);
            return;
        }

        foreach (var app in visible)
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

    private void OpenTileDestination(string title)
    {
        var app = _appCatalog?.Search(string.Empty)
            .FirstOrDefault(item => item.Label.Contains(title, StringComparison.OrdinalIgnoreCase));
        if (app is not null)
        {
            LaunchApp(app.PackageName);
            return;
        }

        Toast.MakeText(this, $"{title} is a preview tile; no matching installed app is available.", ToastLength.Short)?.Show();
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
            ContentDescription = $"{title}. {detail}. Open matching installed app if available."
        };
        tile.SetGravity(GravityFlags.CenterVertical);
        tile.SetPadding(Dp(18), Dp(16), Dp(18), Dp(16));
        tile.Click += (_, _) => OpenTileDestination(title);

        var symbol = new TextView(this) { Text = glyph, TextSize = 25, Gravity = GravityFlags.Center };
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

        parent.AddView(tile, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent)
        { BottomMargin = Dp(10) });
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
