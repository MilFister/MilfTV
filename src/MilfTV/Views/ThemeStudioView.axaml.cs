using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using MilfTV.Core;
using MilfTV.ViewModels;

namespace MilfTV.Views;

public partial class ThemeStudioView : UserControl
{
    public ThemeStudioView()
    {
        InitializeComponent();
        // Aperçu à droite seulement s'il reste de la place pour les réglages (jamais sur téléphone).
        SizeChanged += (_, e) => PreviewColumn.IsVisible = e.NewSize.Width >= 1080 && !Compact.Is(this);
    }

    private ThemeStudioViewModel? Vm => DataContext as ThemeStudioViewModel;

    /// <summary>Export du thème tel qu'il est dans l'atelier (sans l'enregistrer).</summary>
    private async void OnExportClick(object? sender, RoutedEventArgs e)
    {
        if (Vm is not { } vm || TopLevel.GetTopLevel(this) is not { } top || vm.ExportDefinition() is not { } def) return;
        try
        {
            var file = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = Localization.Loc.T("ThemeEd.ExportTitle"),
                // Sans extension : le sélecteur l'ajoute (DefaultExtension), sinon Android la double.
                SuggestedFileName = Path.GetFileNameWithoutExtension(def.FileName()),
                DefaultExtension = Theming.ThemeDefinition.Extension.TrimStart('.'),
                ShowOverwritePrompt = true,
                FileTypeChoices = new[] { SettingsView.ThemeFileType },
            });
            if (file is null) return;
            await using (var stream = await file.OpenWriteAsync())
            await using (var writer = new StreamWriter(stream, new System.Text.UTF8Encoding(false)))
                await writer.WriteAsync(def.ToFileJson());
            Log.Info($"Thème exporté depuis l'atelier : {def.Name}");
            MainViewModel.Current?.Toast(Localization.Loc.T("ThemeEd.Exported", def.Name), Localization.Loc.T("ThemeEd.ExportedMsg"));
        }
        catch (Exception ex)
        {
            Log.Warn("Export de thème : " + Log.Describe(ex));
            MainViewModel.Current?.Toast(Localization.Loc.T("ThemeEd.FileError"), ex.Message, true);
        }
    }

    /// <summary>Image de fond : choisie, puis réduite et intégrée au thème.</summary>
    private async void OnPickImageClick(object? sender, RoutedEventArgs e)
    {
        if (Vm is not { } vm || TopLevel.GetTopLevel(this) is not { } top) return;
        try
        {
            var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = Localization.Loc.T("Studio.BgPick"),
                AllowMultiple = false,
                FileTypeFilter = new[] { FilePickerFileTypes.ImageAll },
            });
            if (files.Count == 0) return;
            await using var stream = await files[0].OpenReadAsync();
            // Décodage et compression hors du fil de l'interface (photo de plusieurs Mo).
            using var copy = new MemoryStream();
            await stream.CopyToAsync(copy);
            copy.Position = 0;
            vm.SetBackgroundImage(copy);
        }
        catch (Exception ex)
        {
            Log.Warn("Image de fond : " + Log.Describe(ex));
            MainViewModel.Current?.Toast(Localization.Loc.T("Studio.ImageError"), ex.Message, true);
        }
    }
}
