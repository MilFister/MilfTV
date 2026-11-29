using Avalonia;
using Avalonia.Controls;
using MilfTV.ViewModels;
using MilfTV.Views;

namespace MilfTV.Controls;

/// <summary>Grille de l'accueil : 12 colonnes, les blocs d'une même ligne côte à côte selon leur largeur, les lignes
/// les unes sous les autres. Écran étroit : un bloc par ligne, sur toute la largeur. Garde la géométrie des lignes
/// pour le glisser-déposer de l'éditeur.</summary>
public sealed class DashboardPanel : Panel
{
    public static readonly StyledProperty<double> ColumnGapProperty = AvaloniaProperty.Register<DashboardPanel, double>(nameof(ColumnGap), 24);
    public static readonly StyledProperty<double> LineGapProperty = AvaloniaProperty.Register<DashboardPanel, double>(nameof(LineGap), 30);

    public double ColumnGap { get => GetValue(ColumnGapProperty); set => SetValue(ColumnGapProperty, value); }
    public double LineGap { get => GetValue(LineGapProperty); set => SetValue(LineGapProperty, value); }

    static DashboardPanel() => AffectsMeasure<DashboardPanel>(ColumnGapProperty, LineGapProperty);

    /// <summary>Ligne affichée : rang dans la disposition, limites verticales et blocs (avec leur rectangle).</summary>
    public sealed record LineGeometry(int Line, double Top, double Bottom, List<(HomeBlockVm Block, Rect Bounds)> Blocks);

    /// <summary>Géométrie du dernier placement (coordonnées du panneau).</summary>
    public IReadOnlyList<LineGeometry> Geometry => _geometry;
    private readonly List<LineGeometry> _geometry = new();

    /// <summary>Largeur d'une colonne (bord compris), pour convertir un déplacement horizontal en colonnes.</summary>
    public double ColumnStep { get; private set; }

    public bool IsCompact => Compact.Is(this);

    private static HomeBlockVm? Vm(Control c) => c.DataContext as HomeBlockVm;

    private List<List<Control>> Lines()
    {
        var shown = Children.Where(c => Vm(c) is { IsShown: true }).ToList();
        if (IsCompact) return shown.Select(c => new List<Control> { c }).ToList();
        return shown.GroupBy(c => Vm(c)!.Line).OrderBy(g => g.Key).Select(g => g.ToList()).ToList();
    }

    private double Col(double width) => Math.Max(1, (width - ColumnGap * 11) / 12);
    private double BlockWidth(double col, int span) => col * span + ColumnGap * (span - 1);

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsInfinity(availableSize.Width) ? 1200 : availableSize.Width;
        var col = Col(width);
        var height = 0.0;
        var first = true;
        foreach (var c in Children.Where(c => Vm(c) is not { IsShown: true })) c.Measure(new Size(0, 0));
        foreach (var line in Lines())
        {
            var lineHeight = 0.0;
            foreach (var c in line)
            {
                var w = IsCompact ? width : BlockWidth(col, Math.Clamp(Vm(c)!.Span, 1, 12));
                c.Measure(new Size(w, double.PositiveInfinity));
                lineHeight = Math.Max(lineHeight, c.DesiredSize.Height);
            }
            if (lineHeight <= 0) continue;
            height += (first ? 0 : LineGap) + lineHeight;
            first = false;
        }
        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var col = Col(finalSize.Width);
        ColumnStep = col + ColumnGap;
        _geometry.Clear();
        foreach (var c in Children.Where(c => Vm(c) is not { IsShown: true })) c.Arrange(new Rect(0, 0, 0, 0));
        var y = 0.0;
        var first = true;
        foreach (var line in Lines())
        {
            var lineHeight = line.Max(c => c.DesiredSize.Height);
            if (lineHeight <= 0) continue;
            if (!first) y += LineGap;
            first = false;
            var x = 0.0;
            var blocks = new List<(HomeBlockVm, Rect)>();
            foreach (var c in line)
            {
                var w = IsCompact ? finalSize.Width : BlockWidth(col, Math.Clamp(Vm(c)!.Span, 1, 12));
                var rect = new Rect(x, y, w, lineHeight);
                c.Arrange(rect);
                blocks.Add((Vm(c)!, rect));
                x += w + ColumnGap;
            }
            _geometry.Add(new LineGeometry(Vm(line[0])!.Line, y, y + lineHeight, blocks));
            y += lineHeight;
        }
        return finalSize;
    }
}
