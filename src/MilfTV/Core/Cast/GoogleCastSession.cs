using System.Collections.Concurrent;
using System.Net.Security;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MilfTV.Core.Cast;

/// <summary>Google Cast (protocole « CASTV2 ») : connexion TLS au port 8009 de l'appareil, messages Protocol Buffers
/// (CastMessage) précédés de leur longueur, contenant du JSON. Le média est lu par le récepteur par défaut de Google
/// (« Default Media Receiver »), qui charge lui-même l'adresse du flux.</summary>
internal sealed class GoogleCastSession : ICastSession
{
    private const string NsConnection = "urn:x-cast:com.google.cast.tp.connection";
    private const string NsHeartbeat = "urn:x-cast:com.google.cast.tp.heartbeat";
    private const string NsReceiver = "urn:x-cast:com.google.cast.receiver";
    private const string NsMedia = "urn:x-cast:com.google.cast.media";
    private const string DefaultMediaReceiver = "CC1AD845";
    private const string Sender = "sender-milftv";
    private const string ReceiverPlatform = "receiver-0";

    private readonly TcpClient _tcp;
    private readonly SslStream _ssl;
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private readonly ConcurrentDictionary<int, TaskCompletionSource<JsonElement>> _pending = new();
    private readonly CancellationTokenSource _life = new();
    private int _requestId;
    private string? _transportId;
    private string? _appSessionId;
    private long? _mediaSessionId;
    private double? _volume;
    private CastStatus _last = new(CastState.Idle, 0, 0, null);

    public CastDevice Device { get; }

    private GoogleCastSession(CastDevice device, TcpClient tcp, SslStream ssl)
    {
        Device = device;
        _tcp = tcp;
        _ssl = ssl;
    }

    public static async Task<GoogleCastSession> ConnectAsync(CastDevice device, CancellationToken ct)
    {
        var tcp = new TcpClient();
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(8));
            await tcp.ConnectAsync(device.Address, device.Port, timeout.Token).ConfigureAwait(false);
            // Certificat propre à chaque appareil, signé par Google pour l'appareil : il n'est pas lié à un nom de domaine.
            var ssl = new SslStream(tcp.GetStream(), false, (_, _, _, _) => true);
            await ssl.AuthenticateAsClientAsync(new SslClientAuthenticationOptions { TargetHost = device.Address.ToString() }, timeout.Token).ConfigureAwait(false);
            var session = new GoogleCastSession(device, tcp, ssl);
            session.Start();
            await session.SendAsync(NsConnection, ReceiverPlatform, new JsonObject { ["type"] = "CONNECT" }, ct).ConfigureAwait(false);
            return session;
        }
        catch (Exception ex) when (ex is SocketException or IOException or OperationCanceledException or System.Security.Authentication.AuthenticationException)
        {
            tcp.Dispose();
            if (ex is OperationCanceledException && ct.IsCancellationRequested) throw;
            throw new CastException(Localization.Loc.T("Cast.ErrConnect", device.Name), ex);
        }
    }

    private void Start()
    {
        _ = Task.Run(ReadLoopAsync);
        _ = Task.Run(async () =>
        {
            // Battement de cœur : sans PING régulier, l'appareil ferme la connexion.
            while (!_life.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(5000, _life.Token).ConfigureAwait(false);
                    await SendAsync(NsHeartbeat, ReceiverPlatform, new JsonObject { ["type"] = "PING" }, _life.Token).ConfigureAwait(false);
                }
                catch { return; }
            }
        });
    }

    // ───────────── Commandes ─────────────

    public async Task LoadAsync(CastMedia media, double startSeconds, CancellationToken ct)
    {
        await EnsureReceiverAsync(ct).ConfigureAwait(false);
        // Nouveau média : l'état (durée surtout) du précédent ne doit pas rester.
        _mediaSessionId = null;
        _last = new CastStatus(CastState.Loading, media.IsLive ? 0 : startSeconds, 0, _volume);
        var metadata = new JsonObject { ["metadataType"] = 0, ["title"] = media.Title };
        if (!string.IsNullOrWhiteSpace(media.Subtitle)) metadata["subtitle"] = media.Subtitle;
        if (!string.IsNullOrWhiteSpace(media.ImageUrl)) metadata["images"] = new JsonArray(new JsonObject { ["url"] = media.ImageUrl });
        var load = new JsonObject
        {
            ["type"] = "LOAD",
            ["sessionId"] = _appSessionId,
            ["autoplay"] = true,
            ["currentTime"] = media.IsLive ? 0 : Math.Max(0, startSeconds),
            ["media"] = new JsonObject
            {
                ["contentId"] = media.Url,
                ["contentUrl"] = media.Url,
                ["streamType"] = media.IsLive ? "LIVE" : "BUFFERED",
                ["contentType"] = media.ContentType,
                ["metadata"] = metadata,
            },
        };
        var reply = await RequestAsync(NsMedia, _transportId!, load, ct, TimeSpan.FromSeconds(30)).ConfigureAwait(false);
        var type = reply.TryGetProperty("type", out var t) ? t.GetString() : null;
        if (type is "LOAD_FAILED" or "LOAD_CANCELLED" or "INVALID_REQUEST")
        {
            var reason = reply.TryGetProperty("reason", out var r) ? r.GetString() : null;
            Log.Warn($"Google Cast : chargement refusé ({type}{(reason is null ? "" : ", " + reason)}) — {media.ContentType}");
            throw new CastException(Localization.Loc.T("Cast.ErrFormat", Device.Name));
        }
    }

    /// <summary>Lance le récepteur par défaut s'il ne tourne pas déjà, et s'y connecte.</summary>
    private async Task EnsureReceiverAsync(CancellationToken ct)
    {
        var status = await RequestAsync(NsReceiver, ReceiverPlatform, new JsonObject { ["type"] = "GET_STATUS" }, ct).ConfigureAwait(false);
        if (!FindApp(status))
        {
            await RequestAsync(NsReceiver, ReceiverPlatform, new JsonObject { ["type"] = "LAUNCH", ["appId"] = DefaultMediaReceiver }, ct, TimeSpan.FromSeconds(20)).ConfigureAwait(false);
            // La réponse au lancement ne contient pas toujours déjà l'application : on redemande l'état.
            for (var i = 0; i < 20 && _transportId is null; i++)
            {
                await Task.Delay(500, ct).ConfigureAwait(false);
                FindApp(await RequestAsync(NsReceiver, ReceiverPlatform, new JsonObject { ["type"] = "GET_STATUS" }, ct).ConfigureAwait(false));
            }
        }
        if (_transportId is null) throw new CastException(Localization.Loc.T("Cast.ErrConnect", Device.Name));
        await SendAsync(NsConnection, _transportId, new JsonObject { ["type"] = "CONNECT" }, ct).ConfigureAwait(false);
    }

    private bool FindApp(JsonElement receiverStatus)
    {
        if (!receiverStatus.TryGetProperty("status", out var status)) return false;
        ReadVolume(status);
        if (!status.TryGetProperty("applications", out var apps) || apps.ValueKind != JsonValueKind.Array) return false;
        foreach (var app in apps.EnumerateArray())
        {
            if (app.TryGetProperty("appId", out var id) && id.GetString() == DefaultMediaReceiver)
            {
                _transportId = app.TryGetProperty("transportId", out var tr) ? tr.GetString() : null;
                _appSessionId = app.TryGetProperty("sessionId", out var s) ? s.GetString() : null;
                return _transportId is not null;
            }
        }
        return false;
    }

    private void ReadVolume(JsonElement status)
    {
        if (status.TryGetProperty("volume", out var v) && v.TryGetProperty("level", out var level) && level.ValueKind == JsonValueKind.Number)
            _volume = level.GetDouble();
    }

    private Task MediaCommandAsync(string type, CancellationToken ct, Action<JsonObject>? extra = null)
    {
        if (_transportId is null || _mediaSessionId is null) return Task.CompletedTask;
        var payload = new JsonObject { ["type"] = type, ["mediaSessionId"] = _mediaSessionId };
        extra?.Invoke(payload);
        return RequestAsync(NsMedia, _transportId, payload, ct);
    }

    public Task PlayAsync(CancellationToken ct) => MediaCommandAsync("PLAY", ct);
    public Task PauseAsync(CancellationToken ct) => MediaCommandAsync("PAUSE", ct);
    public Task SeekAsync(double seconds, CancellationToken ct) => MediaCommandAsync("SEEK", ct, p => p["currentTime"] = Math.Max(0, seconds));

    public Task SetVolumeAsync(double level, CancellationToken ct) =>
        RequestAsync(NsReceiver, ReceiverPlatform, new JsonObject { ["type"] = "SET_VOLUME", ["volume"] = new JsonObject { ["level"] = Math.Clamp(level, 0, 1) } }, ct);

    public async Task<CastStatus> GetStatusAsync(CancellationToken ct)
    {
        if (_transportId is null) return _last;
        await RequestAsync(NsMedia, _transportId, new JsonObject { ["type"] = "GET_STATUS" }, ct).ConfigureAwait(false);
        return _last;
    }

    public async Task StopAsync(CancellationToken ct)
    {
        if (_appSessionId is null) return;
        await RequestAsync(NsReceiver, ReceiverPlatform, new JsonObject { ["type"] = "STOP", ["sessionId"] = _appSessionId }, ct).ConfigureAwait(false);
        _transportId = null;
        _mediaSessionId = null;
    }

    // ───────────── État ─────────────

    private void OnMediaStatus(JsonElement payload)
    {
        if (!payload.TryGetProperty("status", out var list) || list.ValueKind != JsonValueKind.Array) return;
        var items = list.EnumerateArray().ToList();
        if (items.Count == 0)
        {
            _last = _last with { State = _mediaSessionId is null ? CastState.Idle : _last.State };
            return;
        }
        var s = items[0];
        if (s.TryGetProperty("mediaSessionId", out var id) && id.ValueKind == JsonValueKind.Number) _mediaSessionId = id.GetInt64();
        var player = s.TryGetProperty("playerState", out var ps) ? ps.GetString() : null;
        var idle = s.TryGetProperty("idleReason", out var ir) ? ir.GetString() : null;
        var position = s.TryGetProperty("currentTime", out var ctm) && ctm.ValueKind == JsonValueKind.Number ? ctm.GetDouble() : _last.Position;
        // Durée : donnée avec le média (absente pour un direct) ; les mises à jour sans média gardent la dernière connue.
        var duration = _last.Duration;
        if (s.TryGetProperty("media", out var media))
            duration = media.TryGetProperty("duration", out var d) && d.ValueKind == JsonValueKind.Number ? d.GetDouble() : 0;
        if (s.TryGetProperty("volume", out var vol) && vol.TryGetProperty("level", out var lv) && lv.ValueKind == JsonValueKind.Number)
            _volume ??= lv.GetDouble();
        var state = player switch
        {
            "PLAYING" => CastState.Playing,
            "PAUSED" => CastState.Paused,
            "BUFFERING" => CastState.Buffering,
            "LOADING" => CastState.Loading,
            "IDLE" when idle == "FINISHED" => CastState.Ended,
            "IDLE" when idle == "ERROR" => CastState.Error,
            _ => CastState.Idle,
        };
        _last = new CastStatus(state, position, duration, _volume, state == CastState.Error ? Localization.Loc.T("Cast.ErrPlayback") : null);
    }

    // ───────────── Transport ─────────────

    private async Task<JsonElement> RequestAsync(string ns, string destination, JsonObject payload, CancellationToken ct, TimeSpan? timeout = null)
    {
        var id = Interlocked.Increment(ref _requestId);
        payload["requestId"] = id;
        var tcs = new TaskCompletionSource<JsonElement>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pending[id] = tcs;
        try
        {
            await SendAsync(ns, destination, payload, ct).ConfigureAwait(false);
            return await tcs.Task.WaitAsync(timeout ?? TimeSpan.FromSeconds(10), ct).ConfigureAwait(false);
        }
        catch (TimeoutException ex) { throw new CastException(Localization.Loc.T("Cast.ErrNoAnswer", Device.Name), ex); }
        finally { _pending.TryRemove(id, out _); }
    }

    private async Task SendAsync(string ns, string destination, JsonObject payload, CancellationToken ct)
    {
        var message = CastProtobuf.Encode(Sender, destination, ns, payload.ToJsonString());
        await _writeLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            var header = new byte[4];
            System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(header, (uint)message.Length);
            await _ssl.WriteAsync(header, ct).ConfigureAwait(false);
            await _ssl.WriteAsync(message, ct).ConfigureAwait(false);
            await _ssl.FlushAsync(ct).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException)
        {
            throw new CastException(Localization.Loc.T("Cast.ErrLost", Device.Name), ex);
        }
        finally { _writeLock.Release(); }
    }

    private async Task ReadLoopAsync()
    {
        var header = new byte[4];
        try
        {
            while (!_life.IsCancellationRequested)
            {
                await _ssl.ReadExactlyAsync(header, _life.Token).ConfigureAwait(false);
                var length = System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(header);
                if (length > 1 << 20) throw new IOException("message Google Cast trop long");
                var body = new byte[length];
                await _ssl.ReadExactlyAsync(body, _life.Token).ConfigureAwait(false);
                var (ns, source, text) = CastProtobuf.Decode(body);
                if (text is null) continue;
                using var doc = JsonDocument.Parse(text);
                var payload = doc.RootElement.Clone();
                var type = payload.TryGetProperty("type", out var t) ? t.GetString() : null;
                if (ns == NsHeartbeat && type == "PING")
                {
                    _ = SendAsync(NsHeartbeat, source ?? ReceiverPlatform, new JsonObject { ["type"] = "PONG" }, _life.Token);
                    continue;
                }
                if (ns == NsConnection && type == "CLOSE")
                {
                    if (source == _transportId) { _transportId = null; _mediaSessionId = null; _last = _last with { State = CastState.Idle }; }
                    continue;
                }
                if (ns == NsMedia && type == "MEDIA_STATUS") OnMediaStatus(payload);
                if (ns == NsReceiver && type == "RECEIVER_STATUS" && payload.TryGetProperty("status", out var st)) ReadVolume(st);
                if (payload.TryGetProperty("requestId", out var rid) && rid.ValueKind == JsonValueKind.Number
                    && _pending.TryRemove(rid.GetInt32(), out var tcs))
                    tcs.TrySetResult(payload);
            }
        }
        catch (Exception ex) when (!_life.IsCancellationRequested)
        {
            Log.Warn("Google Cast : connexion perdue (" + ex.Message + ")");
            _last = _last with { State = CastState.Error, Error = Localization.Loc.T("Cast.ErrLost", Device.Name) };
            foreach (var p in _pending.Values) p.TrySetException(new CastException(Localization.Loc.T("Cast.ErrLost", Device.Name), ex));
        }
        catch { /* fermeture demandée */ }
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            using var quick = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            if (_transportId is not null) await SendAsync(NsConnection, _transportId, new JsonObject { ["type"] = "CLOSE" }, quick.Token).ConfigureAwait(false);
            await SendAsync(NsConnection, ReceiverPlatform, new JsonObject { ["type"] = "CLOSE" }, quick.Token).ConfigureAwait(false);
        }
        catch { /* appareil déjà parti */ }
        _life.Cancel();
        try { await _ssl.DisposeAsync().ConfigureAwait(false); } catch { /* ignoré */ }
        _tcp.Dispose();
    }
}

/// <summary>Message « CastMessage » (Protocol Buffers) : version, expéditeur, destinataire, espace de noms, type de
/// contenu (0 = texte) et contenu JSON. Encodage écrit à la main : six champs, sans dépendance.</summary>
internal static class CastProtobuf
{
    public static byte[] Encode(string source, string destination, string ns, string payload)
    {
        using var ms = new MemoryStream();
        ms.WriteByte(0x08); ms.WriteByte(0);          // 1 : protocol_version = CASTV2_1_0
        WriteString(ms, 0x12, source);                 // 2 : source_id
        WriteString(ms, 0x1A, destination);            // 3 : destination_id
        WriteString(ms, 0x22, ns);                     // 4 : namespace
        ms.WriteByte(0x28); ms.WriteByte(0);          // 5 : payload_type = STRING
        WriteString(ms, 0x32, payload);                // 6 : payload_utf8
        return ms.ToArray();
    }

    private static void WriteString(Stream s, byte tag, string value)
    {
        var bytes = Encoding.UTF8.GetBytes(value);
        s.WriteByte(tag);
        WriteVarint(s, (ulong)bytes.Length);
        s.Write(bytes);
    }

    private static void WriteVarint(Stream s, ulong v)
    {
        while (v >= 0x80) { s.WriteByte((byte)(v | 0x80)); v >>= 7; }
        s.WriteByte((byte)v);
    }

    public static (string? Namespace, string? Source, string? Payload) Decode(byte[] data)
    {
        string? ns = null, source = null, payload = null;
        var p = 0;
        while (p < data.Length)
        {
            var key = ReadVarint(data, ref p);
            var field = (int)(key >> 3);
            switch ((int)(key & 7))
            {
                case 0: ReadVarint(data, ref p); break;
                case 2:
                    var len = (int)ReadVarint(data, ref p);
                    if (len < 0 || p + len > data.Length) return (ns, source, payload);
                    var text = field is 2 or 4 or 6 ? Encoding.UTF8.GetString(data, p, len) : null;
                    if (field == 2) source = text;
                    else if (field == 4) ns = text;
                    else if (field == 6) payload = text;
                    p += len;
                    break;
                case 1: p += 8; break;
                case 5: p += 4; break;
                default: return (ns, source, payload);
            }
        }
        return (ns, source, payload);
    }

    private static ulong ReadVarint(byte[] data, ref int p)
    {
        ulong v = 0;
        for (var shift = 0; p < data.Length && shift < 64; shift += 7)
        {
            var b = data[p++];
            v |= (ulong)(b & 0x7F) << shift;
            if ((b & 0x80) == 0) break;
        }
        return v;
    }
}
