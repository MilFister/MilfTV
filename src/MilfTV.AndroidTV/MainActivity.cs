using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Avalonia;
using Avalonia.Android;
using Avalonia.Media;
using MilfTV.Core;

namespace MilfTV.Android;

/// <summary>Activité unique de MilfTV sur Android TV : prépare les services du système et les données, puis lance
/// l'interface Avalonia (coque Views/Tv/TvShell). Toujours en paysage ; apparaît dans la rangée des applications du
/// téléviseur (catégorie LEANBACK_LAUNCHER, bannière du manifeste).</summary>
[Activity(
    Label = "MilfTV",
    Theme = "@style/MilfTV.Theme",
    Icon = "@mipmap/ic_launcher",
    MainLauncher = true,
    Exported = true,
    LaunchMode = LaunchMode.SingleTask,
    ScreenOrientation = ScreenOrientation.SensorLandscape,
    ResizeableActivity = true,
    SupportsPictureInPicture = false,
    WindowSoftInputMode = SoftInput.AdjustResize,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.SmallestScreenSize
                           | ConfigChanges.ScreenLayout | ConfigChanges.UiMode | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden
                           | ConfigChanges.Navigation | ConfigChanges.Density)]
[IntentFilter(new[] { Intent.ActionMain }, Categories = new[] { Intent.CategoryLeanbackLauncher })]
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
            Log.Info($"Démarrage de MilfTV {AppVersion.DisplayWithBuild} pour Android TV (Android {Build.VERSION.Release}, {Build.Manufacturer} {Build.Model})");
            // Restauration préparée avant la relance : avant toute lecture des réglages et des données.
            Backup.ApplyPendingRestore();
            Data.SettingsStore.Load();
        }
        base.OnCreate(savedInstanceState);
        // Plein écran permanent : un téléviseur n'affiche pas de barres du système.
        HideSystemBars();
    }

    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder) =>
        base.CustomizeAppBuilder(builder)
            .LogToTrace(Avalonia.Logging.LogEventLevel.Warning)
            .With(new AndroidPlatformOptions { RenderingMode = RenderingModes() })
            // Symboles absents des polices d'Android (★ ✓ ♥ ✕ ○) : police embarquée de MilfTV en secours.
            .With(new FontManagerOptions
            {
                FontFallbacks = new[] { new FontFallback { FontFamily = new Avalonia.Media.FontFamily("avares://MilfTV/Assets/Fonts#MilfTV Icons") } },
            });

    private static AndroidRenderingMode[] RenderingModes()
    {
#if DEBUG
        // Essai (versions de test seulement) : rendu logiciel forcé par un fichier « force-software » dans les données de
        // l'appli (adb shell run-as … touch files/force-software), pour isoler un défaut d'affichage du rendu OpenGL.
        if (File.Exists(Path.Combine(global::Android.App.Application.Context.FilesDir!.AbsolutePath, "force-software")))
        {
            Log.Info("Rendu logiciel forcé (essai)");
            return new[] { AndroidRenderingMode.Software };
        }
#endif
        return new[] { AndroidRenderingMode.Egl, AndroidRenderingMode.Software };
    }

    public override void OnWindowFocusChanged(bool hasFocus)
    {
        base.OnWindowFocusChanged(hasFocus);
        if (hasFocus) HideSystemBars();
    }

    /// <summary>Appli de nouveau visible : les ouvertures de flux ne démarrent plus en pause.</summary>
    protected override void OnStart()
    {
        base.OnStart();
        Views.Tv.TvShell.OnAppResumed();
    }

    /// <summary>Appli plus visible du tout (bouton Accueil, autre appli) : lecture en pause, réglages enregistrés. Pas dès
    /// OnPause : une fenêtre du système par-dessus (demande d'autorisation, volet) mettait la vidéo en pause.</summary>
    protected override void OnStop()
    {
        base.OnStop();
        Views.Tv.TvShell.OnAppPaused();
    }

    protected override void OnDestroy()
    {
        if (Current == this) Current = null;
        base.OnDestroy();
    }

    /// <summary>Lecteur ouvert : écran gardé allumé (l'orientation et le plein écran sont permanents sur un téléviseur).</summary>
    internal void SetPlayerMode(bool open)
    {
        RunOnUiThread(() =>
        {
            if (open) Window?.AddFlags(WindowManagerFlags.KeepScreenOn);
            else Window?.ClearFlags(WindowManagerFlags.KeepScreenOn);
            HideSystemBars();
        });
    }

    private void HideSystemBars()
    {
        if (Window is { } w && Build.VERSION.SdkInt >= BuildVersionCodes.R && w.InsetsController is { } ic)
        {
            ic.Hide(WindowInsets.Type.SystemBars());
            ic.SystemBarsBehavior = (int)WindowInsetsControllerBehavior.ShowTransientBarsBySwipe;
        }
        else if (Window?.DecorView is { } decor)
        {
#pragma warning disable CA1422 // API remplacée à partir d'Android 11 (branche ci-dessus)
            decor.SystemUiVisibility = (StatusBarVisibility)(SystemUiFlags.Fullscreen | SystemUiFlags.HideNavigation | SystemUiFlags.ImmersiveSticky);
#pragma warning restore CA1422
        }
    }
}
