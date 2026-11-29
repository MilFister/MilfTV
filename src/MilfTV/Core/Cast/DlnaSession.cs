using System.Globalization;
using System.Net;
using System.Security;
using System.Text;
using System.Xml.Linq;

namespace MilfTV.Core.Cast;

/// <summary>Lecteur DLNA / UPnP (« MediaRenderer ») : commandes SOAP sur HTTP au service AVTransport (adresse, lecture,
/// pause, position) et RenderingControl (volume). L'appareil lit lui-même l'adresse du flux.</summary>
internal sealed class DlnaSession(CastDevice device) : ICastSession
{
    private const string AvTransport = "urn:schemas-upnp-org:service:AVTransport:1";
    private const string RenderingControl = "urn:schemas-upnp-org:service:RenderingControl:1";
    private static readonly HttpClient Http = new(new SocketsHttpHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(10) };
    private double? _volume;
    private double _duration;

    public CastDevice Device { get; } = device;

    public async Task LoadAsync(CastMedia media, double startSeconds, CancellationToken ct)
    {
        // Certains téléviseurs refusent une nouvelle adresse pendant une lecture : arrêt d'abord (erreur ignorée).
        try { await AvAsync("Stop", "", ct).ConfigureAwait(false); } catch (CastException) { }
        var metadata = Didl(media);
        await AvAsync("SetAVTransportURI",
            $"<CurrentURI>{Esc(media.Url)}</CurrentURI><CurrentURIMetaData>{Esc(metadata)}</CurrentURIMetaData>", ct).ConfigureAwait(false);
        await AvAsync("Play", "<Speed>1</Speed>", ct).ConfigureAwait(false);
        _duration = 0;
        if (media.IsLive || startSeconds < 5) return;
        // Reprise : beaucoup de lecteurs n'acceptent la recherche qu'une fois la lecture commencée.
        for (var i = 0; i < 30; i++)
        {
            await Task.Delay(500, ct).ConfigureAwait(false);
            if ((await GetStatusAsync(ct).ConfigureAwait(false)).State == CastState.Playing) break;
        }
        try { await SeekAsync(startSeconds, ct).ConfigureAwait(false); }
        catch (CastException ex) { Log.Warn("DLNA : reprise à la position impossible : " + ex.Message); }
    }

    public Task PlayAsync(CancellationToken ct) => AvAsync("Play", "<Speed>1</Speed>", ct);
    public Task PauseAsync(CancellationToken ct) => AvAsync("Pause", "", ct);
    public Task StopAsync(CancellationToken ct) => AvAsync("Stop", "", ct);

    public Task SeekAsync(double seconds, CancellationToken ct) =>
        AvAsync("Seek", $"<Unit>REL_TIME</Unit><Target>{FormatTime(seconds)}</Target>", ct);

    public async Task SetVolumeAsync(double level, CancellationToken ct)
    {
        if (Device.RenderingControlUrl is null) return;
        var value = (int)Math.Round(Math.Clamp(level, 0, 1) * 100);
        await SoapAsync(Device.RenderingControlUrl, RenderingControl, "SetVolume",
            $"<InstanceID>0</InstanceID><Channel>Master</Channel><DesiredVolume>{value}</DesiredVolume>", ct).ConfigureAwait(false);
        _volume = value / 100.0;
    }

    public async Task<CastStatus> GetStatusAsync(CancellationToken ct)
    {
        var transport = await AvAsync("GetTransportInfo", "", ct).ConfigureAwait(false);
        var position = await AvAsync("GetPositionInfo", "", ct).ConfigureAwait(false);
        var state = Value(transport, "CurrentTransportState") switch
        {
            "PLAYING" => CastState.Playing,
            "PAUSED_PLAYBACK" or "PAUSED_RECORDING" => CastState.Paused,
            "TRANSITIONING" => CastState.Buffering,
            "STOPPED" => CastState.Idle,
            "NO_MEDIA_PRESENT" => CastState.Idle,
            _ => CastState.Idle,
        };
        var status = Value(transport, "CurrentTransportStatus");
        var duration = ParseTime(Value(position, "TrackDuration"));
        if (duration > 0) _duration = duration;
        if (_volume is null && Device.RenderingControlUrl is not null)
        {
            try
            {
                var v = await SoapAsync(Device.RenderingControlUrl, RenderingControl, "GetVolume", "<InstanceID>0</InstanceID><Channel>Master</Channel>", ct).ConfigureAwait(false);
                if (int.TryParse(Value(v, "CurrentVolume"), out var cv)) _volume = cv / 100.0;
            }
            catch (CastException) { _volume = -1; } // volume non pris en charge : on ne redemande pas
        }
        return new CastStatus(state == CastState.Idle && status == "ERROR_OCCURRED" ? CastState.Error : state,
            ParseTime(Value(position, "RelTime")), _duration, _volume is >= 0 ? _volume : null,
            status == "ERROR_OCCURRED" ? Localization.Loc.T("Cast.ErrPlayback") : null);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    // ───────────── SOAP ─────────────

    private Task<XElement> AvAsync(string action, string args, CancellationToken ct) =>
        SoapAsync(Device.AvTransportUrl!, AvTransport, action, "<InstanceID>0</InstanceID>" + args, ct);

    private async Task<XElement> SoapAsync(string url, string service, string action, string args, CancellationToken ct)
    {
        var body = "<?xml version=\"1.0\" encoding=\"utf-8\"?>"
                   + "<s:Envelope xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\" s:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\">"
                   + $"<s:Body><u:{action} xmlns:u=\"{service}\">{args}</u:{action}></s:Body></s:Envelope>";
        using var req = new HttpRequestMessage(HttpMethod.Post, url) { Content = new StringContent(body, Encoding.UTF8, "text/xml") };
        req.Content.Headers.ContentType!.CharSet = "\"utf-8\"";
        req.Headers.TryAddWithoutValidation("SOAPACTION", $"\"{service}#{action}\"");
        HttpResponseMessage resp;
        try { resp = await Http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !ct.IsCancellationRequested)
        {
            throw new CastException(Localization.Loc.T("Cast.ErrNoAnswer", Device.Name), ex);
        }
        using (resp)
        {
            var text = await Core.Http.ReadStringAsync(resp.Content, 1024 * 1024, ct).ConfigureAwait(false);
            XElement? root = null;
            try { root = XElement.Parse(text); } catch { /* réponse non XML */ }
            if (!resp.IsSuccessStatusCode)
            {
                var detail = root is null ? null : Value(root, "errorDescription") ?? Value(root, "errorCode");
                Log.Warn($"DLNA {action} : HTTP {(int)resp.StatusCode}{(detail is null ? "" : " — " + detail)}");
                throw new CastException(action == "SetAVTransportURI" ? Localization.Loc.T("Cast.ErrFormat", Device.Name)
                    : Localization.Loc.T("Cast.ErrCommand", Device.Name, detail ?? ((int)resp.StatusCode).ToString(CultureInfo.InvariantCulture)));
            }
            return root ?? new XElement("empty");
        }
    }

    private static string? Value(XElement root, string name) =>
        root.Descendants().FirstOrDefault(e => e.Name.LocalName == name)?.Value.Trim();

    private static string Esc(string s) => SecurityElement.Escape(s) ?? "";

    /// <summary>Description DIDL-Lite du média : titre, type, affiche et adresse avec son type MIME.</summary>
    private static string Didl(CastMedia media)
    {
        var mime = media.ContentType == "application/x-mpegURL" ? "application/vnd.apple.mpegurl" : media.ContentType;
        var sb = new StringBuilder();
        sb.Append("<DIDL-Lite xmlns=\"urn:schemas-upnp-org:metadata-1-0/DIDL-Lite/\" xmlns:dc=\"http://purl.org/dc/elements/1.1/\" ")
          .Append("xmlns:upnp=\"urn:schemas-upnp-org:metadata-1-0/upnp/\">")
          .Append("<item id=\"0\" parentID=\"-1\" restricted=\"1\">")
          .Append("<dc:title>").Append(Esc(media.Title)).Append("</dc:title>")
          .Append("<upnp:class>object.item.videoItem").Append(media.IsLive ? ".videoBroadcast" : "").Append("</upnp:class>");
        if (!string.IsNullOrWhiteSpace(media.ImageUrl)) sb.Append("<upnp:albumArtURI>").Append(Esc(media.ImageUrl)).Append("</upnp:albumArtURI>");
        sb.Append("<res protocolInfo=\"http-get:*:").Append(mime).Append(":*\">").Append(Esc(media.Url)).Append("</res>")
          .Append("</item></DIDL-Lite>");
        return sb.ToString();
    }

    private static string FormatTime(double seconds)
    {
        var t = TimeSpan.FromSeconds(Math.Max(0, seconds));
        return $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}";
    }

    /// <summary>Durée « H:MM:SS » (avec ou sans fractions) ; 0 si absente ou « NOT_IMPLEMENTED ».</summary>
    private static double ParseTime(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return 0;
        var parts = value.Split(':');
        if (parts.Length != 3) return 0;
        return int.TryParse(parts[0], out var h) && int.TryParse(parts[1], out var m)
               && double.TryParse(parts[2].Split('/')[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var s)
            ? h * 3600 + m * 60 + s : 0;
    }
}
