namespace MilfTV.Theming;

// Parties d'un thème (format .milftv-theme, version 2) au-delà des couleurs : texte, fond, effets, menu, accueil.
// Les valeurs sont des textes simples, validés à l'import (ThemeDefinition.Parse) et appliqués par ThemeService.

/// <summary>Polices et taille générale de l'interface.</summary>
public sealed class ThemeTypography
{
    /// <summary>Police des titres (nom d'une police installée ; null = police par défaut).</summary>
    public string? Display { get; set; }
    /// <summary>Police du texte courant.</summary>
    public string? Text { get; set; }
    /// <summary>Taille générale de l'interface, en pourcentage (80 à 130).</summary>
    public double Zoom { get; set; } = 100;

    public ThemeTypography Copy() => new() { Display = Display, Text = Text, Zoom = Zoom };
}

/// <summary>Fond de l'application, derrière les pages.</summary>
public sealed class ThemeBackground
{
    /// <summary>« color » (couleur de fond du thème), « gradient » ou « image ».</summary>
    public string Kind { get; set; } = "color";
    /// <summary>Couleurs du dégradé (2 ou 3), au format de la feuille de style (#RRGGBB, accent, background…).</summary>
    public List<string> Colors { get; set; } = new();
    /// <summary>Angle du dégradé, en degrés (0 = vers le haut, 90 = vers la droite).</summary>
    public double Angle { get; set; } = 160;
    /// <summary>Image intégrée au thème (« data:image/jpeg;base64,… »).</summary>
    public string? Image { get; set; }
    /// <summary>Assombrissement de l'image (0 à 90 %), pour garder le texte lisible.</summary>
    public double Dim { get; set; } = 55;
    /// <summary>Flou de l'image (0 à 40).</summary>
    public double Blur { get; set; }

    public ThemeBackground Copy() => new() { Kind = Kind, Colors = Colors.ToList(), Angle = Angle, Image = Image, Dim = Dim, Blur = Blur };
}

/// <summary>Effets : survol des cartes, ombres, vitesse des animations.</summary>
public sealed class ThemeEffects
{
    /// <summary>Survol des affiches et cartes : default (comme d'habitude), none, zoom, lift (soulèvement), glow (lueur),
    /// outline (contour).</summary>
    public string Hover { get; set; } = "default";
    /// <summary>Ombres sous les cartes (null = comme d'habitude).</summary>
    public bool? Shadows { get; set; }
    /// <summary>Animations : default, off, fast, normal, slow.</summary>
    public string Motion { get; set; } = "default";

    /// <summary>Rien de changé par rapport à l'habitude.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsDefault => Hover == "default" && Shadows is null && Motion == "default";

    public ThemeEffects Copy() => new() { Hover = Hover, Shadows = Shadows, Motion = Motion };

    public static readonly string[] HoverKinds = { "default", "none", "zoom", "lift", "glow", "outline" };
    public static readonly string[] MotionKinds = { "default", "off", "fast", "normal", "slow" };
}

/// <summary>Menu de navigation : position et entrées (ordre, masquage, nom).</summary>
public sealed class ThemeNav
{
    /// <summary>left (menu latéral), rail (icônes seules) ou top (barre en haut). Sur téléphone : barre du bas.</summary>
    public string Position { get; set; } = "left";
    /// <summary>Entrées dans l'ordre voulu ; celles qui manquent gardent leur place par défaut, à la fin.</summary>
    public List<ThemeNavItem> Items { get; set; } = new();

    public ThemeNav Copy() => new() { Position = Position, Items = Items.Select(i => new ThemeNavItem { Key = i.Key, Label = i.Label, Hidden = i.Hidden }).ToList() };

    public static readonly string[] Positions = { "left", "rail", "top" };
    public static readonly string[] Keys = { "home", "live", "guide", "movies", "series", "favorites", "recordings" };
}

public sealed class ThemeNavItem
{
    public string Key { get; set; } = "";
    /// <summary>Nom affiché à la place du nom habituel (null = nom habituel, traduit).</summary>
    public string? Label { get; set; }
    public bool Hidden { get; set; }
}

/// <summary>Disposition de l'accueil : des blocs posés sur une grille de 12 colonnes, ligne par ligne.</summary>
public sealed class HomeLayout
{
    public List<HomeBlock> Blocks { get; set; } = new();

    public HomeLayout Copy() => new() { Blocks = Blocks.Select(b => b.Copy()).ToList() };

    /// <summary>Lignes dans l'ordre, blocs de chaque ligne de gauche à droite.</summary>
    public List<List<HomeBlock>> Lines() => Blocks.GroupBy(b => b.Line).OrderBy(g => g.Key).Select(g => g.ToList()).ToList();

    /// <summary>Renumérote les lignes (0, 1, 2…) et ramène chaque ligne à 12 colonnes au plus.</summary>
    public void Normalize()
    {
        var lines = Lines();
        Blocks.Clear();
        var n = 0;
        foreach (var line in lines)
        {
            foreach (var b in line) b.Span = Math.Clamp(b.Span, HomeBlock.MinSpan, 12);
            while (line.Sum(b => b.Span) > 12)
            {
                var widest = line.OrderByDescending(b => b.Span).First();
                if (widest.Span <= HomeBlock.MinSpan) break;
                widest.Span--;
            }
            foreach (var b in line) { b.Line = n; Blocks.Add(b); }
            n++;
        }
    }

    /// <summary>Disposition équivalente à l'accueil habituel : salutation, rangées choisies par le profil, raccourcis.</summary>
    public static HomeLayout FromRows(IEnumerable<string> visibleRows)
    {
        var layout = new HomeLayout();
        var line = 0;
        layout.Blocks.Add(new HomeBlock { Type = "greeting", Line = line++ });
        foreach (var r in visibleRows)
        {
            if (r == "because")
            {
                layout.Blocks.Add(new HomeBlock { Type = "because1", Line = line++ });
                layout.Blocks.Add(new HomeBlock { Type = "because2", Line = line++ });
            }
            else if (HomeBlock.Types.Contains(r)) layout.Blocks.Add(new HomeBlock { Type = r, Line = line++ });
        }
        layout.Blocks.Add(new HomeBlock { Type = "shortcuts", Line = line });
        return layout;
    }
}

/// <summary>Bloc de l'accueil.</summary>
public sealed class HomeBlock
{
    public const int MinSpan = 3;

    /// <summary>Types de blocs disponibles.</summary>
    public static readonly string[] Types =
    {
        "greeting", "hero", "continue", "series", "mylist", "recommended", "because1", "because2",
        "favchannels", "recentchannels", "recentmovies", "recentseries", "shortcuts",
    };

    public string Type { get; set; } = "";
    /// <summary>Ligne (ordre vertical) ; les blocs d'une même ligne sont côte à côte, dans l'ordre de la liste.</summary>
    public int Line { get; set; }
    /// <summary>Largeur, en colonnes de la grille (3 à 12).</summary>
    public int Span { get; set; } = 12;
    /// <summary>Titre affiché à la place du titre habituel.</summary>
    public string? Title { get; set; }
    public bool ShowTitle { get; set; } = true;
    /// <summary>Vignettes : poster (affiches), wide (larges), mini (petites affiches sans texte).</summary>
    public string? Card { get; set; }
    /// <summary>Taille : s, m, l.</summary>
    public string Size { get; set; } = "m";
    /// <summary>rail (rangée qui défile) ou grid (grille sur plusieurs lignes).</summary>
    public string Arrange { get; set; } = "rail";
    /// <summary>Nombre maximal d'éléments (4 à 40).</summary>
    public int Max { get; set; } = 30;

    public HomeBlock Copy() => (HomeBlock)MemberwiseClone();

    public static readonly string[] CardKinds = { "poster", "wide", "mini" };
    public static readonly string[] Sizes = { "s", "m", "l" };
    public static readonly string[] Arranges = { "rail", "grid" };
}
