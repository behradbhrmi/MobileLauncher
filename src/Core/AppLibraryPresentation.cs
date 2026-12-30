using System.Globalization;

namespace MobileLauncher.Core;

public enum AppLibraryLayoutMode
{
    AlphabeticalList,
    Grid
}

public enum AppLibrarySortMode
{
    Alphabetical,
    RecentlyInstalled,
    RecentlyUsed
}

public sealed record AppLibraryEntry(
    string StableId,
    string DisplayName,
    DateTimeOffset? InstalledAtUtc = null,
    DateTimeOffset? LastUsedAtUtc = null);

public sealed record AppLibraryAlphabeticalSection(
    string Heading,
    IReadOnlyList<AppLibraryEntry> Apps);

/// <summary>
/// Platform-neutral app-library projection. Alphabetical list mode groups by the first
/// Unicode text element; grid mode can reuse the same stable alphabetical ordering.
/// </summary>
public static class AppLibraryPresentation
{
    public static IReadOnlyList<string> ValidateEntries(IEnumerable<AppLibraryEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var errors = new List<string>();
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var app in entries)
        {
            if (string.IsNullOrWhiteSpace(app.StableId) || !ids.Add(app.StableId))
                errors.Add($"App stable ID is empty or duplicated: '{app.StableId}'.");
            if (string.IsNullOrWhiteSpace(app.DisplayName))
                errors.Add($"App '{app.StableId}' has no display name.");
        }
        return errors;
    }

    public static IReadOnlyList<AppLibraryEntry> Sort(
        IEnumerable<AppLibraryEntry> entries,
        AppLibrarySortMode mode,
        CultureInfo? culture = null)
    {
        ArgumentNullException.ThrowIfNull(entries);
        if (!Enum.IsDefined(mode))
            throw new ArgumentOutOfRangeException(nameof(mode));
        var apps = entries.ToArray();
        var errors = ValidateEntries(apps);
        if (errors.Count != 0)
            throw new ArgumentException("Invalid app library: " + string.Join(" ", errors), nameof(entries));

        culture ??= CultureInfo.CurrentCulture;
        return mode switch
        {
            AppLibrarySortMode.Alphabetical => apps
                .OrderBy(app => app.DisplayName, StringComparer.Create(culture, true))
                .ThenBy(app => app.StableId, StringComparer.Ordinal)
                .ToArray(),
            AppLibrarySortMode.RecentlyInstalled => apps
                .OrderByDescending(app => app.InstalledAtUtc ?? DateTimeOffset.MinValue)
                .ThenBy(app => app.DisplayName, StringComparer.Create(culture, true))
                .ToArray(),
            AppLibrarySortMode.RecentlyUsed => apps
                .OrderByDescending(app => app.LastUsedAtUtc ?? DateTimeOffset.MinValue)
                .ThenBy(app => app.DisplayName, StringComparer.Create(culture, true))
                .ToArray(),
            _ => throw new ArgumentOutOfRangeException(nameof(mode))
        };
    }

    public static IReadOnlyList<AppLibraryAlphabeticalSection> BuildAlphabeticalSections(
        IEnumerable<AppLibraryEntry> entries,
        CultureInfo? culture = null)
    {
        culture ??= CultureInfo.CurrentCulture;
        var sorted = Sort(entries, AppLibrarySortMode.Alphabetical, culture);
        return sorted
            .GroupBy(app => GetHeading(app.DisplayName, culture), StringComparer.Create(culture, true))
            .OrderBy(group => group.Key, StringComparer.Create(culture, true))
            .Select(group => new AppLibraryAlphabeticalSection(group.Key, group.ToArray()))
            .ToArray();
    }

    private static string GetHeading(string displayName, CultureInfo culture)
    {
        var name = displayName.Trim();
        if (name.Length == 0) return "#";
        var first = StringInfo.GetNextTextElement(name);
        return char.IsLetterOrDigit(first, 0) ? first.ToUpper(culture) : "#";
    }
}
