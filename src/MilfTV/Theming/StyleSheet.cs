using System.Globalization;
using System.Text;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.Styling;

namespace MilfTV.Theming;

/// <summary>Remarque sur une feuille de style (ligne, message), montrée dans l'atelier de thème.</summary>
public sealed record StyleIssue(int Line, string Message);

/// <summary>Règle lue dans une feuille de style : élément, état (survol…), portée (écran étroit…) et propriétés.</summary>
public sealed class StyleRule
{
    public required string Element { get; init; }
    public string? State { get; init; }
    public string? Scope { get; init; }
    public int Line { get; init; }
    public List<(string Name, string Value, int Line)> Props { get; } = new();
}

/// <summary>Résultat de la compilation : styles Avalonia et valeurs propres à l'application (fond, police, zoom).</summary>
public sealed class StyleOutput
{
    public Styles Styles { get; } = new();
    public IBrush? AppBackground { get; set; }
    public FontFamily? AppFont { get; set; }
    public double? Zoom { get; set; }
    public List<StyleIssue> Issues { get; } = new();
}

/// <summary>Feuille de style MilfTV : une syntaxe proche du CSS, limitée à des éléments connus de l'interface et à des
/// propriétés visuelles (couleurs, dégradés, arrondis, bordures, ombres, polices, tailles, transformations, effets).
/// Rien n'est exécuté : le texte est lu, vérifié puis traduit en styles Avalonia ; l'inconnu est ignoré et signalé.</summary>
public static class StyleSheet
{
    // ───────────── Éléments ─────────────

    private enum Kind { App, Box, Text, Control, Panel }

    /// <summary>Élément de l'interface : sélecteur de base, et partie du modèle qui dessine le fond (contrôles).</summary>
    private sealed record Element(Kind Kind, Func<Selector?, string?, Selector?> Self, Func<Selector?, string?, Selector?>? Surface = null);

    private static Selector Cls(Selector? s, Type t, string cls) => s.OfType(t).Class(cls);

    /// <summary>État d'un contrôle : survol (:pointerover), actif (classe ou pseudo-classe donnée), focus.</summary>
    private static Selector? State(Selector s, string? state, string active) => state switch
    {
        null => s,
        "hover" => s.Class(":pointerover"),
        "active" => s.Class(active),
        "focus" => s.Class(":focus-within"),
        _ => null,
    };

    /// <summary>Élément posé dans une carte cliquable : son survol est celui du bouton qui le contient.</summary>
    private static Selector? InCard(Selector? p, string? state, Type t, string cls) => state switch
    {
        null => Cls(p, t, cls),
        "hover" => Cls(p.OfType(typeof(Button)).Class("cardButton").Class(":pointerover").Descendant(), t, cls),
        "active" => Cls(p.OfType(typeof(Button)).Class("cardButton").Class(":pressed").Descendant(), t, cls),
        _ => null,
    };

    /// <summary>Élément sans état (conteneurs, textes).</summary>
    private static Func<Selector?, string?, Selector?> Plain(Type t, params string[] classes) => (p, st) =>
    {
        if (st is not null) return null;
        var list = classes.Select(c => Cls(p, t, c)).ToList();
        return list.Count == 1 ? list[0] : Selectors.Or(list);
    };

    /// <summary>Contrôle (bouton…) : sélecteur du contrôle, et de la partie de son modèle qui dessine le fond.</summary>
    private static Element ControlEl(Type t, string[] classes, string active, Type partType, string partName) => new(Kind.Control,
        (p, st) => Join(classes.Select(c => State(c.Length == 0 ? p.OfType(t) : Cls(p, t, c), st, active))),
        (p, st) => Join(classes.Select(c => State(c.Length == 0 ? p.OfType(t) : Cls(p, t, c), st, active) is { } s ? s.Template().OfType(partType).Name(partName) : null)));

    private static Selector? Join(IEnumerable<Selector?> selectors)
    {
        var list = selectors.Where(x => x is not null).Cast<Selector>().ToList();
        return list.Count == 0 ? null : list.Count == 1 ? list[0] : Selectors.Or(list);
    }

    private static readonly Dictionary<string, Element> Elements = new(StringComparer.OrdinalIgnoreCase)
    {
        ["app"] = new(Kind.App, (_, _) => null),
        // Conteneurs
        ["sidebar"] = new(Kind.Box, Plain(typeof(Border), "sidebar")),
        ["topbar"] = new(Kind.Box, Plain(typeof(Border), "topbar")),
        ["panel"] = new(Kind.Box, Plain(typeof(Border), "card", "section", "panel")),
        ["block"] = new(Kind.Box, Plain(typeof(Border), "homeBlock")),
        ["hero"] = new(Kind.Box, Plain(typeof(Border), "hero")),
        ["badge"] = new(Kind.Box, Plain(typeof(Border), "badge")),
        // Cartes (affiches, vignettes, raccourcis)
        ["card"] = new(Kind.Box, (p, st) => InCard(p, st, typeof(Border), "poster")),
        ["card-overlay"] = new(Kind.Box, (p, st) => InCard(p, st, typeof(Border), "hoverPlay")),
        ["tile"] = new(Kind.Box, (p, st) => InCard(p, st, typeof(Border), "tile")),
        // Textes
        ["title"] = new(Kind.Text, Plain(typeof(TextBlock), "h1")),
        ["heading"] = new(Kind.Text, Plain(typeof(TextBlock), "h2")),
        ["caption"] = new(Kind.Text, Plain(typeof(TextBlock), "caption", "muted")),
        ["hero-title"] = new(Kind.Text, Plain(typeof(TextBlock), "heroTitle")),
        ["card-title"] = new(Kind.Text, (p, st) => InCard(p, st, typeof(TextBlock), "cardTitle")),
        ["card-subtitle"] = new(Kind.Text, (p, st) => InCard(p, st, typeof(TextBlock), "cardSub")),
        // Contrôles
        ["nav-item"] = ControlEl(typeof(Button), new[] { "nav", "tab" }, "active", typeof(ContentPresenter), "PART_ContentPresenter"),
        ["button"] = ControlEl(typeof(Button), new[] { "soft", "flat" }, ":pressed", typeof(ContentPresenter), "PART_ContentPresenter"),
        ["primary-button"] = ControlEl(typeof(Button), new[] { "accent" }, ":pressed", typeof(ContentPresenter), "PART_ContentPresenter"),
        ["chip"] = ControlEl(typeof(RadioButton), new[] { "chip" }, ":checked", typeof(Border), "PART_Border"),
        ["input"] = ControlEl(typeof(TextBox), new[] { "" }, ":focus", typeof(Border), "PART_BorderElement"),
        ["search"] = ControlEl(typeof(TextBox), new[] { "search" }, ":focus", typeof(Border), "PART_BorderElement"),
        ["progress"] = new(Kind.Control, (p, st) => st is null ? p.OfType(typeof(ProgressBar)) : null),
    };

    /// <summary>Noms des éléments, pour l'aide de l'atelier.</summary>
    public static IEnumerable<string> ElementNames => Elements.Keys;

    private static readonly string[] States = { "hover", "active", "focus" };
    private static readonly string[] Scopes = { "compact", "dark", "light", "mobile", "desktop" };

    // Propriétés acceptées, par sorte d'élément.
    private static readonly string[] BoxProps =
        { "background", "border", "border-color", "border-width", "radius", "shadow", "padding", "opacity", "transform", "scale", "height", "min-height", "width", "visible", "blur", "transition" };
    private static readonly string[] TextProps =
        { "color", "font-family", "font-size", "font-weight", "font-style", "letter-spacing", "line-height", "opacity", "visible", "transform", "scale" };
    private static readonly string[] ControlProps =
        { "background", "color", "border", "border-color", "border-width", "radius", "shadow", "padding", "font-family", "font-size", "font-weight", "height", "min-height", "opacity", "transform", "scale", "visible" };
    private static readonly string[] AppProps = { "background", "font-family", "zoom" };

    public static IEnumerable<string> PropertyNames => BoxProps.Concat(TextProps).Concat(ControlProps).Concat(AppProps).Distinct();

    // ───────────── Lecture ─────────────

    /// <summary>Lit le texte d'une feuille de style. Les erreurs de syntaxe sont signalées, la lecture continue.</summary>
    public static List<StyleRule> Parse(string? css, List<StyleIssue> issues)
    {
        var rules = new List<StyleRule>();
        if (string.IsNullOrWhiteSpace(css)) return rules;
        var text = StripComments(css);
        var pos = 0;
        ParseBlock(text, ref pos, null, rules, issues, topLevel: true);
        return rules;
    }

    private static string StripComments(string s)
    {
        var sb = new StringBuilder(s.Length);
        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] == '/' && i + 1 < s.Length && s[i + 1] == '*')
            {
                var end = s.IndexOf("*/", i + 2, StringComparison.Ordinal);
                if (end < 0) end = s.Length - 2;
                for (var j = i; j < end + 2 && j < s.Length; j++) sb.Append(s[j] == '\n' ? '\n' : ' ');
                i = end + 1;
                continue;
            }
            sb.Append(s[i]);
        }
        return sb.ToString();
    }

    private static int LineAt(string s, int pos)
    {
        var n = 1;
        for (var i = 0; i < pos && i < s.Length; i++) if (s[i] == '\n') n++;
        return n;
    }

    /// <summary>Saute un bloc dont l'accolade ouvrante vient d'être lue, accolades imbriquées comprises (sans récursion).</summary>
    private static void SkipBlock(string s, ref int pos)
    {
        var depth = 1;
        while (pos < s.Length && depth > 0)
        {
            if (s[pos] == '{') depth++;
            else if (s[pos] == '}') depth--;
            pos++;
        }
    }

    private static void ParseBlock(string s, ref int pos, string? scope, List<StyleRule> rules, List<StyleIssue> issues, bool topLevel)
    {
        while (true)
        {
            while (pos < s.Length && char.IsWhiteSpace(s[pos])) pos++;
            if (pos >= s.Length) return;
            if (s[pos] == '}')
            {
                if (topLevel) { issues.Add(new(LineAt(s, pos), Localization.Loc.T("Css.ErrBrace"))); pos++; continue; }
                pos++;
                return;
            }
            var open = s.IndexOf('{', pos);
            var close = s.IndexOf('}', pos);
            if (open < 0 || (close >= 0 && close < open))
            {
                issues.Add(new(LineAt(s, pos), Localization.Loc.T("Css.ErrBrace")));
                pos = close >= 0 ? close + 1 : s.Length;
                continue;
            }
            var head = s[pos..open].Trim();
            var line = LineAt(s, pos + (s[pos..open].Length - s[pos..open].TrimStart().Length));
            pos = open + 1;
            if (head.StartsWith('@'))
            {
                var name = head[1..].Trim().ToLowerInvariant();
                if (!Scopes.Contains(name)) issues.Add(new(line, Localization.Loc.T("Css.ErrScope", head)));
                if (scope is not null)
                {
                    // Portée dans une portée : signalée puis ignorée, sans y descendre (une imbrication de milliers de
                    // niveaux, dans un thème piégé, faisait déborder la pile et planter l'appli à chaque démarrage).
                    issues.Add(new(line, Localization.Loc.T("Css.ErrNested")));
                    SkipBlock(s, ref pos);
                    continue;
                }
                ParseBlock(s, ref pos, Scopes.Contains(name) ? name : "invalid", rules, issues, topLevel: false);
                continue;
            }
            var end = s.IndexOf('}', pos);
            if (end < 0) { issues.Add(new(line, Localization.Loc.T("Css.ErrBrace"))); end = s.Length; }
            var body = s[pos..end];
            var bodyStart = pos;
            pos = Math.Min(s.Length, end + 1);

            var declarations = SplitTop(body, ';');
            var props = new List<(string, string, int)>();
            var offset = 0;
            foreach (var d in declarations)
            {
                var dLine = LineAt(s, bodyStart + offset + (d.Length - d.TrimStart().Length));
                offset += d.Length + 1;
                if (string.IsNullOrWhiteSpace(d)) continue;
                var colon = d.IndexOf(':');
                if (colon <= 0) { issues.Add(new(dLine, Localization.Loc.T("Css.ErrDeclaration", d.Trim()))); continue; }
                props.Add((d[..colon].Trim().ToLowerInvariant(), d[(colon + 1)..].Trim(), dLine));
            }
            foreach (var sel in head.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = sel.Split(':', 2);
                var element = parts[0].Trim().ToLowerInvariant();
                var state = parts.Length > 1 ? parts[1].Trim().ToLowerInvariant() : null;
                if (!Elements.ContainsKey(element)) { issues.Add(new(line, Localization.Loc.T("Css.ErrElement", parts[0].Trim()))); continue; }
                if (state is not null && !States.Contains(state)) { issues.Add(new(line, Localization.Loc.T("Css.ErrState", ":" + state))); continue; }
                if (scope == "invalid") continue;
                var rule = new StyleRule { Element = element, State = state, Scope = scope, Line = line };
                rule.Props.AddRange(props);
                rules.Add(rule);
            }
        }
    }

    /// <summary>Découpe au séparateur donné, hors parenthèses et guillemets.</summary>
    private static List<string> SplitTop(string s, char sep)
    {
        var list = new List<string>();
        var depth = 0;
        var quote = '\0';
        var start = 0;
        for (var i = 0; i < s.Length; i++)
        {
            var c = s[i];
            if (quote != '\0') { if (c == quote) quote = '\0'; continue; }
            if (c is '"' or '\'') quote = c;
            else if (c == '(') depth++;
            else if (c == ')') depth = Math.Max(0, depth - 1);
            else if (c == sep && depth == 0) { list.Add(s[start..i]); start = i + 1; }
        }
        list.Add(s[start..]);
        return list;
    }

    // ───────────── Compilation ─────────────

    /// <summary>Traduit les règles en styles Avalonia. <paramref name="palette"/> : couleurs du thème (jetons « accent »…).</summary>
    public static StyleOutput Compile(IEnumerable<StyleRule> rules, IReadOnlyDictionary<string, Color> palette, bool dark, bool mobile, List<StyleIssue>? parseIssues = null)
    {
        var output = new StyleOutput();
        if (parseIssues is not null) output.Issues.AddRange(parseIssues);
        var ctx = new ValueContext(palette);
        foreach (var rule in rules)
        {
            if (rule.Scope == "dark" && !dark || rule.Scope == "light" && dark) continue;
            if (rule.Scope == "mobile" && !mobile || rule.Scope == "desktop" && mobile) continue;
            var el = Elements[rule.Element];
            if (el.Kind == Kind.App)
            {
                CompileApp(rule, ctx, output);
                continue;
            }
            Selector? prefix = rule.Scope == "compact" ? default(Selector).Is(typeof(Control)).Class("compact").Descendant() : null;
            var allowed = el.Kind switch { Kind.Box => BoxProps, Kind.Text => TextProps, _ => ControlProps };
            var self = new List<Setter>();
            var surface = new List<Setter>();
            var transformParts = new List<string>();
            foreach (var (name, value, line) in rule.Props)
            {
                if (!allowed.Contains(name))
                {
                    output.Issues.Add(new(line, Localization.Loc.T("Css.ErrProperty", name, rule.Element)));
                    continue;
                }
                try
                {
                    // Contrôles : fond et bordures de l'état normal sur le contrôle (repris par son modèle) ; états
                    // survol / actif sur la partie du modèle qui les dessine.
                    // L'ombre n'existe que sur la partie du modèle (un bouton n'en a pas lui-même) : toujours sur elle.
                    var onSurface = el.Kind == Kind.Control && el.Surface is not null
                                    && (name == "shadow" || (rule.State is not null && name is "background" or "border" or "border-color" or "border-width" or "radius"));
                    var target = onSurface ? surface : self;
                    var kind = onSurface ? SurfaceKind(rule.Element) : el.Kind;
                    if (name is "transform" or "scale")
                    {
                        transformParts.Add(name == "scale" ? $"scale({Number(value).ToString(CultureInfo.InvariantCulture)})" : value);
                        continue;
                    }
                    AddSetters(target, kind, name, value, ctx);
                }
                catch (FormatException ex)
                {
                    output.Issues.Add(new(line, Localization.Loc.T("Css.ErrValue", name, value) + (ex.Message.Length > 0 ? " — " + ex.Message : "")));
                }
            }
            if (transformParts.Count > 0)
            {
                try { self.Add(new Setter(Visual.RenderTransformProperty, TransformOperations.Parse(string.Join(' ', transformParts)))); }
                catch (Exception) { output.Issues.Add(new(rule.Line, Localization.Loc.T("Css.ErrValue", "transform", string.Join(' ', transformParts)))); }
            }
            if (self.Count > 0 && el.Self(prefix, rule.State) is { } selfSel)
            {
                var style = new Style(_ => selfSel);
                foreach (var st in self) style.Setters.Add(st);
                output.Styles.Add(style);
            }
            else if (self.Count > 0) output.Issues.Add(new(rule.Line, Localization.Loc.T("Css.ErrStateFor", ":" + rule.State, rule.Element)));
            if (surface.Count > 0 && el.Surface?.Invoke(prefix, rule.State) is { } surfSel)
            {
                var style = new Style(_ => surfSel);
                foreach (var st in surface) style.Setters.Add(st);
                output.Styles.Add(style);
            }
        }
        return output;
    }

    /// <summary>Partie du modèle qui dessine le fond : ContentPresenter (boutons), Border (champs, puces).</summary>
    private static Kind SurfaceKind(string element) => element is "input" or "search" or "chip" ? Kind.Box : Kind.Panel;

    private static void CompileApp(StyleRule rule, ValueContext ctx, StyleOutput output)
    {
        foreach (var (name, value, line) in rule.Props)
        {
            try
            {
                switch (name)
                {
                    case "background": output.AppBackground = Brush(value, ctx); break;
                    case "font-family": output.AppFont = new FontFamily(FontList(value)); break;
                    case "zoom": output.Zoom = Math.Clamp(Percent(value), 80, 130); break;
                    default: output.Issues.Add(new(line, Localization.Loc.T("Css.ErrProperty", name, "app"))); break;
                }
            }
            catch (FormatException) { output.Issues.Add(new(line, Localization.Loc.T("Css.ErrValue", name, value))); }
        }
    }

    private static void AddSetters(List<Setter> target, Kind kind, string name, string value, ValueContext ctx)
    {
        // Propriétés de la cible selon sa sorte : Border, TextBlock, contrôle à modèle, ou ContentPresenter (Panel ici).
        AvaloniaProperty? background = kind switch
        {
            Kind.Box => Border.BackgroundProperty, Kind.Control => TemplatedControl.BackgroundProperty,
            Kind.Panel => ContentPresenter.BackgroundProperty, _ => null,
        };
        AvaloniaProperty? borderBrush = kind switch
        {
            Kind.Box => Border.BorderBrushProperty, Kind.Control => TemplatedControl.BorderBrushProperty,
            Kind.Panel => ContentPresenter.BorderBrushProperty, _ => null,
        };
        AvaloniaProperty? borderThickness = kind switch
        {
            Kind.Box => Border.BorderThicknessProperty, Kind.Control => TemplatedControl.BorderThicknessProperty,
            Kind.Panel => ContentPresenter.BorderThicknessProperty, _ => null,
        };
        AvaloniaProperty? radius = kind switch
        {
            Kind.Box => Border.CornerRadiusProperty, Kind.Control => TemplatedControl.CornerRadiusProperty,
            Kind.Panel => ContentPresenter.CornerRadiusProperty, _ => null,
        };
        AvaloniaProperty? shadow = kind switch { Kind.Box => Border.BoxShadowProperty, Kind.Panel => ContentPresenter.BoxShadowProperty, _ => null };
        AvaloniaProperty? foreground = kind switch { Kind.Text => TextBlock.ForegroundProperty, Kind.Control => TemplatedControl.ForegroundProperty, _ => null };
        AvaloniaProperty? padding = kind switch { Kind.Box => Border.PaddingProperty, Kind.Control => TemplatedControl.PaddingProperty, _ => null };

        void Add(AvaloniaProperty? p, object? v)
        {
            if (p is null) throw new FormatException("");
            target.Add(new Setter(p, v));
        }

        switch (name)
        {
            case "background": Add(background, Brush(value, ctx)); break;
            case "color": Add(foreground, Brush(value, ctx)); break;
            case "border":
            {
                // « 1 #fff » / « 2 accent » / « none »
                if (value.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
                {
                    Add(borderThickness, new Thickness(0));
                    break;
                }
                var parts = SplitSpaces(value);
                if (parts.Count < 2) throw new FormatException("");
                Add(borderThickness, new Thickness(Number(parts[0])));
                Add(borderBrush, Brush(string.Join(' ', parts.Skip(1)), ctx));
                break;
            }
            case "border-color": Add(borderBrush, Brush(value, ctx)); break;
            case "border-width": Add(borderThickness, Thickness(value)); break;
            case "radius": Add(radius, Corners(value)); break;
            case "shadow": Add(shadow, Shadows(value, ctx)); break;
            case "padding": Add(padding, Thickness(value)); break;
            case "opacity": Add(Visual.OpacityProperty, Math.Clamp(Fraction(value), 0, 1)); break;
            case "height": Add(Layoutable.HeightProperty, Math.Clamp(Number(value), 0, 2000)); break;
            case "min-height": Add(Layoutable.MinHeightProperty, Math.Clamp(Number(value), 0, 2000)); break;
            case "width": Add(Layoutable.WidthProperty, Math.Clamp(Number(value), 40, 600)); break;
            case "visible": Add(Visual.IsVisibleProperty, Bool(value)); break;
            case "blur": Add(Visual.EffectProperty, Number(value) <= 0 ? null : new BlurEffect { Radius = Math.Clamp(Number(value), 0, 60) }); break;
            case "transition": target.Add(new Setter(Animatable.TransitionsProperty, new TransitionsTemplate(Duration(value)))); break;
            case "font-family": Add(kind == Kind.Text ? TextBlock.FontFamilyProperty : TemplatedControl.FontFamilyProperty, new FontFamily(FontList(value))); break;
            case "font-size": Add(kind == Kind.Text ? TextBlock.FontSizeProperty : TemplatedControl.FontSizeProperty, Math.Clamp(Number(value), 6, 120)); break;
            case "font-weight": Add(kind == Kind.Text ? TextBlock.FontWeightProperty : TemplatedControl.FontWeightProperty, Weight(value)); break;
            case "font-style": Add(TextBlock.FontStyleProperty, value.Trim().Equals("italic", StringComparison.OrdinalIgnoreCase) ? FontStyle.Italic : FontStyle.Normal); break;
            case "letter-spacing": Add(TextBlock.LetterSpacingProperty, Math.Clamp(Number(value), -5, 20)); break;
            case "line-height": Add(TextBlock.LineHeightProperty, Math.Clamp(Number(value), 0, 120)); break;
            default: throw new FormatException("");
        }
    }

    /// <summary>Transitions des cartes (zoom, bordure, ombre, opacité), une instance par contrôle.</summary>
    private sealed class TransitionsTemplate(TimeSpan duration) : Avalonia.Styling.ITemplate
    {
        public object Build() => duration <= TimeSpan.Zero ? new Transitions() : new Transitions
        {
            new TransformOperationsTransition { Property = Visual.RenderTransformProperty, Duration = duration, Easing = new Avalonia.Animation.Easings.CubicEaseOut() },
            new BrushTransition { Property = Border.BorderBrushProperty, Duration = duration },
            new BrushTransition { Property = Border.BackgroundProperty, Duration = duration },
            new BoxShadowsTransition { Property = Border.BoxShadowProperty, Duration = duration },
            new DoubleTransition { Property = Visual.OpacityProperty, Duration = duration },
        };
    }

    // ───────────── Valeurs ─────────────

    private sealed class ValueContext(IReadOnlyDictionary<string, Color> palette)
    {
        public IReadOnlyDictionary<string, Color> Palette { get; } = palette;
    }

    /// <summary>Jetons de couleur : couleurs du thème actif (suivent le mode sombre / clair).</summary>
    private static readonly Dictionary<string, string> Tokens = new(StringComparer.OrdinalIgnoreCase)
    {
        ["accent"] = "Accent", ["accent-hover"] = "AccentHover", ["accent-soft"] = "AccentSoft", ["on-accent"] = "OnAccent",
        ["background"] = "AppBg", ["background-alt"] = "AppBgAlt", ["surface"] = "Surface", ["surface-hover"] = "SurfaceHover",
        ["surface-raised"] = "SurfaceRaised", ["border"] = "BorderSubtle", ["border-strong"] = "BorderStrong",
        ["text"] = "TextPrimary", ["text-secondary"] = "TextSecondary", ["muted"] = "TextMuted",
        ["danger"] = "Danger", ["success"] = "Success", ["warning"] = "Warning", ["live"] = "Live",
    };

    public static IEnumerable<string> ColorTokens => Tokens.Keys.Concat(new[] { "white", "black", "transparent" });

    private static Color ColorValue(string v, ValueContext ctx)
    {
        v = v.Trim();
        if (v.Length == 0) throw new FormatException("");
        if (v.StartsWith('#'))
        {
            if (Color.TryParse(v, out var c)) return c;
            throw new FormatException("");
        }
        var lower = v.ToLowerInvariant();
        if (lower == "white") return Colors.White;
        if (lower == "black") return Colors.Black;
        if (lower == "transparent") return Colors.Transparent;
        if (Tokens.TryGetValue(lower, out var key) && ctx.Palette.TryGetValue(key, out var token)) return token;
        var paren = v.IndexOf('(');
        if (paren > 0 && v.EndsWith(')'))
        {
            var fn = lower[..paren].Trim();
            var args = SplitTop(v[(paren + 1)..^1], ',').Select(a => a.Trim()).ToList();
            switch (fn)
            {
                case "rgb" when args.Count == 3:
                    return Color.FromRgb(Byte(args[0]), Byte(args[1]), Byte(args[2]));
                case "rgba" when args.Count == 4:
                    return Color.FromArgb((byte)Math.Round(Math.Clamp(Fraction(args[3]), 0, 1) * 255), Byte(args[0]), Byte(args[1]), Byte(args[2]));
                case "alpha" when args.Count == 2:
                {
                    var c = ColorValue(args[0], ctx);
                    return Color.FromArgb((byte)Math.Round(Math.Clamp(Fraction(args[1]), 0, 1) * 255), c.R, c.G, c.B);
                }
                case "mix" when args.Count == 3:
                {
                    var a = ColorValue(args[0], ctx);
                    var b = ColorValue(args[1], ctx);
                    var t = Math.Clamp(Fraction(args[2]), 0, 1);
                    return Color.FromArgb((byte)Math.Round(a.A + (b.A - a.A) * t), (byte)Math.Round(a.R + (b.R - a.R) * t),
                        (byte)Math.Round(a.G + (b.G - a.G) * t), (byte)Math.Round(a.B + (b.B - a.B) * t));
                }
            }
        }
        throw new FormatException(Localization.Loc.T("Css.ErrColor", v));
    }

    private static byte Byte(string s) => (byte)Math.Clamp(Math.Round(Number(s)), 0, 255);

    /// <summary>Couleur, dégradé linéaire ou radial.</summary>
    public static IBrush BrushFrom(string value, IReadOnlyDictionary<string, Color> palette) => Brush(value, new ValueContext(palette));

    private static IBrush Brush(string value, ValueContext ctx)
    {
        var v = value.Trim();
        var lower = v.ToLowerInvariant();
        if (lower.StartsWith("linear-gradient(") && v.EndsWith(')'))
        {
            var args = SplitTop(v[16..^1], ',').Select(a => a.Trim()).ToList();
            double angle = 180;
            if (args.Count > 0 && (args[0].EndsWith("deg", StringComparison.OrdinalIgnoreCase) || args[0].StartsWith("to ", StringComparison.OrdinalIgnoreCase)))
            {
                angle = Angle(args[0]);
                args.RemoveAt(0);
            }
            if (args.Count < 2) throw new FormatException("");
            var rad = angle * Math.PI / 180;
            double dx = Math.Sin(rad), dy = -Math.Cos(rad);
            var brush = new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.5 - dx / 2, 0.5 - dy / 2, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0.5 + dx / 2, 0.5 + dy / 2, RelativeUnit.Relative),
            };
            AddStops(brush.GradientStops, args, ctx);
            return brush;
        }
        if (lower.StartsWith("radial-gradient(") && v.EndsWith(')'))
        {
            var args = SplitTop(v[16..^1], ',').Select(a => a.Trim()).ToList();
            if (args.Count < 2) throw new FormatException("");
            var brush = new RadialGradientBrush();
            AddStops(brush.GradientStops, args, ctx);
            return brush;
        }
        return new SolidColorBrush(ColorValue(v, ctx));
    }

    private static void AddStops(GradientStops stops, List<string> args, ValueContext ctx)
    {
        for (var i = 0; i < args.Count && i < 8; i++)
        {
            // « couleur [position%] » : la position est le dernier mot s'il se termine par %.
            var a = args[i];
            double? offset = null;
            var sp = a.LastIndexOf(' ');
            if (sp > 0 && a.EndsWith('%') && !a.EndsWith(')'))
            {
                offset = Math.Clamp(Percent(a[(sp + 1)..]) / 100, 0, 1);
                a = a[..sp];
            }
            stops.Add(new GradientStop(ColorValue(a, ctx), offset ?? (args.Count == 1 ? 0 : (double)i / (args.Count - 1))));
        }
    }

    private static double Angle(string s)
    {
        s = s.Trim().ToLowerInvariant();
        return s switch
        {
            "to top" => 0, "to right" => 90, "to bottom" => 180, "to left" => 270,
            "to top right" or "to right top" => 45, "to bottom right" or "to right bottom" => 135,
            "to bottom left" or "to left bottom" => 225, "to top left" or "to left top" => 315,
            _ when s.EndsWith("deg") => Number(s[..^3]),
            _ => throw new FormatException(""),
        };
    }

    private static BoxShadows Shadows(string value, ValueContext ctx)
    {
        if (value.Trim().Equals("none", StringComparison.OrdinalIgnoreCase)) return default;
        var list = SplitTop(value, ',').Select(x => x.Trim()).Where(x => x.Length > 0).Take(4).ToList();
        if (list.Count == 0) throw new FormatException("");
        var shadows = list.Select(one =>
        {
            var parts = SplitSpaces(one);
            var inset = parts.RemoveAll(p => p.Equals("inset", StringComparison.OrdinalIgnoreCase)) > 0;
            var numbers = new List<double>();
            while (parts.Count > 0 && TryNumber(parts[0], out var n)) { numbers.Add(n); parts.RemoveAt(0); }
            if (numbers.Count < 2 || numbers.Count > 4 || parts.Count == 0) throw new FormatException("");
            return new BoxShadow
            {
                OffsetX = numbers[0], OffsetY = numbers[1],
                Blur = numbers.Count > 2 ? Math.Clamp(numbers[2], 0, 200) : 0,
                Spread = numbers.Count > 3 ? Math.Clamp(numbers[3], -50, 100) : 0,
                Color = ColorValue(string.Join(' ', parts), ctx),
                IsInset = inset,
            };
        }).ToList();
        return shadows.Count == 1 ? new BoxShadows(shadows[0]) : new BoxShadows(shadows[0], shadows.Skip(1).ToArray());
    }

    /// <summary>Mots séparés par des espaces, hors parenthèses (« 0 8 24 alpha(black, 40%) »).</summary>
    private static List<string> SplitSpaces(string s)
    {
        var list = new List<string>();
        var depth = 0;
        var cur = new StringBuilder();
        foreach (var c in s)
        {
            if (c == '(') depth++;
            if (c == ')') depth = Math.Max(0, depth - 1);
            if (char.IsWhiteSpace(c) && depth == 0)
            {
                if (cur.Length > 0) { list.Add(cur.ToString()); cur.Clear(); }
                continue;
            }
            cur.Append(c);
        }
        if (cur.Length > 0) list.Add(cur.ToString());
        return list;
    }

    private static bool TryNumber(string s, out double n)
    {
        s = s.Trim().ToLowerInvariant();
        if (s.EndsWith("px")) s = s[..^2];
        return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out n) && double.IsFinite(n);
    }

    private static double Number(string s) => TryNumber(s, out var n) ? n : throw new FormatException("");

    /// <summary>Nombre, ou pourcentage converti en fraction (« 40% » → 0,4).</summary>
    private static double Fraction(string s)
    {
        s = s.Trim();
        return s.EndsWith('%') ? Number(s[..^1]) / 100 : Number(s);
    }

    private static double Percent(string s)
    {
        s = s.Trim();
        return s.EndsWith('%') ? Number(s[..^1]) : Number(s) <= 3 ? Number(s) * 100 : Number(s);
    }

    private static Thickness Thickness(string s)
    {
        var p = SplitSpaces(s).Select(Number).ToList();
        return p.Count switch
        {
            1 => new Thickness(p[0]),
            2 => new Thickness(p[1], p[0]),
            4 => new Thickness(p[3], p[0], p[1], p[2]),
            _ => throw new FormatException(""),
        };
    }

    private static CornerRadius Corners(string s)
    {
        var p = SplitSpaces(s).Select(x => Math.Clamp(Number(x), 0, 999)).ToList();
        return p.Count switch
        {
            1 => new CornerRadius(p[0]),
            4 => new CornerRadius(p[0], p[1], p[2], p[3]),
            _ => throw new FormatException(""),
        };
    }

    private static bool Bool(string s) => s.Trim().ToLowerInvariant() switch
    {
        "none" or "hidden" or "false" or "no" or "0" => false,
        "visible" or "true" or "yes" or "1" => true,
        _ => throw new FormatException(""),
    };

    private static TimeSpan Duration(string s)
    {
        s = s.Trim().ToLowerInvariant();
        if (s is "none" or "0") return TimeSpan.Zero;
        if (s.EndsWith("ms")) return TimeSpan.FromMilliseconds(Math.Clamp(Number(s[..^2]), 0, 2000));
        if (s.EndsWith('s')) return TimeSpan.FromSeconds(Math.Clamp(Number(s[..^1]), 0, 2));
        return TimeSpan.FromMilliseconds(Math.Clamp(Number(s), 0, 2000));
    }

    private static FontWeight Weight(string s) => s.Trim().ToLowerInvariant() switch
    {
        "thin" => FontWeight.Thin,
        "light" => FontWeight.Light,
        "normal" or "regular" => FontWeight.Normal,
        "medium" => FontWeight.Medium,
        "semibold" => FontWeight.SemiBold,
        "bold" => FontWeight.Bold,
        "extrabold" => FontWeight.ExtraBold,
        "black" => FontWeight.Black,
        var n when int.TryParse(n, out var w) && w is >= 100 and <= 950 => (FontWeight)w,
        _ => throw new FormatException(""),
    };

    /// <summary>Liste de polices (« "Nom", Autre ») : noms nettoyés, séparés par des virgules.</summary>
    private static string FontList(string s)
    {
        var names = s.Split(',').Select(n => n.Trim().Trim('"', '\'').Trim()).Where(n => n.Length is > 0 and <= 60 && !n.Contains('/') && !n.Contains('\\') && !n.Contains(':')).ToList();
        if (names.Count == 0) throw new FormatException("");
        return string.Join(", ", names);
    }
}
