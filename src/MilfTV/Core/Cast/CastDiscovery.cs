using System.Collections.Concurrent;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Xml.Linq;

namespace MilfTV.Core.Cast;

/// <summary>Recherche des appareils de diffusion sur le réseau local : mDNS (« _googlecast._tcp ») pour Google Cast,
/// SSDP (lecteurs « AVTransport ») pour DLNA. Requêtes envoyées sur chaque interface réseau active ; les appareils
/// répondent directement à l'expéditeur (réponses unicast, sans écoute de port fixe).</summary>
public static class CastDiscovery
{
    private const string CastService = "_googlecast._tcp.local";
    private const string AvTransport = "urn:schemas-upnp-org:service:AVTransport:1";
    private const string RenderingControl = "urn:schemas-upnp-org:service:RenderingControl:1";
    private static readonly IPEndPoint MdnsGroup = new(IPAddress.Parse("224.0.0.251"), 5353);
    private static readonly IPEndPoint SsdpGroup = new(IPAddress.Parse("239.255.255.250"), 1900);
    /// <summary>Sans redirections : une description d'appareil ne doit pas renvoyer ailleurs.</summary>
    private static readonly HttpClient Http = new(new SocketsHttpHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(4) };

    /// <summary>Cherche pendant <paramref name="duration"/> ; chaque appareil trouvé est signalé dès sa réponse.</summary>
    public static async Task<IReadOnlyList<CastDevice>> DiscoverAsync(TimeSpan duration, Action<CastDevice>? found, CancellationToken ct)
    {
        var devices = new ConcurrentDictionary<string, CastDevice>(StringComparer.OrdinalIgnoreCase);
        void Add(CastDevice d)
        {
            if (devices.TryAdd(d.Kind + ":" + d.Id, d)) found?.Invoke(d);
        }
        using var multicastLock = Platform.AcquireMulticastLock();
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(duration);
        var addresses = LocalAddresses();
        Log.Info($"Diffusion : recherche d'appareils ({addresses.Count} interface(s) réseau)");
        var locations = new ConcurrentDictionary<string, byte>(StringComparer.OrdinalIgnoreCase);
        var tasks = new List<Task>();
        foreach (var local in addresses)
        {
            tasks.Add(RunSafe(() => MdnsAsync(local, Add, cts.Token)));
            tasks.Add(RunSafe(() => SsdpAsync(local, location =>
            {
                if (locations.TryAdd(location, 0)) _ = RunSafe(() => DescribeAsync(location, Add, ct));
            }, cts.Token)));
        }
        await Task.WhenAll(tasks).ConfigureAwait(false);
        // Descriptions DLNA encore en cours de lecture : un court délai supplémentaire.
        try { await Task.Delay(600, ct).ConfigureAwait(false); } catch (OperationCanceledException) { }
        Log.Info($"Diffusion : {devices.Count} appareil(s) trouvé(s)");
        return devices.Values.OrderBy(d => d.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    private static async Task RunSafe(Func<Task> work)
    {
        try { await work().ConfigureAwait(false); }
        catch (OperationCanceledException) { }
        catch (Exception ex) { Log.Warn("Diffusion, recherche : " + ex.Message); }
    }

    /// <summary>Adresses IPv4 des interfaces actives qui acceptent la multidiffusion (Wi-Fi, Ethernet).</summary>
    private static List<IPAddress> LocalAddresses()
    {
        var list = new List<IPAddress>();
        try
        {
            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != OperationalStatus.Up || ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                try { if (!ni.SupportsMulticast) continue; } catch { /* non renseigné sur certains systèmes */ }
                foreach (var ua in ni.GetIPProperties().UnicastAddresses)
                    if (ua.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ua.Address)
                        && !ua.Address.ToString().StartsWith("169.254.", StringComparison.Ordinal))
                        list.Add(ua.Address);
            }
        }
        catch (Exception ex) { Log.Warn("Diffusion : interfaces réseau illisibles : " + ex.Message); }
        if (list.Count == 0) list.Add(IPAddress.Any);
        return list;
    }

    private static UdpClient OpenSocket(IPAddress local)
    {
        var udp = new UdpClient(AddressFamily.InterNetwork);
        udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        udp.Client.Bind(new IPEndPoint(local, 0));
        udp.Client.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.MulticastTimeToLive, 2);
        if (!local.Equals(IPAddress.Any))
            udp.Client.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.MulticastInterface, local.GetAddressBytes());
        return udp;
    }

    /// <summary>Envoie la requête deux fois (au départ puis après une seconde) et lit les réponses jusqu'à la fin.</summary>
    private static async Task QueryAsync(IPAddress local, IPEndPoint group, byte[][] queries, Action<UdpReceiveResult> onReply, CancellationToken ct)
    {
        using var udp = OpenSocket(local);
        _ = Task.Run(async () =>
        {
            for (var round = 0; round < 2 && !ct.IsCancellationRequested; round++)
            {
                foreach (var q in queries)
                    try { await udp.SendAsync(q, group, ct).ConfigureAwait(false); } catch { /* interface sans route */ }
                try { await Task.Delay(1000, ct).ConfigureAwait(false); } catch (OperationCanceledException) { }
            }
        }, ct);
        while (!ct.IsCancellationRequested)
        {
            UdpReceiveResult r;
            try { r = await udp.ReceiveAsync(ct).ConfigureAwait(false); }
            catch (OperationCanceledException) { break; }
            catch (SocketException) { continue; } // ICMP « port injoignable » d'un envoi précédent (Windows) // ICMP « port injoignable » d'un envoi précédent (Windows)
            try { onReply(r); } catch (Exception ex) { Log.Warn("Diffusion, réponse illisible : " + ex.Message); }
        }
    }

    // ───────────── Google Cast (mDNS) ─────────────

    private static Task MdnsAsync(IPAddress local, Action<CastDevice> add, CancellationToken ct) =>
        QueryAsync(local, MdnsGroup, [MdnsQuery(CastService)], r =>
        {
            foreach (var d in ParseCastReply(r.Buffer, r.RemoteEndPoint.Address)) add(d);
        }, ct);

    /// <summary>Question PTR avec le bit « réponse unicast » : envoyée d'un port quelconque (requête ponctuelle,
    /// RFC 6762 § 5.1), l'appareil répond directement à ce port.</summary>
    private static byte[] MdnsQuery(string name)
    {
        var b = new List<byte> { 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0 };
        foreach (var label in name.Split('.'))
        {
            var bytes = Encoding.UTF8.GetBytes(label);
            b.Add((byte)bytes.Length);
            b.AddRange(bytes);
        }
        b.AddRange(new byte[] { 0, 0, 12, 0x80, 1 });
        return b.ToArray();
    }

    private sealed record Record(string Name, int Type, byte[] Data, int DataOffset, int DataLength);

    private static IEnumerable<CastDevice> ParseCastReply(byte[] msg, IPAddress from)
    {
        if (msg.Length < 12) yield break;
        int qd = msg[4] << 8 | msg[5], an = msg[6] << 8 | msg[7], ns = msg[8] << 8 | msg[9], ar = msg[10] << 8 | msg[11];
        var pos = 12;
        for (var i = 0; i < qd; i++) { ReadName(msg, ref pos); pos += 4; }
        var records = new List<Record>();
        for (var i = 0; i < an + ns + ar && pos + 10 <= msg.Length; i++)
        {
            var name = ReadName(msg, ref pos);
            int type = msg[pos] << 8 | msg[pos + 1];
            int len = msg[pos + 8] << 8 | msg[pos + 9];
            pos += 10;
            if (pos + len > msg.Length) break;
            records.Add(new Record(name, type, msg, pos, len));
            pos += len;
        }
        foreach (var ptr in records.Where(r => r.Type == 12 && r.Name.Equals(CastService, StringComparison.OrdinalIgnoreCase)))
        {
            var p = ptr.DataOffset;
            var instance = ReadName(msg, ref p);
            var srv = records.FirstOrDefault(r => r.Type == 33 && r.Name.Equals(instance, StringComparison.OrdinalIgnoreCase));
            var txt = records.FirstOrDefault(r => r.Type == 16 && r.Name.Equals(instance, StringComparison.OrdinalIgnoreCase));
            var port = 8009;
            string? target = null;
            if (srv is not null)
            {
                port = msg[srv.DataOffset + 4] << 8 | msg[srv.DataOffset + 5];
                var t = srv.DataOffset + 6;
                target = ReadName(msg, ref t);
            }
            var a = records.FirstOrDefault(r => r.Type == 1 && r.DataLength == 4 && (target is null || r.Name.Equals(target, StringComparison.OrdinalIgnoreCase)));
            var address = a is not null ? new IPAddress(msg.AsSpan(a.DataOffset, 4)) : from;
            var info = txt is null ? new Dictionary<string, string>() : ReadTxt(msg, txt.DataOffset, txt.DataLength);
            // Capacités (« ca ») : bit 0 = sortie vidéo. Enceintes et groupes audio : ignorés.
            if (info.TryGetValue("ca", out var ca) && int.TryParse(ca, out var caps) && (caps & 1) == 0) continue;
            var id = info.GetValueOrDefault("id") ?? instance;
            var friendly = info.GetValueOrDefault("fn") ?? instance.Split('.')[0];
            yield return new CastDevice(CastKind.GoogleCast, id, friendly, info.GetValueOrDefault("md"), address, port);
        }
    }

    private static string ReadName(byte[] msg, ref int pos)
    {
        var labels = new List<string>();
        var jumped = false;
        var p = pos;
        for (var guard = 0; guard < 64 && p < msg.Length; guard++)
        {
            int len = msg[p];
            if (len == 0) { p++; break; }
            if ((len & 0xC0) == 0xC0)
            {
                if (p + 1 >= msg.Length) break;
                var target = (len & 0x3F) << 8 | msg[p + 1];
                if (!jumped) pos = p + 2;
                jumped = true;
                p = target;
                continue;
            }
            p++;
            if (p + len > msg.Length) break;
            labels.Add(Encoding.UTF8.GetString(msg, p, len));
            p += len;
        }
        if (!jumped) pos = p;
        return string.Join('.', labels);
    }

    private static Dictionary<string, string> ReadTxt(byte[] msg, int offset, int length)
    {
        var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var p = offset;
        while (p < offset + length)
        {
            int len = msg[p++];
            if (len == 0 || p + len > offset + length) break;
            var s = Encoding.UTF8.GetString(msg, p, len);
            p += len;
            var eq = s.IndexOf('=');
            if (eq > 0) d[s[..eq]] = s[(eq + 1)..];
        }
        return d;
    }

    // ───────────── DLNA (SSDP) ─────────────

    private static Task SsdpAsync(IPAddress local, Action<string> location, CancellationToken ct)
    {
        byte[] Search(string st) => Encoding.ASCII.GetBytes(
            $"M-SEARCH * HTTP/1.1\r\nHOST: 239.255.255.250:1900\r\nMAN: \"ssdp:discover\"\r\nMX: 2\r\nST: {st}\r\n\r\n");
        return QueryAsync(local, SsdpGroup, [Search(AvTransport), Search("urn:schemas-upnp-org:device:MediaRenderer:1")], r =>
        {
            var text = Encoding.UTF8.GetString(r.Buffer);
            foreach (var line in text.Split("\r\n"))
                if (line.StartsWith("LOCATION:", StringComparison.OrdinalIgnoreCase))
                {
                    var url = line[9..].Trim();
                    // Adresse de description sur l'appareil qui a répondu, et sur le réseau local : une machine du réseau ne
                    // doit pas faire envoyer des requêtes vers une autre adresse (routeur, Internet…).
                    if (Uri.TryCreate(url, UriKind.Absolute, out var u) && u.Scheme is "http" or "https"
                        && IPAddress.TryParse(u.Host.Trim('[', ']'), out var hostIp) && hostIp.Equals(r.RemoteEndPoint.Address) && IsLocalNetwork(hostIp))
                        location(url);
                }
        }, ct);
    }

    /// <summary>Adresse du réseau local (privée IPv4, lien local, IPv6 privée).</summary>
    private static bool IsLocalNetwork(IPAddress ip)
    {
        if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
        if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
        {
            var b = ip.GetAddressBytes();
            return b[0] == 10 || (b[0] == 172 && b[1] >= 16 && b[1] <= 31) || (b[0] == 192 && b[1] == 168) || (b[0] == 169 && b[1] == 254);
        }
        return ip.IsIPv6LinkLocal || ip.IsIPv6UniqueLocal || ip.IsIPv6SiteLocal;
    }

    /// <summary>Description de l'appareil (XML) : nom, modèle, adresses de commande AVTransport et RenderingControl.</summary>
    private static async Task DescribeAsync(string location, Action<CastDevice> add, CancellationToken ct)
    {
        using var resp = await Http.GetAsync(location, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        resp.EnsureSuccessStatusCode();
        var xml = await Core.Http.ReadStringAsync(resp.Content, 1024 * 1024, ct).ConfigureAwait(false);
        var doc = XDocument.Parse(xml);
        XNamespace n = "urn:schemas-upnp-org:device-1-0";
        var locationUri = new Uri(location);
        var baseUri = new Uri(doc.Root?.Element(n + "URLBase")?.Value is { Length: > 0 } b ? b : location);
        // Adresses de commande sur le même appareil seulement (l'adresse du flux, avec les identifiants, y est envoyée).
        if (!string.Equals(baseUri.Host, locationUri.Host, StringComparison.OrdinalIgnoreCase)) baseUri = locationUri;
        foreach (var device in doc.Descendants(n + "device"))
        {
            var services = device.Element(n + "serviceList")?.Elements(n + "service").ToList() ?? [];
            string? Control(string type) => services.FirstOrDefault(s => s.Element(n + "serviceType")?.Value.StartsWith(type[..^1], StringComparison.OrdinalIgnoreCase) == true)
                ?.Element(n + "controlURL")?.Value is { Length: > 0 } c && new Uri(baseUri, c) is { } cu
                && string.Equals(cu.Host, locationUri.Host, StringComparison.OrdinalIgnoreCase) ? cu.ToString() : null;
            var av = Control(AvTransport);
            if (av is null) continue;
            var host = new Uri(location);
            var address = IPAddress.TryParse(host.Host, out var ip) ? ip : IPAddress.None;
            var name = device.Element(n + "friendlyName")?.Value.Trim();
            var udn = device.Element(n + "UDN")?.Value.Trim();
            add(new CastDevice(CastKind.Dlna, udn ?? location, string.IsNullOrWhiteSpace(name) ? host.Host : name,
                device.Element(n + "modelName")?.Value.Trim(), address, host.Port, av, Control(RenderingControl)));
        }
    }
}
