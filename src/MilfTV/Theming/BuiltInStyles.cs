namespace MilfTV.Theming;

/// <summary>Styles intégrés : vitrines de ce qu'un thème peut changer (menu, fond, polices, effets, accueil, feuille de
/// style). Certains reprennent l'allure générale des grandes plateformes de vidéo — ambiance, disposition, arrondis —
/// sous des noms génériques et avec leurs propres couleurs : aucun nom, logo, police ni couleur de marque n'est repris.</summary>
public static class BuiltInStyles
{
    private static ThemeDefinition Def(string id, double radius, (string Bg, string Surface, string Text, string Accent)? dark,
        (string Bg, string Surface, string Text, string Accent)? light) => new()
    {
        Id = "style:" + id,
        Name = id,
        Author = "MilfTV",
        Radius = radius,
        Dark = dark is { } d ? new ThemePalette { Background = d.Bg, Surface = d.Surface, Text = d.Text, Accent = d.Accent } : null,
        Light = light is { } l ? new ThemePalette { Background = l.Bg, Surface = l.Surface, Text = l.Text, Accent = l.Accent } : null,
    };

    /// <summary>Disposition de l'accueil écrite ligne par ligne : blocs séparés par « + », chacun « type[/colonnes] »
    /// suivi d'options (wide, mini, poster, grid, s, l, max=N, notitle).</summary>
    private static HomeLayout Layout(params string[] rows)
    {
        var layout = new HomeLayout();
        for (var line = 0; line < rows.Length; line++)
            foreach (var part in rows[line].Split('+', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                var words = part.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var head = words[0].Split('/');
                var block = new HomeBlock { Type = head[0], Line = line, Span = head.Length > 1 ? int.Parse(head[1]) : 12 };
                foreach (var w in words.Skip(1))
                {
                    if (w is "wide" or "mini" or "poster") block.Card = w;
                    else if (w is "s" or "l") block.Size = w;
                    else if (w == "grid") block.Arrange = "grid";
                    else if (w == "notitle") block.ShowTitle = false;
                    else if (w.StartsWith("max=")) block.Max = int.Parse(w[4..]);
                }
                layout.Blocks.Add(block);
            }
        return layout;
    }

    private static ThemeNav Nav(string position, params string[] order) => new()
    {
        Position = position,
        Items = order.Select(k => k.StartsWith('-') ? new ThemeNavItem { Key = k[1..], Hidden = true } : new ThemeNavItem { Key = k }).ToList(),
    };

    public static IReadOnlyList<ThemeDefinition> All { get; } = Build();

    private static IReadOnlyList<ThemeDefinition> Build()
    {
        // Salle de cinéma : noir profond, rouge vif, menu en haut, très grand bandeau, affiches nettes qui grossissent.
        var cinema = Def("cinema", 4, ("#0D0D0E", "#1A1A1C", "#F5F5F2", "#DE2A2F"), ("#F4F3F1", "#FFFFFF", "#151515", "#C9232A"));
        cinema.Typography = new ThemeTypography { Display = "Bahnschrift, Segoe UI, sans-serif-condensed" };
        cinema.Effects = new ThemeEffects { Hover = "zoom", Motion = "fast", Shadows = true };
        cinema.Nav = Nav("top", "home", "series", "movies", "live", "favorites", "guide", "recordings");
        cinema.Home = Layout("hero l", "continue wide", "series", "recommended", "because1", "recentmovies", "recentseries", "mylist", "because2");
        cinema.Css = """
            /* Bandeau plein cadre, titre massif, affiches aux angles presque droits */
            topbar { background: linear-gradient(180deg, alpha(black, 70%), transparent); }
            hero { radius: 2; }
            hero-title { font-size: 54; font-weight: black; letter-spacing: -1; }
            card { radius: 3; border-width: 0; }
            badge { radius: 2; }
            primary-button, button { radius: 4; }
            @compact {
              hero-title { font-size: 32; }
            }
            """;

        // Verre dépoli : graphite, accent blanc, menu en haut translucide, grands arrondis, vignettes larges qui se soulèvent.
        var verre = Def("verre", 18, ("#111113", "#1E1E22", "#F5F5F7", "#ECECF1"), ("#F1F1F4", "#FFFFFF", "#1C1C1F", "#2A2A30"));
        verre.Typography = new ThemeTypography { Display = "Segoe UI Variable Display, Segoe UI" };
        verre.Background = new ThemeBackground { Kind = "gradient", Colors = new() { "#2A2C36", "background", "background" }, Angle = 180 };
        verre.Effects = new ThemeEffects { Hover = "lift", Motion = "normal", Shadows = true };
        verre.Nav = Nav("top", "home", "movies", "series", "live", "favorites", "guide", "recordings");
        verre.Home = Layout("hero l", "continue wide", "mylist wide", "recommended wide", "recentmovies", "recentseries", "shortcuts");
        verre.Css = """
            /* Verre dépoli : barres et cadres translucides, tout est arrondi */
            sidebar, topbar { background: alpha(surface, 45%); border-color: transparent; }
            panel { background: alpha(surface, 70%); radius: 22; }
            hero { radius: 28; }
            card { radius: 16; }
            button, primary-button, chip, input, search { radius: 999; }
            """;

        // Constellation : nuit bleue en dégradé, menu en icônes, raccourcis en grandes tuiles lumineuses sous le bandeau.
        var constellation = Def("constellation", 10, ("#0B1230", "#16214C", "#F1F4FF", "#3F8CFF"), ("#EDF1FB", "#FFFFFF", "#0E1838", "#2563EB"));
        constellation.Background = new ThemeBackground { Kind = "gradient", Colors = new() { "#1C2C6E", "#0B1230", "#070B1E" }, Angle = 180 };
        constellation.Effects = new ThemeEffects { Hover = "glow", Motion = "normal", Shadows = true };
        constellation.Nav = Nav("rail");
        constellation.Home = Layout("hero l", "shortcuts", "continue wide", "recommended", "recentmovies", "recentseries", "mylist", "because1");
        constellation.Css = """
            /* Tuiles et affiches qui s'illuminent */
            tile { radius: 12; border-width: 2; }
            tile:hover { border-color: white; shadow: 0 0 26 2 alpha(accent, 55%); }
            hero { radius: 14; }
            sidebar { background: alpha(black, 25%); border-color: transparent; }
            """;

        // Horizon : ardoise et bleu ciel, menu à gauche, reprises et séries côte à côte.
        var horizon = Def("horizon", 8, ("#0D1720", "#1A2631", "#F1F4F6", "#38BDF8"), ("#F2F6F8", "#FFFFFF", "#0D1720", "#0284C7"));
        horizon.Effects = new ThemeEffects { Hover = "outline", Motion = "fast" };
        horizon.Home = Layout("greeting", "hero", "continue/7 wide + series/5 s", "recommended", "because1", "recentmovies", "recentseries", "favchannels", "shortcuts");
        horizon.Css = """
            hero-title { font-weight: bold; }
            card:hover { border-color: accent; }
            nav-item:active { background: alpha(accent, 16%); }
            """;

        // Néon : noir bleuté, vert néon, lueurs vertes et titres de rangées colorés.
        var neon = Def("neon", 10, ("#0A0B0E", "#181A1F", "#FAFAFA", "#4ADE80"), ("#F3F6F4", "#FFFFFF", "#111312", "#16A34A"));
        neon.Effects = new ThemeEffects { Hover = "glow", Motion = "fast", Shadows = false };
        neon.Nav = Nav("left", "home", "live", "series", "movies", "favorites", "guide", "recordings");
        neon.Home = Layout("greeting", "hero", "continue wide", "favchannels + recentchannels/6", "recommended", "recentseries", "recentmovies");
        neon.Css = """
            heading { color: accent; }
            nav-item:active { background: alpha(accent, 16%); color: accent; }
            primary-button { shadow: 0 0 18 2 alpha(accent, 55%); }
            """;

        // Électrique : bleu nuit intense en dégradé, bleu électrique, menu en haut, bandeau très haut.
        var electrique = Def("electrique", 12, ("#06071A", "#121539", "#F2F3FF", "#4562FF"), ("#EEF0FF", "#FFFFFF", "#0A0C2E", "#2F4BE0"));
        electrique.Background = new ThemeBackground { Kind = "gradient", Colors = new() { "#232A8C", "#0B0D2E", "#06071A" }, Angle = 165 };
        electrique.Effects = new ThemeEffects { Hover = "zoom", Motion = "normal", Shadows = true };
        electrique.Nav = Nav("top", "home", "series", "movies", "live", "guide", "favorites", "recordings");
        electrique.Home = Layout("hero l", "continue wide", "recentseries", "recommended", "recentmovies", "mylist wide");
        electrique.Css = """
            hero { height: 520; }
            hero-title { font-size: 50; font-weight: black; }
            topbar { background: alpha(black, 30%); }
            @compact {
              hero { height: 400; }
            }
            """;

        // Agrume : anthracite et orange, affiches en grille, angles vifs.
        var agrume = Def("agrume", 6, ("#121315", "#1F2023", "#F7F7F7", "#FF8A3D"), ("#FAF7F3", "#FFFFFF", "#1A1A1A", "#C2570C"));
        agrume.Effects = new ThemeEffects { Hover = "lift", Motion = "fast", Shadows = true };
        agrume.Nav = Nav("top", "home", "series", "movies", "favorites", "live", "guide", "recordings");
        agrume.Home = Layout("hero s", "continue wide s", "recentseries grid max=12", "recommended", "mylist");
        agrume.Css = """
            badge { radius: 2; }
            card { radius: 4; }
            primary-button, button, chip { radius: 4; }
            """;

        // Studio : gris neutre et doré, accueil en deux colonnes (raccourcis et salutation, reprises et chaînes).
        var studio = Def("studio", 8, ("#1B1B1D", "#262629", "#F2F2F2", "#F4B740"), ("#F5F4F0", "#FFFFFF", "#1D1D1D", "#A16207"));
        studio.Effects = new ThemeEffects { Hover = "outline", Motion = "normal" };
        studio.Nav = Nav("left");
        studio.Home = Layout("greeting/7 + shortcuts/5", "hero s", "continue/7 wide + favchannels/5", "recentmovies/6 + recentseries/6", "recommended", "series");

        // ── Démonstrations : ce qu'on peut faire de plus inattendu ──

        // Mosaïque : dégradé vif, menu en icônes, accueil en mosaïque de grilles de petites affiches.
        var mosaique = Def("mosaique", 20, ("#120B24", "#231740", "#F7F2FF", "#FF4FA3"), ("#FBF5FF", "#FFFFFF", "#22113A", "#D61F7C"));
        mosaique.Background = new ThemeBackground { Kind = "gradient", Colors = new() { "#3B1361", "#120B24", "#0B2A3A" }, Angle = 135 };
        mosaique.Effects = new ThemeEffects { Hover = "glow", Motion = "slow", Shadows = true };
        mosaique.Nav = Nav("rail");
        mosaique.Home = Layout("greeting/6 + shortcuts/6", "hero/6 + continue/6 wide", "recentmovies/6 mini grid max=12 + recentseries/6 mini grid max=12",
            "recommended mini", "mylist/6 + because1/6");
        mosaique.Css = """
            block { radius: 20; }
            hero { radius: 26; }
            card { radius: 14; }
            sidebar { background: alpha(black, 30%); border-color: transparent; }
            """;

        // Rétro : terminal ambre, police à chasse fixe, angles droits, contours au survol, aucune ombre.
        var retro = Def("retro", 0, ("#0A0A08", "#15140F", "#FFC65C", "#FFB000"), null);
        retro.Typography = new ThemeTypography { Display = "Cascadia Mono, Consolas, monospace", Text = "Cascadia Mono, Consolas, monospace", Zoom = 95 };
        retro.Effects = new ThemeEffects { Hover = "outline", Motion = "off", Shadows = false };
        retro.Nav = Nav("left", "home", "live", "guide", "movies", "series", "favorites", "recordings");
        retro.Home = Layout("greeting", "shortcuts", "continue wide", "favchannels", "recentmovies mini", "recentseries mini");
        retro.Css = """
            /* Écran de terminal : lignes fines, rien d'arrondi */
            card, hero, tile, panel, badge { radius: 0; }
            card { border-width: 1; border-color: alpha(accent, 40%); }
            button, primary-button, chip, input, search { radius: 0; }
            title, heading, hero-title { letter-spacing: 1; }
            sidebar { border-color: alpha(accent, 40%); }
            """;

        // Papier : clair et sobre, titres à empattements, ombres absentes, menu en haut.
        var papier = Def("papier", 4, null, ("#F5F1E8", "#FFFDF8", "#24201A", "#B4432C"));
        papier.Typography = new ThemeTypography { Display = "Georgia, serif" };
        papier.Effects = new ThemeEffects { Hover = "outline", Motion = "normal", Shadows = false };
        papier.Nav = Nav("top");
        papier.Home = Layout("greeting", "hero s", "continue wide s", "recommended s", "recentmovies s", "recentseries s", "shortcuts");
        papier.Css = """
            hero-title { font-weight: normal; font-size: 44; }
            title, heading { font-weight: normal; }
            card { radius: 2; }
            topbar { border-width: 0 0 1 0; border-color: border; }
            """;

        return new[] { cinema, verre, constellation, horizon, neon, electrique, agrume, studio, mosaique, retro, papier };
    }
}
