using Avalonia.Controls;
using Avalonia.Interactivity;
using MilfTV.Core;
using MilfTV.Core.RemoteConfig;
using MilfTV.Localization;

namespace MilfTV.Views.Mobile;

/// <summary>Android : mot de passe de la configuration distante avant l'ouverture de MilfTV (équivalent de la fenêtre
/// RemoteGateWindow de Windows).</summary>
public partial class RemoteGateView : UserControl
{
    private const string GuardKey = "remote-config";

    /// <summary>Mot de passe accepté et synchronisation faite (ou nouveau départ) : MilfTV peut s'ouvrir.</summary>
    public event Action? Unlocked;

    public RemoteGateView()
    {
        InitializeComponent();
        if (RemoteConfigService.Link is { } link)
            ConfigName.Text = $"« {link.Header.Name} » · {RemoteStores.Display(link.Kind, link.Location)}";
        OpenButton.Click += async (_, _) => await TryOpenAsync();
        Forgot.Click += (_, _) => ForgotPanel.IsVisible = !ForgotPanel.IsVisible;
        ResetButton.Click += OnReset;
        AttachedToVisualTree += (_, _) => Password.Focus();
    }

    private async Task TryOpenAsync()
    {
        if (AttemptGuard.Remaining(GuardKey) is { TotalSeconds: > 0 } wait)
        {
            ShowError(Loc.T("Pin.TooManyAttempts", (int)Math.Ceiling(wait.TotalSeconds)));
            return;
        }
        var pwd = Password.Text ?? "";
        if (pwd.Length == 0) return;
        SetBusy(true);
        bool ok;
        try { ok = await RemoteConfigService.UnlockAsync(pwd); }
        catch (Exception ex)
        {
            SetBusy(false);
            ShowError(ex.Message);
            return;
        }
        if (!ok)
        {
            SetBusy(false);
            AttemptGuard.Failed(GuardKey);
            var next = AttemptGuard.Remaining(GuardKey);
            ShowError(next.TotalSeconds > 0 ? Loc.T("Pin.TooManyAttempts", (int)Math.Ceiling(next.TotalSeconds)) : Loc.T("Remote.ErrWrongPassword"));
            Password.SelectAll();
            Password.Focus();
            return;
        }
        AttemptGuard.Succeeded(GuardKey);
        Unlocked?.Invoke();
    }

    /// <summary>Mot de passe oublié : on quitte la configuration distante et on repart d'une configuration vide.</summary>
    private void OnReset(object? sender, RoutedEventArgs e)
    {
        RemoteConfigService.Leave();
        try
        {
            if (File.Exists(AppPaths.Settings)) File.Delete(AppPaths.Settings);
            Data.UserDataStore.ClearSharedRows();
        }
        catch (Exception ex) { Log.Warn("Configuration distante, nouveau départ : " + ex.Message); }
        Data.SettingsStore.Load();
        Unlocked?.Invoke();
    }

    private void SetBusy(bool busy)
    {
        Busy.IsVisible = busy;
        OpenButton.IsEnabled = !busy;
        Password.IsEnabled = !busy;
        if (busy) Error.IsVisible = false;
    }

    private void ShowError(string text)
    {
        Error.Text = text;
        Error.IsVisible = true;
    }
}
