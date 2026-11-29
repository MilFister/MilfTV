using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using MilfTV.ViewModels;

namespace MilfTV.ViewModels
{
    /// <summary>Choix dans une liste (téléviseur) : remplace les menus déroulants, peu fiables à la télécommande
    /// (la sélection restait derrière le menu). Chaque choix ferme la fenêtre puis agit.</summary>
    public sealed class TvChoiceDialogViewModel(MainViewModel main, string title, IReadOnlyList<TvChoice> choices) : ViewModelBase
    {
        public override bool KeepView => false;
        public override string Title { get; } = title;
        public IReadOnlyList<TvChoice> Choices { get; } = choices;

        public void Choose(TvChoice choice)
        {
            main.CloseDialog();
            choice.Action();
        }
    }

    /// <summary>Un choix : texte, symbole (police d'icônes), choix actuel (coché).</summary>
    public sealed record TvChoice(string Label, string Icon, Action Action, bool Current = false);
}

namespace MilfTV.Views
{
    /// <summary>Vue de <see cref="TvChoiceDialogViewModel"/> : carte avec un bouton par choix.</summary>
    public sealed class TvChoiceDialogView : UserControl
    {
        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);
            if (DataContext is not TvChoiceDialogViewModel vm) return;
            var list = new StackPanel { Spacing = 6 };
            list.Children.Add(new TextBlock { Text = vm.Title, Classes = { "h2" }, Margin = new Thickness(4, 0, 4, 10) });
            foreach (var choice in vm.Choices)
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 14 };
                row.Children.Add(new TextBlock { Text = choice.Current ? "" : choice.Icon, Classes = { "icon" }, FontSize = 16, Width = 22 });
                row.Children.Add(new TextBlock
                {
                    Text = choice.Label,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontWeight = choice.Current ? Avalonia.Media.FontWeight.SemiBold : Avalonia.Media.FontWeight.Normal,
                });
                var button = new Button
                {
                    Content = row,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Padding = new Thickness(16, 12),
                    Classes = { "soft" },
                };
                button.Click += (_, _) => vm.Choose(choice);
                list.Children.Add(button);
            }
            Content = new Border
            {
                Classes = { "card" },
                Padding = new Thickness(22),
                Width = 520,
                Child = list,
            };
        }
    }
}
