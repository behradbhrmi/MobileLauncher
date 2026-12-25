namespace MobileLauncher.Android.Platform.Search;

public enum SearchCategory { Apps, Files, Photos, Videos, Audio, Contacts, Calendar, Settings, Home, Web }

public sealed record SearchResult(string Id, SearchCategory Category, string Title, string Description, string? Icon = null, string? ActionKey = null, int Relevance = 0, string? ThumbnailUri = null, string? Metadata = null);
public sealed record SearchRequest(string Query, int LimitPerProvider = 12, int Offset = 0);

public interface ISearchProvider
{
    SearchCategory Category { get; }
    Task<IReadOnlyList<SearchResult>> SearchAsync(SearchRequest request, CancellationToken cancellationToken = default);
}
