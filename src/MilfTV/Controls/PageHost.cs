using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using MilfTV.ViewModels;
using MilfTV.Views;

namespace MilfTV.Controls;

/// <summary>Hôte des pages de l'application (à la place d'un ContentControl).
/// Une page gardée (KeepView : accueil, films, séries, direct…) reste dans la fenêtre, simplement masquée quand on la
/// quitte : la réafficher ne coûte qu'une mise en page. Retirée puis remise dans la fenêtre, comme avec un
/// ContentControl, chacun de ses milliers d'éléments repasserait par les styles et les modèles (0,5 à 1,5 s sur
/// un gros catalogue). Les autres pages (fiches, paramètres…) sont créées à l'ouverture et retirées en partant.</summary>
public sealed class PageHost : Panel
{
    public static readonly StyledProperty<object?> PageProperty =
        AvaloniaProperty.Register<PageHost, object?>(nameof(Page));

    /// <summary>Page affichée (modèle de vue ; sa vue est trouvée par ViewLocator).</summary>
    public object? Page
    {
        get => GetValue(PageProperty);
        set => SetValue(PageProperty, value);
    }

    private readonly Dictionary<object, Control> _kept = new();
    private Control? _current;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == PageProperty) Show(change.NewValue);
    }

    private void Show(object? page)
    {
        var old = _current;
        Control? view = null;
        if (page is not null && !_kept.TryGetValue(page, out view))
        {
            view = ViewLocator.CreateView(page);
            if (view is not null)
            {
                view.DataContext = page;
                if (page is ViewModelBase { KeepView: true }) _kept[page] = view;
                Children.Add(view);
            }
        }
        if (view is not null) view.IsVisible = true;
        _current = view;

        if (old is not null && old != view)
        {
            // Le clavier ne doit pas rester dans une page masquée.
            if (TopLevel.GetTopLevel(this) is { } top && top.FocusManager?.GetFocusedElement() is Visual focused && old.IsVisualAncestorOf(focused))
                top.Focus();
            // Aperçu d'affiche ouvert depuis la page quittée.
            PosterPreviewController.Current?.Close();
            if (_kept.ContainsValue(old)) old.IsVisible = false;
            else Children.Remove(old);
        }

        // Pages abandonnées (changement de profil, de source, de langue, historique vidé) : leur vue est libérée.
        if (DataContext is MainViewModel main)
            foreach (var (vm, v) in _kept.ToList())
                if (v != view && !main.IsPageAlive(vm))
                {
                    _kept.Remove(vm);
                    Children.Remove(v);
                }
    }
}
