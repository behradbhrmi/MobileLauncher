using Android.Content;
using Android.Content.PM;

namespace MobileLauncher.Android.Platform;

public sealed record InstalledApp(string PackageName, string Label);

/// <summary>
/// Queries only activities that opt into the standard Android launcher intent.
/// Package visibility is declared narrowly in the app manifest.
/// </summary>
public sealed class InstalledAppCatalog
{
    private readonly PackageManager _packageManager;
    private readonly object _snapshotLock = new();
    private IReadOnlyList<InstalledApp>? _snapshot;

    public IReadOnlyList<InstalledApp>? CachedSnapshot
    {
        get { lock (_snapshotLock) return _snapshot; }
    }

    /// <summary>Builds the installed-app snapshot off the UI thread.</summary>
    public Task<IReadOnlyList<InstalledApp>> GetSnapshotAsync(CancellationToken cancellationToken = default) =>
        Task.Run(GetSnapshot, cancellationToken);

    public InstalledAppCatalog(PackageManager packageManager) =>
        _packageManager = packageManager ?? throw new ArgumentNullException(nameof(packageManager));

    /// <summary>Invalidates the cached package snapshot after returning to the launcher.</summary>
    public void Refresh()
    {
        lock (_snapshotLock) _snapshot = null;
    }

    public IReadOnlyList<InstalledApp> Search(string? query)
    {
        var normalized = query?.Trim() ?? string.Empty;
        return GetSnapshot()
            .Where(app => normalized.Length == 0 ||
                app.Label.Contains(normalized, StringComparison.OrdinalIgnoreCase))
            .OrderBy(app => app.Label, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();
    }

    private IReadOnlyList<InstalledApp> GetSnapshot()
    {
        lock (_snapshotLock)
        {
            if (_snapshot is not null) return _snapshot;

            var intent = new Intent(Intent.ActionMain);
            intent.AddCategory(Intent.CategoryLauncher);

#pragma warning disable CS0618
            var resolved = _packageManager.QueryIntentActivities(intent, 0) ?? [];
#pragma warning restore CS0618

            _snapshot = resolved
                .Where(item => item.ActivityInfo is not null)
                .Select(item => new InstalledApp(
                    item.ActivityInfo!.PackageName!,
                    item.LoadLabel(_packageManager)?.ToString() ?? item.ActivityInfo.Name ?? item.ActivityInfo.PackageName!))
                .Where(app => !string.IsNullOrWhiteSpace(app.PackageName) && !string.IsNullOrWhiteSpace(app.Label))
                .GroupBy(app => app.PackageName, StringComparer.Ordinal)
                .Select(group => group.OrderBy(app => app.Label, StringComparer.CurrentCultureIgnoreCase).First())
                .OrderBy(app => app.Label, StringComparer.CurrentCultureIgnoreCase)
                .ToArray();

            return _snapshot;
        }
    }
}
