# MHGU Forge 5.28 RC1 — local-first armor, weapon and monster theorycrafting

**v5.28 RC1:** Release-candidate hardening: monster hitzone tables render only when expanded, JSON API responses use compression, source archives download directly to disk instead of being duplicated in memory, and local data falls back to the current Windows user's LocalAppData when the application folder is not writable. A portable Windows x64 publish script and profile are included.

**v5.27:** Armor database search now matches armor and set/monster names, skill trees, and named activation tiers (for example, Attack Up (S) or Attack Up (L)). Searching an activation tier returns armor pieces that contribute to its underlying skill tree; a single piece is not implied to activate the complete skill by itself.

**v5.26:** Hovering over armor now shows its Smithy acquisition details, including the forge cost and required materials when present in the MHGU LookUp source data. Missing recipe details are clearly identified rather than guessed.

MHGU Forge is a Windows-local C# / ASP.NET Core 10 application for Monster Hunter Generations Ultimate armor planning, skill searching, weapon matchups and build comparison.

## Data sources and ownership

Forge synchronizes three repository snapshots during one first-run setup process. Each dataset has one authoritative source:

| Dataset | Source | Imported content |
|---|---|---|
| Armor, skills, decorations, talismans | [ArmoredRaven17/mhgu-set-builder](https://github.com/ArmoredRaven17/mhgu-set-builder) | Five armor slots, defense/resistances, armor skill points, 205 skill trees, 326 activation rows, 242 decorations, four charm roll tiers, talisman names and 65 compound-skill mappings |
| Weapons | [ArmoredRaven17/MHGU-LookUp](https://github.com/ArmoredRaven17/MHGU-LookUp) | All 14 weapon classes, upgrade-tree nodes, rarity, highest available level per node, attack, affinity, element, sharpness, slots, defense and class-specific properties. The complete per-node source JSON, including intermediate levels and upgrade links, is retained in the local normalized record and source cache. |
| Monsters | [ArmoredRaven17/MHGU-Monster-Info](https://github.com/ArmoredRaven17/MHGU-Monster-Info) | 129 monster records and their ROM-derived per-part hitzone tables: cut, impact, shot, fire, water, ice, thunder, dragon, KO and exhaust values. |

**Why three repositories?** MHGU LookUp currently documents its monster section as coming soon. Monster Info is the companion dataset for monster hitzones. Forge does not fabricate monster weaknesses or status vulnerabilities that the chosen hitzone source does not contain. Monster Info's additional hitzone tables are retained as numbered tables because their rage/broken-state labels are not verified. Status vulnerabilities, drops, stagger thresholds and quest data are not included in this import.

The repositories' code licenses do not change the ownership of Monster Hunter game names, text, and game data. MHGU Forge is an unofficial fan project and is not affiliated with or endorsed by Capcom.

## Building a Windows release package

The source ZIP is for development. On a Windows machine with the .NET 10 SDK, run `Publish-Portable-Windows.ps1` from the project root. It restores and publishes a self-contained Windows x64 package, copies the launcher and README, and creates `release\MHGU-Forge-5.28-rc1-win-x64.zip`. The publish profile uses a single-file app host, includes native runtime libraries, and deliberately disables trimming because the app uses JSON reflection. End users do not need to install .NET. The launcher waits up to 15 minutes for the health endpoint because first-run source sync can take several minutes. Keep the server console window open while using Forge.

Before publishing a release, test on a clean Windows 10/11 x64 account or VM: launch, complete first-run data sync, restart with networking disabled to verify local-first startup, create and reload a build, verify decoration placement, export data, and confirm that the app binds only to `127.0.0.1:5180`. Scan the release archive and verify that it does not contain a developer's `Data/mhgu-data.json` or private build data. For upgrades, preserve the user's existing `Data` directory and replace only application files. Keep a backup before upgrading.

The current project ZIP is not itself the final installer. A signed installer/MSIX, automatic updates, code signing, and Windows SmartScreen reputation can be handled after the portable ZIP has passed clean-machine testing.

## First launch and synchronization

If a complete three-source catalog is not present, Forge downloads three GitHub codeload ZIP snapshots during the same automatic first-run sync:

1. MHGU Set Builder.
2. MHGU LookUp.
3. MHGU Monster Info.

Forge reads only the generated data files it needs; it does not extract arbitrary archive paths. It validates the expected armor, skill, decoration, charm, weapon-class, weapon-count and monster-count invariants before saving the normalized catalog. If any download, parse or validation step fails, the current local database remains intact and the next launch retries.

After a successful import, all building, searching and matchup calculations use local data. Subsequent launches make **zero upstream requests** unless the local catalog is removed or a future explicit update workflow is added.

## Local storage

```text
MHGUForge/
  Data/
    mhgu-data.json
    source-cache/
      mhgu-data-sources/
        archives/
          mhgu-set-builder.zip
          mhgu-lookup.zip
          mhgu-monster-info.zip
        data/
          set-builder/...
          lookup/weapons.json
          lookup/weapons/wNN.json
          monster-info/hitzones.js
        manifest.json
```

`Data/mhgu-data.json` is the normalized database used by the app. The source cache keeps all three downloaded archives and the generated source files used for the import. When the application folder is writable, data remains in its adjacent `Data` folder for portable upgrades. If the app is installed in a protected location such as Program Files, Forge uses `%LOCALAPPDATA%\MHGUForge\Data`; an existing adjacent database is copied there on first fallback if needed. Saved builds, user-created talismans, and custom user-entered records are preserved during a source sync.

Imported armor, skills, decorations, weapons and monsters are source-controlled reference data. The UI marks them as read-only, and the server preserves those records during ordinary saves and JSON imports. A validated source sync is the only operation that can replace the canonical imported catalogs.

## Matchup calculation boundaries

The matchup finder chooses the appropriate raw hitzone category for the weapon class:

- Hammer and Hunting Horn use impact.
- Bow, Light Bowgun and Heavy Bowgun use shot.
- Other weapon classes use cut.

For the first hitzone table, Forge reports the highest listed hitzone for the selected damage type and the highest listed hitzone for each weapon element. The raw and elemental best parts can be different. The resulting raw and element values are comparison indices, **not exact per-hit or quest damage**. The current index does not simulate sharpness multipliers, motion values, attack-specific elemental modifiers, buffs, quest defense, rounding, status buildup or multi-hit behavior. It deliberately labels the best-listed-part comparison rather than pretending to know the player's actual target part.

The weapon importer places the highest available upgrade level of each weapon-tree node into the searchable dropdown to keep the UI manageable. The complete source node JSON, including intermediate levels and its upgrade links, is retained in the normalized `details` field and original cache. The currently surfaced stats are the node's highest available level.

## Existing feature behavior

- **Hunt Workspace:** combines exact skill-set search, armor selection, build summary and monster/weapon matchup tools.
- **Exact skill search:** every requested skill must meet its activation threshold; incomplete matches are excluded.
- **Build priorities:** maximum damage, balanced, survivability, support and custom weights. Scores are transparent relative heuristics, not a proof of globally optimal MHGU damage.
- **Skill contribution breakdown:** the Build Summary lists armor, talisman and decoration point contributions directly beneath each skill total.
- **Hover details:** skill tooltips show activation levels and descriptions; armor tooltips show the armor set / monster source where available.
- **Armor Database:** read-only catalog browsing and filtering.
- **Data Sync:** reports imported counts, source repositories, last sync time and any failure.

## Run

1. Install the .NET 10 SDK.
2. Extract the ZIP.
3. Run `Run-MHGU-Forge.bat`.
4. Keep the server window open while using the app.
5. The first launch requires an internet connection and may take a few minutes to download and validate all three source archives.

Default address: `http://127.0.0.1:5180`.

## Verification notes

JavaScript syntax, HTML IDs and ZIP integrity are checked for each packaged release. C# compilation and a live first-run download must be tested on a Windows machine with the .NET 10 SDK and network access. If a source repository changes its generated file layout, the importer should fail validation rather than silently accepting partial records.


## v5.28 RC1 release-candidate hardening

- Monster hitzone detail tables are now generated only when an individual table is expanded. The initial monster catalog view renders compact summaries instead of building every hidden table in the DOM.
- Source repository ZIPs stream to the staging cache on disk and are read from that file. This avoids holding a second full archive byte array in memory during first-run import; the importer still retains parsed source text while normalizing the catalog.
- JSON API responses use ASP.NET Core response compression.
- Data storage uses the adjacent `Data` directory when writable and falls back to the current Windows user's LocalAppData directory when the application folder is protected.
- Added a self-contained Windows x64 single-file publish profile and `Publish-Portable-Windows.ps1` packaging script. Trimming is disabled to preserve reflection-based JSON serialization compatibility.
- Launcher health-check wait increased to 15 minutes to match the three sequential source-download timeouts.

## v5.16 layout updates
- Centered and aligned the build-priority control with the optimizer filters.
- Kept Monster Matchup & Weapon Finder in a dedicated desktop side rail, with compact single-column weapon cards.
- Combined monster filtering and selection into one searchable text field with native suggestions; removed the separate monster filter bar.
- Preserved purpose-specific skill, decoration, armor-piece, and armor-database searches.


## v5.17 layout updates
- Combined each armor slot's search and selection into one searchable field with suggestions. Selecting a result equips the piece; clearing the field removes that slot's selection.
- Removed the redundant visible Build Priority caption while keeping the priority selector accessible to assistive technology.


## v5.18 talisman workspace and compact optimizer toggle
- Reduced the optimizer's “Include talismans & decorations” control to a compact, centered checkbox chip with a small hit target that remains usable on narrow screens.
- Added a dedicated Talisman Vault tab for managing personal talisman records, filtering by name, slots and skill tree, inspecting skill contributions, and equipping a talisman directly into Hunt Workspace.
- Added a read-only view of the imported charm roll tiers and talisman labels. The four stored values are shown in source order without assigning undocumented meanings to them.
- Clarified that the imported charm roll reference is not a generated inventory of talismans owned by the player; personal talisman records remain user-entered and locally editable.
- Kept talisman records connected to build summaries, skill attribution, saved builds and optimizer gear search.


## v5.19 compact equipment slots
- Empty armor slots now render as compact search rows without an empty skill-detail panel.
- Equipping an armor piece expands only that slot to show its skill-point contributions; clearing it returns the slot to its compact state.
- Reduced the optimizer's talisman/decorations toggle footprint while keeping its label and checkbox easy to click.


## v5.22 compact weapon selection and hunt target
- The separate weapon and hunt-target dropdown row has been removed from above the builder.
- A compact searchable weapon picker appears above the armor slots. Selecting a weapon filters armor compatibility and syncs its class to Monster Matchup.
- The Monster Matchup monster field is the only hunt-target selector; saved builds restore their target there.

## v5.22 automatic hunter compatibility
- Removed the separate Hunter Type and Armor Gender controls from Hunt Workspace and removed the redundant hunter-type selectors from optimizer/theorycraft filters.
- Weapon class now determines Blademaster vs Gunner automatically; without a selected weapon, armor search starts broad and narrows to the hunter type of the first selected specific armor piece.
- Armor search suggestions identify hunter type and gender. Gender-specific armor options automatically stay consistent with the first selected gender-specific piece; universal pieces remain available to both.
- Optimizer and Theorycraft search both gender variants as separate legal build pools rather than mixing male/female armor pieces.
- Saved builds retain inferred hunter-type and gender metadata, and old saved builds continue to load by their armor and weapon IDs.


## v5.25 streamlined build gear and automatic decorations

- Removed duplicate Monster Matchup & Weapon Finder heading text.
- Replaced the redundant Optional build gear heading with a dedicated Talisman section.
- Removed the manual decoration search and quantity picker from the Set Builder.
- Decorations are now automatically selected to close gaps toward the user's desired skill activation thresholds, respecting available sockets.
- Skill contribution details identify the decorations supplying points.
- The optimizer's gear toggle now controls talisman inclusion; decoration fitting remains automatic.


## v5.26 armor acquisition details

Armor hover cards now include the Smithy forge route, zenny cost, and the piece-specific crafting materials from the MHGU LookUp armor catalog. The armor catalog is imported during the existing first-run LookUp archive sync and stored locally; no additional repository request is made. Exact quest unlock locations are not claimed when the source data does not provide them.


## v5.27 armor database search

The armor search accepts armor names, armor set/monster names, skill-tree names, and exact or partial activation-tier names from the imported skill ladder (such as Attack Up (S) and Attack Up (L)). Tier searches resolve to their underlying skill tree and list armor pieces that contribute points to that tree. This is a contribution search, not a claim that an individual piece activates the full skill.
