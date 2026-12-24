using Android.Content;
using Android.Provider;

namespace MobileLauncher.Android.Platform.Search;

/// <summary>Local contacts search, queried only after the user explicitly grants READ_CONTACTS.</summary>
public sealed class ContactsSearchProvider : ISearchProvider
{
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
        while (results.Count < request.LimitPerProvider && cursor.MoveToNext())
        {
            cancellationToken.ThrowIfCancellationRequested();
            var id = cursor.GetLong(idIndex);
            var name = cursor.GetString(nameIndex) ?? "Unnamed contact";
            var uri = ContentUris.WithAppendedId(ContactsContract.Contacts.ContentUri!, id);
            results.Add(new SearchResult("contact:" + id, Category, name, "On-device contact",
                "contact", uri?.ToString(), SearchRanking.Score(name, request.Query)));
        }
        return Task.FromResult<IReadOnlyList<SearchResult>>(results);
    }
}

/// <summary>Local event search, queried only after the user explicitly grants READ_CALENDAR.</summary>
public sealed class CalendarSearchProvider : ISearchProvider
{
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
        while (results.Count < request.LimitPerProvider && cursor.MoveToNext())
        {
            cancellationToken.ThrowIfCancellationRequested();
            var id = cursor.GetLong(idIndex);
            var title = cursor.GetString(titleIndex) ?? "Untitled event";
            var description = "On-device calendar event";
            if (dateIndex >= 0 && !cursor.IsNull(dateIndex))
                description = DateTimeOffset.FromUnixTimeMilliseconds(cursor.GetLong(dateIndex)).ToLocalTime().ToString("g");
            if (locationIndex >= 0 && !string.IsNullOrWhiteSpace(cursor.GetString(locationIndex)))
                description += " · " + cursor.GetString(locationIndex);
            var uri = ContentUris.WithAppendedId(CalendarContract.Events.ContentUri!, id);
            results.Add(new SearchResult("calendar:" + id, Category, title, description,
                "calendar", uri?.ToString(), SearchRanking.Score(title, request.Query)));
        }
        return Task.FromResult<IReadOnlyList<SearchResult>>(results);
    }
}
