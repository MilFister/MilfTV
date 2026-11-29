using Avalonia.Controls;
using Avalonia.Platform.Storage;
using MilfTV.Localization;
using MilfTV.ViewModels;

namespace MilfTV.Views;

public partial class RemoteConfigDialogView : UserControl
{
    public RemoteConfigDialogView()
    {
        InitializeComponent();
        // Dossier : choix dans l'explorateur (dossier local, réseau, OneDrive, Google Drive…).
        BrowseButton.Click += async (_, _) =>
        {
            if (DataContext is not RemoteConfigDialogViewModel vm || TopLevel.GetTopLevel(this)?.StorageProvider is not { } sp) return;
            var picked = await sp.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = Loc.T("Remote.Browse"), AllowMultiple = false });
            if (picked.FirstOrDefault()?.TryGetLocalPath() is { } path) vm.Location = path;
        };
        // SFTP : fichier de la clé privée (OpenSSH, PEM, PuTTY non pris en charge).
        KeyBrowseButton.Click += async (_, _) =>
        {
            if (DataContext is not RemoteConfigDialogViewModel vm || TopLevel.GetTopLevel(this)?.StorageProvider is not { } sp) return;
            var ssh = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".ssh");
            var options = new FilePickerOpenOptions { Title = Loc.T("Remote.PrivateKey"), AllowMultiple = false };
            if (Directory.Exists(ssh) && await sp.TryGetFolderFromPathAsync(ssh) is { } start) options.SuggestedStartLocation = start;
            var picked = await sp.OpenFilePickerAsync(options);
            if (picked.FirstOrDefault() is not { } file) return;
            try
            {
                // Android : copie locale de la clé choisie (adresse content:// sans chemin). Une clé fait quelques Ko.
                vm.PrivateKeyPath = await PickedFiles.LocalPathAsync(file, 1024 * 1024);
            }
            catch (Exception ex)
            {
                MilfTV.Core.Log.Warn("Clé privée : lecture impossible : " + MilfTV.Core.Log.Describe(ex));
            }
        };
    }
}
