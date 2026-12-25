using Android.Content;
using Android.Provider;

namespace MobileLauncher.Android.Platform.Search;

/// <summary>Local contacts search, queried only after the user explicitly grants READ_CONTACTS.</summary>
public sealed class ContactsSearchProvider : ISearchProvider
{
    private const int MaximumCandidates = 2500;
    private readonly ContentResolver _resolver;
    private readonly Func<bool> _hasPermission;

    public ContactsSearchProvider(ContentResolver resolver, Func<bool> hasPermission)
    {
        _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        _hasPermission = hasPermission ?? throw new ArgumentNullException(nameof(hasPermission));
    }

    public SearchCategory Category => SearchCategory.Contacts;

    public Task<IReadOnlyList<SearchResult>> SearchAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_hasPermission()) return Task.FromResult<IReadOnlyList<SearchResult>>(Array.Empty<SearchResult>());
        using var cursor = _resolver.Query(
            ContactsContract.Contacts.ContentUri!,
            ["_id", "display_name"],
            "display_name LIKE ?",
            ["%" + request.Query.Trim() + "%"],
            "display_name COLLATE NOCASE ASC");
        if (cursor is null) return Task.FromResult<IReadOnlyList<SearchResult>>(Array.Empty<SearchResult>());
        var idIndex = cursor.GetColumnIndex("_id");
        var nameIndex = cursor.GetColumnIndex("display_name");
        if (idIndex < 0 || nameIndex < 0) return Task.FromResult<IReadOnlyList<SearchResult>>(Array.Empty<SearchResult>());
        var results = new List<SearchResult>();
        var scanned = 0;
        while (scanned < MaximumCandidates && cursor.MoveToNext())
        {
            cancellationToken.ThrowIfCancellationRequested();
            scanned++;
            var id = cursor.GetLong(idIndex);
            var name = cursor.GetString(nameIndex) ?? "Unnamed contact";
            var relevance = SearchRanking.Score(name, request.Query);
            // SQL LIKE treats '%' and '_' as wildcards; keep only genuine text matches.
            if (relevance <= 0) continue;
            var uri = ContentUris.WithAppendedId(ContactsContract.Contacts.ContentUri!, id);
            results.Add(new SearchResult("contact:" + id, Category, name, "On-device contact",
                "contact", uri?.ToString(), relevance));
        }
        return Task.FromResult<IReadOnlyList<SearchResult>>(results
            .OrderByDescending(x => x.Relevance)
            .ThenBy(x => x.Title, StringComparer.CurrentCultureIgnoreCase)
            .Skip(request.Offset)
            .Take(request.LimitPerProvider)
            .ToArray());
    }
}

/// <summary>Local event search, queried only after the user explicitly grants READ_CALENDAR.</summary>
public sealed class CalendarSearchProvider : ISearchProvider
{
    private const int MaximumCandidates = 2500;
    private readonly ContentResolver _resolver;
    private readonly Func<bool> _hasPermission;

    public CalendarSearchProvider(ContentResolver resolver, Func<bool> hasPermission)
    {
        _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        _hasPermission = hasPermission ?? throw new ArgumentNullException(nameof(hasPermission));
    }

    public SearchCategory Category => SearchCategory.Calendar;

    public Task<IReadOnlyList<SearchResult>> SearchAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_hasPermission()) return Task.FromResult<IReadOnlyList<SearchResult>>(Array.Empty<SearchResult>());
        var pattern = "%" + request.Query.Trim() + "%";
        using var cursor = _resolver.Query(
            CalendarContract.Events.ContentUri!,
            ["_id", "title", "dtstart", "eventLocation"],
            "title LIKE ? OR eventLocation LIKE ?",
            [pattern, pattern],
            "dtstart ASC");
        if (cursor is null) return Task.FromResult<IReadOnlyList<SearchResult>>(Array.Empty<SearchResult>());
        var idIndex = cursor.GetColumnIndex("_id");
        var titleIndex = cursor.GetColumnIndex("title");
        var dateIndex = cursor.GetColumnIndex("dtstart");
        var locationIndex = cursor.GetColumnIndex("eventLocation");
        if (idIndex < 0 || titleIndex < 0) return Task.FromResult<IReadOnlyList<SearchResult>>(Array.Empty<SearchResult>());
        var results = new List<SearchResult>();
        var scanned = 0;
        while (scanned < MaximumCandidates && cursor.MoveToNext())
        {
            cancellationToken.ThrowIfCancellationRequested();
            scanned++;
            var id = cursor.GetLong(idIndex);
            var title = cursor.GetString(titleIndex) ?? "Untitled event";
            var location = locationIndex >= 0 ? cursor.GetString(locationIndex) : null;
            var relevance = Math.Max(SearchRanking.Score(title, request.Query),
                SearchRanking.Score(location, request.Query));
            // The provider query may match '%'/'_' as SQL wildcards; do not surface false positives.
            if (relevance <= 0) continue;
            var description = "On-device calendar event";
            if (dateIndex >= 0 && !cursor.IsNull(dateIndex))
                description = DateTimeOffset.FromUnixTimeMilliseconds(cursor.GetLong(dateIndex)).ToLocalTime().ToString("g");
            if (!string.IsNullOrWhiteSpace(location))
                description += " · " + location;
            var uri = ContentUris.WithAppendedId(CalendarContract.Events.ContentUri!, id);
            results.Add(new SearchResult("calendar:" + id, Category, title, description,
                "calendar", uri?.ToString(), relevance));
        }
        return Task.FromResult<IReadOnlyList<SearchResult>>(results
            .OrderByDescending(x => x.Relevance)
            .ThenBy(x => x.Title, StringComparer.CurrentCultureIgnoreCase)
            .Skip(request.Offset)
            .Take(request.LimitPerProvider)
            .ToArray());
    }
}
