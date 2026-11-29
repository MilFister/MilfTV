using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using MilfTV.Core;
using MilfTV.Localization;
using MilfTV.ViewModels;

namespace MilfTV.Views;

/// <summary>Dialogue de sauvegarde / restauration : ouvre les sélecteurs de fichiers puis confie le reste au modèle.</summary>
public partial class BackupDialogView : UserControl
{
    public BackupDialogView() => InitializeComponent();

    private static FilePickerFileType BackupType => new(Loc.T("Backup.FileType")) { Patterns = new[] { "*" + Backup.Extension } };

    protected override async void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        // Restauration : le choix du fichier vient tout de suite (sauf en test automatisé : pas de fenêtre système).
        if (DataContext is BackupDialogViewModel { IsRestore: true, HasFile: false } && !ViewModels.DevScript.IsEnabled)
        {
            await Task.Delay(150);
            await PickBackupAsync();
        }
    }

    private async void OnCreateClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not BackupDialogViewModel vm || !vm.ValidateCreate() || TopLevel.GetTopLevel(this) is not { } top) return;
        var file = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = Loc.T("Backup.CreateTitle"),
            // Sans extension : le sélecteur l'ajoute (DefaultExtension), sinon Android la double (« .milftv-backup.milftv-backup »).
            SuggestedFileName = Path.GetFileNameWithoutExtension(vm.SuggestedFileName),
            DefaultExtension = Backup.Extension.TrimStart('.'),
            ShowOverwritePrompt = true,
            FileTypeChoices = new[] { BackupType },
        });
        if (file is null) return;
        if (file.TryGetLocalPath() is { } path)
        {
            if (!path.EndsWith(Backup.Extension, StringComparison.OrdinalIgnoreCase)) path += Backup.Extension;
            await vm.CreateAsync(path);
        }
        else
        {
            // Android : le sélecteur rend une adresse sans chemin ; la sauvegarde est faite dans les données de l'appli
            // puis recopiée dans le fichier choisi.
            var temp = Path.Combine(PickedFiles.ImportFolder, "sauvegarde" + Backup.Extension);
            await vm.CreateAsync(temp, file.Name, async p =>
            {
                try { await PickedFiles.CopyToAsync(p, file); }
                finally { try { File.Delete(p); } catch { /* sans importance */ } }
            });
        }
    }

    private async void OnChooseFileClick(object? sender, RoutedEventArgs e) => await PickBackupAsync();

    private async Task PickBackupAsync()
    {
        if (DataContext is not BackupDialogViewModel vm || TopLevel.GetTopLevel(this) is not { } top) return;
        // Départ dans le dossier des sauvegardes automatiques s'il en contient.
        IStorageFolder? start = null;
        try
        {
            if (Directory.EnumerateFiles(Backup.AutoFolder, "*" + Backup.Extension).Any())
                start = await top.StorageProvider.TryGetFolderFromPathAsync(Backup.AutoFolder);
        }
        catch { /* facultatif */ }
        var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = Loc.T("Backup.RestoreTitle"),
            AllowMultiple = false,
            SuggestedStartLocation = start,
            FileTypeFilter = new[] { BackupType, FilePickerFileTypes.All },
        });
        if (files.Count == 0) return;
        try
        {
            // Android : copie locale du fichier choisi (adresse content:// sans chemin).
            await vm.LoadAsync(await PickedFiles.LocalPathAsync(files[0], MaxBackupBytes));
        }
        catch (Exception ex)
        {
            Log.Warn("Restauration : lecture du fichier choisi impossible : " + Log.Describe(ex));
            vm.Error = Loc.T("Backup.Failed", ex.GetBaseException().Message);
        }
    }

    /// <summary>Taille maximale d'une sauvegarde copiée depuis le sélecteur (historique, avatars et réglages : bien moins).</summary>
    private const long MaxBackupBytes = 512L * 1024 * 1024;
}
