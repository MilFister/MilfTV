using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace MilfTV.Controls;

/// <summary>Taille générale de l'interface (zoom du thème) : le contenu est mis en page dans la place disponible
/// divisée par le zoom, puis agrandi. Contrairement à LayoutTransformControl, il remplit toujours toute la place
/// (une page moins large que la fenêtre ne se retrouve pas centrée avec des bandes vides).</summary>
public sealed class ZoomDecorator : Decorator
{
    public static readonly StyledProperty<double> ZoomProperty = AvaloniaProperty.Register<ZoomDecorator, double>(nameof(Zoom), 1);

    public double Zoom { get => GetValue(ZoomProperty); set => SetValue(ZoomProperty, value); }

    static ZoomDecorator() => AffectsMeasure<ZoomDecorator>(ZoomProperty);

    private double Z => Zoom is > 0.5 and < 3 ? Zoom : 1;

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Child is not { } child) return default;
        var z = Z;
        child.Measure(new Size(availableSize.Width / z, availableSize.Height / z));
        return new Size(child.DesiredSize.Width * z, child.DesiredSize.Height * z);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Child is not { } child) return finalSize;
        var z = Z;
        child.Arrange(new Rect(0, 0, finalSize.Width / z, finalSize.Height / z));
        child.RenderTransformOrigin = RelativePoint.TopLeft;
        child.RenderTransform = Math.Abs(z - 1) < 0.001 ? null : new ScaleTransform(z, z);
        return finalSize;
    }
}
