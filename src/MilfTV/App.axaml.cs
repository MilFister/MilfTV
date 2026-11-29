using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Templates;
using Avalonia.Markup.Xaml;
using MilfTV.Core;
using MilfTV.Data;
using MilfTV.Theming;
using MilfTV.ViewModels;
using MilfTV.Views;

namespace MilfTV;

public partial class App : Application
{
    /// <summary>Nettoyage des extractions des anciennes versions (exécutable unique) : seuls les dossiers dont
    /// aucun fichier n'est utilisé (aucune autre copie de MilfTV ouverte) sont supprimés.</summary>
    private static void CleanOldExtractions()
    {
        try
        {
            var current = new DirectoryInfo(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar));
            // Exécutable unique : …\Temp\.net\MilfTV\<empreinte>\ ; sinon (dossier normal) rien à faire.
            if (current.Parent is not { Name: "MilfTV" } root || root.Parent?.Name != ".net") return;
            foreach (var dir in root.EnumerateDirectories())
            {
                if (string.Equals(dir.FullName, current.FullName, StringComparison.OrdinalIgnoreCase)) continue;
                if (DateTime.UtcNow - dir.LastWriteTimeUtc < TimeSpan.FromDays(2)) continue;
                var probe = Path.Combine(dir.FullName, "libmpv-2.dll");
                try
                {
                    // Fichier verrouillé : cette version est en cours d'utilisation, on n'y touche pas.
                    if (File.Exists(probe)) using (File.Open(probe, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
                    dir.Delete(true);
                    Log.Info("Ancienne extraction supprimée : " + dir.Name);
                }
                catch { /* en cours d'utilisation ou protégé : laissé */ }
            }
        }
        catch (Exception ex) { Log.Warn("Nettoyage des extractions : " + ex.Message); }
    }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        // Un contrôle masqué par un style (menu en icônes seules, bloc étroit, écran de téléphone…) n'est pas remesuré
        // par Avalonia : son parent garderait sa taille d'avant. Le contrôle et son parent sont donc recalculés à chaque changement
        // venu d'un style. Pas pour les autres : les listes virtualisées masquent et réaffichent leurs éléments recyclés pendant
        // leur propre mesure, et les recalculer relancerait la mise en page en boucle (saccades au défilement).
        Avalonia.Visual.IsVisibleProperty.Changed.AddClassHandler<Avalonia.Layout.Layoutable>((c, e) =>
        {
            if (e.Priority <= Avalonia.Data.BindingPriority.LocalValue) return;
            c.InvalidateMeasure();
            (Avalonia.VisualTree.VisualExtensions.GetVisualParent(c) as Avalonia.Layout.Layoutable)?.InvalidateMeasure();
        });
    }

#if !ANDROID
    private static MainWindow OpenMainWindow(IClassicDesktopStyleApplicationLifetime desktop)
    {
        Core.RemoteConfig.RemoteConfigService.MarkStartupOver();
        var vm = new MainViewModel();
        var window = new MainWindow { DataContext = vm };
        desktop.MainWindow = window;
        desktop.ShutdownRequested += (_, _) => vm.Shutdown();
        Updates.Downloaded += v => vm.Toast(Localization.Loc.T("Update.ReadyTitle"), Localization.Loc.T("Update.ReadyMsg", v));
        Updates.Start();
        Core.RemoteConfig.RemoteConfigService.StartBackground();
        return window;
    }
#endif

    public override void OnFrameworkInitializationCompleted()
    {
        var firstRun = SettingsStore.IsFirstRun;
        if (!SettingsStore.IsLoaded) SettingsStore.Load();
        Localization.Loc.SetLanguage(SettingsStore.Current.Language);
        // Configuration distante (une fois les textes chargés, pour ses messages) : configuration rejointe à adopter,
        // puis synchronisation rapide si la clé est mémorisée ; elle peut réécrire les réglages, relus ensuite.
        if (Core.RemoteConfig.RemoteConfigService.Startup())
        {
            SettingsStore.Load();
            Localization.Loc.SetLanguage(SettingsStore.Current.Language);
        }
        SettingsStore.EnsureProfiles();
        if (firstRun)
        {
            // Première utilisation : langues audio et sous-titres selon la langue de l'interface.
            SettingsStore.Current.AudioLanguages = Localization.Loc.DefaultAudioLanguages(Localization.Loc.Lang);
            SettingsStore.Current.SubtitleLanguages = Localization.Loc.DefaultSubtitleLanguages(Localization.Loc.Lang);
        }
        // Copies temporaires des fichiers choisis sous Android (sauvegarde lue, clé privée) : effacées.
        _ = Task.Run(Views.PickedFiles.CleanupImports);
        ThemeService.SetCustomThemes(SettingsStore.Current.CustomThemes);
        ThemeService.Apply(SettingsStore.Current.ThemeMode, SettingsStore.Current.ColorTheme);
        if (PlatformSettings is { } ps)
            ps.ColorValuesChanged += (_, _) =>
            {
                if (ThemeService.CurrentMode == "System")
                    ThemeService.Apply("System", ThemeService.Current.Id);
            };

        Avalonia.Threading.Dispatcher.UIThread.UnhandledException += (_, e) =>
        {
            Log.Error("Erreur inattendue dans l'interface", e.Exception);
            e.Handled = true;
            try
            {
                if (((ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow?.DataContext
                     ?? (ApplicationLifetime as ISingleViewApplicationLifetime)?.MainView?.DataContext) is MainViewModel main)
                    main.Toast(Localization.Loc.T("Err.Unexpected"), e.Exception.GetBaseException().Message, true);
            }
            catch { /* on ne relance pas d'erreur depuis le filet de sécurité */ }
        };

#if ANDROIDTV
        // Android TV : coque pour la télécommande (projet src/MilfTV.AndroidTV).
        if (ApplicationLifetime is ISingleViewApplicationLifetime single)
            single.MainView = Views.Tv.TvShell.CreateRoot();
#elif ANDROID
        // Android : une seule vue (le mot de passe de la configuration distante d'abord, si besoin).
        if (ApplicationLifetime is ISingleViewApplicationLifetime single)
            single.MainView = Views.Mobile.MobileShell.CreateRoot();
#else
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (Core.RemoteConfig.RemoteConfigService.NeedsPassword)
            {
                // Configuration distante : mot de passe d'abord (fréquence choisie à sa création), puis MilfTV.
                var gate = new RemoteGateWindow();
                gate.Unlocked += () =>
                {
                    // La synchronisation a pu mettre à jour les réglages : relus avant l'ouverture.
                    SettingsStore.Load();
                    Localization.Loc.SetLanguage(SettingsStore.Current.Language);
                    SettingsStore.EnsureProfiles();
                    ThemeService.SetCustomThemes(SettingsStore.Current.CustomThemes);
        ThemeService.Apply(SettingsStore.Current.ThemeMode, SettingsStore.Current.ColorTheme);
                    OpenMainWindow(desktop).Show();
                    gate.Close();
                };
                desktop.MainWindow = gate;
            }
            else
            {
                OpenMainWindow(desktop);
            }
        }
#endif
        _ = Task.Run(() => Images.ImageLoader.TrimDiskCache());
        _ = Task.Run(CleanOldExtractions);
        base.OnFrameworkInitializationCompleted();
    }
}

/// <summary>Associe automatiquement XxxViewModel → XxxView.</summary>
public sealed class ViewLocator : IDataTemplate
{
    private static readonly Dictionary<Type, Type?> Cache = new();
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<object, Control> Views = new();

    public Control? Build(object? data)
    {
        if (data is null) return null;
        // Les pages principales gardent leur vue (défilement, sélection) entre deux navigations.
        if (data is ViewModelBase { KeepView: true } && Views.TryGetValue(data, out var cached) && cached.Parent is null)
            return cached;
        var view = CreateView(data);
        if (view is not null && data is ViewModelBase { KeepView: true }) Views.AddOrUpdate(data, view);
        return view;
    }

    /// <summary>Vue d'un modèle (XxxViewModel → XxxView), sans cache.</summary>
    internal static Control? CreateView(object data)
    {
        var vmType = data.GetType();
        if (!Cache.TryGetValue(vmType, out var viewType))
        {
            var name = vmType.FullName!.Replace(".ViewModels.", ".Views.").Replace("ViewModel", "View");
            viewType = vmType.Assembly.GetType(name);
            Cache[vmType] = viewType;
        }
        if (viewType is null) return new TextBlock { Text = Localization.Loc.T("Err.ViewMissing", vmType.Name) };
        return (Control)Activator.CreateInstance(viewType)!;
    }

    public bool Match(object? data) => data is ViewModelBase;
}
