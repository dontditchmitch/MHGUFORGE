## v5.28 RC2 (unreleased)
- Removed the unused Theorycraft Lab, Compare Builds, Loadouts, Damage Lab and Data Workshop panels and their code.
- API hardening: only 127.0.0.1/localhost hosts accepted; cross-origin and non-JSON writes rejected.
- Publish output no longer includes Data/ or release/ content.
- Matchup "Use in Set Builder" no longer builds JavaScript from monster names; monster source links must be http(s).
- Decoration fitting now uses best-fit placement (smallest slot that fits).
- Loading a saved build keeps its saved decorations even when skill goals are set.
- MHGUForge.exe runs with no console window: it starts on 127.0.0.1:5180, opens the browser itself, and exits a few seconds after the last browser tab closes (flags: --no-browser, --keep-running). A second launch just reopens the browser. Crashes are logged to %LOCALAPPDATA%\MHGUForge\error.log. The .bat launcher is no longer packaged.
- First-run data download now runs in the background with a progress banner instead of blocking startup.
- Optimizer shows its "Searching" message before running; armor search is debounced.

## v5.27
- Expanded armor database search to include armor set/monster names, skill trees, and named activation tiers such as Attack Up (S) and Attack Up (L). Tier searches resolve to the underlying skill tree and return contributing armor pieces.

## v5.26
- Armor hover cards now show Smithy forge cost and piece-specific crafting materials from MHGU LookUp where available. Missing acquisition details are labelled instead of inferred.
- Added the armor reference JSON to the existing LookUp archive import; no additional upstream repository request is introduced.

## v5.25
- Removed redundant manual controls from Hunt Workspace: talisman-search toggles, optimizer run button, matchup run button, and quick add-weapon/add-monster actions.
- Optimizer now searches talismans automatically and refreshes when skill goals, rank, priority, or custom weights change.
- Removed duplicate weapon/monster add actions from Data Workshop where the catalogs are populated by source sync.

## 5.23
- Removed duplicate Monster Matchup & Weapon Finder headings.
- Replaced the Optional build gear section with a Talisman section.
- Removed the manual decoration picker from the builder.
- Automatically fits compatible decorations to desired skill thresholds within available sockets; contribution sources remain visible in the skill summary.
- Renamed optimizer gear option to clarify that talismans are optional and decorations are fitted automatically.

## 5.22
- Removed the separate Weapon Loadout and Hunt Target dropdown row above the armor builder.
- Added a compact, searchable Weapon section at the top of the equipment list; selecting a weapon automatically applies Blademaster/Gunner armor compatibility and updates the matchup weapon class.
- Removed the duplicate Hunt Target selector. The monster selected in Monster Matchup is now the single hunt target used for matchup context and build summaries.
- Kept weapon and monster selections connected when loading saved builds or adding a recommended matchup weapon to the builder.

## 5.20
- Removed redundant Hunter Type and Armor Gender dropdowns from Hunt Workspace.
- Removed redundant hunter-type dropdown filters from the optimizer and Theorycraft Lab. Weapon class now determines Blademaster/Gunner compatibility automatically.
- Armor suggestions identify rank, hunter type, and gender; once a gender-specific piece is selected, the remaining armor slots automatically stay on the same gender variant.
- Optimizer and Theorycraft searches evaluate male and female armor combinations separately to avoid producing mixed-gender sets.
- Saved build metadata is inferred from the selected weapon and armor records; legacy saved builds remain loadable.

## 5.19
- Reduced the size of the optimizer Include talismans & decorations control while preserving a clear, clickable label.
- Made unpopulated armor slots compact; an armor slot expands only after a piece is selected to reveal its skill-point details, and collapses again when cleared.

## 5.18
- Made the optimizer’s “Include talismans & decorations” checkbox compact and centered to reclaim space without obscuring its label or hit target.
- Added a dedicated Talisman Vault with personal talisman records, search, slot and skill filters, hover details, edit/delete actions, and one-click equip into Hunt Workspace.
- Added a read-only browser for the imported charm roll tiers and talisman labels. The four values per skill row are presented in source order without guessing their meanings.
- Kept the distinction clear between imported charm roll reference data and user-entered talismans the player owns.

## 5.17
- Replaced each armor slot's separate filter box and selection dropdown with one searchable input using matching suggestions; choosing a suggestion equips the piece and updates its skill details.
- Removed the visible BUILD PRIORITY caption while retaining the priority selector with an accessible label.
- Tightened armor-row spacing and made the unified picker responsive.

## 5.16
- Centered the build priority selector and aligned optimizer controls.
- Refined the desktop workspace into a compact armor/build area with a dedicated monster matchup side rail.
- Replaced the separate monster filter and dropdown with one searchable monster field backed by suggestions.
- Kept only context-specific search controls needed to find skills, decorations, and catalog entries.

## 5.15
- Replaced the former single-repository bootstrap with a three-source local-first sync: MHGU Set Builder for armor/skills/decorations/talismans, MHGU LookUp for weapon trees and statistics, and MHGU Monster Info for monster hitzone tables.
- Added validated import of all 14 weapon classes and each weapon-tree node's highest available level; full node JSON, intermediate levels and upgrade links are retained in local details/source cache.
- Added 129 ROM-derived monster records with per-part cut, impact, shot, five elemental, KO and exhaust hitzones, including numbered parallel tables whose states are not guessed.
- Matchup ranking now selects cut/impact/shot hitzones by weapon class and evaluates each weapon's elemental hitzone independently using its first recorded monster table.
- Added expandable per-part monster hitzone tables in the local Monster Database view.
- Added imported weapon/monster counts and three-archive status to Data Sync.
- Source-synchronized armor, skills, decorations, weapons and monsters are read-only in the UI and protected by server-side save/import preservation; user-created records remain editable.
- All three source snapshots and generated source files are cached locally. Subsequent launches use the normalized local database and make no upstream requests.
- Validation requires the expected armor/skill/decorations/charm records, 14 weapon classes, at least 1,400 weapon nodes and at least 120 monster records before replacing the local canonical data.

## 5.13
- Added build priority profiles: Balanced, Maximum Damage, Survivability, and Support.
- The optimizer still filters out every set that fails to activate any requested skill.
- Added custom weighting sliders for damage, survivability, and support; results show relative factor scores.
- Documented that ranking is a local-data heuristic, not an exact damage engine; missing game data is never guessed.

# Changelog

## 5.6
- Made the source-synchronized armor catalog immutable in the UI: browse/search/filter only; removed add/edit/delete actions.
- Enforced armor immutability server-side. Normal database saves and JSON imports preserve the installed canonical armor records and source-sync metadata, regardless of incoming payload contents.
- Kept user-owned records and saved builds editable/importable.
- Updated UI copy and export filename to 5.6.


## 5.5
- Replaced free-text skill names and one global threshold with searchable skill-tree suggestions and individual threshold chips.
- Updated the set optimizer to include optional talisman selection and relevant decoration filling, show each skill goal result, and retain a bounded ranked shortlist.
- Exposed weapon and target selection in the Set Builder.
- Added a focused Monster Matchup & Weapon Finder tab.
- Added local weapon ranking by raw-hit index, elemental matchup, affinity, or decoration slots.
- Added one-click loading of a matchup weapon and target into the Set Builder.
- Kept monster and weapon records explicitly local/manual because the single upstream repository does not provide a complete verified matchup and weapon catalog.
- Kept recommendations transparent: indices are not represented as exact MHGU damage.

# Changelog

## 5.4 — MHGU Set Builder as the sole upstream package

- Replaced the MHGU-LookUp importer with one download from `ArmoredRaven17/mhgu-set-builder`.
- The importer downloads the repository ZIP once and reads the generated files already committed under `docs/data/`.
- Correctly parses the repository's JavaScript global assignments rather than assuming the files are plain JSON.
- Imports armor, skill activation ladders, all 242 decorations, talisman roll tiers/names and compound-skill expansions.
- Validates the repository's documented counts before replacing local imported data.
- Preserves user-created records and saved builds while replacing rows imported by the previous source integration; saved armor IDs are migrated by slot/name where they match the new catalog.
- Stores the original archive, extracted source files and a manifest under `Data/source-cache/mhgu-set-builder/`.
- Subsequent startups use `Data/mhgu-data.json` and make zero upstream requests.
- Keeps the visible application focused on Set Builder, Set Optimizer, Armor Database and Data Sync.

## 5.3 — Previous single-source bootstrap

- Used one MHGU-LookUp archive download for armor and skill data.
- Decorations were not available from that repository and were left as local/manual records.


## 5.7 — Equipment skill attribution and simpler skill goals

- The Set Builder now lists every skill tree and point value supplied by each selected armor piece directly beneath that piece.
- Added a skill-source breakdown grouped by skill, showing each contributing armor piece, talisman, and decoration and its exact point contribution.
- Removed editable point-threshold inputs from skill-search chips. Selecting a skill automatically targets its lowest positive activation threshold from the local game data.
- No changes to the immutable reference catalog or synchronization model.


## 5.8
- Combined Set Builder, Set Optimizer, and Monster Matchup / Weapon Finder into one cohesive workspace.
- Removed separate optimizer and matchup navigation tabs.
- Set search now displays only complete matches where every requested skill is activated at its configured threshold; partial matches are excluded.


## 5.9
- Compact layout with set search near the top of the builder.
- Monster matchup moved into a right-side panel beside the armor builder.
- Reduced overall control, armor-piece, card, and spacing sizes; responsive stacking retained for smaller screens.


## 5.10
- Removed the promotional hero headline and explanatory text for a more compact startup layout.
- Removed redundant CONFIGURE YOUR HUNTER, CONNECTED WORKFLOW, and AUTOMATED THEORYCRAFTING labels.
- Removed the manual Import JSON button and its UI handler; automatic data sync remains the intended data-loading path.
- Retained Export data.

## 5.11
- Moved set search to the top of the hunt workspace.
- Removed redundant armor set builder and optimizer section headings; kept the functional armor selectors and clear action.
- Renamed the main workspace tab to Hunt Workspace.


## 5.12
- Added hover tooltips for skill trees, including activation point thresholds, tier names, and descriptions.
- Added hover details for armor selections, database entries, and optimizer results, including the monster/armor-set source when present in the source catalog.
- Missing armor origin metadata is called out instead of inferred.

## v5.15
- Added contextual hover/focus information cards for armor, weapons, skills, decorations, talismans and monster selections.
- Expanded the monster matchup workspace, increased result-card space, and added a filterable monster selector.


## v5.25
- Equipment entries now show the automatically fitted decorations directly beneath the armor piece that receives each decoration.
- Decoration placement now respects each individual armor, talisman, and weapon socket capacity; multi-slot decorations cannot be incorrectly spread across separate equipment pieces.
- Hovering a slotted decoration shows its skill points and socket cost.


## v5.28 RC1 — release-candidate hardening

- Deferred monster hitzone table DOM creation until a table is expanded, reducing initial rendering work.
- Streamed source archive downloads to the staging directory instead of buffering each complete ZIP in a second in-memory byte array.
- Enabled response compression for JSON API payloads.
- Added writable portable-data storage with LocalAppData fallback for protected installation folders.
- Added a self-contained Windows x64 single-file publish profile and packaging script.
- Increased launcher readiness wait to 15 minutes to accommodate first-run source synchronization.

- Retargeted the application to .NET 10 LTS because .NET 8 reached end of support on November 10, 2026.

---

# Earlier release notes (moved from the README)

### v5.28 RC1 release-candidate hardening

- Monster hitzone detail tables are now generated only when an individual table is expanded. The initial monster catalog view renders compact summaries instead of building every hidden table in the DOM.
- Source repository ZIPs stream to the staging cache on disk and are read from that file. This avoids holding a second full archive byte array in memory during first-run import; the importer still retains parsed source text while normalizing the catalog.
- JSON API responses use ASP.NET Core response compression.
- Data storage uses the adjacent `Data` directory when writable and falls back to the current Windows user's LocalAppData directory when the application folder is protected.
- Added a self-contained Windows x64 single-file publish profile and `Publish-Portable-Windows.ps1` packaging script. Trimming is disabled to preserve reflection-based JSON serialization compatibility.
- Launcher health-check wait increased to 15 minutes to match the three sequential source-download timeouts.

### v5.16 layout updates
- Centered and aligned the build-priority control with the optimizer filters.
- Kept Monster Matchup & Weapon Finder in a dedicated desktop side rail, with compact single-column weapon cards.
- Combined monster filtering and selection into one searchable text field with native suggestions; removed the separate monster filter bar.
- Preserved purpose-specific skill, decoration, armor-piece, and armor-database searches.


### v5.17 layout updates
- Combined each armor slot's search and selection into one searchable field with suggestions. Selecting a result equips the piece; clearing the field removes that slot's selection.
- Removed the redundant visible Build Priority caption while keeping the priority selector accessible to assistive technology.


### v5.18 talisman workspace and compact optimizer toggle
- Reduced the optimizer's “Include talismans & decorations” control to a compact, centered checkbox chip with a small hit target that remains usable on narrow screens.
- Added a dedicated Talisman Vault tab for managing personal talisman records, filtering by name, slots and skill tree, inspecting skill contributions, and equipping a talisman directly into Hunt Workspace.
- Added a read-only view of the imported charm roll tiers and talisman labels. The four stored values are shown in source order without assigning undocumented meanings to them.
- Clarified that the imported charm roll reference is not a generated inventory of talismans owned by the player; personal talisman records remain user-entered and locally editable.
- Kept talisman records connected to build summaries, skill attribution, saved builds and optimizer gear search.


### v5.19 compact equipment slots
- Empty armor slots now render as compact search rows without an empty skill-detail panel.
- Equipping an armor piece expands only that slot to show its skill-point contributions; clearing it returns the slot to its compact state.
- Reduced the optimizer's talisman/decorations toggle footprint while keeping its label and checkbox easy to click.


### v5.22 compact weapon selection and hunt target
- The separate weapon and hunt-target dropdown row has been removed from above the builder.
- A compact searchable weapon picker appears above the armor slots. Selecting a weapon filters armor compatibility and syncs its class to Monster Matchup.
- The Monster Matchup monster field is the only hunt-target selector; saved builds restore their target there.

### v5.22 automatic hunter compatibility
- Removed the separate Hunter Type and Armor Gender controls from Hunt Workspace and removed the redundant hunter-type selectors from optimizer/theorycraft filters.
- Weapon class now determines Blademaster vs Gunner automatically; without a selected weapon, armor search starts broad and narrows to the hunter type of the first selected specific armor piece.
- Armor search suggestions identify hunter type and gender. Gender-specific armor options automatically stay consistent with the first selected gender-specific piece; universal pieces remain available to both.
- Optimizer and Theorycraft search both gender variants as separate legal build pools rather than mixing male/female armor pieces.
- Saved builds retain inferred hunter-type and gender metadata, and old saved builds continue to load by their armor and weapon IDs.


### v5.25 streamlined build gear and automatic decorations

- Removed duplicate Monster Matchup & Weapon Finder heading text.
- Replaced the redundant Optional build gear heading with a dedicated Talisman section.
- Removed the manual decoration search and quantity picker from the Set Builder.
- Decorations are now automatically selected to close gaps toward the user's desired skill activation thresholds, respecting available sockets.
- Skill contribution details identify the decorations supplying points.
- The optimizer's gear toggle now controls talisman inclusion; decoration fitting remains automatic.


### v5.26 armor acquisition details

Armor hover cards now include the Smithy forge route, zenny cost, and the piece-specific crafting materials from the MHGU LookUp armor catalog. The armor catalog is imported during the existing first-run LookUp archive sync and stored locally; no additional repository request is made. Exact quest unlock locations are not claimed when the source data does not provide them.


### v5.27 armor database search

The armor search accepts armor names, armor set/monster names, skill-tree names, and exact or partial activation-tier names from the imported skill ladder (such as Attack Up (S) and Attack Up (L)). Tier searches resolve to their underlying skill tree and list armor pieces that contribute points to that tree. This is a contribution search, not a claim that an individual piece activates the full skill.
