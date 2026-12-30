namespace MobileLauncher.Core;

public enum LauncherTileSize { Compact, Standard, Wide, Large }

public sealed record TileContentReference(string Provider, string Key);

public sealed record LauncherTile(
    string Id, string GroupId, int Order, LauncherTileSize Size,
    string Title, string Detail, string Glyph, TileContentReference Content)
{
    /// <summary>Optional explicit geometry. Null preserves legacy size mapping for older saved profiles.</summary>
    public HomeTileGeometryPreset? Geometry { get; init; }
}

public sealed record LauncherGroup(
    string Id, string Title, int Order, IReadOnlyList<LauncherTile> Tiles);

public sealed record LauncherPreferences(
    string ExperiencePackId, string ThemeMode, string Density, string LayoutMode);

public sealed record LauncherState(
    int SchemaVersion, IReadOnlyList<LauncherGroup> Groups, LauncherPreferences Preferences);

public static class LauncherDefaults
{
    public static LauncherState Create() => new(
        1,
        [
            new("favorites", "Favorites", 0,
            [
                new("weather", "favorites", 0, LauncherTileSize.Wide, "Weather",
                    "24° · Clear skies", "☀", new("demo", "weather")),
                new("calendar", "favorites", 1, LauncherTileSize.Standard, "Calendar",
                    "Today · Your schedule", "▦", new("demo", "calendar")),
                new("music", "favorites", 2, LauncherTileSize.Standard, "Now playing",
                    "Your music, one tap away", "♫", new("demo", "music"))
            ]),
            new("daily", "Daily", 1,
            [
                new("photos", "daily", 0, LauncherTileSize.Standard, "Photos",
                    "Memories and moments", "▧", new("demo", "photos")),
                new("notes", "daily", 1, LauncherTileSize.Standard, "Notes",
                    "Capture an idea", "✎", new("demo", "notes"))
            ])
        ],
        new("metro-fluent", "dark", "balanced", "canvas"));
}

public static class LauncherStateValidator
{
    public static IReadOnlyList<string> Validate(LauncherState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        var errors = new List<string>();
        if (state.SchemaVersion != 1) errors.Add("Unsupported schema version.");

        var groupIds = new HashSet<string>(StringComparer.Ordinal);
        var tileIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var group in state.Groups)
        {
            if (string.IsNullOrWhiteSpace(group.Id) || !groupIds.Add(group.Id))
                errors.Add($"Group id is empty or duplicated: '{group.Id}'.");
            if (string.IsNullOrWhiteSpace(group.Title))
                errors.Add($"Group '{group.Id}' has no title.");

            foreach (var tile in group.Tiles)
            {
                if (string.IsNullOrWhiteSpace(tile.Id) || !tileIds.Add(tile.Id))
                    errors.Add($"Tile id is empty or duplicated: '{tile.Id}'.");
                if (!StringComparer.Ordinal.Equals(tile.GroupId, group.Id))
                    errors.Add($"Tile '{tile.Id}' references the wrong group.");
                if (string.IsNullOrWhiteSpace(tile.Title))
                    errors.Add($"Tile '{tile.Id}' has no title.");
                if (string.IsNullOrWhiteSpace(tile.Content.Provider) ||
                    string.IsNullOrWhiteSpace(tile.Content.Key))
                    errors.Add($"Tile '{tile.Id}' has an invalid content reference.");
            }
        }
        return errors;
    }
}
