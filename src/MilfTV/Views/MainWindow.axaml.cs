using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using MilfTV.Core;
using MilfTV.Data;
using MilfTV.ViewModels;

namespace MilfTV.Views;

public partial class MainWindow : Window
{
    private WindowState _beforeFullscreen = WindowState.Normal;
    private PixelPoint _restorePosition;
    private Size _restoreSize;
    private bool _hasRestoreBounds;

    public MainWindow()
    {
        InitializeComponent();
        InitThemeTransition();
        // Scénarios de test : ne pas voler le focus à l'utilisateur.
        if (DevScript.IsEnabled) ShowActivated = false;
        var s = SettingsStore.Current;
        if (s.WindowWidth is > 600 && s.WindowHeight is > 400)
        {
            Width = s.WindowWidth.Value;
            Height = s.WindowHeight.Value;
        }
        if (s.WindowMaximized) WindowState = WindowState.Maximized;

        try
        {
            var ico = Path.Combine(AppContext.BaseDirectory, "milftv.ico");
            if (File.Exists(ico)) Icon = new WindowIcon(ico);
            else Icon = new WindowIcon(Avalonia.Platform.AssetLoader.Open(new Uri("avares://MilfTV/Assets/milftv.ico")));
        }
        catch { /* icône facultative */ }

        FitToScreen();
        // Fenêtre affichée et dessinée : le mode d'affichage fonctionne, le témoin de démarrage est retiré.
        Opened += (_, _) => DispatcherTimer.RunOnce(() =>
        {
            try { File.Delete(Program.RenderGuardPath); } catch { /* facultatif */ }
            if (Program.RenderFallbackHappened && Vm is { } vm)
                vm.Toast(Localization.Loc.T("Settings.SmoothRenderingOffTitle"), Localization.Loc.T("Settings.SmoothRenderingOffMsg"), true);
            // Sauvegarde restaurée (ou échec) au démarrage.
            if (Vm is { } main)
            {
                if (Core.Backup.RestoredAtStartup is { } m)
                    main.Toast(Localization.Loc.T("Backup.RestoredTitle"), Localization.Loc.T("Backup.RestoredMsg", m.Created.LocalDateTime.ToString("g", Localization.Loc.Culture)));
                else if (Core.Backup.RestoreError is { } err)
                    main.Toast(Localization.Loc.T("Backup.RestoreFailed"), err, true);
                main.AnnounceUpdateIfNeeded();
                main.OfferDesktopShortcutIfNeeded();
            }
        }, TimeSpan.FromSeconds(3));
        AddHandler(KeyDownEvent, OnPreviewKeyDown, RoutingStrategies.Tunnel);
        AddHandler(PointerPressedEvent, OnPreviewPointerPressed, RoutingStrategies.Tunnel);
        InitTrailerLayers();
        InitMiniPlayer();
        Library.Instance.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(Library.IsLoading) or nameof(Library.Catalog) or nameof(Library.Error))
                UpdateOverlays();
        };
        Theming.ThemeService.Changed += ApplyThemeLayout;
        ApplyThemeLayout();
    }

    // ───────────── Thème : position du menu, fond, taille générale ─────────────

    private string _navPosition = "left";
    private bool _layoutApplied;

    /// <summary>Menu à gauche, en icônes seules (rail) ou en haut ; fond dégradé ou image ; zoom de l'interface.</summary>
    private void ApplyThemeLayout()
    {
        var pos = Theming.ThemeService.Nav?.Position is "rail" or "top" ? Theming.ThemeService.Nav.Position : "left";
        if (pos != _navPosition || !_layoutApplied)
        {
            _navPosition = pos;
            _layoutApplied = true;
            AppLayer.Classes.Set("navRail", pos == "rail");
            AppLayer.Classes.Set("navTop", pos == "top");
            AppLayer.ColumnDefinitions[0].Width = new GridLength(pos switch { "rail" => 84, "top" => 0, _ => 236 });
            Sidebar.IsVisible = pos != "top";
            TopNav.IsVisible = TopTools.IsVisible = pos == "top";
            // Menu habituel : la recherche reste centrée (200 de chaque côté) ; menu en haut : elle prend la place restante.
            TopLeft.MinWidth = TopRight.MinWidth = pos == "top" ? 0 : 200;
            SearchHost.MaxWidth = pos == "top" ? 380 : 560;
            SearchHost.HorizontalAlignment = pos == "top" ? Avalonia.Layout.HorizontalAlignment.Stretch : Avalonia.Layout.HorizontalAlignment.Center;
        }
        else _navPosition = pos;

        FitTopBar();

        var backdrop = Theming.ThemeService.Backdrop;
        BackdropLayer.Background = backdrop;
        BackdropLayer.IsVisible = backdrop is not null;
        BackdropShade.Opacity = Theming.ThemeService.BackdropDim;
        BackdropShade.IsVisible = backdrop is not null && Theming.ThemeService.BackdropDim > 0;

        var zoom = Theming.ThemeService.Zoom;
        AppZoom.Zoom = zoom;
    }

    /// <summary>Menu en haut : le champ de recherche prend une largeur fixe (sinon son texte d'invitation, très long,
    /// repousse le menu) et se resserre sur une fenêtre étroite, où le nom à côté du logo disparaît.</summary>
    private void FitTopBar()
    {
        if (_navPosition != "top")
        {
            SearchHost.IsVisible = true;
            TopLogoText.IsVisible = true;
            return;
        }
        // Après la mise en page (entrées du menu reconstruites, bouton Retour apparu…).
        Dispatcher.UIThread.Post(FitTopBarNow, DispatcherPriority.Loaded);
    }

    /// <summary>Menu en haut, fenêtre étroite : le nom à côté du logo, puis la recherche, laissent leur place au menu.</summary>
    private void FitTopBarNow()
    {
        if (_navPosition != "top" || TopBar.Bounds.Width <= 0) return;
        TopLogoText.IsVisible = true;
        SearchHost.IsVisible = true;
        double Needed(Control c)
        {
            c.Measure(Size.Infinity);
            return c.DesiredSize.Width;
        }
        var free = TopBar.Bounds.Width - Needed(TopLeft) - Needed(TopRight);
        if (free < 240)
        {
            free += TopLogoText.DesiredSize.Width + 9;
            TopLogoText.IsVisible = false;
        }
        SearchHost.IsVisible = free >= 140;
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        FitTopBar();
    }

    /// <summary>Bouton d'où s'ouvrent les menus du profil et de la source (barre latérale, ou barre du haut).</summary>
    private Control ProfileAnchor => _navPosition == "top" ? TopProfileButton : ProfileButton;
    private Control SourceAnchor => _navPosition == "top" ? TopSourceButton : SourceButton;

    private MainViewModel? Vm => DataContext as MainViewModel;

    /// <summary>Taille de départ adaptée à l'écran : jamais plus grande que la zone utile (barre des tâches exclue),
    /// et taille minimale réduite sur les petits écrans (portable 1366 × 768 en 125 %).</summary>
    private void FitToScreen()
    {
        try
        {
            if (Screens.Primary is not { } screen) return;
            var area = screen.WorkingArea;
            var maxW = area.Width / screen.Scaling;
            var maxH = area.Height / screen.Scaling;
            MinWidth = Math.Min(MinWidth, Math.Floor(maxW));
            MinHeight = Math.Min(MinHeight, Math.Floor(maxH));
            var tooBig = Width > maxW * 0.95 || Height > maxH * 0.95;
            Width = Math.Min(Width, Math.Floor(maxW * 0.95));
            Height = Math.Min(Height, Math.Floor(maxH * 0.95));
            // Écran plus petit que la taille de confort : on ouvre directement en plein écran de travail.
            if (tooBig && (maxW < 1280 || maxH < 760) && WindowState == WindowState.Normal) WindowState = WindowState.Maximized;
        }
        catch { /* taille par défaut */ }
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (Vm is { } vm)
        {
            vm.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(MainViewModel.IsFullscreen)) ApplyFullscreen(vm.IsFullscreen);
                if (args.PropertyName == nameof(MainViewModel.CurrentPage)) UpdateOverlays();
                if (args.PropertyName is nameof(MainViewModel.CanGoBack) or nameof(MainViewModel.NavPosition)) FitTopBar();
            };
            WatchTrailerState(vm);
        }
        UpdateOverlays();
    }

    private void UpdateOverlays()
    {
        var lib = Library.Instance;
        FirstLoad.IsVisible = lib.IsLoading && lib.Catalog is null;
        // Les Paramètres restent accessibles (source à corriger, configuration distante…) : l'erreur ne les recouvre pas.
        LoadError.IsVisible = !lib.IsLoading && lib.Catalog is null && lib.Error is not null && lib.Source is not null
                              && Vm?.CurrentPage is not ViewModels.SettingsViewModel;
    }

    private void ApplyFullscreen(bool fullscreen)
    {
        if (fullscreen)
        {
            if (WindowState != WindowState.FullScreen)
            {
                _beforeFullscreen = WindowState;
                // Mémorise la position et la taille exactes pour revenir à la fenêtre d'origine.
                _hasRestoreBounds = WindowState == WindowState.Normal;
                if (_hasRestoreBounds)
                {
                    _restorePosition = Position;
                    _restoreSize = ClientSize;
                }
            }
            ExtendClientAreaToDecorationsHint = false;
            WindowState = WindowState.FullScreen;
        }
        else if (WindowState == WindowState.FullScreen)
        {
            var target = _beforeFullscreen == WindowState.FullScreen ? WindowState.Normal : _beforeFullscreen;
            WindowState = target;
            ExtendClientAreaToDecorationsHint = true;
            if (target == WindowState.Normal && _hasRestoreBounds)
            {
                void Restore()
                {
                    if (WindowState != WindowState.Normal) WindowState = WindowState.Normal;
                    Width = _restoreSize.Width;
                    Height = _restoreSize.Height;
                    Position = _restorePosition;
                }
                Restore();
                Dispatcher.UIThread.Post(Restore, DispatcherPriority.Background);
            }
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == WindowStateProperty && Vm is { } vm)
        {
            var fs = WindowState == WindowState.FullScreen;
            if (!fs && !ExtendClientAreaToDecorationsHint) ExtendClientAreaToDecorationsHint = true;
            if (vm.IsFullscreen != fs) vm.IsFullscreen = fs;
        }
    }

    /// <summary>Zone de titre (barre du haut, logo, barre du lecteur) : glisser déplace la fenêtre, double-clic l'agrandit.
    /// Les boutons et le champ de recherche gardent leurs clics : ils traitent l'appui avant qu'il n'arrive ici.</summary>
    private void OnDragPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Handled || WindowState == WindowState.FullScreen || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        e.Handled = true;
        if (DragProbe)
        {
            Log.Info($"DevScript zone de titre : déplacement depuis {(sender as Control)?.Name ?? sender?.GetType().Name} ({(e.Source as Control)?.GetType().Name}) clics={e.ClickCount}");
            return;
        }
        if (e.ClickCount == 2) WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        else BeginMoveDrag(e);
    }

    /// <summary>Scénarios de test : l'appui dans la zone de titre est journalisé au lieu de déplacer la fenêtre.</summary>
    internal static bool DragProbe { get; set; }

    /// <summary>Barre latérale : sa bande du haut (même hauteur que la barre supérieure) fait aussi partie de la zone de titre.</summary>
    private void OnSidebarPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetPosition(Sidebar).Y < 56) OnDragPressed(sender, e);
    }

    private void OnPreviewPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var props = e.GetCurrentPoint(this).Properties;
        if (props.IsXButton1Pressed)
        {
            Vm?.GoBack();
            e.Handled = true;
        }
    }

    private void OnScrimPressed(object? sender, PointerPressedEventArgs e)
    {
        // Haut de la fenêtre : on peut toujours la déplacer, même avec une fenêtre de dialogue ouverte.
        if (e.GetPosition(this).Y < 44 && WindowState != WindowState.FullScreen)
        {
            OnDragPressed(sender, e);
            return;
        }
        if (e.Source == sender && Vm?.Dialog is not SourceEditorViewModel) Vm?.CloseDialog();
    }

    private void OnPreviewKeyDown(object? sender, KeyEventArgs e)
    {
        var vm = Vm;
        if (vm is null) return;

        if (vm.Dialog is PinDialogViewModel pin)
        {
            if (e.Key is >= Key.D0 and <= Key.D9) { pin.Digit(((int)(e.Key - Key.D0)).ToString()); e.Handled = true; }
            else if (e.Key is >= Key.NumPad0 and <= Key.NumPad9) { pin.Digit(((int)(e.Key - Key.NumPad0)).ToString()); e.Handled = true; }
            else if (e.Key == Key.Back) { pin.Backspace(); e.Handled = true; }
            else if (e.Key == Key.Escape) { vm.CloseDialog(); e.Handled = true; }
            return;
        }
        if (vm.Dialog is not null)
        {
            if (e.Key == Key.Escape) { vm.CloseDialog(); e.Handled = true; }
            return;
        }

        // Aperçu au survol : Échap le ferme.
        if (e.Key == Key.Escape && PosterPreviewController.Current is { IsOpen: true } preview)
        {
            preview.Close();
            e.Handled = true;
            return;
        }

        if (e.Key == Key.F11)
        {
            vm.IsFullscreen = !vm.IsFullscreen;
            e.Handled = true;
            return;
        }

        if (vm.IsTrailerOpen)
        {
            HandleTrailerKey(vm, e);
            return;
        }

        if (vm.Player.IsFullView)
        {
            if (PlayerView.HandleKey(vm, e)) e.Handled = true;
            return;
        }
        // Mini-lecteur : le clavier sert à l'application, sauf la touche multimédia lecture / pause.
        if (vm.Player.IsMini && e.Key == Key.MediaPlayPause)
        {
            vm.Player.TogglePauseCommand.Execute(null);
            e.Handled = true;
            return;
        }

        if (e.Key == Key.F && e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            SearchBox.Focus();
            SearchBox.SelectAll();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && !(e.Source is TextBox tb && tb != SearchBox && !string.IsNullOrEmpty(tb.Text)))
        {
            if (vm.IsSearchOpen || !string.IsNullOrEmpty(vm.SearchText) && FocusManager?.GetFocusedElement() == SearchBox)
            {
                vm.ClearSearchCommand.Execute(null);
                Focus();
            }
            else vm.GoBack();
            e.Handled = true;
        }
        else if (e.Key == Key.Left && e.KeyModifiers.HasFlag(KeyModifiers.Alt))
        {
            vm.GoBack();
            e.Handled = true;
        }
    }

    private void OnSearchKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && Vm is { } vm)
        {
            vm.ShowAllResultsCommand.Execute(null);
            e.Handled = true;
        }
    }

    private void OnSourceButtonClick(object? sender, RoutedEventArgs e)
    {
        if (Vm is not { } vm) return;
        var menu = new MenuFlyout { Placement = PlacementMode.TopEdgeAlignedLeft };
        foreach (var src in vm.Sources)
        {
            var active = src.Id == Library.Instance.Source?.Id;
            menu.Items.Add(new MenuItem
            {
                Header = (active ? "✓  " : "     ") + src.Name + "  ·  " + src.KindLabel,
                Command = vm.SwitchSourceCommand,
                CommandParameter = src,
                FontWeight = active ? Avalonia.Media.FontWeight.SemiBold : Avalonia.Media.FontWeight.Normal,
            });
        }
        if (vm.Sources.Count > 0) menu.Items.Add(new Separator());
        menu.Items.Add(new MenuItem { Header = Localization.Loc.T("Source.MenuAddXtream"), Command = vm.AddSourceCommand, CommandParameter = "xtream" });
        menu.Items.Add(new MenuItem { Header = Localization.Loc.T("Source.MenuAddM3u"), Command = vm.AddSourceCommand, CommandParameter = "m3u" });
        menu.Items.Add(new MenuItem { Header = Localization.Loc.T("Source.MenuAddMac"), Command = vm.AddSourceCommand, CommandParameter = "stalker" });
        if (Library.Instance.Source is not null)
        {
            menu.Items.Add(new Separator());
            menu.Items.Add(new MenuItem { Header = Localization.Loc.T("Source.MenuRefresh"), Command = vm.RefreshCatalogCommand });
        }
        if (_navPosition == "top") menu.Placement = PlacementMode.BottomEdgeAlignedRight;
        menu.ShowAt(SourceAnchor);
    }

    /// <summary>Menu du profil actif : modifier le profil ou son avatar, ses réglages, changer de profil, se déconnecter.</summary>
    private void OnProfileButtonClick(object? sender, RoutedEventArgs e) => OpenProfileMenu();

    private Flyout? _profileMenu;

    internal void OpenProfileMenu()
    {
        if (Vm is not { } vm) return;
        var menu = new ProfileMenuViewModel(vm);
        var flyout = new Flyout
        {
            Placement = PlacementMode.TopEdgeAlignedLeft,
            Content = new ProfileMenuView { DataContext = menu },
        };
        flyout.FlyoutPresenterClasses.Add("profileMenu");
        menu.CloseRequested += () => flyout.Hide();
        _profileMenu = flyout;
        if (_navPosition == "top") flyout.Placement = PlacementMode.BottomEdgeAlignedRight;
        flyout.ShowAt(ProfileAnchor);
    }

    private void OnEditSourceClick(object? sender, RoutedEventArgs e)
    {
        if (Library.Instance.Source is { } src) Vm?.EditSource(src);
    }

    private bool _closeConfirmed;

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        // Enregistrement en cours ou imminent : on demande confirmation (il ne peut se faire que MilfTV ouvert).
        if (!_closeConfirmed && Vm is { } main)
        {
            bool interrupt;
            try { interrupt = main.Recorder.ClosingWouldInterrupt; } catch { interrupt = false; }
            if (interrupt)
            {
                e.Cancel = true;
                _ = ConfirmCloseAsync(main);
                return;
            }
        }
        var s = SettingsStore.Current;
        s.WindowMaximized = WindowState == WindowState.Maximized;
        if (WindowState == WindowState.Normal)
        {
            s.WindowWidth = Width;
            s.WindowHeight = Height;
        }
        Vm?.Shutdown();
        base.OnClosing(e);
    }

    private async Task ConfirmCloseAsync(MainViewModel main)
    {
        if (await main.ConfirmAsync(Localization.Loc.T("Rec.CloseTitle"), Localization.Loc.T("Rec.CloseMessage"), Localization.Loc.T("Rec.CloseConfirm")))
        {
            _closeConfirmed = true;
            Close();
        }
        // Fermeture annulée : un « Redémarrer pour installer » demandé avant ne doit pas relancer MilfTV plus tard.
        else Core.Updates.RestartRequested = false;
    }

    protected override void OnClosed(EventArgs e)
    {
        // Fermeture normale : le mode d'affichage a fonctionné (même si la fenêtre a été fermée très vite).
        try { File.Delete(Program.RenderGuardPath); } catch { /* facultatif */ }
        base.OnClosed(e);
        // Le contexte de rendu est libéré avec la vue ; on peut détruire le moteur.
        Dispatcher.UIThread.Post(() =>
        {
            try { Vm?.Player.Engine.Dispose(); } catch { /* fermeture */ }
        });
    }

    // ───────────── Fondu enchaîné des changements de thème ─────────────

    /// <summary>Durée du fondu (modifiable par les scénarios de test).</summary>
    internal static int ThemeFadeMs { get; set; } = 380;
    private WriteableBitmap? _themeFadeBitmap;
    private bool _windowShown;

    private void InitThemeTransition()
    {
        Opened += (_, _) => _windowShown = true;
        Theming.ThemeService.Transition = RunThemeTransition;
    }

    /// <summary>Clair / sombre ou thème graphique : l'écran d'avant (le contenu de l'application) est figé dans une
    /// image posée par-dessus, le nouveau thème s'applique dessous, puis l'image s'efface. Fluide quel que soit le
    /// nombre d'éléments, couleurs internes des contrôles comprises. Sans fondu si Windows désactive les animations.</summary>
    private void RunThemeTransition(Action apply)
    {
        var layer = AppLayer;
        if (!_windowShown || !IsVisible || WindowState == WindowState.Minimized || !layer.IsVisible
            || layer.Bounds.Width < 1 || layer.Bounds.Height < 1 || _themeFadeBitmap is not null || !SystemAnimationsEnabled())
        {
            apply();
            return;
        }
        try
        {
            var scale = RenderScaling;
            // Copie de la fenêtre entière : rendre un calque seul appliquerait l'échelle d'affichage deux fois.
            var size = new PixelSize(Math.Max(1, (int)Math.Ceiling(Bounds.Width * scale)), Math.Max(1, (int)Math.Ceiling(Bounds.Height * scale)));
            // Rendu à l'échelle de l'écran, puis copie des pixels dans une image ordinaire : affichée directement,
            // une RenderTargetBitmap à 175 % apparaît agrandie ; l'image ordinaire est simplement étirée à la fenêtre.
            using var rtb = new RenderTargetBitmap(size, new Vector(96 * scale, 96 * scale));
            rtb.Render(this);
            var bmp = new WriteableBitmap(size, new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
            using (var fb = bmp.Lock()) rtb.CopyPixels(new PixelRect(size), fb.Address, fb.RowBytes * size.Height, fb.RowBytes);
            _themeFadeBitmap = bmp;
            ThemeFade.Transitions = null;
            ThemeFade.Source = bmp;
            ThemeFade.Opacity = 1;
            ThemeFade.IsVisible = true;
        }
        catch (Exception ex)
        {
            Log.Warn("Transition de thème : " + ex.Message);
            EndThemeFade();
            apply();
            return;
        }
        apply();
        // Le nouveau thème est dessiné sous l'image ; l'effacement part au rendu suivant.
        Dispatcher.UIThread.Post(() =>
        {
            ThemeFade.Transitions = new Transitions
            {
                new DoubleTransition { Property = OpacityProperty, Duration = TimeSpan.FromMilliseconds(ThemeFadeMs), Easing = new CubicEaseInOut() },
            };
            ThemeFade.Opacity = 0;
            DispatcherTimer.RunOnce(EndThemeFade, TimeSpan.FromMilliseconds(ThemeFadeMs + 60));
        }, DispatcherPriority.Background);
    }

    private void EndThemeFade()
    {
        ThemeFade.IsVisible = false;
        ThemeFade.Transitions = null;
        ThemeFade.Source = null;
        _themeFadeBitmap?.Dispose();
        _themeFadeBitmap = null;
    }

    /// <summary>Réglage Windows « Effets d'animation » (accessibilité) : désactivé, pas de fondu.</summary>
    private static bool SystemAnimationsEnabled()
    {
        try
        {
            var enabled = true;
            return !OperatingSystem.IsWindows() || !SystemParametersInfo(0x1042 /* SPI_GETCLIENTAREAANIMATION */, 0, ref enabled, 0) || enabled;
        }
        catch
        {
            return true;
        }
    }

    [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
    private static extern bool SystemParametersInfo(uint action, uint param, ref bool value, uint winIni);
}
