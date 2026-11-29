using Avalonia.Controls;
using MilfTV.ViewModels;

namespace MilfTV.Views;

public partial class CastBar : UserControl
{
    public CastBar()
    {
        InitializeComponent();
        // Position choisie sur la barre (au relâchement) : envoyée à l'appareil.
        Seek.SeekRequested += v => _ = (DataContext as CastViewModel)?.SeekToAsync(v);
    }
}
