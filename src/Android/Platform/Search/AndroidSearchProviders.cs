using Android.Content;

namespace MobileLauncher.Android.Platform.Search;

public sealed class AndroidSettingsSearchProvider : ISearchProvider
{
    private static readonly (string Title, string Action)[] Destinations =
    [
        ("Wi-Fi", "android.settings.WIFI_SETTINGS"),
        ("Bluetooth", "android.settings.BLUETOOTH_SETTINGS"),
        ("Display", "android.settings.DISPLAY_SETTINGS"),
        ("Sound", "android.settings.SOUND_SETTINGS"),
        ("Notifications", "android.settings.NOTIFICATION_SETTINGS"),
        ("Battery", "android.settings.BATTERY_SAVER_SETTINGS"),
        ("Storage", "android.settings.INTERNAL_STORAGE_SETTINGS"),
        ("Installed apps", "android.settings.APPLICATION_SETTINGS"),
        ("Date and time", "android.settings.DATE_SETTINGS"),
        ("Language and input", "android.settings.INPUT_METHOD_SETTINGS")
    ];

    public SearchCategory Category => SearchCategory.Settings;

    public Task<IReadOnlyList<SearchResult>> SearchAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<SearchResult> results = Destinations
            .Select(x => new
            {
                x.Title,
                x.Action,
                Score = SearchRanking.Score(x.Title, request.Query)
            })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .Skip(request.Offset).Take(request.LimitPerProvider)
            .Select(x => new SearchResult("setting:" + x.Action, Category, x.Title,
                "Android system setting", "settings", x.Action, x.Score))
            .ToArray();
        return Task.FromResult(results);
    }

    public static bool TryOpen(Context context, SearchResult result)
    {
        if (result.Category != SearchCategory.Settings || string.IsNullOrWhiteSpace(result.ActionKey))
            return false;
        try
        {
            context.StartActivity(new Intent(result.ActionKey));
            return true;
        }
        catch (ActivityNotFoundException)
        {
            return false;
        }
    }
}

public sealed class ExplicitWebSearchProvider : ISearchProvider
{
    public SearchCategory Category => SearchCategory.Web;

    public Task<IReadOnlyList<SearchResult>> SearchAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<SearchResult> results =
        [
            new SearchResult("web:" + request.Query, Category,
                $"Search the web for “{request.Query}”",
                "Open your browser with this query", "web", request.Query, 1)
        ];
        return Task.FromResult(results);
    }

    public static bool TryOpen(Context context, SearchResult result)
    {
        if (result.Category != SearchCategory.Web || string.IsNullOrWhiteSpace(result.ActionKey))
            return false;
        try
        {
            var intent = new Intent(Intent.ActionWebSearch);
            intent.PutExtra("query", result.ActionKey);
            context.StartActivity(intent);
            return true;
        }
        catch (ActivityNotFoundException)
        {
            return false;
        }
    }
}
