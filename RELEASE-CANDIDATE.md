# MHGU Forge 5.28 RC1 — release audit

## Scope of review

Reviewed the complete v5.27 project supplied as the baseline: ASP.NET Core startup and API, JSON persistence, upstream data synchronization/import, browser initialization/rendering, optimizer/theorycraft loops, launcher, documentation, and package contents.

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
- [ ] Restart offline; verify the local catalog loads without upstream requests.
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
