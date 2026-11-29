using Avalonia;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace MilfTV.Theming;

/// <summary>Thème de l'interface : palette de couleurs (versions sombre et claire) et arrondis.</summary>
public abstract class AppTheme
{
    public abstract string Id { get; }
    public abstract string Name { get; }
    /// <summary>Arrondi des cartes (px) ; affiches, boutons et fenêtres en sont déduits.</summary>
    public abstract double Radius { get; }
    public virtual bool HasDark => true;
    public virtual bool HasLight => true;
    public abstract Dictionary<string, Color> Build(bool dark);

    /// <summary>Version réellement affichée pour un mode demandé (un thème sans version claire reste sombre).</summary>
    public bool ResolveDark(bool wantDark) => wantDark ? HasDark || !HasLight : !HasLight && HasDark;

    public ThemePreview Preview(bool wantDark)
    {
        var p = Build(ResolveDark(wantDark));
        return new ThemePreview(new SolidColorBrush(p["AppBg"]), new SolidColorBrush(p["Surface"]), new SolidColorBrush(p["TextPrimary"]),
            new SolidColorBrush(p["TextMuted"]), new SolidColorBrush(p["Accent"]), new SolidColorBrush(p["BorderSubtle"]),
            new CornerRadius(Math.Min(Radius, 12) * 0.6));
    }
}

/// <summary>Couleurs d'aperçu d'un thème (galerie des paramètres).</summary>
public sealed record ThemePreview(IBrush Background, IBrush Surface, IBrush Text, IBrush Muted, IBrush Accent, IBrush Border, CornerRadius Radius);

/// <summary>Thème « couleur » : toute la palette est déduite d'une couleur d'accent (fonds légèrement teintés).</summary>
public sealed class ColorTheme(string id, string frenchName, Color accent, double saturation = 1.0) : AppTheme
{
    public override string Id { get; } = id;
    public string FrenchName { get; } = frenchName;
    public Color Accent { get; } = accent;
    public double Saturation { get; } = saturation;
    public override string Name => Localization.Loc.T("Theme." + Id);
    public override double Radius => 14;
    public IBrush Swatch => new SolidColorBrush(Accent);
    public override Dictionary<string, Color> Build(bool dark) => ThemeService.BuildFromAccent(this, dark);
}

/// <summary>Thème défini par ses couleurs (style intégré ou thème personnalisé, format « .milftv-theme »).</summary>
public sealed class DefinedTheme(ThemeDefinition definition, bool builtIn) : AppTheme
{
    public ThemeDefinition Definition { get; } = definition;
    public bool IsBuiltIn { get; } = builtIn;
    public bool IsCustom => !IsBuiltIn;
    public override string Id => Definition.Id ?? "";
    public override string Name => IsBuiltIn ? Localization.Loc.T("Theme." + Definition.Name) : Definition.Name;
    public string? Author => IsBuiltIn ? null : Definition.Author;
    public override double Radius => Math.Clamp(Definition.Radius, 0, ThemeDefinition.MaxRadius);
    public override bool HasDark => Definition.Dark is not null;
    public override bool HasLight => Definition.Light is not null;
    public override Dictionary<string, Color> Build(bool dark) =>
        ThemeService.BuildFromPalette((dark ? Definition.Dark : Definition.Light) ?? Definition.Dark ?? Definition.Light!, dark);
}

/// <summary>Thèmes clair / sombre, couleurs, styles et thèmes personnalisés. Toutes les couleurs de l'interface sont des
/// pinceaux nommés dont on modifie la couleur à chaud (DynamicResource), de même pour les arrondis.</summary>
public static class ThemeService
{
    /// <summary>Couleurs : palette déduite d'un accent.</summary>
    public static IReadOnlyList<ColorTheme> Themes { get; } = new[]
    {
        new ColorTheme("minuit", "Minuit", Color.Parse("#7C5CFF")),
        new ColorTheme("ocean", "Océan", Color.Parse("#2F8CFF")),
        new ColorTheme("lagon", "Lagon", Color.Parse("#14B8A6")),
        new ColorTheme("emeraude", "Émeraude", Color.Parse("#22C55E")),
        new ColorTheme("ambre", "Ambre", Color.Parse("#F59E0B")),
        new ColorTheme("corail", "Corail", Color.Parse("#FF6B4A")),
        new ColorTheme("rubis", "Rubis", Color.Parse("#E5484D")),
        new ColorTheme("rose", "Rose", Color.Parse("#EC4899")),
        new ColorTheme("lavande", "Lavande", Color.Parse("#A78BFA")),
        new ColorTheme("graphite", "Graphite", Color.Parse("#94A3B8"), 0.15),
    };

    /// <summary>Styles intégrés, inspirés des grandes plateformes de vidéo (noms et couleurs propres à MilfTV).</summary>
    public static IReadOnlyList<DefinedTheme> Styles { get; } = BuiltInStyles.All.Select(d => new DefinedTheme(d, builtIn: true)).ToList();

    /// <summary>Thèmes créés ou importés par l'utilisateur (réglages partagés).</summary>
    public static IReadOnlyList<DefinedTheme> Custom { get; private set; } = Array.Empty<DefinedTheme>();

    /// <summary>Thèmes personnels : chacun repasse les contrôles de l'import (un thème arrivé par une sauvegarde ou la
    /// configuration distante n'a pas été vérifié sur cet appareil).</summary>
    public static void SetCustomThemes(IEnumerable<ThemeDefinition>? themes) =>
        Custom = (themes ?? []).Where(t => !string.IsNullOrEmpty(t.Id))
            .Select(ThemeDefinition.Revalidate).OfType<ThemeDefinition>()
            .Where(t => t.Dark is not null || t.Light is not null)
            .Select(t => new DefinedTheme(t, builtIn: false)).ToList();

    public static AppTheme Find(string? id) =>
        (AppTheme?)Themes.FirstOrDefault(t => t.Id == id) ?? (AppTheme?)Styles.FirstOrDefault(t => t.Id == id)
        ?? (AppTheme?)Custom.FirstOrDefault(t => t.Id == id) ?? Themes[0];

    public static string CurrentMode { get; private set; } = "Dark";
    public static AppTheme Current { get; private set; } = Themes[0];
    public static bool IsDark { get; private set; } = true;
    /// <summary>Mode demandé par l'utilisateur (avant adaptation au thème : un thème sans version claire reste sombre).</summary>
    public static bool WantsDark { get; private set; } = true;

    public static event Action? Changed;

    private static readonly string[] Keys =
    {
        "AppBg", "AppBgAlt", "Surface", "SurfaceHover", "SurfaceActive", "SurfaceRaised", "BorderSubtle", "BorderStrong",
        "TextPrimary", "TextSecondary", "TextMuted", "Accent", "AccentHover", "AccentPressed", "AccentSoft", "AccentSofter",
        "OnAccent", "Danger", "Success", "Warning", "Live", "Scrim", "ScrimStrong", "Placeholder", "PlaceholderText", "GlassBg", "Shadow", "AppBgClear",
        "SuccessHover", "SuccessPressed", "OnSuccess"
    };

    /// <summary>Teintes tirées de la couleur de succès (celle du thème si elle la fixe) : survol, appui, texte posé dessus.
    /// Thème vert (Émeraude…) : le succès (déjà vu, coches…) reprend exactement le vert de son accent.</summary>
    private static void DeriveSuccess(AppTheme theme, Dictionary<string, Color> p, bool dark)
    {
        var pal = theme is DefinedTheme dt ? (dark ? dt.Definition.Dark : dt.Definition.Light) ?? dt.Definition.Dark ?? dt.Definition.Light : null;
        if (pal?.Colors?.ContainsKey("Success") != true && IsGreen(p["Accent"]))
        {
            p["Success"] = p["Accent"];
            p["SuccessHover"] = p["AccentHover"];
            p["SuccessPressed"] = p["AccentPressed"];
            p["OnSuccess"] = p["OnAccent"];
            return;
        }
        var success = p["Success"];
        var (h, s, l) = ToHsl(success);
        p["SuccessHover"] = Hsl(h, s, dark ? Math.Min(0.9, l + 0.07) : Math.Max(0.12, l - 0.07));
        p["SuccessPressed"] = Hsl(h, s, dark ? Math.Max(0.15, l - 0.06) : Math.Max(0.08, l - 0.13));
        p["OnSuccess"] = Luminance(success) > 0.55 ? Color.Parse("#111111") : Colors.White;
    }

    /// <summary>Couleur franchement verte (ni bleu-vert, ni olive terne, ni presque noire ou blanche).</summary>
    private static bool IsGreen(Color c)
    {
        var (h, s, l) = ToHsl(c);
        return h is >= 75 and <= 165 && s >= 0.25 && l is >= 0.2 and <= 0.8;
    }

    /// <summary>Transition visuelle fournie par la fenêtre (fondu enchaîné) : reçoit le changement à appliquer.
    /// Absente (démarrage, tests), le thème change directement.</summary>
    public static Action<Action>? Transition { get; set; }

    public static void Apply(string? mode, string? themeId)
    {
        _previewing = false;
        if (Transition is { } transition) transition(() => ApplyCore(mode, Find(themeId)));
        else ApplyCore(mode, Find(themeId));
    }

    private static bool _previewing;

    /// <summary>Aperçu en direct (éditeur de thème) : appliqué tout de suite, sans fondu, dans la version demandée.</summary>
    public static void Preview(AppTheme theme, bool dark)
    {
        _previewing = true;
        ApplyCore(dark ? "Dark" : "Light", theme, keepMode: true);
    }

    public static bool IsPreviewing => _previewing;

    private static void ApplyCore(string? mode, AppTheme theme, bool keepMode = false)
    {
        using var measure = Core.Perf.Measure("Thème appliqué");
        var app = Application.Current;
        if (app is null) return;
        var requested = mode is "Light" or "Dark" or "System" ? mode : "Dark";
        if (!keepMode) CurrentMode = requested;
        Current = theme;

        WantsDark = requested switch
        {
            "Light" => false,
            "Dark" => true,
            _ => app.PlatformSettings?.GetColorValues().ThemeVariant != PlatformThemeVariant.Light
        };
        IsDark = theme.ResolveDark(WantsDark);
        app.RequestedThemeVariant = IsDark ? ThemeVariant.Dark : ThemeVariant.Light;

        var p = theme.Build(IsDark);
        DeriveSuccess(theme, p, IsDark);
        foreach (var key in Keys)
        {
            var color = p[key];
            if (app.Resources.TryGetResource(key, null, out var existing) && existing is SolidColorBrush b)
                b.Color = color;
            else
                app.Resources[key] = new SolidColorBrush(color);
            app.Resources[key + "Color"] = color;
        }

        // Arrondis : cartes, affiches, contrôles Fluent (boutons, champs, listes) et fenêtres surgissantes.
        var r = theme.Radius;
        app.Resources["CardRadius"] = new CornerRadius(r);
        app.Resources["PosterRadius"] = new CornerRadius(Math.Round(r * 0.85));
        app.Resources["ControlCornerRadius"] = new CornerRadius(Math.Round(Math.Min(r, 20) * 0.7));
        app.Resources["OverlayCornerRadius"] = new CornerRadius(r);
        app.Resources["PanelRadius"] = new CornerRadius(Math.Round(Math.Min(r * 1.3, 22)));
        app.Resources["HeroRadius"] = new CornerRadius(Math.Round(Math.Min(r * 1.7, 26)));
        app.Resources["NavRadius"] = new CornerRadius(Math.Round(r * 0.85));

        // Couleur d'accent des contrôles Fluent (curseurs, interrupteurs, sélection…)
        foreach (var style in app.Styles)
        {
            if (style is FluentTheme fluent)
            {
                foreach (var variant in new[] { ThemeVariant.Light, ThemeVariant.Dark })
                {
                    if (!fluent.Palettes.TryGetValue(variant, out var palette))
                        fluent.Palettes[variant] = palette = new ColorPaletteResources();
                    var dark = variant == ThemeVariant.Dark;
                    var pp = dark == IsDark ? p : theme.Build(dark);
                    palette.Accent = pp["Accent"];
                    palette.RegionColor = pp["AppBg"];
                    palette.AltHigh = pp["AppBg"];
                    palette.ChromeMediumLow = pp["Surface"];
                    palette.ChromeLow = pp["SurfaceHover"];
                }
            }
        }
        app.Resources["SystemAccentColor"] = p["Accent"];

        ApplyExtras(app, theme, p);
        Changed?.Invoke();
    }

    // ───────────── Au-delà des couleurs : polices, effets, feuille de style, fond, menu, accueil ─────────────

    private static FontFamily? _defaultDisplay, _defaultText;
    private static Styles? _themeStyles;
    private static Styles? _stateStyles;
    private static string? _cssKey;
    private static StyleOutput? _cssOutput;

    /// <summary>Remarques sur la feuille de style du thème appliqué (atelier de thème).</summary>
    public static IReadOnlyList<StyleIssue> StyleIssues { get; private set; } = Array.Empty<StyleIssue>();
    /// <summary>Fond derrière les pages (dégradé ou image) ; null = couleur de fond du thème.</summary>
    public static IBrush? Backdrop { get; private set; }
    /// <summary>Voile sur l'image de fond (0 à 0,9), flou de l'image.</summary>
    public static double BackdropDim { get; private set; }
    public static double BackdropBlur { get; private set; }
    /// <summary>Taille générale de l'interface (1 = 100 %).</summary>
    public static double Zoom { get; private set; } = 1;
    /// <summary>Menu de navigation du thème (null = menu habituel).</summary>
    public static ThemeNav? Nav => (Current as DefinedTheme)?.Definition.Nav;
    /// <summary>Disposition de l'accueil du thème (null = rangées choisies par le profil).</summary>
    public static HomeLayout? Home => (Current as DefinedTheme)?.Definition.Home;

    private static void ApplyExtras(Application app, AppTheme theme, Dictionary<string, Color> palette)
    {
        var def = (theme as DefinedTheme)?.Definition;

        // Polices : celles du thème, avec repli sur les polices habituelles si elles manquent sur l'appareil.
        if (_defaultDisplay is null && app.TryGetResource("DisplayFont", null, out var d) && d is FontFamily df) _defaultDisplay = df;
        if (_defaultText is null && app.TryGetResource("TextFont", null, out var t) && t is FontFamily tf) _defaultText = tf;
        app.Resources["DisplayFont"] = FontWithFallback(def?.Typography?.Display, _defaultDisplay);
        app.Resources["TextFont"] = FontWithFallback(def?.Typography?.Text, _defaultText);

        // Feuille de style : effets choisis dans l'atelier, puis la feuille du thème (qui l'emporte).
        var issues = new List<StyleIssue>();
        var effectsCss = def?.Effects is { } fx ? EffectsCss(fx) : "";
        var css = (effectsCss.Length > 0 ? effectsCss + "\n" : "") + (def?.Css ?? "");
        // Feuille inchangée (même texte, même version, mêmes couleurs si elle en utilise) : les styles en place restent.
        // Les remplacer fait recalculer les styles de toute l'interface, pages gardées en mémoire comprises.
        var cssKey = $"{IsDark}|{Core.Platform.IsMobile}|{css}"
                     + (css.Length == 0 ? "" : "|" + string.Join(",", palette.OrderBy(k => k.Key, StringComparer.Ordinal).Select(k => k.Key + "=" + k.Value)));
        StyleOutput output;
        if (cssKey == _cssKey && _cssOutput is not null && _themeStyles is not null) output = _cssOutput;
        else
        {
            var rules = StyleSheet.Parse(css, issues);
            output = StyleSheet.Compile(rules, palette, IsDark, Core.Platform.IsMobile, issues);
            if (_themeStyles is not null) app.Styles.Remove(_themeStyles);
            _themeStyles = output.Styles;
            app.Styles.Add(_themeStyles);
            // États à garder reconnaissables (déjà vu…) : toujours après la feuille du thème.
            _stateStyles ??= new StateStyles();
            app.Styles.Remove(_stateStyles);
            app.Styles.Add(_stateStyles);
            _cssKey = cssKey;
            _cssOutput = output;
        }
        // Les numéros de ligne des remarques suivent la feuille du thème, sans les lignes des effets.
        var offset = effectsCss.Length > 0 ? effectsCss.Split('\n').Length : 0;
        StyleIssues = output.Issues.Select(i => i with { Line = Math.Max(1, i.Line - offset) }).ToList();
        if (output.AppFont is { } appFont) app.Resources["TextFont"] = appFont;

        // Fond : dégradé ou image du thème, sinon « app { background } » de la feuille de style.
        Backdrop = null;
        BackdropDim = 0;
        BackdropBlur = 0;
        if (def?.Background is { } bg)
        {
            if (bg.Kind == "gradient" && bg.Colors.Count >= 2)
            {
                try
                {
                    Backdrop = StyleSheet.BrushFrom($"linear-gradient({bg.Angle.ToString(System.Globalization.CultureInfo.InvariantCulture)}deg, {string.Join(", ", bg.Colors)})", palette);
                }
                catch (FormatException) { /* couleurs illisibles : fond uni */ }
            }
            else if (bg.Kind == "image" && LoadImage(bg.Image, bg.Blur) is { } image)
            {
                Backdrop = new ImageBrush(image) { Stretch = Stretch.UniformToFill };
                BackdropDim = Math.Clamp(bg.Dim / 100, 0, 0.9);
                BackdropBlur = bg.Blur;
            }
        }
        Backdrop ??= output.AppBackground;
        Zoom = Math.Clamp((output.Zoom ?? def?.Typography?.Zoom ?? 100) / 100, 0.8, 1.3);
    }

    private static FontFamily FontWithFallback(string? name, FontFamily? fallback) =>
        string.IsNullOrWhiteSpace(name) ? fallback ?? FontFamily.Default : new FontFamily(name + (fallback is null ? "" : ", " + fallback.Name));

    private static string? _imageKey;
    private static double _imageBlur;
    private static Avalonia.Media.Imaging.Bitmap? _image;

    /// <summary>Image de fond intégrée (« data:image/…;base64,… »), décodée une fois. Le flou est calculé une fois
    /// pour toutes (un effet de flou sur toute la fenêtre serait recalculé à chaque image affichée).</summary>
    private static Avalonia.Media.Imaging.Bitmap? LoadImage(string? data, double blur)
    {
        if (data is null) return null;
        blur = Math.Clamp(blur, 0, 40);
        if (_imageKey == data && Math.Abs(_imageBlur - blur) < 0.01) return _image;
        try
        {
            var comma = data.IndexOf(',');
            var bytes = Convert.FromBase64String(data[(comma + 1)..]);
            if (!BackgroundImage.HasReasonableSize(bytes))
            {
                Core.Log.Warn("Image de fond du thème ignorée : dimensions démesurées ou format inconnu");
                return null;
            }
            if (blur > 0) bytes = BackgroundImage.Blur(bytes, blur);
            using var ms = new MemoryStream(bytes);
            _image = new Avalonia.Media.Imaging.Bitmap(ms);
            _imageKey = data;
            _imageBlur = blur;
            return _image;
        }
        catch (Exception ex)
        {
            Core.Log.Warn("Image de fond du thème illisible : " + ex.Message);
            return null;
        }
    }

    /// <summary>Effets choisis dans l'atelier, écrits dans la syntaxe de la feuille de style (seulement ce qui change).</summary>
    public static string EffectsCss(ThemeEffects fx)
    {
        var lines = new List<string>();
        if (fx.Motion != "default")
        {
            var duration = fx.Motion switch { "off" => "0ms", "fast" => "120ms", "slow" => "360ms", _ => "200ms" };
            lines.Add($"card, tile, card-overlay {{ transition: {duration}; }}");
        }
        if (fx.Shadows is { } shadows)
            lines.Add(shadows ? "card { shadow: 0 8 20 0 alpha(black, 30%); }" : "card, tile { shadow: none; }");
        var hover = fx.Hover switch
        {
            "none" => "card:hover, tile:hover { scale: 1; border-color: transparent; }",
            "lift" => "card:hover, tile:hover { transform: translateY(-6px); border-color: transparent; shadow: 0 18 34 0 alpha(black, 45%); }",
            "glow" => "card:hover, tile:hover { scale: 1.03; border-color: accent; shadow: 0 0 24 3 alpha(accent, 65%); }",
            "outline" => "card:hover, tile:hover { scale: 1; border-color: text; }",
            "zoom" => "card:hover, tile:hover { scale: 1.06; border-color: transparent; }",
            _ => null,
        };
        if (hover is not null) lines.Add(hover);
        return string.Join("\n", lines);
    }

    // ───────────── Palettes ─────────────

    /// <summary>Palette d'un thème défini par ses quatre couleurs de base : les autres teintes en sont déduites par
    /// mélange (survol, bordures, textes secondaires…), puis les couleurs fixées par le thème les remplacent.</summary>
    public static Dictionary<string, Color> BuildFromPalette(ThemePalette pal, bool dark)
    {
        Color C(string? v, string fallback) => ThemeDefinition.TryColor(v, out var c) ? c : Color.Parse(fallback);
        var bg = C(pal.Background, dark ? "#101014" : "#F4F4F6");
        var surface = C(pal.Surface, dark ? "#1C1C22" : "#FFFFFF");
        var text = C(pal.Text, dark ? "#F4F4F6" : "#16161A");
        var accent = C(pal.Accent, "#7C5CFF");
        var (h, s, l) = ToHsl(accent);
        var d = new Dictionary<string, Color>
        {
            ["AppBg"] = bg,
            ["AppBgAlt"] = Mix(bg, surface, 0.35),
            ["Surface"] = surface,
            ["SurfaceHover"] = Mix(surface, text, 0.06),
            ["SurfaceActive"] = Mix(surface, text, 0.12),
            ["SurfaceRaised"] = dark ? Mix(surface, text, 0.035) : surface,
            ["BorderSubtle"] = Mix(surface, text, dark ? 0.08 : 0.10),
            ["BorderStrong"] = Mix(surface, text, dark ? 0.20 : 0.24),
            ["TextPrimary"] = text,
            ["TextSecondary"] = Mix(text, bg, 0.24),
            ["TextMuted"] = Mix(text, bg, 0.45),
            ["Accent"] = accent,
            ["AccentHover"] = Hsl(h, s, dark ? Math.Min(0.92, l + 0.07) : Math.Max(0.12, l - 0.07)),
            ["AccentPressed"] = Hsl(h, s, dark ? Math.Max(0.15, l - 0.06) : Math.Max(0.08, l - 0.13)),
            ["AccentSoft"] = WithAlpha(accent, dark ? (byte)0x38 : (byte)0x2A),
            ["AccentSofter"] = WithAlpha(accent, dark ? (byte)0x1C : (byte)0x14),
            ["Placeholder"] = Mix(surface, text, 0.05),
            ["PlaceholderText"] = Mix(surface, text, 0.38),
            ["GlassBg"] = WithAlpha(bg, dark ? (byte)0xE6 : (byte)0xEB),
            ["Shadow"] = dark ? Color.FromArgb(0x66, 0, 0, 0) : Color.FromArgb(0x30, 0x20, 0x20, 0x40),
        };
        d["OnAccent"] = Luminance(accent) > 0.55 ? Color.Parse("#111111") : Colors.White;
        Common(d, dark);
        if (pal.Colors is { } fixedColors)
            foreach (var (key, value) in fixedColors)
                if (ThemeDefinition.ColorKeys.Contains(key) && ThemeDefinition.TryColor(value, out var c)) d[key] = c;
        d["AppBgClear"] = WithAlpha(d["AppBg"], 0);
        return d;
    }

    public static Dictionary<string, Color> BuildFromAccent(ColorTheme t, bool dark)
    {
        var (h, s, l) = ToHsl(t.Accent);
        double ts = Math.Min(s, 1.0) * t.Saturation; // saturation de la teinte des fonds
        var d = new Dictionary<string, Color>();
        if (dark)
        {
            d["AppBg"] = Hsl(h, 0.22 * ts, 0.065);
            d["AppBgAlt"] = Hsl(h, 0.22 * ts, 0.085);
            d["Surface"] = Hsl(h, 0.18 * ts, 0.115);
            d["SurfaceHover"] = Hsl(h, 0.18 * ts, 0.15);
            d["SurfaceActive"] = Hsl(h, 0.20 * ts, 0.19);
            d["SurfaceRaised"] = Hsl(h, 0.18 * ts, 0.135);
            d["BorderSubtle"] = Hsl(h, 0.16 * ts, 0.17);
            d["BorderStrong"] = Hsl(h, 0.14 * ts, 0.27);
            d["TextPrimary"] = Hsl(h, 0.15 * ts, 0.96);
            d["TextSecondary"] = Hsl(h, 0.10 * ts, 0.74);
            d["TextMuted"] = Hsl(h, 0.08 * ts, 0.53);
            var accent = t.Accent;
            d["Accent"] = accent;
            d["AccentHover"] = Hsl(h, s, Math.Min(0.85, l + 0.07));
            d["AccentPressed"] = Hsl(h, s, Math.Max(0.2, l - 0.06));
            d["AccentSoft"] = WithAlpha(accent, 0x38);
            d["AccentSofter"] = WithAlpha(accent, 0x1C);
            d["Placeholder"] = Hsl(h, 0.20 * ts, 0.16);
            d["PlaceholderText"] = Hsl(h, 0.20 * ts, 0.42);
            d["GlassBg"] = WithAlpha(Hsl(h, 0.20 * ts, 0.08), 0xE6);
            d["Shadow"] = Color.FromArgb(0x66, 0, 0, 0);
        }
        else
        {
            d["AppBg"] = Hsl(h, 0.32 * ts, 0.965);
            d["AppBgAlt"] = Hsl(h, 0.30 * ts, 0.94);
            d["Surface"] = Colors.White;
            d["SurfaceHover"] = Hsl(h, 0.35 * ts, 0.945);
            d["SurfaceActive"] = Hsl(h, 0.40 * ts, 0.91);
            d["SurfaceRaised"] = Colors.White;
            d["BorderSubtle"] = Hsl(h, 0.20 * ts, 0.89);
            d["BorderStrong"] = Hsl(h, 0.15 * ts, 0.78);
            d["TextPrimary"] = Hsl(h, 0.30 * ts, 0.11);
            d["TextSecondary"] = Hsl(h, 0.12 * ts, 0.36);
            d["TextMuted"] = Hsl(h, 0.08 * ts, 0.52);
            var accent = Hsl(h, s, Math.Clamp(l - 0.06, 0.32, 0.55));
            d["Accent"] = accent;
            d["AccentHover"] = Hsl(h, s, Math.Clamp(l - 0.12, 0.26, 0.5));
            d["AccentPressed"] = Hsl(h, s, Math.Clamp(l - 0.18, 0.2, 0.45));
            d["AccentSoft"] = WithAlpha(accent, 0x2A);
            d["AccentSofter"] = WithAlpha(accent, 0x14);
            d["Placeholder"] = Hsl(h, 0.30 * ts, 0.90);
            d["PlaceholderText"] = Hsl(h, 0.25 * ts, 0.58);
            d["GlassBg"] = WithAlpha(Colors.White, 0xEB);
            d["Shadow"] = Color.FromArgb(0x30, 0x20, 0x20, 0x40);
        }
        d["OnAccent"] = Luminance(d["Accent"]) > 0.55 ? Color.Parse("#111111") : Colors.White;
        Common(d, dark);
        d["AppBgClear"] = WithAlpha(d["AppBg"], 0);
        return d;
    }

    private static void Common(Dictionary<string, Color> d, bool dark)
    {
        d["Danger"] = Color.Parse(dark ? "#FF5A5F" : "#D93036");
        d["Success"] = Color.Parse(dark ? "#3DD68C" : "#18A058");
        d["Warning"] = Color.Parse(dark ? "#FFB224" : "#C27C0E");
        d["Live"] = Color.Parse("#FF3B4E");
        d["Scrim"] = Color.FromArgb(0x99, 0, 0, 0);
        d["ScrimStrong"] = Color.FromArgb(0xD9, 0x05, 0x05, 0x08);
    }

    // ───────────── Couleurs ─────────────

    public static Color WithAlpha(Color c, byte a) => Color.FromArgb(a, c.R, c.G, c.B);

    /// <summary>Mélange : t = 0 → a, t = 1 → b.</summary>
    public static Color Mix(Color a, Color b, double t) => Color.FromRgb(
        (byte)Math.Round(a.R + (b.R - a.R) * t), (byte)Math.Round(a.G + (b.G - a.G) * t), (byte)Math.Round(a.B + (b.B - a.B) * t));

    private static double Luminance(Color c) => (0.2126 * c.R + 0.7152 * c.G + 0.0722 * c.B) / 255.0;

    /// <summary>Rapport de contraste WCAG (1 à 21) : 4,5 ou plus pour un texte bien lisible.</summary>
    public static double Contrast(Color a, Color b)
    {
        static double Lin(byte v) { var c = v / 255.0; return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4); }
        static double L(Color c) => 0.2126 * Lin(c.R) + 0.7152 * Lin(c.G) + 0.0722 * Lin(c.B);
        double la = L(a), lb = L(b);
        return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);
    }

    public static (double H, double S, double L) ToHsl(Color c)
    {
        double r = c.R / 255.0, g = c.G / 255.0, b = c.B / 255.0;
        double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
        double h = 0, s, l = (max + min) / 2;
        if (Math.Abs(max - min) < 1e-9) s = 0;
        else
        {
            var dd = max - min;
            s = l > 0.5 ? dd / (2 - max - min) : dd / (max + min);
            if (max == r) h = (g - b) / dd + (g < b ? 6 : 0);
            else if (max == g) h = (b - r) / dd + 2;
            else h = (r - g) / dd + 4;
            h *= 60;
        }
        return (h, s, l);
    }

    public static Color Hsl(double h, double s, double l)
    {
        s = Math.Clamp(s, 0, 1);
        l = Math.Clamp(l, 0, 1);
        h = ((h % 360) + 360) % 360;
        double c = (1 - Math.Abs(2 * l - 1)) * s;
        double x = c * (1 - Math.Abs(h / 60 % 2 - 1));
        double m = l - c / 2;
        (double r, double g, double b) = h switch
        {
            < 60 => (c, x, 0.0),
            < 120 => (x, c, 0.0),
            < 180 => (0.0, c, x),
            < 240 => (0.0, x, c),
            < 300 => (x, 0.0, c),
            _ => (c, 0.0, x)
        };
        return Color.FromRgb((byte)Math.Round((r + m) * 255), (byte)Math.Round((g + m) * 255), (byte)Math.Round((b + m) * 255));
    }

    public static string Hex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";
}
