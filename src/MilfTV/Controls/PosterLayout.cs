using Avalonia;
using Avalonia.Controls;

namespace MilfTV.Controls;

/// <summary>Mise en page d'une carte d'affiche : l'affiche (premier enfant) au format 2:3, les textes dessous.
/// La hauteur de l'affiche est calculée pendant la mise en page, sans jamais modifier une propriété : la changer
/// après coup (à chaque nouvelle largeur) relançait la mise en page de toute la grille, en boucle pendant le défilement.
/// Dans une case de taille imposée (grille des films et séries), l'affiche prend toute la hauteur laissée par les textes.</summary>
public sealed class PosterLayout : Panel
{
    public static readonly StyledProperty<double> SpacingProperty =
        AvaloniaProperty.Register<PosterLayout, double>(nameof(Spacing), 8);

    public double Spacing
    {
        get => GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    private const double Ratio = 1.5;
    /// <summary>Au-delà, la largeur offerte n'est pas celle d'une affiche mais toute la largeur d'une grille qui se
    /// calibre : la carte ne réclame alors rien et la grille impose la taille de ses cases.</summary>
    private const double MaxCardWidth = 420;

    protected override Size MeasureOverride(Size availableSize)
    {
        if (Children.Count == 0) return default;
        var width = double.IsFinite(availableSize.Width) && availableSize.Width <= MaxCardWidth ? availableSize.Width : 0;
        var height = Math.Round(width * Ratio);
        Children[0].Measure(new Size(width, height));
        for (var i = 1; i < Children.Count; i++)
        {
            var child = Children[i];
            child.Measure(new Size(width > 0 ? width : availableSize.Width, double.PositiveInfinity));
            if (child.IsVisible) height += Spacing + child.DesiredSize.Height;
        }
        return width > 0 ? new Size(width, height) : default;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Children.Count == 0) return finalSize;
        var width = finalSize.Width;
        double texts = 0;
        for (var i = 1; i < Children.Count; i++)
            if (Children[i].IsVisible) texts += Spacing + Children[i].DesiredSize.Height;
        // Rangée : la hauteur reçue est celle mesurée (2:3 + textes). Case de grille : l'affiche occupe ce qui reste.
        var poster = Math.Max(0, finalSize.Height - texts);
        Children[0].Arrange(new Rect(0, 0, width, poster));
        var y = poster;
        for (var i = 1; i < Children.Count; i++)
        {
            var child = Children[i];
            if (!child.IsVisible) continue;
            y += Spacing;
            child.Arrange(new Rect(0, y, width, child.DesiredSize.Height));
            y += child.DesiredSize.Height;
        }
        return finalSize;
    }
}
