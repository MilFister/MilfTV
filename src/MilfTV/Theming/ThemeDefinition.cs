using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Avalonia.Media;

namespace MilfTV.Theming;

/// <summary>Thème complet au format de fichier « .milftv-theme » (JSON), créé dans l'éditeur, importé ou intégré.
/// Chaque version (sombre, claire) donne quatre couleurs de base ; les autres teintes de l'interface en sont déduites,
/// et « colors » permet d'en fixer certaines précisément (clés de <see cref="ThemeDefinition.ColorKeys"/>).</summary>
public sealed class ThemeDefinition
{
    public const string FormatName = "milftv-theme";
    public const string Extension = ".milftv-theme";
    public const int CurrentVersion = 2;
    public const double MaxRadius = 28;
    /// <summary>Taille maximale d'un fichier de thème (image de fond comprise).</summary>
    public const int MaxFileLength = 4 * 1024 * 1024;
    /// <summary>Taille maximale de l'image de fond intégrée (en caractères base64).</summary>
    public const int MaxImageLength = 3 * 1024 * 1024;
    /// <summary>Taille maximale de la feuille de style.</summary>
    public const int MaxCssLength = 64 * 1024;

    public string Format { get; set; } = FormatName;
    public int Version { get; set; } = CurrentVersion;
    /// <summary>Identifiant local (« custom:… ») : absent des fichiers exportés, attribué à l'import.</summary>
    public string? Id { get; set; }
    public string Name { get; set; } = "";
    public string? Author { get; set; }
    public string? Description { get; set; }
    /// <summary>Arrondi des cartes, en pixels (0 = angles droits) ; affiches, boutons et champs en sont déduits.</summary>
    public double Radius { get; set; } = 14;
    public ThemePalette? Dark { get; set; }
    public ThemePalette? Light { get; set; }

    // Version 2 : tout ce qui est visuel (facultatif : absent = comportement habituel).
    public ThemeTypography? Typography { get; set; }
    public ThemeBackground? Background { get; set; }
    public ThemeEffects? Effects { get; set; }
    public ThemeNav? Nav { get; set; }
    /// <summary>Disposition de l'accueil (null = rangées choisies par le profil).</summary>
    public HomeLayout? Home { get; set; }
    /// <summary>Feuille de style MilfTV (syntaxe proche du CSS, voir StyleSheet).</summary>
    public string? Css { get; set; }

    /// <summary>Teintes de l'interface qu'un thème peut fixer dans « colors ».</summary>
    public static readonly string[] ColorKeys =
    {
        "AppBg", "AppBgAlt", "Surface", "SurfaceHover", "SurfaceActive", "SurfaceRaised", "BorderSubtle", "BorderStrong",
        "TextPrimary", "TextSecondary", "TextMuted", "Accent", "AccentHover", "AccentPressed", "AccentSoft", "AccentSofter",
        "OnAccent", "Danger", "Success", "Warning", "Live", "Placeholder", "PlaceholderText", "GlassBg",
    };

    public ThemeDefinition Clone() => JsonSerializer.Deserialize<ThemeDefinition>(JsonSerializer.Serialize(this, FileOptions), FileOptions)!;

    // ───────────── Fichier ─────────────

    private static readonly JsonSerializerOptions FileOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    /// <summary>Contenu du fichier exporté (sans l'identifiant local).</summary>
    public string ToFileJson()
    {
        var copy = Clone();
        copy.Id = null;
        copy.Format = FormatName;
        copy.Version = CurrentVersion;
        return JsonSerializer.Serialize(copy, FileOptions);
    }

    /// <summary>Thème déjà enregistré (réglages, sauvegarde restaurée, configuration distante) : mêmes contrôles qu'à
    /// l'import (taille de la feuille de style, image, couleurs…), identifiant gardé. Nul s'il est invalide.</summary>
    public static ThemeDefinition? Revalidate(ThemeDefinition t)
    {
        try
        {
            var v = Parse(t.ToFileJson());
            v.Id = t.Id;
            return v;
        }
        catch (Exception ex)
        {
            MilfTV.Core.Log.Warn($"Thème « {t.Name} » ignoré (invalide) : {ex.Message}");
            return null;
        }
    }

    /// <summary>Lit et valide un fichier de thème. Lève <see cref="FormatException"/> avec un message pour l'utilisateur.
    /// Le contenu ne sert qu'à des couleurs et des textes : rien n'y est exécuté.</summary>
    public static ThemeDefinition Parse(string json)
    {
        if (json.Length > MaxFileLength) throw new FormatException(Localization.Loc.T("ThemeEd.ErrFile"));
        ThemeDefinition? t;
        try { t = JsonSerializer.Deserialize<ThemeDefinition>(json, FileOptions); }
        catch (JsonException ex) { throw new FormatException(Localization.Loc.T("ThemeEd.ErrFile"), ex); }
        if (t is null || (t.Format is { Length: > 0 } f && f != FormatName)) throw new FormatException(Localization.Loc.T("ThemeEd.ErrFile"));
        t.Format = FormatName;
        t.Id = null;
        t.Name = CleanText(t.Name, 40);
        if (t.Name.Length == 0) t.Name = Localization.Loc.T("ThemeEd.Untitled");
        t.Author = CleanText(t.Author, 40) is { Length: > 0 } a ? a : null;
        t.Description = CleanText(t.Description, 200) is { Length: > 0 } d ? d : null;
        t.Radius = double.IsFinite(t.Radius) ? Math.Clamp(Math.Round(t.Radius), 0, MaxRadius) : 14;
        t.Dark = ValidPalette(t.Dark);
        t.Light = ValidPalette(t.Light);
        if (t.Dark is null && t.Light is null) throw new FormatException(Localization.Loc.T("ThemeEd.ErrFile"));
        ValidateExtras(t);
        return t;
    }

    /// <summary>Parties de la version 2 : valeurs hors limites ramenées dans les bornes, valeurs inconnues retirées.</summary>
    private static void ValidateExtras(ThemeDefinition t)
    {
        static double Clamp(double v, double min, double max, double fallback) => double.IsFinite(v) ? Math.Clamp(v, min, max) : fallback;
        static string? Font(string? f) => CleanText(f, 60) is { Length: > 0 } x && !x.Contains('/') && !x.Contains('\\') && !x.Contains(':') ? x : null;
        static string OneOf(string? v, string[] allowed, string fallback) => v is not null && allowed.Contains(v) ? v : fallback;

        if (t.Typography is { } ty)
        {
            ty.Display = Font(ty.Display);
            ty.Text = Font(ty.Text);
            ty.Zoom = Clamp(ty.Zoom, 80, 130, 100);
        }
        if (t.Background is { } bg)
        {
            bg.Kind = OneOf(bg.Kind, new[] { "color", "gradient", "image" }, "color");
            bg.Colors = (bg.Colors ?? new()).Select(c => CleanText(c, 40)).Where(c => c.Length > 0).Take(4).ToList();
            bg.Angle = Clamp(bg.Angle, -360, 360, 160);
            bg.Dim = Clamp(bg.Dim, 0, 90, 55);
            bg.Blur = Clamp(bg.Blur, 0, 40, 0);
            // Image : intégrée seulement (pas d'adresse externe : un thème partagé ne doit rien télécharger).
            if (bg.Image is not null && (bg.Image.Length > MaxImageLength || !bg.Image.StartsWith("data:image/", StringComparison.Ordinal)
                                         || !bg.Image.Contains(";base64,", StringComparison.Ordinal)))
                bg.Image = null;
            if (bg.Kind == "image" && bg.Image is null) bg.Kind = "color";
        }
        if (t.Effects is { } fx)
        {
            fx.Hover = OneOf(fx.Hover, ThemeEffects.HoverKinds, "default");
            fx.Motion = OneOf(fx.Motion, ThemeEffects.MotionKinds, "default");
        }
        if (t.Nav is { } nav)
        {
            nav.Position = OneOf(nav.Position, ThemeNav.Positions, "left");
            nav.Items = (nav.Items ?? new())
                .Where(i => i is not null && ThemeNav.Keys.Contains(i.Key)).GroupBy(i => i.Key).Select(g => g.First())
                .Select(i => new ThemeNavItem { Key = i.Key, Label = CleanText(i.Label, 24) is { Length: > 0 } l ? l : null, Hidden = i.Hidden && i.Key != "home" })
                .ToList();
        }
        if (t.Home is { } home)
        {
            home.Blocks = (home.Blocks ?? new())
                .Where(b => b is not null && HomeBlock.Types.Contains(b.Type)).GroupBy(b => b.Type).Select(g => g.First())
                .Select(b => new HomeBlock
                {
                    Type = b.Type,
                    Line = Math.Clamp(b.Line, 0, 100),
                    Span = Math.Clamp(b.Span, HomeBlock.MinSpan, 12),
                    Title = CleanText(b.Title, 40) is { Length: > 0 } ti ? ti : null,
                    ShowTitle = b.ShowTitle,
                    Card = b.Card is not null && HomeBlock.CardKinds.Contains(b.Card) ? b.Card : null,
                    Size = OneOf(b.Size, HomeBlock.Sizes, "m"),
                    Arrange = OneOf(b.Arrange, HomeBlock.Arranges, "rail"),
                    Max = Math.Clamp(b.Max, 4, 40),
                }).ToList();
            home.Normalize();
            if (home.Blocks.Count == 0) t.Home = null;
        }
        if (t.Css is not null)
        {
            t.Css = t.Css.Length > MaxCssLength ? t.Css[..MaxCssLength] : t.Css;
            if (string.IsNullOrWhiteSpace(t.Css)) t.Css = null;
        }
    }

    private static ThemePalette? ValidPalette(ThemePalette? p)
    {
        if (p is null || !TryColor(p.Background, out _) || !TryColor(p.Surface, out _) || !TryColor(p.Text, out _) || !TryColor(p.Accent, out _))
            return null;
        if (p.Colors is { } extra)
        {
            // Clés inconnues ou couleurs illisibles : ignorées (fichier d'une version plus récente, faute de frappe).
            var kept = extra.Where(kv => ColorKeys.Contains(kv.Key) && TryColor(kv.Value, out _)).Take(ColorKeys.Length).ToDictionary(kv => kv.Key, kv => kv.Value);
            p.Colors = kept.Count > 0 ? kept : null;
        }
        return p;
    }

    private static string CleanText(string? s, int max)
    {
        if (string.IsNullOrWhiteSpace(s)) return "";
        var sb = new StringBuilder();
        foreach (var ch in s.Trim())
            if (!char.IsControl(ch)) sb.Append(ch);
        var r = sb.ToString();
        return r.Length > max ? r[..max].TrimEnd() : r;
    }

    public static bool TryColor(string? value, out Color color)
    {
        color = default;
        return !string.IsNullOrWhiteSpace(value) && value.Trim().StartsWith('#') && Color.TryParse(value.Trim(), out color);
    }

    /// <summary>Nom de fichier proposé à l'export.</summary>
    public string FileName()
    {
        var invalid = Path.GetInvalidFileNameChars();
        var name = new string(Name.Select(c => invalid.Contains(c) ? '-' : c).ToArray()).Trim();
        return (name.Length == 0 ? "theme" : name) + Extension;
    }
}

/// <summary>Couleurs d'une version (sombre ou claire) : fond, surfaces (cartes, panneaux), texte et accent, au format #RRGGBB.</summary>
public sealed class ThemePalette
{
    public string Background { get; set; } = "#101014";
    public string Surface { get; set; } = "#1C1C22";
    public string Text { get; set; } = "#F4F4F6";
    public string Accent { get; set; } = "#7C5CFF";
    /// <summary>Réglage fin facultatif : teintes fixées (clés de <see cref="ThemeDefinition.ColorKeys"/>).</summary>
    public Dictionary<string, string>? Colors { get; set; }

    public ThemePalette Copy() => new() { Background = Background, Surface = Surface, Text = Text, Accent = Accent, Colors = Colors is null ? null : new(Colors) };
}

