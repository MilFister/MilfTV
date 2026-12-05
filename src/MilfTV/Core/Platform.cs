using System.Diagnostics;

namespace MilfTV.Core;

/// <summary>Services qui dépendent du système. Sous Windows, les comportements par défaut ci-dessous ; sur Android, la
/// tête Android (MainActivity) renseigne les délégués au démarrage, avant l'ouverture de l'interface.</summary>
public static class Platform
{
    /// <summary>Appareil mobile (Android) : écran tactile, pas de survol, pas de fenêtres multiples.</summary>
    public static bool IsMobile => OperatingSystem.IsAndroid() || OperatingSystem.IsIOS();

    /// <summary>Version Android TV (projet src/MilfTV.AndroidTV, APK distinct) : télécommande, écran vu de loin.</summary>
#if ANDROIDTV
    public static bool IsTv => true;
#else
    public static bool IsTv => false;
#endif

    /// <summary>Ouvrir un dossier dans le gestionnaire de fichiers du système (Windows seulement).</summary>
    public static bool CanOpenFolders => OperatingSystem.IsWindows();

    /// <summary>Android : ouvre une adresse (navigateur, application YouTube…).</summary>
    public static Action<string>? OpenUrlHandler { get; set; }

    /// <summary>Android : une application sait-elle ouvrir une page web ? Beaucoup de téléviseurs n'ont pas de navigateur.</summary>
    public static Func<bool>? CanOpenWebHandler { get; set; }

    /// <summary>Une page web peut s'ouvrir sur cet appareil (sinon : QR code à scanner avec un téléphone).</summary>
    public static bool CanOpenWeb
    {
        get
        {
            try { return CanOpenWebHandler?.Invoke() ?? !IsMobile; }
            catch { return false; }
        }
    }

    /// <summary>Android : système et appareil, pour un signalement (« Android 14 (API 34), Samsung SM-S911B »).</summary>
    public static Func<string>? DeviceInfoHandler { get; set; }

    /// <summary>Android : chiffrement des secrets par une clé du magasin de clés du système (à la place de DPAPI).</summary>
    public static Func<byte[], byte[]>? ProtectHandler { get; set; }
    public static Func<byte[], byte[]>? UnprotectHandler { get; set; }

    /// <summary>Android : relance l'application (restauration d'une sauvegarde, configuration distante rejointe).</summary>
    public static Action? RestartHandler { get; set; }

    /// <summary>Android : lecteur ouvert (plein écran, paysage, écran allumé) ou fermé.</summary>
    public static Action<bool>? PlayerModeHandler { get; set; }

    /// <summary>Android : dessine un émoji (image PNG carrée de la taille donnée) avec la police d'émojis du système,
    /// que le moteur de dessin de l'interface ne sait pas lire.</summary>
    public static Func<string, int, byte[]?>? EmojiRenderer { get; set; }

    /// <summary>Android : verrou de multidiffusion Wi-Fi, sans lequel le système filtre les réponses des appareils de
    /// diffusion (recherche des Chromecast et téléviseurs DLNA).</summary>
    public static Func<IDisposable?>? MulticastLockHandler { get; set; }

    public static IDisposable? AcquireMulticastLock()
    {
        try { return MulticastLockHandler?.Invoke(); }
        catch (Exception ex)
        {
            Log.Warn("Verrou de multidiffusion : " + ex.Message);
            return null;
        }
    }

    /// <summary>Android : dossier des enregistrements par défaut.</summary>
    public static string? DefaultRecordingsFolder { get; set; }

    public static void OpenUrl(string url)
    {
        if (OpenUrlHandler is { } open)
        {
            open(url);
            return;
        }
        Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
    }

    public static void SetPlayerMode(bool open)
    {
        try { PlayerModeHandler?.Invoke(open); }
        catch (Exception ex) { Log.Warn("Mode lecteur : " + ex.Message); }
    }

    /// <summary>Son interrompu par le système (Android : une autre appli prend le son, appel, casque débranché) : la
    /// lecture se met en pause. <c>true</c> si l'interruption est passagère (la lecture reprendra à sa fin).
    /// Levé hors du fil de l'interface.</summary>
    public static event Action<bool>? AudioInterrupted;

    /// <summary>Interruption passagère terminée (fin d'appel, message vocal) : la lecture reprend si elle avait été mise
    /// en pause pour elle. Levé hors du fil de l'interface.</summary>
    public static event Action? AudioRestored;

    /// <summary>Travail à poursuivre appli en arrière-plan (Android : service de premier plan avec notification, processeur
    /// et Wi-Fi gardés éveillés) : texte de la notification, ou null quand il n'y a plus rien à faire.</summary>
    public static Action<string?>? BackgroundWorkHandler { get; set; }

    public static void SetBackgroundWork(string? text)
    {
        try { BackgroundWorkHandler?.Invoke(text); }
        catch (Exception ex) { Log.Warn("Travail en arrière-plan : " + ex.Message); }
    }

    public static void RaiseAudioInterrupted(bool transient) => AudioInterrupted?.Invoke(transient);
    public static void RaiseAudioRestored() => AudioRestored?.Invoke();
}
