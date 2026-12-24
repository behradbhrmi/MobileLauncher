using Android.Graphics;

namespace MobileLauncher.Android.Presentation;

public sealed record ExperiencePackTokens(
    string Id,
    string DisplayName,
    string CanvasDark,
    string SurfaceDark,
    string CanvasLight,
    string SurfaceLight,
    string AccentDark,
    string AccentLight,
    int TileRadiusDp,
    int ControlRadiusDp,
    int ScreenGutterDp,
    int TileGapDp,
    int DisplayTitleSp,
    int BodySp,
    bool UseStrongTileColor,
    bool UseCompactTypography,
    bool UseMaterialSurfaces)
{
    public static IReadOnlyList<ExperiencePackTokens> All { get; } =
    [
        new("metro-fluent", "Metro Fluent", "#101820", "#1B2A38", "#EDF2F6", "#FFFFFF", "#35B8B0", "#087F78", 8, 6, 18, 8, 36, 15, true, false, true),
        new("fluent-mobile", "Fluent Mobile", "#17191D", "#252A31", "#F2F3F5", "#FFFFFF", "#60A5FA", "#1769AA", 22, 16, 20, 12, 32, 15, false, false, true),
        new("modern-metro", "Modern Metro", "#050505", "#171717", "#F7F7F7", "#FFFFFF", "#0078D4", "#0067B8", 2, 2, 16, 6, 40, 16, true, true, false),
        new("classic-mobile", "Classic Mobile", "#202B38", "#30445A", "#E8EEF4", "#F8FAFC", "#4FC1E9", "#087EAA", 10, 8, 14, 6, 30, 14, true, true, false),
        new("xp-nostalgia", "XP Nostalgia", "#173A70", "#2B65A8", "#DCEBFA", "#F5FAFF", "#F7C843", "#D18A00", 6, 6, 14, 6, 30, 14, true, true, false)
    ];

    public static ExperiencePackTokens Resolve(string? id) =>
        All.FirstOrDefault(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase)) ?? All[0];

    public Color Canvas(bool light) => Color.ParseColor(light ? CanvasLight : CanvasDark);
    public Color Surface(bool light) => Color.ParseColor(light ? SurfaceLight : SurfaceDark);
    public Color Accent(bool light) => Color.ParseColor(light ? AccentLight : AccentDark);
}
