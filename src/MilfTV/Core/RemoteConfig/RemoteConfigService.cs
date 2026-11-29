using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MilfTV.Data;
using MilfTV.Localization;

namespace MilfTV.Core.RemoteConfig;

/// <summary>En-tête de la configuration distante (fichier en clair) : de quoi vérifier un mot de passe et le
/// transformer en clé. Il ne contient aucune donnée de l'utilisateur.</summary>
public sealed class RemoteHeader
{
    public int Format { get; set; } = 1;
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public DateTimeOffset Created { get; set; }
    public string? CreatedBy { get; set; }
    public string Kdf { get; set; } = "PBKDF2-SHA256";
    public int Iterations { get; set; } = 600_000;
    public string Salt { get; set; } = "";
    /// <summary>Témoin chiffré avec la clé : un mot de passe juste le déchiffre.</summary>
    public string Check { get; set; } = "";
    /// <summary>Saisie du mot de passe : launch (à chaque ouverture), device (une fois par appareil), days7, days30.</summary>
    public string PasswordPolicy { get; set; } = RemoteConfigService.PolicyLaunch;
}

/// <summary>Lien de cet appareil vers une configuration distante (fichier local ; secrets chiffrés pour ce compte).</summary>
public sealed class RemoteLink
{
    public RemoteStoreKind Kind { get; set; }
    public string Location { get; set; } = "";
    public string? UserName { get; set; }
    public string? StoragePasswordProtected { get; set; }
    public bool AllowInvalidCertificate { get; set; }
    /// <summary>SFTP : clé privée de connexion (facultative), chiffrée pour ce compte.</summary>
    public string? StorageKeyProtected { get; set; }
    /// <summary>SFTP : identité du serveur relevée à la première connexion, exigée ensuite.</summary>
    public string? ServerKey { get; set; }
    /// <summary>Copie de l'en-tête : vérifier le mot de passe même hors connexion.</summary>
    public RemoteHeader Header { get; set; } = new();
    /// <summary>Clé mémorisée sur cet appareil (selon la fréquence choisie), chiffrée pour ce compte.</summary>
    public string? KeyProtected { get; set; }
    public DateTimeOffset? KeyValidUntil { get; set; }
    /// <summary>Configuration rejointe : à adopter au prochain démarrage (avant la lecture des réglages).</summary>
    public bool AdoptPending { get; set; }
    public DateTimeOffset? LastSync { get; set; }
    /// <summary>Plus haute révision acceptée : une révision inférieure (ancienne copie remise dans le stockage par quelqu'un
    /// qui n'a pas le mot de passe, son chiffrement restant valide) est refusée.</summary>
    public long HighestRevision { get; set; }
    public string? LastError { get; set; }
}

public enum RemoteState { Off, Locked, Syncing, Synced, Offline, Error }

/// <summary>Configuration distante : la configuration partagée (sources, profils, préférences, contrôle parental,
/// historique, listes) est gardée, chiffrée de bout en bout avec le mot de passe de la configuration, sur un stockage
/// choisi par l'utilisateur. La configuration locale en est la copie de travail : MilfTV s'en sert normalement, et
/// hors connexion. Chaque synchronisation fusionne les deux (<see cref="ConfigMerge"/>).
/// Réglages et avatars venus d'un autre appareil s'appliquent au démarrage ; historique et listes tout de suite.</summary>
public static class RemoteConfigService
{
    public const string PolicyLaunch = "launch";
    public const string PolicyDevice = "device";
    public const string PolicyDays7 = "days7";
    public const string PolicyDays30 = "days30";
    public static readonly string[] Policies = { PolicyLaunch, PolicyDevice, PolicyDays7, PolicyDays30 };

    public const string HeaderName = "milftv-config.json";
    public const string PayloadName = "milftv-config.bin";
    private static readonly byte[] PayloadMagic = "MTVC1"u8.ToArray();
    private static readonly byte[] CheckText = "MilfTV remote configuration"u8.ToArray();
    private static readonly byte[] DpapiEntropy = "MilfTV.RemoteConfig.v1"u8.ToArray();
    private const int SupportedFormat = 1;
    private const int MinPasswordLength = 8;

    private static string Folder => AppPaths.Ensure(Path.Combine(AppPaths.Local, "remote-config"));
    private static string LinkFile => Path.Combine(Folder, "link.json");
    private static string BaseFile => Path.Combine(Folder, "base.bin");
    private static string AdoptFile => Path.Combine(Folder, "adopt.bin");

    private static readonly SemaphoreSlim SyncGate = new(1, 1);
    private static byte[]? _key;
    private static Timer? _timer;

    public static RemoteLink? Link { get; private set; }
    public static bool IsActive => Link is not null;
    public static RemoteState State { get; private set; } = RemoteState.Off;

    /// <summary>Le mot de passe doit être saisi avant d'utiliser la configuration (fréquence choisie à la création).</summary>
    public static bool NeedsPassword => Link is not null && _key is null;

    public static int PasswordMinLength => MinPasswordLength;

    /// <summary>État, date de synchronisation ou erreur modifiés (n'importe quel fil).</summary>
    public static event Action? Changed;

    /// <summary>Des réglages ou des avatars venus d'un autre appareil attendent le prochain démarrage.</summary>
    public static event Action? RemoteSettingsChanged;

    /// <summary>Historique, « Ma liste » ou favoris réécrits en base par une synchronisation pendant l'utilisation (venus
    /// d'un autre appareil) : l'appli doit relire ce qu'elle garde en mémoire. Levé hors du fil de l'interface.</summary>
    public static event Action? SharedDataChanged;

    public static string DeviceName => Environment.MachineName;

    /// <summary>Des réglages d'un autre appareil seront appliqués au prochain démarrage.</summary>
    public static bool RestartPending { get; private set; }

    // ───────────── Démarrage ─────────────

    /// <summary>Démarrage, avant l'ouverture des fenêtres : configuration rejointe à adopter, puis synchronisation
    /// rapide si la clé est mémorisée sur cet appareil (au plus quelques secondes ; sinon la copie locale sert).
    /// Rend vrai si une configuration distante est active (les réglages sont alors à relire).</summary>
    public static bool Startup()
    {
        try
        {
            Link = LoadLink();
            if (Link is null) return false;
            if (Link.AdoptPending) ApplyAdopt();
            _key = CachedKey();
            if (_key is null)
            {
                SetState(RemoteState.Locked);
                return true;
            }
            RunStartupSync(TimeSpan.FromSeconds(5));
        }
        catch (Exception ex)
        {
            Log.Error("Configuration distante au démarrage", ex);
            SetState(RemoteState.Error, ex.Message);
        }
        return Link is not null;
    }

    private static void RunStartupSync(TimeSpan timeout)
    {
        // Pas de « using » : hors délai, la synchronisation continue en arrière-plan avec ce jeton.
        var cts = new CancellationTokenSource(timeout);
        try
        {
            var task = Task.Run(() => SyncCoreAsync(startup: true, settingsJson: null, cts.Token));
            if (!task.Wait(timeout + TimeSpan.FromSeconds(1)))
            {
                _startupOver = true;
                Fail(new TimeoutException(Loc.T("Remote.ErrTimeout")));
            }
        }
        catch (Exception ex)
        {
            var e = ex is AggregateException a ? a.GetBaseException() : ex;
            Fail(e is OperationCanceledException ? new TimeoutException(Loc.T("Remote.ErrTimeout")) : e);
        }
    }

    /// <summary>Les réglages ont été lus par MilfTV : plus aucune synchronisation ne les réécrit avant le redémarrage.</summary>
    private static volatile bool _startupOver;

    /// <summary>Fenêtre du mot de passe, avant l'ouverture de MilfTV : vérifie le mot de passe (en-tête distant si le
    /// stockage répond, copie locale sinon), mémorise la clé selon la fréquence choisie, puis synchronise.</summary>
    public static async Task<bool> UnlockAsync(string password)
    {
        if (Link is null) return true;
        var header = Link.Header;
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(6));
            var headerStore = CreateStore(Link);
            using (headerStore as IDisposable)
                if (await headerStore.ReadAsync(HeaderName, cts.Token).ConfigureAwait(false) is { } hf)
                {
                    // Même configuration : sel, itérations, témoin et règle du mot de passe ne changent jamais après la
                    // création ; la copie locale (protégée sur l'appareil) fait foi. L'en-tête distant n'est pas authentifié :
                    // qui peut écrire dans le stockage pouvait assouplir la règle (clé mémorisée sans limite) ou fixer un
                    // nombre d'itérations démesuré.
                    var remoteHeader = ParseHeader(hf.Data);
                    header = remoteHeader.Id == Link.Header.Id ? Link.Header : remoteHeader;
                }
        }
        catch (Exception ex) { Log.Warn("Configuration distante injoignable (mot de passe vérifié sur la copie locale) : " + ex.Message); }
        var key = await Task.Run(() => DeriveKey(password, header)).ConfigureAwait(false);
        if (!VerifyKey(key, header)) return false;
        _key = key;
        Link.Header = header;
        RememberKey(key);
        SaveLink();
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            await SyncCoreAsync(startup: true, settingsJson: null, cts.Token).ConfigureAwait(false);
        }
        catch (Exception ex) { Fail(ex is OperationCanceledException ? new TimeoutException(Loc.T("Remote.ErrTimeout")) : ex); }
        return true;
    }

    /// <summary>App : les réglages vont être lus (fenêtre principale) ; les synchronisations suivantes les laissent
    /// pour le prochain démarrage.</summary>
    public static void MarkStartupOver() => _startupOver = true;

    /// <summary>Synchronisations régulières pendant l'utilisation (et nouvel essai si le démarrage était hors connexion).</summary>
    public static void StartBackground()
    {
        if (Link is null) return;
        _timer?.Dispose();
        _timer = new Timer(_ => _ = SyncAsync(), null, TimeSpan.FromSeconds(State == RemoteState.Synced ? 180 : 20), TimeSpan.FromMinutes(3));
    }

    // ───────────── Synchronisation ─────────────

    /// <summary>Synchronisation pendant l'utilisation (les réglages sont lus sur le fil de l'interface).</summary>
    public static async Task<bool> SyncAsync()
    {
        if (Link is null || _key is null || Link.AdoptPending) return false;
        string json;
        try
        {
            json = Avalonia.Application.Current is null
                ? JsonSerializer.Serialize(SettingsStore.Current, Json.Options)
                : await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() => JsonSerializer.Serialize(SettingsStore.Current, Json.Options));
        }
        catch (Exception ex)
        {
            Log.Warn("Configuration distante : réglages illisibles : " + ex.Message);
            return false;
        }
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        try
        {
            await SyncCoreAsync(startup: false, json, cts.Token).ConfigureAwait(false);
            return true;
        }
        catch (Exception ex)
        {
            Fail(ex is OperationCanceledException ? new TimeoutException(Loc.T("Remote.ErrTimeout")) : ex);
            return false;
        }
    }

    /// <summary>À la fermeture : envoie les dernières modifications (quelques secondes au plus).</summary>
    public static void SyncOnExit()
    {
        _timer?.Dispose();
        if (Link is null || _key is null || Link.AdoptPending) return;
        try
        {
            var json = JsonSerializer.Serialize(SettingsStore.Current, Json.Options);
            // Rien de nouveau sur cet appareil depuis la dernière synchronisation : fermeture immédiate.
            if (LoadBase() is { } b && ExportLocal(json).SameContent(b)) return;
            // Stockage déjà injoignable : on n'attend pas longtemps (la prochaine ouverture enverra les modifications).
            var wait = State == RemoteState.Offline ? TimeSpan.FromSeconds(1.5) : TimeSpan.FromSeconds(4);
            using var cts = new CancellationTokenSource(wait);
            Task.Run(() => SyncCoreAsync(startup: false, json, cts.Token)).Wait(wait + TimeSpan.FromSeconds(1));
        }
        catch (Exception ex) { Log.Warn("Configuration distante à la fermeture : " + (ex.GetBaseException().Message)); }
    }

    private static async Task SyncCoreAsync(bool startup, string? settingsJson, CancellationToken ct)
    {
        if (Link is not { } link || _key is not { } key) return;
        await SyncGate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            SetState(RemoteState.Syncing);
            var store = CreateStore(link);
            using var storeLease = store as IDisposable;
            for (var attempt = 0; attempt < 3; attempt++)
            {
                var file = await store.ReadAsync(PayloadName, ct).ConfigureAwait(false);
                // Fichier absent : recréé depuis cet appareil seulement si la configuration est bien là (en-tête
                // présent, même configuration) ; sinon mauvais emplacement, stockage vidé ou autre configuration.
                if (file is null)
                {
                    await EnsureSameConfigurationAsync(store, link, ct).ConfigureAwait(false);
                    // Peut-être un autre appareil en train de le remplacer (FTP : suppression puis renommage) : on relit une fois.
                    await Task.Delay(1500, ct).ConfigureAwait(false);
                    file = await store.ReadAsync(PayloadName, ct).ConfigureAwait(false);
                }
                var remote = file is null ? null : DecryptSnapshot(file.Data, key, link.Header.Id);
                if (remote is not null && remote.Revision < link.HighestRevision)
                    throw new InvalidDataException(Loc.T("Remote.ErrRollback", remote.Revision, link.HighestRevision));
                var local = ExportLocal(settingsJson);
                var @base = LoadBase();
                // Fichier absent (supprimé ?) : recréé depuis cet appareil.
                var merged = remote is null ? local.Clone() : ConfigMerge.Merge(@base, local, remote);
                if (remote is null || !merged.SameContent(remote))
                {
                    merged.Revision = Math.Max(remote?.Revision ?? 0, link.HighestRevision) + 1;
                    merged.UpdatedAt = DateTimeOffset.Now;
                    merged.UpdatedBy = DeviceName;
                    if (remote is not null) Log.Info("Configuration distante : envoi des modifications (" + merged.DescribeDifferences(remote) + ")");
                    // Modifié par un autre appareil depuis la lecture : on recommence avec sa version.
                    if (await store.VersionAsync(PayloadName, ct).ConfigureAwait(false) != file?.Version) continue;
                    await store.WriteAsync(PayloadName, EncryptSnapshot(merged, key, link.Header.Id), ct).ConfigureAwait(false);
                }
                var pending = ApplyLocal(merged, local, startup);
                // Réglages pas encore appliqués ici : la base garde les réglages locaux, pour que la prochaine
                // synchronisation les reconnaisse comme inchangés et applique ceux de l'autre appareil.
                SaveBase(pending ? WithLocalSettings(merged, local) : merged);
                link.LastSync = DateTimeOffset.Now;
                link.LastError = null;
                link.HighestRevision = Math.Max(link.HighestRevision, merged.Revision);
                SaveLink();
                SetState(RemoteState.Synced);
                Log.Info($"Configuration distante synchronisée (révision {merged.Revision}{(pending ? ", réglages au prochain démarrage" : "")})");
                RestartPending = pending;
                if (pending) RemoteSettingsChanged?.Invoke();
                return;
            }
            throw new IOException(Loc.T("Remote.ErrBusy"));
        }
        finally
        {
            SyncGate.Release();
        }
    }

    private static async Task EnsureSameConfigurationAsync(IRemoteStore store, RemoteLink link, CancellationToken ct)
    {
        var hf = await store.ReadAsync(HeaderName, ct).ConfigureAwait(false)
                 ?? throw new IOException(Loc.T("Remote.ErrMissing"));
        if (ParseHeader(hf.Data).Id != link.Header.Id) throw new InvalidDataException(Loc.T("Remote.ErrReplaced"));
    }

    /// <summary>Configuration de cet appareil sous sa forme partagée.</summary>
    private static ConfigSnapshot ExportLocal(string? settingsJson)
    {
        settingsJson ??= File.Exists(AppPaths.Settings) ? File.ReadAllText(AppPaths.Settings) : "{}";
        var snap = new ConfigSnapshot { Settings = ConfigSnapshot.SharedFromLocal(settingsJson) };
        foreach (var name in ConfigSnapshot.AvatarFiles(snap.Settings))
        {
            var path = Path.Combine(AppPaths.Avatars, name);
            if (File.Exists(path)) snap.Avatars[name] = Convert.ToBase64String(File.ReadAllBytes(path));
        }
        var (watch, watchlist, favorites) = UserDataStore.ExportSharedRows();
        snap.Watch = watch.OrderBy(x => x.Id, StringComparer.Ordinal).ToList();
        snap.Watchlist = watchlist.OrderBy(x => x.Id, StringComparer.Ordinal).ToList();
        snap.Favorites = favorites.OrderBy(x => x.Id, StringComparer.Ordinal).ToList();
        return snap;
    }

    /// <summary>Applique la fusion ici : historique et listes tout de suite ; réglages et avatars au démarrage
    /// (rend vrai s'ils attendent le prochain démarrage).</summary>
    private static bool ApplyLocal(ConfigSnapshot merged, ConfigSnapshot local, bool startup)
    {
        UserDataStore.ApplySharedRows(merged.Watch, local.Watch, merged.Watchlist, local.Watchlist, merged.Favorites, local.Favorites);
        // Pendant l'utilisation, la base change sous les yeux de Library (reprise à l'ancienne position, listes incomplètes).
        if ((!startup || _startupOver) && !merged.SameUserData(local)) SharedDataChanged?.Invoke();
        if (merged.SameSettings(local)) return false;
        if (!startup || _startupOver) return true;
        WriteSettingsAndAvatars(merged);
        return false;
    }

    private static void WriteSettingsAndAvatars(ConfigSnapshot snap)
    {
        foreach (var (name, data) in snap.Avatars)
        {
            var path = Path.Combine(AppPaths.Avatars, Path.GetFileName(name));
            var bytes = Convert.FromBase64String(data);
            if (!File.Exists(path) || !File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes)) File.WriteAllBytes(path, bytes);
        }
        var current = File.Exists(AppPaths.Settings) ? File.ReadAllText(AppPaths.Settings) : null;
        var json = ConfigSnapshot.ApplySharedToLocal(current, snap.Settings);
        var tmp = AppPaths.Settings + ".remote.tmp";
        File.WriteAllText(tmp, json);
        File.Move(tmp, AppPaths.Settings, true);
    }

    private static ConfigSnapshot WithLocalSettings(ConfigSnapshot merged, ConfigSnapshot local)
    {
        var b = merged.Clone();
        b.Settings = (System.Text.Json.Nodes.JsonObject)local.Settings.DeepClone();
        b.Avatars = new SortedDictionary<string, string>(local.Avatars, StringComparer.Ordinal);
        return b;
    }

    // ───────────── Créer, rejoindre, quitter ─────────────

    public sealed class AlreadyExistsException : Exception
    {
        public AlreadyExistsException() : base(Loc.T("Remote.ErrExists")) { }
    }

    /// <summary>Crée la configuration distante à partir de la configuration de cet appareil. settingsJson : réglages
    /// actuels, lus sur le fil de l'interface.</summary>
    public static async Task CreateAsync(RemoteStoreOptions options, string name, string password, string policy, string settingsJson, CancellationToken ct)
    {
        if (password.Length < MinPasswordLength) throw new InvalidOperationException(Loc.T("Remote.ErrShortPassword", MinPasswordLength));
        var store = RemoteStores.Create(options);
        using var storeLease = store as IDisposable;
        await store.TestAsync(ct).ConfigureAwait(false);
        if (await store.VersionAsync(HeaderName, ct).ConfigureAwait(false) is not null) throw new AlreadyExistsException();
        var header = new RemoteHeader
        {
            Name = string.IsNullOrWhiteSpace(name) ? "MilfTV" : name.Trim(),
            Created = DateTimeOffset.Now,
            CreatedBy = DeviceName,
            Salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16)),
            PasswordPolicy = Policies.Contains(policy) ? policy : PolicyLaunch,
        };
        var key = await Task.Run(() => DeriveKey(password, header), ct).ConfigureAwait(false);
        header.Check = Convert.ToBase64String(Seal(key, CheckText, Encoding.UTF8.GetBytes(header.Id)));
        var snap = await Task.Run(() => ExportLocal(settingsJson), ct).ConfigureAwait(false);
        snap.Revision = 1;
        snap.UpdatedAt = DateTimeOffset.Now;
        snap.UpdatedBy = DeviceName;
        await store.WriteAsync(PayloadName, EncryptSnapshot(snap, key, header.Id), ct).ConfigureAwait(false);
        // L'en-tête en dernier : la configuration n'existe pour les autres appareils qu'une fois complète.
        await store.WriteAsync(HeaderName, JsonSerializer.SerializeToUtf8Bytes(header, Json.Indented), ct).ConfigureAwait(false);
        Link = new RemoteLink
        {
            Kind = options.Kind,
            Location = options.Location.Trim(),
            UserName = options.UserName,
            StoragePasswordProtected = Secret.Protect(options.Password),
            AllowInvalidCertificate = options.AllowInvalidCertificate,
            StorageKeyProtected = Secret.Protect(options.PrivateKey),
            ServerKey = store.ServerIdentity,
            Header = header,
            LastSync = DateTimeOffset.Now,
        };
        _key = key;
        RememberKey(key);
        SaveLink();
        SaveBase(snap);
        SetState(RemoteState.Synced);
        Log.Info($"Configuration distante créée ({options.Kind}, révision 1)");
        StartBackground();
    }

    /// <summary>Rejoint une configuration distante : elle remplacera la configuration de cet appareil au prochain
    /// démarrage (l'appelant fait d'abord une sauvegarde automatique et relance MilfTV).</summary>
    public static async Task<RemoteHeader> JoinAsync(RemoteStoreOptions options, string password, CancellationToken ct)
    {
        var store = RemoteStores.Create(options);
        using var storeLease = store as IDisposable;
        await store.TestAsync(ct, createFolder: false).ConfigureAwait(false);
        var hf = await store.ReadAsync(HeaderName, ct).ConfigureAwait(false) ?? throw new InvalidOperationException(Loc.T("Remote.ErrNoConfig"));
        var header = ParseHeader(hf.Data);
        var key = await Task.Run(() => DeriveKey(password, header), ct).ConfigureAwait(false);
        if (!VerifyKey(key, header)) throw new CryptographicException(Loc.T("Remote.ErrWrongPassword"));
        var pf = await store.ReadAsync(PayloadName, ct).ConfigureAwait(false) ?? throw new InvalidOperationException(Loc.T("Remote.ErrNoConfig"));
        var snap = DecryptSnapshot(pf.Data, key, header.Id);
        File.WriteAllBytes(AdoptFile, ProtectBytes(Gzip(JsonSerializer.SerializeToUtf8Bytes(snap, SnapshotJson.Options))));
        Link = new RemoteLink
        {
            Kind = options.Kind,
            Location = options.Location.Trim(),
            UserName = options.UserName,
            StoragePasswordProtected = Secret.Protect(options.Password),
            AllowInvalidCertificate = options.AllowInvalidCertificate,
            StorageKeyProtected = Secret.Protect(options.PrivateKey),
            ServerKey = store.ServerIdentity,
            Header = header,
            AdoptPending = true,
        };
        _key = key;
        RememberKey(key);
        // Mot de passe à chaque ouverture : il vient d'être saisi, le redémarrage qui suit ne le redemande pas
        // (clé valable une seule fois, quelques minutes).
        if (header.PasswordPolicy == PolicyLaunch)
        {
            Link.KeyProtected = Convert.ToBase64String(ProtectBytes(key));
            Link.KeyValidUntil = DateTimeOffset.Now.AddMinutes(2);
        }
        SaveLink();
        Log.Info($"Configuration distante rejointe (révision {snap.Revision}, adoptée au redémarrage)");
        return header;
    }

    /// <summary>Démarrage : la configuration rejointe remplace la configuration partagée de cet appareil.</summary>
    private static void ApplyAdopt()
    {
        if (Link is null) return;
        if (!File.Exists(AdoptFile))
        {
            Link.AdoptPending = false;
            SaveLink();
            return;
        }
        var snap = JsonSerializer.Deserialize<ConfigSnapshot>(Gunzip(UnprotectBytes(File.ReadAllBytes(AdoptFile))), SnapshotJson.Options)!;
        WriteSettingsAndAvatars(snap);
        var (watch, watchlist, favorites) = UserDataStore.ExportSharedRows();
        UserDataStore.ApplySharedRows(snap.Watch, watch, snap.Watchlist, watchlist, snap.Favorites, favorites);
        SaveBase(snap);
        Link.AdoptPending = false;
        SaveLink();
        File.Delete(AdoptFile);
        Log.Info("Configuration distante adoptée");
    }

    /// <summary>Quitter : cet appareil garde sa copie locale, qui redevient une configuration locale.</summary>
    public static void Leave()
    {
        _timer?.Dispose();
        _timer = null;
        Link = null;
        _key = null;
        foreach (var f in new[] { LinkFile, BaseFile, AdoptFile })
            try { if (File.Exists(f)) File.Delete(f); } catch (Exception ex) { Log.Warn("Configuration distante : " + ex.Message); }
        SetState(RemoteState.Off);
        Log.Info("Configuration distante quittée (copie locale conservée)");
    }

    /// <summary>Oublie la clé mémorisée sur cet appareil : le mot de passe sera redemandé au prochain démarrage.</summary>
    public static void ForgetKey()
    {
        if (Link is null) return;
        Link.KeyProtected = null;
        Link.KeyValidUntil = null;
        SaveLink();
    }

    // ───────────── Mot de passe et chiffrement ─────────────

    private static byte[] DeriveKey(string password, RemoteHeader h) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), Convert.FromBase64String(h.Salt), Math.Clamp(h.Iterations, 100_000, 5_000_000), HashAlgorithmName.SHA256, 32);

    private static bool VerifyKey(byte[] key, RemoteHeader h)
    {
        try { return Open(key, Convert.FromBase64String(h.Check), Encoding.UTF8.GetBytes(h.Id)) is { } plain && plain.AsSpan().SequenceEqual(CheckText); }
        catch (FormatException) { return false; }
    }

    private static RemoteHeader ParseHeader(byte[] data)
    {
        var h = JsonSerializer.Deserialize<RemoteHeader>(data, Json.Options) ?? throw new InvalidDataException(Loc.T("Remote.ErrNoConfig"));
        if (h.Format > SupportedFormat) throw new InvalidDataException(Loc.T("Remote.ErrTooNew"));
        return h;
    }

    private static void RememberKey(byte[] key)
    {
        if (Link is null) return;
        var policy = Link.Header.PasswordPolicy;
        if (policy == PolicyLaunch)
        {
            Link.KeyProtected = null;
            Link.KeyValidUntil = null;
            return;
        }
        Link.KeyProtected = Convert.ToBase64String(ProtectBytes(key));
        Link.KeyValidUntil = policy switch
        {
            PolicyDays7 => DateTimeOffset.Now.AddDays(7),
            PolicyDays30 => DateTimeOffset.Now.AddDays(30),
            _ => null,
        };
    }

    private static byte[]? CachedKey()
    {
        if (Link?.KeyProtected is not { Length: > 0 } k) return null;
        if (Link.Header.PasswordPolicy == PolicyLaunch)
        {
            // Seul cas : la clé du redémarrage qui suit l'adhésion, utilisable une fois.
            if (Link.KeyValidUntil is null) return null;
            Link.KeyProtected = null;
            var onceUntil = Link.KeyValidUntil;
            Link.KeyValidUntil = null;
            SaveLink();
            if (onceUntil < DateTimeOffset.Now) return null;
            try
            {
                var once = UnprotectBytes(Convert.FromBase64String(k));
                return VerifyKey(once, Link.Header) ? once : null;
            }
            catch { return null; }
        }
        if (Link.KeyValidUntil is { } until && until < DateTimeOffset.Now) return null;
        try
        {
            var key = UnprotectBytes(Convert.FromBase64String(k));
            return VerifyKey(key, Link.Header) ? key : null;
        }
        catch { return null; }
    }

    private static byte[] EncryptSnapshot(ConfigSnapshot snap, byte[] key, string configId) =>
        [.. PayloadMagic, .. Seal(key, Gzip(JsonSerializer.SerializeToUtf8Bytes(snap, SnapshotJson.Options)), Encoding.UTF8.GetBytes(configId))];

    private static ConfigSnapshot DecryptSnapshot(byte[] data, byte[] key, string configId)
    {
        if (data.Length < PayloadMagic.Length || !data.AsSpan(0, PayloadMagic.Length).SequenceEqual(PayloadMagic))
            throw new InvalidDataException(Loc.T("Remote.ErrCorrupt"));
        var plain = Open(key, data[PayloadMagic.Length..], Encoding.UTF8.GetBytes(configId))
                    ?? throw new CryptographicException(Loc.T("Remote.ErrKeyChanged"));
        var snap = JsonSerializer.Deserialize<ConfigSnapshot>(Gunzip(plain), SnapshotJson.Options) ?? throw new InvalidDataException(Loc.T("Remote.ErrCorrupt"));
        if (snap.Format > ConfigSnapshot.CurrentFormat) throw new InvalidDataException(Loc.T("Remote.ErrTooNew"));
        return snap;
    }

    /// <summary>AES-256-GCM : nonce (12) | tag (16) | texte chiffré ; aad lie le contenu à cette configuration.</summary>
    private static byte[] Seal(byte[] key, byte[] plain, byte[] aad)
    {
        var nonce = RandomNumberGenerator.GetBytes(12);
        var cipher = new byte[plain.Length];
        var tag = new byte[16];
        using (var aes = new AesGcm(key, 16)) aes.Encrypt(nonce, plain, cipher, tag, aad);
        return [.. nonce, .. tag, .. cipher];
    }

    private static byte[]? Open(byte[] key, byte[] data, byte[] aad)
    {
        if (data.Length < 28) return null;
        var plain = new byte[data.Length - 28];
        try
        {
            using var aes = new AesGcm(key, 16);
            aes.Decrypt(data.AsSpan(0, 12), data.AsSpan(28), data.AsSpan(12, 16), plain, aad);
            return plain;
        }
        catch (CryptographicException) { return null; }
    }

    private static byte[] Gzip(byte[] data)
    {
        using var ms = new MemoryStream();
        using (var gz = new GZipStream(ms, CompressionLevel.Optimal)) gz.Write(data);
        return ms.ToArray();
    }

    private static byte[] Gunzip(byte[] data)
    {
        using var gz = new GZipStream(new MemoryStream(data), CompressionMode.Decompress);
        // Décompression bornée (« bombe » gzip) : une configuration fait quelques Mo.
        using var limited = new LimitedStream(gz, 256L * 1024 * 1024);
        using var ms = new MemoryStream();
        limited.CopyTo(ms);
        return ms.ToArray();
    }

    private static byte[] ProtectBytes(byte[] data) => Secret.ProtectBytes(data, DpapiEntropy);
    private static byte[] UnprotectBytes(byte[] data) => Secret.UnprotectBytes(data, DpapiEntropy);

    // ───────────── Fichiers locaux ─────────────

    private static RemoteLink? LoadLink()
    {
        try { return File.Exists(LinkFile) ? JsonSerializer.Deserialize<RemoteLink>(File.ReadAllText(LinkFile), Json.Options) : null; }
        catch (Exception ex)
        {
            Log.Error("Lien de configuration distante illisible", ex);
            return null;
        }
    }

    private static readonly object LinkGate = new();

    private static void SaveLink()
    {
        if (Link is null) return;
        lock (LinkGate)
        {
            var tmp = LinkFile + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(Link, Json.Indented));
            File.Move(tmp, LinkFile, true);
        }
    }

    private static ConfigSnapshot? LoadBase()
    {
        try
        {
            return File.Exists(BaseFile)
                ? JsonSerializer.Deserialize<ConfigSnapshot>(Gunzip(UnprotectBytes(File.ReadAllBytes(BaseFile))), SnapshotJson.Options)
                : null;
        }
        catch (Exception ex)
        {
            Log.Warn("Configuration distante : état commun illisible, fusion sans ancêtre : " + ex.Message);
            return null;
        }
    }

    private static void SaveBase(ConfigSnapshot snap)
    {
        var tmp = BaseFile + ".tmp";
        File.WriteAllBytes(tmp, ProtectBytes(Gzip(JsonSerializer.SerializeToUtf8Bytes(snap, SnapshotJson.Options))));
        File.Move(tmp, BaseFile, true);
    }

    private static IRemoteStore CreateStore(RemoteLink link) =>
        RemoteStores.Create(new RemoteStoreOptions(link.Kind, link.Location, link.UserName, Secret.Unprotect(link.StoragePasswordProtected),
            link.AllowInvalidCertificate, Secret.Unprotect(link.StorageKeyProtected), link.ServerKey));

    // ───────────── État ─────────────

    private static void Fail(Exception ex)
    {
        var offline = ex is IOException or System.Net.Http.HttpRequestException or System.Net.WebException or TimeoutException
                      or System.Net.Sockets.SocketException or UnauthorizedAccessException;
        Log.Warn("Configuration distante : " + Log.Describe(ex));
        if (Link is not null)
        {
            Link.LastError = ex.Message;
            try { SaveLink(); } catch { /* ignoré */ }
        }
        SetState(offline ? RemoteState.Offline : RemoteState.Error, ex.Message);
    }

    private static void SetState(RemoteState state, string? error = null)
    {
        State = state;
        if (Link is not null && error is null && state == RemoteState.Synced) Link.LastError = null;
        Changed?.Invoke();
    }
}
