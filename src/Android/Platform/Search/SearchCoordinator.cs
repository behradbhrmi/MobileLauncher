namespace MobileLauncher.Android.Platform.Search;

/// <summary>Runs independent search sources concurrently and returns deterministic, relevance-ranked pages.</summary>
public sealed class SearchCoordinator
{
    private readonly IReadOnlyList<ISearchProvider> _providers;

    public SearchCoordinator(IEnumerable<ISearchProvider> providers) =>
        _providers = providers?.ToArray() ?? throw new ArgumentNullException(nameof(providers));

    public async Task<IReadOnlyList<SearchResult>> SearchAsync(
        string? query,
        int limitPerCategory = 12,
        CancellationToken cancellationToken = default,
        int offset = 0)
    {
        var normalized = query?.Trim() ?? string.Empty;
        if (normalized.Length < 2) return Array.Empty<SearchResult>();
        var request = new SearchRequest(normalized, Math.Clamp(limitPerCategory, 1, 50), Math.Max(0, offset));
        // Providers may call synchronous Android ContentResolver APIs. Run each source
        // away from the UI thread so a large local document tree cannot freeze Search.
        var tasks = _providers.Select(provider => Task.Run(async () =>
        {
            try { return await provider.SearchAsync(request, cancellationToken).ConfigureAwait(false); }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
            catch { return Array.Empty<SearchResult>(); }
        }, cancellationToken));
        var results = await Task.WhenAll(tasks).ConfigureAwait(false);
        return results.SelectMany(x => x)
            .Where(x => !string.IsNullOrWhiteSpace(x.Title))
            .GroupBy(x => x.Id, StringComparer.Ordinal)
            .Select(group => group.OrderByDescending(x => x.Relevance).First())
            .OrderBy(x => x.Category).ThenByDescending(x => x.Relevance)
            .ThenBy(x => x.Title, StringComparer.CurrentCultureIgnoreCase).ToArray();
    }
}
