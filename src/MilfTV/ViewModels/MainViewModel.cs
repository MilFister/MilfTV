using System.Collections.ObjectModel;
using MilfTV.Localization;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MilfTV.Core;
using MilfTV.Data;
using MilfTV.Theming;

namespace MilfTV.ViewModels;

public sealed partial class NavItem : ObservableObject
{
    public required string Key { get; init; }
    public required string Label { get; init; }
    public required string Icon { get; init; }
    [ObservableProperty] private bool _isActive;
    [ObservableProperty] private string? _badge;
    /// <summary>Info-bulle (menu en icônes seules : le nom de l'entrée).</summary>
    public string? Tip { get; init; }
}

public sealed partial class ToastItem : ObservableObject
{
    public required string Title { get; init; }
    public string? Message { get; init; }
    public bool IsError { get; init; }
    /// <summary>Bouton facultatif sous le message (ex. « Voir les nouveautés »).</summary>
    public string? ActionText { get; init; }
    public Action? Action { get; init; }
}

public sealed partial class MainViewModel : ViewModelBase
{
    public Library Lib => Library.Instance;
    public PlayerViewModel Player { get; }
    /// <summary>Diffusion vers un Chromecast ou un téléviseur DLNA.</summary>
    public CastViewModel Cast { get; }
    public Recording.RecordingService Recorder { get; }

    public ObservableCollection<NavItem> NavItems { get; } = new();

    private static NavItem[] CreateNav() => new[]
    {
        new NavItem { Key = "home", Label = Loc.T("Nav.Home"), Icon = Icons.Home },
        new NavItem { Key = "live", Label = Loc.T("Nav.Live"), Icon = Icons.Tv },
        new NavItem { Key = "guide", Label = Loc.T("Nav.Guide"), Icon = Icons.Guide },
        new NavItem { Key = "movies", Label = Loc.T("Nav.Movies"), Icon = Icons.Movie },
        new NavItem { Key = "series", Label = Loc.T("Nav.Series"), Icon = Icons.Series },
        new NavItem { Key = "favorites", Label = Loc.T("Nav.MyList"), Icon = Icons.Heart },
        new NavItem { Key = "recordings", Label = Loc.T("Nav.Recordings"), Icon = Icons.Record },
    };

    /// <summary>Menu : entrées habituelles, mises dans l'ordre du thème, renommées ou masquées par lui.</summary>
    private void BuildNav()
    {
        var nav = ThemeService.Nav;
        NavPosition = nav?.Position is "rail" or "top" ? nav.Position : "left";
        var rail = NavPosition == "rail";
        var items = CreateNav().ToList();
        if (nav is { Items.Count: > 0 })
        {
            int Rank(NavItem n) => nav.Items.FindIndex(i => i.Key == n.Key) is var k and >= 0 ? k : 100 + items.IndexOf(n);
            items = items.OrderBy(Rank).ToList();
        }
        NavItems.Clear();
        foreach (var n in items)
        {
            var custom = nav?.Items.FirstOrDefault(i => i.Key == n.Key);
            if (custom?.Hidden == true) continue;
            var label = string.IsNullOrWhiteSpace(custom?.Label) ? n.Label : custom.Label.Trim();
            NavItems.Add(new NavItem { Key = n.Key, Label = label, Icon = n.Icon, Tip = rail ? label : null, IsActive = n.Key == ActiveNav });
        }
        // Téléphone : les 4 premières entrées dans la barre du bas, les autres dans « Plus ».
        BottomNavItems.Clear();
        // Sans menu choisi par le thème : la barre habituelle (Accueil, Direct, Films, Séries ; le guide est dans « Plus »).
        var bottom = nav is { Items.Count: > 0 }
            ? NavItems.Take(4).ToList()
            : NavItems.Where(n => n.Key is "home" or "live" or "movies" or "series").ToList();
        foreach (var n in bottom) BottomNavItems.Add(n);
        MoreNavItems = NavItems.Where(n => !bottom.Contains(n)).ToList();
        MoreItem = new NavItem { Key = "more", Label = Loc.T("Mobile.More"), Icon = "" };
        BottomNavItems.Add(MoreItem);
        UpdateMoreActive();
        _navSignature = NavSignature();
        OnPropertyChanged(nameof(RailThemeTip));
        OnPropertyChanged(nameof(RailSettingsTip));
        OnPropertyChanged(nameof(RailProfileTip));
    }

    /// <summary>Barre du bas du téléphone : premières entrées du menu, puis « Plus ».</summary>
    public ObservableCollection<NavItem> BottomNavItems { get; } = new();
    /// <summary>Entrées du menu qui ne tiennent pas dans la barre du bas (menu « Plus »).</summary>
    public IReadOnlyList<NavItem> MoreNavItems { get; private set; } = Array.Empty<NavItem>();
    public NavItem MoreItem { get; private set; } = new() { Key = "more", Label = "", Icon = "" };

    private void UpdateMoreActive() =>
        MoreItem.IsActive = ActiveNav == "settings" || MoreNavItems.Any(n => n.Key == ActiveNav);

    private string? _navSignature;
    private static string NavSignature() => ThemeService.Nav is { } n
        ? n.Position + "|" + string.Join(";", n.Items.Select(i => $"{i.Key}:{i.Hidden}:{i.Label}")) : "";

    /// <summary>Position du menu choisie par le thème : left, rail (icônes seules) ou top.</summary>
    [ObservableProperty] private string _navPosition = "left";
    public string? RailThemeTip => NavPosition == "rail" ? Loc.T(IsDark ? "Theme.Light" : "Theme.Dark") : null;
    public string? RailSettingsTip => NavPosition == "rail" ? Loc.T("Ui.Parametres") : null;
    public string? RailProfileTip => NavPosition == "rail" ? Lib.Profile?.Name : null;

    private void OnThemeChangedForNav()
    {
        IsDark = ThemeService.IsDark;
        OnPropertyChanged(nameof(RailThemeTip));
        if (NavSignature() != _navSignature) BuildNav();
    }

    /// <summary>Page encore accessible (page affichée, page principale en cache ou dans l'historique) :
    /// l'hôte des pages (Controls/PageHost) garde sa vue, masquée, pour la réafficher sans la reconstruire.</summary>
    public bool IsPageAlive(object page) =>
        page == CurrentPage || page is ViewModelBase vm && (_pages.ContainsValue(vm) || _back.Contains(vm));

    /// <summary>Changement de langue : menu et pages reconstruits (les textes XAML se mettent à jour seuls).</summary>
    /// <summary>Vide le cache des pages ; chacune se désabonne (sinon elles continuent de réagir en arrière-plan).</summary>
    private void DropPages()
    {
        var old = _pages.Values.Concat(_back).Append(CurrentPage).Where(p => p is not null).Distinct().ToList();
        _pages.Clear();
        _back.Clear();
        foreach (var p in old) p!.Detach();
    }

    /// <summary>Source active dans la barre latérale (texte d'invitation traduit quand il n'y en a pas).</summary>
    public string SourceTitle => Lib.Source?.Name ?? Loc.T("Source.NoneShort");
    public string SourceSubtitle => Lib.Source?.KindLabel ?? Loc.T("Source.AddShort");

    private void RefreshSourceTexts()
    {
        OnPropertyChanged(nameof(SourceTitle));
        OnPropertyChanged(nameof(SourceSubtitle));
    }

    private void OnLanguageChanged()
    {
        BuildNav();
        RefreshSourceTexts();
        // Sidebar : type de source (« Codes Xtream »…) recalculé dans la nouvelle langue.
        OnPropertyChanged(nameof(Lib));
        Player.RefreshTexts();
        OnPropertyChanged(nameof(IsDark));
        // Changement de profil en cours : il reconstruit lui-même ses pages (évite une page jetable et un code PIN parasite).
        if (_profileSwitching) return;
        DropPages();
        if (CurrentPage is WelcomeViewModel) SetPage(new WelcomeViewModel(this), clearStack: true);
        else Navigate(ActiveNav);
    }

    public ObservableCollection<SourceConfig> Sources { get; } = new();
    public ObservableCollection<ToastItem> Toasts { get; } = new();

    [ObservableProperty] private ViewModelBase? _currentPage;
    [ObservableProperty] private bool _canGoBack;
    [ObservableProperty] private ViewModelBase? _dialog;
    [ObservableProperty] private bool _isFullscreen;
    [ObservableProperty] private string _searchText = "";
    [ObservableProperty] private SearchResults? _quickResults;
    [ObservableProperty] private bool _isSearchOpen;
    [ObservableProperty] private bool _isDark = ThemeService.IsDark;
    [ObservableProperty] private bool _isSourceMenuOpen;
    [ObservableProperty] private string _activeNav = "home";

    private readonly Dictionary<string, ViewModelBase> _pages = new();
    private readonly Stack<ViewModelBase> _back = new();
    private DispatcherTimer? _searchTimer;
    private TaskCompletionSource<bool>? _pinTcs;

    public static MainViewModel? Current { get; private set; }

    private bool _remoteRestartAnnounced;

    public MainViewModel()
    {
        Current = this;
        BuildNav();
        Loc.LanguageChanged += OnLanguageChanged;
        Player = new PlayerViewModel(this);
        Cast = new CastViewModel(this);
        Recorder = new Recording.RecordingService(this);

        ThemeService.Changed += OnThemeChangedForNav;
        Core.RemoteConfig.RemoteConfigService.RemoteSettingsChanged += () => Dispatcher.UIThread.Post(() =>
        {
            if (_remoteRestartAnnounced) return;
            _remoteRestartAnnounced = true;
            Toast(Loc.T("Remote.ChangedTitle"), Loc.T("Remote.ChangedMsg"), Loc.T("Remote.Restart"), RestartForRestore);
        });
        // Mots de passe enregistrés illisibles (clé de chiffrement de l'appareil perdue) : l'utilisateur est prévenu.
        Secret.UnreadableFound += () => Dispatcher.UIThread.Post(WarnUnreadableSecrets);
        if (Secret.HasUnreadable) Dispatcher.UIThread.Post(WarnUnreadableSecrets);
        // Session précédente arrêtée par une erreur inattendue : proposition de la signaler (journal lu hors interface).
        _ = Task.Run(ReportLog.PreviousSessionCrash).ContinueWith(t =>
        {
            if (t.IsCompletedSuccessfully && t.Result is { } crash) Dispatcher.UIThread.Post(() => OfferCrashReport(crash));
        }, TaskScheduler.Default);
        // Historique, listes, favoris venus d'un autre appareil : relus tout de suite (pas besoin de redémarrer).
        Core.RemoteConfig.RemoteConfigService.SharedDataChanged += () => Dispatcher.UIThread.Post(async () =>
        {
            try
            {
                await Lib.ReloadUserDataAsync();
                OnWatchChanged();
            }
            catch (Exception ex) { Log.Warn("Données partagées : relecture impossible : " + ex.Message); }
        });
        Lib.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(Library.Source)) RefreshSourceTexts();
            if (e.PropertyName == nameof(Library.Error) && Lib.Error is { } err && Lib.Catalog is not null)
                Toast(Loc.T("Toast.CatalogUpdate"), err, true);
        };

        try { Player.InitializeEngine(); }
        catch (Exception ex)
        {
            Log.Error("Moteur de lecture", ex);
            Dispatcher.UIThread.Post(() => Toast(Loc.T("Toast.EngineUnavailable"), Loc.T("Player.EngineMissing"), true));
        }

        CleanTimeshiftCache();
        StartWithProfiles();
        Recorder.Start();
        DevScript.TryRun(this);
    }

    private static void CleanTimeshiftCache()
    {
        try
        {
            foreach (var f in Directory.EnumerateFiles(AppPaths.PlayerCache))
                try { File.Delete(f); } catch { /* en cours d'utilisation */ }
        }
        catch { /* ignoré */ }
    }

    // ───────────── Navigation ─────────────

    [RelayCommand]
    public void Navigate(string key)
    {
        IsSearchOpen = false;
        if (Lib.Source is null && !SettingsStore.SourcesFor(Lib.Profile).Any() && key != "settings")
        {
            SetPage(new WelcomeViewModel(this), clearStack: true);
            return;
        }
        if (key == "settings" && (SettingsStore.Current.ProtectSettings || Lib.IsKidProfile) && SettingsStore.Current.HasPin && !Lib.ParentalUnlocked)
        {
            _ = NavigateProtectedAsync();
            return;
        }
        if (!_pages.TryGetValue(key, out var page))
        {
            using var creating = Perf.Measure("Création de la page " + key);
            page = key switch
            {
                "home" => new HomeViewModel(this),
                "live" => new LiveViewModel(this),
                "guide" => new GuideViewModel(this),
                "movies" => new VodBrowserViewModel(this, ContentKind.Movie),
                "series" => new VodBrowserViewModel(this, ContentKind.Series),
                "favorites" => new FavoritesViewModel(this),
                "recordings" => new RecordingsViewModel(this),
                "settings" => new SettingsViewModel(this),
                _ => new HomeViewModel(this)
            };
            _pages[key] = page;
        }
        ActiveNav = key;
        foreach (var n in NavItems) n.IsActive = n.Key == key;
        UpdateMoreActive();
        SetPage(page, clearStack: true);
    }

    /// <summary>Reconstruit la page Paramètres (libellés traduits) en restant sur la même section.</summary>
    public void ReopenSettings(SettingsViewModel old, string section)
    {
        if (_pages.TryGetValue("settings", out var p) && p == old) _pages.Remove("settings");
        // La page a peut-être déjà été reconstruite par OnLanguageChanged : on y rouvre la même section.
        if (CurrentPage == old) Navigate("settings"); // SetPage détache l'ancienne page (retirée du cache)
        else if (!_pages.ContainsValue(old) && !_back.Contains(old)) old.Detach();
        if (CurrentPage is SettingsViewModel s && s != old) s.SelectSectionCommand.Execute(section);
    }

    private async Task NavigateProtectedAsync()
    {
        if (await RequestPinAsync(forContent: false)) Navigate("settings");
    }

    /// <summary>Ouvre une page de détail (pile de retour).</summary>
    public void Push(ViewModelBase page)
    {
        IsSearchOpen = false;
        if (CurrentPage is not null) _back.Push(CurrentPage);
        SetPage(page, clearStack: false);
    }

    private void SetPage(ViewModelBase page, bool clearStack)
    {
        if (clearStack)
        {
            // Pages de l'historique qui ne sont pas en cache (liste ouverte depuis la recherche…) : abandonnées.
            foreach (var p in _back.Where(p => !_pages.ContainsValue(p) && p != page)) p.Detach();
            _back.Clear();
        }
        CurrentPage?.OnNavigatedFrom();
        var leaving = CurrentPage;
        using (Perf.Measure("Page affichée : " + page.GetType().Name)) CurrentPage = page;
        // Page quittée par le menu, hors cache et hors historique (liste ouverte depuis la recherche, fiche…) : abandonnée.
        // Sans cela elle restait abonnée aux événements du catalogue et refaisait son travail à chaque mise à jour.
        if (clearStack && leaving is not null && leaving != page && !_pages.ContainsValue(leaving)) leaving.Detach();
        CanGoBack = _back.Count > 0;
        using (Perf.Measure("OnNavigatedTo : " + page.GetType().Name)) page.OnNavigatedTo();
    }

    [RelayCommand]
    public void GoBack()
    {
        if (Player.IsFullView)
        {
            if (IsFullscreen) { IsFullscreen = false; return; }
            Player.Leave();
            return;
        }
        if (Dialog is not null) { CloseDialog(); return; }
        if (IsSearchOpen) { IsSearchOpen = false; return; }
        if (_back.Count == 0) return;
        CurrentPage?.OnNavigatedFrom();
        var left = CurrentPage;
        CurrentPage = _back.Pop();
        if (left is not null && !_pages.ContainsValue(left) && !_back.Contains(left)) left.Detach();
        CanGoBack = _back.Count > 0;
        CurrentPage.OnNavigatedTo();
    }

    public void OpenDetails(CatalogItem item)
    {
        switch (item)
        {
            case Movie m: using (Perf.Measure("Création de la fiche film")) Push(new MovieDetailViewModel(this, m)); break;
            case Series s: Push(new SeriesDetailViewModel(this, s)); break;
            case LiveChannel ch: _ = PlayChannelAsync(ch, null); break;
        }
    }

    // ───────────── Lecture ─────────────

    public async Task PlayChannelAsync(LiveChannel ch, IEnumerable<LiveChannel>? zapList)
    {
        if (Lib.IsHidden(ch) && !await RequestPinAsync()) return;
        // Diffusion en cours : la chaîne part sur l'appareil.
        if (Cast.IsActive) { await Cast.PlayAsync(ch); return; }
        if (zapList is null && Lib.Catalog is { } c)
            zapList = c.Channels.Where(x => x.CategoryId == ch.CategoryId && !Lib.IsHidden(x));
        Player.IsMini = false; // lancer une lecture depuis l'application rouvre le lecteur complet
        await Player.PlayChannelAsync(ch, zapList);
    }

    public async Task PlayMovieAsync(Movie m, bool fromStart = false)
    {
        if (Lib.IsHidden(m) && !await RequestPinAsync()) return;
        if (Cast.IsActive) { await Cast.PlayAsync(m, fromStart: fromStart); return; }
        Player.IsMini = false;
        await Player.PlayMovieAsync(m, fromStart);
    }

    public void OnPlayerOpened() => IsSearchOpen = false;

    public void OnPlayerClosed()
    {
        IsFullscreen = false;
        OnWatchChanged();
    }

    /// <summary>Signaler un problème ou proposer une idée sur GitHub (description éventuellement pré-remplie).</summary>
    public void ShowReport(ReportKind kind = ReportKind.Problem, string? description = null) =>
        ShowDialog(new ReportProblemViewModel(this, kind, description));

    /// <summary>Après un arrêt sur erreur : notification avec « Signaler », une fois l'interface affichée.</summary>
    private void OfferCrashReport(string crash) =>
        DispatcherTimer.RunOnce(() => Toast(Loc.T("Report.CrashTitle"), Loc.T("Report.CrashMessage"), Loc.T("Report.Report"),
            () => ShowReport(ReportKind.Problem, Loc.T("Report.CrashDescription", crash))), TimeSpan.FromSeconds(3));

    private bool _unreadableWarned;

    private void WarnUnreadableSecrets()
    {
        if (_unreadableWarned) return;
        _unreadableWarned = true;
        Toast(Loc.T("Secret.UnreadableTitle"), Loc.T("Secret.UnreadableMsg"), true);
    }

    public event Action? WatchChanged;
    public event Action? RecordingsChanged;
    public void OnWatchChanged() => WatchChanged?.Invoke();
    public void OnRecordingsChanged() => RecordingsChanged?.Invoke();

    [RelayCommand]
    private void ToggleFullscreen() => IsFullscreen = !IsFullscreen;

    // ───────────── Recherche ─────────────

    partial void OnSearchTextChanged(string value)
    {
        _searchTimer?.Stop();
        if (string.IsNullOrWhiteSpace(value))
        {
            QuickResults = null;
            IsSearchOpen = false;
            return;
        }
        _searchTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(180), DispatcherPriority.Background, async (s, _) =>
        {
            ((DispatcherTimer)s!).Stop();
            var q = SearchText;
            var res = await Task.Run(() => Lib.Search(q, 30));
            if (q != SearchText) return;
            QuickResults = res;
            IsSearchOpen = true;
        });
        _searchTimer.Start();
    }

    [RelayCommand]
    private void ShowAllResults()
    {
        if (string.IsNullOrWhiteSpace(SearchText)) return;
        IsSearchOpen = false;
        Push(new SearchViewModel(this, SearchText));
    }

    [RelayCommand]
    private void ClearSearch()
    {
        SearchText = "";
        IsSearchOpen = false;
    }

    [RelayCommand]
    private void OpenSearchResult(object? item)
    {
        IsSearchOpen = false;
        switch (item)
        {
            case LiveChannel ch: _ = PlayChannelAsync(ch, null); break;
            case CatalogItem ci: OpenDetails(ci); break;
            case ProgramHit ph:
                if (ph.IsLive) _ = PlayChannelAsync(ph.Channel, null);
                else Push(new LiveViewModel(this, ph.Channel));
                break;
        }
    }

    // ───────────── Sources ─────────────

    [RelayCommand(AllowConcurrentExecutions = true)]
    private async Task SwitchSourceAsync(SourceConfig src)
    {
        IsSourceMenuOpen = false;
        if (src.Id == Lib.Source?.Id) return;
        Player.Close();
        DropPages();
        Navigate("home");
        await Lib.ActivateAsync(src);
    }

    [RelayCommand]
    public void AddSource(string? kind)
    {
        IsSourceMenuOpen = false;
        var k = kind switch { "m3u" => SourceKind.M3u, "stalker" => SourceKind.Stalker, _ => SourceKind.Xtream };
        ShowDialog(new SourceEditorViewModel(this, null, k));
    }

    public void EditSource(SourceConfig src)
    {
        if (!SettingsStore.CanEdit(src, Lib.Profile))
        {
            Toast(Loc.T("Source.ReadOnly"), Loc.T("Source.ReadOnlyMsg", OwnerName(src)), true);
            return;
        }
        ShowDialog(new SourceEditorViewModel(this, src, src.Kind));
    }

    public static string OwnerName(SourceConfig src) =>
        SettingsStore.Current.Profiles.FirstOrDefault(p => p.Id == src.OwnerProfileId)?.Name ?? "?";

    public async Task SaveSourceAsync(SourceConfig src, bool isNew)
    {
        var list = SettingsStore.Current.Sources;
        if (isNew || src.OwnerProfileId is null) src.OwnerProfileId ??= Lib.Profile?.Id;
        var idx = list.FindIndex(s => s.Id == src.Id);
        if (idx >= 0) list[idx] = src; else list.Add(src);
        SettingsStore.Save();
        RefreshSources();
        CloseDialog();

        if (isNew || src.Id == Lib.Source?.Id || Lib.Source is null)
        {
            Player.Close();
            DropPages();
            Navigate("home");
            await Lib.ActivateAsync(src, forceRefresh: true);
        }
        Toast(isNew ? Loc.T("Toast.SourceAdded") : Loc.T("Toast.SourceEdited"), src.Name);
    }

    public async Task DeleteSourceAsync(SourceConfig src)
    {
        if (!SettingsStore.CanEdit(src, Lib.Profile))
        {
            Toast(Loc.T("Source.ReadOnly"), Loc.T("Source.ReadOnlyMsg", OwnerName(src)), true);
            return;
        }
        if (!await ConfirmAsync(Loc.T("Source.DeleteTitle"), Loc.T("Source.DeleteMessage", src.Name), Loc.T("Common.Delete")))
            return;
        SettingsStore.Current.Sources.RemoveAll(s => s.Id == src.Id);
        SettingsStore.Save();
        Sources.Remove(src);
        Lib.ForgetSource(src);
        if (Lib.Source?.Id == src.Id)
        {
            Player.Close();
            // Pages de la source supprimée : retirées du cache et détachées (sinon elles restaient abonnées et se
            // rechargeaient toutes à l'activation de la source suivante).
            foreach (var key in new[] { "home", "live", "guide", "movies", "series", "favorites" })
                if (_pages.Remove(key, out var gone) && gone != CurrentPage && !_back.Contains(gone)) gone.Detach();
            var next = SettingsStore.SourcesFor(Lib.Profile).FirstOrDefault();
            await Lib.ActivateAsync(next);
            if (next is null) SettingsStore.Current.ActiveSourceId = null;
        }
        Toast(Loc.T("Toast.SourceDeleted"), src.Name);
    }

    [RelayCommand]
    private async Task RefreshCatalogAsync()
    {
        if (Lib.Source is { } src)
        {
            await Lib.ActivateAsync(src, forceRefresh: true);
            await Lib.RefreshEpgAsync(force: true);
        }
    }

    // ───────────── Thème ─────────────

    [RelayCommand]
    private void ToggleTheme()
    {
        var mode = ThemeService.IsDark ? "Light" : "Dark";
        SettingsStore.Current.ThemeMode = mode;
        if (Lib.Profile is { } p) p.Prefs.ThemeMode = mode;
        (CurrentPage as SettingsViewModel)?.OnNavigatedTo();
        SettingsStore.Save();
        ThemeService.Apply(mode, ThemeService.Current.Id);
    }

    // ───────────── Dialogues ─────────────

    public void ShowDialog(ViewModelBase vm) => Dialog = vm;

    [RelayCommand]
    public void CloseDialog()
    {
        // Création du premier profil : pas de bouton Annuler, donc pas d'abandon par Échap ou clic à côté.
        if (Dialog is ProfileEditorViewModel { CanCancel: false }) return;
        var closing = Dialog;
        Dialog = null;
        if (closing is PasswordDialogViewModel password) password.CancelCommand.Execute(null);
        // Fermer avant de prévenir l'appelant : sa suite peut rouvrir un dialogue (ex. l'éditeur de profil après un code annulé).
        if (closing is PinDialogViewModel) _pinTcs?.TrySetResult(false);
        if (closing is ConfirmDialogViewModel c) c.Complete(false);
    }

    /// <summary>Demande le code parental. Vrai si correct (déverrouille pour la session).
    /// force : le redemander même s'il a déjà été saisi pendant la session (actions sensibles sur les profils enfants).</summary>
    public async Task<bool> RequestPinAsync(bool forContent = true, bool force = false)
    {
        if (forContent && Lib.IsKidProfile)
        {
            Toast(Loc.T("Profile.KidBlocked"), Loc.T("Profile.KidBlockedMsg"), true);
            return false;
        }
        if (!SettingsStore.Current.HasPin || (Lib.ParentalUnlocked && !force)) return true;
        _pinTcs?.TrySetResult(false);
        var tcs = _pinTcs = new TaskCompletionSource<bool>();
        Dialog = new PinDialogViewModel(this, PinDialogMode.Verify, ok =>
        {
            if (ok) Lib.ParentalUnlocked = true;
            Dialog = null;
            tcs.TrySetResult(ok);
        });
        return await tcs.Task;
    }

    /// <summary>Fait choisir un code parental (saisi deux fois). Vrai s'il a été enregistré.</summary>
    public Task<bool> CreatePinAsync(string? prompt = null)
    {
        _pinTcs?.TrySetResult(false);
        var tcs = _pinTcs = new TaskCompletionSource<bool>();
        Dialog = new PinDialogViewModel(this, PinDialogMode.Create, ok =>
        {
            Dialog = null;
            tcs.TrySetResult(ok);
        }, prompt);
        return tcs.Task;
    }

    /// <summary>Gestion des profils (modifier, supprimer) depuis un profil enfant : code parental obligatoire.</summary>
    public async Task<bool> EnsureProfileAdminAsync() => !Lib.IsKidProfile || await RequestPinAsync(forContent: false);

    /// <summary>Créer un profil quand un profil enfant existe : code parental obligatoire,
    /// sinon un enfant pourrait se créer un profil adulte (même depuis l'écran « Qui regarde ? » au lancement).</summary>
    public async Task<bool> EnsureCanCreateProfileAsync() =>
        (!Lib.IsKidProfile && !SettingsStore.Current.Profiles.Any(p => p.IsKid)) || await RequestPinAsync(forContent: false);

    public Task<bool> ConfirmAsync(string title, string message, string? confirm = null)
    {
        var vm = new ConfirmDialogViewModel(title, message, confirm ?? Loc.T("Common.Confirm"));
        vm.Completed += _ => Dialog = null;
        Dialog = vm;
        return vm.Task;
    }

    /// <summary>Menu d'une affiche de série : tous ses épisodes marqués comme vus (liste lue chez le fournisseur).</summary>
    public async Task MarkSeriesWatchedAsync(Series series)
    {
        if (Lib.Provider is not { } provider) return;
        try
        {
            var details = await provider.GetSeriesDetailsAsync(series, CancellationToken.None);
            var episodes = details?.Seasons.SelectMany(s => s.Episodes).ToList() ?? new();
            if (episodes.Count == 0)
            {
                Toast(Loc.T("Vod.NoEpisodes"), error: true);
                return;
            }
            var count = Lib.SetEpisodesWatched(series, episodes, true);
            if (count >= 0) Lib.SetSeriesCompleted(series, true);
            ReportEpisodesMarked(series, count, true);
        }
        catch (Exception ex)
        {
            Log.Warn("Série marquée vue : " + ex.Message);
            Toast(Loc.T("Vod.EpisodesError", ex.Message), error: true);
        }
    }

    /// <summary>Après un épisode vu (lecteur ou diffusion) : la série est-elle maintenant vue en entier ? Même règle que sa
    /// fiche : tous les épisodes listés par le fournisseur sont vus. Avant, seule la fiche ouverte faisait ce calcul : une
    /// série finie depuis la rangée « Reprendre » de l'accueil y restait « en cours ».</summary>
    public async Task RefreshSeriesCompletedAsync(Series series)
    {
        if (Lib.Provider is not { } provider || Lib.Source is not { } source || !Lib.Prefs.TrackHistory) return;
        var profile = Lib.ProfileId;
        try
        {
            var details = await provider.GetSeriesDetailsAsync(series, CancellationToken.None);
            var episodes = details?.Seasons.SelectMany(s => s.Episodes).ToList();
            // Profil ou source changés pendant la requête : le résultat ne les concerne plus.
            if (episodes is not { Count: > 0 } || Lib.Source != source || Lib.ProfileId != profile) return;
            var watch = Lib.GetAllWatchEntries();
            if (Lib.SetSeriesCompleted(series, episodes.All(e => watch.GetValueOrDefault(e.Key)?.Watched == true))) OnWatchChanged();
        }
        catch (Exception ex)
        {
            Log.Warn("Série vue en entier : " + ex.Message);
        }
    }

    /// <summary>Résultat d'un marquage groupé d'épisodes (saison ou série) : rafraîchit les listes et l'annonce.</summary>
    public void ReportEpisodesMarked(Series series, int count, bool watched)
    {
        if (count < 0)
        {
            Toast(Loc.T("Vod.HistoryOff"), Loc.T("Vod.HistoryOffHint"));
            return;
        }
        OnWatchChanged();
        var key = (watched ? "Vod.MarkedWatched" : "Vod.MarkedUnwatched") + (count == 0 ? ".None" : count == 1 ? ".One" : ".Many");
        Toast(TextNorm.SplitYear(series.Name).Title, Loc.T(key, count));
    }

    public void Toast(string title, string? message = null, bool error = false)
    {
        var t = new ToastItem { Title = title, Message = message, IsError = error };
        Toasts.Add(t);
        while (Toasts.Count > 4) Toasts.RemoveAt(0);
        DispatcherTimer.RunOnce(() => Toasts.Remove(t), TimeSpan.FromSeconds(error ? 7 : 4));
    }

    /// <summary>Notification avec un bouton d'action ; elle reste plus longtemps pour laisser le temps de cliquer.</summary>
    public void Toast(string title, string? message, string actionText, Action action)
    {
        var t = new ToastItem { Title = title, Message = message, ActionText = actionText, Action = action };
        Toasts.Add(t);
        while (Toasts.Count > 4) Toasts.RemoveAt(0);
        DispatcherTimer.RunOnce(() => Toasts.Remove(t), TimeSpan.FromSeconds(12));
    }

    [RelayCommand]
    private void DismissToast(ToastItem t) => Toasts.Remove(t);

    [RelayCommand]
    private void RunToastAction(ToastItem t)
    {
        Toasts.Remove(t);
        t.Action?.Invoke();
    }

    /// <summary>Notes de version (Paramètres, numéro de version, annonce après une mise à jour).</summary>
    [RelayCommand]
    public void ShowChangelog() => ShowDialog(new ChangelogDialogViewModel(this));

    /// <summary>Copie installée : propose une fois le raccourci du bureau (l'installateur ne crée que celui du menu
    /// Démarrer), dès que rien d'autre n'est affiché (choix du profil, création du premier profil, autre fenêtre).</summary>
    public void OfferDesktopShortcutIfNeeded()
    {
        if (!DesktopShortcut.IsAvailable) return;
        var s = SettingsStore.Current;
        if (DesktopShortcut.AnyExists)
        {
            // Déjà sur le bureau (installation précédente, ou ajouté à la main) : rien à proposer.
            if (!s.DesktopShortcutAsked) { s.DesktopShortcutAsked = true; SettingsStore.Save(); }
            return;
        }
        if (s.DesktopShortcutAsked && !DesktopShortcut.FirstRunAfterInstall) return;
        void Changed(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(Dialog) or nameof(ProfileOverlay)) Dispatcher.UIThread.Post(TryAsk);
        }
        void TryAsk()
        {
            if (Dialog is not null || ProfileOverlay is not null) return;
            PropertyChanged -= Changed;
            _ = AskDesktopShortcutAsync();
        }
        PropertyChanged += Changed;
        TryAsk();
    }

    private async Task AskDesktopShortcutAsync()
    {
        DesktopShortcut.FirstRunAfterInstall = false;
        SettingsStore.Current.DesktopShortcutAsked = true;
        SettingsStore.Save();
        var vm = new ConfirmDialogViewModel(Loc.T("Shortcut.AskTitle"), Loc.T("Shortcut.AskMsg"), Loc.T("Shortcut.AskYes"))
        {
            CancelText = Loc.T("Shortcut.AskNo"),
            IsDanger = false,
        };
        vm.Completed += _ => Dialog = null;
        Dialog = vm;
        if (!await vm.Task) return;
        if (DesktopShortcut.Create()) Toast(Loc.T("Shortcut.Added"), Loc.T("Shortcut.AddedMsg"));
        else Toast(Loc.T("Shortcut.Failed"), error: true);
    }

    /// <summary>Premier lancement après une mise à jour : annonce discrète avec accès aux nouveautés.</summary>
    public void AnnounceUpdateIfNeeded()
    {
        if (!Changelog.TakeUpdateAnnouncement()) return;
        Toast(Loc.T("Changelog.UpdatedTitle", AppVersion.Display), Loc.T("Changelog.UpdatedMsg"), Loc.T("Changelog.ShowNew"), ShowChangelog);
    }

    public void Shutdown()
    {
        Cast.Shutdown();
        Player.Shutdown();
        Recorder.Shutdown();
        SettingsStore.SaveNow();
        // Configuration distante : dernières modifications envoyées (quelques secondes au plus).
        Core.RemoteConfig.RemoteConfigService.SyncOnExit();
        // En dernier : le programme de mise à jour attend la fin de MilfTV pour installer la nouvelle version.
        Updates.ApplyOnExit();
    }

    /// <summary>« Redémarrer pour installer » : fermeture normale (avec la confirmation si un enregistrement est en
    /// cours), puis installation de la mise à jour et relance.</summary>
    /// <summary>Après la préparation d'une restauration : relance MilfTV (la nouvelle instance attend la fin de
    /// celle-ci, puis applique la sauvegarde avant d'ouvrir les données) et ferme normalement.</summary>
    public void RestartForRestore()
    {
        if (Platform.RestartHandler is { } restart)
        {
            Dialog = null;
            Shutdown();
            restart();
            return;
        }
        // Pas d'installation de mise à jour pendant ce redémarrage : elle remplacerait les fichiers de la nouvelle instance.
        Updates.SkipApplyOnExit = true;
        Backup.StartRestartedInstance();
        Dialog = null;
        (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow?.Close();
    }

    public void RestartForUpdate()
    {
        Updates.RestartRequested = true;
        (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow?.Close();
    }
}
