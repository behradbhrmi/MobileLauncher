# Metro Fluent Mobile 2.0 — UI Refinement Specification

Status: Accepted product direction; visual rebase in progress (see `V0_5_0_VISUAL_REBASE.md`)
Original baseline: v0.3.2 device screenshots in `docs/test-results/v0.3.2/`
Current regression evidence: v0.5.0 device screenshots in `docs/test-results/v0.5.0/`
Platform priority: Android, touch-first

## Product intent

Evolve the existing launcher from a functional collection of blue cards into a cohesive Metro Fluent Mobile experience: Windows Phone / Windows 10 Mobile Start identity, refined with Windows 11 Fluent surface hierarchy. This is a coordinated design-system and interaction pass, not an isolated padding/color adjustment.

Preserve:
- Four-destination floating dock: Home, Search, Apps, Customize.
- Customizable live-tile Home canvas; Home must not become an app catalog.
- Dark Mica-inspired default and complete light theme.
- Experience packs as presentation choices that do not alter content or core behavior.
- Android system navigation, touch-first ergonomics, local-first privacy.
- Optional Productivity Dashboard as a secondary destination/page, never a replacement for Start.

## Shared Fluent design system — P0

Define reusable theme tokens and apply them consistently across all four destinations:
- Surface/background layers, elevated surfaces, card/container surfaces, borders, dividers and overlays.
- Text primary/secondary/tertiary and disabled states.
- Accent and semantic colors with contrast-safe light/dark variants.
- Consistent typography scale, spacing scale, icon sizing, corner radii and elevation.
- Clear hierarchy between page title, section heading, primary content, metadata and supporting copy.
- Dock selected/unselected states, focus states, pressed states and accessible labels.
- Avoid making every component a large rounded card. Use visual grouping and surface contrast intentionally.
- Keep tile accent colors configurable but coherent with the selected theme; remove arbitrary clashing colors from default tiles.
- Validate status/navigation bars against the active theme and profile/experience-pack changes.

Acceptance:
- Home, Search, Apps and Customize share the same visual language.
- Full light and dark themes have intentional, readable contrast; no dark top bar accidentally remains in light mode.
- Large font scaling, RTL, narrow screens and touch targets remain usable.
- No information is conveyed by color alone.

## Home and Glance — P0

Current screenshot findings: large unused lower canvas area, clock tile visually dominates, default orange/magenta tile colors clash with the blue theme, and edit controls compete with content.

Required outcomes:
- Responsive tile canvas with small, medium, wide and large tile sizes where supported by the existing layout model.
- Useful compact compositions and deliberate use of available space without fabricating data.
- Respect user-configured tile sizes and positions; refinements must not silently rewrite saved layouts.
- Establish sensible default tile accent treatment consistent with theme, with optional per-tile accent customization.
- Separate normal Home from edit mode. Keep edit actions discoverable but visually secondary and reachable.
- Improve grouping, group headings, spacing and visual rhythm.
- Keep Glance content genuinely useful and provider-backed. Clock and battery are the first tiles, not a complete live-tile system.
- Plan additional live tile providers as separate capabilities with explicit permission and data-source rules.

Acceptance:
- Existing saved layouts migrate without losing tile order, size or groups.
- Layout behaves well on short/tall and narrow/wide screens and at larger font scales.
- Empty and sparse Home states feel intentional rather than unfinished.
- Edit actions remain reachable and do not obscure the tile canvas.

## Customize — P0

Current screenshot findings: tall repetitive cards, excessive introductory vertical space and the final Export profile card appears clipped/partly obscured near the dock. A floating overlay in the screenshot may belong to system UI and must not automatically be classified as a launcher defect.

Required outcomes:
- Ensure the scroll viewport accounts for floating dock, gesture/navigation inset and system bars.
- Every setting, including the final item, can be scrolled fully into view and activated.
- Reduce unnecessary card height and padding while preserving accessible touch targets.
- Organize settings into clear sections: Appearance, Experience, Home & tiles, Profiles, Backup & restore, Search/privacy and Advanced as applicable.
- Use concise descriptions and consistent iconography; avoid repeating oversized hero headings.
- Distinguish launcher UI from external/system overlays during diagnosis.

Acceptance:
- Scroll to the bottom on device and activate the last control with dock visible.
- Validate gesture and three-button navigation, display cutouts/insets, font scaling and RTL.

## Universal Search — P0/P1

Search must become a visually rich, navigable discovery experience, not only a flat list of grouped cards.

### Group headers and identity
- Give every result group a distinct, recognizable icon and/or category indicator.
- Show a human-readable group name and result count.
- Use consistent category identity across the Search landing page and each group's full-results page.
- Category examples include Apps, Home items, Photos, Videos, Audio, Documents, Contacts, Calendar, Settings and Web where those providers are enabled.
- Never imply a provider is active when its required permission/folder selection is unavailable.

### Result cards and metadata
- Use thumbnails where meaningful and available: media artwork/preview, document type/preview, app icon, contact avatar or calendar/event icon.
- Provide graceful category-specific fallbacks when thumbnails are absent; never show broken-image placeholders.
- Add useful metadata appropriate to each result type, such as file type, date, location, duration, artist/album, contact organization/phone, calendar date/time/location, app source or document folder.
- Keep primary title visually dominant; secondary metadata concise and scannable.
- Use category-specific result layouts rather than forcing every type into the same generic card.
- Preserve clear activation behavior and avoid exposing sensitive personal data beyond what the user has opted into.

### Group preview and full results
- Search landing page shows a bounded preview for each matching group, with a clear “See all” / “View all” / “Load more” affordance.
- Every group must have a dedicated full-results view or equivalent paginated destination so all matching results in every enabled group are accessible, not just the first preview items.
- Full-results view retains group icon, group title, total count, query context and relevant metadata.
- Support incremental loading/pagination where result volume warrants it; avoid loading unbounded media/document result sets on the UI thread.
- Empty, loading, partial-provider failure, permission-required, folder-not-selected and no-results states must be distinct and actionable.
- Preserve query when entering/leaving a group and when returning to the aggregate Search page.
- Search results must remain relevance-filtered; wildcard characters must not create unrelated personal-data matches.

### Privacy and provider behavior
- Contacts and Calendar remain explicit opt-in; no permission prompt at first launch.
- Documents remain limited to user-selected SAF trees and persisted URI grants.
- MediaStore scope remains permission-aware; do not claim unrestricted filesystem search.
- Per-provider errors must not crash or suppress unrelated result groups.
- Cancellation and incremental loading must avoid stale results overwriting a newer query.

Acceptance:
- Each enabled category has a visible group identity, count and full-results path.
- Test short and long result sets, missing thumbnails, revoked permissions, provider errors, no results and rapid query changes.
- Verify result activation for every supported provider on emulator and physical device.

## Apps catalog — P1

Current screenshot findings: large single-column rows make a 170-app catalog unnecessarily long. Keep touch-friendly access while offering a more efficient and visually polished browsing experience.

Required outcomes:
- Evaluate a responsive icon grid as the preferred browsing presentation, with a clean list option where it improves accessibility or user preference.
- Provide a user-selectable List / Grid presentation if it can be implemented without adding clutter.
- Grid cells must have consistent icon sizes, aligned labels and safe wrapping/ellipsizing for long app names.
- List rows should be more compact than the current oversized cards while retaining comfortable touch targets.
- Add alphabetical navigation/index or section headers for long catalogs.
- Keep app search prominent and integrate favorites/recently used only if backed by real usage/state.
- Respect large font scaling, RTL, narrow widths and devices with different aspect ratios.

Acceptance:
- Compare grid and list at 170+ apps; app discovery and launch remain quick.
- Long names, missing icons, duplicate labels, large fonts and RTL do not overlap.
- Selected presentation persists appropriately and does not change app data.

## Motion, accessibility and interaction — P1/P2

- Add restrained transitions for dock destination changes, group navigation, expanding results and edit-mode entry/exit.
- Avoid motion that delays interaction or causes accessibility issues; respect system animation settings.
- Verify TalkBack order/labels, keyboard/focus behavior where relevant, touch target size, contrast, font scaling and RTL.
- Maintain Android Back behavior and system gesture navigation.

## Implementation sequencing

1. Shared design tokens and component primitives; theme audit across all four destinations.
2. Home canvas and edit-mode refinement.
3. Customize hierarchy and scroll/inset correction.
4. Search architecture/UI: group identity, rich result cards, full-results pages and incremental loading.
5. Apps responsive grid/list and alphabetical navigation.
6. Motion/accessibility polish and screenshot regression review.

Workstreams may proceed in parallel when they do not conflict. Avoid simultaneous uncoordinated edits to shared Android activity/layout files; isolate Search, Apps, Home and design-system changes behind separate branches/PRs where practical.

## Validation and release gates

- Android Release build and relevant unit/integration tests.
- Emulator interaction smoke with screenshots for all four destinations, including light/dark.
- Search provider tests for counts, pagination, metadata, thumbnails/fallbacks, errors, permission states and result activation.
- Apps catalog checks with large catalogs, long labels, grid/list, RTL and font scaling.
- Physical-device acceptance for system insets, dock clearance, gestures, TalkBack, permission flows and real-world launcher behavior.
- Update `docs/test-results/<version>/` screenshots and validation matrix for each release candidate.
- Do not mark visual or interaction work complete based on a compile or screenshot alone.
