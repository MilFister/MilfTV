using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MilfTV.Core;
using MilfTV.Data;
using MilfTV.Localization;
using MilfTV.Theming;

namespace MilfTV.ViewModels;

public sealed partial class WelcomeViewModel(MainViewModel main) : ViewModelBase
{
    public MainViewModel Main { get; } = main;
    public override bool KeepView => false;

    public IReadOnlyList<LanguageInfo> LanguageOptions => LanguageChoice.Options;
    public LanguageInfo SelectedLanguage
    {
        get => LanguageChoice.Current;
        set => LanguageChoice.Apply(value);
    }

    [RelayCommand] private void Add(string kind) => Main.AddSource(kind);
}

/// <summary>Tableau de bord du profil : reprises, séries en cours, « Ma liste », suggestions, chaînes (communes).</summary>
public sealed partial class HomeViewModel : ViewModelBase
{
    private readonly MainViewModel _main;
    private readonly DispatcherTimer _clock;
    private int _reloadToken;

    public HomeViewModel(MainViewModel main)
    {
        _main = main;
        Lib.CatalogChanged += Reload;
        Lib.FavoritesChanged += Reload;
        Lib.ParentalChanged += Reload;
        Lib.ProfileChanged += ReloadLayout;
        Lib.PrefsChanged += ReloadLayout;
        Lib.EpgChanged += RefreshNow;
        main.WatchChanged += Reload;
        _clock = new DispatcherTimer(TimeSpan.FromSeconds(60), DispatcherPriority.Background, (_, _) => RefreshNow());
        ThemeService.Changed += OnThemeChanged;
        BuildBlocks();
        RunReload();
    }

    public MainViewModel Main => _main;
    public Library Lib => Library.Instance;

    public ObservableCollection<WatchEntry> ContinueWatching { get; } = new();
    public ObservableCollection<SeriesProgress> SeriesInProgress { get; } = new();
    public ObservableCollection<CatalogItem> MyList { get; } = new();
    public ObservableCollection<CatalogItem> Recommended { get; } = new();
    public ObservableCollection<CatalogItem> Because1 { get; } = new();
    public ObservableCollection<CatalogItem> Because2 { get; } = new();
    public ObservableCollection<LiveChannel> FavoriteChannels { get; } = new();
    public ObservableCollection<LiveChannel> RecentChannels { get; } = new();
    public ObservableCollection<Movie> RecentMovies { get; } = new();
    public ObservableCollection<Series> RecentSeries { get; } = new();

    [ObservableProperty] private string? _because1Title;
    [ObservableProperty] private string? _because2Title;
    [ObservableProperty] private CatalogItem? _hero;
    [ObservableProperty] private string? _heroTitle;
    [ObservableProperty] private string? _heroPlot;
    [ObservableProperty] private string? _heroMeta;
    [ObservableProperty] private string? _heroImage;
    [ObservableProperty] private string? _heroBackdrop;
    [ObservableProperty] private string? _heroBadge;
    [ObservableProperty] private string _greeting = "";
    [ObservableProperty] private string? _stats;

    private ProfilePrefs Prefs => Lib.Prefs;
    private bool Shown(string row) => !Prefs.HiddenRows.Contains(row);

    public bool HasContinue => ContinueWatching.Count > 0 && Shown("continue");
    public bool HasSeriesInProgress => SeriesInProgress.Count > 0 && Shown("series");
    public bool HasMyList => MyList.Count > 0 && Shown("mylist");
    public bool HasRecommended => Recommended.Count > 0 && Shown("recommended") && Prefs.SuggestionsFromHistory;
    public bool HasBecause1 => Because1.Count > 0 && Shown("because") && Prefs.SuggestionsFromHistory;
    public bool HasBecause2 => Because2.Count > 0 && Shown("because") && Prefs.SuggestionsFromHistory;
    public bool HasFavoriteChannels => FavoriteChannels.Count > 0 && Shown("favchannels");
    public bool HasRecentChannels => RecentChannels.Count > 0 && Shown("recentchannels");
    public bool HasRecentMovies => RecentMovies.Count > 0 && Shown("recentmovies");
    public bool HasRecentSeries => RecentSeries.Count > 0 && Shown("recentseries");
    public bool HasHero => Hero is not null;

    // ───────────── Blocs de l'accueil ─────────────

    /// <summary>Blocs affichés, dans l'ordre de la disposition (lignes, puis de gauche à droite).</summary>
    public ObservableCollection<HomeBlockVm> Blocks { get; } = new();
    [ObservableProperty] private bool _isEditing;
    /// <summary>Disposition affichée (ou en cours de modification).</summary>
    private HomeLayout _layout = new();
    private HomeLayout? _editBackup;
    /// <summary>« Disposition par défaut » choisie pendant l'édition : le thème n'en gardera pas.</summary>
    private bool _resetToDefault;

    /// <summary>Disposition du thème, sinon celle qui reprend les rangées choisies par le profil.</summary>
    private HomeLayout CurrentLayout() => ThemeService.Home?.Copy() ?? HomeLayout.FromRows(Prefs.VisibleRows());

    private void BuildBlocks()
    {
        if (!IsEditing) _layout = CurrentLayout();
        _layout.Normalize();
        Blocks.Clear();
        foreach (var line in _layout.Lines())
            foreach (var block in line)
                Blocks.Add(new HomeBlockVm(this, block));
        OnPropertyChanged(nameof(AddableBlocks));
        LayoutChanged?.Invoke();
    }

    /// <summary>La disposition a changé (la vue recalcule la grille).</summary>
    public event Action? LayoutChanged;

    private void RefreshBlocks()
    {
        foreach (var b in Blocks) b.Refresh();
        LayoutChanged?.Invoke();
    }

    private void OnThemeChanged()
    {
        if (!IsEditing && !ThemeService.IsPreviewing) BuildBlocks();
    }

    partial void OnIsEditingChanged(bool value)
    {
        OnPropertyChanged(nameof(ShowEditButton));
        RefreshBlocks();
    }

    /// <summary>« Personnaliser l'accueil » : hors édition, et pas sur téléviseur (glisser-déposer impossible à la télécommande).</summary>
    public bool ShowEditButton => !IsEditing && !Platform.IsTv;

    /// <summary>Blocs qu'on peut ajouter (ceux qui ne sont pas déjà sur l'accueil).</summary>
    public IReadOnlyList<HomeBlockChoice> AddableBlocks =>
        HomeBlock.Types.Where(t => _layout.Blocks.All(b => b.Type != t)).Select(t => new HomeBlockChoice(t, HomeBlockVm.BlockName(t))).ToList();

    [RelayCommand]
    private void StartEdit()
    {
        if (IsEditing) return;
        _layout = CurrentLayout();
        _editBackup = _layout.Copy();
        _resetToDefault = false;
        IsEditing = true;
        BuildBlocks();
    }

    [RelayCommand]
    private void CancelEdit()
    {
        IsEditing = false;
        _editBackup = null;
        BuildBlocks();
    }

    /// <summary>Enregistre la disposition dans le thème (une copie personnelle si le thème est intégré).</summary>
    [RelayCommand]
    private void SaveEdit()
    {
        var wasCustom = ThemeService.Current is DefinedTheme { IsCustom: true };
        var def = ThemeLibrary.EnsureCustom();
        def.Home = _resetToDefault ? null : _layout.Copy();
        ThemeLibrary.Save(def);
        IsEditing = false;
        _editBackup = null;
        ThemeService.Apply(ThemeService.CurrentMode, def.Id);
        BuildBlocks();
        _main.Toast(Loc.T("HomeEdit.Saved"), wasCustom ? Loc.T("HomeEdit.SavedMsg", def.Name) : Loc.T("HomeEdit.SavedCopyMsg", def.Name));
    }

    [RelayCommand]
    private void ResetLayout()
    {
        _layout = HomeLayout.FromRows(Prefs.VisibleRows());
        _resetToDefault = true;
        BuildBlocks();
    }

    [RelayCommand]
    private void AddBlock(string type)
    {
        if (!HomeBlock.Types.Contains(type) || _layout.Blocks.Any(b => b.Type == type)) return;
        var line = _layout.Blocks.Count == 0 ? 0 : _layout.Blocks.Max(b => b.Line) + 1;
        _layout.Blocks.Add(new HomeBlock { Type = type, Line = line });
        _resetToDefault = false;
        BuildBlocks();
    }

    [RelayCommand]
    private void RemoveBlock(HomeBlockVm vm)
    {
        _layout.Blocks.Remove(vm.Block);
        _resetToDefault = false;
        BuildBlocks();
    }

    [RelayCommand]
    private void OpenBlockOptions(HomeBlockVm vm) => _main.ShowDialog(new HomeBlockOptionsViewModel(_main, vm.Block, () =>
    {
        _resetToDefault = false;
        BuildBlocks();
    }));

    /// <summary>Glisser-déposer : le bloc rejoint une ligne existante (à la position donnée) ou une nouvelle ligne
    /// insérée avant la ligne <paramref name="line"/>. Une ligne trop pleine partage ses 12 colonnes.</summary>
    public void MoveBlock(HomeBlock block, int line, int index, bool newLine)
    {
        var lines = _layout.Lines();
        foreach (var l in lines) l.Remove(block);
        if (newLine)
        {
            var at = Math.Clamp(line, 0, lines.Count);
            lines.Insert(at, new List<HomeBlock> { block });
        }
        else
        {
            var target = lines.ElementAtOrDefault(line) ?? (lines.Count > 0 ? lines[^1] : null);
            if (target is null) lines.Add(new List<HomeBlock> { block });
            else
            {
                target.Insert(Math.Clamp(index, 0, target.Count), block);
                if (target.Count > 12 / HomeBlock.MinSpan)
                {
                    // Trop de blocs pour une ligne : le bloc déplacé passe sur sa propre ligne.
                    target.Remove(block);
                    lines.Insert(lines.IndexOf(target) + 1, new List<HomeBlock> { block });
                }
                else if (target.Sum(b => b.Span) > 12)
                {
                    var share = 12 / target.Count;
                    foreach (var b in target) b.Span = share;
                    target[^1].Span += 12 - share * target.Count;
                }
            }
        }
        _layout.Blocks.Clear();
        var n = 0;
        foreach (var l in lines.Where(l => l.Count > 0))
        {
            foreach (var b in l) { b.Line = n; _layout.Blocks.Add(b); }
            n++;
        }
        _resetToDefault = false;
        BuildBlocks();
    }

    /// <summary>Largeur maximale d'un bloc : les colonnes laissées libres par les autres blocs de sa ligne.</summary>
    public int MaxSpan(HomeBlock block) => 12 - _layout.Blocks.Where(b => b.Line == block.Line && b != block).Sum(b => b.Span);

    /// <summary>Redimensionnement (bord droit du bloc), en direct pendant le glissement.</summary>
    public void ResizeBlock(HomeBlock block, int span)
    {
        var value = Math.Clamp(span, HomeBlock.MinSpan, Math.Max(HomeBlock.MinSpan, MaxSpan(block)));
        if (value == block.Span) return;
        block.Span = value;
        _resetToDefault = false;
        Blocks.FirstOrDefault(b => b.Block == block)?.NotifySpan();
        LayoutChanged?.Invoke();
    }

    public override void OnNavigatedTo()
    {
        UpdateGreeting();
        RefreshNow();
        _clock.Start();
    }

    public override void OnNavigatedFrom() => _clock.Stop();

    private void UpdateGreeting()
    {
        var g = DateTime.Now.Hour switch { < 5 => Loc.T("Home.Night"), < 12 => Loc.T("Home.Morning"), < 18 => Loc.T("Home.Afternoon"), _ => Loc.T("Home.Evening") };
        Greeting = Lib.Profile is { } p ? Loc.T("Home.GreetingName", g, p.Name) : g;
    }

    private bool _layoutDirty;
    private DispatcherTimer? _reloadDelay;

    /// <summary>Profil ou préférences changés : la disposition (rangées visibles) peut changer aussi.</summary>
    private void ReloadLayout()
    {
        _layoutDirty = true;
        Reload();
    }

    /// <summary>Plusieurs événements à la suite (changement de profil : profil, contrôle parental, favoris…) : un seul
    /// rechargement, 150 ms après le dernier.</summary>
    private void Reload()
    {
        _reloadDelay ??= new DispatcherTimer(TimeSpan.FromMilliseconds(150), DispatcherPriority.Background, (_, _) =>
        {
            _reloadDelay!.Stop();
            RunReload();
        });
        _reloadDelay.Stop();
        _reloadDelay.Start();
    }

    private async void RunReload()
    {
        try { await ReloadCoreAsync(); }
        catch (Exception ex) { Log.Error("Accueil", ex); }
    }

    public override void Detach()
    {
        _clock.Stop();
        Lib.CatalogChanged -= Reload;
        Lib.FavoritesChanged -= Reload;
        Lib.ParentalChanged -= Reload;
        Lib.ProfileChanged -= ReloadLayout;
        Lib.PrefsChanged -= ReloadLayout;
        _reloadDelay?.Stop();
        Lib.EpgChanged -= RefreshNow;
        _main.WatchChanged -= Reload;
        ThemeService.Changed -= OnThemeChanged;
    }

    private async Task ReloadCoreAsync()
    {
        var token = ++_reloadToken;
        // Disposition reconstruite seulement si elle a pu changer (profil, préférences) : sinon chaque favori ou fermeture
        // du lecteur recréait tous les blocs, rangées et affiches de l'accueil.
        if (!IsEditing && _layoutDirty)
        {
            _layoutDirty = false;
            BuildBlocks();
        }
        var c = Lib.Catalog;
        var src = Lib.Source;
        UpdateGreeting();
        if (c is null || src is null)
        {
            Clear();
            Hero = null;
            NotifyAll();
            RefreshBlocks();
            return;
        }

        // Calculs (suggestions sur tout le catalogue) en arrière-plan.
        var data = await Task.Run(() =>
        {
            var useHistory = Lib.Prefs.SuggestionsFromHistory;
            var seeds = useHistory ? Lib.GetWatchedItems(10).Take(2).ToList() : new List<CatalogItem>();
            return new
            {
                Continue = Lib.GetContinueWatching(20).Where(w => !IsHiddenEntry(c, w)).ToList(),
                Series = Lib.GetSeriesInProgress(30).Where(sp => !sp.Series.IsWatched).Take(20).ToList(),
                MyList = Lib.GetWatchlistItems().Take(30).ToList(),
                Recommended = useHistory ? Lib.Recommend(24) : new List<CatalogItem>(),
                Seeds = seeds,
                Because = seeds.Select(s => Lib.Recommend(18, s)).ToList(),
                FavChannels = c.Channels.Where(x => x.IsFavorite && !Lib.IsHidden(x)).Take(40).ToList(),
                Recent = UserDataStore.GetRecentChannels(src.Id, 16)
                    .Select(w => c.ChannelById.GetValueOrDefault(w.ItemId)).Where(ch => ch is not null && !Lib.IsHidden(ch)).Cast<LiveChannel>().ToList(),
                RecentMovies = c.Movies.Where(x => !Lib.IsHidden(x)).OrderByDescending(x => x.Added).Take(30).ToList(),
                RecentSeries = c.Series.Where(x => !Lib.IsHidden(x)).OrderByDescending(x => x.Added).Take(30).ToList(),
            };
        });
        if (token != _reloadToken) return;
        using var filling = Perf.Measure("Accueil : remplissage des rangées");

        Fill(ContinueWatching, data.Continue);
        Fill(SeriesInProgress, data.Series);
        Fill(MyList, data.MyList);
        Fill(Recommended, data.Recommended);
        Fill(FavoriteChannels, data.FavChannels);
        Fill(RecentChannels, data.Recent);
        Fill(RecentMovies, data.RecentMovies);
        Fill(RecentSeries, data.RecentSeries);
        Fill(Because1, data.Because.ElementAtOrDefault(0) ?? new());
        Fill(Because2, data.Because.ElementAtOrDefault(1) ?? new());
        Because1Title = data.Seeds.Count > 0 ? Loc.T("Home.BecauseYouWatched", TextNorm.SplitYear(data.Seeds[0].Name).Title) : null;
        Because2Title = data.Seeds.Count > 1 ? Loc.T("Home.BecauseYouWatched", TextNorm.SplitYear(data.Seeds[1].Name).Title) : null;
        Stats = Loc.T("Home.Stats", c.Channels.Count, c.Movies.Count, c.Series.Count);
        PickHero(c, data.Recommended);
        RefreshNow();
        NotifyAll();
        RefreshBlocks();
    }

    private bool IsHiddenEntry(Catalog c, WatchEntry w) => w.Kind switch
    {
        ContentKind.Movie => c.MovieById.TryGetValue(w.ItemId, out var m) && Lib.IsHidden(m),
        ContentKind.Episode => w.ParentId is not null && c.SeriesById.TryGetValue(w.ParentId, out var s) && Lib.IsHidden(s),
        _ => false
    };

    private static void Fill<T>(ObservableCollection<T> target, IEnumerable<T> items)
    {
        target.Clear();
        foreach (var i in items) target.Add(i);
    }

    private void Clear()
    {
        ContinueWatching.Clear(); SeriesInProgress.Clear(); MyList.Clear(); Recommended.Clear();
        Because1.Clear(); Because2.Clear(); FavoriteChannels.Clear(); RecentChannels.Clear();
        RecentMovies.Clear(); RecentSeries.Clear();
    }

    private void RefreshNow()
    {
        var list = FavoriteChannels.Concat(RecentChannels).Distinct().ToList();
        if (list.Count > 0) Lib.UpdateNowNext(list, this);
    }

    /// <summary>Mise en avant : une suggestion pour le profil, sinon une nouveauté.</summary>
    private void PickHero(Catalog c, List<CatalogItem> recommended)
    {
        if (Hero is not null && (recommended.Contains(Hero) || c.MovieById.ContainsKey(Hero.Id) && !Lib.IsHidden(Hero))) return;
        var pick = recommended.Where(r => !string.IsNullOrEmpty(r.ImageUrl)).Take(6).ToList();
        CatalogItem? item;
        if (pick.Count > 0)
        {
            item = pick[Random.Shared.Next(pick.Count)];
            HeroBadge = Loc.T("Home.ForYou");
        }
        else
        {
            var pool = c.Movies.Where(m => !Lib.IsHidden(m) && !string.IsNullOrEmpty(m.ImageUrl)).OrderByDescending(m => m.Added).Take(40).ToList();
            item = pool.Count > 0 ? pool[Random.Shared.Next(pool.Count)] : null;
            HeroBadge = Loc.T("Ui.Nouveaute");
        }
        if (item is null) { Hero = null; return; }
        Hero = item;
        var (title, _) = TextNorm.SplitYear(item.Name);
        HeroTitle = title;
        var (year, genre, rating, plot) = item switch
        {
            Movie m => (m.YearText, m.Genre, m.RatingText, m.Plot),
            Series s => (s.YearText, s.Genre, s.RatingText, s.Plot),
            _ => (null, null, null, null)
        };
        HeroPlot = plot;
        HeroMeta = string.Join("  ·  ", new[] { year, genre, rating is { } r ? "★ " + r : null }.Where(x => !string.IsNullOrEmpty(x)));
        HeroImage = item.ImageUrl;
        HeroBackdrop = item is Series sr ? sr.Backdrop : null;
        _ = EnrichHeroAsync(item);
    }

    private async Task EnrichHeroAsync(CatalogItem item)
    {
        try
        {
            MediaDetails? details = null;
            if (Lib.Tmdb.IsConfigured)
            {
                details = item switch
                {
                    Movie m => await Lib.Tmdb.GetMovieAsync(m.TmdbId, m.Name, m.Year, CancellationToken.None),
                    Series s => await Lib.Tmdb.GetSeriesAsync(s.TmdbId, s.Name, s.Year, CancellationToken.None),
                    _ => null
                };
            }
            else if (item is Movie mv && Lib.Provider is { } p)
            {
                details = await p.GetMovieDetailsAsync(mv, CancellationToken.None);
            }
            if (Hero != item || details is null) return;
            HeroBackdrop = details.BackdropUrl ?? HeroBackdrop;
            HeroPlot = details.Plot ?? HeroPlot;
            if (Lib.Tmdb.IsConfigured && !string.IsNullOrEmpty(details.Title)) HeroTitle = details.Title;
            var meta = new List<string?>
            {
                details.Year?.ToString(),
                details.Genres.Count > 0 ? string.Join(", ", details.Genres.Take(2)) : null,
                details.RuntimeMinutes is > 0 ? TextNorm.Duration(details.RuntimeMinutes.Value * 60) : null,
                details.Rating is > 0 ? "★ " + details.Rating.Value.ToString("0.0", Loc.Culture) : null,
            };
            var joined = string.Join("  ·  ", meta.Where(x => !string.IsNullOrEmpty(x)));
            if (joined.Length > 0) HeroMeta = joined;
        }
        catch (Exception ex)
        {
            Log.Warn("Mise en avant : " + ex.Message);
        }
    }

    private void NotifyAll()
    {
        foreach (var n in new[] { nameof(HasContinue), nameof(HasSeriesInProgress), nameof(HasMyList), nameof(HasRecommended),
                     nameof(HasBecause1), nameof(HasBecause2), nameof(HasFavoriteChannels), nameof(HasRecentChannels),
                     nameof(HasRecentMovies), nameof(HasRecentSeries), nameof(HasHero) })
            OnPropertyChanged(n);
    }

    partial void OnHeroChanged(CatalogItem? value)
    {
        OnPropertyChanged(nameof(HasHero));
        foreach (var b in Blocks.Where(b => b.Type == "hero")) b.Refresh();
    }

    [RelayCommand] private Task ResumeAsync(WatchEntry e) => _main.ResumeAsync(e);

    /// <summary>Clic sur une vignette d'une rangée : reprise, chaîne, série en cours ou fiche.</summary>
    [RelayCommand]
    private async Task OpenCardAsync(HomeCard card)
    {
        switch (card.Item)
        {
            case WatchEntry w: await _main.ResumeAsync(w); break;
            case LiveChannel ch: await _main.PlayChannelAsync(ch, card.Block.Cards.Select(c => c.Channel).Where(x => x is not null).Cast<LiveChannel>().ToList()); break;
            case SeriesProgress sp: _main.OpenDetails(sp.Series); break;
            case CatalogItem item: _main.OpenDetails(item); break;
        }
    }
    [RelayCommand] private Task PlayChannelAsync(LiveChannel ch) => _main.PlayChannelAsync(ch, FavoriteChannels.Contains(ch) ? FavoriteChannels : null);
    [RelayCommand] private void Open(CatalogItem item) => _main.OpenDetails(item);
    [RelayCommand] private void OpenSeries(SeriesProgress sp) => _main.OpenDetails(sp.Series);
    [RelayCommand] private void Go(string key) => _main.Navigate(key);

    [RelayCommand]
    private async Task PlayHeroAsync()
    {
        if (Hero is Movie m) await _main.PlayMovieAsync(m);
        else if (Hero is not null) _main.OpenDetails(Hero);
    }

    [RelayCommand]
    private void OpenHero()
    {
        if (Hero is not null) _main.OpenDetails(Hero);
    }

    [RelayCommand]
    private void RemoveContinue(WatchEntry e)
    {
        Lib.RemoveWatch(e.Key);
        ContinueWatching.Remove(e);
        OnPropertyChanged(nameof(HasContinue));
        RefreshBlocks();
    }
}

/// <summary>Bloc proposé dans la liste « Ajouter un bloc ».</summary>
public sealed record HomeBlockChoice(string Type, string Name);
