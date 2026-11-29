using Avalonia;
using Avalonia.Controls;
using MilfTV.Core;

namespace MilfTV.Controls;

/// <summary>Android : pas de lecteur YouTube intégré (WebView2 est propre à Windows). Les bandes-annonces s'ouvrent
/// dans l'application YouTube ou le navigateur (<see cref="IsRuntimeAvailable"/> faux) ; ce contrôle garde
/// l'interface de la version Windows pour les vues communes (aperçu au survol, inutilisé sur écran tactile).</summary>
public sealed class TrailerHost : Panel
{
    public static readonly StyledProperty<string?> VideoKeyProperty = AvaloniaProperty.Register<TrailerHost, string?>(nameof(VideoKey));
    public static readonly StyledProperty<bool> MutedProperty = AvaloniaProperty.Register<TrailerHost, bool>(nameof(Muted));
    public static readonly StyledProperty<int> VolumeProperty = AvaloniaProperty.Register<TrailerHost, int>(nameof(Volume), 100);
    public static readonly StyledProperty<bool> AutoplayProperty = AvaloniaProperty.Register<TrailerHost, bool>(nameof(Autoplay));
    public static readonly StyledProperty<bool> ShowControlsProperty = AvaloniaProperty.Register<TrailerHost, bool>(nameof(ShowControls));
    public static readonly StyledProperty<string?> PosterUrlProperty = AvaloniaProperty.Register<TrailerHost, string?>(nameof(PosterUrl));
    public static readonly StyledProperty<string?> TrailerLanguageProperty = AvaloniaProperty.Register<TrailerHost, string?>(nameof(TrailerLanguage));
    public static readonly DirectProperty<TrailerHost, bool> IsPlayingProperty =
        AvaloniaProperty.RegisterDirect<TrailerHost, bool>(nameof(IsPlaying), o => o.IsPlaying);
    public static readonly DirectProperty<TrailerHost, bool> HasErrorProperty =
        AvaloniaProperty.RegisterDirect<TrailerHost, bool>(nameof(HasError), o => o.HasError);

    public string? VideoKey { get => GetValue(VideoKeyProperty); set => SetValue(VideoKeyProperty, value); }
    public bool Muted { get => GetValue(MutedProperty); set => SetValue(MutedProperty, value); }
    public int Volume { get => GetValue(VolumeProperty); set => SetValue(VolumeProperty, value); }
    public bool Autoplay { get => GetValue(AutoplayProperty); set => SetValue(AutoplayProperty, value); }
    public bool ShowControls { get => GetValue(ShowControlsProperty); set => SetValue(ShowControlsProperty, value); }
    public string? PosterUrl { get => GetValue(PosterUrlProperty); set => SetValue(PosterUrlProperty, value); }
    public string? TrailerLanguage { get => GetValue(TrailerLanguageProperty); set => SetValue(TrailerLanguageProperty, value); }
    public bool IsPlaying => false;
    public bool HasError => true;

#pragma warning disable CS0067 // événements de l'interface commune, jamais déclenchés ici
    public event EventHandler? PlaybackStarted;
    public event EventHandler? PlaybackEnded;
    public event EventHandler<int>? PlaybackFailed;
    public event EventHandler? Unavailable;
    public event EventHandler? EscapePressed;
    public event EventHandler? SurfaceClicked;
    public event EventHandler? WheelScrolled;
    public event EventHandler<bool>? FullScreenChanged;
#pragma warning restore CS0067

    /// <summary>Pas de lecteur intégré : les bandes-annonces s'ouvrent dans YouTube.</summary>
    public static bool IsRuntimeAvailable => false;

    public static string? ParseYoutubeId(string? raw) => YoutubeIds.Parse(raw);

    public static void MarkUnavailable() { }

    public void Play(string youtubeKey, bool muted) { }
    public void Stop() => SetCurrentValue(VideoKeyProperty, null);
    public void TogglePause() { }
    public void ReleaseEngine() { }
    public void ReleaseFocus() { }
    internal void DevReportVolume() { }
}
