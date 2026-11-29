using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Xml.Linq;

namespace MilfTV.Core.RemoteConfig;

/// <summary>Fichier lu sur le stockage distant, avec un repère de version (date et taille, ou ETag) qui permet de
/// savoir si un autre appareil l'a modifié entre la lecture et l'écriture.</summary>
public sealed record RemoteFile(byte[] Data, string Version);

/// <summary>Type de stockage de la configuration distante.</summary>
public enum RemoteStoreKind
{
    /// <summary>Dossier : local, réseau (\\serveur\partage, SMB), lecteur réseau, NFS monté, ou dossier synchronisé
    /// par OneDrive, Google Drive, Dropbox…</summary>
    Folder,
    /// <summary>WebDAV : Nextcloud, ownCloud, Synology, QNAP, Box…</summary>
    WebDav,
    /// <summary>FTP ou FTPS (TLS explicite).</summary>
    Ftp,
    /// <summary>SFTP (SSH) : NAS, serveur Linux, Raspberry Pi…</summary>
    Sftp,
}

/// <summary>Accès à l'emplacement de la configuration distante : quelques fichiers dans un dossier.</summary>
public interface IRemoteStore
{
    /// <summary>Contenu et version d'un fichier, ou null s'il n'existe pas.</summary>
    Task<RemoteFile?> ReadAsync(string name, CancellationToken ct);

    /// <summary>Version actuelle d'un fichier (null s'il n'existe pas), sans le télécharger.</summary>
    Task<string?> VersionAsync(string name, CancellationToken ct);

    /// <summary>Écrit un fichier (fichier temporaire puis renommage quand le stockage le permet). Rend la nouvelle version.</summary>
    Task<string?> WriteAsync(string name, byte[] data, CancellationToken ct);

    /// <summary>Vérifie l'accès (lecture et écriture) : lève une exception explicite sinon. createFolder : crée le
    /// dossier s'il manque (création d'une configuration) ; sinon (rejoindre), un dossier absent est une erreur.</summary>
    Task TestAsync(CancellationToken ct, bool createFolder = true);

    /// <summary>Identité du serveur vue à la connexion (SFTP : type et empreinte SHA-256 de sa clé), à mémoriser.</summary>
    string? ServerIdentity => null;
}

/// <summary>Paramètres de connexion d'un stockage (mot de passe et clé privée fournis en clair ici, jamais enregistrés
/// ainsi). SFTP : Password est la phrase de passe de la clé quand une clé privée est donnée ; HostKey est l'identité
/// du serveur mémorisée à la première connexion (null : acceptée et relevée, voir <see cref="IRemoteStore.ServerIdentity"/>).</summary>
public sealed record RemoteStoreOptions(RemoteStoreKind Kind, string Location, string? UserName, string? Password, bool AllowInvalidCertificate,
    string? PrivateKey = null, string? HostKey = null, bool ProbeHostKey = false);

/// <summary>SFTP, première connexion : la clé du serveur a été reçue puis la connexion arrêtée avant l'envoi du mot de passe,
/// pour que l'utilisateur en vérifie l'empreinte.</summary>
public sealed class HostKeyProbeException(string identity) : Exception(identity)
{
    public string Identity { get; } = identity;
}

public static class RemoteStores
{
    public static IRemoteStore Create(RemoteStoreOptions o) => o.Kind switch
    {
        RemoteStoreKind.Folder => new FolderStore(o.Location),
        RemoteStoreKind.WebDav => new WebDavStore(o),
        RemoteStoreKind.Ftp => new FtpStore(o),
        RemoteStoreKind.Sftp => new SftpStore(o),
        _ => throw new NotSupportedException(o.Kind.ToString()),
    };

    /// <summary>Adresse affichable (sans identifiant ni mot de passe).</summary>
    public static string Display(RemoteStoreKind kind, string location)
    {
        if (kind == RemoteStoreKind.Folder) return location;
        return Uri.TryCreate(location, UriKind.Absolute, out var u) ? $"{u.Scheme}://{u.Host}{(u.IsDefaultPort ? "" : ":" + u.Port)}{u.AbsolutePath}" : location;
    }
}

// ───────────── Dossier (local, réseau, synchronisé) ─────────────

internal sealed class FolderStore : IRemoteStore
{
    private readonly string _dir;

    public FolderStore(string dir) => _dir = dir.Trim();

    private string PathOf(string name) => Path.Combine(_dir, name);

    /// <summary>Dossier absent (disque débranché, partage réseau non connecté, dossier synchronisé déplacé) :
    /// stockage injoignable, et non configuration supprimée. Seuls la création et le test créent le dossier.</summary>
    private void EnsureReachable()
    {
        if (!Directory.Exists(_dir)) throw new DirectoryNotFoundException(Localization.Loc.T("Remote.ErrFolderMissing"));
    }

    private static string VersionOf(FileInfo f) => f.LastWriteTimeUtc.Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":" + f.Length;

    public Task<RemoteFile?> ReadAsync(string name, CancellationToken ct) => Task.Run(() =>
    {
        EnsureReachable();
        var f = new FileInfo(PathOf(name));
        if (!f.Exists) return null;
        // Stockage non fiable : fichier démesuré refusé (en-tête et paquet font quelques Mo au plus).
        if (f.Length > RemoteLimits.MaxFileBytes) throw new InvalidDataException(Localization.Loc.T("Err.TooLarge", RemoteLimits.MaxFileBytes / (1024 * 1024)));
        var data = File.ReadAllBytes(f.FullName);
        f.Refresh();
        return new RemoteFile(data, VersionOf(f));
    }, ct);

    public Task<string?> VersionAsync(string name, CancellationToken ct) => Task.Run(() =>
    {
        EnsureReachable();
        var f = new FileInfo(PathOf(name));
        return f.Exists ? VersionOf(f) : null;
    }, ct);

    public Task<string?> WriteAsync(string name, byte[] data, CancellationToken ct) => Task.Run(() =>
    {
        EnsureReachable();
        var target = PathOf(name);
        var tmp = target + "." + Guid.NewGuid().ToString("N")[..8] + ".tmp";
        File.WriteAllBytes(tmp, data);
        File.Move(tmp, target, overwrite: true);
        return (string?)VersionOf(new FileInfo(target));
    }, ct);

    public Task TestAsync(CancellationToken ct, bool createFolder = true) => Task.Run(() =>
    {
        if (string.IsNullOrWhiteSpace(_dir)) throw new InvalidOperationException(Localization.Loc.T("Remote.ErrNoLocation"));
        if (!createFolder && !Directory.Exists(_dir)) throw new DirectoryNotFoundException(Localization.Loc.T("Remote.ErrNoFolder"));
        Directory.CreateDirectory(_dir);
        // Droit d'écriture : petit fichier témoin, aussitôt supprimé.
        var probe = PathOf(".milftv-test-" + Guid.NewGuid().ToString("N")[..8]);
        File.WriteAllText(probe, "ok");
        File.Delete(probe);
    }, ct);
}

// ───────────── WebDAV ─────────────

internal sealed class WebDavStore : IRemoteStore
{
    private readonly Uri _base;
    private readonly HttpClient _http;

    public WebDavStore(RemoteStoreOptions o)
    {
        var url = o.Location.Trim();
        if (!url.EndsWith('/')) url += "/";
        if (!Uri.TryCreate(url, UriKind.Absolute, out var u) || u.Scheme is not ("http" or "https"))
            throw new InvalidOperationException(Localization.Loc.T("Remote.ErrWebDavUrl"));
        _base = u;
        var handler = new HttpClientHandler { AllowAutoRedirect = false };
        // Certificat non valide accepté sur choix explicite ; sinon contrôle normal, chaîne incomplète complétée (Android).
        var allowInvalid = o.AllowInvalidCertificate;
        handler.ServerCertificateCustomValidationCallback = (_, cert, _, errors) => allowInvalid || TlsChains.Validate(cert, errors);
        _http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30) };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("MilfTV/" + AppVersion.Display.Split(' ')[0]);
        if (!string.IsNullOrEmpty(o.UserName))
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
                Convert.ToBase64String(Encoding.UTF8.GetBytes(o.UserName + ":" + (o.Password ?? ""))));
    }

    private Uri UriOf(string name) => new(_base, Uri.EscapeDataString(name));

    private static string? VersionOf(HttpResponseMessage r) =>
        r.Headers.ETag?.Tag ?? (r.Content.Headers.LastModified is { } lm ? lm.UtcTicks + ":" + r.Content.Headers.ContentLength : null);

    private static void Check(HttpResponseMessage r)
    {
        if (r.IsSuccessStatusCode) return;
        throw r.StatusCode switch
        {
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => new UnauthorizedAccessException(Localization.Loc.T("Remote.ErrAuth")),
            _ => new HttpRequestException(Localization.Loc.T("Remote.ErrHttp", (int)r.StatusCode, r.ReasonPhrase ?? "")),
        };
    }

    public async Task<RemoteFile?> ReadAsync(string name, CancellationToken ct)
    {
        using var r = await _http.GetAsync(UriOf(name), HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        if (r.StatusCode == HttpStatusCode.NotFound) return null;
        Check(r);
        var data = await Http.ReadBytesAsync(r.Content, RemoteLimits.MaxFileBytes, ct).ConfigureAwait(false);
        return new RemoteFile(data, VersionOf(r) ?? Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(data)));
    }

    public async Task<string?> VersionAsync(string name, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Head, UriOf(name));
        using var r = await _http.SendAsync(req, ct).ConfigureAwait(false);
        if (r.StatusCode == HttpStatusCode.NotFound) return null;
        Check(r);
        return VersionOf(r);
    }

    public async Task<string?> WriteAsync(string name, byte[] data, CancellationToken ct)
    {
        // Fichier temporaire puis MOVE : un autre appareil ne lit jamais un fichier à moitié écrit.
        var tmp = UriOf(name + "." + Guid.NewGuid().ToString("N")[..8] + ".tmp");
        using (var put = await _http.PutAsync(tmp, new ByteArrayContent(data), ct).ConfigureAwait(false)) Check(put);
        using (var move = new HttpRequestMessage(new HttpMethod("MOVE"), tmp))
        {
            move.Headers.Add("Destination", UriOf(name).AbsoluteUri);
            move.Headers.Add("Overwrite", "T");
            using var r = await _http.SendAsync(move, ct).ConfigureAwait(false);
            Check(r);
        }
        return await VersionAsync(name, ct).ConfigureAwait(false);
    }

    public async Task TestAsync(CancellationToken ct, bool createFolder = true)
    {
        // PROPFIND sur le dossier ; s'il n'existe pas, MKCOL le crée (création d'une configuration seulement).
        using (var req = new HttpRequestMessage(new HttpMethod("PROPFIND"), _base))
        {
            req.Headers.Add("Depth", "0");
            req.Content = new StringContent("<?xml version=\"1.0\"?><d:propfind xmlns:d=\"DAV:\"><d:prop><d:resourcetype/></d:prop></d:propfind>", Encoding.UTF8, "application/xml");
            using var r = await _http.SendAsync(req, ct).ConfigureAwait(false);
            if (r.StatusCode == HttpStatusCode.NotFound)
            {
                if (!createFolder) throw new InvalidOperationException(Localization.Loc.T("Remote.ErrNoFolder"));
                using var mk = new HttpRequestMessage(new HttpMethod("MKCOL"), _base);
                using var mr = await _http.SendAsync(mk, ct).ConfigureAwait(false);
                Check(mr);
            }
            else
            {
                Check(r);
                var xml = await Http.ReadStringAsync(r.Content, Http.MaxSmallDocumentBytes, ct).ConfigureAwait(false);
                if (!string.IsNullOrWhiteSpace(xml) && !XDocument.Parse(xml).Descendants(XName.Get("collection", "DAV:")).Any())
                    throw new InvalidOperationException(Localization.Loc.T("Remote.ErrNotFolder"));
            }
        }
        // Droit d'écriture : petit fichier témoin, aussitôt supprimé.
        var probe = UriOf(".milftv-test-" + Guid.NewGuid().ToString("N")[..8]);
        using (var put = await _http.PutAsync(probe, new StringContent("ok"), ct).ConfigureAwait(false)) Check(put);
        using (await _http.DeleteAsync(probe, ct).ConfigureAwait(false)) { }
    }
}

// ───────────── FTP / FTPS ─────────────

/// <summary>FTP, ou FTPS explicite (AUTH TLS), en mode passif et en binaire : une connexion par opération. Client propre
/// à MilfTV, car FtpWebRequest (obsolète) n'est pas fiable : en asynchrone, la lecture des données reste bloquée dans la
/// version Android publiée (code réduit à la compilation) ; en synchrone, les transferts FTPS rendent les données encore
/// chiffrées (le flux TLS de la connexion de données n'est pas utilisé). Chemins relatifs au dossier de connexion, comme
/// avec FtpWebRequest : ftp://serveur/MilfTV = dossier MilfTV du compte (ftp://serveur/%2Fchemin : chemin absolu).</summary>
internal sealed class FtpStore : IRemoteStore
{
    /// <summary>Durée maximale d'une opération (connexion, identification et transferts compris).</summary>
    private static readonly TimeSpan OperationTimeout = TimeSpan.FromSeconds(45);

    private readonly string _host;
    private readonly int _port;
    /// <summary>Dossier de la configuration, relatif au dossier de connexion (vide : le dossier de connexion lui-même).</summary>
    private readonly string _dir;
    private readonly bool _tls;
    private readonly string _user;
    private readonly string _password;
    private readonly bool _allowInvalidCert;

    public FtpStore(RemoteStoreOptions o)
    {
        var url = o.Location.Trim();
        _tls = url.StartsWith("ftps://", StringComparison.OrdinalIgnoreCase);
        if (_tls) url = "ftp://" + url[7..];
        if (!Uri.TryCreate(url, UriKind.Absolute, out var u) || u.Scheme != "ftp" || string.IsNullOrEmpty(u.Host))
            throw new InvalidOperationException(Localization.Loc.T("Remote.ErrFtpUrl"));
        _host = u.DnsSafeHost;
        _port = u.Port > 0 ? u.Port : 21;
        var path = Uri.UnescapeDataString(u.AbsolutePath).TrimEnd('/');
        _dir = u.AbsolutePath.StartsWith("/%2F", StringComparison.OrdinalIgnoreCase) ? "/" + path.TrimStart('/') : path.TrimStart('/');
        _user = string.IsNullOrEmpty(o.UserName) ? "anonymous" : o.UserName;
        _password = o.Password ?? "";
        _allowInvalidCert = o.AllowInvalidCertificate;
    }

    // ───── Opérations ─────

    /// <summary>Version = empreinte du contenu. Ni SIZE (refusé en mode ASCII par ProFTPD et d'autres) ni MDTM (précision
    /// d'une seconde) : les fichiers sont petits, les relire est sûr et sans ambiguïté.</summary>
    private static string VersionOf(byte[] data) => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(data));

    public async Task<RemoteFile?> ReadAsync(string name, CancellationToken ct) =>
        await DownloadAsync(name, ct).ConfigureAwait(false) is { } data ? new RemoteFile(data, VersionOf(data)) : null;

    public async Task<string?> VersionAsync(string name, CancellationToken ct) =>
        await DownloadAsync(name, ct).ConfigureAwait(false) is { } data ? VersionOf(data) : null;

    /// <summary>Contenu d'un fichier, ou null s'il n'existe pas (ou si le dossier n'existe pas).</summary>
    private Task<byte[]?> DownloadAsync(string name, CancellationToken ct) => RunAsync<byte[]?>(async s =>
    {
        if (!await s.EnterFolderAsync(_dir, create: false).ConfigureAwait(false)) return null;
        try { return await s.ReceiveAsync("RETR " + name).ConfigureAwait(false); }
        catch (FtpReplyException ex) when (ex.IsNotFound) { return null; }
    }, ct);

    public Task<string?> WriteAsync(string name, byte[] data, CancellationToken ct) => RunAsync<string?>(async s =>
    {
        if (!await s.EnterFolderAsync(_dir, create: false).ConfigureAwait(false))
            throw new DirectoryNotFoundException(Localization.Loc.T("Remote.ErrFolderMissing"));
        var tmpName = name + "." + Guid.NewGuid().ToString("N")[..8] + ".tmp";
        await s.SendAsync("STOR " + tmpName, data).ConfigureAwait(false);
        // Beaucoup de serveurs refusent de renommer par-dessus un fichier existant : on retire l'ancien d'abord.
        try { await s.ExpectAsync("DELE " + name).ConfigureAwait(false); }
        catch (FtpReplyException ex) when (ex.IsNotFound) { }
        await s.ExpectAsync("RNFR " + tmpName, intermediate: true).ConfigureAwait(false);
        await s.ExpectAsync("RNTO " + name).ConfigureAwait(false);
        return VersionOf(data);
    }, ct);

    public Task TestAsync(CancellationToken ct, bool createFolder = true) => RunAsync<bool>(async s =>
    {
        if (!await s.EnterFolderAsync(_dir, createFolder).ConfigureAwait(false))
            throw new InvalidOperationException(Localization.Loc.T("Remote.ErrNoFolder"));
        // Lecture (liste du dossier) puis écriture (petit fichier déposé puis supprimé) : les deux sens du canal de données.
        try { await s.ReceiveAsync("NLST").ConfigureAwait(false); }
        catch (FtpReplyException ex) when (ex.Code == 450) { } // ProFTPD : « 450 No files found » pour un dossier vide
        var probe = ".milftv-test-" + Guid.NewGuid().ToString("N")[..8];
        await s.SendAsync("STOR " + probe, "ok"u8.ToArray()).ConfigureAwait(false);
        await s.ExpectAsync("DELE " + probe).ConfigureAwait(false);
        return true;
    }, ct);

    /// <summary>Ouvre une session, exécute l'opération, la ferme ; traduit les erreurs en messages compréhensibles.</summary>
    private async Task<T> RunAsync<T>(Func<Session, Task<T>> operation, CancellationToken ct)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(OperationTimeout);
        try
        {
            await using var session = await Session.OpenAsync(this, timeout.Token).ConfigureAwait(false);
            return await operation(session).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new TimeoutException(Localization.Loc.T("Remote.ErrTimeout"));
        }
        catch (Exception ex) when (ex is FtpReplyException or System.Security.Authentication.AuthenticationException
                                       or System.Net.Sockets.SocketException or IOException and not FileNotFoundException and not DirectoryNotFoundException)
        {
            throw Explain(ex);
        }
    }

    private Exception Explain(Exception ex)
    {
        if (ex is FtpReplyException { Code: 530 })
            return new UnauthorizedAccessException(Localization.Loc.T("Remote.ErrAuth"));
        // Certificat refusé (nom différent, autosigné, expiré…).
        if (Http.IsCertificateError(ex))
            return new IOException(Localization.Loc.T("Remote.ErrFtpCertificate", _host), ex);
        // Réponse du serveur (« 550 … ») ; sinon le message réseau et sa cause (connexion refusée, hôte inconnu…).
        var detail = ex is FtpReplyException ? ex.Message
            : ex.InnerException is { } inner && inner.Message != ex.Message ? $"{ex.Message} ({inner.Message})" : ex.Message;
        return new IOException(Localization.Loc.T("Remote.ErrFtp", detail), ex);
    }

    /// <summary>Certificat du serveur (connexion de commande et de données) : refusé sauf s'il est valide, ou si sa
    /// chaîne seulement incomplète se complète (ProFTPD n'envoie souvent pas l'intermédiaire), ou sur choix explicite.</summary>
    private bool ValidateCertificate(object sender, System.Security.Cryptography.X509Certificates.X509Certificate? certificate,
        System.Security.Cryptography.X509Certificates.X509Chain? chain, System.Net.Security.SslPolicyErrors errors) =>
        _allowInvalidCert || TlsChains.Validate(certificate, errors);

    private System.Net.Security.SslClientAuthenticationOptions TlsOptions() => new()
    {
        TargetHost = _host,
        RemoteCertificateValidationCallback = ValidateCertificate,
    };

    // ───── Protocole ─────

    /// <summary>Réponse négative du serveur (4xx, 5xx) ou inattendue.</summary>
    private sealed class FtpReplyException(int code, string text) : IOException(text)
    {
        public int Code { get; } = code;
        /// <summary>Fichier ou dossier absent (550), nom refusé (553).</summary>
        public bool IsNotFound => Code is 550 or 553;
    }

    private readonly record struct Reply(int Code, string Text);

    /// <summary>Connexion de commande ouverte et identifiée (TLS, PBSZ/PROT P, binaire).</summary>
    private sealed class Session : IAsyncDisposable
    {
        private readonly FtpStore _store;
        private readonly System.Net.Sockets.TcpClient _tcp;
        private readonly CancellationToken _ct;
        private Stream _stream;
        private readonly byte[] _buffer = new byte[4096];
        private int _bufferLength;
        private int _bufferPos;

        private Session(FtpStore store, System.Net.Sockets.TcpClient tcp, CancellationToken ct)
        {
            _store = store;
            _tcp = tcp;
            _ct = ct;
            _stream = Stream.Null; // flux réseau obtenu une fois connecté
        }

        /// <summary>Adresse du serveur (IPv4 sans préfixe IPv6), pour les connexions de données.</summary>
        private IPAddress ServerAddress
        {
            get
            {
                var a = ((IPEndPoint)_tcp.Client.RemoteEndPoint!).Address;
                return a.IsIPv4MappedToIPv6 ? a.MapToIPv4() : a;
            }
        }

        public static async Task<Session> OpenAsync(FtpStore store, CancellationToken ct)
        {
            var tcp = new System.Net.Sockets.TcpClient();
            var session = new Session(store, tcp, ct);
            try
            {
                await tcp.ConnectAsync(store._host, store._port, ct).ConfigureAwait(false);
                session._stream = tcp.GetStream();
                var hello = await session.ReadReplyAsync().ConfigureAwait(false);
                while (hello.Code == 120) hello = await session.ReadReplyAsync().ConfigureAwait(false);
                Check(hello, 220);
                if (store._tls)
                {
                    Check(await session.CommandAsync("AUTH TLS").ConfigureAwait(false), 234);
                    var tls = new System.Net.Security.SslStream(session._stream, leaveInnerStreamOpen: false);
                    await tls.AuthenticateAsClientAsync(store.TlsOptions(), ct).ConfigureAwait(false);
                    session._stream = tls;
                }
                var user = await session.CommandAsync("USER " + store._user).ConfigureAwait(false);
                if (user.Code == 331) user = await session.CommandAsync("PASS " + store._password).ConfigureAwait(false);
                if (user.Code is not (230 or 202)) throw new FtpReplyException(user.Code, user.Text);
                if (store._tls)
                {
                    Check(await session.CommandAsync("PBSZ 0").ConfigureAwait(false), 200);
                    Check(await session.CommandAsync("PROT P").ConfigureAwait(false), 200);
                }
                await session.CommandAsync("OPTS UTF8 ON").ConfigureAwait(false); // facultatif : réponse ignorée
                Check(await session.CommandAsync("TYPE I").ConfigureAwait(false), 200);
                return session;
            }
            catch
            {
                await session.DisposeAsync().ConfigureAwait(false);
                throw;
            }
        }

        /// <summary>Entre dans le dossier de la configuration ; faux s'il n'existe pas (créé si demandé, dernier niveau seulement).</summary>
        public async Task<bool> EnterFolderAsync(string dir, bool create)
        {
            if (dir.Length == 0) return true;
            var r = await CommandAsync("CWD " + dir).ConfigureAwait(false);
            if (r.Code / 100 == 2) return true;
            if (r.Code != 550 || !create) return r.Code == 550 ? false : throw new FtpReplyException(r.Code, r.Text);
            Check(await CommandAsync("MKD " + dir).ConfigureAwait(false), 257, 250);
            Check(await CommandAsync("CWD " + dir).ConfigureAwait(false), 250, 200);
            return true;
        }

        /// <summary>Commande qui doit réussir (2xx, ou 3xx si intermédiaire : RNFR).</summary>
        public async Task ExpectAsync(string command, bool intermediate = false)
        {
            var r = await CommandAsync(command).ConfigureAwait(false);
            if (r.Code / 100 != (intermediate ? 3 : 2)) throw new FtpReplyException(r.Code, r.Text);
        }

        /// <summary>Transfert vers le client (RETR, NLST) : contenu reçu.</summary>
        public async Task<byte[]> ReceiveAsync(string command)
        {
            var (data, stream) = await OpenDataAsync(command).ConfigureAwait(false);
            using var ms = new MemoryStream();
            using (data)
            await using (stream)
            await using (var limited = new LimitedStream(stream, RemoteLimits.MaxFileBytes))
                await limited.CopyToAsync(ms, _ct).ConfigureAwait(false);
            CheckTransfer(await ReadReplyAsync().ConfigureAwait(false));
            return ms.ToArray();
        }

        /// <summary>Transfert vers le serveur (STOR).</summary>
        public async Task SendAsync(string command, byte[] content)
        {
            var (data, stream) = await OpenDataAsync(command).ConfigureAwait(false);
            using (data)
            await using (stream)
            {
                await stream.WriteAsync(content, _ct).ConfigureAwait(false);
                await stream.FlushAsync(_ct).ConfigureAwait(false);
                // FTPS : fin de session TLS annoncée (close_notify), que certains serveurs exigent pour valider le fichier.
                if (stream is System.Net.Security.SslStream tls) await tls.ShutdownAsync().ConfigureAwait(false);
            }
            CheckTransfer(await ReadReplyAsync().ConfigureAwait(false));
        }

        private static void CheckTransfer(Reply r)
        {
            if (r.Code / 100 != 2) throw new FtpReplyException(r.Code, r.Text);
        }

        /// <summary>Connexion de données en mode passif (PASV en IPv4, EPSV en IPv6 ou si PASV est refusé), puis la
        /// commande de transfert ; chiffrée (TLS) en FTPS.</summary>
        private async Task<(System.Net.Sockets.TcpClient Data, Stream Stream)> OpenDataAsync(string command)
        {
            var endpoint = await PassiveEndpointAsync().ConfigureAwait(false);
            var data = new System.Net.Sockets.TcpClient(endpoint.AddressFamily);
            try
            {
                await data.ConnectAsync(endpoint, _ct).ConfigureAwait(false);
                var r = await CommandAsync(command).ConfigureAwait(false);
                if (r.Code is not (125 or 150)) throw new FtpReplyException(r.Code, r.Text);
                Stream stream = data.GetStream();
                if (_store._tls)
                {
                    var tls = new System.Net.Security.SslStream(stream, leaveInnerStreamOpen: false);
                    await tls.AuthenticateAsClientAsync(_store.TlsOptions(), _ct).ConfigureAwait(false);
                    stream = tls;
                }
                return (data, stream);
            }
            catch
            {
                data.Dispose();
                throw;
            }
        }

        private async Task<IPEndPoint> PassiveEndpointAsync()
        {
            var server = ServerAddress;
            if (server.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            {
                var r = await CommandAsync("PASV").ConfigureAwait(false);
                if (r.Code == 227)
                {
                    var m = System.Text.RegularExpressions.Regex.Match(r.Text, @"(\d+),(\d+),(\d+),(\d+),(\d+),(\d+)");
                    if (!m.Success) throw new FtpReplyException(r.Code, r.Text);
                    int N(int i) => int.Parse(m.Groups[i].Value, System.Globalization.CultureInfo.InvariantCulture);
                    // Toujours l'adresse du serveur de la connexion de commande (comme curl), seul le port de la réponse
                    // compte : un serveur malveillant (ou un intermédiaire sur FTP en clair) pouvait faire ouvrir une
                    // connexion vers une autre machine du réseau. Couvre aussi le serveur qui annonce son adresse privée.
                    return new IPEndPoint(server, N(5) * 256 + N(6));
                }
                if (r.Code is not (500 or 501 or 502 or 504)) throw new FtpReplyException(r.Code, r.Text);
            }
            var e = await CommandAsync("EPSV").ConfigureAwait(false);
            var em = System.Text.RegularExpressions.Regex.Match(e.Text, @"\(([^\d\s])\1\1(\d+)\1\)");
            if (e.Code != 229 || !em.Success) throw new FtpReplyException(e.Code, e.Text);
            return new IPEndPoint(server, int.Parse(em.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture));
        }

        private static void Check(Reply r, params int[] expected)
        {
            if (Array.IndexOf(expected, r.Code) < 0) throw new FtpReplyException(r.Code, r.Text);
        }

        public async Task<Reply> CommandAsync(string command)
        {
            await _stream.WriteAsync(System.Text.Encoding.UTF8.GetBytes(command + "\r\n"), _ct).ConfigureAwait(false);
            await _stream.FlushAsync(_ct).ConfigureAwait(false);
            return await ReadReplyAsync().ConfigureAwait(false);
        }

        /// <summary>Réponse du serveur : « 123 texte », ou plusieurs lignes « 123-… » terminées par « 123 … ».</summary>
        private async Task<Reply> ReadReplyAsync()
        {
            var first = await ReadLineAsync().ConfigureAwait(false);
            if (first.Length < 3 || !int.TryParse(first.AsSpan(0, 3), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var code))
                throw new IOException("Réponse FTP illisible : " + first);
            var text = first;
            if (first.Length > 3 && first[3] == '-')
            {
                var end = first[..3] + " ";
                string line;
                do { line = await ReadLineAsync().ConfigureAwait(false); } while (!line.StartsWith(end, StringComparison.Ordinal));
                text = line;
            }
            return new Reply(code, text.Trim());
        }

        private async Task<string> ReadLineAsync()
        {
            using var line = new MemoryStream();
            while (true)
            {
                if (_bufferPos == _bufferLength)
                {
                    _bufferLength = await _stream.ReadAsync(_buffer, _ct).ConfigureAwait(false);
                    _bufferPos = 0;
                    if (_bufferLength == 0) throw new IOException("Connexion fermée par le serveur FTP.");
                }
                var b = _buffer[_bufferPos++];
                if (b == '\n') break;
                if (line.Length > 8192) throw new IOException("Réponse FTP trop longue.");
                line.WriteByte(b);
            }
            return System.Text.Encoding.UTF8.GetString(line.GetBuffer(), 0, (int)line.Length).TrimEnd('\r');
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                if (_tcp.Connected)
                {
                    using var quick = new CancellationTokenSource(TimeSpan.FromSeconds(2));
                    await _stream.WriteAsync("QUIT\r\n"u8.ToArray(), quick.Token).ConfigureAwait(false);
                }
            }
            catch { /* fermeture de toute façon */ }
            try { await _stream.DisposeAsync().ConfigureAwait(false); } catch { /* ignoré */ }
            _tcp.Dispose();
        }
    }
}

// ───────────── SFTP (SSH) ─────────────

/// <summary>SFTP : une connexion SSH par synchronisation (fermée par Dispose). Authentification par mot de passe ou par
/// clé privée. La clé du serveur est relevée à la première connexion puis exigée : si elle change, la connexion est
/// refusée (comme le fait ssh avec known_hosts).</summary>
internal sealed class SftpStore : IRemoteStore, IDisposable
{
    private readonly string _host;
    private readonly int _port;
    private readonly string _dir;
    private readonly string _user;
    private readonly string? _password;
    private readonly string? _privateKey;
    private readonly string? _expectedHostKey;
    private readonly object _gate = new();
    private Renci.SshNet.SftpClient? _client;
    private bool _hostKeyRefused;

    public string? ServerIdentity { get; private set; }

    public SftpStore(RemoteStoreOptions o)
    {
        if (!Uri.TryCreate(o.Location.Trim(), UriKind.Absolute, out var u) || u.Scheme != "sftp" || string.IsNullOrEmpty(u.Host))
            throw new InvalidOperationException(Localization.Loc.T("Remote.ErrSftpUrl"));
        _host = u.Host;
        _port = u.Port > 0 ? u.Port : 22;
        // sftp://serveur/chemin : chemin depuis la racine du serveur ; sftp://serveur/~/chemin : depuis le dossier personnel.
        var path = Uri.UnescapeDataString(u.AbsolutePath);
        _dir = path == "/~" || path.StartsWith("/~/", StringComparison.Ordinal) ? path.Length > 3 ? path[3..].TrimEnd('/') : "" : path.Length > 1 ? path.TrimEnd('/') : "/";
        _user = !string.IsNullOrEmpty(o.UserName) ? o.UserName : Uri.UnescapeDataString(u.UserInfo.Split(':')[0]);
        if (string.IsNullOrEmpty(_user)) throw new UnauthorizedAccessException(Localization.Loc.T("Remote.ErrAuth"));
        _password = o.Password;
        _privateKey = string.IsNullOrWhiteSpace(o.PrivateKey) ? null : o.PrivateKey;
        _expectedHostKey = o.HostKey;
        _probeOnly = o.ProbeHostKey && o.HostKey is null;
    }

    /// <summary>Lecture de la clé du serveur seulement (connexion arrêtée avant l'authentification).</summary>
    private readonly bool _probeOnly;
    private bool _probed;

    private string PathOf(string name) => _dir.Length == 0 ? name : _dir == "/" ? "/" + name : _dir + "/" + name;

    private Renci.SshNet.AuthenticationMethod[] AuthMethods()
    {
        if (_privateKey is not null)
        {
            Renci.SshNet.PrivateKeyFile key;
            try
            {
                using var ms = new MemoryStream(Encoding.UTF8.GetBytes(_privateKey));
                key = string.IsNullOrEmpty(_password) ? new Renci.SshNet.PrivateKeyFile(ms) : new Renci.SshNet.PrivateKeyFile(ms, _password);
            }
            catch (Exception ex) when (ex is Renci.SshNet.Common.SshException or ArgumentException or InvalidOperationException or FormatException or NotSupportedException)
            {
                throw new UnauthorizedAccessException(Localization.Loc.T("Remote.ErrKeyFile"), ex);
            }
            return new Renci.SshNet.AuthenticationMethod[] { new Renci.SshNet.PrivateKeyAuthenticationMethod(_user, key) };
        }
        // Mot de passe : méthode « password », ou « keyboard-interactive » (seule acceptée par certains serveurs).
        var interactive = new Renci.SshNet.KeyboardInteractiveAuthenticationMethod(_user);
        interactive.AuthenticationPrompt += (_, e) =>
        {
            foreach (var prompt in e.Prompts) prompt.Response = _password ?? "";
        };
        return new Renci.SshNet.AuthenticationMethod[] { new Renci.SshNet.PasswordAuthenticationMethod(_user, _password ?? ""), interactive };
    }

    private async Task<Renci.SshNet.SftpClient> ClientAsync(CancellationToken ct)
    {
        lock (_gate) if (_client is { IsConnected: true } c) return c;
        var info = new Renci.SshNet.ConnectionInfo(_host, _port, _user, AuthMethods()) { Timeout = TimeSpan.FromSeconds(15) };
        var client = new Renci.SshNet.SftpClient(info) { OperationTimeout = TimeSpan.FromSeconds(30) };
        client.HostKeyReceived += (_, e) =>
        {
            ServerIdentity = e.HostKeyName + " SHA256:" + e.FingerPrintSHA256;
            if (_probeOnly)
            {
                e.CanTrust = false;
                _probed = true;
                return;
            }
            e.CanTrust = _expectedHostKey is null || string.Equals(_expectedHostKey, ServerIdentity, StringComparison.Ordinal);
            _hostKeyRefused = !e.CanTrust;
        };
        try
        {
            await client.ConnectAsync(ct).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            client.Dispose();
            throw Explain(ex);
        }
        lock (_gate)
        {
            _client?.Dispose();
            _client = client;
        }
        return client;
    }

    private Exception Explain(Exception ex) => ex switch
    {
        _ when _probed && ServerIdentity is { } probed => new HostKeyProbeException(probed),
        _ when _hostKeyRefused => new InvalidDataException(Localization.Loc.T("Remote.ErrHostKeyChanged", ServerIdentity ?? "?")),
        OperationCanceledException => ex,
        UnauthorizedAccessException => ex,
        Renci.SshNet.Common.SshAuthenticationException => new UnauthorizedAccessException(Localization.Loc.T("Remote.ErrAuth"), ex),
        Renci.SshNet.Common.SftpPermissionDeniedException => new UnauthorizedAccessException(Localization.Loc.T("Remote.ErrSftp", ex.Message), ex),
        Renci.SshNet.Common.SshOperationTimeoutException => new TimeoutException(Localization.Loc.T("Remote.ErrTimeout"), ex),
        // Serveur injoignable, connexion coupée : stockage hors ligne.
        _ => new IOException(Localization.Loc.T("Remote.ErrSftp", ex.Message), ex),
    };

    private async Task<T> Run<T>(Func<Renci.SshNet.SftpClient, Task<T>> action, CancellationToken ct)
    {
        try { return await action(await ClientAsync(ct).ConfigureAwait(false)).ConfigureAwait(false); }
        // Erreurs déjà expliquées (ou d'entrée-sortie) gardées telles quelles ; celles de SSH.NET traduites.
        catch (Exception ex) when (ex is not (UnauthorizedAccessException or InvalidDataException or TimeoutException
                                       or OperationCanceledException or IOException or InvalidOperationException))
        {
            throw Explain(ex);
        }
    }

    private static async Task<string?> VersionOf(Renci.SshNet.SftpClient c, string path, CancellationToken ct)
    {
        try
        {
            var a = await c.GetAttributesAsync(path, ct).ConfigureAwait(false);
            return a.IsDirectory ? null : a.LastWriteTimeUtc.Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":" + a.Size;
        }
        catch (Renci.SshNet.Common.SftpPathNotFoundException) { return null; }
    }

    public Task<RemoteFile?> ReadAsync(string name, CancellationToken ct) => Run(async c =>
    {
        var path = PathOf(name);
        var version = await VersionOf(c, path, ct).ConfigureAwait(false);
        if (version is null) return null;
        using var ms = new LimitedWriteStream(RemoteLimits.MaxFileBytes);
        try { await c.DownloadFileAsync(path, ms, ct).ConfigureAwait(false); }
        catch (Renci.SshNet.Common.SftpPathNotFoundException) { return null; }
        return (RemoteFile?)new RemoteFile(ms.ToArray(), version);
    }, ct);

    public Task<string?> VersionAsync(string name, CancellationToken ct) => Run(c => VersionOf(c, PathOf(name), ct), ct);

    public Task<string?> WriteAsync(string name, byte[] data, CancellationToken ct) => Run(async c =>
    {
        var path = PathOf(name);
        var tmp = path + "." + Guid.NewGuid().ToString("N")[..8] + ".tmp";
        using (var ms = new MemoryStream(data)) await c.UploadFileAsync(ms, tmp, ct).ConfigureAwait(false);
        await Task.Run(() =>
        {
            // Renommage POSIX (extension OpenSSH) : remplace le fichier d'un coup. Sinon, suppression puis renommage.
            try { c.RenameFile(tmp, path, isPosix: true); }
            catch (Renci.SshNet.Common.SshException) when (!ct.IsCancellationRequested)
            {
                try { c.DeleteFile(path); } catch (Renci.SshNet.Common.SftpPathNotFoundException) { }
                c.RenameFile(tmp, path);
            }
        }, ct).ConfigureAwait(false);
        return await VersionOf(c, path, ct).ConfigureAwait(false);
    }, ct);

    public Task TestAsync(CancellationToken ct, bool createFolder = true) => Run(async c =>
    {
        // Dossier absent : on le crée (le dernier niveau seulement), à la création d'une configuration seulement.
        if (_dir.Length > 0 && _dir != "/")
        {
            Renci.SshNet.Sftp.ISftpFile? info = null;
            try { info = await c.GetAsync(_dir, ct).ConfigureAwait(false); }
            catch (Renci.SshNet.Common.SftpPathNotFoundException) { }
            if (info is null && !createFolder) throw new InvalidOperationException(Localization.Loc.T("Remote.ErrNoFolder"));
            if (info is null) await c.CreateDirectoryAsync(_dir, ct).ConfigureAwait(false);
            else if (!info.IsDirectory) throw new InvalidOperationException(Localization.Loc.T("Remote.ErrSftp", _dir));
        }
        // Droit d'écriture : petit fichier témoin, aussitôt supprimé.
        var probe = PathOf(".milftv-test-" + Guid.NewGuid().ToString("N")[..8]);
        using (var ms = new MemoryStream("ok"u8.ToArray())) await c.UploadFileAsync(ms, probe, ct).ConfigureAwait(false);
        await c.DeleteFileAsync(probe, ct).ConfigureAwait(false);
        return true;
    }, ct);

    public void Dispose()
    {
        lock (_gate)
        {
            try { _client?.Dispose(); } catch { /* connexion déjà coupée */ }
            _client = null;
        }
    }
}

/// <summary>Limites des fichiers lus dans un stockage distant (non fiable : en-tête non authentifié, paquet chiffré).</summary>
internal static class RemoteLimits
{
    public const long MaxFileBytes = 64L * 1024 * 1024;
}

/// <summary>Mémoire tampon en écriture qui refuse (IOException) d'aller au-delà d'une taille donnée : un serveur SFTP ne
/// doit pas pouvoir saturer la mémoire.</summary>
internal sealed class LimitedWriteStream(long maxBytes) : MemoryStream
{
    public override void Write(byte[] buffer, int offset, int count) { Check(count); base.Write(buffer, offset, count); }
    public override void Write(ReadOnlySpan<byte> buffer) { Check(buffer.Length); base.Write(buffer); }
    public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken ct) { Check(count); return base.WriteAsync(buffer, offset, count, ct); }
    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken ct = default) { Check(buffer.Length); return base.WriteAsync(buffer, ct); }
    public override void WriteByte(byte value) { Check(1); base.WriteByte(value); }
    private void Check(int count)
    {
        if (Length + count > maxBytes) throw new IOException(Localization.Loc.T("Err.TooLarge", maxBytes / (1024 * 1024)));
    }
}
