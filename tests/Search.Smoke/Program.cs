using MobileLauncher.Android.Platform.Search;

var provider = new PagedProvider(120);
var coordinator = new SearchCoordinator([provider]);

var first = await coordinator.SearchAsync("sample", 50, offset: 0);
var second = await coordinator.SearchAsync("sample", 50, offset: 50);
var third = await coordinator.SearchAsync("sample", 50, offset: 100);

Assert(first.Count == 50, "first page should contain 50 results");
Assert(second.Count == 50, "second page should contain 50 results");
Assert(third.Count == 20, "last page should contain the remaining 20 results");
Assert(first[0].Id == "item:000" && first[^1].Id == "item:049", "first page boundaries are incorrect");
Assert(second[0].Id == "item:050" && second[^1].Id == "item:099", "second page boundaries are incorrect");
Assert(third[0].Id == "item:100" && third[^1].Id == "item:119", "last page boundaries are incorrect");

var allIds = first.Concat(second).Concat(third).Select(x => x.Id).ToArray();
Assert(allIds.Distinct(StringComparer.Ordinal).Count() == 120, "pages must not overlap or omit result IDs");

var clamped = await coordinator.SearchAsync("sample", 500, offset: -20);
Assert(clamped.Count == 50, "page size must remain capped at 50");
Assert(provider.LastRequest?.Offset == 0, "negative offsets must be clamped to zero");

var resilient = new SearchCoordinator([new ThrowingProvider(), new PagedProvider(3)]);
var resilientResults = await resilient.SearchAsync("sample", 50);
Assert(resilientResults.Count == 3, "a failed provider must not suppress healthy provider results");

Console.WriteLine("PASS: Search pagination boundaries, stable offsets, uniqueness, clamping and provider isolation");

static void Assert(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

sealed class PagedProvider : ISearchProvider
{
    private readonly SearchResult[] _results;
    public PagedProvider(int count)
    {
        _results = Enumerable.Range(0, count)
            .Select(i => new SearchResult($"item:{i:000}", SearchCategory.Apps, $"Sample {i:000}", "Fixture", Relevance: 50))
            .ToArray();
    }

    public SearchCategory Category => SearchCategory.Apps;
    public SearchRequest? LastRequest { get; private set; }

    public Task<IReadOnlyList<SearchResult>> SearchAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        LastRequest = request;
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<SearchResult> page = _results.Skip(request.Offset).Take(request.LimitPerProvider).ToArray();
        return Task.FromResult(page);
    }
}

sealed class ThrowingProvider : ISearchProvider
{
    public SearchCategory Category => SearchCategory.Files;
    public Task<IReadOnlyList<SearchResult>> SearchAsync(SearchRequest request, CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException("fixture provider failure");
}
