using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using CommunityToolkit.Mvvm.Input;
using MilfTV.Localization;
using MilfTV.ViewModels;

namespace MilfTV.ViewModels
{
    /// <summary>Texte long à lire dans l'appli (licences des composants sous Android, où l'on ne peut pas ouvrir le fichier).</summary>
    public sealed partial class TextDialogViewModel(MainViewModel main, string title, string text) : ViewModelBase
    {
        public override bool KeepView => false;
        public override string Title { get; } = title;
        public string Text { get; } = text;

        [RelayCommand]
        private void Close() => main.CloseDialog();
    }
}

namespace MilfTV.Views
{
    /// <summary>Vue de <see cref="TextDialogViewModel"/> : titre, texte qui défile, bouton Fermer. Le texte défile aussi aux
    /// flèches (télécommande, clavier) : la zone de texte peut prendre la sélection.</summary>
    public sealed class TextDialogView : UserControl
    {
        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);
            if (DataContext is not TextDialogViewModel vm) return;
            var scroller = new ScrollViewer
            {
                MaxHeight = 520,
                Focusable = true,
                Classes = { "scrollWithArrows" },
                Content = new SelectableTextBlock
                {
                    Text = vm.Text,
                    TextWrapping = TextWrapping.Wrap,
                    FontSize = 13,
                    Margin = new Thickness(0, 0, 14, 0),
                },
            };
            scroller.KeyDown += (_, k) =>
            {
                switch (k.Key)
                {
                    case Key.Down: scroller.Offset = scroller.Offset.WithY(scroller.Offset.Y + 60); break;
                    case Key.Up: scroller.Offset = scroller.Offset.WithY(Math.Max(0, scroller.Offset.Y - 60)); break;
                    case Key.PageDown: scroller.PageDown(); break;
                    case Key.PageUp: scroller.PageUp(); break;
                    default: return;
                }
                k.Handled = true;
            };
            var close = new Button
            {
                Content = Loc.T("Ui.Fermer"),
                Classes = { "accent" },
                HorizontalAlignment = HorizontalAlignment.Right,
                Command = vm.CloseCommand,
            };
            var layout = new DockPanel { LastChildFill = true };
            var title = new TextBlock { Text = vm.Title, Classes = { "h2" }, Margin = new Thickness(0, 0, 0, 12) };
            DockPanel.SetDock(title, Dock.Top);
            DockPanel.SetDock(close, Dock.Bottom);
            close.Margin = new Thickness(0, 14, 0, 0);
            layout.Children.Add(title);
            layout.Children.Add(close);
            layout.Children.Add(scroller);
            Content = new Border { Classes = { "card" }, Padding = new Thickness(22), MaxWidth = 760, Child = layout };
            AttachedToVisualTree += (_, _) => close.Focus();
        }
    }
}
