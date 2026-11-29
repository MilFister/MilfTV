using Avalonia.Platform.Storage;
using MilfTV.Core;

namespace MilfTV.Views;

/// <summary>Fichiers choisis dans un sélecteur du système. Sous Windows, ils ont un chemin local ; sous Android, le
/// sélecteur rend une adresse content:// sans chemin : le fichier est alors copié dans les données de l'appli, et c'est
/// cette copie qui sert (lecture de sauvegarde, playlist, clé privée).</summary>
internal static class PickedFiles
{
    /// <summary>Copies des fichiers choisis sous Android (effacées au démarrage suivant pour celles du dossier temporaire).</summary>
    public static string ImportFolder => AppPaths.Ensure(Path.Combine(AppPaths.Local, "cache", "imports"));

    /// <summary>Chemin local du fichier choisi, ou chemin d'une copie dans <paramref name="folder"/> (par défaut le dossier
    /// temporaire des imports). Refuse un fichier plus gros que <paramref name="maxBytes"/>.</summary>
    public static async Task<string> LocalPathAsync(IStorageFile file, long maxBytes, string? folder = null)
    {
        if (file.TryGetLocalPath() is { } local) return local;
        var dir = AppPaths.Ensure(folder ?? ImportFolder);
        var name = Path.GetFileName(file.Name);
        if (string.IsNullOrWhiteSpace(name) || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) name = "import";
        var dest = Path.Combine(dir, name);
        var tmp = dest + ".part";
        try
        {
            await using (var src = await file.OpenReadAsync())
            await using (var dst = File.Create(tmp))
            {
                var buffer = new byte[81920];
                long total = 0;
                int read;
                while ((read = await src.ReadAsync(buffer)) > 0)
                {
                    total += read;
                    if (total > maxBytes) throw new IOException(Localization.Loc.T("Common.FileTooLarge"));
                    await dst.WriteAsync(buffer.AsMemory(0, read));
                }
            }
            File.Move(tmp, dest, overwrite: true);
            return dest;
        }
        finally
        {
            try { if (File.Exists(tmp)) File.Delete(tmp); } catch { /* sans importance */ }
        }
    }

    /// <summary>Recopie un fichier local vers le fichier choisi dans le sélecteur d'enregistrement (adresse content:// sous
    /// Android).</summary>
    public static async Task CopyToAsync(string localPath, IStorageFile target)
    {
        await using var src = File.OpenRead(localPath);
        await using var dst = await target.OpenWriteAsync();
        await src.CopyToAsync(dst);
    }

    /// <summary>Vide le dossier temporaire des imports (appelé au démarrage).</summary>
    public static void CleanupImports()
    {
        try
        {
            var dir = Path.Combine(AppPaths.Local, "cache", "imports");
            if (!Directory.Exists(dir)) return;
            foreach (var f in Directory.EnumerateFiles(dir)) try { File.Delete(f); } catch { /* fichier encore utilisé */ }
        }
        catch { /* sans importance */ }
    }
}
