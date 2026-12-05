using System.Text;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using MilfTV.Core;
using MilfTV.Localization;
using MilfTV.ViewModels;

namespace MilfTV.Views;

/// <summary>Vue de <see cref="ReportProblemViewModel"/> : presse-papiers et sélecteur de fichiers, qui demandent la fenêtre.</summary>
public partial class ReportProblemView : UserControl
{
    private static readonly FilePickerFileType TextType = new("Texte") { Patterns = new[] { "*.txt" }, MimeTypes = new[] { "text/plain" } };
    private ReportProblemViewModel? _vm;

    public ReportProblemView()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (_vm is not null)
        {
            _vm.CopyRequested -= CopyAsync;
            _vm.SaveLogRequested -= SaveLogAsync;
        }
        _vm = DataContext as ReportProblemViewModel;
        if (_vm is null) return;
        _vm.CopyRequested += CopyAsync;
        _vm.SaveLogRequested += SaveLogAsync;
    }

    private async Task CopyAsync(string text)
    {
        if (TopLevel.GetTopLevel(this)?.Clipboard is not { } clipboard) throw new InvalidOperationException("presse-papiers indisponible");
        await clipboard.SetTextAsync(text);
    }

    private async Task SaveLogAsync()
    {
        if (_vm is not { } vm || TopLevel.GetTopLevel(this) is not { } top) return;
        try
        {
            var text = await vm.CreateLogTextAsync();
            var file = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = Loc.T("Report.SaveLog"),
                // Sans extension : le sélecteur l'ajoute (DefaultExtension), sinon Android la double.
                SuggestedFileName = $"milftv-log-{DateTime.Now:yyyyMMdd-HHmm}",
                DefaultExtension = "txt",
                ShowOverwritePrompt = true,
                FileTypeChoices = new[] { TextType },
            });
            if (file is null) return;
            await using (var stream = await file.OpenWriteAsync())
            {
                var bytes = new UTF8Encoding(false).GetBytes(text);
                // Fichier existant remplacé (Windows) ; les flux Android du sélecteur partent déjà d'un fichier vide.
                if (stream.CanSeek) stream.SetLength(0);
                await stream.WriteAsync(bytes);
            }
            vm.OnLogSaved(file.TryGetLocalPath());
        }
        catch (Exception ex)
        {
            Log.Warn("Signalement : journal non enregistré (" + ex.Message + ")");
            vm.OnLogSaved(null, ex.Message);
        }
    }
}
