using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using MilfTV.Core;
using MilfTV.Data;
using MilfTV.Localization;
using MilfTV.Providers;

namespace MilfTV.Recording;

/// <summary>Enregistreur HLS sans mpv, utilisé sous Android : la version Android de libmpv n'a pas de modules d'écriture,
/// donc pas de stream-record. Il télécharge les segments MPEG-TS de la variante choisie, dans l'ordre de leur numéro de
/// séquence, et les met bout à bout dans le fichier .ts (format conçu pour être concaténé). Les segments chiffrés en
/// AES-128 sont déchiffrés, les plages d'octets (EXT-X-BYTERANGE) prises en charge.
/// <para>Refusé avec un message clair : segments fMP4 (EXT-X-MAP) ou audio seul, protection SAMPLE-AES ou DRM, et son
/// diffusé dans une piste séparée que la variante ne contient pas (il faudrait un multiplexeur).</para></summary>
public sealed partial class RecordingService
{
    /// <summary>Taille maximale d'un segment (quelques Mo en pratique).</summary>
    private const long MaxHlsSegmentBytes = 64L * 1024 * 1024;

    /// <summary>Segments déjà publiés repris au début d'un direct : l'enregistrement commence un peu avant l'instant présent.</summary>
    private const int HlsLiveBacklog = 2;

    /// <summary>Flux HLS que cet enregistreur ne sait pas copier : erreur définitive, pas de nouvel essai.</summary>
    private sealed class HlsUnsupportedException(string message) : Exception(message) { }

    private sealed record HlsKey(string Url, byte[]? Iv);

    private sealed record HlsSegment(long Sequence, string Url, long? RangeOffset, long? RangeLength, HlsKey? Key);

    private sealed class HlsMediaPlaylist
    {
        public List<HlsSegment> Segments { get; } = new();
        public double TargetDuration { get; set; } = 6;
        public bool Ended { get; set; }
    }

    [GeneratedRegex(@"([A-Z0-9-]+)=(""[^""]*""|[^,]*)", RegexOptions.CultureInvariant)]
    private static partial Regex HlsAttributeRegex();

    private static Dictionary<string, string> HlsAttributes(string line)
    {
        var colon = line.IndexOf(':');
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (colon < 0) return map;
        foreach (Match m in HlsAttributeRegex().Matches(line, colon + 1))
            map[m.Groups[1].Value] = m.Groups[2].Value.Trim('"');
        return map;
    }

    private static async Task RecordHlsAsync(PlaybackInfo info, string file, RecordingEntry r, string? quality, CancellationToken ct)
    {
        await using var fs = new FileStream(file, FileMode.Append, FileAccess.Write, FileShare.Read, 1 << 16, true);
        var ua = info.UserAgent ?? SettingsStore.Current.DefaultUserAgent;
        var keys = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        string? mediaUrl = null;
        var separateAudio = false;
        var checkedFirst = false;
        long last = -1;
        int failures = 0, segmentFailures = 0;
        long failedSequence = -1;

        while (!ct.IsCancellationRequested)
        {
            var clock = Stopwatch.StartNew();
            TimeSpan wait;
            try
            {
                HlsMediaPlaylist? pl = null;
                var url = mediaUrl ?? info.Url;
                // Playlist maîtresse (éventuellement imbriquée) : choix de la variante d'après la qualité réglée.
                for (var depth = 0; pl is null; depth++)
                {
                    var (text, final) = await FetchHlsTextAsync(url, ua, info.Referrer, ct);
                    if (!text.TrimStart('﻿', ' ', '\r', '\n', '\t').StartsWith("#EXTM3U", StringComparison.Ordinal))
                        throw new InvalidDataException("réponse qui n'est pas une playlist HLS");
                    if (text.Contains("#EXT-X-STREAM-INF", StringComparison.OrdinalIgnoreCase))
                    {
                        if (depth >= 2) throw new HlsUnsupportedException(Loc.T("Rec.HlsUnsupportedFormat"));
                        (url, var audio) = PickHlsVariant(text, final, quality);
                        separateAudio |= audio;
                        Log.Info($"Enregistrement {r.Title} : variante HLS {Redact(url)}");
                        continue;
                    }
                    mediaUrl = final.AbsoluteUri;
                    pl = ParseHlsMedia(text, final);
                }

                var written = 0;
                if (pl.Segments.Count > 0)
                {
                    var first = pl.Segments[0].Sequence;
                    var newest = pl.Segments[^1].Sequence;
                    if (last < 0)
                        last = (pl.Ended ? first : Math.Max(first, newest - HlsLiveBacklog + 1)) - 1;
                    else if (newest + 10 < last)
                    {
                        // Numérotation repartie de zéro (redémarrage du flux côté serveur) : tout est nouveau.
                        Log.Info($"Enregistrement {r.Title} : numérotation des segments remise à zéro");
                        last = first - 1;
                    }
                    else if (first > last + 1)
                        Log.Warn($"Enregistrement {r.Title} : {first - last - 1} segment(s) perdu(s) (réseau trop lent ou coupure)");

                    foreach (var seg in pl.Segments)
                    {
                        if (seg.Sequence <= last) continue;
                        ct.ThrowIfCancellationRequested();
                        byte[]? data = null;
                        for (var attempt = 1; data is null; attempt++)
                        {
                            try { data = await FetchHlsSegmentAsync(seg, ua, info.Referrer, keys, ct); }
                            catch (HttpRequestException ex) when (ex.StatusCode is System.Net.HttpStatusCode.NotFound or System.Net.HttpStatusCode.Gone)
                            {
                                // Segment retiré du serveur : il ne reviendra pas, inutile d'insister.
                                Log.Warn($"Enregistrement {r.Title} : segment {seg.Sequence} introuvable, sauté");
                                break;
                            }
                            catch (Exception ex) when (!ct.IsCancellationRequested && ex is not HlsUnsupportedException)
                            {
                                // Erreur passagère : réessayée sur place (le direct continue d'avancer pendant ce temps).
                                if (attempt < 3) { await Task.Delay(TimeSpan.FromSeconds(attempt * 0.5), ct); continue; }
                                // Toujours en échec après un rechargement de la playlist : sauté plutôt que de tout bloquer.
                                segmentFailures = failedSequence == seg.Sequence ? segmentFailures + 1 : 1;
                                failedSequence = seg.Sequence;
                                if (segmentFailures < 2) throw;
                                Log.Warn($"Enregistrement {r.Title} : segment {seg.Sequence} sauté ({ex.Message})");
                                break;
                            }
                        }
                        if (data is null)
                        {
                            last = seg.Sequence;
                            continue;
                        }
                        if (!checkedFirst)
                        {
                            // Octet de synchronisation MPEG-TS : sinon fMP4 sans EXT-X-MAP, AAC ou MP3 seuls…
                            if (data.Length < 188 || data[0] != 0x47) throw new HlsUnsupportedException(Loc.T("Rec.HlsUnsupportedFormat"));
                            if (separateAudio && !TsHasAudio(data)) throw new HlsUnsupportedException(Loc.T("Rec.HlsSeparateAudio"));
                            checkedFirst = true;
                        }
                        try { await fs.WriteAsync(data, ct); }
                        catch (IOException ex) { throw new RecordingWriteException(Loc.T("Rec.WriteFailed", ex.Message), ex); }
                        last = seg.Sequence;
                        written++;
                    }
                }
                failures = 0;
                if (pl.Ended && pl.Segments.All(s => s.Sequence <= last)) break;
                // Rechargement : une durée de segment après le précédent, la moitié si rien de neuf (règle HLS).
                wait = TimeSpan.FromSeconds(written > 0 ? pl.TargetDuration : pl.TargetDuration / 2) - clock.Elapsed;
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { break; }
            catch (HlsUnsupportedException) { throw; }
            catch (RecordingWriteException) { throw; }
            catch (Exception ex)
            {
                failures++;
                Log.Warn($"Enregistrement {r.Title} : reconnexion ({ex.Message})");
                if (failures > 30) throw new IOException(Loc.T("Rec.StreamLost", ex.Message), ex);
                // Adresse à jeton expirée : on repart de l'adresse d'origine (nouvelle redirection, nouvelle variante).
                if (failures % 3 == 0) mediaUrl = null;
                wait = TimeSpan.FromSeconds(Math.Min(10, 1 + failures));
            }
            if (wait < TimeSpan.FromMilliseconds(500)) wait = TimeSpan.FromMilliseconds(500);
            if (wait > TimeSpan.FromSeconds(15)) wait = TimeSpan.FromSeconds(15);
            try { await Task.Delay(wait, ct); }
            catch (OperationCanceledException) { break; }
        }
        await fs.FlushAsync(CancellationToken.None);
    }

#if DEVTOOLS
    /// <summary>Outil de test (versions de développement) : l'enregistreur HLS d'Android exécuté sous Windows.</summary>
    public static async Task DevRecordHlsAsync(string url, string name, string? quality, int seconds)
    {
        var file = Path.Combine(AppPaths.Ensure(SettingsStore.Current.RecordingsFolder), name);
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(seconds));
        var r = new RecordingEntry { Title = "test " + name, ChannelName = "test" };
        try
        {
            await RecordHlsAsync(new PlaybackInfo(url), file, r, quality, cts.Token);
            Log.Info($"DevScript HLS {name} : terminé, {Length(file)} octets");
        }
        catch (Exception ex) { Log.Info($"DevScript HLS {name} : échec {ex.GetType().Name} : {ex.Message} ({Length(file)} octets)"); }
    }
#endif

    /// <summary>Adresse sans sa partie requête (jetons d'accès) pour le journal.</summary>
    private static string Redact(string url)
    {
        var q = url.IndexOf('?');
        return q < 0 ? url : url[..q] + "?…";
    }

    /// <summary>Seuls http et https sont suivis dans une playlist : pas de fichier local ni de protocole interne.</summary>
    private static string ResolveHlsUri(Uri baseUri, string reference)
    {
        if (!Uri.TryCreate(baseUri, reference.Trim(), out var u) || (u.Scheme != Uri.UriSchemeHttp && u.Scheme != Uri.UriSchemeHttps))
            throw new HlsUnsupportedException(Loc.T("Player.UnsafeUrl"));
        return u.AbsoluteUri;
    }

    private static async Task<(string Text, Uri Final)> FetchHlsTextAsync(string url, string? ua, string? referrer, CancellationToken ct)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        using var req = Http.Request(url, ua);
        if (!string.IsNullOrEmpty(referrer)) req.Headers.TryAddWithoutValidation("Referer", referrer);
        using var resp = await Http.ForUrl(url).SendAsync(req, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
        resp.EnsureSuccessStatusCode();
        var text = await Http.ReadStringAsync(resp.Content, Http.MaxSmallDocumentBytes, timeout.Token);
        return (text, resp.RequestMessage?.RequestUri ?? new Uri(url));
    }

    /// <summary>Variante de la playlist maîtresse pour la qualité réglée : max (défaut), min, ou celle du milieu
    /// (même règle que pour mpv). Les variantes dont le son est dans une piste séparée ne sont prises qu'à défaut :
    /// le second élément vaut alors vrai.</summary>
    private static (string Url, bool SeparateAudio) PickHlsVariant(string text, Uri baseUri, string? quality)
    {
        var audioGroups = new HashSet<string>(StringComparer.Ordinal);
        var variants = new List<(long Bandwidth, string Url, string? Audio, bool AudioOnly)>();
        Dictionary<string, string>? pending = null;
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0) continue;
            if (line.StartsWith("#EXT-X-MEDIA:", StringComparison.OrdinalIgnoreCase))
            {
                var a = HlsAttributes(line);
                if (a.GetValueOrDefault("TYPE") == "AUDIO" && a.ContainsKey("URI") && a.TryGetValue("GROUP-ID", out var g)) audioGroups.Add(g);
            }
            else if (line.StartsWith("#EXT-X-STREAM-INF:", StringComparison.OrdinalIgnoreCase)) pending = HlsAttributes(line);
            else if (line.StartsWith('#')) continue;
            else if (pending is not null)
            {
                long.TryParse(pending.GetValueOrDefault("BANDWIDTH"), NumberStyles.None, CultureInfo.InvariantCulture, out var bw);
                var codecs = pending.GetValueOrDefault("CODECS") ?? "";
                // Variante audio seule (CODECS sans vidéo, pas de résolution) : écartée s'il y en a d'autres.
                var audioOnly = codecs.Length > 0 && !pending.ContainsKey("RESOLUTION")
                    && !Regex.IsMatch(codecs, "avc|hvc|hev|vp0?9|av01|mp4v", RegexOptions.IgnoreCase);
                variants.Add((bw, ResolveHlsUri(baseUri, line), pending.GetValueOrDefault("AUDIO"), audioOnly));
                pending = null;
            }
        }
        if (variants.Count == 0) throw new InvalidDataException("playlist maîtresse sans variante");
        var withVideo = variants.Where(v => !v.AudioOnly).ToList();
        if (withVideo.Count > 0) variants = withVideo;
        var muxed = variants.Where(v => v.Audio is null || !audioGroups.Contains(v.Audio)).ToList();
        var separate = muxed.Count == 0;
        var list = (separate ? variants : muxed).OrderBy(v => v.Bandwidth).ToList();
        var pick = quality?.Trim().ToLowerInvariant() switch
        {
            "low" => list[0],
            "medium" => list.Count <= 2 ? list[0] : list[list.Count / 2],
            _ => list[^1],
        };
        return (pick.Url, separate);
    }

    private static HlsMediaPlaylist ParseHlsMedia(string text, Uri baseUri)
    {
        var pl = new HlsMediaPlaylist();
        long sequence = 0;
        HlsKey? key = null;
        long? rangeLength = null, rangeOffset = null;
        string? lastRangeUrl = null;
        long nextOffset = 0;
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0) continue;
            if (line.StartsWith('#'))
            {
                if (line.StartsWith("#EXT-X-TARGETDURATION:", StringComparison.OrdinalIgnoreCase))
                {
                    if (double.TryParse(line[22..], NumberStyles.Float, CultureInfo.InvariantCulture, out var d) && d > 0)
                        pl.TargetDuration = Math.Clamp(d, 1, 30);
                }
                else if (line.StartsWith("#EXT-X-MEDIA-SEQUENCE:", StringComparison.OrdinalIgnoreCase))
                    long.TryParse(line[22..], NumberStyles.None, CultureInfo.InvariantCulture, out sequence);
                else if (line.StartsWith("#EXT-X-KEY:", StringComparison.OrdinalIgnoreCase))
                    key = ParseHlsKey(HlsAttributes(line), baseUri);
                else if (line.StartsWith("#EXT-X-MAP", StringComparison.OrdinalIgnoreCase))
                    throw new HlsUnsupportedException(Loc.T("Rec.HlsUnsupportedFormat"));
                else if (line.StartsWith("#EXT-X-BYTERANGE:", StringComparison.OrdinalIgnoreCase))
                {
                    var parts = line[17..].Split('@');
                    if (long.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var len) && len > 0)
                    {
                        rangeLength = len;
                        rangeOffset = parts.Length > 1 && long.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var off) ? off : null;
                    }
                }
                else if (line.Equals("#EXT-X-ENDLIST", StringComparison.OrdinalIgnoreCase)) pl.Ended = true;
                continue;
            }
            var url = ResolveHlsUri(baseUri, line);
            long? offset = null;
            if (rangeLength is { } length)
            {
                // Sans « @début » : la plage suit immédiatement la précédente du même fichier.
                offset = rangeOffset ?? (lastRangeUrl == url ? nextOffset : 0);
                nextOffset = offset.Value + length;
                lastRangeUrl = url;
            }
            pl.Segments.Add(new HlsSegment(sequence++, url, offset, rangeLength, key));
            rangeLength = null;
            rangeOffset = null;
        }
        return pl;
    }

    private static HlsKey? ParseHlsKey(Dictionary<string, string> a, Uri baseUri)
    {
        var method = a.GetValueOrDefault("METHOD") ?? "NONE";
        if (method.Equals("NONE", StringComparison.OrdinalIgnoreCase)) return null;
        var format = a.GetValueOrDefault("KEYFORMAT");
        // SAMPLE-AES, FairPlay, Widevine… : contenu protégé, impossible à copier.
        if (!method.Equals("AES-128", StringComparison.OrdinalIgnoreCase)
            || (!string.IsNullOrEmpty(format) && !format.Equals("identity", StringComparison.OrdinalIgnoreCase))
            || !a.TryGetValue("URI", out var uri))
            throw new HlsUnsupportedException(Loc.T("Rec.HlsEncrypted"));
        byte[]? iv = null;
        if (a.TryGetValue("IV", out var hex))
        {
            hex = hex.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? hex[2..] : hex;
            try { iv = Convert.FromHexString(hex.PadLeft(32, '0')); }
            catch (FormatException) { throw new InvalidDataException("IV AES-128 illisible"); }
            if (iv.Length != 16) throw new InvalidDataException("IV AES-128 de longueur invalide");
        }
        return new HlsKey(ResolveHlsUri(baseUri, uri), iv);
    }

    private static async Task<byte[]> FetchHlsSegmentAsync(HlsSegment seg, string? ua, string? referrer, Dictionary<string, byte[]> keys, CancellationToken ct)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));
        byte[] data;
        using (var req = Http.Request(seg.Url, ua))
        {
            if (!string.IsNullOrEmpty(referrer)) req.Headers.TryAddWithoutValidation("Referer", referrer);
            if (seg.RangeLength is { } len) req.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(seg.RangeOffset, seg.RangeOffset + len - 1);
            using var resp = await Http.ForUrl(seg.Url).SendAsync(req, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
            resp.EnsureSuccessStatusCode();
            data = await Http.ReadBytesAsync(resp.Content, MaxHlsSegmentBytes, timeout.Token);
            // Serveur qui ignore la plage demandée (200 au lieu de 206) : découpe ici.
            if (seg.RangeLength is { } l && resp.StatusCode == System.Net.HttpStatusCode.OK && data.LongLength > l)
            {
                var off = seg.RangeOffset ?? 0;
                if (off + l > data.LongLength) throw new InvalidDataException("plage d'octets hors du fichier");
                data = data.AsSpan((int)off, (int)l).ToArray();
            }
        }
        if (seg.Key is not { } key) return data;

        if (!keys.TryGetValue(key.Url, out var k))
        {
            using var req = Http.Request(key.Url, ua);
            if (!string.IsNullOrEmpty(referrer)) req.Headers.TryAddWithoutValidation("Referer", referrer);
            using var resp = await Http.ForUrl(key.Url).SendAsync(req, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
            resp.EnsureSuccessStatusCode();
            k = await Http.ReadBytesAsync(resp.Content, 1024, timeout.Token);
            if (k.Length != 16) throw new InvalidDataException("clé AES-128 de longueur invalide");
            if (keys.Count >= 64) keys.Clear(); // rotation de clé fréquente : pas d'accumulation
            keys[key.Url] = k;
        }
        // Sans IV explicite : numéro de séquence du segment, sur 16 octets gros-boutistes.
        var iv = key.Iv;
        if (iv is null)
        {
            iv = new byte[16];
            System.Buffers.Binary.BinaryPrimitives.WriteInt64BigEndian(iv.AsSpan(8), seg.Sequence);
        }
        using var aes = Aes.Create();
        aes.Key = k;
        return aes.DecryptCbc(data, iv, PaddingMode.PKCS7);
    }

    /// <summary>Le segment MPEG-TS déclare-t-il une piste audio (table PMT) ? Vrai si on ne peut pas le savoir :
    /// le contrôle ne sert qu'à refuser une vidéo muette quand le son est diffusé à part.</summary>
    private static bool TsHasAudio(byte[] d)
    {
        try
        {
            var pmtPid = -1;
            for (var i = 0; i + 188 <= d.Length; i += 188)
            {
                if (d[i] != 0x47) return true;
                var pid = ((d[i + 1] & 0x1F) << 8) | d[i + 2];
                if ((d[i + 1] & 0x40) == 0 || (pid != 0 && pid != pmtPid)) continue;
                var adaptation = (d[i + 3] >> 4) & 3;
                if (adaptation == 2) continue;
                var p = i + 4;
                if (adaptation == 3) p += 1 + d[p];
                p += 1 + d[p]; // champ pointeur
                var end = Math.Min(p + 3 + (((d[p + 1] & 0x0F) << 8) | d[p + 2]) - 4, i + 188);
                if (pid == 0)
                {
                    if (pmtPid >= 0 || d[p] != 0x00) continue;
                    for (var q = p + 8; q + 4 <= end; q += 4)
                        if (((d[q] << 8) | d[q + 1]) != 0) { pmtPid = ((d[q + 2] & 0x1F) << 8) | d[q + 3]; break; }
                    continue;
                }
                if (d[p] != 0x02) continue;
                var s = p + 12 + (((d[p + 10] & 0x0F) << 8) | d[p + 11]);
                while (s + 5 <= end)
                {
                    var type = d[s];
                    var infoLength = ((d[s + 3] & 0x0F) << 8) | d[s + 4];
                    // MPEG audio, AAC (ADTS, LATM), AC-3, E-AC-3.
                    if (type is 0x03 or 0x04 or 0x0F or 0x11 or 0x81 or 0x87) return true;
                    if (type == 0x06) // données privées : AC-3, E-AC-3, DTS ou AAC selon le descripteur
                        for (var k = s + 5; k + 2 <= Math.Min(s + 5 + infoLength, end); k += 2 + d[k + 1])
                            if (d[k] is 0x6A or 0x7A or 0x7B or 0x7C) return true;
                    s += 5 + infoLength;
                }
                return false;
            }
        }
        catch (IndexOutOfRangeException) { /* table tronquée */ }
        return true;
    }
}
