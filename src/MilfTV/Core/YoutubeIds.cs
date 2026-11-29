using System.Text.RegularExpressions;

namespace MilfTV.Core;

/// <summary>Identifiant d'une vidéo YouTube (11 caractères), tiré d'un identifiant ou d'une adresse.</summary>
public static partial class YoutubeIds
{
    public static string? Parse(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        var s = raw.Trim();
        if (IdRegex().IsMatch(s)) return s;
        var m = UrlRegex().Match(s);
        return m.Success ? m.Groups[1].Value : null;
    }

    [GeneratedRegex(@"^[A-Za-z0-9_-]{11}$")]
    private static partial Regex IdRegex();

    [GeneratedRegex(@"(?:youtu\.be/|youtube(?:-nocookie)?\.com/(?:watch\?(?:[^#]*&)?v=|embed/|v/|shorts/|live/))([A-Za-z0-9_-]{11})", RegexOptions.IgnoreCase)]
    private static partial Regex UrlRegex();
}
