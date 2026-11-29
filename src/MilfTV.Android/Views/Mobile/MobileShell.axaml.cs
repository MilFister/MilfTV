using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MilfTV.Core;
using MilfTV.Core.RemoteConfig;
using MilfTV.Data;
using MilfTV.Localization;
using MilfTV.Theming;
using MilfTV.ViewModels;

namespace MilfTV.Views.Mobile;

/// <summary>Coque Android : l'équivalent de la fenêtre principale de Windows pour un écran tactile (navigation du
/// bas ou rail latéral selon la largeur, lecteur plein écran, bouton « retour » du système).</summary>
public partial class MobileShell : UserControl
{
    /// <summary>Largeur (en points) à partir de laquelle la navigation passe sur un rail latéral.</summary>
    private const double WideWidth = 840;

    private static MobileShell? _current;
    private bool _searchMode;
    /// <summary>Clavier virtuel raccordé (celui de la fenêtre actuelle : Android peut recréer l'activité, la coque est
    /// alors rattachée à une nouvelle fenêtre et son clavier doit être raccordé à son tour).</summary>
    private Avalonia.Controls.Platform.IInputPane? _hookedPane;
    /// <summary>Menu « Plus » ou menu du profil ouvert (refermé par Retour).</summary>
    private FlyoutBase? _openFlyout;
    /// <summary>Moment où Retour a refermé une liste ou un menu (Environment.TickCount64) : la demande de retour qui suit
    /// la même pression (touche Échap puis demande de retour d'Android) ne doit pas en plus naviguer.</summary>
    private long _popupClosedAt = -1000;
    private bool _keyboardOpen;

    public MobileShell()
    {
        InitializeComponent();
        Classes.Add("mobile");
        Library.Instance.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(Library.IsLoading) or nameof(Library.Catalog) or nameof(Library.Error))
                Dispatcher.UIThread.Post(UpdateOverlays);
        };
        SizeChanged += (_, e) => ApplyLayout(e.NewSize);
        DialogHost.SizeChanged += (_, _) => FitDialog();
        ThemeService.Changed += ApplyThemeLayout;
        ApplyThemeLayout();
    }

    /// <summary>Fond (dégradé ou image) et taille générale de l'interface choisis par le thème.</summary>
    private void ApplyThemeLayout()
    {
        var backdrop = ThemeService.Backdrop;
        BackdropLayer.Background = backdrop;
        BackdropLayer.IsVisible = backdrop is not null;
        BackdropShade.Opacity = ThemeService.BackdropDim;
        BackdropShade.IsVisible = backdrop is not null && ThemeService.BackdropDim > 0;
        AppZoom.Zoom = ThemeService.Zoom;
    }

    /// <summary>Barre du bas : une page, ou le menu « Plus ».</summary>
    private void OnBottomNavClick(object? sender, RoutedEventArgs e)
    {
        if (Vm is not { } vm || sender is not Control { DataContext: NavItem item } button) return;
        if (item.Key == "more") OnMoreClick(button, e);
        else vm.Navigate(item.Key);
    }

    private MainViewModel? Vm => DataContext as MainViewModel;

    // ───────────── Création (après le mot de passe de la configuration distante si besoin) ─────────────

    /// <summary>Vue racine de l'application Android.</summary>
    public static Control CreateRoot()
    {
        if (!RemoteConfigService.NeedsPassword) return CreateShell();
        var host = new ContentControl();
        var gate = new RemoteGateView();
        gate.Unlocked += () =>
        {
            // La synchronisation a pu mettre à jour les réglages : relus avant l'ouverture.
            SettingsStore.Load();
            Loc.SetLanguage(SettingsStore.Current.Language);
            SettingsStore.EnsureProfiles();
            ThemeService.Apply(SettingsStore.Current.ThemeMode, SettingsStore.Current.ColorTheme);
            host.Content = CreateShell();
        };
        host.Content = gate;
        return host;
    }

    private static MobileShell CreateShell()
    {
        RemoteConfigService.MarkStartupOver();
        var shell = new MobileShell { DataContext = new MainViewModel() };
        RemoteConfigService.StartBackground();
        return shell;
    }

    /// <summary>Application mise en arrière-plan : lecture en pause, réglages enregistrés, configuration envoyée.</summary>
    /// <summary>Retour au premier plan : les ouvertures de flux ne démarrent plus en pause.</summary>
    public static void OnAppResumed() => _current?.Vm?.Player.ResumeFromBackground();

    public static void OnAppPaused()
    {
        try
        {
            _current?.Vm?.Player.PauseForBackground();
            SettingsStore.SaveNow();
            _ = RemoteConfigService.SyncAsync();
        }
        catch (Exception ex) { Log.Warn("Mise en arrière-plan : " + ex.Message); }
    }

    // ───────────── Cycle de vie ─────────────

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _current = this;
        if (TopLevel.GetTopLevel(this) is { } top)
        {
            top.BackRequested += OnBackRequested;
            top.AddHandler(KeyDownEvent, OnRootKeyDown, RoutingStrategies.Tunnel, handledEventsToo: true);
        }
        // Clavier virtuel : l'interface se rétrécit au-dessus de lui (Android 15+ affiche bord à bord et ne redimensionne plus).
        if (TopLevel.GetTopLevel(this)?.InputPane is { } pane && !ReferenceEquals(pane, _hookedPane))
        {
            _hookedPane = pane;
            pane.StateChanged += (_, args) =>
            {
                _keyboardOpen = args.NewState == Avalonia.Controls.Platform.InputPaneState.Open;
                ShellRoot.Margin = new Thickness(0, 0, 0, _keyboardOpen ? Math.Max(0, args.EndRect.Height) : 0);
                // Clavier ouvert : la barre du bas laisse sa place au contenu.
                BottomBar.IsVisible = !_keyboardOpen && !SideRail.IsVisible;
            };
        }
        // Classe « compact » posée avant la première mise en page des pages, d'après la taille de l'écran.
        ApplyLayout(Bounds.Width > 0 ? Bounds.Size : TopLevel.GetTopLevel(this)?.ClientSize ?? default);
        // Activité recréée pendant la lecture (même coque, nouvelle fenêtre) : écran allumé et plein écran réappliqués.
        if (Vm is { } playing && playing.Player.IsOpen) Platform.SetPlayerMode(!playing.Player.IsMini);
        // Comme la fenêtre Windows à son ouverture : sauvegarde restaurée, nouveautés de la version.
        DispatcherTimer.RunOnce(() =>
        {
            if (Vm is not { } main) return;
            if (Backup.RestoredAtStartup is { } m)
                main.Toast(Loc.T("Backup.RestoredTitle"), Loc.T("Backup.RestoredMsg", m.Created.LocalDateTime.ToString("g", Loc.Culture)));
            else if (Backup.RestoreError is { } err)
                main.Toast(Loc.T("Backup.RestoreFailed"), err, true);
            main.AnnounceUpdateIfNeeded();
        }, TimeSpan.FromSeconds(2));
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is { } top)
        {
            top.BackRequested -= OnBackRequested;
            top.RemoveHandler(KeyDownEvent, OnRootKeyDown);
        }
        if (_current == this) _current = null;
        base.OnDetachedFromVisualTree(e);
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (Vm is { } vm)
        {
            vm.Player.PropertyChanged += OnPlayerChanged;
            vm.PropertyChanged += OnMainChanged;
        }
        UpdateOverlays();
    }

    private void OnPlayerChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(PlayerViewModel.IsOpen) or nameof(PlayerViewModel.IsMini) && Vm is { } vm)
            Platform.SetPlayerMode(vm.Player.IsOpen && !vm.Player.IsMini);
    }

    private void OnMainChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.Dialog)) FitDialog();
        if (e.PropertyName == nameof(MainViewModel.CurrentPage)) UpdateOverlays();
        // Nouvelle page : la recherche se referme.
        if (e.PropertyName == nameof(MainViewModel.CurrentPage) && _searchMode && Vm?.IsSearchOpen != true) SetSearchMode(false);
    }

    /// <summary>Fenêtres de dialogue (largeur fixe, pensée pour le bureau) : ramenées à la largeur de l'écran ; leur
    /// contenu se réorganise (retour à la ligne) au lieu d'être réduit.</summary>
    private void FitDialog() => Dispatcher.UIThread.Post(() =>
    {
        var max = Math.Max(280, DialogHost.Bounds.Width - 20);
        if (DialogContent.GetVisualDescendants().OfType<Border>().FirstOrDefault(b => b.Classes.Contains("card")) is { } card)
            card.MaxWidth = max;
    }, DispatcherPriority.Loaded);

    private void UpdateOverlays()
    {
        var lib = Library.Instance;
        FirstLoad.IsVisible = lib.IsLoading && lib.Catalog is null;
        // Les Paramètres restent accessibles (source à corriger, configuration distante…) : l'erreur ne les recouvre pas.
        LoadError.IsVisible = !lib.IsLoading && lib.Catalog is null && lib.Error is not null && lib.Source is not null
                              && Vm?.CurrentPage is not ViewModels.SettingsViewModel;
    }

    /// <summary>Téléphone : barre du bas ; écran large (tablette, paysage) : rail latéral. Écran étroit ou peu haut
    /// (téléphone, y compris en paysage) : classe « compact », qui adapte les pages communes.</summary>
    private void ApplyLayout(Size size)
    {
        var width = size.Width;
        if (width <= 0) return;
        var wide = width >= WideWidth;
        Classes.Set(Compact.ClassName, width < 700 || (size.Height < 520 && width < 1000));
        SideRail.IsVisible = wide;
        BottomBar.IsVisible = !wide && !_keyboardOpen;
        ToastHost.Margin = new Thickness(12, 0, 12, wide ? 16 : 84);
    }

    // ───────────── Bouton « retour » du système ─────────────

    private void OnBackRequested(object? sender, RoutedEventArgs e)
    {
        if (Vm is not { } vm) return;
        // Même pression de Retour qui vient de refermer une liste ou un menu : rien de plus.
        if (Environment.TickCount64 - _popupClosedAt < 350)
        {
            ClosePopup(); // au cas où la fenêtre surgissante n'a pas traité Échap elle-même
            e.Handled = true;
            return;
        }
        // Liste déroulante, menu « Plus », menu du profil ou menu contextuel ouverts : refermés d'abord (Retour mettait
        // l'appli en arrière-plan, ou refermait le menu et naviguait en plus).
        if (ClosePopup())
        {
            _popupClosedAt = Environment.TickCount64;
            e.Handled = true;
            return;
        }
        if (vm.Dialog is not null) vm.CloseDialog();
        else if (vm.ProfileOverlay is not null) return; // écran « Qui regarde ? » : retour = quitter l'application
        else if (vm.Player.IsOpen) vm.Player.Close();
        else if (_searchMode || vm.IsSearchOpen) SetSearchMode(false);
        else if (vm.CurrentPage is SettingsViewModel { CompactShowsSection: true } settings && Compact.Is(this)) settings.CompactShowsSection = false;
        else if (vm.CanGoBack) vm.GoBack();
        else if (vm.ActiveNav != "home") vm.Navigate("home");
        else return; // page d'accueil : Android met l'application en arrière-plan
        e.Handled = true;
    }

    private bool ClosePopup()
    {
        if (_openFlyout is { IsOpen: true } f)
        {
            f.Hide();
            return true;
        }
        foreach (var c in this.GetVisualDescendants().OfType<Control>())
        {
            if (c is ComboBox { IsDropDownOpen: true } combo) { combo.IsDropDownOpen = false; return true; }
            if (c is Button { Flyout: { IsOpen: true } bf }) { bf.Hide(); return true; }
            if (c.ContextMenu is { IsOpen: true } cm) { cm.Close(); return true; }
        }
        return false;
    }

    /// <summary>Retour arrive aussi en touche Échap, que la liste ou le menu ouvert traite en se refermant : la demande de
    /// retour qui suit est alors ignorée.</summary>
    private void OnRootKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape) return;
        var focused = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() as Visual;
        if (_openFlyout is { IsOpen: true } || focused?.GetVisualAncestors().Any(a => a is IPopupHost) == true
            || this.GetVisualDescendants().OfType<ComboBox>().Any(c => c.IsDropDownOpen))
            _popupClosedAt = Environment.TickCount64;
    }

    // ───────────── Recherche ─────────────

    private void OnSearchButtonClick(object? sender, RoutedEventArgs e) => SetSearchMode(!_searchMode);

    private void SetSearchMode(bool on)
    {
        _searchMode = on;
        SearchArea.IsVisible = on;
        TitleArea.IsVisible = !on;
        SearchGlyph.Text = on ? "" : "";
        if (on)
        {
            Dispatcher.UIThread.Post(() => SearchBox.Focus(), DispatcherPriority.Background);
        }
        else
        {
            Vm?.ClearSearchCommand.Execute(null);
            TopLevel.GetTopLevel(this)?.FocusManager?.ClearFocus();
        }
    }

    private void OnSearchKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && Vm is { } vm)
        {
            vm.ShowAllResultsCommand.Execute(null);
            TopLevel.GetTopLevel(this)?.FocusManager?.ClearFocus();
            e.Handled = true;
        }
    }

    // ───────────── Menus ─────────────

    /// <summary>« Plus » : pages sans onglet, source, thème.</summary>
    private void OnMoreClick(object? sender, RoutedEventArgs e)
    {
        if (Vm is not { } vm || sender is not Control anchor) return;
        var menu = new MenuFlyout { Placement = SideRail.IsVisible ? PlacementMode.RightEdgeAlignedBottom : PlacementMode.TopEdgeAlignedRight };
        void Page(string key, string label, string icon) => menu.Items.Add(new MenuItem
        {
            Header = label,
            Icon = new TextBlock { Classes = { "icon" }, Text = icon, FontSize = 16 },
            Command = vm.NavigateCommand,
            CommandParameter = key,
            FontWeight = vm.ActiveNav == key ? Avalonia.Media.FontWeight.SemiBold : Avalonia.Media.FontWeight.Normal,
        });
        // Barre du bas : les entrées du menu qui n'y tiennent pas (le rail latéral les montre toutes).
        if (!SideRail.IsVisible)
            foreach (var n in vm.MoreNavItems) Page(n.Key, n.Label, n.Icon);
        Page("settings", Loc.T("Ui.Parametres"), "");
        menu.Items.Add(new Separator());
        // Sources : changer, ajouter, actualiser.
        var sources = new MenuItem { Header = Loc.T("Ui.ChangerDeSource"), Icon = new TextBlock { Classes = { "icon" }, Text = "", FontSize = 16 } };
        foreach (var src in vm.Sources)
        {
            var active = src.Id == Library.Instance.Source?.Id;
            sources.Items.Add(new MenuItem
            {
                Header = src.Name + "  ·  " + src.KindLabel,
                Icon = active ? new TextBlock { Classes = { "icon" }, Text = "\uE73E", FontSize = 14 } : null,
                Command = vm.SwitchSourceCommand,
                CommandParameter = src,
                FontWeight = active ? Avalonia.Media.FontWeight.SemiBold : Avalonia.Media.FontWeight.Normal,
            });
        }
        if (vm.Sources.Count > 0) sources.Items.Add(new Separator());
        sources.Items.Add(new MenuItem { Header = Loc.T("Source.MenuAddXtream"), Command = vm.AddSourceCommand, CommandParameter = "xtream" });
        sources.Items.Add(new MenuItem { Header = Loc.T("Source.MenuAddM3u"), Command = vm.AddSourceCommand, CommandParameter = "m3u" });
        sources.Items.Add(new MenuItem { Header = Loc.T("Source.MenuAddMac"), Command = vm.AddSourceCommand, CommandParameter = "stalker" });
        if (Library.Instance.Source is not null)
            sources.Items.Add(new MenuItem { Header = Loc.T("Source.MenuRefresh"), Command = vm.RefreshCatalogCommand });
        menu.Items.Add(sources);
        menu.Items.Add(new MenuItem
        {
            Header = vm.IsDark ? Loc.T("Theme.Light") : Loc.T("Theme.Dark"),
            Icon = new TextBlock { Classes = { "icon" }, Text = vm.IsDark ? "" : "", FontSize = 16 },
            Command = vm.ToggleThemeCommand,
        });
        _openFlyout = menu;
        menu.ShowAt(anchor);
    }

    private void OnProfileButtonClick(object? sender, RoutedEventArgs e)
    {
        if (Vm is not { } vm) return;
        var model = new ProfileMenuViewModel(vm);
        var flyout = new Flyout { Placement = PlacementMode.BottomEdgeAlignedRight, Content = new ProfileMenuView { DataContext = model } };
        flyout.FlyoutPresenterClasses.Add("profileMenu");
        model.CloseRequested += () => flyout.Hide();
        _openFlyout = flyout;
        flyout.ShowAt(ProfileButton);
    }

    private void OnEditSourceClick(object? sender, RoutedEventArgs e)
    {
        if (Library.Instance.Source is { } src) Vm?.EditSource(src);
    }

    private void OnScrimPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Source == sender && Vm?.Dialog is not SourceEditorViewModel) Vm?.CloseDialog();
    }
}
