# Universal Search Architecture

## Product contract

Search is a first-class launcher destination, not an app-library filter. A single query fans out to independent providers and returns grouped, actionable results. A missing permission, unavailable provider, timeout, or provider failure must never prevent other categories from returning results.

## Search sources

| Category | Provider | Access boundary |
|---|---|---|
| Apps | Installed-app catalog | Android package visibility / launcher activities |
| Home | Launcher content index | Only the launcher's own persisted groups and tiles |
| Settings | Supported Android settings intents and launcher preferences | Public intents only; no hidden settings APIs |
| Files | MediaStore document index and Storage Access Framework | User-accessible files only; no broad filesystem scanning |
| Photos / videos / audio | MediaStore | Scoped media access and explicit runtime permissions where required |
| Contacts | ContactsContract | Only after explicit READ_CONTACTS permission grant |
| Web | Browser search intent / selected search provider | Explicit user action; no background web requests |

Calendar, notifications, messages and other personal data are future opt-in integrations, not silently indexed sources.

## Interaction

- Search opens from the dock, Home search surface, and supported system shortcut.
- One persistent query field is shared across categories.
- Results are grouped by category, each with a count and category-specific empty state.
- A result exposes a direct action only when the platform supports it.
- Permission-denied and unavailable sources are represented as opt-in suggestions, not fake empty results.
- Empty and one-character queries do not trigger expensive provider scans.
- Debounce text changes, cancel obsolete requests, cap results per provider, and keep the UI responsive.
- Relevance ranking prioritizes exact title matches, prefix matches, then substring/metadata matches.
- Search history is opt-in and locally stored; it must be clearable.

## Architecture

SearchCoordinator fans out to ISearchProvider implementations concurrently. Providers return normalized SearchResult records and isolate their own errors and permissions. The coordinator deduplicates, ranks and groups results. UI rendering and result activation remain separate from provider querying.

## Privacy and safety

- Never index private app data or scan arbitrary storage paths.
- Do not request contacts/media permissions at startup.
- Explain why a permission is useful before requesting it.
- Never send local query text to a web provider automatically; web search occurs only when the user chooses the web action or enables an explicit web-search provider.
- Provider errors must not reveal private paths or contact details in logs.
- Avoid retaining query history unless the user enables it.

## Delivery sequence

1. Add provider contracts and concurrent coordinator.
2. Add installed-app and launcher-content providers.
3. Add public Android settings and MediaStore providers with permission-aware behavior.
4. Add optional contacts provider and explicit permission flow.
5. Add web search action and grouped native result UI.
6. Add unit and emulator coverage for ranking, provider failure isolation, cancellation, permissions and result actions.

## v0.3.1 device screenshot evidence and next checks

A device screenshot shows a query for “matin” returning 12 audio results with filenames, MIME type and dates. This confirms that the visible Search surface can present local audio matches in this observed session; it does not prove complete device-wide indexing or all result actions.

Next validation:
- Verify audio result activation opens the correct supported Android destination/player.
- Verify category headings/counts, sorting, duplicate handling, empty states and long filenames.
- Validate app, launcher tile/group, settings, photos, videos and audio providers independently.
- Verify permission-denied, permission-revoked and unavailable-provider states.
- Keep Contacts, Calendar, Notifications and other sensitive sources opt-in; do not imply arbitrary filesystem crawling.
- Ensure search results remain responsive and do not obscure the dock or system navigation.


## v0.4.0 visual-hardening follow-up

- Search result rows should show an explicit category identity alongside the group identity; title and provider metadata remain separate, compact, and line-limited for long names.
- MediaStore filename matching must treat user-entered percent, underscore, and backslash characters literally rather than as SQLite LIKE pattern operators. This prevents a query containing wildcard characters from unexpectedly broadening local media results.
- Follow-up validation must cover wildcard characters, long filenames, missing MIME metadata, revoked permissions, and category-specific activation. Thumbnails and provider-specific secondary metadata remain planned; do not mark them complete merely because the row layout is richer.


## Incremental result loading

- Every provider accepts a bounded page size and a zero-based offset. The coordinator applies the same page request independently to each provider, then merges and deterministically ranks the returned page.
- Category result destinations expose an explicit **Load more results** action. Loading another page preserves the original query and category, appends unseen result IDs, and does not rerun or reset the visible first page.
- A provider returning fewer than a full page indicates that it has reached its current end. The UI hides the load-more action after an empty page; when the previous page was exactly full, one final empty request may be needed to confirm the end.
- Pagination is incremental, not a claim of unbounded indexing: selected-folder traversal remains bounded by its existing folder, depth and document scan limits. MediaStore and personal-data providers continue to respect Android permission boundaries.
- Automated build/emulator checks validate the navigation path. Large-corpus paging and duplicate behavior still require dedicated fixture/device validation before being marked fully accepted.
