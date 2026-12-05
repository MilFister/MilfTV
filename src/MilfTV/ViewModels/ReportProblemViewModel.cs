using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MilfTV.Core;
using MilfTV.Localization;

namespace MilfTV.ViewModels;

/// <summary>Signaler un problème ou proposer une idée (Paramètres › Données et à propos, erreur de lecture, plantage) :
/// titre, description, informations techniques visibles avant l'envoi, puis issue GitHub pré-remplie dans le navigateur,
/// ou QR code à scanner quand l'appareil n'a pas de navigateur (téléviseur). Le journal masqué s'enregistre à part,
/// pour être glissé dans l'issue.</summary>
public sealed partial class ReportProblemViewModel : ViewModelBase
{
    private readonly MainViewModel _main;

    public ReportProblemViewModel(MainViewModel main, ReportKind kind = ReportKind.Problem, string? description = null)
    {
        _main = main;
        _isIdea = kind == ReportKind.Idea;
        _description = description ?? "";
        DiagnosticsText = ProblemReport.Diagnostics();
        CanOpenBrowser = Platform.CanOpenWeb;
        // Téléviseur, ou appareil sans navigateur : le QR code est là d'emblée (taper et se connecter sur un téléphone est
        // bien plus simple qu'à la télécommande).
        if (!CanOpenBrowser || Platform.IsTv) UpdateQr();
    }

    public override bool KeepView => false;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsProblem), nameof(DialogTitle), nameof(DescriptionWatermark))]
    private bool _isIdea;

    public bool IsProblem => !IsIdea;
    public string DialogTitle => Loc.T(IsIdea ? "Report.IdeaTitle" : "Report.Title");
    public string DescriptionWatermark => Loc.T(IsIdea ? "Report.IdeaWatermark" : "Report.DescriptionWatermark");

    [ObservableProperty] private string _reportTitle = "";
    [ObservableProperty] private string _description;
    [ObservableProperty] private bool _includeDiagnostics = true;

    /// <summary>Informations techniques jointes, montrées telles quelles avant l'envoi.</summary>
    public string DiagnosticsText { get; }

    /// <summary>Une page web peut s'ouvrir ici ; sinon (téléviseur), le QR code remplace le bouton.</summary>
    public bool CanOpenBrowser { get; }

    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasQr))] private string? _qrUrl;
    public bool HasQr => QrUrl is not null;

    /// <summary>Texte raccourci pour tenir dans le QR code : la phrase d'aide invite à le compléter sur le téléphone.</summary>
    [ObservableProperty, NotifyPropertyChangedFor(nameof(QrHint))] private bool _qrTruncated;

    public string QrHint => Loc.T("Report.QrHint", ProblemReport.ShortLabel) + (QrTruncated ? " " + Loc.T("Report.QrTruncated") : "");

    /// <summary>Mise à jour du QR code différée pendant la frappe (chaque calcul encode plusieurs QR codes).</summary>
    private IDisposable? _qrRefresh;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasStatus))] private string? _status;
    [ObservableProperty] private bool _statusIsError;
    public bool HasStatus => !string.IsNullOrEmpty(Status);

    /// <summary>Copie dans le presse-papiers (faite par la vue, qui a accès à la fenêtre).</summary>
    public event Func<string, Task>? CopyRequested;

    /// <summary>Choix de l'emplacement du journal (sélecteur de fichiers du système, ouvert par la vue).</summary>
    public event Func<Task>? SaveLogRequested;

    private string? Diagnostics => IncludeDiagnostics ? DiagnosticsText : null;
    private ReportKind Kind => IsIdea ? ReportKind.Idea : ReportKind.Problem;

    public string FullReport => ProblemReport.FullText(Kind, ReportTitle, Description, Diagnostics);

    partial void OnIsIdeaChanged(bool value) => RefreshQr();
    partial void OnReportTitleChanged(string value) => RefreshQr();
    partial void OnDescriptionChanged(string value) => RefreshQr();
    partial void OnIncludeDiagnosticsChanged(bool value) => RefreshQr();

    private void RefreshQr()
    {
        if (!HasQr) return;
        _qrRefresh?.Dispose();
        _qrRefresh = Avalonia.Threading.DispatcherTimer.RunOnce(UpdateQr, TimeSpan.FromMilliseconds(250));
    }

    private void UpdateQr()
    {
        _qrRefresh?.Dispose();
        _qrRefresh = null;
        var prefill = ProblemReport.BuildQrUrl(Kind, ReportTitle, Description, Diagnostics);
        QrUrl = prefill.Url;
        QrTruncated = prefill.Truncated;
    }

    [RelayCommand] private void ChooseProblem() => IsIdea = false;
    [RelayCommand] private void ChooseIdea() => IsIdea = true;

    [RelayCommand]
    private async Task OpenGitHubAsync()
    {
        if (!CanOpenBrowser)
        {
            ShowQr();
            return;
        }
        var prefill = ProblemReport.BuildUrl(Kind, ReportTitle, Description, Diagnostics, ProblemReport.MaxUrlLength);
        try
        {
            Platform.OpenUrl(prefill.Url);
        }
        catch (Exception ex)
        {
            Log.Warn("Signalement : navigateur indisponible (" + ex.Message + ")");
            ShowQr();
            SetStatus(Loc.T("Report.NoBrowser"), true);
            return;
        }
        if (prefill.Truncated)
        {
            // Texte trop long pour une adresse : le rapport complet part dans le presse-papiers, à coller dans l'issue.
            await CopyAsync(FullReport);
            SetStatus(Loc.T("Report.Truncated"));
        }
        else SetStatus(Loc.T("Report.Opened"));
    }

    [RelayCommand]
    private void ShowQr()
    {
        UpdateQr();
        SetStatus(null);
    }

    [RelayCommand]
    private async Task CopyReportAsync()
    {
        if (await CopyAsync(FullReport)) SetStatus(Loc.T("Report.Copied"));
    }

    [RelayCommand]
    private async Task SaveLogAsync()
    {
        if (SaveLogRequested is { } save) await save();
    }

    [RelayCommand]
    private void Close() => _main.CloseDialog();

    private async Task<bool> CopyAsync(string text)
    {
        if (CopyRequested is not { } copy) return false;
        try
        {
            await copy(text);
            return true;
        }
        catch (Exception ex)
        {
            Log.Warn("Signalement : copie impossible (" + ex.Message + ")");
            SetStatus(Loc.T("Report.CopyFailed"), true);
            return false;
        }
    }

    /// <summary>Texte du journal masqué, préparé hors du fil de l'interface (lecture de plusieurs Mo).</summary>
    public Task<string> CreateLogTextAsync() => Task.Run(ReportLog.Create);

    /// <summary>Journal enregistré (chemin connu sous Windows) ou échec.</summary>
    public void OnLogSaved(string? where, string? error = null)
    {
        if (error is not null) SetStatus(Loc.T("Report.LogFailed", error), true);
        else SetStatus(where is null ? Loc.T("Report.LogSaved") : Loc.T("Report.LogSavedPath", where));
    }

    private void SetStatus(string? text, bool error = false)
    {
        StatusIsError = error;
        Status = text;
    }
}
