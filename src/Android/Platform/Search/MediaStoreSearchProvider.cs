using Android.Content;
using Android.Provider;

namespace MobileLauncher.Android.Platform.Search;

/// <summary>
/// Searches one user-visible MediaStore collection. Access is checked at query time so
/// revoked permissions and partial grants are handled without crashing Search.
/// </summary>
public sealed class MediaStoreSearchProvider : ISearchProvider
{
    private const int MaximumCandidates = 2500;
    private static readonly string[] BaseProjection =
    [
        "_id",
        "_display_name",
        "mime_type",
        "date_modified",
        "_size"
    ];

    private readonly ContentResolver _resolver;
    private readonly global::Android.Net.Uri _collection;
    private readonly Func<bool> _hasPermission;

    public MediaStoreSearchProvider(
        ContentResolver resolver,
        SearchCategory category,
        Func<bool> hasPermission)
    {
        _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        _hasPermission = hasPermission ?? throw new ArgumentNullException(nameof(hasPermission));
        Category = category;
        _collection = category switch
        {
            SearchCategory.Photos => MediaStore.Images.Media.ExternalContentUri!,
            SearchCategory.Videos => MediaStore.Video.Media.ExternalContentUri!,
            SearchCategory.Audio => MediaStore.Audio.Media.ExternalContentUri!,
            _ => throw new ArgumentOutOfRangeException(nameof(category), "MediaStore supports Photos, Videos, or Audio.")
        };
    }

    public SearchCategory Category { get; }

    public Task<IReadOnlyList<SearchResult>> SearchAsync(
        SearchRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_hasPermission() || string.IsNullOrWhiteSpace(request.Query))
            return Task.FromResult<IReadOnlyList<SearchResult>>(Array.Empty<SearchResult>());

        var query = request.Query.Trim();
        var projection = Category switch
        {
            SearchCategory.Photos => BaseProjection.Concat(["width", "height"]).ToArray(),
            SearchCategory.Videos => BaseProjection.Concat(["duration", "width", "height"]).ToArray(),
            SearchCategory.Audio => BaseProjection.Concat(["duration"]).ToArray(),
            _ => BaseProjection
        };
        var escapedQuery = query.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("%", "\\%", StringComparison.Ordinal).Replace("_", "\\_", StringComparison.Ordinal);
        var pattern = "%" + escapedQuery + "%";
        using var cursor = _resolver.Query(
            _collection,
            projection,
            "_display_name LIKE ? ESCAPE '\\'",
            [pattern],
            "date_modified DESC");

        if (cursor is null)
            return Task.FromResult<IReadOnlyList<SearchResult>>(Array.Empty<SearchResult>());

        var idIndex = cursor.GetColumnIndex("_id");
        var nameIndex = cursor.GetColumnIndex("_display_name");
        var mimeIndex = cursor.GetColumnIndex("mime_type");
        var dateIndex = cursor.GetColumnIndex("date_modified");
        var sizeIndex = cursor.GetColumnIndex("_size");
        var durationIndex = cursor.GetColumnIndex("duration");
        var widthIndex = cursor.GetColumnIndex("width");
        var heightIndex = cursor.GetColumnIndex("height");
        if (idIndex < 0 || nameIndex < 0)
            return Task.FromResult<IReadOnlyList<SearchResult>>(Array.Empty<SearchResult>());

        var results = new List<SearchResult>();
        var scanned = 0;
        while (scanned < MaximumCandidates && cursor.MoveToNext())
        {
            cancellationToken.ThrowIfCancellationRequested();
            scanned++;
            var id = cursor.GetLong(idIndex);
            var name = cursor.GetString(nameIndex) ?? "Untitled media";
            var mime = mimeIndex >= 0 ? cursor.GetString(mimeIndex) : null;
            var modified = dateIndex >= 0 ? cursor.GetLong(dateIndex) : 0L;
            var size = sizeIndex >= 0 ? cursor.GetLong(sizeIndex) : 0L;
            var duration = durationIndex >= 0 ? cursor.GetLong(durationIndex) : 0L;
            var width = widthIndex >= 0 ? cursor.GetLong(widthIndex) : 0L;
            var height = heightIndex >= 0 ? cursor.GetLong(heightIndex) : 0L;
            var uri = ContentUris.WithAppendedId(_collection, id);
            var score = SearchRanking.Score(name, query);
            if (score <= 0) continue;

            var description = string.IsNullOrWhiteSpace(mime) ? "On this device" : mime;
            if (modified > 0)
                description += " · " + DateTimeOffset.FromUnixTimeSeconds(modified).ToLocalTime().ToString("d");

            var metadata = new List<string>();
            if (size > 0) metadata.Add(FormatSize(size));
            if (duration > 0) metadata.Add(FormatDuration(duration));
            if (width > 0 && height > 0) metadata.Add($"{width} × {height}");

            results.Add(new SearchResult(
                Category.ToString().ToLowerInvariant() + ":" + id,
                Category,
                name,
                description,
                mime,
                uri?.ToString(),
                score,
                Category is SearchCategory.Photos or SearchCategory.Videos ? uri?.ToString() : null,
                metadata.Count == 0 ? null : string.Join(" · ", metadata)));
        }

        return Task.FromResult<IReadOnlyList<SearchResult>>(results
            .OrderByDescending(x => x.Relevance)
            .ThenBy(x => x.Title, StringComparer.CurrentCultureIgnoreCase)
            .Skip(request.Offset)
            .Take(request.LimitPerProvider)
            .ToArray());
    }

    private static string FormatSize(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        var value = (double)bytes;
        var unit = 0;
        while (value >= 1024 && unit < units.Length - 1)
        {
            value /= 1024;
            unit++;
        }
        return $"{value:0.#} {units[unit]}";
    }

    private static string FormatDuration(long milliseconds)
    {
        var seconds = Math.Max(0, milliseconds / 1000);
        var hours = seconds / 3600;
        return hours > 0
            ? $"{hours}:{(seconds % 3600) / 60:00}:{seconds % 60:00}"
            : $"{seconds / 60}:{seconds % 60:00}";
    }
}
