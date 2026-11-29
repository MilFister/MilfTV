using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using MilfTV.Core;
using MilfTV.Core.RemoteConfig;
using MilfTV.Data;
using MilfTV.Localization;
using MilfTV.Theming;
using MilfTV.ViewModels;
using MilfTV.Views.Mobile;

namespace MilfTV.Views.Tv;

/// <summary>Coque Android TV : l'équivalent de la fenêtre principale de Windows pour un téléviseur, entièrement
/// pilotable à la télécommande. Les flèches déplacent la sélection d'un élément à l'autre (navigation directionnelle
/// d'Avalonia) ; la coque s'assure qu'il y a toujours un élément sélectionné et visible, garde la sélection de chaque
/// page, gère le bouton Retour et les touches du lecteur.</summary>
public partial class TvShell : UserControl
{
    private static TvShell? _current;
    /// <summary>Dernier élément sélectionné de chaque page (retrouvé en revenant sur la page).</summary>
    private readonly Dictionary<Control, IInputElement> _pageFocus = new();
    /// <summary>Élément sélectionné avant l'ouverture du lecteur, d'un dialogue ou de l'écran des profils.</summary>
    private IInputElement? _focusBeforeOverlay;
    /// <summary>Dernier élément sélectionné (pour savoir d'où l'on arrive dans le menu).</summary>
    private IInputElement? _lastFocused;
    /// <summary>Moment où Retour a refermé une liste déroulante ou un menu (Environment.TickCount64).</summary>
    private long _popupClosedAt = -1000;

    public TvShell()
    {
        InitializeComponent();
        // Sur un téléviseur, le clavier à l'écran ne s'ouvre pas dès que la sélection passe sur un champ (il s'ouvrait en
        // parcourant la page aux flèches, et le OK suivant tapait une lettre) : seulement à l'appui sur OK (ActivateTextInput).
        Styles.Add(new Style(x => x.OfType<TextBox>()) { Setters = { new Setter(InputMethod.IsInputMethodEnabledProperty, false) } });
        // « mobile » : pas de fonctions propres au bureau (fenêtres, mini-lecteur…) ; « tv » : réglages de la télécommande.
        Classes.Add("mobile");
        Classes.Add("tv");
        XYFocus.SetNavigationModes(this, XYFocusNavigationModes.Enabled);
        Library.Instance.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(Library.IsLoading) or nameof(Library.Catalog) or nameof(Library.Error))
                Dispatcher.UIThread.Post(UpdateOverlays);
        };
        ThemeService.Changed += ApplyThemeLayout;
        ApplyThemeLayout();
        AddHandler(KeyDownEvent, OnPreviewKeyDown, RoutingStrategies.Tunnel);
        AddHandler(KeyDownEvent, OnUnhandledKeyDown, RoutingStrategies.Bubble);
        AddHandler(GotFocusEvent, OnAnyGotFocus, RoutingStrategies.Bubble);
    }

    private MainViewModel? Vm => DataContext as MainViewModel;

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

    // ───────────── Création (après le mot de passe de la configuration distante si besoin) ─────────────

    /// <summary>Vue racine de l'application Android TV.</summary>
    public static Control CreateRoot()
    {
        if (!RemoteConfigService.NeedsPassword) return CreateShell();
        var host = new ContentControl();
        var gate = new RemoteGateView();
        gate.Unlocked += () =>
        {
            SettingsStore.Load();
            Loc.SetLanguage(SettingsStore.Current.Language);
            SettingsStore.EnsureProfiles();
            ThemeService.Apply(SettingsStore.Current.ThemeMode, SettingsStore.Current.ColorTheme);
            host.Content = CreateShell();
        };
        host.Content = gate;
        return host;
    }

    private static TvShell CreateShell()
    {
        RemoteConfigService.MarkStartupOver();
        var shell = new TvShell { DataContext = new MainViewModel() };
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
        // Activité recréée pendant la lecture (même coque, nouvelle fenêtre) : écran allumé et plein écran réappliqués.
        if (Vm is { } playing && playing.Player.IsOpen) Platform.SetPlayerMode(!playing.Player.IsMini);
        if (TopLevel.GetTopLevel(this) is { } top)
        {
            top.BackRequested += OnBackRequested;
            // Au niveau de la fenêtre : aussi pour les menus et listes déroulantes, affichés par-dessus la coque.
            top.AddHandler(KeyDownEvent, OnRootKeyDown, RoutingStrategies.Tunnel);
            top.AddHandler(KeyUpEvent, OnRootKeyUp, RoutingStrategies.Tunnel);
        }
        UpdateOverlays();
        DispatcherTimer.RunOnce(() =>
        {
            if (Vm is not { } main) return;
            if (Backup.RestoredAtStartup is { } m)
                main.Toast(Loc.T("Backup.RestoredTitle"), Loc.T("Backup.RestoredMsg", m.Created.LocalDateTime.ToString("g", Loc.Culture)));
            else if (Backup.RestoreError is { } err)
                main.Toast(Loc.T("Backup.RestoreFailed"), err, true);
            main.AnnounceUpdateIfNeeded();
        }, TimeSpan.FromSeconds(2));
        // Première sélection : l'écran des profils, sinon le contenu de l'accueil.
        FocusSoon(FocusBest);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is { } top)
        {
            top.BackRequested -= OnBackRequested;
            top.RemoveHandler(KeyDownEvent, OnRootKeyDown);
            top.RemoveHandler(KeyUpEvent, OnRootKeyUp);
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
        if (Vm is not { } vm) return;
        if (e.PropertyName is nameof(PlayerViewModel.IsOpen) or nameof(PlayerViewModel.IsMini))
        {
            Platform.SetPlayerMode(vm.Player.IsOpen && !vm.Player.IsMini);
            if (e.PropertyName == nameof(PlayerViewModel.IsOpen))
            {
                if (vm.Player.IsOpen)
                {
                    RememberFocusBeforeOverlay();
                    FocusSoon(FocusPlayPause);
                }
                else FocusSoon(RestoreFocusAfterOverlay);
            }
        }
        // Lecture impossible : la sélection va sur « Réessayer ».
        if (e.PropertyName == nameof(PlayerViewModel.ErrorMessage) && !string.IsNullOrEmpty(vm.Player.ErrorMessage))
            FocusSoon(() =>
            {
                var retry = Player.GetVisualDescendants().OfType<Button>().FirstOrDefault(b => b.Command == vm.Player.RetryCommand && Selectable(b));
                retry?.Focus(NavigationMethod.Directional);
            });
        // Commandes affichées : la sélection va sur Lecture / Pause (si elle n'est pas déjà sur un bouton du lecteur) ;
        // commandes masquées : elle passe sur le lecteur lui-même, sans cadre visible par-dessus la vidéo.
        if (e.PropertyName == nameof(PlayerViewModel.ControlsVisible) && vm.Player.IsOpen)
        {
            if (vm.Player.ControlsVisible) FocusSoon(() => { if (!IsFocusWithin(PlayerHost) || Focused == PlayerHost) FocusPlayPause(); });
            else if (IsFocusWithin(PlayerHost) && Focused != PlayerHost) PlayerHost.Focus(NavigationMethod.Directional);
        }
    }

    private void OnMainChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(MainViewModel.CurrentPage):
                UpdateOverlays();
                if (SearchPanel.IsVisible && Vm?.IsSearchOpen != true) CloseSearch(focusMenu: false);
                // Nouvelle page choisie depuis le contenu (fiche, retour…) : la sélection suit dans la page.
                if (!IsFocusWithin(Menu)) FocusSoon(FocusContent);
                break;
            case nameof(MainViewModel.Dialog):
                if (Vm?.Dialog is not null)
                {
                    RememberFocusBeforeOverlay();
                    FocusSoon(() => FocusFirstIn(DialogContent));
                }
                else FocusSoon(RestoreFocusAfterOverlay);
                break;
            case nameof(MainViewModel.ProfileOverlay):
                if (Vm?.ProfileOverlay is not null) FocusSoon(() => FocusFirstIn(ProfileOverlayHost));
                else FocusSoon(FocusContent);
                break;
        }
    }

    private void UpdateOverlays()
    {
        var lib = Library.Instance;
        FirstLoad.IsVisible = lib.IsLoading && lib.Catalog is null;
        LoadError.IsVisible = !lib.IsLoading && lib.Catalog is null && lib.Error is not null && lib.Source is not null
                              && Vm?.CurrentPage is not SettingsViewModel;
        if (LoadError.IsVisible) FocusSoon(() => RetryButton.Focus(NavigationMethod.Directional));
    }

    // ───────────── Sélection (focus) ─────────────

    /// <summary>Après la mise en page (pages, dialogues et lecteur viennent d'apparaître).</summary>
    private static void FocusSoon(Action action) =>
        Dispatcher.UIThread.Post(() => Dispatcher.UIThread.Post(action, DispatcherPriority.Background), DispatcherPriority.Loaded);

    private IInputElement? Focused => TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement();

    private bool IsFocusWithin(Visual area) => Focused is Visual f && (f == area || area.IsVisualAncestorOf(f));

    /// <summary>Élément que la télécommande peut sélectionner (visible, actif, prend la sélection).</summary>
    private static bool Selectable(InputElement e) => e.Focusable && e.IsEffectivelyVisible && e.IsEffectivelyEnabled;

    /// <summary>Premier élément sélectionnable d'une zone (ordre de lecture), en évitant les champs de saisie : les
    /// sélectionner d'office ouvrirait le clavier du téléviseur.</summary>
    private static InputElement? FirstIn(Visual root) =>
        root.GetVisualDescendants().OfType<InputElement>().Where(Selectable)
            .OrderBy(FirstRank)
            .FirstOrDefault();

    /// <summary>Ordre de la première sélection d'une zone : l'entrée choisie d'un menu ou d'une liste, puis l'action
    /// principale (Lecture, Regarder…), puis les affiches, puis le reste ; les champs de saisie en dernier.</summary>
    private static int FirstRank(InputElement e) => e switch
    {
        ListBoxItem { IsSelected: true } => 0,
        Button { Classes: var c } when c.Contains("nav") && c.Contains("active") => 0,
        Button { Classes: var c } when c.Contains("accent") => 1,
        Button { Classes: var c } when c.Contains("cardButton") => 2,
        TextBox => 4,
        _ => 3,
    };

    private static bool FocusFirstIn(Visual root) => FirstIn(root) is { } first && first.Focus(NavigationMethod.Directional);

    private Control? CurrentPageView => Pages.Children.FirstOrDefault(c => c.IsVisible);

    /// <summary>Sélection dans la page affichée : l'élément choisi la dernière fois, sinon le premier.</summary>
    private void FocusContent() => FocusContent(0);

    /// <summary>Page encore vide (accueil qui se remplit…) : nouvel essai, puis le menu.</summary>
    private void FocusContent(int attempt)
    {
        if (Vm?.ProfileOverlay is not null) { FocusFirstIn(ProfileOverlayHost); return; }
        if (CurrentPageView is not { } page) { FocusMenuActive(); return; }
        if (_pageFocus.TryGetValue(page, out var last) && last is InputElement el && Selectable(el) && page.IsVisualAncestorOf(el)
            && el.Focus(NavigationMethod.Directional))
            return;
        if (FocusFirstIn(page)) return;
        if (attempt < 12)
        {
            DispatcherTimer.RunOnce(() => { if (!HasUsableFocus()) FocusContent(attempt + 1); }, TimeSpan.FromMilliseconds(300));
            return;
        }
        FocusMenuActive();
    }

    /// <summary>Entrée du menu de la page affichée.</summary>
    private void FocusMenuActive()
    {
        var active = NavList.GetVisualDescendants().OfType<Button>().FirstOrDefault(b => b.Classes.Contains("active"))
                     ?? Menu.GetVisualDescendants().OfType<Button>().FirstOrDefault(b => b.Classes.Contains("active"));
        (active ?? (InputElement?)FirstIn(Menu))?.Focus(NavigationMethod.Directional);
    }

    /// <summary>Lecteur, dialogue ou profils, sinon le contenu.</summary>
    private void FocusBest()
    {
        if (Vm is not { } vm) return;
        if (vm.Dialog is not null) FocusFirstIn(DialogContent);
        else if (vm.ProfileOverlay is not null) FocusFirstIn(ProfileOverlayHost);
        else if (vm.Player.IsOpen) FocusPlayPause();
        else FocusContent();
    }

    private void FocusPlayPause()
    {
        var button = Player.GetVisualDescendants().OfType<Button>().FirstOrDefault(b => b.Classes.Contains("big") && Selectable(b));
        if (button is not null) button.Focus(NavigationMethod.Directional);
        else FocusFirstIn(PlayerHost);
    }

    private void RememberFocusBeforeOverlay()
    {
        if (Focused is Visual f && !PlayerHost.IsVisualAncestorOf(f) && !DialogHost.IsVisualAncestorOf(f))
            _focusBeforeOverlay = Focused;
    }

    private void RestoreFocusAfterOverlay()
    {
        if (Vm is { } vm && (vm.Dialog is not null || vm.Player.IsOpen)) { FocusBest(); return; }
        if (_focusBeforeOverlay is InputElement el && Selectable(el) && el.Focus(NavigationMethod.Directional)) return;
        FocusContent();
    }

    /// <summary>Mémorise la sélection de chaque page (retrouvée au retour sur la page).</summary>
    private void OnAnyGotFocus(object? sender, GotFocusEventArgs e)
    {
        if (e.Source is not InputElement el || el is not Visual v) return;
#if DEBUG
        if (el is Control dbg)
            Log.Info($"TV sélection : {dbg.GetType().Name}[{string.Join('.', dbg.Classes)}] {(dbg.DataContext?.GetType().Name)} à {dbg.TranslatePoint(default, this)}");
#endif
        var cameFromOutsideMenu = _lastFocused is not Visual last || !Menu.IsVisualAncestorOf(last);
        // Champ quitté : son clavier se désactive (il ne se rouvrira qu'à un nouvel appui sur OK).
        if (_lastFocused is TextBox left && left != el) left.ClearValue(InputMethod.IsInputMethodEnabledProperty);
        _lastFocused = el;
        // Arrivée dans le menu depuis une page : sur l'entrée de la page affichée (pas sur l'entrée à la même hauteur).
        if (Menu.IsVisualAncestorOf(v) && cameFromOutsideMenu && el is Button b && !b.Classes.Contains("active"))
        {
            FocusSoon(FocusMenuActive);
            return;
        }
        if (v is Control ctl) Dispatcher.UIThread.Post(() => EnsureVisible(ctl), DispatcherPriority.Loaded);
        if (Pages.Children.FirstOrDefault(c => c.IsVisible && c.IsVisualAncestorOf(v)) is { } page) _pageFocus[page] = el;
        // Pages abandonnées (profil, source…) : leur souvenir est oublié.
        foreach (var gone in _pageFocus.Keys.Where(k => !Pages.Children.Contains(k)).ToList()) _pageFocus.Remove(gone);
    }

    /// <summary>L'élément sélectionné est entièrement visible dans chacune de ses zones de défilement, avec une marge
    /// (titre de la rangée au-dessus, affiche voisine à côté) : le défilement automatique d'Avalonia le laissait parfois coupé.</summary>
    private static void EnsureVisible(Control c)
    {
        if (!c.IsEffectivelyVisible) return;
        foreach (var sv in c.GetVisualAncestors().OfType<ScrollViewer>())
        {
            if (c.TranslatePoint(default, sv) is not { } p) continue;
            var r = new Rect(p, c.Bounds.Size);
            var off = sv.Offset;
            if (sv.Extent.Height > sv.Viewport.Height + 1)
            {
                const double my = 44;
                if (r.Top - my < 0) off = off.WithY(Math.Max(0, off.Y + r.Top - my));
                else if (r.Bottom + my > sv.Viewport.Height)
                    off = off.WithY(Math.Min(off.Y + Math.Min(r.Bottom + my - sv.Viewport.Height, r.Top - my), sv.Extent.Height - sv.Viewport.Height));
            }
            if (sv.Extent.Width > sv.Viewport.Width + 1)
            {
                const double mx = 28;
                if (r.Left - mx < 0) off = off.WithX(Math.Max(0, off.X + r.Left - mx));
                else if (r.Right + mx > sv.Viewport.Width)
                    off = off.WithX(Math.Min(off.X + r.Right + mx - sv.Viewport.Width, sv.Extent.Width - sv.Viewport.Width));
            }
            if (off != sv.Offset) sv.Offset = off;
        }
    }

    // ───────────── Télécommande ─────────────

    /// <summary>Bouton OK de la télécommande : Android le transmet comme la barre d'espace, que les boutons acceptent mais
    /// pas les entrées de menu ni les listes ; il devient Entrée (sauf dans un champ de saisie, où il tape un espace).</summary>
    /// <summary>Relâchement du bouton OK : ignoré (l'appui a déjà agi ; relâché sur l'élément sélectionné entre-temps,
    /// il l'activerait aussi : choisir un profil lançait la chaîne sélectionnée ensuite sur l'accueil).</summary>
    private void OnRootKeyUp(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Space || e.KeyDeviceType == KeyDeviceType.Keyboard) return;
        e.Handled = true;
    }

    private void OnRootKeyDown(object? sender, KeyEventArgs e)
    {
#if DEBUG
        Log.Info($"TV touche (fenêtre) : {e.Key} ({e.KeyDeviceType}) sélection={TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement()?.GetType().Name} source={e.Source?.GetType().Name}");
#endif
        // Retour sur une liste ouverte ou un menu : il arrive en touche Échap, que la fenêtre surgissante traite en se
        // refermant, puis en demande de retour du système, qui ne doit pas en plus quitter la page.
        if (e.Key == Key.Escape && (InPopup(TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement())
                                    || this.GetVisualDescendants().OfType<ComboBox>().Any(c => c.IsDropDownOpen)))
            _popupClosedAt = Environment.TickCount64;
        if (e.KeyDeviceType == KeyDeviceType.Keyboard || e.KeyModifiers != KeyModifiers.None) return;
        // OK de la télécommande sur un champ de texte : ouvre le clavier à l'écran (sans taper d'espace).
        // (Entrée seulement quand le clavier n'est pas actif : sinon c'est la validation du clavier, pour le champ.)
        if (TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is TextBox box
            && (e.Key == Key.Space || (e.Key == Key.Enter && !InputMethod.GetIsInputMethodEnabled(box))))
        {
            e.Handled = true;
            ActivateTextInput(box);
            return;
        }
        if (e.Key != Key.Space) return;
        if (TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is not Interactive target || target is TextBox) return;
        e.Handled = true;
        target.RaiseEvent(new KeyEventArgs { RoutedEvent = KeyDownEvent, Key = Key.Enter, Source = target });
    }

    private void OnPreviewKeyDown(object? sender, KeyEventArgs e)
    {
        if (Vm is not { } vm) return;
#if DEBUG
        Log.Info($"TV touche : {e.Key} ({e.KeyDeviceType}) sélection={(Focused as Control)?.GetType().Name} utilisable={HasUsableFocus()} page={(CurrentPageView is { } pv && Focused is Visual fv && pv.IsVisualAncestorOf(fv))} actif={AppLayer.IsEffectivelyEnabled}");
#endif
        // Liste déroulante ouverte, menu surgissant : les flèches et OK restent à la fenêtre surgissante (hors de l'arbre
        // visuel de la page, la sélection y passait pour perdue et revenait sur la liste fermée).
        if (InPopup(Focused))
        {
            if (vm.Player.IsOpen) vm.Player.NotifyActivity();
            return;
        }
        if (vm.Player.IsOpen && vm.Dialog is null)
        {
            HandlePlayerKey(vm, e);
            return;
        }
        // Flèche sans élément sélectionné (ou sélection dans une page masquée) : la sélection revient dans l'écran.
        if (e.Key is Key.Up or Key.Down or Key.Left or Key.Right && !HasUsableFocus())
        {
            FocusBest();
            e.Handled = true;
            return;
        }
        if (e.Key is not (Key.Up or Key.Down or Key.Left or Key.Right) || Focused is not Control from) return;
        // Dialogue, écran des profils, recherche : la sélection reste dans la zone affichée par-dessus.
        Control? overlay = Vm.Dialog is not null ? DialogHost : Vm.ProfileOverlay is not null ? ProfileOverlayHost : SearchPanel.IsVisible ? SearchPanel : null;
        if (overlay is not null)
        {
            if (overlay.IsVisualAncestorOf(from) && !UsesArrow(from, e.Key))
            {
                if (Nearest(overlay, from, e.Key == Key.Right ? 1 : e.Key == Key.Left ? -1 : 0, e.Key == Key.Down ? 1 : e.Key == Key.Up ? -1 : 0) is { } inside)
                    inside.Focus(NavigationMethod.Directional);
                e.Handled = true;
            }
            return;
        }
        // Menu : haut / bas d'une entrée à l'autre (navigation automatique) ; droite : retour dans la page.
        if (IsFocusWithin(Menu))
        {
            if (e.Key == Key.Right) { FocusContent(); e.Handled = true; }
            return;
        }
        // Page : la coque choisit la destination (rangées virtualisées, blocs côte à côte : la navigation automatique
        // ne voit que les éléments déjà créés et partait parfois très loin). Listes, curseurs et champs gardent les flèches
        // qu'ils utilisent eux-mêmes.
        if (CurrentPageView is { } page && page.IsVisualAncestorOf(from) && !UsesArrow(from, e.Key))
        {
            MoveInPage(page, from, e.Key);
            e.Handled = true;
        }
    }

    /// <summary>Flèche que l'élément n'a pas utilisée (guide TV à sa première chaîne ou à son bord gauche) : la sélection
    /// sort vers l'élément voisin de la page, ou le menu.</summary>
    private void OnUnhandledKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Handled || Vm is not { } vm || vm.Player.IsOpen || vm.Dialog is not null || vm.ProfileOverlay is not null) return;
        if (e.Key is Key.Up or Key.Down or Key.Left or Key.Right && e.Source is Controls.EpgGrid grid && CurrentPageView is { } page)
        {
            MoveInPage(page, grid, e.Key);
            e.Handled = true;
        }
    }

    /// <summary>Flèche utilisée par l'élément lui-même : curseur de texte, curseur de valeur, guide TV, liste (sauf
    /// à ses extrémités, d'où l'on sort de la liste).</summary>
    private static bool UsesArrow(Control c, Key key)
    {
        var horizontal = key is Key.Left or Key.Right;
        if (c is Controls.EpgGrid or ComboBox { IsDropDownOpen: true }) return true;
        if (c is TextBox) return horizontal;
        // Texte long qui défile (licences…) : haut et bas le font défiler.
        if (!horizontal && c.Classes.Contains("scrollWithArrows")) return true;
        if (c is Slider) return horizontal;
        if (!horizontal && c is ListBoxItem item && ItemsControl.ItemsControlFromItemContainer(item) is ListBox list)
        {
            var i = list.IndexFromContainer(item);
            return key == Key.Down ? i < list.ItemCount - 1 : i > 0;
        }
        return false;
    }

    /// <summary>Déplacement dans une page : affiche voisine dans une rangée (créée au besoin), sinon l'élément le plus
    /// proche dans la direction ; à gauche du bord de la page, le menu.</summary>
    private void MoveInPage(Control page, Control from, Key key)
    {
        var dx = key == Key.Right ? 1 : key == Key.Left ? -1 : 0;
        var dy = key == Key.Down ? 1 : key == Key.Up ? -1 : 0;
        InputElement? next = null;
        if (dx != 0) next = RowStep(from, dx) ?? Nearest(page, from, dx, 0);
        else
        {
            // Haut / bas : d'abord dans la zone de défilement de l'élément, puis dans les zones englobantes (Paramètres :
            // la colonne des rubriques, plus proche en hauteur, attirait la sélection quand on descendait dans les réglages).
            var scopes = from.GetVisualAncestors().OfType<ScrollViewer>().TakeWhile(page.IsVisualAncestorOf).ToList();
            foreach (var scope in scopes)
                if ((next = Nearest(scope, from, 0, dy)) is not null) break;
            // Sortie d'une zone de défilement par le haut ou le bas : pas vers une autre zone de défilement (au bout des
            // réglages, la colonne des rubriques), mais vers ce qui l'entoure (filtres au-dessus des affiches…).
            next ??= Nearest(page, from, 0, dy, scopes.Count > 0 ? scopes : null);
        }
        if (next is not null) next.Focus(NavigationMethod.Directional);
        else if (key == Key.Left) FocusMenuActive();
    }

    /// <summary>Rangée horizontale (accueil, fiches) : vignette précédente ou suivante, même si elle n'est pas encore
    /// créée (rangées virtualisées : seules les vignettes visibles existent).</summary>
    private static InputElement? RowStep(Control from, int direction)
    {
        for (Visual? v = from; v is not null; v = v.GetVisualParent())
        {
            if (v is not Control container || container.GetVisualParent() is not Panel panel) continue;
            var horizontalRow = panel is VirtualizingStackPanel { Orientation: Avalonia.Layout.Orientation.Horizontal }
                                       or StackPanel { Orientation: Avalonia.Layout.Orientation.Horizontal };
            if (!horizontalRow || ItemsControl.ItemsControlFromItemContainer(container) is not { } ic) continue;
            var index = ic.IndexFromContainer(container) + direction;
            if (index < 0 || index >= ic.ItemCount) return null;
            ic.ScrollIntoView(index);
            if (ic.ContainerFromIndex(index) is not Control next) return null;
            return next is InputElement ie && Selectable(ie) ? ie : FirstIn(next);
        }
        return null;
    }

    /// <summary>Élément sélectionnable le plus proche dans une direction : d'abord la « rangée » (ou colonne) la plus
    /// proche dans ce sens, puis l'élément le mieux aligné dans cette rangée.</summary>
    private InputElement? Nearest(Control page, Control from, int dirX, int dirY, IReadOnlyCollection<ScrollViewer>? ownScrolls = null)
    {
        if (from.TranslatePoint(default, this) is not { } o) return null;
        var src = new Rect(o, from.Bounds.Size);
        var found = new List<(InputElement El, double Along, double Across)>();
        foreach (var c in page.GetVisualDescendants().OfType<InputElement>())
        {
            if (!Selectable(c) || c == from || c is not Control cc || cc.IsVisualAncestorOf(from) || from.IsVisualAncestorOf(cc)) continue;
            if (cc.TranslatePoint(default, this) is not { } p) continue;
            var r = new Rect(p, cc.Bounds.Size);
            if (r.Width < 4 || r.Height < 4) continue;
            double along, across;
            if (dirY != 0)
            {
                along = dirY > 0 ? r.Top - src.Bottom : src.Top - r.Bottom;
                if (along < -Math.Min(src.Height, r.Height) / 2) continue;
                across = r.Right < src.Left ? src.Left - r.Right : r.Left > src.Right ? r.Left - src.Right : 0;
                if (ownScrolls is not null && cc.FindAncestorOfType<ScrollViewer>() is { } sv && page.IsVisualAncestorOf(sv)
                    && !ownScrolls.Contains(sv)) continue;
            }
            else
            {
                along = dirX > 0 ? r.Left - src.Right : src.Left - r.Right;
                if (along < -Math.Min(src.Width, r.Width) / 2) continue;
                across = r.Bottom < src.Top ? src.Top - r.Bottom : r.Top > src.Bottom ? r.Top - src.Bottom : 0;
            }
            found.Add((c, Math.Max(0, along), across));
        }
        if (found.Count == 0) return null;
        // Vertical : la rangée suivante (à 24 points près) ; horizontal : de préférence un élément à la même hauteur.
        if (dirY != 0)
        {
            var row = found.Min(f => f.Along) + 24;
            return found.Where(f => f.Along <= row).OrderBy(f => f.Across).ThenBy(f => f.Along).First().El;
        }
        // Horizontal : de préférence à la même hauteur ; à droite, sinon le plus proche (à gauche, sinon le menu).
        var level = found.Where(f => f.Across <= 0).OrderBy(f => f.Along).Select(f => f.El).FirstOrDefault();
        if (level is not null || dirX < 0) return level;
        return found.OrderBy(f => f.Along + f.Across * 2).First().El;
    }

    private bool HasUsableFocus() => Focused is InputElement el && Selectable(el) && el is Visual v && this.IsVisualAncestorOf(v);

    /// <summary>Élément d'une fenêtre surgissante (liste déroulante ouverte, menu) : elle gère elle-même ses touches.</summary>
    private static bool InPopup(object? focused) => focused is Visual v && v.GetVisualAncestors().Any(a => a is IPopupHost);

    /// <summary>Lecteur : commandes masquées, les touches agissent directement (avance, recul, chaîne suivante…) ;
    /// commandes affichées, les flèches se déplacent entre les boutons.</summary>
    private void HandlePlayerKey(MainViewModel vm, KeyEventArgs e)
    {
        var p = vm.Player;
        if (e.Source is TextBox) return;
        // Listes du lecteur (chaînes, épisodes, pistes) : la télécommande s'y déplace.
        if (p.IsSidePanelOpen || p.IsTracksPanelOpen)
        {
            p.NotifyActivity();
            return;
        }
        if (!p.ControlsVisible)
        {
            switch (e.Key)
            {
                case Key.Left:
                    p.SeekByCommand.Execute("-10");
                    break;
                case Key.Right:
                    p.SeekByCommand.Execute("30");
                    break;
                case Key.Up:
                case Key.Down:
                    if (p.IsLive) p.ZapRelative(e.Key == Key.Up ? -1 : 1);
                    else p.NotifyActivity();
                    break;
                case Key.Enter:
                case Key.Space:
                    p.NotifyActivity();
                    break;
                case Key.Escape:
                case Key.Back:
                    // Retour : traité une seule fois, par la demande de retour d'Android (OnBackRequested). Transmis aussi
                    // au lecteur, il fermait la vidéo puis la demande de retour quittait en plus la page.
                    return;
                default:
                    if (PlayerView.HandleKey(vm, e)) e.Handled = true;
                    return;
            }
            e.Handled = true;
            return;
        }
        // Commandes affichées : elles restent visibles tant qu'on s'en sert.
        p.NotifyActivity();
        // Touches médias, chaînes, chiffres (numéro de chaîne) : au lecteur, même commandes affichées.
        if (e.Key is Key.MediaPlayPause or Key.MediaStop or Key.MediaNextTrack or Key.MediaPreviousTrack or Key.PageUp or Key.PageDown
            or (>= Key.D0 and <= Key.D9) or (>= Key.NumPad0 and <= Key.NumPad9))
        {
            if (PlayerView.HandleKey(vm, e)) e.Handled = true;
            return;
        }
        if ((!IsFocusWithin(PlayerHost) || Focused == PlayerHost) && e.Key is Key.Up or Key.Down or Key.Left or Key.Right or Key.Enter)
        {
            FocusPlayPause();
            e.Handled = true;
        }
    }

    /// <summary>Bouton Retour de la télécommande : du plus proche au plus général (dialogue, lecteur, recherche, page
    /// précédente, menu), puis Android referme l'application depuis l'accueil.</summary>
    private void OnBackRequested(object? sender, RoutedEventArgs e)
    {
        if (Vm is not { } vm) return;
        e.Handled = true;
        // Même pression de Retour qui vient de refermer une liste ou un menu (voir OnRootKeyDown) : rien de plus.
        if (Environment.TickCount64 - _popupClosedAt < 350) return;
        // Liste déroulante ou menu ouvert : il se referme d'abord.
        if (this.GetVisualDescendants().OfType<ComboBox>().FirstOrDefault(c => c.IsDropDownOpen) is { } combo)
        {
            combo.IsDropDownOpen = false;
            combo.Focus(NavigationMethod.Directional);
            _popupClosedAt = Environment.TickCount64;
            return;
        }
        // Fenêtre attachée à un bouton (galerie d'avatars…) ou menu contextuel ouverts : refermés d'abord.
        foreach (var c in this.GetVisualDescendants().OfType<Control>())
        {
            if (c is Button { Flyout: { IsOpen: true } flyout } owner)
            {
                flyout.Hide();
                owner.Focus(NavigationMethod.Directional);
                _popupClosedAt = Environment.TickCount64;
                return;
            }
            if (c.ContextMenu is { IsOpen: true } menu)
            {
                menu.Close();
                _popupClosedAt = Environment.TickCount64;
                return;
            }
        }
        if (vm.Dialog is not null) vm.CloseDialog();
        else if (vm.ProfileOverlay is { } overlay)
        {
            if (overlay.CanClose) vm.CloseProfilePicker();
            else e.Handled = false;
        }
        else if (vm.Player.IsOpen)
        {
            var p = vm.Player;
            if (p.IsSidePanelOpen || p.IsTracksPanelOpen) p.IsSidePanelOpen = p.IsTracksPanelOpen = false;
            // Commandes affichées pendant la lecture : elles se masquent ; lecture impossible : le lecteur se ferme.
            else if (p.ControlsVisible && !p.IsPaused && string.IsNullOrEmpty(p.ErrorMessage)) p.ControlsVisible = false;
            else p.Close();
        }
        else if (SearchPanel.IsVisible) CloseSearch(focusMenu: true);
        else if (IsFocusWithin(Menu))
        {
            if (vm.ActiveNav != "home" || vm.CanGoBack)
            {
                vm.Navigate("home");
                FocusSoon(FocusMenuActive);
            }
            else e.Handled = false; // accueil : Android revient à l'écran du téléviseur
        }
        else if (vm.CanGoBack) vm.GoBack();
        else FocusMenuActive();
    }

    // ───────────── Menu ─────────────

    /// <summary>Entrée du menu : la page s'ouvre et la sélection passe dans son contenu.</summary>
    private void OnNavClick(object? sender, RoutedEventArgs e)
    {
        if (Vm is not { } vm || sender is not Control { DataContext: NavItem item }) return;
        CloseSearch(focusMenu: false);
        vm.Navigate(item.Key);
        FocusSoon(FocusContent);
    }

    private void OnSettingsClick(object? sender, RoutedEventArgs e)
    {
        CloseSearch(focusMenu: false);
        Vm?.Navigate("settings");
        FocusSoon(FocusContent);
    }

    private void OnSearchNavClick(object? sender, RoutedEventArgs e)
    {
        SearchPanel.IsVisible = true;
        // Recherche choisie dans le menu : le clavier s'ouvre tout de suite.
        FocusSoon(() =>
        {
            SearchBox.Focus(NavigationMethod.Directional);
            ActivateTextInput(SearchBox);
        });
    }

    /// <summary>Ouvre le clavier à l'écran pour ce champ (rouvert s'il avait été refermé) ; il se désactive quand la
    /// sélection quitte le champ (OnAnyGotFocus).</summary>
    private static void ActivateTextInput(TextBox box)
    {
        if (InputMethod.GetIsInputMethodEnabled(box))
        {
            // Déjà actif mais clavier refermé (Retour) : désactivé puis réactivé pour qu'Android le rouvre.
            box.SetValue(InputMethod.IsInputMethodEnabledProperty, false);
            Dispatcher.UIThread.Post(() => { if (box.IsFocused) box.SetValue(InputMethod.IsInputMethodEnabledProperty, true); });
        }
        else box.SetValue(InputMethod.IsInputMethodEnabledProperty, true);
    }

    private void CloseSearch(bool focusMenu)
    {
        if (!SearchPanel.IsVisible) return;
        SearchPanel.IsVisible = false;
        Vm?.ClearSearchCommand.Execute(null);
        if (focusMenu) FocusSoon(() => SearchNav.Focus(NavigationMethod.Directional));
    }

    private void OnSearchKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && Vm is { } vm && !string.IsNullOrWhiteSpace(vm.SearchText))
        {
            vm.ShowAllResultsCommand.Execute(null);
            SearchPanel.IsVisible = false;
            FocusSoon(FocusContent);
            e.Handled = true;
        }
        else if (e.Key == Key.Down)
        {
            // Du champ vers les premiers résultats.
            if (FirstIn(SearchPanel) is { } first && first != SearchBox && SearchPanel.GetVisualDescendants().OfType<InputElement>()
                    .Where(Selectable).FirstOrDefault(x => x != SearchBox) is { } next)
                next.Focus(NavigationMethod.Directional);
            e.Handled = true;
        }
    }

    /// <summary>Profil : l'écran « Qui regarde ? » (changer de profil, les gérer).</summary>
    private void OnProfileClick(object? sender, RoutedEventArgs e) => Vm?.ShowProfilePicker(null);

    /// <summary>Source : changer, ajouter, actualiser (fenêtre de choix, parcourue avec les flèches).</summary>
    private void OnSourceClick(object? sender, RoutedEventArgs e)
    {
        if (Vm is not { } vm) return;
        var choices = new List<TvChoice>();
        foreach (var src in vm.Sources)
        {
            var source = src;
            choices.Add(new TvChoice(src.Name + "  ·  " + src.KindLabel, "", () => vm.SwitchSourceCommand.Execute(source),
                Current: src.Id == Library.Instance.Source?.Id));
        }
        choices.Add(new TvChoice(Loc.T("Source.MenuAddXtream"), "", () => vm.AddSourceCommand.Execute("xtream")));
        choices.Add(new TvChoice(Loc.T("Source.MenuAddM3u"), "", () => vm.AddSourceCommand.Execute("m3u")));
        choices.Add(new TvChoice(Loc.T("Source.MenuAddMac"), "", () => vm.AddSourceCommand.Execute("stalker")));
        if (Library.Instance.Source is not null)
            choices.Add(new TvChoice(Loc.T("Source.MenuRefresh"), "", () => vm.RefreshCatalogCommand.Execute(null)));
        vm.ShowDialog(new TvChoiceDialogViewModel(vm, Loc.T("Ui.ChangerDeSource"), choices));
    }

    private void OnEditSourceClick(object? sender, RoutedEventArgs e)
    {
        if (Library.Instance.Source is { } src) Vm?.EditSource(src);
    }
}
