namespace MobileLauncher.Core;

/// <summary>Supported grid geometry for Home live tiles.</summary>
public enum HomeTileGeometryPreset
{
    OneByOne,
    OneByTwo,
    TwoByOne,
    TwoByTwo,
    TwoByFour,
    FourByTwo,
    FourByFour
}

public sealed record HomeTileGeometry(
    HomeTileGeometryPreset Preset,
    int Columns,
    int Rows,
    bool ShowAppLabel,
    bool PreferIconOnly)
{
    public int Area => Columns * Rows;

    public static IReadOnlyList<HomeTileGeometry> All { get; } =
    [
        new(HomeTileGeometryPreset.OneByOne, 1, 1, false, true),
        new(HomeTileGeometryPreset.OneByTwo, 1, 2, true, false),
        new(HomeTileGeometryPreset.TwoByOne, 2, 1, true, false),
        new(HomeTileGeometryPreset.TwoByTwo, 2, 2, true, false),
        new(HomeTileGeometryPreset.TwoByFour, 2, 4, true, false),
        new(HomeTileGeometryPreset.FourByTwo, 4, 2, true, false),
        new(HomeTileGeometryPreset.FourByFour, 4, 4, true, false)
    ];

    public static HomeTileGeometry Get(HomeTileGeometryPreset preset) =>
        All.FirstOrDefault(item => item.Preset == preset)
        ?? throw new ArgumentOutOfRangeException(nameof(preset));

    /// <summary>Maps the four pre-geometry size values to compatible defaults for older profiles.</summary>
    public static HomeTileGeometryPreset FromLegacySize(LauncherTileSize size) => size switch
    {
        LauncherTileSize.Compact => HomeTileGeometryPreset.OneByOne,
        LauncherTileSize.Standard => HomeTileGeometryPreset.TwoByTwo,
        LauncherTileSize.Wide => HomeTileGeometryPreset.FourByTwo,
        LauncherTileSize.Large => HomeTileGeometryPreset.FourByFour,
        _ => HomeTileGeometryPreset.TwoByTwo
    };

    public static IReadOnlyList<string> ValidateCatalog()
    {
        var errors = new List<string>();
        var presets = new HashSet<HomeTileGeometryPreset>();
        foreach (var item in All)
        {
            if (!Enum.IsDefined(item.Preset) || !presets.Add(item.Preset))
                errors.Add($"Tile geometry preset is unsupported or duplicated: '{item.Preset}'.");
            if (item.Columns is < 1 or > 4 || item.Rows is < 1 or > 4)
                errors.Add($"Tile geometry '{item.Preset}' exceeds the 4x4 grid bounds.");
            if (item.Preset == HomeTileGeometryPreset.OneByOne &&
                (!item.PreferIconOnly || item.ShowAppLabel))
                errors.Add("The 1x1 tile must prioritize its icon and hide its label by default.");
        }
        return errors;
    }
}
