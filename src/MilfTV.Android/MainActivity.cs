using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Avalonia;
using Avalonia.Android;
using Avalonia.Media;
using MilfTV.Core;

namespace MilfTV.Android;

/// <summary>Activité unique de MilfTV sur Android : prépare les services du système et les données (comme
/// Program.Main sous Windows), puis lance l'interface Avalonia. Les rotations et changements de taille ne recréent
/// pas l'activité : l'état de l'interface et la lecture sont conservés.</summary>
[Activity(
    Label = "MilfTV",
    Theme = "@style/MilfTV.Theme",
    Icon = "@mipmap/ic_launcher",
    MainLauncher = true,
    Exported = true,
    LaunchMode = LaunchMode.SingleTask,
    ResizeableActivity = true,
    SupportsPictureInPicture = false,
    WindowSoftInputMode = SoftInput.AdjustResize,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.SmallestScreenSize
                           | ConfigChanges.ScreenLayout | ConfigChanges.UiMode | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden
                           | ConfigChanges.Navigation | ConfigChanges.Density)]
public sealed class MainActivity : AvaloniaMainActivity<App>
{
    internal static MainActivity? Current { get; private set; }

    /// <summary>Initialisation du processus faite (réglages lus, gestionnaires d'erreurs posés).</summary>
    private static bool _processInitialized;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        Current = this;
        AndroidServices.Install(this);
        // Une seule fois par processus : Android peut recréer l'activité dans le même processus (langue ou taille de police
        // du système changée, retour depuis l'accueil sur Android 11 et moins) ; relire les réglages remplaçait alors ceux
        // que l'appli utilisait (modifications perdues) et doublait les gestionnaires d'erreurs.
        if (!_processInitialized)
        {
            _processInitialized = true;
            AppDomain.CurrentDomain.UnhandledException += (_, e) => Log.Error("Exception non gérée", e.ExceptionObject as Exception);
            TaskScheduler.UnobservedTaskException += (_, e) =>
            {
                Log.Warn("Tâche non observée : " + e.Exception.GetBaseException().Message);
                e.SetObserved();
            };
            Log.Info($"Démarrage de MilfTV {AppVersion.DisplayWithBuild} (Android {Build.VERSION.Release}, {Build.Manufacturer} {Build.Model})");
            // Restauration préparée avant la relance : avant toute lecture des réglages et des données.
            Backup.ApplyPendingRestore();
            Data.SettingsStore.Load();
        }
        base.OnCreate(savedInstanceState);
    }

    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder) =>
        base.CustomizeAppBuilder(builder)
            .LogToTrace(Avalonia.Logging.LogEventLevel.Warning)
            .With(new AndroidPlatformOptions { RenderingMode = new[] { AndroidRenderingMode.Egl, AndroidRenderingMode.Software } })
            // Symboles absents des polices d'Android (★ ✓ ♥ ✕ ○) : police embarquée de MilfTV en secours.
            .With(new FontManagerOptions
            {
                FontFallbacks = new[] { new FontFallback { FontFamily = new Avalonia.Media.FontFamily("avares://MilfTV/Assets/Fonts#MilfTV Icons") } },
            });

    /// <summary>Appli de nouveau visible : les ouvertures de flux ne démarrent plus en pause.</summary>
    protected override void OnStart()
    {
        base.OnStart();
        Views.Mobile.MobileShell.OnAppResumed();
    }

    /// <summary>Appli plus visible du tout (bouton Accueil, autre appli) : lecture en pause, réglages enregistrés. Pas dès
    /// OnPause : une fenêtre du système par-dessus (demande d'autorisation, volet) mettait la vidéo en pause.</summary>
    protected override void OnStop()
    {
        base.OnStop();
        Views.Mobile.MobileShell.OnAppPaused();
    }

    protected override void OnDestroy()
    {
        if (Current == this) Current = null;
        base.OnDestroy();
    }

    /// <summary>Lecteur ouvert : paysage, plein écran (barres du système masquées), écran allumé.</summary>
    internal void SetPlayerMode(bool open)
    {
        RunOnUiThread(() =>
        {
            RequestedOrientation = open ? ScreenOrientation.SensorLandscape : ScreenOrientation.Unspecified;
            if (open) Window?.AddFlags(WindowManagerFlags.KeepScreenOn);
            else Window?.ClearFlags(WindowManagerFlags.KeepScreenOn);
            if (Window is { } w && Build.VERSION.SdkInt >= BuildVersionCodes.R && w.InsetsController is { } ic)
            {
                if (open)
                {
                    ic.Hide(WindowInsets.Type.SystemBars());
                    ic.SystemBarsBehavior = (int)WindowInsetsControllerBehavior.ShowTransientBarsBySwipe;
                }
                else ic.Show(WindowInsets.Type.SystemBars());
            }
            else if (Window?.DecorView is { } decor)
            {
#pragma warning disable CA1422 // API remplacée à partir d'Android 11 (branche ci-dessus)
                decor.SystemUiVisibility = open
                    ? (StatusBarVisibility)(SystemUiFlags.Fullscreen | SystemUiFlags.HideNavigation | SystemUiFlags.ImmersiveSticky)
                    : StatusBarVisibility.Visible;
#pragma warning restore CA1422
            }
        });
    }
}
