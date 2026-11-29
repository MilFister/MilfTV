using SkiaSharp;

namespace MilfTV.Theming;

/// <summary>Image de fond d'un thème : réduite et compressée à l'import (elle voyage dans le fichier du thème),
/// floutée une fois à l'affichage.</summary>
public static class BackgroundImage
{
    /// <summary>Taille maximale gardée : largement assez pour un fond qu'on assombrit.</summary>
    private const int MaxWidth = 1920, MaxHeight = 1200;

    /// <summary>Image choisie par l'utilisateur → « data:image/jpeg;base64,… » assez léger pour le fichier du thème.
    /// Null si l'image est illisible.</summary>
    public static string? Encode(Stream input)
    {
        using var ms = new MemoryStream();
        input.CopyTo(ms);
        using var source = SKBitmap.Decode(ms.ToArray());
        if (source is null) return null;
        // Taille réduite, puis qualité baissée tant que le fichier reste trop lourd.
        foreach (var (maxW, maxH, quality) in new[] { (MaxWidth, MaxHeight, 82), (MaxWidth, MaxHeight, 70), (1600, 1000, 65), (1280, 800, 60) })
        {
            var scale = Math.Min(1, Math.Min((double)maxW / source.Width, (double)maxH / source.Height));
            var w = Math.Max(1, (int)Math.Round(source.Width * scale));
            var h = Math.Max(1, (int)Math.Round(source.Height * scale));
            using var resized = scale < 1 ? source.Resize(new SKImageInfo(w, h), SKFilterQuality.High) : source.Copy();
            if (resized is null) return null;
            using var image = SKImage.FromBitmap(resized);
            using var data = image.Encode(SKEncodedImageFormat.Jpeg, quality);
            var uri = "data:image/jpeg;base64," + Convert.ToBase64String(data.ToArray());
            if (uri.Length <= ThemeDefinition.MaxImageLength) return uri;
        }
        return null;
    }

    /// <summary>Dimensions maximales d'une image de thème ou d'avatar (40 millions de pixels) : une petite image peut
    /// annoncer 20 000 × 20 000 pixels et demander 1,6 Go une fois décodée (plantage faute de mémoire, surtout sous Android).</summary>
    public const long MaxPixels = 40_000_000;

    /// <summary>Dimensions lues dans l'en-tête, sans décoder l'image : raisonnables ou non.</summary>
    public static bool HasReasonableSize(byte[] bytes)
    {
        try
        {
            using var stream = new SKMemoryStream(bytes);
            using var codec = SKCodec.Create(stream);
            return codec is not null && (long)codec.Info.Width * codec.Info.Height is > 0 and <= MaxPixels;
        }
        catch { return false; }
    }

    /// <summary>Image floutée (rayon 0 à 40), rendue en JPEG.</summary>
    public static byte[] Blur(byte[] bytes, double radius)
    {
        if (!HasReasonableSize(bytes)) return bytes;
        using var source = SKBitmap.Decode(bytes);
        if (source is null) return bytes;
        // Flou calculé sur une image réduite (plus rapide, et le résultat est flou de toute façon).
        var scale = Math.Min(1, 960.0 / source.Width);
        var w = Math.Max(1, (int)(source.Width * scale));
        var h = Math.Max(1, (int)(source.Height * scale));
        using var small = scale < 1 ? source.Resize(new SKImageInfo(w, h), SKFilterQuality.Medium) : source.Copy();
        using var surface = SKSurface.Create(new SKImageInfo(w, h));
        var sigma = (float)(radius * scale);
        using (var paint = new SKPaint { ImageFilter = SKImageFilter.CreateBlur(sigma, sigma, SKShaderTileMode.Clamp) })
            surface.Canvas.DrawBitmap(small, 0, 0, paint);
        using var image = surface.Snapshot();
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, 85);
        return data.ToArray();
    }
}
