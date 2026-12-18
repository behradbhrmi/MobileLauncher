using Android.App;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Views;
using Android.Widget;

namespace MobileLauncher.Android;

[Activity(
    Label = "Metro Fluent",
    MainLauncher = true,
    Exported = true,
    LaunchMode = Android.Content.PM.LaunchMode.SingleTask)]
[IntentFilter(
    new[] { Android.Content.Intent.ActionMain },
    Categories = new[] { Android.Content.Intent.CategoryHome, Android.Content.Intent.CategoryDefault })]
public sealed class MainActivity : Activity
{
    private readonly Color _canvas = Color.ParseColor("#101820");
    private readonly Color _surface = Color.ParseColor("#1B2A38");
    private readonly Color _primary = Color.ParseColor("#F4F7FA");
    private readonly Color _muted = Color.ParseColor("#A9BAC8");
    private readonly Color _accent = Color.ParseColor("#35B8B0");

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        Window?.SetStatusBarColor(_canvas);
        Window?.SetNavigationBarColor(_canvas);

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
            Hint = "Search apps",
            SingleLine = true,
            TextSize = 16,
            InputType = Android.Text.InputTypes.ClassText
        };
        search.SetTextColor(_primary);
        search.SetHintTextColor(_muted);
        search.SetPadding(Dp(16), Dp(8), Dp(16), Dp(8));
        search.Background = RoundedSurface(_surface, 18);
        content.AddView(search, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent, Dp(54)) { BottomMargin = Dp(26) });

        AddText(content, "FAVORITES", 12, _muted, true, 0, 12);
        AddTile(content, "Weather", "24°  ·  Clear skies", "☀");
        AddTile(content, "Calendar", "Today  ·  Your schedule", "▦");
        AddTile(content, "Now playing", "Your music, one tap away", "♫");

        AddText(content, "DAILY", 12, _muted, true, 18, 12);
        AddTile(content, "Photos", "Memories and moments", "▧");
        AddTile(content, "Notes", "Capture an idea", "✎");

        AddText(content, "Native Android foundation · Preview build", 11, _muted, false, 20, 0);
        SetContentView(scroll);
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
            Gravity = GravityFlags.CenterVertical,
            Background = RoundedSurface(_surface, 20),
            Clickable = true,
            Focusable = true,
            ContentDescription = $"{title}. {detail}. Preview tile."
        };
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
