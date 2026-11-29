using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MilfTV.Localization;
using MilfTV.Theming;

namespace MilfTV.ViewModels;

/// <summary>Réglages d'un bloc de l'accueil : titre, vignettes, taille, disposition, nombre d'éléments.</summary>
public sealed partial class HomeBlockOptionsViewModel : ViewModelBase
{
    private readonly MainViewModel _main;
    private readonly HomeBlock _block;
    private readonly Action _applied;

    public HomeBlockOptionsViewModel(MainViewModel main, HomeBlock block, Action applied)
    {
        _main = main;
        _block = block;
        _applied = applied;
        _customTitle = block.Title ?? "";
        _showTitle = block.ShowTitle;
        _card = block.Card ?? (block.Type == "continue" ? "wide" : "poster");
        _size = block.Size;
        _arrange = block.Arrange;
        _max = block.Max;
    }

    public string DialogTitle => Loc.T("HomeEdit.OptionsTitle", HomeBlockVm.BlockName(_block.Type));
    public bool IsRow => _block.Type is not ("greeting" or "hero" or "shortcuts");
    public bool IsHero => _block.Type == "hero";
    public bool HasCards => IsRow && _block.Type is not ("favchannels" or "recentchannels");
    public bool HasTitle => _block.Type is not ("greeting" or "hero");

    [ObservableProperty] private string _customTitle;
    [ObservableProperty] private bool _showTitle;
    [ObservableProperty] private string _card;
    [ObservableProperty] private string _size;
    [ObservableProperty] private string _arrange;
    [ObservableProperty] private double _max;

    public string MaxText => ((int)Max).ToString(Loc.Culture);
    partial void OnMaxChanged(double value) => OnPropertyChanged(nameof(MaxText));

    [RelayCommand] private void SetCard(string v) => Card = v;
    [RelayCommand] private void SetSize(string v) => Size = v;
    [RelayCommand] private void SetArrange(string v) => Arrange = v;

    [RelayCommand]
    private void Save()
    {
        _block.Title = string.IsNullOrWhiteSpace(CustomTitle) ? null : CustomTitle.Trim();
        _block.ShowTitle = ShowTitle;
        _block.Card = HasCards ? Card : null;
        _block.Size = Size;
        _block.Arrange = Arrange;
        _block.Max = Math.Clamp((int)Math.Round(Max), 4, 40);
        _main.CloseDialog();
        _applied();
    }

    [RelayCommand] private void Cancel() => _main.CloseDialog();
}
