using System.Collections.ObjectModel;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MilfTV.Core;
using MilfTV.Localization;
using MilfTV.Theming;

namespace MilfTV.ViewModels;

/// <summary>Atelier de thème (page) : tout ce qui fait un thème, en onglets — général, couleurs, texte, fond, effets,
/// menu, accueil et feuille de style. Chaque changement s'applique aussitôt à toute l'application (aperçu en direct) ;
/// quitter la page sans enregistrer rétablit le thème d'avant. Rien de ce que l'atelier ne montre pas n'est perdu :
/// la disposition de l'accueil et les teintes fixées du thème modifié sont gardées.</summary>
public sealed partial class ThemeStudioViewModel : ViewModelBase
{
    private readonly MainViewModel _main;
    private readonly SettingsViewModel _settings;
    private readonly string? _editedId;
    private readonly string _savedMode;
    private readonly string _savedThemeId;
    private readonly DispatcherTimer _previewTimer;
    private readonly ThemePalette _dark;
    private readonly ThemePalette _light;
    private HomeLayout? _home;
    private readonly string? _description;
    private bool _syncing;
    private bool _finished;

    public override bool KeepView => false;

    public ThemeStudioViewModel(MainViewModel main, SettingsViewModel settings, ThemeDefinition? edited)
    {
        _main = main;
        _settings = settings;
        _savedMode = settings.ThemeMode;
        _savedThemeId = settings.ColorTheme.Id;
        _previewTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(90) };
        _previewTimer.Tick += (_, _) => { _previewTimer.Stop(); ApplyPreview(); };

        var current = ThemeService.Current;
        // Création : départ du thème affiché (couleurs, arrondis et, pour un thème défini, tout le reste).
        var source = edited ?? (current as DefinedTheme)?.Definition;
        if (edited is not null)
        {
            _editedId = edited.Id;
            _name = edited.Name;
            _author = edited.Author ?? "";
            _radius = edited.Radius;
            _hasDark = edited.Dark is not null;
            _hasLight = edited.Light is not null;
            _dark = edited.Dark?.Copy() ?? FromTheme(current, true);
            _light = edited.Light?.Copy() ?? FromTheme(current, false);
        }
        else
        {
            _name = Loc.T("ThemeEd.DefaultName");
            _author = "";
            _radius = current.Radius;
            _hasDark = current.HasDark;
            _hasLight = current.HasLight;
            _dark = FromTheme(current, true);
            _light = FromTheme(current, false);
        }
        _description = source?.Description;
        _editingDark = _hasDark && (ThemeService.IsDark || !_hasLight);

        // Texte
        Fonts = BuildFonts(source?.Typography);
        _displayFont = Fonts.FirstOrDefault(f => f.Name == (source?.Typography?.Display ?? "")) ?? Fonts[0];
        _textFont = Fonts.FirstOrDefault(f => f.Name == (source?.Typography?.Text ?? "")) ?? Fonts[0];
        _zoom = source?.Typography?.Zoom ?? 100;

        // Fond
        var bg = source?.Background;
        _bgKind = bg?.Kind ?? "color";
        _bgColor1 = bg?.Colors.ElementAtOrDefault(0) ?? "accent";
        _bgColor2 = bg?.Colors.ElementAtOrDefault(1) ?? "background";
        _bgColor3 = bg?.Colors.ElementAtOrDefault(2) ?? "";
        _bgAngle = bg?.Angle ?? 160;
        _bgImage = bg?.Image;
        _bgDim = bg?.Dim ?? 55;
        _bgBlur = bg?.Blur ?? 0;

        // Effets
        _effHover = source?.Effects?.Hover ?? "default";
        _effMotion = source?.Effects?.Motion ?? "default";
        _effShadows = source?.Effects?.Shadows switch { true => "on", false => "off", _ => "default" };

        // Menu
        _navPosition = source?.Nav?.Position ?? "left";
        var navItems = source?.Nav?.Items ?? new List<ThemeNavItem>();
        foreach (var key in ThemeNav.Keys.OrderBy(k => navItems.FindIndex(i => i.Key == k) is var i and >= 0 ? i : 100 + Array.IndexOf(ThemeNav.Keys, k)))
        {
            var item = navItems.FirstOrDefault(i => i.Key == key);
            var entry = new StudioNavEntry(key, NavIcon(key), NavLabel(key), item?.Label ?? "", item?.Hidden != true);
            entry.Changed += SchedulePreview;
            NavEntries.Add(entry);
        }

        // Accueil et feuille de style
        _home = source?.Home?.Copy();
        _css = source?.Css ?? "";

        LoadTarget();
        ApplyPreview();
    }

    public string PageTitle => _editedId is null ? Loc.T("ThemeEd.CreateTitle") : Loc.T("ThemeEd.EditTitle");

    // ───────────── Onglets ─────────────

    /// <summary>Onglet affiché : general, colors, text, background, effects, menu, home, css.</summary>
    [ObservableProperty] private string _section = "general";
    [RelayCommand] private void SelectSection(string section) => Section = section;

    // ───────────── Général ─────────────

    [ObservableProperty] private string _name;
    [ObservableProperty] private string _author;
    [ObservableProperty] private double _radius;
    [ObservableProperty] private bool _hasDark;
    [ObservableProperty] private bool _hasLight;
    [ObservableProperty] private string? _error;
    public string RadiusText => $"{Radius:0} px";

    partial void OnRadiusChanged(double value)
    {
        OnPropertyChanged(nameof(RadiusText));
        SchedulePreview();
    }

    partial void OnHasDarkChanged(bool value)
    {
        if (!value && !HasLight) HasLight = true;
        if (!value && EditingDark) EditingDark = false;
        if (value && !HasLight) EditingDark = true;
        RefreshColors();
    }

    partial void OnHasLightChanged(bool value)
    {
        if (!value && !HasDark) HasDark = true;
        if (!value && !EditingDark) EditingDark = true;
        if (value && !HasDark) EditingDark = false;
        RefreshColors();
    }

    // ───────────── Couleurs ─────────────

    [ObservableProperty] private bool _editingDark;
    /// <summary>Couleur modifiée : background, surface, text ou accent.</summary>
    [ObservableProperty] private string _target = "accent";
    [ObservableProperty] private string _hex = "";
    [ObservableProperty] private double _hue;
    [ObservableProperty] private double _saturation;
    [ObservableProperty] private double _lightness;

    private ThemePalette Editing => EditingDark ? _dark : _light;
    public IBrush CurrentBrush => Brush(Get(Editing, Target));
    public IBrush BackgroundBrush => Brush(Editing.Background);
    public IBrush SurfaceBrush => Brush(Editing.Surface);
    public IBrush TextBrush => Brush(Editing.Text);
    public IBrush AccentBrush => Brush(Editing.Accent);

    /// <summary>Lisibilité : contraste du texte sur le fond et sur les surfaces.</summary>
    private double MinContrast
    {
        get
        {
            var text = Parse(Editing.Text);
            return Math.Min(ThemeService.Contrast(text, Parse(Editing.Background)), ThemeService.Contrast(text, Parse(Editing.Surface)));
        }
    }

    public string ContrastText
    {
        get
        {
            var min = MinContrast;
            var label = min >= 7 ? Loc.T("ThemeEd.ContrastGood") : min >= 4.5 ? Loc.T("ThemeEd.ContrastOk") : Loc.T("ThemeEd.ContrastLow");
            return Loc.T("ThemeEd.Contrast", min.ToString("0.0", Loc.Culture), label);
        }
    }

    public bool IsLowContrast => MinContrast < 4.5;

    /// <summary>Couleurs proposées en un clic (accents vifs, fonds sombres et clairs).</summary>
    public IReadOnlyList<ColorSwatch> Presets { get; } = new[]
    {
        "#E5484D", "#F57C22", "#E9A916", "#33DE8E", "#14B8A6", "#22A6E8", "#3F8CFF", "#4562FF", "#7C5CFF", "#EC4899",
        "#ECECF1", "#0B0B0D", "#121315", "#0B1230", "#1A1A1C", "#1F2937", "#F4F4F6", "#FFFFFF", "#141414", "#F5F4F0",
    }.Select(h => new ColorSwatch(h)).ToList();

    private static Color Parse(string? hex) => ThemeDefinition.TryColor(hex, out var c) ? c : Colors.Gray;
    private static IBrush Brush(string? hex) => new SolidColorBrush(Parse(hex));

    private static string Get(ThemePalette p, string target) => target switch
    {
        "background" => p.Background, "surface" => p.Surface, "text" => p.Text, _ => p.Accent,
    };

    private static void Set(ThemePalette p, string target, string hex)
    {
        switch (target)
        {
            case "background": p.Background = hex; break;
            case "surface": p.Surface = hex; break;
            case "text": p.Text = hex; break;
            default: p.Accent = hex; break;
        }
        // Une couleur de base modifiée : les teintes fixées qui en dépendaient ne suivraient plus.
        p.Colors = null;
    }

    [RelayCommand] private void SelectTarget(string target) => Target = target;
    [RelayCommand] private void PickPreset(ColorSwatch swatch) => SetColor(swatch.Hex);
    [RelayCommand] private void EditVariant(string variant) => EditingDark = variant == "dark";

    partial void OnTargetChanged(string value) => LoadTarget();

    partial void OnEditingDarkChanged(bool value)
    {
        LoadTarget();
        RefreshColors();
    }

    partial void OnHexChanged(string value)
    {
        if (_syncing) return;
        var v = value.Trim();
        if (!v.StartsWith('#')) v = "#" + v;
        if (v.Length is 4 or 7 && ThemeDefinition.TryColor(v, out var c)) SetColor(ThemeService.Hex(c), fromHex: true);
    }

    partial void OnHueChanged(double value) => FromSliders();
    partial void OnSaturationChanged(double value) => FromSliders();
    partial void OnLightnessChanged(double value) => FromSliders();

    private void FromSliders()
    {
        if (_syncing) return;
        SetColor(ThemeService.Hex(ThemeService.Hsl(Hue, Saturation / 100, Lightness / 100)), fromSliders: true);
    }

    private void SetColor(string hex, bool fromHex = false, bool fromSliders = false)
    {
        Set(Editing, Target, hex);
        _syncing = true;
        try
        {
            if (!fromHex) Hex = hex;
            if (!fromSliders)
            {
                var (h, s, l) = ThemeService.ToHsl(Parse(hex));
                Hue = Math.Round(h);
                Saturation = Math.Round(s * 100);
                Lightness = Math.Round(l * 100);
            }
        }
        finally { _syncing = false; }
        RefreshColors();
    }

    private void LoadTarget()
    {
        var hex = Get(Editing, Target);
        var (h, s, l) = ThemeService.ToHsl(Parse(hex));
        _syncing = true;
        try
        {
            Hex = hex;
            Hue = Math.Round(h);
            Saturation = Math.Round(s * 100);
            Lightness = Math.Round(l * 100);
        }
        finally { _syncing = false; }
        OnPropertyChanged(nameof(CurrentBrush));
    }

    private void RefreshColors()
    {
        foreach (var n in new[] { nameof(CurrentBrush), nameof(BackgroundBrush), nameof(SurfaceBrush), nameof(TextBrush), nameof(AccentBrush),
                     nameof(ContrastText), nameof(IsLowContrast) })
            OnPropertyChanged(n);
        SchedulePreview();
    }

    /// <summary>Couleurs de base d'un thème existant (thème « couleur » compris).</summary>
    private static ThemePalette FromTheme(AppTheme theme, bool dark)
    {
        if (theme is DefinedTheme d && (dark ? d.Definition.Dark : d.Definition.Light) is { } p) return p.Copy();
        var c = theme.Build(dark);
        return new ThemePalette
        {
            Background = ThemeService.Hex(c["AppBg"]), Surface = ThemeService.Hex(c["Surface"]),
            Text = ThemeService.Hex(c["TextPrimary"]), Accent = ThemeService.Hex(c["Accent"]),
        };
    }

    // ───────────── Texte ─────────────

    /// <summary>Polices installées (la première : police habituelle de MilfTV).</summary>
    public IReadOnlyList<FontChoice> Fonts { get; }
    [ObservableProperty] private FontChoice _displayFont;
    [ObservableProperty] private FontChoice _textFont;
    [ObservableProperty] private double _zoom;
    public string ZoomText => $"{Zoom:0} %";

    partial void OnDisplayFontChanged(FontChoice value) => SchedulePreview();
    partial void OnTextFontChanged(FontChoice value) => SchedulePreview();

    partial void OnZoomChanged(double value)
    {
        OnPropertyChanged(nameof(ZoomText));
        SchedulePreview();
    }

    private static IReadOnlyList<FontChoice> BuildFonts(ThemeTypography? typo)
    {
        var names = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var f in FontManager.Current.SystemFonts) names.Add(f.Name);
        }
        catch (Exception ex) { Log.Warn("Liste des polices : " + ex.Message); }
        // Police d'un thème importée mais absente de l'appareil : gardée dans la liste.
        foreach (var n in new[] { typo?.Display, typo?.Text }) if (!string.IsNullOrWhiteSpace(n)) names.Add(n!);
        return new[] { new FontChoice("", Loc.T("Studio.FontDefault")) }.Concat(names.Select(n => new FontChoice(n, n))).ToList();
    }

    // ───────────── Fond ─────────────

    /// <summary>color (fond du thème), gradient ou image.</summary>
    [ObservableProperty] private string _bgKind;
    [ObservableProperty] private string _bgColor1;
    [ObservableProperty] private string _bgColor2;
    [ObservableProperty] private string _bgColor3;
    [ObservableProperty] private double _bgAngle;
    [ObservableProperty] private string? _bgImage;
    [ObservableProperty] private double _bgDim;
    [ObservableProperty] private double _bgBlur;

    public bool BgIsGradient => BgKind == "gradient";
    public bool BgIsImage => BgKind == "image";
    public bool HasBgImage => !string.IsNullOrEmpty(BgImage);
    public string BgAngleText => $"{BgAngle:0}°";
    public string BgDimText => $"{BgDim:0} %";
    public string BgBlurText => $"{BgBlur:0}";

    /// <summary>Aperçu du fond choisi (petit rectangle de l'onglet Fond).</summary>
    public IBrush? BgPreview => ThemeService.Backdrop ?? (Avalonia.Application.Current?.TryGetResource("AppBg", null, out var r) == true ? r as IBrush : null);

    public IReadOnlyList<GradientPreset> GradientPresets { get; } = new[]
    {
        new GradientPreset("accent", "background", "", 160),
        new GradientPreset("#1B2B5A", "background", "", 180),
        new GradientPreset("#3A0D12", "background", "background", 180),
        new GradientPreset("#0F3D3A", "#0B1020", "", 135),
        new GradientPreset("#4C1D95", "#1E1B4B", "#0B0B12", 160),
        new GradientPreset("#7C2D12", "#1C1917", "", 200),
        new GradientPreset("#E0F2FE", "#F8FAFC", "", 180),
        new GradientPreset("#FDE68A", "#FFF7ED", "", 160),
    };

    [RelayCommand] private void SetBgKind(string kind) => BgKind = kind;

    [RelayCommand]
    private void PickGradient(GradientPreset p)
    {
        _syncing = true;
        BgColor1 = p.Color1;
        BgColor2 = p.Color2;
        BgColor3 = p.Color3;
        BgAngle = p.Angle;
        _syncing = false;
        BgKind = "gradient";
        SchedulePreview();
    }

    /// <summary>Image choisie dans la vue : réduite, compressée et intégrée au thème.</summary>
    public bool SetBackgroundImage(Stream stream)
    {
        var uri = BackgroundImage.Encode(stream);
        if (uri is null)
        {
            _main.Toast(Loc.T("Studio.ImageError"), Loc.T("Studio.ImageErrorMsg"), true);
            return false;
        }
        BgImage = uri;
        BgKind = "image";
        return true;
    }

    [RelayCommand]
    private void RemoveBgImage()
    {
        BgImage = null;
        BgKind = "color";
    }

    partial void OnBgKindChanged(string value) => OnBackgroundChanged();
    partial void OnBgColor1Changed(string value) => OnBackgroundChanged();
    partial void OnBgColor2Changed(string value) => OnBackgroundChanged();
    partial void OnBgColor3Changed(string value) => OnBackgroundChanged();
    partial void OnBgAngleChanged(double value) => OnBackgroundChanged();
    partial void OnBgImageChanged(string? value) => OnBackgroundChanged();
    partial void OnBgDimChanged(double value) => OnBackgroundChanged();
    partial void OnBgBlurChanged(double value) => OnBackgroundChanged();

    private void OnBackgroundChanged()
    {
        foreach (var n in new[] { nameof(BgIsGradient), nameof(BgIsImage), nameof(HasBgImage), nameof(BgAngleText), nameof(BgDimText), nameof(BgBlurText) })
            OnPropertyChanged(n);
        if (!_syncing) SchedulePreview();
    }

    // ───────────── Effets ─────────────

    [ObservableProperty] private string _effHover;
    [ObservableProperty] private string _effMotion;
    /// <summary>default, on ou off.</summary>
    [ObservableProperty] private string _effShadows;

    [RelayCommand] private void SetHover(string v) => EffHover = v;
    [RelayCommand] private void SetMotion(string v) => EffMotion = v;
    [RelayCommand] private void SetShadows(string v) => EffShadows = v;
    partial void OnEffHoverChanged(string value) => SchedulePreview();
    partial void OnEffMotionChanged(string value) => SchedulePreview();
    partial void OnEffShadowsChanged(string value) => SchedulePreview();

    // ───────────── Menu ─────────────

    /// <summary>left, rail (icônes seules) ou top.</summary>
    [ObservableProperty] private string _navPosition;
    public ObservableCollection<StudioNavEntry> NavEntries { get; } = new();

    [RelayCommand] private void SetNavPosition(string v) => NavPosition = v;
    partial void OnNavPositionChanged(string value) => SchedulePreview();

    [RelayCommand]
    private void MoveNavUp(StudioNavEntry e)
    {
        var i = NavEntries.IndexOf(e);
        if (i > 0) NavEntries.Move(i, i - 1);
        SchedulePreview();
    }

    [RelayCommand]
    private void MoveNavDown(StudioNavEntry e)
    {
        var i = NavEntries.IndexOf(e);
        if (i >= 0 && i < NavEntries.Count - 1) NavEntries.Move(i, i + 1);
        SchedulePreview();
    }

    [RelayCommand]
    private void ResetNav()
    {
        NavPosition = "left";
        NavEntries.Clear();
        foreach (var key in ThemeNav.Keys)
        {
            var entry = new StudioNavEntry(key, NavIcon(key), NavLabel(key), "", true);
            entry.Changed += SchedulePreview;
            NavEntries.Add(entry);
        }
        SchedulePreview();
    }

    private static string NavIcon(string key) => key switch
    {
        "home" => Icons.Home, "live" => Icons.Tv, "guide" => Icons.Guide, "movies" => Icons.Movie, "series" => Icons.Series,
        "favorites" => Icons.Heart, _ => Icons.Record,
    };

    private static string NavLabel(string key) => key switch
    {
        "home" => Loc.T("Nav.Home"), "live" => Loc.T("Nav.Live"), "guide" => Loc.T("Nav.Guide"), "movies" => Loc.T("Nav.Movies"),
        "series" => Loc.T("Nav.Series"), "favorites" => Loc.T("Nav.MyList"), _ => Loc.T("Nav.Recordings"),
    };

    // ───────────── Accueil ─────────────

    public bool HasHomeLayout => _home is not null;
    public string HomeLayoutText => _home is { } h
        ? Loc.T("Studio.HomeCustom", h.Blocks.Count, h.Lines().Count)
        : Loc.T("Studio.HomeDefault");

    [RelayCommand]
    private void ResetHome()
    {
        _home = null;
        OnPropertyChanged(nameof(HasHomeLayout));
        OnPropertyChanged(nameof(HomeLayoutText));
        SchedulePreview();
    }

    // ───────────── Feuille de style ─────────────

    [ObservableProperty] private string _css;
    public ObservableCollection<string> CssIssues { get; } = new();
    public bool HasCssIssues => CssIssues.Count > 0;
    public string CssStatus => CssIssues.Count == 0 ? Loc.T("Studio.CssOk") : Loc.T("Studio.CssIssues", CssIssues.Count);

    partial void OnCssChanged(string value) => SchedulePreview();

    /// <summary>Aide : éléments, propriétés et couleurs reconnus par la feuille de style.</summary>
    public IReadOnlyList<CssHelpItem> CssElements { get; } = StyleSheet.ElementNames
        .Select(n => new CssHelpItem(n, Loc.T("Css.El." + n))).ToList();
    public string CssPropertiesText { get; } = string.Join(", ", StyleSheet.PropertyNames);
    public string CssTokensText { get; } = string.Join(", ", StyleSheet.ColorTokens);

    /// <summary>Exemples à insérer d'un clic.</summary>
    public IReadOnlyList<CssSnippet> CssExamples { get; } = new[]
    {
        new CssSnippet(Loc.T("Studio.ExCards"), "card { radius: 4; border-width: 0; }\ncard:hover { scale: 1.08; shadow: 0 16 36 0 alpha(black, 55%); }"),
        new CssSnippet(Loc.T("Studio.ExGlass"), "sidebar { background: alpha(surface, 55%); border-color: transparent; }\npanel { background: alpha(surface, 70%); radius: 22; }"),
        new CssSnippet(Loc.T("Studio.ExHero"), "hero { height: 520; radius: 0; }\nhero-title { font-size: 56; font-weight: black; letter-spacing: -1; }"),
        new CssSnippet(Loc.T("Studio.ExNeon"), "card:hover { border-color: accent; shadow: 0 0 22 4 alpha(accent, 70%); }\nprimary-button { shadow: 0 0 18 2 alpha(accent, 60%); }"),
        new CssSnippet(Loc.T("Studio.ExButtons"), "button, primary-button, chip, input, search { radius: 999; }"),
        new CssSnippet(Loc.T("Studio.ExPhone"), "@compact {\n  hero { height: 360; }\n  hero-title { font-size: 26; }\n}"),
    };

    [RelayCommand]
    private void InsertSnippet(CssSnippet s) => Css = (string.IsNullOrWhiteSpace(Css) ? "" : Css.TrimEnd() + "\n\n") + s.Code;

    private void RefreshIssues()
    {
        CssIssues.Clear();
        foreach (var i in ThemeService.StyleIssues.OrderBy(i => i.Line)) CssIssues.Add(Loc.T("Studio.CssLine", i.Line, i.Message));
        OnPropertyChanged(nameof(HasCssIssues));
        OnPropertyChanged(nameof(CssStatus));
    }

    // ───────────── Aperçu et enregistrement ─────────────

    private void SchedulePreview()
    {
        if (_finished) return;
        _previewTimer.Stop();
        _previewTimer.Start();
    }

    /// <summary>Thème décrit par l'atelier.</summary>
    private ThemeDefinition Build()
    {
        var def = new ThemeDefinition
        {
            Id = _editedId,
            Name = string.IsNullOrWhiteSpace(Name) ? Loc.T("ThemeEd.DefaultName") : Name.Trim(),
            Author = string.IsNullOrWhiteSpace(Author) ? null : Author.Trim(),
            Description = _description,
            Radius = Math.Round(Radius),
            Dark = HasDark ? _dark.Copy() : null,
            Light = HasLight ? _light.Copy() : null,
            Home = _home?.Copy(),
            Css = string.IsNullOrWhiteSpace(Css) ? null : Css,
        };
        if (DisplayFont.Name.Length > 0 || TextFont.Name.Length > 0 || Math.Abs(Zoom - 100) >= 1)
            def.Typography = new ThemeTypography { Display = NullIfEmpty(DisplayFont.Name), Text = NullIfEmpty(TextFont.Name), Zoom = Math.Round(Zoom) };
        if (BgKind == "gradient")
            def.Background = new ThemeBackground
            {
                Kind = "gradient", Angle = Math.Round(BgAngle),
                Colors = new[] { BgColor1, BgColor2, BgColor3 }.Where(c => !string.IsNullOrWhiteSpace(c)).Select(c => c.Trim()).ToList(),
            };
        else if (BgKind == "image" && HasBgImage)
            def.Background = new ThemeBackground { Kind = "image", Image = BgImage, Dim = Math.Round(BgDim), Blur = Math.Round(BgBlur) };
        var fx = new ThemeEffects { Hover = EffHover, Motion = EffMotion, Shadows = EffShadows switch { "on" => true, "off" => false, _ => null } };
        if (!fx.IsDefault) def.Effects = fx;
        var navDefault = NavPosition == "left" && NavEntries.Select(e => e.Key).SequenceEqual(ThemeNav.Keys)
                         && NavEntries.All(e => e.Visible && string.IsNullOrWhiteSpace(e.Label));
        if (!navDefault)
            def.Nav = new ThemeNav
            {
                Position = NavPosition,
                Items = NavEntries.Select(e => new ThemeNavItem { Key = e.Key, Label = NullIfEmpty(e.Label?.Trim()), Hidden = !e.Visible }).ToList(),
            };
        return def;
    }

    private static string? NullIfEmpty(string? s) => string.IsNullOrEmpty(s) ? null : s;

    private void ApplyPreview()
    {
        if (_finished) return;
        ThemeService.Preview(new DefinedTheme(Build(), builtIn: false), EditingDark);
        RefreshIssues();
        OnPropertyChanged(nameof(BgPreview));
    }

    [RelayCommand]
    private void Save()
    {
        var def = Build();
        // Même validation qu'un fichier importé : ce qui est enregistré pourra être exporté et relu tel quel.
        try { def = ThemeDefinition.Parse(def.ToFileJson()); }
        catch (FormatException ex)
        {
            Error = ex.Message;
            return;
        }
        def.Id = _editedId;
        _finished = true;
        _previewTimer.Stop();
        _settings.SaveCustomTheme(def);
        _main.Toast(Loc.T("ThemeEd.Saved", def.Name), Loc.T("ThemeEd.SavedMsg"));
        _main.GoBack();
    }

    [RelayCommand]
    private void Cancel()
    {
        Revert();
        _main.GoBack();
    }

    /// <summary>Thème en cours d'édition, pour l'export depuis l'atelier (validé comme à l'enregistrement).</summary>
    public ThemeDefinition? ExportDefinition()
    {
        try { return ThemeDefinition.Parse(Build().ToFileJson()); }
        catch (FormatException ex)
        {
            Error = ex.Message;
            return null;
        }
    }

    /// <summary>Page quittée autrement (menu, bouton Retour) : comme « Annuler », le thème d'avant revient.</summary>
    public override void OnNavigatedFrom() => Revert();
    public override void Detach() => Revert();

    private void Revert()
    {
        if (_finished) return;
        _finished = true;
        _previewTimer.Stop();
        ThemeService.Apply(_savedMode, _savedThemeId);
    }
}

/// <summary>Police proposée dans l'atelier ; Name vide = police habituelle de MilfTV.</summary>
public sealed record FontChoice(string Name, string Label)
{
    public FontFamily Family => Name.Length == 0 ? FontFamily.Default : new FontFamily(Name);
}

/// <summary>Dégradé proposé (couleurs au format de la feuille de style).</summary>
public sealed record GradientPreset(string Color1, string Color2, string Color3, double Angle)
{
    public IBrush Brush
    {
        get
        {
            var palette = Avalonia.Application.Current is { } app
                ? new[] { "Accent", "AppBg", "Surface", "TextPrimary" }.ToDictionary(k => k, k => app.TryGetResource(k + "Color", null, out var v) && v is Color c ? c : Colors.Gray)
                : new Dictionary<string, Color>();
            try
            {
                var colors = string.Join(", ", new[] { Color1, Color2, Color3 }.Where(c => c.Length > 0));
                return StyleSheet.BrushFrom($"linear-gradient({Angle.ToString(System.Globalization.CultureInfo.InvariantCulture)}deg, {colors})", palette);
            }
            catch (FormatException) { return Brushes.Gray; }
        }
    }
}

/// <summary>Entrée du menu dans l'atelier : ordre, visibilité, nom.</summary>
public sealed partial class StudioNavEntry : ObservableObject
{
    public StudioNavEntry(string key, string icon, string defaultLabel, string label, bool visible)
    {
        Key = key;
        Icon = icon;
        DefaultLabel = defaultLabel;
        _label = label;
        _visible = visible;
    }

    public string Key { get; }
    public string Icon { get; }
    public string DefaultLabel { get; }
    [ObservableProperty] private string _label;
    [ObservableProperty] private bool _visible;
    public event Action? Changed;
    partial void OnLabelChanged(string value) => Changed?.Invoke();
    partial void OnVisibleChanged(bool value) => Changed?.Invoke();
}

public sealed record CssHelpItem(string Name, string Description);
public sealed record CssSnippet(string Title, string Code);

/// <summary>Couleur proposée dans l'atelier.</summary>
public sealed record ColorSwatch(string Hex)
{
    public IBrush Brush { get; } = new SolidColorBrush(Color.Parse(Hex));
}
