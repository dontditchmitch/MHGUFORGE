# MHGU Forge

A local-first armor, skill and weapon planner for **Monster Hunter Generations Ultimate**. It runs entirely on your own PC: a small C# / ASP.NET Core 10 server hosts a web page that opens in your browser. After a one-time data download, it makes no further network requests.

> **Unofficial fan project.** MHGU Forge is not affiliated with or endorsed by Capcom. Monster Hunter names, text and game data belong to Capcom. See [Data sources](#data-sources-and-credits).
>
> **Status: 6.2 RC25 (release candidate).** The Windows build and a clean-machine test are still outstanding. Expect rough edges and please report them as issues.

## Features

- **Hunt Workspace**: pick armor in a five-slot grid with a weapon picker, search for skill sets, and see a build summary that shows where every skill point comes from (armor, talisman, decorations).
- **Skill search**: every requested skill must reach its activation threshold, so incomplete matches are excluded. The search is a bounded heuristic, not a proof that no other valid set exists.
- **Automatic decorations**: decorations are chosen to close the gap to your skill targets within the available slots.
- **Saved Sets with a wishlist**: save builds, reload them, and tick off the armor, weapon, talisman and decorations you have already obtained to see what is still missing.
- **Talisman Vault**: record your own talismans, filter them, and equip one straight into a build. The imported charm roll tiers are a reference table, not an inventory.
- **Armor Database**: browse individual pieces or complete armor sets, filter by rank, rarity and upgrade level, and search by name, set, skill tree or activation tier. Hover cards show Smithy recipes.
- **Weapon Database**: inventory and upgrade-tree views covering every recorded weapon level, plus a **Monster Matchup** finder that ranks a class against a monster's hitzones. Matchup values are comparison indices, **not exact damage** (no sharpness, motion values, buffs or status buildup).
- **Skill Database** and **Data Sync** screens, themes, and JSON export.
- **Private by default**: it listens only on `127.0.0.1`, and your data stays on your machine.

## Getting started (Windows)

### Run a packaged build
1. Download the portable ZIP from the [Releases](../../releases) page and extract it.
2. Double-click `MHGUForge.exe`. There is no console window: your browser opens at `http://127.0.0.1:5180`.
3. On the **first launch only**, the app downloads the game data (three GitHub archives). A banner shows progress and can take a few minutes. After that it works offline.
4. Close the browser tab and the app shuts itself down a few seconds later.

Launching it a second time just reopens the browser on the copy that is already running. Windows SmartScreen may warn about an unsigned app; choose **More info → Run anyway**. No .NET install is needed for the packaged build.

Command-line options: `--no-browser` (don't open a browser), `--keep-running` (don't exit when the tab closes), `--urls <address>` (use another address; keep it on `127.0.0.1`).

### Build from source
Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
# run directly
dotnet run --no-launch-profile --urls http://127.0.0.1:5180

# or create the portable Windows package
.\Publish-Portable-Windows.ps1
```

The script writes `release\MHGU-Forge-6.2-RC25-win-x64.zip`. It never bundles a `Data` folder, so your personal data is not shipped.

## Where your data lives

- Normally in a `Data` folder next to the app. If that folder isn't writable (for example under Program Files), it falls back to `%LOCALAPPDATA%\MHGUForge\Data`.
- `Data\mhgu-data.json` is the normalized database; `Data\source-cache\` keeps the downloaded source archives.
- Saved builds, your talismans and custom records are kept when the game data is re-synced. Imported armor, skills, decorations, weapons and monsters are read-only reference data.
- Crashes (there is no console) are written to `%LOCALAPPDATA%\MHGUForge\error.log`.

To upgrade, replace the application files and keep your `Data` folder. Back it up first.

## Artwork

Weapon, armor and monster icons are not bundled. They are fetched on demand from the [MHGU Collection Tracker](https://github.com/ArmoredRaven17/mhgu-collection-tracker)'s public assets and cached on your PC (up to 100 MB under `%LOCALAPPDATA%\MHGUForge\Cache\Images`). Without a connection the app still works and shows fallback icons. The icons come from third-party wikis under CC BY-SA and from Capcom; see [ASSET-NOTICES.md](ASSET-NOTICES.md) for attribution and terms.

## Data sources and credits

Game data comes from three community repositories by [ArmoredRaven17](https://github.com/ArmoredRaven17), downloaded once on first run:

| Data | Source |
|---|---|
| Armor, skills, decorations, talismans | [mhgu-set-builder](https://github.com/ArmoredRaven17/mhgu-set-builder) |
| Weapons | [MHGU-LookUp](https://github.com/ArmoredRaven17/MHGU-LookUp) |
| Monsters and hitzones | [MHGU-Monster-Info](https://github.com/ArmoredRaven17/MHGU-Monster-Info) |

Forge shows only what these sources contain. It does not invent monster weaknesses or status vulnerabilities, and quest data, drops and stagger thresholds are not included. The sources are fetched from their `master` branches rather than a pinned commit, and the importer fails validation instead of accepting a changed layout. The repositories' code licenses do not transfer ownership of Capcom's game data.

## Security notes

The server accepts only `127.0.0.1` / `localhost` hosts and rejects cross-origin and non-JSON writes. Do **not** expose it to a network (for example by binding to `0.0.0.0`) without adding authentication.

## Known limitations

- The C# build and a clean-machine test are not yet verified; see [RELEASE-CANDIDATE.md](RELEASE-CANDIDATE.md) for the release checklist.
- The skill search and decoration placement are heuristics and can miss valid builds.
- Matchup numbers are indices, not damage predictions, and use only the first hitzone table.
- No installer or code signing yet.

## Contributing

Issues and pull requests are welcome. See [CHANGELOG.md](CHANGELOG.md) for history.

## License

No license has been chosen yet. Until one is added, the code is under default copyright (all rights reserved) and others cannot reuse it.
