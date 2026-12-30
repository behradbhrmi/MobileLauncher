# v0.5.0 Visual Rebase — Metro Fluent Mobile

Status: Active implementation on `redesign/metro-fluent-visual-overhaul`
Evidence: four device screenshots in `docs/test-results/v0.5.0/`
Baseline: v0.5.0

## Decision

The v0.5.0 screenshots are not accepted as a faithful implementation of the approved Metro Fluent Mobile direction. This is a composition and component-system problem, not a minor spacing pass. The visual rebase must restore Windows Phone / Windows 10 Mobile Start identity, then refine it with Windows 11 Fluent materials and mobile ergonomics.

The approved design contract remains authoritative:
- `METRO_FLUENT_MOBILE_2_UI_REFINEMENT.md`
- `START_SCREEN.md`
- `FLUENT_DESIGN_SYSTEM.md`
- `CORE_WIREFRAMES.md`

## Screenshot findings

### Shared shell
- The generic Android title/action bar repeats “Metro Fluent” above every destination and wastes valuable phone viewport height.
- The four-destination dock is recognizable, but its selected state and expanded workspace need to feel like one launcher-owned navigation system.

### Home
- The current screen is still a header + search card + generic tile cards, not a deliberate Start canvas.
- The oversized “Start.” hero and subtitle repeat the destination identity and push the tile canvas down; the approved wireframe calls for a compact date/time header.
- The default Metro Fluent pack uses a hash-selected eight-color palette, producing unrelated orange, magenta and purple tiles. This contradicts the approved coherent theme palette.
- Tiles use the same horizontal icon-and-copy composition regardless of content type. Clock, battery and app shortcuts need distinct content hierarchy and size-aware layouts.
- The clock tile dominates while the remaining tiles do not form a recognizable, balanced tile mosaic.

### Universal Search
- Every result row reserves space for multiple large text buttons. App results show Open, Pin and Taskbar simultaneously, compressing the actual result content.
- Search rows should be compact and content-first. Tapping the row performs the primary action; less frequent actions belong in one contextual overflow menu.
- Media thumbnails and metadata are useful and must be retained.

### Expanded taskbar
- The expanded workspace reads as a large generic sheet with default Android rectangular buttons.
- Quick actions should use compact Fluent controls with consistent iconography, tonal surfaces and 48dp touch targets.
- Pinned apps should remain a compact launcher workspace, not a second app catalog.

## Implementation scope

1. Remove the redundant native title/action bar while preserving Android status/navigation bars and system gesture behavior.
2. Replace the oversized Home hero with the compact date header defined in the Start Screen wireframe; apply the active experience pack's screen-gutter token instead of a fixed oversized page inset.
3. Replace the arbitrary Metro Fluent tile palette with a coordinated blue/teal family; keep XP Nostalgia's distinct palette isolated to that pack.
4. Give clock, battery and app tiles content-specific layouts and restore a recognizable compact/wide/large tile mosaic. Preserve saved tile IDs, order, groups and semantic sizes.
5. Make Search rows compact and tappable. Move Pin to Home, Pin to Taskbar, tile Options and Share into a single contextual action surface. Keep category identity, app icons, thumbnails, metadata, query state and pagination.
6. Replace default rectangular taskbar quick-action buttons with compact, rounded Fluent controls; retain capability-aware Android destinations and existing pin behavior.
7. Keep the four destinations, profile/backup features, Android navigation, touch targets, accessibility labels, RTL and large-font behavior.

## Acceptance gates

- New screenshots for Home, Search (top and lower results), expanded taskbar, Apps and Customize.
- Home must visibly read as a Windows Phone-inspired tile canvas, not a stack of generic horizontal cards.
- Default Metro Fluent colors must be coherent and pack-consistent; no arbitrary magenta/orange/purple palette.
- Search result content must have more width than its contextual controls; app rows must not show three permanent large buttons.
- Expanded taskbar must use compact launcher-native quick-action controls and preserve usable Home viewport.
- Android Release build, existing tests and emulator interaction smoke must pass.
- Review 360dp/393dp/432dp layouts, light/dark, RTL, font scale 1.3, dock clearance and 48dp touch targets.
- Do not call the visual rebase complete from compilation alone. Compare fresh screenshots against the accepted design contracts.
- Physical-device acceptance remains the user's responsibility after a new GitHub Release.


## 2026-12-27 user emulator screenshot review

Reference evidence uploaded under `docs/test-results/not-released/`:
- `Screenshot 2026-12-27 094850.png` — Home with expanded taskbar workspace.
- `Screenshot 2026-12-27 095215.png` — Home with taskbar collapsed.

Observed acceptance failures:
- Expanded workspace consumes too much of the available Home viewport, particularly when there are no pinned apps.
- Collapsed Home still reads as a sparse header/search/two-tile stack with a large unused lower canvas.
- The displayed clock and battery tiles still use unrelated orange and magenta fills, contrary to the approved coherent Metro Fluent palette.
- The two screenshots show both expanded and collapsed states; the expanded state is not an acceptable default Home composition.

Follow-up implementation on this branch:
- Reduced the expanded dock allocation from 304dp to 236dp while retaining the scrollable workspace and 48dp navigation controls.
- Stabilized the post-pin Home smoke assertion by explicitly selecting Home before asserting the Home canvas.

Remaining visual work: verify that the screenshots are produced from the current visual-rebase branch rather than an older local build; redesign the sparse Home canvas and tile palette/content hierarchy against the approved Start Screen and Fluent design-system contracts. These screenshots are acceptance evidence, not design approval.


## 2026-12-27 CI emulator screenshot review

The successful emulator diagnostics artifact from workflow run 386 was downloaded and visually reviewed. It confirms:
- The default Home screen still contains only the seeded clock and battery tiles; the lower canvas is largely unused. This is a content-density issue, not a rendering failure.
- The clock currently occupies a full-width row while the battery sits alone in the next row. This creates an unbalanced composition on phone-sized screens.
- Apps grid and Customize settings are structurally more coherent, but Customize still has a long vertical settings flow and needs a dedicated visual pass.
- The expanded taskbar remains a distinct workspace, but its pinned-app and quick-action sections need further hierarchy refinement.

Follow-up adjustment:
- Change the starter clock tile from Wide to Standard so the default clock and battery form a balanced two-column pair on phone layouts.
- Reduce the clock and battery headline sizes slightly to avoid oversized numeric content dominating the canvas.

Important compatibility note:
- This changes the starter layout for fresh installs and reset-to-default states. Existing user-customized or persisted Home layouts must not be silently rewritten; their tile sizes and order remain user-owned.

Acceptance remains open. The next visual iteration should improve the useful Home canvas without inventing or auto-pinning apps the user did not choose, then capture new emulator screenshots and review the result at multiple phone widths.


## Compact dock refinement — 2026-12-27

The first emulator review confirmed that the Home canvas improved, but the compact navigation still read as four disconnected controls plus a detached expansion button. The dock has now been revised in the visual-rebase branch:

- One floating, rounded Fluent surface contains all four primary destinations.
- Home, Search, Apps and Customize use equal-width, vertically aligned icon/label controls.
- The selected destination receives a restrained tonal surface, brighter icon and stronger label weight; inactive destinations remain quieter.
- A subtle divider separates the expansion handle while keeping it inside the same dock surface.
- The dock keeps a consistent touch-sized control height and outer horizontal clearance; the Android system gesture area remains outside the dock.
- Light and dark surfaces use separate tonal values.

Acceptance still requires an exact-head Android Release build and emulator interaction/screenshot review. The visual appearance has not yet been re-checked on the emulator after this change; do not treat the implementation commit as visual sign-off.

## Search and Home composition refinement — 2026-12-27

The latest emulator diagnostics confirmed two remaining usability issues: optional Search-source setup occupied several stacked explanation/action rows before results, and a lightly populated Home had no clear next action after the user's existing tiles. The next iteration therefore:

- Consolidates optional media, document-folder, Contacts and Calendar setup into one compact **Search sources** surface. Source-specific permission or folder selection is shown only after the user opens that surface and chooses a source.
- Preserves the existing on-device/optional permission model; no source is enabled silently and no permission is requested merely by opening Search.
- Adds a contextual **Add to Home** entry point only while fewer than four tiles are present. It opens the existing app picker and does not auto-pin apps or rewrite existing tile groups, order or sizes.

Validation required: verify the source picker on permission-granted and permission-denied states, ensure typed queries/results retain their vertical space, and confirm the Home affordance disappears once the canvas has at least four tiles. Capture fresh Home and Search screenshots before visual acceptance.


## Post-merge Home canvas refinement — 2026-12-28

The first follow-up implementation reduces chrome above the tile canvas without inventing content or changing saved layouts:

- Replace the two-line generic Search action card on Home with a dedicated 52dp single-line Search entry surface. The full-screen Search destination remains unchanged.
- Remove the persistent instructional footer from normal Home mode. Long-press affordances remain available through tile interaction and accessibility descriptions; edit mode retains its explicit guidance and controls.
- Preserve the existing date header, group hierarchy, tile IDs/order/sizes, and the explicit Add to Home affordance for sparse layouts.

This is a focused composition improvement, not visual acceptance. Validate the Home screenshot at 360dp, 393dp and 432dp, both themes, and font scale 1.3. Confirm the search entry remains at least 48dp high and the last tile remains clear of the floating dock.

## Post-merge follow-up — 2026-12-28

PR #101 was squash-merged into `main` as `6d928340f5f1d62b1854643306b45a50ed2abcac1a691130a6c4f644fc94277e`. The exact merged head passed the Android Release build, Android emulator interaction smoke, and prototype validation. The Search source picker bug found by the previous smoke run was fixed before merge.

The merge does not close the visual acceptance work. The next pass must capture and review fresh screenshots from the merged `main` build for Home, Search (top and lower results), expanded taskbar, Apps, and Customize. Review at 360dp, 393dp, and 432dp widths; dark and light themes; RTL; font scale 1.3; dock clearance; and 48dp minimum touch targets. Particular focus: sparse Home composition without fabricated content, expanded taskbar height/empty state, Customize's long settings flow, and Search result readability after the source-picker changes.

Do not label the design accepted or publish a new release until this screenshot review and relevant interaction checks pass. Physical-device acceptance remains pending.


## Dock and Home group follow-up — 2026-12-30

PR #106 addresses the next physical-use issues reported from the v0.5.1 alpha: expanded dock presentation, reliable touch targets, and adding apps to already populated Home groups. The implementation is under automated validation; it is not yet visually accepted.

Acceptance after merge:
- Confirm compact dock navigation and expansion handle are reliably tappable, with at least 48dp hit targets (56dp implementation target).
- Confirm the expanded workspace remains visually subordinate to Home content and does not obstruct the last reachable controls on Home, Search, Apps or Customize.
- Add a second app to a populated Home group, verify both apps remain visible, and confirm already-pinned apps are excluded from the picker.
- Verify existing group IDs, tile IDs, ordering, sizes and contents remain unchanged unless the user explicitly edits them.
- Review fresh emulator screenshots on phone-sized layouts and both light/dark themes before calling the design accepted.

Automated Release build and prototype validation passing are necessary but do not replace the screenshot and physical-device review.
