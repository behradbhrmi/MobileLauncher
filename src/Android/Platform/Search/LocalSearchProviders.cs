using MobileLauncher.Core;

namespace MobileLauncher.Android.Platform.Search;

public sealed class InstalledAppsSearchProvider : ISearchProvider
{
    private readonly InstalledAppCatalog _catalog;
    public InstalledAppsSearchProvider(InstalledAppCatalog catalog) =>
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
    public SearchCategory Category => SearchCategory.Apps;

    public Task<IReadOnlyList<SearchResult>> SearchAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<SearchResult> results = _catalog.Search(request.Query)
            .Skip(request.Offset).Take(request.LimitPerProvider)
            .Select(app => new SearchResult(
                "app:" + app.PackageName, Category, app.Label, "Installed app",
                "app", app.PackageName, SearchRanking.Score(app.Label, request.Query)))
            .ToArray();
        return Task.FromResult(results);
    }
}

public sealed class LauncherHomeSearchProvider : ISearchProvider
{
    private readonly Func<LauncherState> _state;
    public LauncherHomeSearchProvider(Func<LauncherState> state) =>
        _state = state ?? throw new ArgumentNullException(nameof(state));
    public SearchCategory Category => SearchCategory.Home;

    public Task<IReadOnlyList<SearchResult>> SearchAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var query = request.Query;
        var state = _state();
        var results = state.Groups
            .SelectMany(group => group.Tiles.Select(tile => (group, tile)))
            .Select(x => new
            {
                x.group,
                x.tile,
                Score = Math.Max(SearchRanking.Score(x.tile.Title, query),
                    Math.Max(SearchRanking.Score(x.tile.Detail, query), SearchRanking.Score(x.group.Title, query)))
            })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .Skip(request.Offset).Take(request.LimitPerProvider)
            .Select(x => new SearchResult(
                "home:" + x.tile.Id, Category, x.tile.Title,
                $"Pinned in {x.group.Title} · {x.tile.Detail}",
                x.tile.Glyph, x.tile.Id, x.Score))
            .ToArray();
        return Task.FromResult<IReadOnlyList<SearchResult>>(results);
    }
}

internal static class SearchRanking
{
    public static int Score(string? candidate, string query)
    {
        if (string.IsNullOrWhiteSpace(candidate)) return 0;
        if (candidate.Equals(query, StringComparison.OrdinalIgnoreCase)) return 100;
        if (candidate.StartsWith(query, StringComparison.OrdinalIgnoreCase)) return 70;
        return candidate.Contains(query, StringComparison.OrdinalIgnoreCase) ? 40 : 0;
    }
}
