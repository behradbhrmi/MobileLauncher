using Android.Content;
using Android.Provider;

namespace MobileLauncher.Android.Platform.Search;

/// <summary>
/// Searches documents under a user-selected Storage Access Framework tree.
/// No broad storage permission or device-wide filesystem scan is used.
/// </summary>
public sealed class DocumentsTreeSearchProvider : ISearchProvider
{
    private static readonly string[] Projection =
    [
        DocumentsContract.Document.ColumnDocumentId,
        DocumentsContract.Document.ColumnDisplayName,
        DocumentsContract.Document.ColumnMimeType,
        DocumentsContract.Document.ColumnLastModified
    ];

    private const int MaximumFoldersVisited = 100;
    private const int MaximumDocumentsScanned = 2500;
    private const int MaximumDepth = 8;
    private readonly ContentResolver _resolver;
    private readonly Func<global::Android.Net.Uri?> _getTreeUri;

    public DocumentsTreeSearchProvider(ContentResolver resolver, Func<global::Android.Net.Uri?> getTreeUri)
    {
        _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        _getTreeUri = getTreeUri ?? throw new ArgumentNullException(nameof(getTreeUri));
    }

    public SearchCategory Category => SearchCategory.Files;

    public Task<IReadOnlyList<SearchResult>> SearchAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var treeUri = _getTreeUri();
        if (treeUri is null || string.IsNullOrWhiteSpace(request.Query))
            return Task.FromResult<IReadOnlyList<SearchResult>>(Array.Empty<SearchResult>());

        var query = request.Query.Trim();
        var results = new List<SearchResult>();
        var rootId = DocumentsContract.GetTreeDocumentId(treeUri);
        var folders = new Queue<(string Id, int Depth)>();
        var visited = new HashSet<string>(StringComparer.Ordinal);
        folders.Enqueue((rootId, 0));
        var scanned = 0;
        var matchedCount = 0;

        while (folders.Count > 0 && results.Count < request.LimitPerProvider &&
            visited.Count < MaximumFoldersVisited && scanned < MaximumDocumentsScanned)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (folderId, depth) = folders.Dequeue();
            if (!visited.Add(folderId)) continue;

            var childrenUri = DocumentsContract.BuildChildDocumentsUriUsingTree(treeUri, folderId);
            using var cursor = _resolver.Query(childrenUri, Projection, null, null,
                DocumentsContract.Document.ColumnDisplayName + " COLLATE NOCASE ASC");
            if (cursor is null) continue;

            var idIndex = cursor.GetColumnIndex(DocumentsContract.Document.ColumnDocumentId);
            var nameIndex = cursor.GetColumnIndex(DocumentsContract.Document.ColumnDisplayName);
            var mimeIndex = cursor.GetColumnIndex(DocumentsContract.Document.ColumnMimeType);
            var modifiedIndex = cursor.GetColumnIndex(DocumentsContract.Document.ColumnLastModified);
            if (idIndex < 0 || nameIndex < 0 || mimeIndex < 0) continue;

            while (cursor.MoveToNext() && scanned++ < MaximumDocumentsScanned)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var id = cursor.GetString(idIndex);
                var name = cursor.GetString(nameIndex) ?? string.Empty;
                var mime = cursor.GetString(mimeIndex) ?? "*/*";
                var isDirectory = StringComparer.Ordinal.Equals(mime, DocumentsContract.Document.MimeTypeDir);

                if (isDirectory)
                {
                    if (depth < MaximumDepth && !string.IsNullOrWhiteSpace(id))
                        folders.Enqueue((id, depth + 1));
                    continue;
                }

                if (!name.Contains(query, StringComparison.OrdinalIgnoreCase)) continue;
                if (matchedCount++ < request.Offset) continue;
                var documentUri = DocumentsContract.BuildDocumentUriUsingTree(treeUri, id);
                var modified = modifiedIndex >= 0 && !cursor.IsNull(modifiedIndex)
                    ? cursor.GetLong(modifiedIndex) : 0L;
                var description = string.IsNullOrWhiteSpace(mime) ? "Selected folder" : mime;
                if (modified > 0)
                    description += " · " + DateTimeOffset.FromUnixTimeMilliseconds(modified).ToLocalTime().ToString("d");
                results.Add(new SearchResult("document:" + id, Category, name, description,
                    mime, documentUri?.ToString(), SearchRanking.Score(name, query)));
                if (results.Count >= request.LimitPerProvider) break;
            }
        }

        return Task.FromResult<IReadOnlyList<SearchResult>>(results
            .OrderByDescending(x => x.Relevance)
            .ThenBy(x => x.Title, StringComparer.CurrentCultureIgnoreCase)
            .ToArray());
    }
}
