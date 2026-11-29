using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using MilfTV.ViewModels;

namespace MilfTV.Views;

public partial class WelcomeView : UserControl
{
    public WelcomeView() => InitializeComponent();
}

public partial class SourceEditorView : UserControl
{
    public SourceEditorView() => InitializeComponent();

    private async void OnBrowseClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not SourceEditorViewModel vm || TopLevel.GetTopLevel(this) is not { } top) return;
        var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = MilfTV.Localization.Loc.T("Source.PickM3uTitle"),
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType(MilfTV.Localization.Loc.T("Source.PlaylistFiles")) { Patterns = new[] { "*.m3u", "*.m3u8", "*.txt" } },
                FilePickerFileTypes.All
            }
        });
        if (files.Count == 0) return;
        try
        {
            // Android : la playlist choisie (adresse content:// sans chemin) est copiée dans les données de l'appli, que la
            // source relit ensuite ; pour la mettre à jour, on la choisit de nouveau.
            vm.Url = await PickedFiles.LocalPathAsync(files[0], 256L * 1024 * 1024,
                Path.Combine(MilfTV.Core.AppPaths.Roaming, "playlists"));
        }
        catch (Exception ex)
        {
            MilfTV.Core.Log.Warn("Playlist locale : copie impossible : " + MilfTV.Core.Log.Describe(ex));
        }
    }
}
