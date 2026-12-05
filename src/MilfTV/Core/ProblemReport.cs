using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using MilfTV.Data;
using MilfTV.Localization;
using MilfTV.Theming;
using Net.Codecrete.QrCodeGenerator;

namespace MilfTV.Core;

public enum ReportKind { Problem, Idea }

/// <summary>Signalement d'un problème ou proposition d'une idée, sur GitHub (onglet Issues du projet). MilfTV n'envoie rien
/// lui-même : il prépare l'adresse d'une issue pré-remplie (formulaires .github/ISSUE_TEMPLATE, champs remplis par leur
/// id), ouverte dans le navigateur ou lue par QR code. Il faut un compte GitHub, et une issue est publique : les
/// informations techniques jointes ne contiennent ni adresse ni identifiant.</summary>
public static class ProblemReport
{
    public const string BugTemplate = "bug_report.yml";
    public const string IdeaTemplate = "feature_request.yml";

    /// <summary>Au-delà d'environ 8 000 caractères, GitHub répond « 414 URI Too Long » : marge confortable.</summary>
    public const int MaxUrlLength = 7000;

    /// <summary>QR code affiché sur un téléviseur : version 22 au plus (105 modules). Dans son cadre de 232 points marge
    /// comprise (QrCodeView), chaque module garde alors 2 points entiers : bords nets, code lisible de loin.</summary>
    public const int MaxQrVersion = 22;

    /// <summary>Choix du formulaire (problème, idée, faille de sécurité) : l'adresse la plus courte à recopier.</summary>
    public static string ChooseUrl => AppVersion.RepositoryUrl + "/issues/new/choose";

    /// <summary>Adresse affichée sous le QR code, sans « https:// ».</summary>
    public static string ShortLabel => AppVersion.RepositoryUrl.Replace("https://", "") + "/issues";

    // ───────────── Informations techniques ─────────────

    /// <summary>Plateforme sur une ligne (champ « Plateforme et appareil » du formulaire).</summary>
    public static string PlatformSummary()
    {
        if (OperatingSystem.IsAndroid())
        {
            var device = Platform.DeviceInfoHandler?.Invoke() ?? "Android";
            return $"{device}, {Arch()}, {(Platform.IsTv ? "Android TV app" : "phone/tablet app")}";
        }
        var gpu = OperatingSystem.IsWindows() ? WindowsGraphics() : null;
        return $"{WindowsName()}, {Arch()}" + (gpu is null ? "" : " · " + gpu);
    }

    /// <summary>Informations techniques, en anglais (lues par le développeur, quelle que soit la langue du rapport).
    /// Aucune adresse, aucun identifiant : seulement des types et des réglages.</summary>
    public static string Diagnostics()
    {
        var s = SettingsStore.Current;
        var lines = new List<string>
        {
            $"App: MilfTV {Updates.CurrentVersion}" + (AppVersion.BuildTime is { } built ? $" (built {built.ToUniversalTime():yyyy-MM-dd HH:mm} UTC)" : "")
                + $", {(Updates.IsBeta ? "beta" : "stable")} channel, {InstallKind()}",
            "Platform: " + PlatformSummary(),
            $"Language: {Loc.Culture.Name} (setting: {s.Language})",
            $"Theme: {ThemeService.Current.Id}, {s.ThemeMode}",
            $"Video: hwdec {s.HwDecode}" + (OperatingSystem.IsWindows() ? $", smooth rendering {(s.SmoothRendering ? "on" : "off")}" : ""),
            "Sources: " + SourcesSummary(s),
        };
        return string.Join("\n", lines);
    }

    private static string InstallKind()
    {
        if (OperatingSystem.IsAndroid()) return "APK";
        return Updates.IsAvailable ? "installed" : "portable or development build";
    }

    private static string Arch() => RuntimeInformation.ProcessArchitecture.ToString().ToLowerInvariant();

    private static string SourcesSummary(AppSettings s)
    {
        var groups = s.Sources.GroupBy(x => x.Kind).Select(g => $"{KindName(g.Key)} ×{g.Count()}").ToList();
        return groups.Count == 0 ? "none" : string.Join(", ", groups);
    }

    private static string KindName(SourceKind kind) => kind switch
    {
        SourceKind.Xtream => "Xtream Codes",
        SourceKind.M3u => "M3U",
        SourceKind.Stalker => "MAC/Stalker portal",
        _ => kind.ToString(),
    };

    /// <summary>« Windows 11 24H2 (10.0.26100) ».</summary>
    private static string WindowsName()
    {
        var v = Environment.OSVersion.Version;
        var name = v.Major == 10 && v.Build >= 22000 ? "Windows 11" : $"Windows {v.Major}";
        string? display = null;
        if (OperatingSystem.IsWindows())
        {
            try
            {
                using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
                display = key?.GetValue("DisplayVersion") as string;
            }
            catch { /* sans importance */ }
        }
        return $"{name}{(string.IsNullOrEmpty(display) ? "" : " " + display)} ({v.Major}.{v.Minor}.{v.Build})";
    }

    /// <summary>Cartes graphiques déclarées au système (lecture du registre, sans droits administrateur).</summary>
    private static string? WindowsGraphics()
    {
        if (!OperatingSystem.IsWindows()) return null;
        try
        {
            using var cls = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}");
            if (cls is null) return null;
            var names = new List<string>();
            foreach (var sub in cls.GetSubKeyNames().Where(n => n.Length == 4 && n.All(char.IsDigit)))
            {
                using var k = cls.OpenSubKey(sub);
                // Adaptateurs virtuels (bureau à distance, écrans virtuels) et pilote de base : sans intérêt pour la vidéo.
                if (k?.GetValue("DriverDesc") is string d && !string.IsNullOrWhiteSpace(d) && !names.Contains(d.Trim())
                    && !Regex.IsMatch(d, "virtual|basic display|basic render|remote|indirect", RegexOptions.IgnoreCase))
                    names.Add(d.Trim());
            }
            return names.Count == 0 ? null : string.Join(", ", names);
        }
        catch { return null; }
    }

    // ───────────── Adresse de l'issue ─────────────

    public readonly record struct Prefill(string Url, bool Truncated);

    /// <summary>Adresse d'une nouvelle issue pré-remplie, ouverte dans le navigateur. Trop longue : voir
    /// <see cref="Shrink"/> (<see cref="Prefill.Truncated"/> : le rapport complet est alors à coller à la main).</summary>
    public static Prefill BuildUrl(ReportKind kind, string? title, string? description, string? diagnostics, int maxLength) =>
        Shrink(kind, title, description, diagnostics, url => url.Length <= maxLength);

    /// <summary>Adresse lue par QR code (téléviseur) : la plus complète qui tienne dans un QR code de version
    /// <see cref="MaxQrVersion"/> au plus, encodé comme l'affiche <c>QrCodeView</c> (correction moyenne).</summary>
    public static Prefill BuildQrUrl(ReportKind kind, string? title, string? description, string? diagnostics) =>
        Shrink(kind, title, description, diagnostics, FitsQr);

    private static bool FitsQr(string url)
    {
        // Bien au-delà de la capacité d'une version 22 : inutile d'encoder.
        if (url.Length > 1600) return false;
        try
        {
            QrCode.EncodeTextAdvanced(url, QrCode.Ecc.Medium, boostEcl: false, minVersion: 1, maxVersion: MaxQrVersion);
            return true;
        }
        catch (DataTooLongException) { return false; }
    }

    /// <summary>Adresse la plus complète qui passe <paramref name="fits"/>, en renonçant dans l'ordre à : la ligne
    /// « Platform » des informations techniques (déjà dans son propre champ : rien n'est perdu), la fin de la description
    /// (coupée au mot, aussi longue que possible), le reste des informations techniques sauf la première ligne, puis la
    /// description entière et la fin du titre.</summary>
    private static Prefill Shrink(ReportKind kind, string? title, string? description, string? diagnostics, Func<string, bool> fits)
    {
        var url = Compose(kind, title, description, diagnostics);
        if (fits(url)) return new(url, false);

        var diag = diagnostics;
        if (kind == ReportKind.Problem && diagnostics is not null)
        {
            diag = string.Join("\n", diagnostics.Split('\n').Where(l => !l.StartsWith("Platform: ", StringComparison.Ordinal)));
            url = Compose(kind, title, description, diag);
            if (fits(url)) return new(url, false);
        }

        // Plus longue description qui passe (recherche par dichotomie sur le nombre de caractères gardés).
        var desc = description?.Trim() ?? "";
        int low = 0, high = desc.Length - 1;
        string? best = null;
        while (low <= high)
        {
            var mid = (low + high + 1) / 2;
            var candidate = Compose(kind, title, Cut(desc, mid), diag);
            if (fits(candidate)) { best = candidate; low = mid + 1; }
            else high = mid - 1;
        }
        if (best is not null) return new(best, true);

        // Informations techniques réduites à la version (première ligne), sans description.
        var shortDiag = diag?.Split('\n').FirstOrDefault();
        url = Compose(kind, title, null, shortDiag);
        if (fits(url)) return new(url, true);
        url = Compose(kind, title is { Length: > 60 } ? title[..60] + "…" : title, null, null);
        return new(fits(url) ? url : Compose(kind, null, null, null), true);
    }

    /// <summary>Début d'un texte (<paramref name="length"/> caractères au plus), coupé au dernier mot entier s'il n'est
    /// pas trop loin, suivi de « … ». Zéro : rien.</summary>
    private static string? Cut(string text, int length)
    {
        if (length <= 0) return null;
        if (length >= text.Length) return text;
        var cut = text[..length];
        var space = cut.LastIndexOfAny([' ', '\n']);
        if (space > length * 2 / 3) cut = cut[..space];
        return cut.TrimEnd() + "…";
    }

    private static string Compose(ReportKind kind, string? title, string? description, string? diagnostics)
    {
        var q = new List<string> { "template=" + (kind == ReportKind.Problem ? BugTemplate : IdeaTemplate) };
        void Add(string key, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value)) q.Add(key + "=" + QueryValue(value.Trim()));
        }
        Add("title", title);
        if (kind == ReportKind.Problem)
        {
            Add("version", Updates.CurrentVersion);
            Add("platform", PlatformSummary());
            Add("what", description);
            Add("diagnostics", diagnostics);
        }
        else
        {
            Add("need", description);
            Add("context", diagnostics);
        }
        return AppVersion.RepositoryUrl + "/issues/new?" + string.Join("&", q);
    }

    /// <summary>Valeur d'un paramètre, encodée au plus court (QR code moins dense, plus de texte avant la limite) :
    /// espace → « + » (comme dans la documentation de GitHub), ponctuation permise dans une requête (RFC 3986) laissée
    /// telle quelle ; « & », « = », « + », « ; », « # », « % », caractères de contrôle et non ASCII en %XX (UTF-8).</summary>
    private static string QueryValue(string value)
    {
        var sb = new StringBuilder(value.Length + 16);
        foreach (var b in Encoding.UTF8.GetBytes(value))
        {
            var c = (char)b;
            if (c == ' ') sb.Append('+');
            else if (b < 0x80 && (char.IsAsciiLetterOrDigit(c) || "-._~!$'()*,:/?@".Contains(c))) sb.Append(c);
            else sb.Append('%').Append(b.ToString("X2", CultureInfo.InvariantCulture));
        }
        return sb.ToString();
    }

    /// <summary>Rapport complet en Markdown (copié dans le presse-papiers, à coller dans l'issue).</summary>
    public static string FullText(ReportKind kind, string? title, string? description, string? diagnostics)
    {
        var sb = new StringBuilder();
        if (!string.IsNullOrWhiteSpace(title)) sb.Append("## ").AppendLine(title.Trim()).AppendLine();
        if (!string.IsNullOrWhiteSpace(description)) sb.AppendLine(description.Trim()).AppendLine();
        if (kind == ReportKind.Problem)
        {
            sb.Append("Version: ").AppendLine(Updates.CurrentVersion);
            sb.Append("Platform: ").AppendLine(PlatformSummary());
        }
        if (!string.IsNullOrWhiteSpace(diagnostics)) sb.AppendLine().AppendLine("```text").AppendLine(diagnostics.Trim()).AppendLine("```");
        return sb.ToString().TrimEnd() + "\n";
    }
}

/// <summary>Journal à joindre à un signalement public : copie de la fin du journal où sont masqués, en plus des
/// identifiants (déjà masqués à l'écriture, voir <see cref="Log.Redact"/>), les adresses des serveurs, les adresses IP,
/// les adresses MAC, les e-mails et le nom du compte Windows.</summary>
public static partial class ReportLog
{
    /// <summary>Fin du journal retenue (sessions récentes) : assez pour comprendre, assez petit pour un signalement.</summary>
    public const int MaxChars = 1_000_000;

    private const string StartMarker = " INFO Démarrage de MilfTV ";
    private const string CrashMarker = "Exception non gérée";

    /// <summary>Hôtes publics laissés en clair (services utilisés par MilfTV pour tout le monde).</summary>
    private static readonly HashSet<string> PublicHosts = new(StringComparer.OrdinalIgnoreCase)
    {
        "github.com", "api.github.com", "objects.githubusercontent.com", "raw.githubusercontent.com",
        "themoviedb.org", "www.themoviedb.org", "api.themoviedb.org", "image.tmdb.org",
        "youtube.com", "www.youtube.com", "youtube-nocookie.com", "www.youtube-nocookie.com", "i.ytimg.com",
        "iptv-org.github.io", "localhost", "127.0.0.1",
    };

    [GeneratedRegex(@"\b([a-z][a-z0-9+.-]{1,15})://(?:[^/\s@'""<>]*@)?(\[[0-9a-f:.]+\]|[^/\s:?#'""<>\\]+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex UrlHost();

    [GeneratedRegex(@"(?<![\w.])(?:25[0-5]|2[0-4]\d|1?\d?\d)(?:\.(?:25[0-5]|2[0-4]\d|1?\d?\d)){3}(?![\w.])", RegexOptions.CultureInvariant)]
    private static partial Regex IPv4();

    [GeneratedRegex(@"\b[0-9a-f]{2}(?::[0-9a-f]{2}){5}\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Mac();

    [GeneratedRegex(@"[\w.+-]+@[\w-]+(?:\.[\w-]+)+", RegexOptions.CultureInvariant)]
    private static partial Regex Email();

    [GeneratedRegex(@"([\\/]Users[\\/])[^\\/\s""']+", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex WindowsUserPath();

    /// <summary>Masque un texte destiné à un signalement public (message d'erreur, journal). Les hôtes reçoivent un
    /// alias stable (« server-1 »…) : on voit encore que deux lignes parlent du même serveur.</summary>
    public static string Sanitize(string? text) => string.IsNullOrEmpty(text) ? text ?? "" : new Masker().Apply(text);

    private sealed class Masker
    {
        private readonly Dictionary<string, string> _hosts = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _ips = new(StringComparer.Ordinal);

        private string HostAlias(string host)
        {
            if (!_hosts.TryGetValue(host, out var alias)) _hosts[host] = alias = "server-" + (_hosts.Count + 1);
            return alias;
        }

        public string Apply(string text)
        {
            text = Log.Redact(text);
            // Noms des profils (souvent des prénoms) et des sources (souvent le nom du fournisseur).
            foreach (var (name, alias) in KnownNames())
                text = Regex.Replace(text, @"(?<!\w)" + Regex.Escape(name) + @"(?!\w)", alias, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            // Serveurs des sources (et de leur guide TV) : masqués partout, même cités sans « http:// ».
            foreach (var host in KnownHosts())
                text = Regex.Replace(text, Regex.Escape(host), HostAlias(host), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            text = UrlHost().Replace(text, m =>
            {
                var host = m.Groups[2].Value;
                if (PublicHosts.Contains(host) || host.StartsWith("server-", StringComparison.Ordinal)) return m.Value.Contains('@') ? $"{m.Groups[1].Value}://***@{host}" : m.Value;
                return $"{m.Groups[1].Value}://{(m.Value.Contains('@') ? "***@" : "")}{HostAlias(host)}";
            });
            text = IPv4().Replace(text, m => m.Value is "127.0.0.1" or "0.0.0.0" or "255.255.255.255"
                ? m.Value
                : _ips.TryGetValue(m.Value, out var a) ? a : _ips[m.Value] = "ip-" + (_ips.Count + 1));
            text = Mac().Replace(text, "**:**:**:**:**:**");
            text = Email().Replace(text, "***@***");
            return WindowsUserPath().Replace(text, "$1***");
        }

        private static List<(string Name, string Alias)> KnownNames()
        {
            var names = new List<(string, string)>();
            try
            {
                var s = SettingsStore.Current;
                var i = 0;
                foreach (var p in s.Profiles.ToArray())
                    if (p.Name?.Trim() is { Length: >= 3 } n) names.Add((n, "profile-" + ++i));
                i = 0;
                foreach (var src in s.Sources.ToArray())
                    if (src.Name?.Trim() is { Length: >= 3 } n) names.Add((n, "source-" + ++i));
            }
            catch { /* réglages en cours de modification */ }
            // Les plus longs d'abord : « TV Maison 2 » avant « TV Maison ».
            return names.OrderByDescending(x => x.Item1.Length).ToList();
        }

        private static IEnumerable<string> KnownHosts()
        {
            var hosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                foreach (var s in SettingsStore.Current.Sources.ToArray())
                    foreach (var url in new[] { s.Url, s.EpgUrl })
                        if (HostOf(url) is { Length: > 3 } h && !PublicHosts.Contains(h)) hosts.Add(h);
            }
            catch { /* réglages en cours de modification : masquage générique seulement */ }
            // Les plus longs d'abord : « tv.exemple.com » avant « exemple.com ».
            return hosts.OrderByDescending(h => h.Length);
        }

        private static string? HostOf(string? url) =>
            !string.IsNullOrWhiteSpace(url) && Uri.TryCreate(url.Contains("://") ? url : "http://" + url, UriKind.Absolute, out var u) ? u.Host : null;
    }

    /// <summary>Fin du journal (session précédente comprise), masquée, avec un en-tête explicatif.</summary>
    public static string Create()
    {
        var text = ReadTail(MaxChars);
        var sb = new StringBuilder();
        sb.AppendLine($"MilfTV log — {DateTime.Now:yyyy-MM-dd HH:mm} — server addresses, IP and MAC addresses, e-mails and credentials are masked.");
        sb.AppendLine(ProblemReport.Diagnostics());
        sb.AppendLine(new string('─', 60));
        sb.Append(text.Length == 0 ? "(empty log)" : Sanitize(text));
        return sb.ToString();
    }

    /// <summary>La session précédente s'est-elle arrêtée sur une exception non gérée ? Renvoie alors sa première ligne
    /// (type et message, masqués), sinon null. Le journal de la session en cours commence déjà par sa ligne de démarrage.</summary>
    public static string? PreviousSessionCrash()
    {
        try
        {
            var text = ReadTail(4_000_000);
            var last = text.LastIndexOf(StartMarker, StringComparison.Ordinal);
            if (last <= 0) return null;
            var previous = text.LastIndexOf(StartMarker, last - 1, StringComparison.Ordinal);
            if (previous < 0) return null;
            var session = text[previous..last];
            var i = session.LastIndexOf(CrashMarker, StringComparison.Ordinal);
            if (i < 0) return null;
            var line = session[(i + CrashMarker.Length)..];
            var end = line.IndexOfAny(['\r', '\n']);
            line = (end >= 0 ? line[..end] : line).Trim().TrimStart(':').Trim();
            return Sanitize(line.Length > 300 ? line[..300] + "…" : line);
        }
        catch (Exception ex)
        {
            Log.Warn("Recherche d'un plantage précédent : " + ex.Message);
            return null;
        }
    }

    /// <summary>Fin du journal courant, complétée par celle du journal précédent (rotation) si besoin.</summary>
    private static string ReadTail(int maxChars)
    {
        var current = Path.Combine(AppPaths.Logs, "milftv.log");
        var old = current + ".old";
        var text = ReadShared(current);
        if (text.Length < maxChars && File.Exists(old)) text = ReadShared(old) + text;
        return text.Length > maxChars ? text[^maxChars..] : text;
    }

    /// <summary>Lecture sans bloquer l'écriture en cours du journal.</summary>
    private static string ReadShared(string path)
    {
        try
        {
            if (!File.Exists(path)) return "";
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var reader = new StreamReader(fs, Encoding.UTF8);
            return reader.ReadToEnd();
        }
        catch { return ""; }
    }
}
