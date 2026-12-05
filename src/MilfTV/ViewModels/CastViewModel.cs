using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MilfTV.Core;
using MilfTV.Core.Cast;
using MilfTV.Localization;
using MilfTV.Data;
using MilfTV.Providers;

namespace MilfTV.ViewModels;

/// <summary>Diffusion vers un Chromecast ou un téléviseur DLNA : l'appareil lit lui-même le flux, MilfTV sert de
/// télécommande (barre de diffusion). Pendant la diffusion, toute chaîne, tout film ou épisode lancé part sur l'appareil.</summary>
public sealed partial class CastViewModel : ObservableObject
{
    private readonly MainViewModel _main;
    private readonly DispatcherTimer _poll;
    private ICastSession? _session;
    private CatalogItem? _item;
    private Series? _series;
    private Episode? _episode;
    private DateTime _lastSave;
    private bool _polling;
    /// <summary>Le média envoyé a déjà été en lecture (ou en pause) sur l'appareil : un retour à l'état « inactif » veut
    /// dire qu'il s'est arrêté (fin du film, arrêt avec la télécommande du téléviseur).</summary>
    private bool _seenActive;
    private int _pollFailures;
    private bool _seekDragging;

    public CastViewModel(MainViewModel main)
    {
        _main = main;
        _poll = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _poll.Tick += async (_, _) => await PollAsync();
    }

    [ObservableProperty] private bool _isActive;
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string? _deviceName;
    [ObservableProperty] private string? _title;
    [ObservableProperty] private string? _subtitle;
    [ObservableProperty] private string? _imageUrl;
    [ObservableProperty] private bool _isLive;
    [ObservableProperty] private bool _isPlaying;
    [ObservableProperty] private double _position;
    [ObservableProperty] private double _duration;
    [ObservableProperty] private double _volume = -1;
    [ObservableProperty] private string? _statusText;
    [ObservableProperty] private string? _error;

    public bool CanSeek => !IsLive && Duration > 0;
    public bool HasVolume => Volume >= 0;
    public string PositionText => Format(Position);
    public string DurationText => Format(Duration);

    partial void OnIsLiveChanged(bool value) => OnPropertyChanged(nameof(CanSeek));
    partial void OnDurationChanged(double value)
    {
        OnPropertyChanged(nameof(CanSeek));
        OnPropertyChanged(nameof(DurationText));
    }
    partial void OnPositionChanged(double value) => OnPropertyChanged(nameof(PositionText));
    partial void OnVolumeChanged(double value) => OnPropertyChanged(nameof(HasVolume));

    private static string Format(double seconds)
    {
        var t = TimeSpan.FromSeconds(Math.Max(0, seconds));
        return t.TotalHours >= 1 ? t.ToString(@"h\:mm\:ss") : t.ToString(@"m\:ss");
    }

    // ───────────── Démarrage ─────────────

    /// <summary>Ouvre le choix de l'appareil pour diffuser ce que montre le lecteur.</summary>
    public void OpenPicker() => _main.ShowDialog(new CastPickerViewModel(_main, this));

    /// <summary>Diffuse sur l'appareil choisi le média ouvert dans le lecteur, à sa position actuelle ; le lecteur se ferme.</summary>
    public async Task StartFromPlayerAsync(CastDevice device)
    {
        var p = _main.Player;
        CatalogItem? item = p.CurrentChannel ?? (CatalogItem?)p.CurrentMovie ?? p.CurrentSeries;
        if (item is null)
        {
            _main.Toast(Loc.T("Cast.Title"), Loc.T("Cast.ErrNothing"), true);
            return;
        }
        var episode = p.CurrentSeries is not null ? p.CurrentEpisode : null;
        var start = p.IsLive ? 0 : p.Position;
        await ConnectAsync(device);
        if (_session is null) return;
        if (await LoadAsync(item, p.CurrentSeries, episode, start)) p.Close();
    }

    /// <summary>Pendant la diffusion : la chaîne, le film ou l'épisode lancé part sur l'appareil (reprise comme dans le lecteur).</summary>
    public Task PlayAsync(CatalogItem item, Series? series = null, Episode? episode = null, bool fromStart = false)
    {
        double start = 0;
        if (item is not LiveChannel && !fromStart && _main.Lib.Prefs.ResumePlayback
            && _main.Lib.GetWatch(episode?.Key ?? item.Key) is { Watched: false, Position: > 30 } w)
            start = w.Position - 3;
        return LoadAsync(item, series, episode, start);
    }

    private async Task ConnectAsync(CastDevice device)
    {
        if (_session is { } old && old.Device.Id == device.Id && old.Device.Kind == device.Kind) return;
        await DisconnectAsync(stopDevice: false);
        IsBusy = true;
        Error = null;
        try
        {
            _session = await CastSessions.ConnectAsync(device, CancellationToken.None);
            DeviceName = device.Name;
            Log.Info($"Diffusion : connecté à {device.Name} ({device.KindLabel})");
        }
        catch (Exception ex)
        {
            Log.Warn("Diffusion, connexion : " + Log.Describe(ex));
            _main.Toast(Loc.T("Cast.Title"), ex is CastException ? ex.Message : Loc.T("Cast.ErrConnect", device.Name), true);
        }
        finally { IsBusy = false; }
    }

    private async Task<bool> LoadAsync(CatalogItem item, Series? series, Episode? episode, double start)
    {
        if (_session is not { } session) return false;
        SaveProgress(final: true);
        IsBusy = true;
        Error = null;
        StatusText = Loc.T("Cast.Loading");
        try
        {
            var info = await _main.Lib.ResolveAsync(series ?? item, episode);
            if (string.IsNullOrWhiteSpace(info.Url)) throw new CastException(Loc.T("Player.EmptyUrl"));
            if (!info.Url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !info.Url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                throw new CastException(Loc.T("Cast.ErrScheme"));
            var live = item is LiveChannel;
            // Chromecast : HLS plutôt que MPEG-TS brut (non lu par le récepteur de Google) ; DLNA : le flux d'origine.
            var url = session.Device.Kind == CastKind.GoogleCast && info.HlsUrl is { } hls ? hls : info.Url;
            var (title, subtitle, image) = Describe(item, series, episode);
            var media = new CastMedia(url, title, subtitle, image, live, CastMedia.GuessContentType(url, live));
            if (!string.IsNullOrWhiteSpace(info.Referrer) || !string.IsNullOrWhiteSpace(info.UserAgent) && info.UserAgent != Http.DefaultUserAgent)
                Log.Info("Diffusion : la source demande un User-Agent ou un Referer particulier, que l'appareil n'enverra pas");
            Log.Info($"Diffusion : envoi de « {title} » ({media.ContentType}, {(live ? "direct" : "VOD")}) à {session.Device.Name}");
            _seenActive = false;
            await session.LoadAsync(media, start, CancellationToken.None);
            _item = item;
            _series = series;
            _episode = episode;
            Title = title;
            Subtitle = subtitle;
            ImageUrl = image;
            IsLive = live;
            Position = live ? 0 : start;
            Duration = 0;
            IsPlaying = true;
            IsActive = true;
            StatusText = Loc.T("Cast.OnDevice", session.Device.Name);
            _pollFailures = 0;
            _poll.Start();
            if (live && item is LiveChannel ch)
                _main.Lib.SaveWatch(new WatchEntry { Key = ch.Key, Kind = ContentKind.Live, ItemId = ch.Id, Title = ch.Name, ImageUrl = ch.ImageUrl });
            return true;
        }
        catch (Exception ex)
        {
            Log.Warn("Diffusion, envoi : " + Log.Describe(ex));
            var message = ex is CastException or ProviderException ? ex.Message : Loc.T("Cast.ErrFormat", session.Device.Name);
            _main.Toast(Loc.T("Cast.Title"), message, true);
            if (IsActive) { Error = message; StatusText = Loc.T("Cast.OnDevice", session.Device.Name); }
            else await DisconnectAsync(stopDevice: false);
            return false;
        }
        finally { IsBusy = false; }
    }

    private static (string Title, string? Subtitle, string? Image) Describe(CatalogItem item, Series? series, Episode? episode) => item switch
    {
        LiveChannel ch => (ch.Name, ch.Number > 0 ? Loc.T("Player.ChannelNumber", ch.Number) : null, ch.ImageUrl),
        Movie m => (TextNorm.SplitYear(m.Name).Title, m.YearText, m.ImageUrl),
        _ when series is not null && episode is not null => (TextNorm.StripPrefix(series.Name),
            string.IsNullOrWhiteSpace(episode.Title) ? episode.Code : $"{episode.Code} · {episode.Title}", episode.ImageUrl ?? series.ImageUrl),
        _ => (item.Name, null, item.ImageUrl),
    };

    // ───────────── Télécommande ─────────────

    [RelayCommand]
    private async Task TogglePauseAsync()
    {
        if (_session is null) return;
        await RunAsync(async ct =>
        {
            if (IsPlaying) await _session.PauseAsync(ct); else await _session.PlayAsync(ct);
            IsPlaying = !IsPlaying;
        });
    }

    [RelayCommand]
    private Task SeekByAsync(string seconds) => SeekToAsync(Position + double.Parse(seconds, System.Globalization.CultureInfo.InvariantCulture));

    public Task SeekToAsync(double seconds)
    {
        if (_session is null || !CanSeek) return Task.CompletedTask;
        var target = Math.Clamp(seconds, 0, Math.Max(0, Duration - 2));
        Position = target;
        return RunAsync(ct => _session.SeekAsync(target, ct));
    }

    /// <summary>Glissement de la barre de progression : la position affichée ne bouge plus avec l'appareil.</summary>
    public void BeginSeekDrag() => _seekDragging = true;
    public async Task EndSeekDragAsync(double seconds)
    {
        _seekDragging = false;
        await SeekToAsync(seconds);
    }

    public Task SetVolumeAsync(double percent)
    {
        if (_session is null) return Task.CompletedTask;
        Volume = Math.Clamp(percent, 0, 100);
        return RunAsync(ct => _session.SetVolumeAsync(Volume / 100, ct));
    }

    [RelayCommand]
    private Task VolumeStepAsync(string delta) =>
        SetVolumeAsync(Math.Max(0, Volume) + double.Parse(delta, System.Globalization.CultureInfo.InvariantCulture));

    /// <summary>Arrête la diffusion : la lecture s'arrête sur l'appareil et la télécommande disparaît.</summary>
    [RelayCommand]
    private Task StopAsync() => DisconnectAsync(stopDevice: true);

    private async Task RunAsync(Func<CancellationToken, Task> action)
    {
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            await action(cts.Token);
            Error = null;
        }
        catch (Exception ex)
        {
            Log.Warn("Diffusion, commande : " + Log.Describe(ex));
            Error = ex is CastException ? ex.Message : Loc.T("Cast.ErrNoAnswer", DeviceName ?? "");
        }
    }

    private async Task PollAsync()
    {
        if (_polling || _session is not { } session) return;
        _polling = true;
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var s = await session.GetStatusAsync(cts.Token);
            _pollFailures = 0;
            if (!ReferenceEquals(session, _session)) return;
            if (!_seekDragging && !IsLive) Position = s.Position;
            if (s.Duration > 0) Duration = s.Duration;
            if (s.Volume is { } v) Volume = Math.Round(v * 100);
            IsPlaying = s.State is CastState.Playing or CastState.Buffering or CastState.Loading;
            StatusText = s.State switch
            {
                CastState.Buffering or CastState.Loading => Loc.T("Cast.Buffering", session.Device.Name),
                CastState.Paused => Loc.T("Cast.Paused", session.Device.Name),
                _ => Loc.T("Cast.OnDevice", session.Device.Name),
            };
            if (s.State == CastState.Error) Error = s.Error ?? Loc.T("Cast.ErrPlayback");
            if (s.State is CastState.Playing or CastState.Paused or CastState.Buffering) _seenActive = true;
            // Fin : signalée par Chromecast (« FINISHED »), ou retour à l'état inactif après la lecture (téléviseur DLNA,
            // arrêt avec la télécommande de l'appareil) : la barre de diffusion disparaît. Vu seulement si l'arrêt
            // intervient près de la fin.
            var stoppedOnDevice = s.State == CastState.Idle && _seenActive;
            if (s.State == CastState.Ended || stoppedOnDevice)
            {
                var nearEnd = s.State == CastState.Ended || (Duration > 0 && Position >= Duration * 0.95);
                SaveProgress(final: true, ended: nearEnd);
                await DisconnectAsync(stopDevice: false);
                return;
            }
            if ((DateTime.UtcNow - _lastSave).TotalSeconds >= 15) SaveProgress(final: false);
        }
        catch (Exception ex)
        {
            // Appareil éteint ou hors du réseau : après quelques échecs, la diffusion est considérée comme terminée.
            if (++_pollFailures >= 5)
            {
                Log.Warn("Diffusion : appareil injoignable (" + ex.Message + ")");
                _main.Toast(Loc.T("Cast.Title"), Loc.T("Cast.ErrLost", DeviceName ?? ""), true);
                await DisconnectAsync(stopDevice: false);
            }
        }
        finally { _polling = false; }
    }

    /// <summary>Progression enregistrée comme dans le lecteur (Reprendre la lecture, épisodes vus).</summary>
    private void SaveProgress(bool final, bool ended = false)
    {
        _lastSave = DateTime.UtcNow;
        if (!IsActive || IsLive || Duration <= 0) return;
        var pos = ended ? Duration : Position;
        if (pos < 5 && !ended) return;
        var watched = ended || pos / Duration * 100 >= Math.Clamp(_main.Lib.Prefs.WatchedThresholdPercent, 50, 100);
        if (_episode is { } ep && _series is { } s)
        {
            _main.Lib.SaveWatch(new WatchEntry
            {
                Key = ep.Key, Kind = ContentKind.Episode, ItemId = ep.Id, ParentId = s.Id, Title = TextNorm.StripPrefix(s.Name),
                Subtitle = Subtitle, ImageUrl = ep.ImageUrl ?? s.ImageUrl, Position = watched ? Duration : pos, Duration = Duration, Watched = watched,
            });
            ep.Progress = watched ? 100 : pos / Duration * 100;
            ep.IsWatched = watched;
            // Série peut-être finie (ou plus finie : épisode revu en partie) : l'accueil et les pastilles suivent.
            if (final && (watched || s.IsWatched)) _ = _main.RefreshSeriesCompletedAsync(s);
        }
        else if (_item is Movie m)
        {
            _main.Lib.SaveWatch(new WatchEntry
            {
                Key = m.Key, Kind = ContentKind.Movie, ItemId = m.Id, Title = TextNorm.StripPrefix(m.Name), Subtitle = m.YearText,
                ImageUrl = m.ImageUrl, Position = watched ? Duration : pos, Duration = Duration, Watched = watched,
            });
        }
        if (final) _main.OnWatchChanged();
    }

    private async Task DisconnectAsync(bool stopDevice)
    {
        _poll.Stop();
        SaveProgress(final: true);
        var session = _session;
        _session = null;
        IsActive = false;
        IsPlaying = false;
        Error = null;
        _item = null;
        _series = null;
        _episode = null;
        if (session is null) return;
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            if (stopDevice) await session.StopAsync(cts.Token);
        }
        catch (Exception ex) { Log.Warn("Diffusion, arrêt : " + ex.Message); }
        try { await session.DisposeAsync(); } catch { /* ignoré */ }
        Log.Info("Diffusion terminée");
    }

    /// <summary>Fermeture de l'application : la lecture continue sur l'appareil, la connexion se ferme.</summary>
    public void Shutdown()
    {
        _poll.Stop();
        SaveProgress(final: false);
        if (_session is { } s) _ = s.DisposeAsync().AsTask();
        _session = null;
    }
}

/// <summary>Choix de l'appareil de diffusion : recherche sur le réseau local, liste mise à jour à chaque réponse.</summary>
public sealed partial class CastPickerViewModel : ViewModelBase
{
    private readonly MainViewModel _main;
    private readonly CastViewModel _cast;
    private CancellationTokenSource? _search;

    public CastPickerViewModel(MainViewModel main, CastViewModel cast)
    {
        _main = main;
        _cast = cast;
        _ = SearchAsync();
    }

    public ObservableCollection<CastDevice> Devices { get; } = new();
    [ObservableProperty] private bool _isSearching;
    public bool IsEmpty => !IsSearching && Devices.Count == 0;
    partial void OnIsSearchingChanged(bool value) => OnPropertyChanged(nameof(IsEmpty));

    [RelayCommand]
    private async Task SearchAsync()
    {
        _search?.Cancel();
        var cts = _search = new CancellationTokenSource();
        Devices.Clear();
        IsSearching = true;
        try
        {
            await CastDiscovery.DiscoverAsync(TimeSpan.FromSeconds(4), d => Dispatcher.UIThread.Post(() =>
            {
                if (cts.IsCancellationRequested || Devices.Any(x => x.Kind == d.Kind && x.Id == d.Id)) return;
                var i = 0;
                while (i < Devices.Count && string.Compare(Devices[i].Name, d.Name, StringComparison.CurrentCultureIgnoreCase) <= 0) i++;
                Devices.Insert(i, d);
                OnPropertyChanged(nameof(IsEmpty));
            }), cts.Token);
        }
        catch (Exception ex) { Log.Warn("Diffusion, recherche : " + ex.Message); }
        finally
        {
            if (ReferenceEquals(_search, cts)) IsSearching = false;
        }
    }

    [RelayCommand]
    private async Task SelectAsync(CastDevice device)
    {
        _search?.Cancel();
        _main.CloseDialog();
        await _cast.StartFromPlayerAsync(device);
    }

    [RelayCommand]
    private void Cancel()
    {
        _search?.Cancel();
        _main.CloseDialog();
    }
}
