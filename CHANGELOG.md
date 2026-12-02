## 6.2 RC25 — Browser icon refinement
- Replaced the shield/lettermark browser favicon with a compact Monster Hunter-style greatsword icon.
- Kept the existing browser title, application metadata, and dark browser theme color.

## 6.2 RC25 — Saved Sets, Wishlist, and Talisman Vault

- Added a dedicated Saved Sets tab with load and delete actions.
- Saved builds now carry a per-build wishlist generated from selected armor, weapon, talisman, and decorations.
- Wishlist checkboxes persist obtained status and show outstanding items plus completion percentage.
- Preserved the RC23 theme options and armor layout improvements.
- Talisman Vault retains owned-talisman CRUD, equip-to-builder integration, slot/skill filters, and read-only imported charm-roll reference tables.

## 6.2 RC23 — Armor Database sub-tabs

- Added Armor Inventory and Armor Sets sub-tabs, matching the Weapon Database navigation pattern.
- Added source-defined armor-set grouping using the imported set name, rank, rarity, hunter type, and gender; records without an explicit set name remain in Armor Inventory rather than being guessed into a set.
- Added set-level combined defense, resistances, decoration slots, and summed skill points, with level-aware defense totals.
- Added five-slot piece breakdowns and an Equip set action for complete five-piece sets. Partial source sets remain viewable but cannot be equipped as complete sets.
- Reused armor search, rank, rarity, and upgrade-level filters across both views; the individual armor-slot filter is limited to Armor Inventory.
- Kept the shared warm-iron / dark-leather / antique-brass visual language and responsive layout.

## 6.2 RC22 — Monster Matchup moved into Weapon Database

- Moved Monster Matchup & Weapon Finder out of Hunt Workspace into its own Weapon Database sub-tab beside Inventory and Upgrade Tree.
- Kept the existing monster selection, weapon class/rank/sort controls, matchup recommendations, hitzone details, and monster catalog intact.
- Hid weapon inventory filters while the Monster Matchup sub-tab is active; retained them for Inventory and Upgrade Tree.
- Preserved the existing build integration: choosing a recommended weapon still adds it to Hunt Workspace, and the selected monster remains available to build summaries and saved loadouts.
- Hunt Workspace now uses its full width without the former matchup side rail.

## 6.2 RC21 — application-wide visual cohesion
- Standardized surfaces, inventory wells, borders, controls, buttons, typography, metadata, hover states, and responsive spacing across Hunt Workspace, Talisman Vault, Armor, Weapons, Skills, Monster Matchup, and Data Sync.
- Reconciled older green/grey component styling with the warm iron, dark leather, and antique brass theme while retaining semantic positive/negative skill colors.
- Removed the accidentally nested prior-work directory from the source package.

## 6.2 RC20 — simplify weapon actions
- Replaced the redundant **Inspect** action on weapon inventory cards with **View tree**; the existing weapon tooltip and card details remain the inspection surface.
- Removed the duplicate View tree action from inventory cards so each weapon has one clear tree-navigation action.
- Removed the separate weapon inspection panel and its unused rendering/handlers.
- Removed Inspect from upgrade-tree nodes; tree nodes retain Focus tree and Use in build.

# Changelog

## 6.2 RC20
- Changed the Upgrade Tree tab to show only the selected weapon's lineage: its base weapon, the selected weapon, and all upgrades branching from that selection. Unrelated weapon trees are no longer shown.
- Added a **View tree** action to inventory cards and a **Focus tree** action to tree nodes, so players can choose or change the selected weapon directly.
- Preserved clickable previous-weapon navigation, inspection, build selection, and acquisition/material details within the focused tree.
- Highlighted the selected weapon in the tree.

## 6.2 RC20 — weapon database sub-tabs
- Moved Upgrade tree into its own Weapon Database sub-tab, reusing the existing Upgrade tree button.
- Inventory and tree now render in mutually exclusive tab panels instead of stacking vertically in the page flow.
- Added accessible tab semantics, arrow-key navigation, and explicit hidden-panel styling.

## 6.2 RC17 — interactive weapon lineage
- Added previous-weapon and next-upgrade links to weapon hover panels, with direct navigation into the relevant weapon-tree node.
- Made the contextual hover panel interactive and keyboard accessible instead of pointer-transparent; it remains open while the cursor moves into its controls.
- Added lineage access to inventory cards, tree nodes, Hunt Workspace weapon picker, and matchup weapon results.
- Preserved full weapon-tree hierarchy, per-level filtering, inspection, and build selection actions.

## 6.2 RC17 — progression-aware equipment catalogs

- Weapon inventory now expands every source-recorded weapon level, retaining level-specific raw, affinity, element, slots, and defense values.
- Added weapon filters for rank, rarity, and level, plus level/rarity sorting.
- Upgrade-tree view keeps its full parent/child structure while highlighting nodes that match the selected rank, rarity, level, or search.
- Armor database adds rarity and armor-upgrade-level filters and displays defense at the selected level.
- Existing local armor catalogs read their saved source snapshot for level-by-level defense values; no new upstream request is required.
- Kept exact weapon-level IDs usable by Hunt Workspace and saved builds.

## 6.2 RC15 — restore weapon tree hierarchy
- Rebuild parent/child edges from both `from` and `into` weapon source relationships so missing or incomplete forward links no longer flatten or hide upgrade branches.
- Keep the immediate previous-weapon link and make it scroll to and briefly highlight the parent node.
- Retain the clean root presentation without a BASE WEAPON label.

## 6.2 RC14 — remove redundant base-weapon label
- Weapon tree nodes with no recorded predecessor now show no lineage label; their position as a root node communicates that they start the tree.
- Retained clickable immediate-predecessor links for weapons that have a recorded parent.

## 6.2 RC13 — concise weapon lineage and inventory-style hover cards
- Removed the full forge and upgrade material breakdown from weapon hover descriptions; recipe and material details remain in the expandable Acquisition & Materials panel.
- Weapon tree nodes now show only their immediate previous weapon, with a link that jumps back to that weapon's node. Weapons without a recorded parent are marked BASE WEAPON.
- Restyled all contextual hover information with a framed, layered metal-and-leather inventory treatment, a highlighted item title, improved contrast, and viewport-aware positioning.
- Preserved source-backed forge recipes, upgrade material costs, weapon descriptions, and the existing tree structure.
- Validation: JavaScript syntax, HTML structure/IDs, CSS brace balance, and ZIP integrity checked. .NET compilation and live browser interaction remain outstanding.

## 6.2 RC11 — streamlined interface copy
- Removed optimizer introduction and ranking disclaimer blocks from Hunt Workspace.
- Removed the Hunter Inventory / Equipment Grid heading above the vertical equipment stack.
- Removed redundant skill activation, decoration-fitting, and Monster Matchup explanations from the main workspace.
- Kept concise empty states and all functional controls, labels, status results, and data details.

## 6.2 RC10 — skill role filters and streamlined skill cards
- Added independent Attack and Support skill filters alongside positive/negative activation filters.
- Added visible role badges to skill activation cards; classifications use imported skill names and effect text and leave unclassified entries as Other.
- Removed skill-search placeholder copy and redundant explanatory/footer text.
- Renamed the skill action to “Add to build”.

## 6.2 RC10 — activation-level skill search and progressive optimizer fallback
- Split the Skill Database into individual activation-level inventory cards, so tiers such as Gathering +1 and Gathering +2 can each be searched directly.
- Skill Database search now matches the exact activation name, skill tree, point threshold, and recorded tier description; positive and negative activations remain independently discoverable.
- Build-around actions target the selected positive activation level rather than defaulting to the first tier.
- Hunt Workspace skill search now suggests activation levels (not only skill-tree names), and selecting a different level replaces the previous target for that same tree.
- Optimizer first searches for the exact requested activation levels. If no complete build exists, it progressively lowers requested skills to the next lower positive activation tier before reporting no match.
- Results clearly identify lowered activation levels while leaving the user's original requested targets unchanged.
- Existing armor, decoration, talisman, weapon, and saved-build data structures remain unchanged.

## 6.2 RC8 — dedicated skill database
- Added a dedicated Skill Database tab alongside Armor and Weapon Database.
- Added local search across skill-tree names, activation names, point thresholds, and recorded effects.
- Added filters for positive activation levels, negative activation levels, and trees with a recorded effect, plus alphabetical and activation-count sorting.
- Skill reference cards display source-provided effect descriptions and the complete recorded activation ladder, including point thresholds and tier descriptions.
- Added a “Build around skill” action that adds the selected skill to Hunt Workspace desired skills and opens the builder.
- Skill records remain source-controlled and read-only; no undocumented effects or activation levels are fabricated.

## 6.2 RC7 — game-like vertical equipment inventory
- Replaced the wide five-column armor selection grid with a single vertical equipment stack: weapon first, followed by Head, Chest, Arms, Waist, and Legs.
- Styled each slot as a framed inventory item on a recessed square grid, with compact slot labels, focused search fields, and skill/decorations attached to their corresponding armor cells.
- Removed repeated armor-loadout headings, optional/filter helper copy, and per-slot match-count clutter so the inventory itself is the focus.
- Preserved the existing equipment selection handlers, weapon compatibility filtering, skill calculations, decoration fitting, talisman handling, build saving, and Monster Matchup.
- Validation: JavaScript syntax, CSS brace balance, HTML ID uniqueness, and ZIP integrity. C# compilation and live visual/browser testing remain unverified without the .NET SDK and a browser runtime.

## 6.2 RC6 — Tarkov-inspired Hunt Workspace layout
- Reorganized the Hunt Workspace into a clean five-slot armor grid with separate weapon selection, responsive slot cards, and a more legible equipment summary.
- Expanded the workspace canvas so the five equipment slots have usable width; kept Monster Matchup below the loadout on narrow and wide screens for consistent alignment.
- Preserved the existing armor search, weapon selection, skill calculations, decoration fitting, talisman handling, saved builds, and matchup logic.

## 6.2 RC5 — complete monster matchup portraits
- Hardened the monster artwork endpoint with known display-name aliases and alternate filename normalization before falling back to the shared question-mark portrait.
- The matchup search detail and monster catalog now retain a framed portrait tile when a named portrait cannot be resolved instead of hiding the image.
- Added accessible portrait alt text and consistent framed portrait styling across the matchup and catalog views.
- Kept artwork lazy-loaded and cached outside the portable application directory.

## 6.2 RC4 — rarity-aware armor art and weapon image framing

- Added the source armor rarity value to each imported armor record and passed it to the on-demand artwork endpoint. Rarity-specific armor icons are requested first, with the existing slot icon as a fallback.
- Existing local catalogs without armor rarity trigger a one-time catalog refresh so rarity-specific armor artwork can be populated; personal armor entries are retained by the sync merge.
- Reworked weapon inventory artwork frames so images scale proportionally inside a fixed square border without clipping or overflowing. Applied consistent contain-fit sizing to weapon tree and inspection images.
- Kept artwork lazy-loaded and cached outside the portable application folder.

## 6.2 RC4 — weapon artwork and armor search polish

- Corrected weapon artwork resolution to use the Collection Tracker's documented rarity-specific equipment icon files (`assets/icons/icon_{class}_r{rarity}.png`, with rarity 11 mapped to `_rX`).
- Added a fallback to the verified weapon-class glyph when a rarity-specific icon is unavailable; the same resolution is used in inventory cards, weapon tree nodes, and inspection.
- Kept all artwork lazy-loaded and cached outside the application folder; rarity-specific cache entries are separate so icons cannot collide across rarity tiers.
- Removed the decorative diamond overlay from Armor Database equipment cards so the search results remain clean and readable.

## 6.2 RC2 — Monster Hunter visual pass and optional artwork cache

- Added on-demand monster portraits, weapon-class glyphs, and armor-slot insignias sourced from the existing MHGU Collection Tracker asset host.
- Added a local artwork cache under `%LOCALAPPDATA%\\MHGUForge\\Cache\\Images`, separate from the portable application folder.
- Artwork loads lazily as cards appear; the initial three-repository data sync does not download images.
- Cache is capped at 100 MB and refreshes entries after 30 days; previously cached images can be used offline.
- Added graceful fallbacks when an upstream image is missing or unavailable.
- Updated the interface with a warmer Guild Hall / Smithy visual language: dark iron, leather, brass, ember accents, framed panels, and stronger game-style visual hierarchy.
- Updated monster matchup and monster catalog cards to show portraits; weapon inventory, inspection, and upgrade-tree views now show class glyphs.
- Added artwork provenance and license notices in `ASSET-NOTICES.md`.

## v6.2 RC1 — development test runner correction
- Isolated the 6.2 RC1 development instance from older 5.8 RC processes with a version-specific mutex.
- Moved the development runner to 127.0.0.1:5181 so it cannot attach to an older server on port 5180.
- Disabled the application's automatic browser launch for runner-started sessions; the batch file opens exactly one tab only after the 6.2 RC1 health check succeeds.
- Removed the risk of the launcher and application each opening a browser window.

## v6.2 RC1 — weapon upgrade tree navigation

- Added an Inventory / Upgrade tree view switch to the Weapon Database.
- Added per-class tree browsing, using the source catalog's recorded `from.row` and `into[].row` links rather than inferred name or stat similarity.
- Added branch visualization for weapon upgrade paths, including branching upgrades and source nodes whose parent is not present in the imported catalog.
- Added inspect and Use in Build actions to each tree node.
- Kept the existing inventory search, filters, sorting, paging, inspection panel, and build integration.
- Tree nodes show the highest imported level for each source weapon row; the importer remains unchanged and its source archive retains the full level-by-level records.
- Updated application, launcher, export, health endpoint, and portable package version labels to 6.2 RC1.

## v5.28 RC2 (unreleased)
- Added a dedicated Weapon Database tab beside Armor Database with searchable, filterable inventory tiles for the complete locally imported weapon catalog across all weapon classes.
- Added weapon inspection details and one-click transfer of a selected weapon into Hunt Workspace; large result sets render in batches for responsiveness.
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

## 1.0 — Armor inventory presentation polish

- Refined the Armor Database tiles to read as individual equipment items in a dark RPG/tactical inventory, using CSS-only metallic framing, layered item wells, and a geometric equipment medallion.
- Standardized square tile proportions and responsive inventory-cell sizing; retained the existing armor data, search, filters, tooltips, and skill-point rendering.
- Added restrained hover emphasis and keyboard-focus visibility. No generated images, external artwork, or new runtime dependencies were added.

## 1.0 UI — Shared Inventory Styling
- Extended the Armor Database's dark, recessed inventory visual language across Hunt Workspace, Talisman Vault, and Data Sync.
- Standardized framed module surfaces, border treatments, inset backgrounds, and aligned result collections.
- Applied consistent hover lift, gold edge emphasis, pressed feedback, and keyboard focus indicators to controls and interactive result tiles.
- Styled talisman cards and sync statistics as distinct inventory/reference cells while preserving existing content and application behavior.
- Added responsive adjustments and reduced-motion handling.


## 6.2 RC25 — Charm-table talisman optimizer integration
- Added an optimizer filter to include or exclude theoretical talisman candidates derived from the imported charm roll tables.
- Skill-build search now evaluates matching charm-table values alongside user-owned talismans.
- Optimizer results identify the source tier and source value position; the UI does not invent socket counts or reinterpret the four source values.
- Added a direct action to create a talisman-hunt entry in Saved Sets & Wishlist, with the charm-table candidate preserved as a target until obtained.
- Existing owned talismans remain distinct from read-only charm-table reference candidates.

## 6.2 RC25 — Browser identity polish
- Added a custom MHGU Forge shield favicon for the browser tab.
- Set a concise browser title, application name, description, and browser theme color.
