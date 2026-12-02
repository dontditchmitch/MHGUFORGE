## 6.2 RC25 — Saved Sets, Wishlist, and Talisman Vault

- Added a dedicated Saved Sets tab with load and delete actions.
- Saved builds now carry a per-build wishlist generated from selected armor, weapon, talisman, and decorations.
- Wishlist checkboxes persist obtained status and show outstanding items plus completion percentage.
- Preserved the RC23 theme options and armor layout improvements.
- Talisman Vault retains owned-talisman CRUD, equip-to-builder integration, slot/skill filters, and read-only imported charm-roll reference tables.

## 6.2 RC23 — Armor Database sub-tabs

- Armor Inventory and Armor Sets are now separate sub-tabs.
- Armor-set groupings use explicit imported set names and preserve rank, rarity, hunter type, and gender variants.
- Set cards aggregate defense at the selected upgrade level, resistances, decoration slots, and skill points.
- Complete five-piece sets can be equipped directly in Hunt Workspace; incomplete source sets remain view-only.
- Shared search, rank, rarity, and level filters work in both views. The slot filter applies only to Armor Inventory.
- Validation completed: JavaScript syntax, HTML structure/IDs, CSS parse/brace checks, and ZIP integrity. .NET build and live browser interaction remain outstanding in this environment.

## 6.2 RC22 — weapon-tab Monster Matchup integration
- Reviewed the complete UI stylesheet and markup across all six primary tabs.
- Added a shared warm-iron / dark-leather / antique-brass design system for cards, grids, controls, buttons, headings, metadata, hover states, and responsive behavior.
- Kept the existing layouts and interactions intact; this is a presentation-only pass.
- Static HTML/CSS structural checks are available; Chromium screenshot capture did not complete in this environment. API-backed dynamic content and .NET runtime remain unverified.

## 6.2 RC20 — weapon database sub-tabs
- Moved the upgrade tree into the Weapon Database view switch as a dedicated tab panel, mutually exclusive with the inventory grid.
- Reused the existing Upgrade tree control and added accessible tab semantics and keyboard navigation.
- Explicit hidden-state styling prevents the inactive view from remaining visible below the active view.

## 6.2 RC17 — interactive weapon lineage

- Weapon hover panels expose parent and child upgrade relationships as interactive navigation controls.
- The hover panel can be entered with the pointer and clicked without disappearing.
- Inventory, tree, builder picker, and matchup result weapon names use the same lineage-aware details.
- Validation in this environment: JavaScript syntax, HTML structure, CSS checks, fixture-based lineage resolution, and ZIP integrity. .NET compilation and live browser behavior require a Windows/.NET runtime.


- Expands each weapon's source-recorded `levels[]` into individually searchable level entries with the correct level name, raw, affinity, element values, slots, and defense.
- Adds independent weapon filters for rank, rarity, and level, plus sorting by level and rarity. The Upgrade Tree remains structurally intact and highlights nodes with matching level variants.
- Adds armor rarity and armor-upgrade-level filters. Armor cards show defense at the selected level; existing installations read level values from their already-cached `armor.js` source snapshot without another upstream request.
- Keeps level-specific weapon IDs compatible with Hunt Workspace, matchup recommendations, and saved builds.
- Validation: JavaScript syntax, sample level expansion and tree grouping, HTML duplicate IDs, CSS brace balance, and ZIP integrity checked. .NET compilation and live browser testing remain outstanding.

## 6.2 RC15 — restored weapon tree lineage
- Reconstructs parent/child branches from source `from` and `into` relationships and keeps clickable immediate-predecessor links.
- Removes the redundant BASE WEAPON marker without removing the tree hierarchy.

## 6.2 RC13 — concise weapon lineage and inventory hover cards
- Exposes source `create` forge recipes and `levels[].cost` upgrade requirements in weapon tree nodes and inspection.
- Resolves `from.row` to the named parent weapon and shows the source upgrade level; includes source weapon-form description where available.
- Recipe panels remain collapsed by default; absent recipe data is not fabricated.
- Validation: JavaScript syntax, sample weapon source parsing, HTML duplicate IDs, CSS brace balance, and ZIP integrity checked. .NET compilation and live browser testing remain outstanding.

## 6.2 RC11 — streamlined Hunt Workspace copy
- Removed redundant instructional and methodology paragraphs from the Hunt Workspace.
- Removed the Hunter Inventory / Equipment Grid banner above the vertical equipment stack.
- Preserved controls, functional labels, optimizer behavior, and data-driven results.

## 6.2 RC11 — skill database filters and streamlined controls
- Added independent activation-state and role filters, including dedicated Attack and Support views.
- Skill cards display a role badge; classification is heuristic based on imported skill names, activation labels, and recorded effect text. Unmatched records remain under Other and are not included in Attack/Support-only views.
- Removed the Skill Database search placeholder and redundant explanatory copy.
- Replaced the prior build-target wording with “Add to build”.
- Validation: JavaScript syntax, HTML structure/IDs, CSS brace balance, and ZIP integrity checked. Runtime classification coverage and live browser layout still require application testing against a synced local dataset.

# MHGU Forge 6.2 RC20 — release audit

## Scope of review

Reviewed the MHGU Forge 6.2 RC20 source candidate: ASP.NET Core startup and API, JSON persistence, upstream data synchronization/import, browser initialization/rendering, optimizer/theorycraft loops, launcher, documentation, and package contents.

## Framework support decision

The project now targets .NET 10 LTS rather than .NET 8. Microsoft ended .NET 8 support on November 10, 2026; .NET 10 LTS is supported through November 14, 2028. This is an important release-readiness/security maintenance upgrade, not just a performance tweak. The target framework and source launcher/publish scripts were updated accordingly. The .NET 10 build still must be run and tested on Windows because this environment has no .NET SDK.

## Changes made for RC1

1. **First-run memory use:** source ZIPs are streamed to the staging cache on disk and read from the seekable file stream. This removes the extra full-archive `byte[]` allocation previously created by `GetByteArrayAsync`. Parsed source text is still held in memory during normalization, so first-run sync is not fully streaming end-to-end.
2. **Initial UI render time:** monster hitzone table contents are now generated only when each `<details>` table is expanded. The monster summary list stays available immediately without building every hidden part table.
3. **Local API payload transfer:** response compression is enabled for JSON endpoints.
4. **Install portability:** data remains adjacent to the executable when that folder is writable. Protected install folders fall back to `%LOCALAPPDATA%\MHGUForge\Data`; an existing adjacent JSON database is copied to the fallback when it is first needed.
5. **Portable Windows packaging:** added a self-contained win-x64 single-file publish profile and a PowerShell script that creates the distributable ZIP. Trimming is disabled intentionally because JSON models are serialized/deserialized using reflection.
6. **Sync commit ordering:** the validated source cache is committed before the normalized database is replaced, so a cache-commit failure cannot leave the database claiming a successful sync that did not commit its source cache.
7. **First-run launcher reliability:** the readiness timeout now allows 15 minutes, aligned with three sequential HTTP downloads that each have a four-minute timeout.

## Findings and remaining risks

- **C# build is not verified in this environment:** the .NET SDK is not installed here. The Windows publish script must be run on a Windows machine with the .NET 10 SDK before calling this a shippable release.
- **No clean Windows VM test has been performed:** test both a writable extracted folder and a protected install folder, plus first-run sync and offline restart.
- **First-run sync is intentionally startup-blocking:** the server does not expose `/api/health` until bootstrap completes or fails. The launcher now waits long enough, but a slow or unavailable GitHub connection can still make first launch take several minutes.
- **Upstream archives remain mutable `master` snapshots:** metadata currently records the branch snapshot label, not immutable commit SHAs. For reproducible releases, pin each source repository to a verified commit SHA and record it in the manifest.
- **Optimizer/theorycraft are bounded heuristics:** the theorycraft search caps armor combinations at 30,000 and uses heuristic decoration placement. Results should not be marketed as exhaustive global optima.
- **No automated browser visual regression suite is included:** manually verify narrow-window layout, tooltip clipping, alignment, and all main workflows before release.
- **No code signing or installer:** the output is a portable ZIP. Windows SmartScreen may show an unfamiliar-app warning until a signed build gains reputation.
- **Local-only security assumptions:** the launcher binds to `127.0.0.1:5180`; do not change this to `0.0.0.0` without adding authentication and an explicit threat review.
- **Game-data licensing:** repository code licenses do not grant ownership of Capcom's game data. Keep the unofficial fan-project disclaimer and review source terms before public redistribution.

## Required release gate

- [ ] Run `Publish-Portable-Windows.ps1` on Windows with .NET 10 SDK; confirm exit code 0.
- [ ] Inspect the ZIP: executable, launcher, static assets, runtime sidecars as needed; no `Data/mhgu-data.json`, user loadouts, or developer cache.
- [ ] Test on clean Windows 10/11 x64 without .NET installed.
- [ ] Complete first-run sync; verify expected imported counts and all three sources.
- [ ] Restart offline; verify the local catalog loads without upstream catalog requests and that cached/missing artwork degrades gracefully.
- [ ] Install/extract into a protected folder; verify LocalAppData fallback and save/export behavior.
- [ ] Create, save, reload, compare, and export a build; verify decorations and their per-equipment assignments.
- [ ] Search armor by name, monster, skill tree, and activation tier.
- [ ] Check weapon/monster matchup calculations and their heuristic labels.
- [ ] Expand several monster hitzone tables and confirm all rows and columns are readable.
- [ ] Check responsive layout and hover/focus tooltips at desktop and narrow widths.
- [ ] Confirm the process listens only on `127.0.0.1:5180` and that a second launch handles an occupied port clearly.
- [ ] Record source repository commit SHAs and verify data-source/license notices.

## Static checks performed in this environment

- JavaScript syntax check with `node --check`.
- Duplicate HTML ID scan.
- CSS brace-balance check.
- ZIP integrity check on the resulting source archive.

These checks do not replace the Windows build, clean-machine, functional, or visual tests above.


## 6.2 RC1 weapon-tree verification notes

- Weapon tree edges are rendered from the imported source payload embedded in each weapon record (`from.row` and `into[].row`).
- Tree browsing is scoped to one weapon class at a time to keep large branching catalogs readable.
- Search and rank filters highlight matching nodes while retaining their surrounding paths for navigation.
- Every tree node retains Focus tree and Use in Build actions; the redundant Inspect action has been removed.
- Tree nodes display the highest imported level for their source row; the original source cache continues to retain the complete level arrays.


## 6.2 RC4 — artwork cache and Monster Hunter UI

- Monster portraits use the existing MHGU Collection Tracker mirror of Fandom community icons; armor-slot insignias and weapon-class glyphs use its existing game-derived equipment icon assets. No image files are bundled in the application ZIP.
- Images are requested lazily from the local server proxy only when a card is rendered. Successful images are cached under `%LOCALAPPDATA%\MHGUForge\Cache\Images`, outside the portable app folder, with a 100 MB cap and 30-day refresh.
- The image proxy validates monster names and weapon-class keys against safe input constraints and serves only fixed upstream asset paths.
- Monster portraits appear in matchup details and the monster catalog; weapon glyphs appear in weapon inventory and upgrade-tree rows.
- The UI palette and component framing were updated toward the MHGU Guild Hall / Smithy visual language.
- Asset provenance and license notes are included in `ASSET-NOTICES.md`, which is copied into portable output.
- `node --check wwwroot/app.js` passes. C# compilation and Windows runtime/image-cache behavior remain unverified because the .NET 10 SDK and Windows runtime are unavailable in this environment.


## 6.2 RC4 — armor rarity and weapon image fit

- Armor import now retains the source rarity field. The armor artwork endpoint requests rarity-specific slot icons and falls back to the generic slot icon when a rarity variant is unavailable. Existing catalogs lacking rarity values are refreshed once during startup; personal armor records are preserved by the sync merge.
- Weapon inventory art uses a fixed square frame with proportional `object-fit: contain`; tree artwork uses consistent bounded frames.
- JavaScript syntax and source ZIP integrity are checked for this candidate. C# compilation and live remote asset availability require a Windows/.NET 10 environment and network access.


## 6.2 RC6 — monster portrait coverage
- Monster portrait lookup now tries canonical names, known Monster Info abbreviations, and common punctuation/spacing variants before returning the shared fallback portrait.
- Matchup details and the monster catalog no longer hide failed portrait images; a framed fallback tile remains visible.
- Portraits remain on-demand and use the existing external image cache.
- Validation performed: JavaScript syntax and source ZIP integrity. C# compilation and live remote portrait coverage could not be exercised in this environment because the .NET SDK and external network access are unavailable.


## 6.2 RC6 — Hunt Workspace layout
- Added a clean five-slot armor equipment grid, dedicated weapon search row, responsive card breakpoints, and sticky build summary on wide screens.
- Kept existing selection and build-calculation handlers intact; only the armor-slot presentation and workspace layout were changed.
- Verified JavaScript syntax and source ZIP integrity. C# compilation and live browser rendering require a Windows/.NET 10 environment and were not available in this build environment.


## 6.2 RC7 — vertical inventory workspace
- Replaced the horizontal five-card armor layout with one vertical equipment inventory stack. The weapon occupies the first slot, followed by Head, Chest, Arms, Waist, and Legs.
- Each equipment slot uses a game-like item frame on a recessed grid; armor skill points and fitted decorations remain visually attached to the selected armor entry.
- Removed duplicate headings, explanatory copy repeated by controls, and match-count noise.
- Existing data and build logic are unchanged. Static validation is performed for JavaScript syntax, CSS structure, HTML IDs, and ZIP integrity; C# compilation and real browser visual regression still require a Windows/.NET 10 test environment.


## 6.2 RC11 — activation-level skill database and progressive fallback
- Added a standalone, searchable skill-tree reference tab using the local imported Set Builder skill records.
- Displays only source-provided effects, activation names, point thresholds, and descriptions. Missing general effect text is explicitly identified rather than inferred.
- Build-around action integrates with the existing desired-skill and optimizer workflow.
- Skill database records are read-only; source data remains authoritative.
- Responsive grid and toolbar rules added for desktop, tablet, and mobile widths.
- Validation: JavaScript syntax and archive integrity checked; C# compilation and live browser layout testing remain outstanding where the .NET SDK/browser runtime is unavailable.


## 6.2 RC11 verification additions
- [ ] Search positive and negative skill activations by their exact imported names.
- [ ] Confirm each positive activation can be selected as a distinct Hunt Workspace goal.
- [ ] Confirm selecting a different tier replaces the same skill tree goal rather than stacking duplicate tiers.
- [ ] Confirm the optimizer first searches exact requested tiers, then lowers only the tier(s) that prevent a complete build.
- [ ] Confirm results disclose every lowered tier and leave the original requested goal unchanged.
