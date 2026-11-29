using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MilfTV.Core;
using MilfTV.Core.RemoteConfig;
using MilfTV.Data;
using MilfTV.Localization;

namespace MilfTV.ViewModels;

/// <summary>Créer une configuration distante (à partir de celle de cet appareil) ou en rejoindre une (elle remplace
/// celle de cet appareil, après une sauvegarde automatique, au redémarrage de MilfTV).</summary>
public sealed partial class RemoteConfigDialogViewModel : ViewModelBase
{
    private readonly MainViewModel _main;

    public RemoteConfigDialogViewModel(MainViewModel main, bool create)
    {
        _main = main;
        _isCreate = create;
        _selectedKind = Kinds[0];
        _selectedPolicy = PolicyChoices[1];
        _configName = "";
    }

    public override bool KeepView => false;

    public sealed record KindOption(RemoteStoreKind Kind, string Label)
    {
        public override string ToString() => Label;
    }

    public sealed record PolicyOption(string Key, string Label)
    {
        public override string ToString() => Label;
    }

    /// <summary>Types de stockage. Pas de « Dossier » sur Android : une appli n'y écrit que dans ses propres données, pas
    /// dans un dossier partagé choisi par son chemin (le sélecteur rend une adresse content:// sans chemin).</summary>
    public IReadOnlyList<KindOption> Kinds { get; } = new[]
    {
        new KindOption(RemoteStoreKind.Folder, Loc.T("Remote.KindFolder")),
        new KindOption(RemoteStoreKind.WebDav, Loc.T("Remote.KindWebDav")),
        new KindOption(RemoteStoreKind.Ftp, Loc.T("Remote.KindFtp")),
        new KindOption(RemoteStoreKind.Sftp, Loc.T("Remote.KindSftp")),
    }.Where(k => !Platform.IsMobile || k.Kind != RemoteStoreKind.Folder).ToArray();

    public IReadOnlyList<PolicyOption> PolicyChoices { get; } = new[]
    {
        new PolicyOption(RemoteConfigService.PolicyLaunch, Loc.T("Remote.PolicyLaunch")),
        new PolicyOption(RemoteConfigService.PolicyDevice, Loc.T("Remote.PolicyDevice")),
        new PolicyOption(RemoteConfigService.PolicyDays7, Loc.T("Remote.PolicyDays7")),
        new PolicyOption(RemoteConfigService.PolicyDays30, Loc.T("Remote.PolicyDays30")),
    };

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsJoin), nameof(DialogTitle), nameof(ConfirmText))] private bool _isCreate;
    public bool IsJoin => !IsCreate;
    public string DialogTitle => Loc.T(IsCreate ? "Remote.CreateTitle" : "Remote.JoinTitle");
    public string ConfirmText => Loc.T(IsCreate ? "Remote.Create" : "Remote.Join");

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsFolder), nameof(NeedsCredentials), nameof(IsSftp), nameof(NeedsCertificateOption),
         nameof(StoragePasswordWatermark), nameof(LocationWatermark), nameof(LocationHint))]
    private KindOption _selectedKind;

    public bool IsFolder => SelectedKind.Kind == RemoteStoreKind.Folder;
    public bool NeedsCredentials => !IsFolder;
    public bool IsSftp => SelectedKind.Kind == RemoteStoreKind.Sftp;
    /// <summary>Certificat TLS : WebDAV et FTPS seulement (SFTP vérifie la clé du serveur).</summary>
    public bool NeedsCertificateOption => SelectedKind.Kind is RemoteStoreKind.WebDav or RemoteStoreKind.Ftp;

    /// <summary>SFTP : fichier de la clé privée (facultatif) ; le mot de passe devient alors sa phrase de passe.</summary>
    [ObservableProperty, NotifyPropertyChangedFor(nameof(StoragePasswordWatermark))] private string _privateKeyPath = "";

    public string StoragePasswordWatermark => Loc.T(IsSftp && !string.IsNullOrWhiteSpace(PrivateKeyPath) ? "Remote.KeyPassphrase" : "Remote.StoragePassword");
    public string LocationWatermark => Loc.T(SelectedKind.Kind switch
    {
        RemoteStoreKind.WebDav => "Remote.LocationWebDav",
        RemoteStoreKind.Ftp => "Remote.LocationFtp",
        RemoteStoreKind.Sftp => "Remote.LocationSftp",
        _ => "Remote.LocationFolder",
    });
    public string LocationHint => Loc.T(SelectedKind.Kind switch
    {
        RemoteStoreKind.WebDav => "Remote.HintWebDav",
        RemoteStoreKind.Ftp => "Remote.HintFtp",
        RemoteStoreKind.Sftp => "Remote.HintSftp",
        _ => "Remote.HintFolder",
    });

    [ObservableProperty] private string _location = "";
    [ObservableProperty] private string _userName = "";

    /// <summary>SFTP : empreinte de la clé du serveur lue (à confirmer), puis confirmée par un second appui. Le mot de passe
    /// n'est envoyé qu'au serveur dont la clé a été confirmée.</summary>
    private string? _probedHostKey, _confirmedHostKey;
    partial void OnLocationChanged(string value) => _probedHostKey = _confirmedHostKey = null;
    partial void OnUserNameChanged(string value) => _probedHostKey = _confirmedHostKey = null;

    /// <summary>SFTP, première connexion : vrai si la clé du serveur est confirmée ; sinon lit son empreinte (sans
    /// s'authentifier), l'affiche et demande un nouvel appui pour confirmer.</summary>
    private async Task<bool> HostKeyConfirmedAsync()
    {
        if (!IsSftp || _confirmedHostKey is not null) return true;
        if (_probedHostKey is not null)
        {
            _confirmedHostKey = _probedHostKey;
            return true;
        }
        await Run(async ct =>
        {
            var store = RemoteStores.Create(Options() with { ProbeHostKey = true });
            using (store as IDisposable)
            {
                try { await store.TestAsync(ct, createFolder: false); }
                catch (HostKeyProbeException probe)
                {
                    _probedHostKey = probe.Identity;
                    Info = Loc.T("Remote.ConfirmServerKey", probe.Identity);
                }
            }
        });
        return false;
    }
    [ObservableProperty] private string _storagePassword = "";
    [ObservableProperty] private bool _allowInvalidCertificate;
    [ObservableProperty] private string _configName;
    [ObservableProperty] private string _password = "";
    [ObservableProperty] private string _passwordConfirm = "";
    [ObservableProperty] private PolicyOption _selectedPolicy;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(CanConfirm))] private bool _isBusy;
    [ObservableProperty] private string? _error;
    [ObservableProperty] private string? _info;
    /// <summary>Une configuration existe déjà à cet emplacement : proposer de la rejoindre.</summary>
    [ObservableProperty] private bool _offerJoin;

    public bool CanConfirm => !IsBusy;

    private RemoteStoreOptions Options()
    {
        string? key = null;
        if (IsSftp && !string.IsNullOrWhiteSpace(PrivateKeyPath))
        {
            try { key = File.ReadAllText(PrivateKeyPath.Trim().Trim('"')); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            {
                throw new InvalidOperationException(Loc.T("Remote.ErrKeyFile"), ex);
            }
        }
        return new(SelectedKind.Kind, Location.Trim(), NeedsCredentials ? UserName.Trim() : null, NeedsCredentials ? StoragePassword : null,
            NeedsCertificateOption && AllowInvalidCertificate, key, IsSftp ? _confirmedHostKey : null);
    }

    [RelayCommand]
    private async Task TestAsync()
    {
        if (!Validate(checkPassword: false)) return;
        if (!await HostKeyConfirmedAsync()) return;
        await Run(async ct =>
        {
            var store = RemoteStores.Create(Options());
            using (store as IDisposable)
            {
                // Rejoindre : le dossier doit exister (on ne crée rien en testant).
                await store.TestAsync(ct, createFolder: IsCreate);
                // SFTP : empreinte de la clé du serveur, à comparer avec celle affichée par le serveur si on le souhaite.
                Info = Loc.T("Remote.TestOk") + (store.ServerIdentity is { } id ? "\n" + Loc.T("Remote.ServerKey", id) : "");
            }
        });
    }

    [RelayCommand]
    private void SwitchToJoin()
    {
        IsCreate = false;
        OfferJoin = false;
        Error = null;
        Password = PasswordConfirm = "";
    }

    [RelayCommand]
    private async Task ConfirmAsync()
    {
        if (!Validate(checkPassword: true)) return;
        if (!await HostKeyConfirmedAsync()) return;
        if (IsCreate)
        {
            var settingsJson = JsonSerializer.Serialize(SettingsStore.Current, Json.Options);
            await Run(async ct =>
            {
                try
                {
                    await RemoteConfigService.CreateAsync(Options(), string.IsNullOrWhiteSpace(ConfigName) ? Loc.T("Remote.DefaultName") : ConfigName, Password, SelectedPolicy.Key, settingsJson, ct);
                }
                catch (RemoteConfigService.AlreadyExistsException)
                {
                    OfferJoin = true;
                    throw;
                }
                _main.CloseDialog();
                _main.Toast(Loc.T("Remote.CreatedTitle"), Loc.T("Remote.CreatedMsg"));
            });
        }
        else
        {
            await Run(async ct =>
            {
                var header = await RemoteConfigService.JoinAsync(Options(), Password, ct);
                // La configuration de cet appareil va être remplacée : sauvegarde automatique d'abord.
                try { await Backup.CreateAutomaticAsync("avant-configuration-distante"); }
                catch (Exception ex) { Log.Warn("Sauvegarde avant configuration distante : " + ex.Message); }
                Info = Loc.T("Remote.JoinedRestart", header.Name);
                await Task.Delay(1200, ct);
                _main.RestartForRestore();
            });
        }
    }

    [RelayCommand] private void Cancel() => _main.CloseDialog();

    private bool Validate(bool checkPassword)
    {
        Error = null;
        Info = null;
        if (string.IsNullOrWhiteSpace(Location)) return Fail(Loc.T("Remote.ErrNoLocation"));
        if (!checkPassword) return true;
        if (IsCreate && Password.Length < RemoteConfigService.PasswordMinLength) return Fail(Loc.T("Remote.ErrShortPassword", RemoteConfigService.PasswordMinLength));
        if (IsCreate && Password != PasswordConfirm) return Fail(Loc.T("Remote.ErrMismatch"));
        if (!IsCreate && Password.Length == 0) return Fail(Loc.T("Remote.ErrNoPassword"));
        return true;
    }

    private bool Fail(string message)
    {
        Error = message;
        return false;
    }

    private async Task Run(Func<CancellationToken, Task> action)
    {
        IsBusy = true;
        Error = null;
        Info = null;
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            await action(cts.Token);
        }
        catch (OperationCanceledException) { Error = Loc.T("Remote.ErrTimeout"); }
        catch (Exception ex)
        {
            Log.Warn("Configuration distante : " + Log.Describe(ex));
            Error = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
