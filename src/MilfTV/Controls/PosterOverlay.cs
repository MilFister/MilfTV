using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using MilfTV.Core;
using MilfTV.Localization;

namespace MilfTV.Controls;

/// <summary>Marques posées sur une affiche, dessinées directement : voile et pastille « VU », pastille « EN COURS »,
/// favori, note, barre de progression. Un seul élément au lieu d'une vingtaine (presque toujours masqués) :
/// chaque élément ajouté à l'écran coûte, et une grille ou un accueil en crée des centaines.
/// Suit les changements de l'élément du catalogue (DataContext), du thème et de la langue.</summary>
public sealed class PosterOverlay : Control
{
    private const double Inset = 8;
    private static readonly IBrush Veil = new ImmutableSolidColorBrush(Color.FromArgb(0x40, 0, 0, 0));
    private static readonly IBrush Dark = new ImmutableSolidColorBrush(Color.FromArgb(0x99, 0, 0, 0));
    private static readonly IBrush BadgeBack = new ImmutableSolidColorBrush(Color.FromArgb(0xB3, 0, 0, 0));
    private static readonly IBrush BadgeText = new ImmutableSolidColorBrush(Color.Parse("#FFD24D"));
    private static readonly IBrush TrackBack = new ImmutableSolidColorBrush(Color.FromArgb(0x66, 0, 0, 0));

    private CatalogItem? _item;

    public PosterOverlay()
    {
        IsHitTestVisible = false;
        ClipToBounds = true;
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        Watch(VisualRoot is null ? null : DataContext as CatalogItem);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Watch(DataContext as CatalogItem);
        Theming.ThemeService.Changed += InvalidateVisual;
        Loc.LanguageChanged += InvalidateVisual;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        Watch(null);
        Theming.ThemeService.Changed -= InvalidateVisual;
        Loc.LanguageChanged -= InvalidateVisual;
    }

    private void Watch(CatalogItem? item)
    {
        if (ReferenceEquals(item, _item)) return;
        if (_item is not null) _item.PropertyChanged -= OnItemChanged;
        _item = item;
        if (_item is not null) _item.PropertyChanged += OnItemChanged;
        InvalidateVisual();
    }

    private void OnItemChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(CatalogItem.IsWatched) or nameof(CatalogItem.IsInProgress)
            or nameof(CatalogItem.WatchProgress) or nameof(CatalogItem.IsFavorite))
            InvalidateVisual();
    }

    private IBrush Res(string key, IBrush fallback) => this.TryFindResource(key, ActualThemeVariant, out var v) && v is IBrush b ? b : fallback;

    private FontFamily Font(string key) => this.TryFindResource(key, ActualThemeVariant, out var v) && v is FontFamily f ? f : FontFamily.Default;

    private FormattedText Text(string text, string fontKey, double size, FontWeight weight, IBrush brush) =>
        new(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface(Font(fontKey), FontStyle.Normal, weight), size, brush);

    /// <summary>Pastille : fond arrondi, puis textes (icône éventuelle) centrés verticalement.</summary>
    private static Rect Pill(DrawingContext dc, Point origin, double padX, double padY, IBrush back, double gap, params FormattedText?[] parts)
    {
        var shown = parts.Where(p => p is not null).Cast<FormattedText>().ToList();
        var width = shown.Sum(p => p.Width) + gap * Math.Max(0, shown.Count - 1) + padX * 2;
        var height = shown.Max(p => p.Height) + padY * 2;
        var rect = new Rect(origin, new Size(Math.Round(width), Math.Round(height)));
        dc.DrawRectangle(back, null, rect, 7, 7);
        var x = rect.X + padX;
        foreach (var p in shown)
        {
            dc.DrawText(p, new Point(x, rect.Y + (rect.Height - p.Height) / 2));
            x += p.Width + gap;
        }
        return rect;
    }

    public override void Render(DrawingContext dc)
    {
        if (_item is not { } item) return;
        var b = Bounds;
        if (b.Width <= 0 || b.Height <= 0) return;

        // Déjà vu : léger voile et pastille « VU » ; série commencée (pas encore vue) : « EN COURS ».
        if (item.IsWatched)
        {
            dc.DrawRectangle(Veil, null, new Rect(b.Size));
            var white = Brushes.White;
            Pill(dc, new Point(Inset, Inset), 7, 3, Res("Success", Brushes.SeaGreen), 4,
                Text("", "IconFont", 10, FontWeight.Normal, white),
                Text(Loc.T("Badge.Watched"), "TextFont", 10.5, FontWeight.Bold, white));
        }
        else if (item.IsInProgress)
        {
            Pill(dc, new Point(Inset, Inset), 7, 3, Res("Accent", Brushes.SlateBlue), 0,
                Text(Loc.T("Badge.InProgress"), "TextFont", 10.5, FontWeight.Bold, Res("OnAccent", Brushes.White)));
        }

        // Favori : pastille ronde en haut à droite.
        if (item.IsFavorite)
        {
            var center = new Point(b.Width - Inset - 14, Inset + 14);
            dc.DrawEllipse(Dark, null, center, 14, 14);
            var heart = Text("", "IconFont", 12, FontWeight.Normal, Res("Accent", Brushes.SlateBlue));
            dc.DrawText(heart, new Point(center.X - heart.Width / 2, center.Y - heart.Height / 2));
        }

        // Progression d'un film entamé : barre en bas de l'affiche.
        var progress = item.WatchProgress;
        var barHeight = progress > 0.5 ? 4 : 0;
        if (barHeight > 0)
        {
            var track = new Rect(0, b.Height - barHeight, b.Width, barHeight);
            dc.DrawRectangle(TrackBack, null, track);
            dc.DrawRectangle(Res("Accent", Brushes.SlateBlue), null, track.WithWidth(b.Width * Math.Clamp(progress, 0, 100) / 100));
        }

        // Note : en bas à gauche.
        if (item.Badge is { Length: > 0 } badge)
        {
            var text = Text(badge, "TextFont", 11, FontWeight.SemiBold, BadgeText);
            var h = Math.Round(text.Height + 6);
            Pill(dc, new Point(Inset, b.Height - barHeight - Inset - h), 7, 3, BadgeBack, 0, text);
        }
    }
}
