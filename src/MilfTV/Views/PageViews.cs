using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using MilfTV.Core;
using Avalonia.Media;
using Avalonia.VisualTree;
using MilfTV.Controls;
using MilfTV.ViewModels;

namespace MilfTV.Views;

public partial class PosterCard : UserControl
{
    public PosterCard() => InitializeComponent();

    /// <summary>Écran étroit : la grille fixe la largeur des affiches ; la carte se mesure comme une petite affiche
    /// (sinon la grille, qui se règle sur la première carte, perdrait des colonnes).</summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        // Seulement pour la mesure de calibrage (toute la largeur) : dans sa case, la carte la remplit normalement.
        if (availableSize.Width > 250 && Compact.Is(this)) availableSize = new Size(96, double.PositiveInfinity);
        return base.MeasureOverride(availableSize);
    }
}

public partial class ChannelTile : UserControl
{
    public ChannelTile() => InitializeComponent();
}

public static class WheelHelper
{
    /// <summary>Molette verticale toujours transmise au défilement de la page (Maj+molette = horizontal).</summary>
    public static void ForwardWheel(ScrollViewer main)
    {
        main.AddHandler(InputElement.PointerWheelChangedEvent, (_, e) =>
        {
            if (e.KeyModifiers.HasFlag(KeyModifiers.Shift)) return;
            if (e.Source is Visual v && FindRowScroller(v, main) is null) return;
            main.Offset = new Vector(main.Offset.X, Math.Clamp(main.Offset.Y - e.Delta.Y * 90, 0, Math.Max(0, main.Extent.Height - main.Viewport.Height)));
            e.Handled = true;
        }, RoutingStrategies.Tunnel);
    }

    private static ScrollViewer? FindRowScroller(Visual v, ScrollViewer main)
    {
        for (var p = v; p is not null && p != main; p = p.GetVisualParent())
            if (p is ScrollViewer sv && sv.VerticalScrollBarVisibility == Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled)
                return sv;
        return null;
    }
}

public partial class HomeView : UserControl
{
    public HomeView()
    {
        InitializeComponent();
        WheelHelper.ForwardWheel(MainScroll);
        // Édition de l'accueil : poignées de déplacement et de largeur des blocs (souris et tactile).
        AddHandler(PointerPressedEvent, OnHandlePressed, RoutingStrategies.Tunnel);
        AddHandler(PointerMovedEvent, OnHandleMoved, RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(PointerReleasedEvent, OnHandleReleased, RoutingStrategies.Tunnel, handledEventsToo: true);

    }

    private HomeViewModel? _vm;

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_vm is not null) _vm.LayoutChanged -= OnLayoutChanged;
        _vm = DataContext as HomeViewModel;
        if (_vm is not null) _vm.LayoutChanged += OnLayoutChanged;
    }

    private DashboardPanel? Dashboard => BlockList.ItemsPanelRoot as DashboardPanel;

    private void OnLayoutChanged() => Dashboard?.InvalidateMeasure();

    // ───────────── Glisser-déposer et largeur des blocs ─────────────

    private enum Gesture { None, Move, Resize }

    private Gesture _gesture;
    private HomeBlockVm? _dragBlock;
    private Control? _dragContainer;
    private Point _startPoint;
    private int _startSpan;
    private (int Line, int Index, bool NewLine)? _drop;

    private void OnHandlePressed(object? sender, PointerPressedEventArgs e)
    {
        if (_vm is not { IsEditing: true } || _gesture != Gesture.None || Dashboard is not { } panel) return;
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        var handle = (e.Source as Visual)?.GetSelfAndVisualAncestors().OfType<Border>()
            .FirstOrDefault(b => b.Classes.Contains("dragHandle") || b.Classes.Contains("resizeHandle"));
        if (handle?.DataContext is not HomeBlockVm block) return;
        _gesture = handle.Classes.Contains("dragHandle") ? Gesture.Move : Gesture.Resize;
        _dragBlock = block;
        _dragContainer = BlockList.ContainerFromItem(block);
        _startPoint = e.GetPosition(panel);
        _startSpan = block.Span;
        _drop = null;
        _captureHandle = handle;
        handle.PointerCaptureLost += OnCaptureLost;
        e.Pointer.Capture(handle);
        e.PreventGestureRecognition();
        e.Handled = true;
    }

    private Border? _captureHandle;

    /// <summary>Capture perdue (fenêtre quittée, bloc reconstruit) : le geste est abandonné.</summary>
    private void OnCaptureLost(object? sender, PointerCaptureLostEventArgs e) => EndGesture(commit: false);

    private void OnHandleMoved(object? sender, PointerEventArgs e)
    {
        if (_gesture == Gesture.None || _dragBlock is null || Dashboard is not { } panel) return;
        e.PreventGestureRecognition();
        var p = e.GetPosition(panel);
        if (_gesture == Gesture.Resize)
        {
            if (panel.ColumnStep > 0 && !panel.IsCompact)
                _vm?.ResizeBlock(_dragBlock.Block, _startSpan + (int)Math.Round((p.X - _startPoint.X) / panel.ColumnStep));
        }
        else
        {
            if (_dragContainer is not null)
            {
                _dragContainer.RenderTransform = new TranslateTransform(p.X - _startPoint.X, p.Y - _startPoint.Y);
                _dragContainer.ZIndex = 10;
                _dragContainer.Opacity = 0.75;
            }
            _drop = DropTarget(panel, p);
            ShowMarker(panel);
            AutoScroll(e.GetPosition(MainScroll).Y);
        }
        e.Handled = true;
    }

    private void OnHandleReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_gesture == Gesture.None) return;
        EndGesture(commit: true);
        e.Pointer.Capture(null);
        e.Handled = true;
    }

    private void EndGesture(bool commit)
    {
        if (_gesture == Gesture.None) return;
        if (_captureHandle is not null) _captureHandle.PointerCaptureLost -= OnCaptureLost;
        _captureHandle = null;
        var gesture = _gesture;
        var block = _dragBlock;
        var drop = _drop;
        _gesture = Gesture.None;
        _dragBlock = null;
        _drop = null;
        if (_dragContainer is not null)
        {
            _dragContainer.RenderTransform = null;
            _dragContainer.ZIndex = 0;
            _dragContainer.Opacity = 1;
            _dragContainer = null;
        }
        DropMarker.IsVisible = false;
        if (commit && gesture == Gesture.Move && block is not null && drop is { } d)
            _vm?.MoveBlock(block.Block, d.Line, d.Index, d.NewLine);
    }

    /// <summary>Place du bloc lâché au point <paramref name="p"/> : en haut ou en bas d'une ligne, une nouvelle ligne ;
    /// au milieu, à côté des blocs de cette ligne (selon la position horizontale). Écran étroit : toujours une ligne.</summary>
    private (int Line, int Index, bool NewLine)? DropTarget(DashboardPanel panel, Point p)
    {
        var lines = panel.Geometry;
        if (lines.Count == 0) return (0, 0, true);
        if (p.Y < lines[0].Top) return (lines[0].Line, 0, true);
        if (p.Y > lines[^1].Bottom) return (lines[^1].Line + 1, 0, true);
        for (var i = 0; i < lines.Count; i++)
        {
            var l = lines[i];
            var nextTop = i + 1 < lines.Count ? lines[i + 1].Top : double.MaxValue;
            if (p.Y > l.Bottom && p.Y < nextTop) return (l.Line + 1, 0, true); // entre deux lignes
            if (p.Y < l.Top || p.Y > l.Bottom) continue;
            var h = l.Bottom - l.Top;
            if (panel.IsCompact)
            {
                // Écran étroit : chaque bloc est seul sur sa ligne affichée (même s'il partage une ligne de la disposition).
                var rect = l.Blocks[0].Bounds;
                return p.Y < rect.Center.Y ? (l.Line, 0, true) : (l.Line + 1, 0, true);
            }
            var zone = Math.Clamp(h * 0.22, 14, 60);
            if (p.Y < l.Top + zone) return (l.Line, 0, true);
            if (p.Y > l.Bottom - zone) return (l.Line + 1, 0, true);
            var index = l.Blocks.Count(b => b.Block != _dragBlock && b.Bounds.Center.X < p.X);
            return (l.Line, index, false);
        }
        return null;
    }

    /// <summary>Repère de dépôt : trait horizontal (nouvelle ligne) ou vertical (à côté d'un bloc).</summary>
    private void ShowMarker(DashboardPanel panel)
    {
        if (_drop is not { } d || panel.Geometry.Count == 0)
        {
            DropMarker.IsVisible = false;
            return;
        }
        var lines = panel.Geometry;
        var origin = panel.TranslatePoint(new Point(0, 0), DropMarker.Parent as Visual ?? this) ?? new Point(0, 0);
        double x, y, w, h;
        if (d.NewLine)
        {
            var before = lines.FirstOrDefault(l => l.Line >= d.Line);
            var after = lines.LastOrDefault(l => l.Line < d.Line);
            y = before is null ? after!.Bottom + 8 : after is null ? before.Top - 12 : (after.Bottom + before.Top) / 2 - 2;
            x = 0;
            w = panel.Bounds.Width;
            h = 4;
        }
        else
        {
            var line = lines.First(l => l.Line == d.Line);
            var others = line.Blocks.Where(b => b.Block != _dragBlock).ToList();
            x = others.Count == 0 ? line.Blocks[0].Bounds.Left - 2
                : d.Index <= 0 ? others[0].Bounds.Left - panel.ColumnGap / 2 - 2
                : d.Index >= others.Count ? others[^1].Bounds.Right + panel.ColumnGap / 2 - 2
                : (others[d.Index - 1].Bounds.Right + others[d.Index].Bounds.Left) / 2 - 2;
            y = line.Top;
            w = 4;
            h = line.Bottom - line.Top;
        }
        Canvas.SetLeft(DropMarker, origin.X + x);
        Canvas.SetTop(DropMarker, origin.Y + y);
        DropMarker.Width = w;
        DropMarker.Height = h;
        DropMarker.IsVisible = true;
    }

    /// <summary>Défilement automatique quand le bloc approche du haut ou du bas de la page.</summary>
    private void AutoScroll(double y)
    {
        var height = MainScroll.Bounds.Height;
        var step = y < 60 ? -24 : y > height - 60 ? 24 : 0;
        if (step == 0) return;
        var max = Math.Max(0, MainScroll.Extent.Height - MainScroll.Viewport.Height);
        MainScroll.Offset = new Vector(MainScroll.Offset.X, Math.Clamp(MainScroll.Offset.Y + step, 0, max));
    }
}

public partial class LiveView : UserControl
{
    public LiveView()
    {
        InitializeComponent();
        SizeChanged += (_, e) =>
        {
            // Fenêtre étroite (petit portable) : on cache le panneau d'informations et on resserre les catégories.
            var narrow = e.NewSize.Width < 1060;
            var compact = Compact.Is(this);
            InfoPanel.IsVisible = !narrow;
            LayoutRoot.ColumnDefinitions[2].Width = narrow ? new GridLength(0) : new GridLength(400);
            LayoutRoot.ColumnDefinitions[0].Width = compact ? new GridLength(0) : new GridLength(e.NewSize.Width < 900 ? 220 : 270);
        };
    }

    private LiveViewModel? Vm => DataContext as LiveViewModel;

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_subscribed is not null) _subscribed.PropertyChanged -= OnVmPropertyChanged;
        _subscribed = Vm;
        if (_subscribed is not null) _subscribed.PropertyChanged += OnVmPropertyChanged;
    }

    private LiveViewModel? _subscribed;

    private void OnVmPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs a)
    {
        if (a.PropertyName == nameof(LiveViewModel.SelectedChannel) && _subscribed?.SelectedChannel is { } ch)
            Avalonia.Threading.Dispatcher.UIThread.Post(() => ChannelList.ScrollIntoView(ch));
    }

    private void OnChannelDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (e.Source is Visual v && v.FindAncestorOfType<Button>() is not null) return;
        Vm?.PlayCommand.Execute(null);
    }

    /// <summary>Écran étroit (téléphone) : pas de panneau d'informations, un appui lance la chaîne.</summary>
    private void OnChannelTapped(object? sender, TappedEventArgs e)
    {
        if (!Compact.Is(this)) return;
        if (e.Source is Visual v && v.FindAncestorOfType<Button>() is not null) return;
        Vm?.PlayCommand.Execute(null);
    }

    private void OnChannelKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            Vm?.PlayCommand.Execute(null);
            e.Handled = true;
        }
    }
}

public partial class VodBrowserView : UserControl
{
    public VodBrowserView()
    {
        InitializeComponent();
        // Écran étroit : nombre de colonnes fixe (3 affiches), la largeur des affiches suit l'écran.
        GridScroll.SizeChanged += (_, _) => { if (Vm is { } vm) ApplyLayout(vm); };
        AttachedToVisualTree += (_, _) => Avalonia.Threading.Dispatcher.UIThread.Post(() => { if (Vm is { } vm) ApplyLayout(vm); },
            Avalonia.Threading.DispatcherPriority.Background);
    }

    private VodBrowserViewModel? Vm => DataContext as VodBrowserViewModel;

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_subscribed is not null) _subscribed.PropertyChanged -= OnVmPropertyChanged;
        _subscribed = Vm;
        if (_subscribed is null) return;
        ApplyLayout(_subscribed);
        _subscribed.PropertyChanged += OnVmPropertyChanged;
    }

    private VodBrowserViewModel? _subscribed;

    private void OnVmPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs a)
    {
        if (_subscribed is not { } vm) return;
        if (a.PropertyName is nameof(VodBrowserViewModel.CardWidth)) ApplyLayout(vm);
        else if (a.PropertyName is nameof(VodBrowserViewModel.Items)) GridScroll.Offset = default;
    }

    private void ApplyLayout(VodBrowserViewModel vm)
    {
        if (Repeater.Layout is not UniformGridLayout l) return;
        if (Compact.Is(this) && GridScroll.Bounds.Width > 0)
        {
            // Nombre de colonnes imposé ; la grille répartit ensuite toute la largeur entre les affiches.
            var columns = GridScroll.Bounds.Width - 24 >= 330 ? 3 : 2;
            l.MaximumRowsOrColumns = columns;
            l.MinColumnSpacing = 12;
            l.MinRowSpacing = 16;
            l.MinItemWidth = 90;
            l.MinItemHeight = 96 * 1.5 + 48;
            l.ItemsStretch = UniformGridLayoutItemsStretch.Fill;
            return;
        }
        l.MaximumRowsOrColumns = int.MaxValue;
        l.ItemsStretch = UniformGridLayoutItemsStretch.Uniform;
        l.MinColumnSpacing = 20;
        l.MinRowSpacing = 22;
        // Téléviseur : affiches un peu plus petites, cinq par rangée sur un écran 1080p.
        var scale = Core.Platform.IsTv ? 0.78 : 1;
        l.MinItemWidth = Math.Round(vm.CardWidth * scale);
        l.MinItemHeight = Math.Round(vm.CardHeight * scale) + 56;
    }

    private void OnItemClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Control { DataContext: CatalogItem item }) Vm?.OpenCommand.Execute(item);
    }
}

internal static class VisualExt
{
    public static Visual? GetVisualParent(this Visual v) => Avalonia.VisualTree.VisualExtensions.GetVisualParent(v);

    public static T? FindAncestorOfType<T>(this Visual v) where T : Visual
    {
        for (var p = v.GetVisualParent(); p is not null; p = p.GetVisualParent())
            if (p is T t) return t;
        return null;
    }
}
