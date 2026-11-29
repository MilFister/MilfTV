using System.Collections.Concurrent;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace MilfTV.Core;

/// <summary>Certificats TLS dont la chaîne est incomplète. Beaucoup de serveurs (ProFTPD chez des hébergeurs, NAS,
/// fournisseurs IPTV…) n'envoient que leur propre certificat, sans le certificat intermédiaire de l'autorité qui l'a
/// signé. Windows va chercher l'intermédiaire manquant à l'adresse « CA Issuers » inscrite dans le certificat ; Android
/// ne le fait pas, et la connexion y échoue alors que le certificat est valide. On complète la chaîne de la même façon,
/// puis on la vérifie avec les autorités de confiance du système : rien n'est accepté qui ne le serait sous Windows.</summary>
public static class TlsChains
{
    private const string AuthorityInfoAccessOid = "1.3.6.1.5.5.7.1.1";
    private const int MaxDepth = 4;

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(10), MaxResponseContentBufferSize = 64 * 1024 };

    /// <summary>Certificats d'autorité déjà téléchargés, par adresse (un échec n'est pas retenu : nouvel essai plus tard).</summary>
    private static readonly ConcurrentDictionary<string, X509Certificate2> Issuers = new(StringComparer.Ordinal);

    /// <summary>Contrôle standard, complété comme sous Windows : accepte un certificat valide, ou un certificat dont la
    /// seule erreur est une chaîne incomplète que les certificats d'autorité publiés permettent de valider.</summary>
    public static bool Validate(X509Certificate? certificate, SslPolicyErrors errors) =>
        errors == SslPolicyErrors.None || AcceptIncompleteChain(certificate, errors);

    /// <summary>Vrai si la seule erreur est une chaîne incomplète et que la chaîne, complétée avec les certificats
    /// d'autorité téléchargés, aboutit à une autorité de confiance du système. Le nom du serveur a déjà été vérifié :
    /// toute autre erreur (nom, certificat expiré ou autosigné) reste refusée.</summary>
    public static bool AcceptIncompleteChain(X509Certificate? certificate, SslPolicyErrors errors)
    {
        if (errors != SslPolicyErrors.RemoteCertificateChainErrors || certificate is null) return false;
        try
        {
            var leaf = certificate as X509Certificate2 ?? new X509Certificate2(certificate);
            using var chain = new X509Chain();
            chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
            var current = leaf;
            for (var depth = 0; depth < MaxDepth; depth++)
            {
                if (IsSelfSigned(current) || FetchIssuer(current) is not { } issuer) break;
                chain.ChainPolicy.ExtraStore.Add(issuer);
                current = issuer;
            }
            if (chain.ChainPolicy.ExtraStore.Count == 0) return false;
            if (chain.Build(leaf))
            {
                Log.Info($"Certificat TLS de {leaf.GetNameInfo(X509NameType.DnsName, false)} : chaîne complétée avec le certificat de l'autorité (le serveur ne l'envoie pas)");
                return true;
            }
            Log.Warn($"Certificat TLS de {leaf.GetNameInfo(X509NameType.DnsName, false)} : chaîne non valide, même complétée ("
                + string.Join(", ", chain.ChainStatus.Select(s => s.Status)) + ")");
            return false;
        }
        catch (Exception ex)
        {
            Log.Warn("Certificat TLS : chaîne impossible à compléter (" + ex.Message + ")");
            return false;
        }
    }

    private static bool IsSelfSigned(X509Certificate2 c) => c.SubjectName.RawData.AsSpan().SequenceEqual(c.IssuerName.RawData);

    /// <summary>Certificat de l'autorité qui a signé <paramref name="c"/>, téléchargé à l'adresse « CA Issuers ».</summary>
    private static X509Certificate2? FetchIssuer(X509Certificate2 c)
    {
        foreach (var ext in c.Extensions)
        {
            if (ext.Oid?.Value != AuthorityInfoAccessOid) continue;
            var aia = ext as X509AuthorityInformationAccessExtension ?? new X509AuthorityInformationAccessExtension(ext.RawData, ext.Critical);
            foreach (var url in aia.EnumerateCAIssuersUris())
            {
                if (!Uri.TryCreate(url, UriKind.Absolute, out var u) || (u.Scheme != Uri.UriSchemeHttp && u.Scheme != Uri.UriSchemeHttps)) continue;
                if (!Issuers.TryGetValue(url, out var issuer) && Download(url) is { } downloaded) issuer = Issuers.GetOrAdd(url, downloaded);
                if (issuer is not null && issuer.SubjectName.RawData.AsSpan().SequenceEqual(c.IssuerName.RawData)) return issuer;
            }
        }
        return null;
    }

    private static X509Certificate2? Download(string url)
    {
        try
        {
            // Appelé pendant la poignée de main TLS (rappel synchrone) : attente bornée par le délai du client.
            var data = Task.Run(() => Http.GetByteArrayAsync(url)).GetAwaiter().GetResult();
            return X509CertificateLoader.LoadCertificate(data);
        }
        catch (Exception ex)
        {
            Log.Warn("Certificat d'autorité introuvable à " + url + " : " + ex.Message);
            return null;
        }
    }
}
