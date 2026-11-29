using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using MilfTV.Core;

namespace MilfTV.Controls;

/// <summary>Remplaçant d'une affiche absente ou pas encore chargée : initiales et titre, dessinés directement
/// (un élément au lieu de trois, pour chacune des centaines d'affiches d'une grille). Placé sous l'image.</summary>
public sealed class PosterPlaceholder : Control
{
    private CatalogItem? _item;

    public PosterPlaceholder() => IsHitTestVisible = false;

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        _item = DataContext as CatalogItem;
        InvalidateVisual();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Theming.ThemeService.Changed += InvalidateVisual;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        Theming.ThemeService.Changed -= InvalidateVisual;
    }

    public override void Render(DrawingContext dc)
    {
        if (_item is not { } item) return;
        var b = Bounds;
        if (b.Width < 30 || b.Height < 30) return;
        var brush = this.TryFindResource("PlaceholderText", ActualThemeVariant, out var v) && v is IBrush pb ? pb : Brushes.Gray;
        var font = this.TryFindResource("TextFont", ActualThemeVariant, out var f) && f is FontFamily ff ? ff : FontFamily.Default;
        var width = Math.Max(10, b.Width - 24);
        var initials = new FormattedText(item.Initials, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
            new Typeface(font, FontStyle.Normal, FontWeight.Bold), 28, brush) { MaxTextWidth = width, TextAlignment = TextAlignment.Center, MaxLineCount = 1 };
        var title = new FormattedText(TextNorm.SplitYear(item.Name ?? "").Title, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
            new Typeface(font), 12, brush) { MaxTextWidth = width, TextAlignment = TextAlignment.Center, MaxLineCount = 3, Trimming = TextTrimming.CharacterEllipsis };
        var total = initials.Height + 8 + title.Height;
        var y = (b.Height - total) / 2;
        dc.DrawText(initials, new Point(12, y));
        dc.DrawText(title, new Point(12, y + initials.Height + 8));
    }
}
