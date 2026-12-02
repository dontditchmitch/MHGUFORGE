using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.IO.Compression;

// 6.2 RC23 development instance: isolated from older installed builds such as 5.8 RC.
var instanceLock = new Mutex(true, @"Local\MHGUForge-6.2-RC23-single-instance", out var isFirstInstance);
if (!isFirstInstance)
{
    // A second launch of this same RC must not open another browser window.
    return;
}
// There is no console window, so unexpected crashes are written to %LOCALAPPDATA%\MHGUForge\error.log.
AppDomain.CurrentDomain.UnhandledException += (_, e) =>
{
    try
    {
        var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MHGUForge");
        Directory.CreateDirectory(dir);
        File.AppendAllText(Path.Combine(dir, "error.log"), $"{DateTime.Now:u} {e.ExceptionObject}\n\n");
    }
    catch { }
};
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddResponseCompression();
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    o.SerializerOptions.WriteIndented = false;
});
var app = builder.Build();
// Local-only hardening: refuse foreign Host headers (DNS rebinding) and cross-origin or
// non-JSON writes (a web page you visit cannot silently POST/PUT to the local API).
app.Use(async (ctx, next) =>
{
    var host = ctx.Request.Host.Host;
    if (!(host.Equals("127.0.0.1", StringComparison.Ordinal) || host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
          || host.Equals("[::1]", StringComparison.Ordinal)))
    {
        ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
        await ctx.Response.WriteAsync("Forbidden host.");
        return;
    }
    if (ctx.Request.Path.StartsWithSegments("/api") && !HttpMethods.IsGet(ctx.Request.Method) && !HttpMethods.IsHead(ctx.Request.Method))
    {
        var origin = ctx.Request.Headers.Origin.ToString();
        var sameOrigin = string.IsNullOrEmpty(origin)
            || string.Equals(origin, $"{ctx.Request.Scheme}://{ctx.Request.Host}", StringComparison.OrdinalIgnoreCase);
        var needsJson = !ctx.Request.Path.StartsWithSegments("/api/sync");
        if (!sameOrigin || (needsJson && !ctx.Request.HasJsonContentType()))
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            await ctx.Response.WriteAsync("Cross-origin or non-JSON write rejected.");
            return;
        }
    }
    await next();
});
var preferredDataDir = Path.Combine(app.Environment.ContentRootPath, "Data");
var dataDir = ResolveWritableDataDirectory(preferredDataDir);
var dbPath = Path.Combine(dataDir, "mhgu-data.json");
var json = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, WriteIndented = true };
if (!File.Exists(dbPath)) await File.WriteAllTextAsync(dbPath, JsonSerializer.Serialize(new GameData(), json));

async Task<GameData> Load()
{
    var d = JsonSerializer.Deserialize<GameData>(await File.ReadAllTextAsync(dbPath), json) ?? new GameData();
    d.Normalize();
    return d;
}
var saveGate = new SemaphoreSlim(1, 1);
var bootstrapRunning = false;
var openTabs = new System.Collections.Concurrent.ConcurrentDictionary<string, DateTime>();
var tabEverSeen = false;
async Task Save(GameData d)
{
    await saveGate.WaitAsync();
    try
    {
        d.Normalize();
        var temp = dbPath + ".tmp";
        await File.WriteAllTextAsync(temp, JsonSerializer.Serialize(d, json));
        File.Move(temp, dbPath, true);
    }
    finally { saveGate.Release(); }
}
void PreserveCanonicalData(GameData incoming, GameData current)
{
    bool IsSourceControlled(string? source) =>
        source?.Contains("ArmoredRaven17/mhgu-set-builder", StringComparison.OrdinalIgnoreCase) == true
        || source?.Contains("ArmoredRaven17/MHGU-LookUp", StringComparison.OrdinalIgnoreCase) == true
        || source?.Contains("ArmoredRaven17/MHGU-Monster-Info", StringComparison.OrdinalIgnoreCase) == true;
    incoming.Armor = current.Armor;
    incoming.Weapons = current.Weapons.Where(x => IsSourceControlled(x.Source))
        .Concat(incoming.Weapons.Where(x => !IsSourceControlled(x.Source))).ToList();
    incoming.Monsters = current.Monsters.Where(x => IsSourceControlled(x.Source))
        .Concat(incoming.Monsters.Where(x => !IsSourceControlled(x.Source))).ToList();
    incoming.Skills = current.Skills.Where(x => IsSourceControlled(x.Source))
        .Concat(incoming.Skills.Where(x => !IsSourceControlled(x.Source))).ToList();
    incoming.Decorations = current.Decorations.Where(x => IsSourceControlled(x.Source))
        .Concat(incoming.Decorations.Where(x => !IsSourceControlled(x.Source))).ToList();
    incoming.CharmTiers = current.CharmTiers;
    incoming.SkillTreeIds = current.SkillTreeIds;
    incoming.TalismanNames = current.TalismanNames;
    incoming.SoulSkills = current.SoulSkills;
    incoming.Sync = current.Sync;
}

app.UseResponseCompression();
app.UseDefaultFiles();
app.UseStaticFiles();
// Artwork is fetched only when a visible card asks for it. The original application
// bundle stays small; successful responses are retained outside the install folder.
var imageCacheDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MHGUForge", "Cache", "Images");
var imageHttp = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
imageHttp.DefaultRequestHeaders.UserAgent.ParseAdd("MHGU-Forge/6.2-RC23 (optional artwork cache)");
async Task<IResult> CachedImage(string cacheName, string url, string mime)
{
    Directory.CreateDirectory(imageCacheDir);
    var safeName = string.Concat(cacheName.Where(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.'));
    if (string.IsNullOrWhiteSpace(safeName)) return Results.BadRequest();
    var path = Path.Combine(imageCacheDir, safeName);
    try
    {
        if (File.Exists(path) && DateTime.UtcNow - File.GetLastWriteTimeUtc(path) < TimeSpan.FromDays(30))
        {
            File.SetLastAccessTimeUtc(path, DateTime.UtcNow);
            return Results.File(await File.ReadAllBytesAsync(path), mime, enableRangeProcessing: false);
        }
        using var response = await imageHttp.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
        if (!response.IsSuccessStatusCode) return File.Exists(path) ? Results.File(await File.ReadAllBytesAsync(path), mime) : Results.NotFound();
        var bytes = await response.Content.ReadAsByteArrayAsync();
        if (bytes.Length is < 16 or > 1_500_000) return Results.NotFound();
        var mediaType = response.Content.Headers.ContentType?.MediaType ?? "";
        if (!mediaType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)) return File.Exists(path) ? Results.File(await File.ReadAllBytesAsync(path), mime) : Results.NotFound();
        await File.WriteAllBytesAsync(path, bytes);
        // Keep the cache bounded; remove least-recently-used files above 100 MB.
        var files = new DirectoryInfo(imageCacheDir).GetFiles().OrderBy(f => f.LastAccessTimeUtc).ToList();
        long total = files.Sum(f => f.Length);
        foreach (var old in files)
        {
            if (total <= 100L * 1024 * 1024) break;
            if (old.FullName.Equals(path, StringComparison.OrdinalIgnoreCase)) continue;
            total -= old.Length;
            try { old.Delete(); } catch { }
        }
        return Results.File(bytes, mime, enableRangeProcessing: false);
    }
    catch (HttpRequestException) { return File.Exists(path) ? Results.File(await File.ReadAllBytesAsync(path), mime) : Results.NotFound(); }
    catch (TaskCanceledException) { return File.Exists(path) ? Results.File(await File.ReadAllBytesAsync(path), mime) : Results.NotFound(); }
}
app.MapGet("/api/assets/monster", async (string name) =>
{
    // Monster Info uses canonical game names while the portrait pack has a few
    // abbreviated labels. Try the known aliases first, then safe filename variants.
    var aliases = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
    {
        ["S. Ceanataur"] = ["Shogun Ceanataur"],
        ["G. Magala"] = ["Gore Magala"],
        ["Y. Garuga"] = ["Yian Garuga"],
        ["K. Daora"] = ["Kushala Daora"],
        ["Forbidden"] = ["Question Mark"],
        ["Ahtal-Neset"] = ["Ahtal-Ka"],
        ["Ahtal Neset"] = ["Ahtal-Ka"],
        ["Shah Dalamadur"] = ["Dalamadur"],
        ["White Fatalis"] = ["Old Fatalis"],
        ["Fatalis (Old) "] = ["Old Fatalis"]
    };
    var requested = (name ?? string.Empty).Trim();
    if (requested.Length is < 1 or > 100 || requested.Any(c => !(char.IsLetterOrDigit(c) || c is ' ' or '.' or '-' or '\'' or '(' or ')' or ',' or '!' or '&')))
        return Results.BadRequest();

    static string Slug(string value) => value.Trim().Replace(' ', '_');
    var candidates = new List<string>();
    if (aliases.TryGetValue(requested, out var mapped)) candidates.AddRange(mapped);
    candidates.Add(requested);
    // Some source names include punctuation that is omitted in the artwork filenames.
    candidates.Add(requested.Replace("'", string.Empty));
    candidates.Add(requested.Replace(".", string.Empty));
    candidates.Add(requested.Replace("-", "_"));
    candidates.Add(requested.Replace(" ", "_"));

    foreach (var candidate in candidates.Distinct(StringComparer.OrdinalIgnoreCase))
    {
        var slug = Slug(candidate);
        var url = $"https://armoredraven17.github.io/mhgu-collection-tracker/assets/MonsterIcons/MHGU-{Uri.EscapeDataString(slug)}_Icon.webp";
        var result = await CachedImage($"monster-{slug}.webp", url, "image/webp");
        if (result is not IStatusCodeHttpResult status || status.StatusCode != StatusCodes.Status404NotFound)
            return result;
    }

    // Always return a real portrait tile rather than hiding a broken image element.
    return await CachedImage("monster-Question_Mark.webp",
        "https://armoredraven17.github.io/mhgu-collection-tracker/assets/MonsterIcons/MHGU-Question_Mark_Icon.webp", "image/webp");
});
app.MapGet("/api/assets/armor-icon", async (string slot, int rarity = 0) =>
{
    var slugs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    { ["head"] = "armor_head", ["chest"] = "armor_body", ["arms"] = "armor_arms", ["waist"] = "armor_waist", ["legs"] = "armor_legs" };
    if (!slugs.TryGetValue(slot, out var slug) || rarity is < 0 or > 11) return Results.BadRequest();
    if (rarity > 0)
    {
        var suffix = rarity >= 11 ? "_rX" : $"_r{rarity}";
        var rarityUrl = $"https://armoredraven17.github.io/mhgu-collection-tracker/assets/icons/icon_{slug}{suffix}.png";
        var rarityResult = await CachedImage($"armor-{slot.ToLowerInvariant()}{suffix}.png", rarityUrl, "image/png");
        if (rarityResult is not IStatusCodeHttpResult rarityStatus || rarityStatus.StatusCode != 404)
            return rarityResult;
    }
    // Keep the slot glyph as a resilient fallback if a rarity-specific source file is absent.
    var url = $"https://armoredraven17.github.io/mhgu-collection-tracker/assets/icons/icon_{slug}.png";
    return await CachedImage($"armor-{slot.ToLowerInvariant()}.png", url, "image/png");
});
app.MapGet("/api/assets/weapon-icon", async (string @class, int rarity = 0) =>
{
    // The tracker publishes the actual equipment glyphs under assets/icons using
    // icon_{weapon-class}_r{rarity}.png (rarity 11 is _rX). Its separate
    // assets/weapon-icons folder contains class-only glyphs, retained as fallback.
    var classes = new HashSet<string>(StringComparer.Ordinal)
    { "great_sword", "long_sword", "sword_and_shield", "dual_blades", "hammer", "hunting_horn", "lance", "gunlance", "switch_axe", "charge_blade", "insect_glaive", "light_bowgun", "heavy_bowgun", "bow" };
    if (!classes.Contains(@class) || rarity is < 0 or > 11) return Results.BadRequest();
    if (rarity > 0)
    {
        var suffix = rarity >= 11 ? "_rX" : $"_r{rarity}";
        var itemUrl = $"https://armoredraven17.github.io/mhgu-collection-tracker/assets/icons/icon_{@class}{suffix}.png";
        var itemResult = await CachedImage($"weapon-{@class}{suffix}.png", itemUrl, "image/png");
        if (itemResult is not IStatusCodeHttpResult itemStatus || itemStatus.StatusCode != 404)
            return itemResult;
    }
    var classUrl = $"https://armoredraven17.github.io/mhgu-collection-tracker/assets/weapon-icons/{@class}.png";
    return await CachedImage($"weapon-class-{@class}.png", classUrl, "image/png");
});
app.MapGet("/api/data", async () => await Load());
app.MapGet("/api/armor-levels", async () => Results.Ok(await MhguDataSync.ReadArmorDefenseLevelsAsync(dataDir)));
app.MapPut("/api/data", async (GameData d) =>
{
    // All imported reference catalogs are source-controlled. Normal app saves may update
    // user-owned records, but cannot edit or delete canonical imported records.
    d.Normalize();
    var current = await Load();
    PreserveCanonicalData(d, current);
    await Save(d);
    return Results.Ok(new { saved = true, canonicalCatalogImmutable = true, armorCount = current.Armor.Count });
});
app.MapPost("/api/import", async (HttpRequest req) =>
{
    try
    {
        using var doc = await JsonDocument.ParseAsync(req.Body);
        var d = doc.RootElement.Deserialize<GameData>(json);
        if (d is null) return (IResult)Results.BadRequest("Invalid MHGU data JSON.");
        // Imported backups can restore hunter-owned records, never canonical catalogs
        // or their synchronization provenance.
        d.Normalize();
        var current = await Load();
        PreserveCanonicalData(d, current);
        await Save(d);
        return (IResult)Results.Ok(new { imported = true, armorPreserved = true, armor = current.Armor.Count, decorations = d.Decorations.Count, talismans = d.Talismans.Count, weapons = d.Weapons.Count, monsters = d.Monsters.Count });
    }
    catch (JsonException) { return (IResult)Results.BadRequest("Invalid JSON file."); }
});
app.MapGet("/api/sync/status", async () =>
{
    var d = await Load();
    return Results.Ok(new
    {
        source = d.Sync.Source,
        repository = d.Sync.Repository,
        commit = d.Sync.Commit,
        lastSyncedUtc = d.Sync.LastSyncedUtc,
        importedArmor = d.Sync.ImportedArmor,
        importedDecorations = d.Sync.ImportedDecorations,
        importedSkillTrees = d.Sync.ImportedSkillTrees,
        importedWeapons = d.Sync.ImportedWeapons,
        importedMonsters = d.Sync.ImportedMonsters,
        upstreamRequests = d.Sync.UpstreamRequests,
        sourceFiles = d.Sync.SourceFiles,
        lastAttemptUtc = d.Sync.LastAttemptUtc,
        lastError = d.Sync.LastError,
        armorCount = d.Armor.Count,
        decorationCount = d.Decorations.Count,
        skillTreeCount = d.SkillTreeIds.Count,
        charmTierCount = d.CharmTiers.Count,
        talismanRarityCount = d.TalismanNames.Count,
        compoundSkillCount = d.SoulSkills.Values.Sum(x => x.Count),
        isReady = IsCatalogReady(d),
        syncing = bootstrapRunning
    });
});
app.MapPost("/api/sync", async () =>
{
    if (bootstrapRunning) return (IResult)Results.Conflict(new { title = "The initial data download is already running. Please wait for it to finish." });
    try
    {
        var current = await Load();
        if (IsCatalogReady(current))
            return (IResult)Results.Ok(new { synced = false, alreadyInitialized = true, message = "The local catalog is already initialized. No upstream request was made." });
        current.Sync.LastAttemptUtc = DateTimeOffset.UtcNow;
        current.Sync.LastError = "";
        var result = await MhguDataSync.PullAndImportAsync(dataDir, current);
        MhguDataSync.CommitCache(result);
        await Save(result.Data);
        return (IResult)Results.Ok(new
        {
            synced = true,
            result.ImportedArmor,
            result.ImportedDecorations,
            result.ImportedSkillTrees,
            result.ImportedWeapons,
            result.ImportedMonsters,
            result.SourceFiles,
            result.UpstreamRequests,
            result.Commit,
            lastSyncedUtc = result.Data.Sync.LastSyncedUtc,
            message = "Source data downloaded, normalized, and saved locally. The app now reads the local database; no live API call is needed while building sets."
        });
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "MHGU source sync failed");
        return (IResult)Results.Problem("Could not sync the MHGU source database: " + ex.Message + ". Your existing local database was not changed.", statusCode: 502);
    }
});
app.MapGet("/api/health", () => Results.Ok(new { status = "ok", app = "MHGU Forge", version = "6.2-rc23" }));
// Browser tabs ping this while open; when the last tab closes the app exits (see the watchdog below).
app.MapPost("/api/heartbeat", (string id) => { tabEverSeen = true; openTabs[id] = DateTime.UtcNow; return Results.NoContent(); });
app.MapPost("/api/closing", (string id) => { openTabs.TryRemove(id, out _); return Results.NoContent(); });

// First-run bootstrap: run all required source downloads only when a complete local catalog
// is not already present. A failed attempt is recorded and retried on the next launch.
async Task Bootstrap()
{
bootstrapRunning = true;
try
{
    var startupData = await Load();
    if (!IsCatalogReady(startupData))
    {
        app.Logger.LogInformation("No complete local MHGU catalog found. Downloading the three source snapshots for first-run setup...");
        startupData.Sync.LastAttemptUtc = DateTimeOffset.UtcNow;
        startupData.Sync.LastError = "";
        try
        {
            var outcome = await MhguDataSync.PullAndImportAsync(dataDir, startupData);
            MhguDataSync.CommitCache(outcome);
            await Save(outcome.Data);
            app.Logger.LogInformation("Initial MHGU sync complete: {Armor} armor pieces, {Skills} skill trees, {Weapons} weapon records and {Monsters} monsters. Data is stored locally.", outcome.ImportedArmor, outcome.ImportedSkillTrees, outcome.ImportedWeapons, outcome.ImportedMonsters);
        }
        catch (Exception syncEx)
        {
            startupData.Sync.LastError = syncEx.Message;
            await Save(startupData);
            throw;
        }
    }
    else
    {
        app.Logger.LogInformation("Using locally stored MHGU catalog from {SyncedAt}; no upstream request made.", startupData.Sync.LastSyncedUtc);
    }
}
catch (Exception ex)
{
    // Keep the web app usable; the Data Sync screen now displays this error and the
    // next launch retries because no complete catalog was recorded.
    app.Logger.LogError(ex, "Initial MHGU catalog download failed. Existing local data was preserved; the next launch will retry.");
}
finally { bootstrapRunning = false; }
}

static bool IsCatalogReady(GameData d) => d.Sync.LastSyncedUtc is not null
    && d.Sync.Repository.Contains("ArmoredRaven17/mhgu-set-builder", StringComparison.OrdinalIgnoreCase)
    && d.Sync.Repository.Contains("ArmoredRaven17/MHGU-LookUp", StringComparison.OrdinalIgnoreCase)
    && d.Sync.Repository.Contains("ArmoredRaven17/MHGU-Monster-Info", StringComparison.OrdinalIgnoreCase)
    && d.Sync.UpstreamRequests == 3 && d.Sync.SourceFiles >= 21
    && d.Sync.ImportedArmor >= 500 && d.Sync.ImportedDecorations == 242 && d.Sync.ImportedSkillTrees == 205
    && d.Sync.ImportedWeapons >= 1400 && d.Sync.ImportedMonsters >= 120
    && d.Armor.Any(a => a.Rarity > 0) && d.SkillTreeIds.Count == 205 && d.CharmTiers.Count == 4 && d.TalismanNames.Count == 10 && d.SoulSkills.Values.Sum(x => x.Count) == 65;
// Development launch: the test runner supplies an isolated URL and --no-browser.
// Direct launches still default to 127.0.0.1:5180 and may open a browser unless --no-browser is supplied.
if (app.Urls.Count == 0 && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ASPNETCORE_URLS"))
    && !args.Any(a => a.StartsWith("--urls", StringComparison.OrdinalIgnoreCase)))
    app.Urls.Add("http://127.0.0.1:5180");
app.Lifetime.ApplicationStarted.Register(() =>
{
    // First-run data download happens in the background so the page can open immediately and show progress.
    _ = Task.Run(Bootstrap);
    // Exit shortly after the last browser tab closes (pass --keep-running to disable). If no tab ever
    // connects within 10 minutes the app also exits, so it never lingers invisibly.
    if (!args.Any(a => a.Equals("--keep-running", StringComparison.OrdinalIgnoreCase)))
        _ = Task.Run(async () =>
        {
            DateTime? emptySince = DateTime.UtcNow;
            while (!app.Lifetime.ApplicationStopping.IsCancellationRequested)
            {
                await Task.Delay(2000);
                var now = DateTime.UtcNow;
                foreach (var tab in openTabs)
                    if (now - tab.Value > TimeSpan.FromMinutes(3)) openTabs.TryRemove(tab.Key, out _);
                if (!openTabs.IsEmpty) { emptySince = null; continue; }
                emptySince ??= now;
                if (now - emptySince.Value > (tabEverSeen ? TimeSpan.FromSeconds(8) : TimeSpan.FromMinutes(10)))
                {
                    app.Lifetime.StopApplication();
                    return;
                }
            }
        });
    Console.WriteLine("MHGU Forge is running at " + (app.Urls.FirstOrDefault() ?? "http://127.0.0.1:5180") + " - keep this window open; close it to stop the server.");
    if (args.Any(a => a.Equals("--no-browser", StringComparison.OrdinalIgnoreCase))) return;
    try
    {
        var url = (app.Urls.FirstOrDefault() ?? "http://127.0.0.1:5180").Replace("0.0.0.0", "127.0.0.1");
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
    }
    catch (Exception ex) { app.Logger.LogWarning(ex, "Could not open the browser automatically. Open the address above manually."); }
});
app.Run();
GC.KeepAlive(instanceLock);

static string ResolveWritableDataDirectory(string preferred)
{
    try
    {
        Directory.CreateDirectory(preferred);
        var probe = Path.Combine(preferred, $".write-test-{Guid.NewGuid():N}");
        using (File.Create(probe)) { }
        File.Delete(probe);
        return preferred;
    }
    catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
    {
        var fallback = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MHGUForge", "Data");
        Directory.CreateDirectory(fallback);
        var oldDatabase = Path.Combine(preferred, "mhgu-data.json");
        var newDatabase = Path.Combine(fallback, "mhgu-data.json");
        if (!File.Exists(newDatabase) && File.Exists(oldDatabase))
            File.Copy(oldDatabase, newDatabase, overwrite: false);
        return fallback;
    }
}

public sealed class MhguDataSync
{
    private const string ArmorRepo = "ArmoredRaven17/mhgu-set-builder";
    private const string WeaponRepo = "ArmoredRaven17/MHGU-LookUp";
    private const string MonsterRepo = "ArmoredRaven17/MHGU-Monster-Info";
    private const string ArmorUrl = "https://github.com/ArmoredRaven17/mhgu-set-builder";
    private const string WeaponUrl = "https://github.com/ArmoredRaven17/MHGU-LookUp";
    private const string MonsterUrl = "https://github.com/ArmoredRaven17/MHGU-Monster-Info";
    private const string ArmorArchiveUrl = "https://codeload.github.com/ArmoredRaven17/mhgu-set-builder/zip/refs/heads/master";
    private const string WeaponArchiveUrl = "https://codeload.github.com/ArmoredRaven17/MHGU-LookUp/zip/refs/heads/master";
    private const string MonsterArchiveUrl = "https://codeload.github.com/ArmoredRaven17/MHGU-Monster-Info/zip/refs/heads/master";
    private static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var c = new HttpClient { Timeout = TimeSpan.FromMinutes(4) };
        c.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("MHGU-Forge", "6.2"));
        return c;
    }

    public static async Task<SyncOutcome> PullAndImportAsync(string dataDir, GameData current)
    {
        var cacheDir = Path.Combine(dataDir, "source-cache", "mhgu-data-sources");
        var stagingDir = cacheDir + ".staging";
        if (Directory.Exists(stagingDir)) Directory.Delete(stagingDir, true);
        Directory.CreateDirectory(Path.Combine(stagingDir, "archives"));
        Directory.CreateDirectory(Path.Combine(stagingDir, "data"));

        try
        {
            // Three repositories are downloaded in one first-run sync operation:
            // Set Builder owns armor/skills/decorations/talismans; LookUp owns weapons;
            // Monster Info owns monster hitzone tables. No source is queried after import.
            var sourceFiles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            await DownloadAndReadArchiveAsync(ArmorArchiveUrl, Path.Combine(stagingDir, "archives", "mhgu-set-builder.zip"),
                "/docs/data/", relative => relative.Equals("armor.js", StringComparison.OrdinalIgnoreCase)
                    || relative.Equals("skills.js", StringComparison.OrdinalIgnoreCase)
                    || relative.Equals("decos.js", StringComparison.OrdinalIgnoreCase)
                    || relative.Equals("charm.js", StringComparison.OrdinalIgnoreCase)
                    || relative.Equals("souls.js", StringComparison.OrdinalIgnoreCase), "set-builder/", sourceFiles);
            await DownloadAndReadArchiveAsync(WeaponArchiveUrl, Path.Combine(stagingDir, "archives", "mhgu-lookup.zip"),
                "/public/data/", relative => relative.Equals("weapons.json", StringComparison.OrdinalIgnoreCase)
                    || relative.Equals("armor.json", StringComparison.OrdinalIgnoreCase)
                    || (relative.StartsWith("weapons/", StringComparison.OrdinalIgnoreCase)
                        && relative.EndsWith(".json", StringComparison.OrdinalIgnoreCase)), "lookup/", sourceFiles);
            await DownloadAndReadArchiveAsync(MonsterArchiveUrl, Path.Combine(stagingDir, "archives", "mhgu-monster-info.zip"),
                "/docs/data/", relative => relative.Equals("hitzones.js", StringComparison.OrdinalIgnoreCase), "monster-info/", sourceFiles);

            string Required(string name) => sourceFiles.TryGetValue(name, out var value)
                ? value : throw new InvalidDataException($"The source archives did not contain the required file {name}.");

            using var armorDoc = ParseGlobal(Required("set-builder/armor.js"), "SB_ARMOR");
            using var skillsDoc = ParseGlobal(Required("set-builder/skills.js"), "SB_SKILLS");
            using var decosDoc = ParseGlobal(Required("set-builder/decos.js"), "SB_DECOS");
            using var charmDoc = ParseGlobal(Required("set-builder/charm.js"), "SB_CHARM");
            using var soulsDoc = ParseGlobal(Required("set-builder/souls.js"), "SB_SOULS");
            using var weaponIndexDoc = JsonDocument.Parse(Required("lookup/weapons.json"));
            using var lookupArmorDoc = JsonDocument.Parse(Required("lookup/armor.json"));
            using var monsterDoc = ParseGlobal(Required("monster-info/hitzones.js"), "MONSTER_DATA");

            var skillsRoot = skillsDoc.RootElement;
            var treeNames = new Dictionary<int, string>();
            var treeObject = Get(skillsRoot, "trees");
            if (treeObject.ValueKind != JsonValueKind.Object) throw new InvalidDataException("skills.js is missing its skill-tree map.");
            foreach (var property in treeObject.EnumerateObject())
                if (int.TryParse(property.Name, out var treeId) && property.Value.ValueKind == JsonValueKind.String)
                    treeNames[treeId] = property.Value.GetString() ?? "";

            var active = Get(skillsRoot, "active");
            var skills = ParseSkills(treeNames, active);
            var armor = ParseArmor(armorDoc.RootElement, treeNames, lookupArmorDoc.RootElement);
            var decorations = ParseDecorations(decosDoc.RootElement, treeNames);
            var charmTiers = ParseCharmTiers(charmDoc.RootElement);
            var talismanNames = ParseTalismanNames(charmDoc.RootElement);
            var souls = ParseSouls(soulsDoc.RootElement);
            var weapons = ParseWeapons(weaponIndexDoc.RootElement, sourceFiles);
            var monsters = ParseMonsters(monsterDoc.RootElement);

            var activationCount = active.ValueKind == JsonValueKind.Object
                ? active.EnumerateObject().Sum(p => p.Value.ValueKind == JsonValueKind.Array ? p.Value.GetArrayLength() : 0) : 0;
            if (armor.Count < 500 || treeNames.Count != 205 || activationCount != 326 || skills.Count < 190
                || decorations.Count != 242 || charmTiers.Count != 4 || talismanNames.Count != 10
                || weapons.Count < 1400 || monsters.Count < 120)
                throw new InvalidDataException($"Catalog validation failed: armor {armor.Count} (expected >=500), skill trees {treeNames.Count}/205, activation rows {activationCount}/326, usable skills {skills.Count} (expected >=190), decorations {decorations.Count}/242, charm tiers {charmTiers.Count}/4, talisman names {talismanNames.Count}/10, final weapon records {weapons.Count} (expected >=1400), monsters {monsters.Count} (expected >=120). Existing local data was not changed.");

            foreach (var file in sourceFiles)
            {
                var safeRelative = file.Key.Replace('/', Path.DirectorySeparatorChar);
                var destination = Path.Combine(stagingDir, "data", safeRelative);
                Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                await File.WriteAllTextAsync(destination, file.Value);
            }

            var repositories = $"{ArmorRepo} + {WeaponRepo} + {MonsterRepo}";
            var snapshot = "master snapshots (3 repositories)";
            await File.WriteAllTextAsync(Path.Combine(stagingDir, "manifest.json"), JsonSerializer.Serialize(new
            {
                repositories,
                sources = new[]
                {
                    new { repository = ArmorRepo, url = ArmorUrl, responsibility = "armor, skills, decorations, talismans, compound skills" },
                    new { repository = WeaponRepo, url = WeaponUrl, responsibility = "weapon trees and weapon statistics" },
                    new { repository = MonsterRepo, url = MonsterUrl, responsibility = "monster hitzone tables" }
                },
                branch = "master",
                fetchedUtc = DateTimeOffset.UtcNow,
                upstreamRequests = 3,
                sourceFiles = sourceFiles.Keys.OrderBy(x => x).ToArray(),
                importedArmor = armor.Count,
                importedDecorations = decorations.Count,
                importedSkillTrees = treeNames.Count,
                importedWeapons = weapons.Count,
                importedMonsters = monsters.Count,
                monsterHitzoneTables = monsters.Sum(m => m.HitzoneTables?.Count ?? 0)
            }, new JsonSerializerOptions { WriteIndented = true }));

            bool IsSetBuilderSource(string? source) => source?.Contains(ArmorRepo, StringComparison.OrdinalIgnoreCase) == true;
            bool IsWeaponSource(string? source) => source?.Contains(WeaponRepo, StringComparison.OrdinalIgnoreCase) == true;
            bool IsMonsterSource(string? source) => source?.Contains(MonsterRepo, StringComparison.OrdinalIgnoreCase) == true;
            bool IsAnyImportedSource(string? source) => IsSetBuilderSource(source) || IsWeaponSource(source) || IsMonsterSource(source);

            var previousImportedArmor = current.Armor.Where(x => IsAnyImportedSource(x.Source)).ToList();
            var newArmorIds = armor.GroupBy(x => $"{x.Slot}|{x.Name}", StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);
            var armorIdMigration = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var oldPiece in previousImportedArmor)
                if (newArmorIds.TryGetValue($"{oldPiece.Slot}|{oldPiece.Name}", out var newId)) armorIdMigration[oldPiece.Id] = newId;
            if (armorIdMigration.Count > 0)
                current.Loadouts = current.Loadouts.Select(loadout => loadout with
                {
                    ArmorIds = loadout.ArmorIds?.Select(id => armorIdMigration.GetValueOrDefault(id, id)).ToArray()
                }).ToList();

            var customArmor = current.Armor.Where(x => !IsAnyImportedSource(x.Source)
                && !(x.Notes?.Contains("DEMO ENTRY", StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
            var customDecorations = current.Decorations.Where(x => !IsAnyImportedSource(x.Source)).ToList();
            var customSkills = current.Skills.Where(x => !IsAnyImportedSource(x.Source)).ToList();
            var customWeapons = current.Weapons.Where(x => !IsWeaponSource(x.Source)).ToList();
            var customMonsters = current.Monsters.Where(x => !IsMonsterSource(x.Source)).ToList();

            current.Armor = MergeBy(customArmor, armor, x => x.Id);
            current.Decorations = MergeBy(customDecorations, decorations, x => x.Id);
            current.Skills = MergeBy(customSkills, skills, x => x.Tree);
            current.Weapons = MergeBy(customWeapons, weapons, x => x.Id);
            current.Monsters = MergeBy(customMonsters, monsters, x => string.IsNullOrWhiteSpace(x.Id) ? x.Name : x.Id);
            current.CharmTiers = charmTiers;
            current.SkillTreeIds = treeNames.GroupBy(x => x.Value, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Key, StringComparer.OrdinalIgnoreCase);
            current.TalismanNames = talismanNames;
            current.SoulSkills = souls;
            current.Sync = new SyncMetadata
            {
                Source = $"{ArmorUrl} | {WeaponUrl} | {MonsterUrl}",
                Repository = repositories,
                Commit = snapshot,
                LastSyncedUtc = DateTimeOffset.UtcNow,
                ImportedArmor = armor.Count,
                ImportedDecorations = decorations.Count,
                ImportedSkillTrees = treeNames.Count,
                ImportedWeapons = weapons.Count,
                ImportedMonsters = monsters.Count,
                SourceFiles = sourceFiles.Count,
                UpstreamRequests = 3,
                LastAttemptUtc = DateTimeOffset.UtcNow,
                LastError = ""
            };
            return new SyncOutcome(current, armor.Count, decorations.Count, treeNames.Count, weapons.Count, monsters.Count,
                sourceFiles.Count, 3, snapshot, stagingDir, cacheDir);
        }
        catch
        {
            if (Directory.Exists(stagingDir)) Directory.Delete(stagingDir, true);
            throw;
        }
    }

    private static async Task DownloadAndReadArchiveAsync(string url, string archivePath, string marker,
        Func<string, bool> include, string prefix, Dictionary<string, string> sourceFiles)
    {
        using var response = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength is long declaredLength && (declaredLength < 5_000 || declaredLength > 300_000_000))
            throw new InvalidDataException($"An upstream archive declared an unexpected size ({declaredLength:N0} bytes): {url}");
        await using var input = await response.Content.ReadAsStreamAsync();
        await using var output = new FileStream(archivePath, FileMode.Create, FileAccess.ReadWrite, FileShare.None,
            81_920, FileOptions.Asynchronous | FileOptions.SequentialScan);
        var buffer = new byte[81_920];
        long total = 0;
        while (true)
        {
            var read = await input.ReadAsync(buffer);
            if (read == 0) break;
            total += read;
            if (total > 300_000_000) throw new InvalidDataException($"An upstream archive exceeded the 300 MB safety limit: {url}");
            await output.WriteAsync(buffer.AsMemory(0, read));
        }
        if (total < 5_000) throw new InvalidDataException($"An upstream archive was unexpectedly small ({total:N0} bytes): {url}");
        await output.FlushAsync();
        output.Position = 0;
        await ReadZipFilesAsync(output, marker, include, prefix, sourceFiles);
    }

    private static async Task ReadZipFilesAsync(Stream stream, string marker, Func<string, bool> include,
        string prefix, Dictionary<string, string> destination)
    {
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
        foreach (var entry in archive.Entries)
        {
            var at = entry.FullName.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (at < 0) continue;
            var relative = entry.FullName[(at + marker.Length)..].Replace('\\', '/');
            if (relative.Contains("..", StringComparison.Ordinal) || relative.StartsWith('/') || !include(relative)) continue;
            var text = await ReadEntryAsync(entry);
            if (string.IsNullOrWhiteSpace(text)) throw new InvalidDataException($"Upstream source file {relative} was empty.");
            destination[prefix + relative] = text;
        }
    }

    public static void CommitCache(SyncOutcome outcome)
    {
        var backupDir = outcome.CacheDir + ".previous";
        if (Directory.Exists(backupDir)) Directory.Delete(backupDir, true);
        if (Directory.Exists(outcome.CacheDir)) Directory.Move(outcome.CacheDir, backupDir);
        try
        {
            Directory.Move(outcome.StagingDir, outcome.CacheDir);
            if (Directory.Exists(backupDir)) Directory.Delete(backupDir, true);
        }
        catch
        {
            if (!Directory.Exists(outcome.CacheDir) && Directory.Exists(backupDir)) Directory.Move(backupDir, outcome.CacheDir);
            throw;
        }
    }

    private static JsonDocument ParseGlobal(string script, string globalName)
    {
        var prefix = $"window.{globalName} =";
        var start = script.IndexOf(prefix, StringComparison.Ordinal);
        if (start < 0) throw new InvalidDataException($"Source data does not contain the expected {prefix} assignment.");
        var payload = script[(start + prefix.Length)..].Trim();
        if (payload.EndsWith(';')) payload = payload[..^1].TrimEnd();
        return JsonDocument.Parse(payload);
    }

    public static async Task<Dictionary<string, int[]>> ReadArmorDefenseLevelsAsync(string dataDir)
    {
        var path = Path.Combine(dataDir, "source-cache", "mhgu-data-sources", "data", "set-builder", "armor.js");
        var result = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(path)) return result;
        using var document = ParseGlobal(await File.ReadAllTextAsync(path), "SB_ARMOR");
        foreach (var slot in new[] { "head", "chest", "arms", "waist", "legs" })
        {
            var pieces = Get(document.RootElement, slot);
            if (pieces.ValueKind != JsonValueKind.Object) continue;
            foreach (var property in pieces.EnumerateObject())
            {
                var levelArray = Get(property.Value, "lv");
                if (levelArray.ValueKind != JsonValueKind.Array || levelArray.GetArrayLength() == 0) continue;
                var values = levelArray.EnumerateArray().Select(ScalarNumber).ToArray();
                var maxLevel = Math.Clamp(Number(property.Value, "maxLv"), 1, values.Length);
                result[$"sb-{slot}-{property.Name}"] = values.Take(maxLevel).ToArray();
            }
        }
        return result;
    }

    private static List<Weapon> ParseWeapons(JsonElement indexRoot, IReadOnlyDictionary<string, string> sourceFiles)
    {
        var classes = Get(indexRoot, "classes");
        if (classes.ValueKind != JsonValueKind.Array) throw new InvalidDataException("MHGU LookUp weapons.json is missing its weapon-class index.");
        var output = new List<Weapon>();
        var classCount = 0;
        var sharpnessRows = Get(indexRoot, "sharpness");
        foreach (var classInfo in classes.EnumerateArray())
        {
            var classId = Text(classInfo, "id");
            var className = Text(classInfo, "name");
            if (string.IsNullOrWhiteSpace(classId) || string.IsNullOrWhiteSpace(className)) continue;
            classCount++;
            if (!sourceFiles.TryGetValue($"lookup/weapons/{classId}.json", out var classJson))
                throw new InvalidDataException($"MHGU LookUp is missing weapon class file {classId}.json.");
            using var classDoc = JsonDocument.Parse(classJson);
            var rows = Get(classDoc.RootElement, "weapons");
            if (rows.ValueKind != JsonValueKind.Array) throw new InvalidDataException($"Weapon class {classId} has no weapon rows.");
            foreach (var weapon in rows.EnumerateArray())
            {
                var levels = Get(weapon, "levels");
                if (levels.ValueKind != JsonValueKind.Array || levels.GetArrayLength() == 0) continue;
                // Import the highest available level for every node in the upgrade tree.
                // Intermediate levels remain intact in the cached source archive, while
                // the local searchable catalog stays compact enough for the UI.
                var level = levels.EnumerateArray().OrderBy(x => Number(x, "lv")).Last();
                var lv = Number(level, "lv");
                var rarity = Number(weapon, "rarity");
                var forms = Get(weapon, "forms");
                var name = Text(weapon, "name");
                if (forms.ValueKind == JsonValueKind.Array)
                {
                    var applicable = forms.EnumerateArray().Where(f => Number(f, "from") <= lv)
                        .OrderBy(f => Number(f, "from")).ToList();
                    if (applicable.Count > 0) name = Text(applicable[^1], "name");
                }
                if (string.IsNullOrWhiteSpace(name) || name.Equals("DUMMY", StringComparison.OrdinalIgnoreCase)) continue;
                var element = Text(weapon, "element");
                var element2 = Text(weapon, "element2");
                var sharp = Get(level, "sharp");
                var sharpIndex = sharp.ValueKind == JsonValueKind.Array && sharp.GetArrayLength() > 0 ? ScalarNumber(sharp[0]) : -1;
                var sharpCap = sharp.ValueKind == JsonValueKind.Array && sharp.GetArrayLength() > 1 ? ScalarNumber(sharp[1]) : 0;
                var slots = Number(level, "slots");
                var sharpnessText = DescribeSharpness(sharpnessRows, sharpIndex, sharpCap);
                var details = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var propertyName in new[] { "phial", "shelling" })
                {
                    var value = Text(weapon, propertyName);
                    if (!string.IsNullOrWhiteSpace(value)) details[propertyName] = value;
                }
                var bow = Get(level, "bow");
                if (bow.ValueKind != JsonValueKind.Undefined) details["bow"] = bow.GetRawText();
                var gun = Get(level, "gun");
                if (gun.ValueKind != JsonValueKind.Undefined) details["gun"] = gun.GetRawText();
                var notes = string.Join(" · ", details.Where(x => x.Key is "phial" or "shelling").Select(x => $"{x.Key}: {x.Value}"));
                var rank = rarity <= 3 ? "Low" : rarity <= 7 ? "High" : "G";
                var row = Number(weapon, "row");
                var id = $"lookup-{classId}-{row}-lv{lv}";
                output.Add(new Weapon(id, name, className, rank, Number(level, "raw"), Number(level, "aff"), element,
                    Number(level, "ele"), sharpnessText,
                    slots, notes, WeaponUrl, "ROM-derived", classId, row, lv, rarity, Number(level, "defense"),
                    element2, Number(level, "ele2"), sharpIndex, sharpCap,
                    weapon.GetRawText()));
            }
        }
        if (classCount != 14) throw new InvalidDataException($"MHGU LookUp weapon class index had {classCount} classes; expected 14.");
        return output;
    }

    private static string DescribeSharpness(JsonElement rows, int index, int cap)
    {
        if (rows.ValueKind != JsonValueKind.Array || index < 0 || index >= rows.GetArrayLength()) return "Not applicable";
        var row = rows[index];
        if (row.ValueKind != JsonValueKind.Array) return "Not recorded";
        var colors = new[] { "Red", "Orange", "Yellow", "Green", "Blue", "White", "Purple" };
        var previous = 0;
        var parts = new List<string>();
        for (var i = 0; i < Math.Min(colors.Length, row.GetArrayLength()); i++)
        {
            var boundary = ScalarNumber(row[i]);
            var length = Math.Max(0, Math.Min(cap, boundary) - previous);
            if (length > 0) parts.Add($"{colors[i]} {length}");
            previous = boundary;
        }
        return parts.Count > 0 ? string.Join(" · ", parts) : "Not recorded";
    }

    private static List<Monster> ParseMonsters(JsonElement root)
    {
        var rows = Get(root, "monsters");
        if (rows.ValueKind != JsonValueKind.Array) throw new InvalidDataException("MHGU Monster Info hitzones.js is missing its monster array.");
        var output = new List<Monster>();
        foreach (var monster in rows.EnumerateArray())
        {
            var id = Text(monster, "id");
            var name = Text(monster, "name");
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name)) continue;
            var tables = new List<MonsterHitzoneTable>();
            var tableArray = Get(monster, "tables");
            if (tableArray.ValueKind == JsonValueKind.Array)
            {
                var tableIndex = 0;
                foreach (var table in tableArray.EnumerateArray())
                {
                    var parts = new List<MonsterHitzonePart>();
                    if (table.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var part in table.EnumerateArray())
                        {
                            if (part.ValueKind != JsonValueKind.Array || part.GetArrayLength() < 12) continue;
                            var partName = ScalarText(part[1]) ?? "";
                            parts.Add(new MonsterHitzonePart(ScalarNumber(part[0]), partName,
                                ScalarNumber(part[2]), ScalarNumber(part[3]), ScalarNumber(part[4]),
                                ScalarNumber(part[5]), ScalarNumber(part[6]), ScalarNumber(part[7]),
                                ScalarNumber(part[8]), ScalarNumber(part[9]), ScalarNumber(part[10]), ScalarNumber(part[11])));
                        }
                    }
                    if (parts.Count > 0) tables.Add(new MonsterHitzoneTable($"Table {++tableIndex}", parts));
                }
            }
            if (tables.Count == 0) continue;
            var first = tables[0].Parts;
            var bestElement = new[]
            {
                new { Name = "Fire", Value = first.Max(p => p.Fire) },
                new { Name = "Water", Value = first.Max(p => p.Water) },
                new { Name = "Ice", Value = first.Max(p => p.Ice) },
                new { Name = "Thunder", Value = first.Max(p => p.Thunder) },
                new { Name = "Dragon", Value = first.Max(p => p.Dragon) }
            }.OrderByDescending(x => x.Value).First();
            var bestRaw = first.Max(p => p.Cut);
            var weakness = bestElement.Value > 0 ? $"{bestElement.Name} (best listed hitzone {bestElement.Value}%)" : "No elemental hitzone recorded";
            var notes = "Hitzones are ROM-derived. Table labels beyond their numbered order are not verified; choose the intended body part/table before treating a matchup score as definitive. Status vulnerabilities are not included in this dataset.";
            output.Add(new Monster(name, notes, weakness, bestElement.Name, "Status vulnerabilities not included in source", "ROM-derived hitzone data; parallel table states are unlabeled",
                bestRaw, bestElement.Name, bestElement.Value, "", MonsterUrl, "ROM-derived", id,
                Get(monster, "large").ValueKind == JsonValueKind.True, Number(monster, "hp"), tables));
        }
        return output;
    }

    private static List<ArmorPiece> ParseArmor(JsonElement root, IReadOnlyDictionary<int, string> treeNames, JsonElement lookupArmor)
    {
        var output = new List<ArmorPiece>();
        var acquisitionByPiece = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (lookupArmor.ValueKind == JsonValueKind.Array)
        {
            foreach (var set in lookupArmor.EnumerateArray())
            {
                var zenny = Number(set, "zenny");
                var isEvent = Get(set, "event").ValueKind == JsonValueKind.True;
                var pieces = Get(set, "pieces");
                if (pieces.ValueKind != JsonValueKind.Array) continue;
                foreach (var lookupPiece in pieces.EnumerateArray())
                {
                    var pieceName = Text(lookupPiece, "name");
                    var pieceSlot = Text(lookupPiece, "slot");
                    var create = Get(lookupPiece, "create");
                    var materials = new List<string>();
                    if (create.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var material in create.EnumerateArray())
                        {
                            if (material.ValueKind != JsonValueKind.Array || material.GetArrayLength() < 2) continue;
                            var materialName = ScalarText(material[0]) ?? "";
                            var quantity = ScalarNumber(material[1]);
                            if (!string.IsNullOrWhiteSpace(materialName)) materials.Add($"{materialName} ×{quantity}");
                        }
                    }
                    var details = new List<string> { "Forge at the Smithy" };
                    if (zenny > 0) details.Add($"{zenny:N0} zenny");
                    if (materials.Count > 0) details.Add("Materials: " + string.Join(", ", materials));
                    if (isEvent) details.Add("Event equipment set; check its event quest availability.");
                    var key = $"{pieceSlot}|{pieceName}";
                    acquisitionByPiece[key] = string.Join(" · ", details);
                }
            }
        }
        if (root.ValueKind != JsonValueKind.Object) throw new InvalidDataException("armor.js did not contain the expected slot object.");
        var slots = new[] { "head", "chest", "arms", "waist", "legs" };
        foreach (var slot in slots)
        {
            var pieces = Get(root, slot);
            if (pieces.ValueKind != JsonValueKind.Object) throw new InvalidDataException($"armor.js is missing the {slot} armor map.");
            foreach (var property in pieces.EnumerateObject())
            {
                var a = property.Value;
                var id = property.Name;
                var name = Text(a, "n");
                if (string.IsNullOrWhiteSpace(name)) continue;
                var rarity = Number(a, "rar");
                var rank = rarity <= 3 ? "Low" : rarity <= 7 ? "High" : "G";
                var cls = Text(a, "cls");
                var hunterType = cls == "B" ? "Blademaster" : cls == "G" ? "Gunner" : "Both";
                var genderCode = Number(a, "gender");
                var gender = genderCode == 0 ? "Male" : genderCode == 1 ? "Female" : "Both";
                var lv = Get(a, "lv");
                var levels = lv.ValueKind == JsonValueKind.Array ? lv.EnumerateArray().Select(ScalarNumber).ToArray() : Array.Empty<int>();
                var maxLevel = Math.Clamp(Number(a, "maxLv"), 1, Math.Max(1, levels.Length));
                var defense = levels.Length > 0 ? levels[maxLevel - 1] : FirstNumber(Get(a, "def"));
                var res = Get(a, "res");
                var resist = res.ValueKind == JsonValueKind.Array ? res.EnumerateArray().Select(ScalarNumber).ToArray() : Array.Empty<int>();
                var points = ReadSkillPairs(Get(a, "sk"), treeNames);
                var primary = points.FirstOrDefault();
                var additional = points.Skip(1).GroupBy(x => x.Key, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(g => g.Key, g => g.Sum(x => x.Value), StringComparer.OrdinalIgnoreCase);
                var stableId = $"sb-{slot}-{id}";
                output.Add(new ArmorPiece(stableId, name, char.ToUpperInvariant(slot[0]) + slot[1..], rank, hunterType,
                    Number(a, "slots"), defense, Resist(resist, 0), Resist(resist, 1), Resist(resist, 2), Resist(resist, 3), Resist(resist, 4),
                    primary.Key ?? "", primary.Value,
                    "Imported from MHGU Set Builder catalog. Level-specific defense values are retained for progression filtering.",
                    additional.Count > 0 ? additional : null, Text(a, "set"), ArmorUrl, "Unverified", gender, acquisitionByPiece.GetValueOrDefault($"{char.ToUpperInvariant(slot[0]) + slot[1..]}|{name}", ""), rarity, levels.Take(maxLevel).ToArray(), maxLevel));
            }
        }
        return output;
    }

    private static List<SkillInfo> ParseSkills(IReadOnlyDictionary<int, string> treeNames, JsonElement active)
    {
        if (active.ValueKind != JsonValueKind.Object) throw new InvalidDataException("skills.js is missing activation ladders.");
        var output = new List<SkillInfo>();
        foreach (var tree in active.EnumerateObject())
        {
            if (!int.TryParse(tree.Name, out var treeId) || !treeNames.TryGetValue(treeId, out var treeName)) continue;
            if (tree.Value.ValueKind != JsonValueKind.Array) continue;
            var tiers = new List<SkillTier>();
            foreach (var rung in tree.Value.EnumerateArray())
            {
                if (rung.ValueKind != JsonValueKind.Array || rung.GetArrayLength() < 3) continue;
                var points = ScalarNumber(rung[0]);
                var name = ScalarText(rung[1]) ?? "";
                var description = ScalarText(rung[2]) ?? "";
                if (name.Length > 0) tiers.Add(new SkillTier(points, name, "Both", description));
            }
            if (tiers.Count == 0) continue;
            var positive = tiers.Where(x => x.Points > 0).OrderBy(x => x.Points).FirstOrDefault();
            var negative = tiers.Where(x => x.Points < 0).OrderBy(x => Math.Abs(x.Points)).FirstOrDefault();
            output.Add(new SkillInfo(treeName, positive?.Name ?? negative?.Name ?? "", positive?.Description ?? negative?.Description ?? "",
                "Armor skill", positive?.Points ?? Math.Abs(negative?.Points ?? 10), negative?.Name ?? "", ArmorUrl, "Unverified", tiers));
        }
        return output;
    }

    private static List<Decoration> ParseDecorations(JsonElement root, IReadOnlyDictionary<int, string> treeNames)
    {
        if (root.ValueKind != JsonValueKind.Object) throw new InvalidDataException("decos.js did not contain the expected decoration map.");
        var output = new List<Decoration>();
        foreach (var property in root.EnumerateObject())
        {
            var d = property.Value;
            var skills = ReadSkillPairs(Get(d, "sk"), treeNames);
            if (skills.Count == 0) throw new InvalidDataException($"Decoration {Text(d, "n")} has no resolvable skill points.");
            var first = skills[0];
            var second = skills.Skip(1).FirstOrDefault();
            output.Add(new Decoration(property.Name, Text(d, "n"), Number(d, "slots"), first.Key, first.Value,
                second.Key ?? "", second.Value, "Imported from MHGU Set Builder catalog.", ArmorUrl, "Unverified"));
        }
        return output;
    }

    private static Dictionary<string, Dictionary<string, int[]>> ParseCharmTiers(JsonElement root)
    {
        var tiers = Get(root, "tiers");
        if (tiers.ValueKind != JsonValueKind.Object) throw new InvalidDataException("charm.js is missing its charm roll tiers.");
        var result = new Dictionary<string, Dictionary<string, int[]>>(StringComparer.OrdinalIgnoreCase);
        foreach (var tier in tiers.EnumerateObject())
        {
            if (tier.Value.ValueKind != JsonValueKind.Object) continue;
            var rows = new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);
            foreach (var row in tier.Value.EnumerateObject())
            {
                if (row.Value.ValueKind != JsonValueKind.Array) continue;
                var values = row.Value.EnumerateArray().Select(ScalarNumber).ToArray();
                if (values.Length == 4) rows[row.Name] = values;
            }
            result[tier.Name] = rows;
        }
        return result;
    }

    private static Dictionary<string, string> ParseTalismanNames(JsonElement root)
    {
        var names = Get(root, "names");
        if (names.ValueKind != JsonValueKind.Object) throw new InvalidDataException("charm.js is missing talisman names.");
        return names.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.String)
            .ToDictionary(p => p.Name, p => p.Value.GetString() ?? "");
    }

    private static Dictionary<string, Dictionary<string, List<int[]>>> ParseSouls(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object) throw new InvalidDataException("souls.js did not contain the expected compound-skill map.");
        var result = new Dictionary<string, Dictionary<string, List<int[]>>>();
        foreach (var tree in root.EnumerateObject())
        {
            if (tree.Value.ValueKind != JsonValueKind.Object) continue;
            var tiers = new Dictionary<string, List<int[]>>();
            foreach (var tier in tree.Value.EnumerateObject())
            {
                if (tier.Value.ValueKind != JsonValueKind.Array) continue;
                var grants = new List<int[]>();
                foreach (var pair in tier.Value.EnumerateArray())
                    if (pair.ValueKind == JsonValueKind.Array && pair.GetArrayLength() >= 2)
                        grants.Add([ScalarNumber(pair[0]), ScalarNumber(pair[1])]);
                tiers[tier.Name] = grants;
            }
            result[tree.Name] = tiers;
        }
        return result;
    }

    private static List<KeyValuePair<string, int>> ReadSkillPairs(JsonElement array, IReadOnlyDictionary<int, string> treeNames)
    {
        var output = new List<KeyValuePair<string, int>>();
        if (array.ValueKind != JsonValueKind.Array) return output;
        foreach (var pair in array.EnumerateArray())
        {
            if (pair.ValueKind != JsonValueKind.Array || pair.GetArrayLength() < 2) continue;
            var id = ScalarNumber(pair[0]);
            var points = ScalarNumber(pair[1]);
            if (points != 0 && treeNames.TryGetValue(id, out var name)) output.Add(new KeyValuePair<string, int>(name, points));
        }
        return output;
    }

    private static List<T> MergeBy<T>(List<T> custom, List<T> imported, Func<T, string> key)
    {
        var keys = new HashSet<string>(custom.Select(key), StringComparer.OrdinalIgnoreCase);
        return custom.Concat(imported.Where(x => keys.Add(key(x)))).ToList();
    }

    private static JsonElement Get(JsonElement e, params string[] names)
    {
        if (e.ValueKind == JsonValueKind.Object)
            foreach (var p in e.EnumerateObject()) if (names.Any(n => p.Name.Equals(n, StringComparison.OrdinalIgnoreCase))) return p.Value;
        return default;
    }
    private static string Text(JsonElement e, params string[] names) => ScalarText(Get(e, names)) ?? "";
    private static int Number(JsonElement e, params string[] names) => ScalarNumber(Get(e, names));
    private static string? ScalarText(JsonElement e) => e.ValueKind switch { JsonValueKind.String => e.GetString(), JsonValueKind.Number => e.ToString(), _ => null };
    private static int ScalarNumber(JsonElement e) => e.ValueKind == JsonValueKind.Number && e.TryGetInt32(out var n) ? n : int.TryParse(ScalarText(e), out var v) ? v : 0;
    private static int FirstNumber(JsonElement array) => array.ValueKind == JsonValueKind.Array ? array.EnumerateArray().Select(ScalarNumber).FirstOrDefault() : ScalarNumber(array);
    private static int Resist(int[] values, int index) => values.Length > index ? values[index] : 0;
    private static async Task<string> ReadEntryAsync(ZipArchiveEntry entry)
    {
        await using var stream = entry.Open();
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await reader.ReadToEndAsync();
    }
}
public sealed record SyncOutcome(GameData Data, int ImportedArmor, int ImportedDecorations, int ImportedSkillTrees,
    int ImportedWeapons, int ImportedMonsters, int SourceFiles, int UpstreamRequests, string Commit, string StagingDir, string CacheDir);
public sealed class GameData
{
    public List<ArmorPiece> Armor { get; set; } = [];
    public List<Monster> Monsters { get; set; } = [];
    public List<WeaponLoadout> Loadouts { get; set; } = [];
    public List<SkillInfo> Skills { get; set; } = [];
    public List<Decoration> Decorations { get; set; } = [];
    public List<Talisman> Talismans { get; set; } = [];
    public List<Weapon> Weapons { get; set; } = [];
    public Dictionary<string, Dictionary<string, int[]>> CharmTiers { get; set; } = new();
    public Dictionary<string, int> SkillTreeIds { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> TalismanNames { get; set; } = new();
    public Dictionary<string, Dictionary<string, List<int[]>>> SoulSkills { get; set; } = new();
    public SyncMetadata Sync { get; set; } = new();
    public void Normalize() { Armor ??= []; Monsters ??= []; Loadouts ??= []; Skills ??= []; Decorations ??= []; Talismans ??= []; Weapons ??= []; CharmTiers ??= new(); SkillTreeIds ??= new(StringComparer.OrdinalIgnoreCase); TalismanNames ??= new(); SoulSkills ??= new(); Sync ??= new(); }
}
public sealed class SyncMetadata
{
    public string Source { get; set; } = "";
    public string Repository { get; set; } = "";
    public string Commit { get; set; } = "";
    public DateTimeOffset? LastSyncedUtc { get; set; }
    public int ImportedArmor { get; set; }
    public int ImportedDecorations { get; set; }
    public int ImportedSkillTrees { get; set; }
    public int ImportedWeapons { get; set; }
    public int ImportedMonsters { get; set; }
    public int SourceFiles { get; set; }
    public int UpstreamRequests { get; set; }
    public DateTimeOffset? LastAttemptUtc { get; set; }
    public string LastError { get; set; } = "";
}
public record ArmorPiece(string Id, string Name, string Slot, string Rank, string HunterType, int Slots, int Defense, int Fire, int Water, int Thunder, int Ice, int Dragon, string SkillTree, int Points, string Notes = "", Dictionary<string, int>? SkillPoints = null, string SetName = "", string Source = "", string Verification = "Unverified", string Gender = "Both", string Acquisition = "", int Rarity = 0, int[]? DefenseLevels = null, int MaxLevel = 0);
public record Monster(string Name, string Notes, string Weakness, string Element, string Status, string Confidence, int RawHitzone = 0, string ElementType = "", int ElementHitzone = 0, string BestStatus = "", string Source = "", string Verification = "Unverified", string Id = "", bool Large = true, int Hp = 0, List<MonsterHitzoneTable>? HitzoneTables = null);
public record MonsterHitzoneTable(string Label, List<MonsterHitzonePart> Parts);
public record MonsterHitzonePart(int Slot, string Name, int Cut, int Impact, int Shot, int Fire, int Water, int Ice, int Thunder, int Dragon, int Stun, int Exhaust);
public record WeaponLoadout(string Name, string WeaponType, string Target, string Weapon, string Notes, string[]? ArmorIds = null, string Archetype = "General", string? WeaponId = null, string? TalismanId = null, string[]? DecorationIds = null);
public record SkillInfo(string Tree, string Activation, string Effect, string Category, int ActivationPoints = 10, string NegativeEffect = "", string Source = "", string Verification = "Unverified", List<SkillTier>? Tiers = null);
public record SkillTier(int Points, string Name, string HunterType = "Both", string Description = "");
public record Decoration(string Id, string Name, int SlotCost, string SkillTree, int Points, string SkillTree2 = "", int Points2 = 0, string Notes = "", string Source = "", string Verification = "Unverified");
public record Talisman(string Id, string Name, int Slots, string SkillTree, int Points, string SkillTree2 = "", int Points2 = 0, string Notes = "", string Source = "", string Verification = "Unverified");
public record Weapon(string Id, string Name, string WeaponType, string Rank, int Raw, int Affinity, string Element, int ElementValue, string Sharpness, int Slots, string Notes = "", string Source = "", string Verification = "Unverified", string ClassId = "", int Row = 0, int Level = 0, int Rarity = 0, int Defense = 0, string Element2 = "", int Element2Value = 0, int SharpnessIndex = -1, int SharpnessCap = 0, string Details = "");
