using System.Net;

namespace MilfTV.Core.Cast;

/// <summary>Protocole de diffusion d'un appareil.</summary>
public enum CastKind
{
    /// <summary>Google Cast : Chromecast, Google TV, Android TV.</summary>
    GoogleCast,
    /// <summary>Lecteur DLNA / UPnP (MediaRenderer) : la plupart des téléviseurs connectés.</summary>
    Dlna,
}

/// <summary>Appareil de diffusion trouvé sur le réseau local.</summary>
public sealed record CastDevice(CastKind Kind, string Id, string Name, string? Model, IPAddress Address, int Port,
    string? AvTransportUrl = null, string? RenderingControlUrl = null)
{
    public string KindLabel => Kind == CastKind.GoogleCast ? "Google Cast" : "DLNA";
    public string Detail => string.IsNullOrWhiteSpace(Model) ? KindLabel : $"{Model} · {KindLabel}";
}

/// <summary>Média envoyé à l'appareil : l'adresse du flux, lue directement par l'appareil.</summary>
public sealed record CastMedia(string Url, string Title, string? Subtitle, string? ImageUrl, bool IsLive, string ContentType)
{
    /// <summary>Type MIME déduit de l'extension de l'adresse (les appareils en ont besoin pour choisir leur lecteur).</summary>
    public static string GuessContentType(string url, bool isLive)
    {
        var path = Uri.TryCreate(url, UriKind.Absolute, out var u) ? u.AbsolutePath : url;
        return Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".m3u8" or ".m3u" => "application/x-mpegURL",
            ".mpd" => "application/dash+xml",
            ".mp4" or ".m4v" => "video/mp4",
            ".mkv" => "video/x-matroska",
            ".webm" => "video/webm",
            ".ts" or ".m2ts" => "video/mp2t",
            ".avi" => "video/x-msvideo",
            ".mov" => "video/quicktime",
            ".flv" => "video/x-flv",
            ".mp3" => "audio/mpeg",
            ".aac" => "audio/aac",
            _ => isLive ? "video/mp2t" : "video/mp4",
        };
    }
}

public enum CastState { Idle, Loading, Buffering, Playing, Paused, Ended, Error }

/// <summary>État de lecture sur l'appareil. Volume : 0 à 1 (null s'il n'est pas connu).</summary>
public sealed record CastStatus(CastState State, double Position, double Duration, double? Volume, string? Error = null);

/// <summary>Erreur de diffusion, avec un message destiné à l'utilisateur.</summary>
public sealed class CastException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>Connexion à un appareil de diffusion : envoi d'un média puis télécommande.</summary>
public interface ICastSession : IAsyncDisposable
{
    CastDevice Device { get; }
    /// <summary>Envoie le média et lance la lecture (à la position donnée, en secondes, pour un film ou un épisode).</summary>
    Task LoadAsync(CastMedia media, double startSeconds, CancellationToken ct);
    Task PlayAsync(CancellationToken ct);
    Task PauseAsync(CancellationToken ct);
    Task SeekAsync(double seconds, CancellationToken ct);
    /// <summary>Volume de l'appareil, de 0 à 1.</summary>
    Task SetVolumeAsync(double level, CancellationToken ct);
    Task<CastStatus> GetStatusAsync(CancellationToken ct);
    /// <summary>Arrête la lecture sur l'appareil (et ferme le lecteur de l'appareil pour Google Cast).</summary>
    Task StopAsync(CancellationToken ct);
}

public static class CastSessions
{
    public static async Task<ICastSession> ConnectAsync(CastDevice device, CancellationToken ct) => device.Kind switch
    {
        CastKind.GoogleCast => await GoogleCastSession.ConnectAsync(device, ct).ConfigureAwait(false),
        CastKind.Dlna => new DlnaSession(device),
        _ => throw new NotSupportedException(device.Kind.ToString()),
    };
}
