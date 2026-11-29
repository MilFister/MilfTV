using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace MilfTV.Views;

/// <summary>Affiche : déclenchement de l'aperçu au survol (voir <see cref="PosterPreviewController"/>).</summary>
public partial class PosterCard
{
    /// <summary>Zone de l'image, à côté de laquelle l'aperçu est placé.</summary>
    internal Control PosterArea => PosterBorder;

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        EnsureHoverPlay();
        PosterPreviewController.Current?.OnPosterEntered(this, e.GetPosition(TopLevel.GetTopLevel(this)));
    }

    private Border? _hoverPlay;

    /// <summary>Voile et bouton de lecture du survol (Border.hoverPlay, stylable par les thèmes : « card-overlay ») :
    /// créés au premier survol seulement, pour ne pas alourdir les centaines d'affiches jamais survolées.
    /// Placés sous les marques (VU, favori, note) ; leur apparition reste en fondu (styles Border.hoverPlay).</summary>
    private void EnsureHoverPlay()
    {
        if (_hoverPlay is not null) return;
        var icon = new TextBlock { Text = "", FontSize = 20, Margin = new Thickness(3, 0, 0, 0) };
        icon.Classes.Add("icon");
        icon.Bind(TextBlock.ForegroundProperty, icon.GetResourceObservable("OnAccent"));
        var circle = new Border
        {
            Width = 54, Height = 54, CornerRadius = new CornerRadius(27),
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            Child = icon,
        };
        circle.Bind(Border.BackgroundProperty, circle.GetResourceObservable("Accent"));
        _hoverPlay = new Border { Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.FromArgb(0x59, 0, 0, 0)), Child = circle, Opacity = 0 };
        _hoverPlay.Classes.Add("hoverPlay");
        PosterPanel.Children.Insert(PosterPanel.Children.IndexOf(Overlay), _hoverPlay);
        // Valeur locale retirée à l'image suivante : le style (survol → 1) prend le relais avec sa transition.
        var hp = _hoverPlay;
        Avalonia.Threading.Dispatcher.UIThread.Post(() => hp.ClearValue(OpacityProperty), Avalonia.Threading.DispatcherPriority.Background);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        PosterPreviewController.Current?.OnPosterMoved(this, e.GetPosition(TopLevel.GetTopLevel(this)));
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        PosterPreviewController.Current?.OnPosterExited(this);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        PosterPreviewController.Current?.OnPosterDetached(this);
    }
}
