using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using MilfTV.Data;

namespace MilfTV.Core.RemoteConfig;

/// <summary>Ligne d'historique telle qu'elle voyage (table watch).</summary>
public sealed class WatchRow
{
    public string Profile { get; set; } = "";
    public string Source { get; set; } = "";
    public string Key { get; set; } = "";
    public string Kind { get; set; } = "";
    public string ItemId { get; set; } = "";
    public string? ParentId { get; set; }
    public string Title { get; set; } = "";
    public string? Subtitle { get; set; }
    public string? Image { get; set; }
    public double Position { get; set; }
    public double Duration { get; set; }
    public bool Watched { get; set; }
    /// <summary>Dernière modification (secondes Unix).</summary>
    public long Updated { get; set; }

    [JsonIgnore] public string Id => Profile + "|" + Source + "|" + Key;

    public bool SameAs(WatchRow o) =>
        Updated == o.Updated && Watched == o.Watched && Math.Abs(Position - o.Position) < 0.5 && Math.Abs(Duration - o.Duration) < 0.5;
}

/// <summary>Élément de « Ma liste » (par profil) ou chaîne favorite (Profile vide, commune).</summary>
public sealed class ListRow
{
    public string Profile { get; set; } = "";
    public string Source { get; set; } = "";
    public string Key { get; set; } = "";
    public long Added { get; set; }

    [JsonIgnore] public string Id => Profile + "|" + Source + "|" + Key;
}

/// <summary>La configuration partagée entre les appareils : réglages communs (secrets en clair, le paquet entier étant
/// chiffré), avatars, historique, « Ma liste » et chaînes favorites. Les réglages propres à l'appareil (fenêtre, vidéo,
/// enregistrements, caches, mises à jour…) n'y figurent pas.</summary>
public sealed class ConfigSnapshot
{
    public const int CurrentFormat = 1;

    public int Format { get; set; } = CurrentFormat;
    public long Revision { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public JsonObject Settings { get; set; } = new();
    /// <summary>Images des avatars importés : nom de fichier → PNG en base64.</summary>
    public SortedDictionary<string, string> Avatars { get; set; } = new(StringComparer.Ordinal);
    public List<WatchRow> Watch { get; set; } = new();
    public List<ListRow> Watchlist { get; set; } = new();
    public List<ListRow> Favorites { get; set; } = new();

    /// <summary>Réglages partagés (noms des propriétés d'AppSettings). « TmdbKey » est la clé TMDB en clair.</summary>
    public static readonly string[] SharedKeys =
    {
        "Profiles", "Sources", "AskProfileAtStartup", "Language", "ThemeMode", "ColorTheme", "CustomThemes", "CleanNames", "TmdbKey",
        "ParentalPinHash", "AutoLockAdult", "ProtectSettings", "LockedCategories", "UnlockedCategories",
        "AudioLanguages", "SubtitleLanguages", "SubtitlesByDefault", "AutoPlayNextEpisode", "DefaultUserAgent",
    };

    /// <summary>Types des objets fusionnés champ par champ (les champs inconnus d'une version plus récente sont gardés).</summary>
    public static readonly IReadOnlyDictionary<string, Type> ItemTypes = new Dictionary<string, Type>
    {
        ["Profiles"] = typeof(UserProfile),
        ["Sources"] = typeof(SourceConfig),
    };

    public ConfigSnapshot Clone() => JsonSerializer.Deserialize<ConfigSnapshot>(JsonSerializer.SerializeToUtf8Bytes(this, SnapshotJson.Options), SnapshotJson.Options)!;

    /// <summary>Même contenu (hors révision et auteur) : rien à écrire.</summary>
    public bool SameContent(ConfigSnapshot o) =>
        JsonNode.DeepEquals(Settings, o.Settings)
        && Avatars.Count == o.Avatars.Count && Avatars.All(kv => o.Avatars.TryGetValue(kv.Key, out var v) && v == kv.Value)
        && SameRows(Watch, o.Watch, (a, b) => a.SameAs(b) && a.Title == b.Title && a.Subtitle == b.Subtitle && a.Image == b.Image)
        && SameRows(Watchlist, o.Watchlist, (_, _) => true)
        && SameRows(Favorites, o.Favorites, (_, _) => true);

    /// <summary>Même historique, même « Ma liste », mêmes favoris (titres et images compris).</summary>
    public bool SameUserData(ConfigSnapshot o) =>
        SameRows(Watch, o.Watch, (a, b) => a.SameAs(b) && a.Title == b.Title && a.Subtitle == b.Subtitle && a.Image == b.Image)
        && SameRows(Watchlist, o.Watchlist, (_, _) => true)
        && SameRows(Favorites, o.Favorites, (_, _) => true);

    /// <summary>Mêmes réglages partagés connus de cette version et mêmes avatars.</summary>
    public bool SameSettings(ConfigSnapshot o) =>
        SharedKeys.All(k => JsonNode.DeepEquals(KnownOnly(Settings[k], SharedKeyType(k)), KnownOnly(o.Settings[k], SharedKeyType(k))))
        && Avatars.Count == o.Avatars.Count && Avatars.All(kv => o.Avatars.TryGetValue(kv.Key, out var v) && v == kv.Value);

    /// <summary>Journal : parties qui diffèrent (noms des réglages, nombre de lignes), sans aucune valeur.</summary>
    public string DescribeDifferences(ConfigSnapshot o)
    {
        var parts = new List<string>();
        var keys = Settings.Select(p => p.Key).Union(o.Settings.Select(p => p.Key)).Where(k => !JsonNode.DeepEquals(Settings[k], o.Settings[k])).ToList();
        if (keys.Count > 0) parts.Add("réglages : " + string.Join(", ", keys));
        if (!(Avatars.Count == o.Avatars.Count && Avatars.All(kv => o.Avatars.TryGetValue(kv.Key, out var v) && v == kv.Value))) parts.Add("avatars");
        if (!SameRows(Watch, o.Watch, (a, b) => a.SameAs(b) && a.Title == b.Title && a.Subtitle == b.Subtitle && a.Image == b.Image)) parts.Add($"historique ({Watch.Count}/{o.Watch.Count})");
        if (!SameRows(Watchlist, o.Watchlist, (_, _) => true)) parts.Add($"Ma liste ({Watchlist.Count}/{o.Watchlist.Count})");
        if (!SameRows(Favorites, o.Favorites, (_, _) => true)) parts.Add($"favoris ({Favorites.Count}/{o.Favorites.Count})");
        return parts.Count == 0 ? "aucune" : string.Join(" ; ", parts);
    }

    private static bool SameRows<T>(List<T> a, List<T> b, Func<T, T, bool> same) where T : class
    {
        if (a.Count != b.Count) return false;
        var map = b.ToDictionary(Id);
        return a.All(x => map.TryGetValue(Id(x), out var y) && same(x, y));
    }

    internal static string Id<T>(T row) => row switch { WatchRow w => w.Id, ListRow l => l.Id, _ => "" };

    // ───────────── Réglages : local ↔ partagé ─────────────

    /// <summary>Champs d'une source propres à chaque appareil (dates de son propre cache) : jamais partagés.</summary>
    private static readonly string[] DeviceSourceFields = { "LastCatalogRefresh", "LastEpgRefresh" };

    private static IEnumerable<JsonObject> SourcesOf(JsonObject settings) =>
        (settings["Sources"] as JsonArray)?.OfType<JsonObject>() ?? Enumerable.Empty<JsonObject>();

    /// <summary>Extrait les réglages partagés d'un settings.json (secrets déchiffrés pour ce compte Windows).</summary>
    public static JsonObject SharedFromLocal(string settingsJson)
    {
        var all = JsonNode.Parse(string.IsNullOrWhiteSpace(settingsJson) ? "{}" : settingsJson)!.AsObject();
        var shared = new JsonObject();
        foreach (var k in SharedKeys)
            if (k != "TmdbKey" && all[k] is { } v) shared[k] = v.DeepClone();
        if (all["TmdbKeyProtected"]?.GetValue<string>() is { Length: > 0 } tk && Secret.Unprotect(tk) is { Length: > 0 } tmdb)
            shared["TmdbKey"] = tmdb;
        foreach (var src in SourcesOf(shared))
        {
            foreach (var f in DeviceSourceFields) src.Remove(f);
            if (src["PasswordProtected"]?.GetValue<string>() is not { Length: > 0 } p) continue;
            src.Remove("PasswordProtected");
            if (Secret.Unprotect(p) is { Length: > 0 } pw) src["Password"] = pw;
            else Log.Warn("Configuration distante : mot de passe d'une source illisible sur ce compte, non partagé");
        }
        return shared;
    }

    /// <summary>Recopie les réglages partagés dans un settings.json local (secrets rechiffrés pour ce compte Windows) ;
    /// les réglages propres à l'appareil restent tels quels.</summary>
    public static string ApplySharedToLocal(string? localSettingsJson, JsonObject shared)
    {
        var all = JsonNode.Parse(string.IsNullOrWhiteSpace(localSettingsJson) ? "{}" : localSettingsJson)!.AsObject();
        // Dates du cache de cet appareil, gardées pour les sources qu'il connaît déjà.
        var deviceFields = SourcesOf(all).Where(s => s["Id"] is not null).GroupBy(s => s["Id"]!.ToString())
            .ToDictionary(g => g.Key, g => DeviceSourceFields.Where(f => g.First()[f] is not null).ToDictionary(f => f, f => g.First()[f]!.DeepClone()));
        foreach (var k in SharedKeys)
        {
            if (k == "TmdbKey")
            {
                if (shared["TmdbKey"]?.GetValue<string>() is { Length: > 0 } t) all["TmdbKeyProtected"] = Secret.Protect(t);
                else all.Remove("TmdbKeyProtected");
                continue;
            }
            if (shared[k] is { } v) all[k] = v.DeepClone();
            else all.Remove(k);
        }
        foreach (var src in SourcesOf(all))
        {
            if (src["Id"]?.ToString() is { } id && deviceFields.TryGetValue(id, out var keep))
                foreach (var (f, v) in keep) src[f] = v.DeepClone();
            var pw = src["Password"]?.GetValue<string>();
            src.Remove("Password");
            if (!string.IsNullOrEmpty(pw)) src["PasswordProtected"] = Secret.Protect(pw);
            else src.Remove("PasswordProtected");
        }
        var json = all.ToJsonString(Json.Indented);
        // Contrôle : les réglages doivent se relire.
        _ = JsonSerializer.Deserialize<AppSettings>(json, Json.Options) ?? throw new InvalidDataException("settings");
        return json;
    }

    /// <summary>Avatars importés utilisés par les profils des réglages partagés.</summary>
    public static IEnumerable<string> AvatarFiles(JsonObject shared) =>
        ((shared["Profiles"] as JsonArray)?.OfType<JsonObject>() ?? Enumerable.Empty<JsonObject>())
        .Select(p => p["Avatar"]?.GetValue<string>())
        .Where(a => a is { Length: > 5 } && a.StartsWith("file:", StringComparison.Ordinal))
        .Select(a => Path.GetFileName(a![5..]))
        .Where(n => n.Length > 0)
        .Distinct(StringComparer.OrdinalIgnoreCase);

    // ───────────── Champs connus d'un type (fusion champ par champ) ─────────────

    private static readonly Dictionary<Type, Dictionary<string, Type>> KnownCache = new();

    /// <summary>Propriétés enregistrées d'un type (celles qu'une version connaît), avec leur type.</summary>
    public static Dictionary<string, Type> KnownFields(Type t)
    {
        lock (KnownCache)
        {
            if (KnownCache.TryGetValue(t, out var known)) return known;
            known = t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.CanWrite && p.GetCustomAttribute<JsonIgnoreAttribute>() is null)
                .ToDictionary(p => p.Name, p => p.PropertyType);
            // Mot de passe en clair des sources : il remplace PasswordProtected dans la configuration partagée.
            if (t == typeof(SourceConfig))
            {
                known.Remove("PasswordProtected");
                known["Password"] = typeof(string);
                foreach (var f in DeviceSourceFields) known.Remove(f);
            }
            KnownCache[t] = known;
            return known;
        }
    }

    private static Type SharedKeyType(string key) =>
        key == "TmdbKey" ? typeof(string) : typeof(AppSettings).GetProperty(key)?.PropertyType ?? typeof(object);

    /// <summary>Ce que cette version sait lire d'un réglage : les champs inconnus (version plus récente, champs propres
    /// à l'appareil) sont ignorés, pour ne pas annoncer sans fin des « réglages au prochain démarrage » qu'elle ne
    /// peut pas appliquer.</summary>
    internal static JsonNode? KnownOnly(JsonNode? node, Type type)
    {
        switch (node)
        {
            case JsonObject obj when IsNestedObject(type):
                var known = KnownFields(type);
                var r = new JsonObject();
                foreach (var (k, v) in obj)
                    if (known.TryGetValue(k, out var ft)) r[k] = KnownOnly(v, ft);
                return r;
            case JsonArray arr when type.IsGenericType && type.GetGenericArguments() is [var et] && IsNestedObject(et):
                return new JsonArray(arr.Select(x => KnownOnly(x, et)).ToArray());
            default:
                return node?.DeepClone();
        }
    }

    /// <summary>Objet dont les champs sont fusionnés un par un (préférences d'un profil…).</summary>
    public static bool IsNestedObject(Type t) => t.IsClass && t != typeof(string) && !typeof(System.Collections.IEnumerable).IsAssignableFrom(t);
}

/// <summary>Options JSON du paquet partagé (stables d'une version à l'autre).</summary>
internal static class SnapshotJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
    };
}
