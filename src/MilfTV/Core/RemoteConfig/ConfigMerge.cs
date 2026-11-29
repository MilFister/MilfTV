using System.Text.Json.Nodes;

namespace MilfTV.Core.RemoteConfig;

/// <summary>Fusion à trois voies de la configuration partagée : « base » (dernier état commun synchronisé), « local »
/// (cet appareil) et « distant ». Ce qu'un seul côté a changé depuis la base est gardé ; si les deux ont changé la
/// même chose, la version distante fait foi. L'historique garde l'entrée la plus récente de chaque élément ; les listes
/// gardent ajouts et retraits faits des deux côtés. Les champs inconnus de cette version (ajoutés par une version plus
/// récente sur un autre appareil) sont conservés.</summary>
public static class ConfigMerge
{
    public static ConfigSnapshot Merge(ConfigSnapshot? @base, ConfigSnapshot local, ConfigSnapshot remote)
    {
        var merged = new ConfigSnapshot
        {
            Revision = remote.Revision,
            UpdatedAt = remote.UpdatedAt,
            UpdatedBy = remote.UpdatedBy,
            // Point de départ : les réglages distants, champs inconnus compris.
            Settings = (JsonObject)remote.Settings.DeepClone(),
        };

        foreach (var key in ConfigSnapshot.SharedKeys)
        {
            var l = local.Settings[key];
            var b = @base?.Settings[key];
            var r = remote.Settings[key];
            JsonNode? value;
            if (ConfigSnapshot.ItemTypes.TryGetValue(key, out var itemType))
                value = MergeById(l as JsonArray, b as JsonArray, r as JsonArray, itemType, @base is null);
            else
                value = Merge3(l, b, r, @base is null);
            Set(merged.Settings, key, value);
        }

        merged.Watch = MergeWatch(@base?.Watch, local.Watch, remote.Watch);
        merged.Watchlist = MergeSet(@base?.Watchlist, local.Watchlist, remote.Watchlist);
        merged.Favorites = MergeSet(@base?.Favorites, local.Favorites, remote.Favorites);

        // Avatars : ceux des profils fusionnés, image locale ou distante.
        foreach (var name in ConfigSnapshot.AvatarFiles(merged.Settings))
        {
            if (local.Avatars.TryGetValue(name, out var img) || remote.Avatars.TryGetValue(name, out img))
                merged.Avatars[name] = img;
        }
        return merged;
    }

    /// <summary>Valeur simple : le côté qui a changé depuis la base l'emporte ; sinon (ou sans base) la distante.</summary>
    private static JsonNode? Merge3(JsonNode? l, JsonNode? b, JsonNode? r, bool noBase)
    {
        if (noBase) return Clone(r);
        if (JsonNode.DeepEquals(l, b)) return Clone(r);
        if (JsonNode.DeepEquals(r, b)) return Clone(l);
        return Clone(r);
    }

    /// <summary>Profils, sources : fusion élément par élément (identifiant « Id »), puis champ par champ.</summary>
    private static JsonArray MergeById(JsonArray? local, JsonArray? @base, JsonArray? remote, Type itemType, bool noBase)
    {
        static Dictionary<string, JsonObject> Index(JsonArray? a) =>
            (a?.OfType<JsonObject>() ?? Enumerable.Empty<JsonObject>())
            .Where(o => o["Id"]?.GetValue<string>() is { Length: > 0 })
            .GroupBy(o => o["Id"]!.GetValue<string>())
            .ToDictionary(g => g.Key, g => g.First());

        var l = Index(local);
        var b = Index(@base);
        var r = Index(remote);
        // Ordre : celui de la version distante, puis les ajouts locaux.
        var order = (remote?.OfType<JsonObject>() ?? Enumerable.Empty<JsonObject>()).Select(o => o["Id"]?.GetValue<string>())
            .Concat((local?.OfType<JsonObject>() ?? Enumerable.Empty<JsonObject>()).Select(o => o["Id"]?.GetValue<string>()))
            .Where(id => id is { Length: > 0 }).Select(id => id!).Distinct().ToList();

        var result = new JsonArray();
        foreach (var id in order)
        {
            l.TryGetValue(id, out var lo);
            b.TryGetValue(id, out var bo);
            r.TryGetValue(id, out var ro);
            JsonObject? keep;
            if (lo is not null && ro is not null)
            {
                if (noBase || bo is null) keep = SameKnown(lo, ro, itemType) ? Clone(ro) : MergeObject(lo, null, ro, itemType);
                else keep = MergeObject(lo, bo, ro, itemType);
            }
            else if (lo is not null)
            {
                // Absent à distance : supprimé là-bas si rien n'a changé ici depuis la base ; sinon (nouveau ou modifié) gardé.
                keep = bo is not null && SameKnown(lo, bo, itemType) ? null : Overlay(bo, lo, itemType);
            }
            else
            {
                // Absent ici : supprimé ici si rien n'a changé là-bas depuis la base ; sinon gardé.
                keep = bo is not null && ro is not null && SameKnown(ro, bo, itemType) ? null : Clone(ro);
            }
            if (keep is not null) result.Add(keep);
        }
        return result;
    }

    /// <summary>Un objet présent des deux côtés : champ par champ (objets imbriqués compris).</summary>
    private static JsonObject MergeObject(JsonObject l, JsonObject? b, JsonObject r, Type type)
    {
        var result = (JsonObject)r.DeepClone();
        foreach (var (field, fieldType) in ConfigSnapshot.KnownFields(type))
        {
            var lv = l[field];
            var bv = b?[field];
            var rv = r[field];
            JsonNode? value;
            if (ConfigSnapshot.IsNestedObject(fieldType) && lv is JsonObject lo && rv is JsonObject ro)
                value = MergeObject(lo, bv as JsonObject, ro, fieldType);
            else if (b is null)
                value = Clone(rv); // pas d'ancêtre commun : la version distante fait foi
            else
                value = JsonNode.DeepEquals(lv, bv) ? Clone(rv) : JsonNode.DeepEquals(rv, bv) ? Clone(lv) : Clone(rv);
            Set(result, field, value);
        }
        return result;
    }

    /// <summary>Champs connus égaux (les champs inconnus de cette version ne comptent pas).</summary>
    private static bool SameKnown(JsonObject a, JsonObject b, Type type)
    {
        foreach (var (field, fieldType) in ConfigSnapshot.KnownFields(type))
        {
            if (ConfigSnapshot.IsNestedObject(fieldType) && a[field] is JsonObject ao && b[field] is JsonObject bo)
            {
                if (!SameKnown(ao, bo, fieldType)) return false;
            }
            else if (!JsonNode.DeepEquals(a[field], b[field])) return false;
        }
        return true;
    }

    /// <summary>Champs connus de l'objet local posés sur l'objet de base (qui garde les champs inconnus).</summary>
    private static JsonObject Overlay(JsonObject? @base, JsonObject local, Type type)
    {
        var result = (JsonObject?)@base?.DeepClone() ?? new JsonObject();
        foreach (var (field, fieldType) in ConfigSnapshot.KnownFields(type))
        {
            if (ConfigSnapshot.IsNestedObject(fieldType) && local[field] is JsonObject lo)
                Set(result, field, Overlay(result[field] as JsonObject, lo, fieldType));
            else
                Set(result, field, Clone(local[field]));
        }
        return result;
    }

    /// <summary>Historique : l'entrée la plus récente de chaque élément ; un effacement d'un côté est suivi si l'autre
    /// côté n'a pas modifié l'entrée depuis la base.</summary>
    private static List<WatchRow> MergeWatch(List<WatchRow>? @base, List<WatchRow> local, List<WatchRow> remote)
    {
        var b = (@base ?? new()).GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First());
        var l = local.GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First());
        var r = remote.GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First());
        var result = new List<WatchRow>();
        foreach (var id in l.Keys.Union(r.Keys))
        {
            l.TryGetValue(id, out var lo);
            r.TryGetValue(id, out var ro);
            b.TryGetValue(id, out var bo);
            WatchRow? keep;
            if (lo is not null && ro is not null) keep = lo.Updated > ro.Updated ? lo : ro;
            else if (lo is not null) keep = bo is not null && lo.SameAs(bo) ? null : lo;
            else keep = bo is not null && ro!.SameAs(bo) ? null : ro;
            if (keep is not null) result.Add(keep);
        }
        return result.OrderBy(x => x.Id, StringComparer.Ordinal).ToList();
    }

    /// <summary>« Ma liste », favoris : ajouts et retraits des deux côtés.</summary>
    private static List<ListRow> MergeSet(List<ListRow>? @base, List<ListRow> local, List<ListRow> remote)
    {
        var b = (@base ?? new()).Select(x => x.Id).ToHashSet();
        var l = local.GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First());
        var r = remote.GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First());
        var result = new List<ListRow>();
        foreach (var id in l.Keys.Union(r.Keys))
        {
            var inL = l.TryGetValue(id, out var lo);
            var inR = r.TryGetValue(id, out var ro);
            var inB = b.Contains(id);
            // Présent des deux côtés, ou ajouté d'un côté depuis la base (un retrait d'un côté l'emporte sinon).
            if ((inL && inR) || (inL && !inB) || (inR && !inB)) result.Add(ro ?? lo!);
        }
        return result.OrderBy(x => x.Id, StringComparer.Ordinal).ToList();
    }

    private static T? Clone<T>(T? node) where T : JsonNode => (T?)node?.DeepClone();

    private static void Set(JsonObject o, string key, JsonNode? value)
    {
        if (value is null) o.Remove(key);
        else o[key] = value;
    }
}
