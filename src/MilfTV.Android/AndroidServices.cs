using System.Runtime.InteropServices;
using Android.Content;
using Android.Security.Keystore;
using Java.Security;
using Javax.Crypto;
using Javax.Crypto.Spec;
using MilfTV.Core;
using MilfTV.Localization;

namespace MilfTV.Android;

/// <summary>Services Android branchés sur <see cref="Platform"/> : chiffrement des secrets, liens, relance,
/// mode lecteur, dossiers ; et préparation de libmpv (machine virtuelle Java pour MediaCodec et AudioTrack).</summary>
internal static class AndroidServices
{
    private const string KeyAlias = "milftv-secrets";
    private const byte FormatV1 = 1;
    private static bool _installed;

    public static void Install(MainActivity activity)
    {
        if (_installed) return;
        _installed = true;
        var context = activity.ApplicationContext!;
        Platform.ProtectHandler = Protect;
        Platform.UnprotectHandler = Unprotect;
        Platform.OpenUrlHandler = url => OpenUrl(context, url);
        Platform.CanOpenWebHandler = () => CanOpenWeb(context);
        Platform.DeviceInfoHandler = () =>
        {
            var release = global::Android.OS.Build.VERSION.Release;
            var api = (int)global::Android.OS.Build.VERSION.SdkInt;
            var maker = global::Android.OS.Build.Manufacturer;
            var model = global::Android.OS.Build.Model;
            return $"Android {release} (API {api}), {maker} {model}";
        };
        Platform.RestartHandler = () => Restart(context);
        Platform.PlayerModeHandler = open =>
        {
            MainActivity.Current?.SetPlayerMode(open);
            AudioFocus.Set(context, open);
        };
        Platform.EmojiRenderer = RenderEmoji;
        Platform.BackgroundWorkHandler = text => RecordingKeepAliveService.Update(context, text);
        Platform.MulticastLockHandler = () => AcquireMulticastLock(context);
        // Enregistrements : dossier « Movies/MilfTV » propre à l'application (visible par le gestionnaire de fichiers).
        var movies = context.GetExternalFilesDir(global::Android.OS.Environment.DirectoryMovies)?.AbsolutePath;
        if (movies is not null) Platform.DefaultRecordingsFolder = Path.Combine(movies, "MilfTV");
        PrepareMpv();
    }

    // ───────────── libmpv ─────────────

    [DllImport("libavcodec.so")]
    private static extern int av_jni_set_java_vm(IntPtr vm, IntPtr logContext);

    /// <summary>FFmpeg (décodage MediaCodec) et mpv (sortie audio AudioTrack) appellent Java : ils ont besoin de la
    /// machine virtuelle, transmise avant la création du lecteur.</summary>
    private static void PrepareMpv()
    {
        try
        {
            var vm = Java.Interop.JniEnvironment.Runtime.InvocationPointer;
            var r = av_jni_set_java_vm(vm, IntPtr.Zero);
            Log.Info("libmpv : machine virtuelle Java transmise à FFmpeg (" + r + ")");
        }
        catch (Exception ex) { Log.Error("libmpv : préparation Android", ex); }
    }

    // ───────────── Secrets (magasin de clés Android) ─────────────

    /// <summary>Clé AES-256 non exportable du magasin de clés Android, propre à cette installation.</summary>
    private static IKey SecretKey()
    {
        var store = KeyStore.GetInstance("AndroidKeyStore")!;
        store.Load(null);
        if (store.GetKey(KeyAlias, null) is IKey existing) return existing;
        var generator = KeyGenerator.GetInstance(KeyProperties.KeyAlgorithmAes, "AndroidKeyStore")!;
        generator.Init(new KeyGenParameterSpec.Builder(KeyAlias, KeyStorePurpose.Encrypt | KeyStorePurpose.Decrypt)
            .SetBlockModes(KeyProperties.BlockModeGcm)
            .SetEncryptionPaddings(KeyProperties.EncryptionPaddingNone)
            .SetKeySize(256)
            .Build());
        return generator.GenerateKey()!;
    }

    private static byte[] Protect(byte[] plain)
    {
        var cipher = Cipher.GetInstance("AES/GCM/NoPadding")!;
        cipher.Init(CipherMode.EncryptMode, SecretKey());
        var iv = cipher.GetIV()!;
        var sealedData = cipher.DoFinal(plain)!;
        return [FormatV1, (byte)iv.Length, .. iv, .. sealedData];
    }

    private static byte[] Unprotect(byte[] data)
    {
        if (data.Length < 2 || data[0] != FormatV1) throw new InvalidDataException("secret");
        var ivLength = data[1];
        var iv = data.AsSpan(2, ivLength).ToArray();
        var cipher = Cipher.GetInstance("AES/GCM/NoPadding")!;
        cipher.Init(CipherMode.DecryptMode, SecretKey(), new GCMParameterSpec(128, iv));
        return cipher.DoFinal(data, 2 + ivLength, data.Length - 2 - ivLength)!;
    }

    // ───────────── Émojis ─────────────

    /// <summary>Dessine un émoji avec la police du système (Android 13+ : COLRv1, illisible par Skia 2.88).</summary>
    private static byte[]? RenderEmoji(string emoji, int size)
    {
        using var bitmap = global::Android.Graphics.Bitmap.CreateBitmap(size, size, global::Android.Graphics.Bitmap.Config.Argb8888!)!;
        using var canvas = new global::Android.Graphics.Canvas(bitmap);
        using var paint = new global::Android.Graphics.Paint(global::Android.Graphics.PaintFlags.AntiAlias)
        {
            TextSize = size * 0.82f,
            TextAlign = global::Android.Graphics.Paint.Align.Center,
        };
        var metrics = paint.GetFontMetrics()!;
        canvas.DrawText(emoji, size / 2f, size / 2f - (metrics.Ascent + metrics.Descent) / 2f, paint);
        using var stream = new MemoryStream();
        bitmap.Compress(global::Android.Graphics.Bitmap.CompressFormat.Png!, 100, stream);
        return stream.ToArray();
    }

    // ───────────── Son ─────────────

    /// <summary>Focus audio et casque : sans lui, la vidéo continuait pendant un appel ou par-dessus la musique d'une autre
    /// appli, et sur le haut-parleur quand on débranchait le casque.</summary>
    private static class AudioFocus
    {
        private static global::Android.Media.AudioManager? _audio;
        private static global::Android.Media.AudioFocusRequestClass? _request;
        private static NoisyReceiver? _noisy;

        public static void Set(Context context, bool playing)
        {
            try
            {
                _audio ??= context.GetSystemService(Context.AudioService) as global::Android.Media.AudioManager;
                if (_audio is null) return;
                if (playing)
                {
                    if (_request is null)
                    {
                        var attributes = new global::Android.Media.AudioAttributes.Builder()
                            .SetUsage(global::Android.Media.AudioUsageKind.Media)!
                            .SetContentType(global::Android.Media.AudioContentType.Movie)!
                            .Build()!;
                        _request = new global::Android.Media.AudioFocusRequestClass.Builder(global::Android.Media.AudioFocus.Gain)
                            .SetAudioAttributes(attributes)
                            // Son baissé brièvement (navigation GPS, notification) : le système s'en charge, sans pause.
                            .SetWillPauseWhenDucked(false)
                            .SetOnAudioFocusChangeListener(new FocusListener())
                            .Build();
                    }
                    _audio.RequestAudioFocus(_request!);
                    if (_noisy is null)
                    {
                        _noisy = new NoisyReceiver();
                        var filter = new IntentFilter(global::Android.Media.AudioManager.ActionAudioBecomingNoisy);
                        if (global::Android.OS.Build.VERSION.SdkInt >= global::Android.OS.BuildVersionCodes.Tiramisu)
                            context.RegisterReceiver(_noisy, filter, ReceiverFlags.NotExported);
                        else
                            context.RegisterReceiver(_noisy, filter);
                    }
                }
                else
                {
                    if (_request is not null) _audio.AbandonAudioFocusRequest(_request);
                    if (_noisy is not null)
                    {
                        context.UnregisterReceiver(_noisy);
                        _noisy = null;
                    }
                }
            }
            catch (Exception ex) { Log.Warn("Focus audio : " + ex.Message); }
        }

        private sealed class FocusListener : Java.Lang.Object, global::Android.Media.AudioManager.IOnAudioFocusChangeListener
        {
            public void OnAudioFocusChange(global::Android.Media.AudioFocus focusChange)
            {
                switch (focusChange)
                {
                    case global::Android.Media.AudioFocus.Loss:
                        Platform.RaiseAudioInterrupted(transient: false);
                        break;
                    case global::Android.Media.AudioFocus.LossTransient:
                        Platform.RaiseAudioInterrupted(transient: true);
                        break;
                    case global::Android.Media.AudioFocus.Gain:
                        Platform.RaiseAudioRestored();
                        break;
                }
            }
        }

        /// <summary>Casque ou écouteurs débranchés (ou Bluetooth déconnecté) : pause, sans reprise automatique.</summary>
        private sealed class NoisyReceiver : BroadcastReceiver
        {
            public override void OnReceive(Context? context, Intent? intent)
            {
                if (intent?.Action == global::Android.Media.AudioManager.ActionAudioBecomingNoisy)
                    Platform.RaiseAudioInterrupted(transient: false);
            }
        }
    }

    // ───────────── Diffusion ─────────────

    /// <summary>Verrou de multidiffusion Wi-Fi le temps d'une recherche d'appareils : sans lui, Android filtre les paquets
    /// de multidiffusion (économie d'énergie) et les réponses mDNS et SSDP peuvent ne jamais arriver.</summary>
    private static IDisposable? AcquireMulticastLock(Context context)
    {
        if (context.GetSystemService(Context.WifiService) is not global::Android.Net.Wifi.WifiManager wifi) return null;
        var multicast = wifi.CreateMulticastLock("milftv-cast")!;
        multicast.SetReferenceCounted(false);
        multicast.Acquire();
        return new Releaser(() => { if (multicast.IsHeld) multicast.Release(); });
    }

    private sealed class Releaser(Action release) : IDisposable
    {
        public void Dispose() => release();
    }

    // ───────────── Liens et relance ─────────────

    /// <summary>Un navigateur (ou une autre appli) sait ouvrir une page https : souvent faux sur un téléviseur, dont le
    /// système déclare un faux navigateur (com.android.tv.frameworkpackagestubs) qui affiche seulement « aucune appli ».</summary>
    private static bool CanOpenWeb(Context context)
    {
        var intent = new Intent(Intent.ActionView, global::Android.Net.Uri.Parse("https://github.com/"));
        var handlers = context.PackageManager!.QueryIntentActivities(intent, 0);
        return handlers.Any(h => h.ActivityInfo?.PackageName is { } p && p != "com.android.tv.frameworkpackagestubs");
    }

    private static void OpenUrl(Context context, string url)
    {
        var intent = new Intent(Intent.ActionView, global::Android.Net.Uri.Parse(url));
        intent.AddFlags(ActivityFlags.NewTask);
        context.StartActivity(intent);
    }

    /// <summary>Relance de l'application : nouvelle tâche, puis fin du processus actuel (les données ont été
    /// enregistrées par l'appelant). La restauration préparée s'applique au démarrage suivant.</summary>
    private static void Restart(Context context)
    {
        var intent = context.PackageManager!.GetLaunchIntentForPackage(context.PackageName!)!;
        var restart = Intent.MakeRestartActivityTask(intent.Component)!;
        context.StartActivity(restart);
        Java.Lang.JavaSystem.Exit(0);
    }
}

/// <summary>Service de premier plan pendant les enregistrements (en cours, ou programmés dans les 24 heures) : Android ne
/// gèle ni n'arrête l'appli passée en arrière-plan, et le processeur et le Wi-Fi restent éveillés écran éteint. Une
/// notification indique l'enregistrement ; la toucher ouvre MilfTV.</summary>
[global::Android.App.Service(Exported = false, ForegroundServiceType = global::Android.Content.PM.ForegroundService.TypeDataSync)]
internal sealed class RecordingKeepAliveService : global::Android.App.Service
{
    private const string ExtraText = "text";
    private const int NotificationId = 4201;
    private const string ChannelId = "recordings";
    private static volatile bool _running;
    private static bool _permissionAsked;
    private global::Android.OS.PowerManager.WakeLock? _wake;
    private global::Android.Net.Wifi.WifiManager.WifiLock? _wifi;

    /// <summary>Texte de la notification, ou null pour arrêter le service.</summary>
    public static void Update(Context context, string? text)
    {
        if (text is null)
        {
            if (_running) context.StopService(new Intent(context, typeof(RecordingKeepAliveService)));
            return;
        }
        if (_running)
        {
            // Déjà lancé : seule la notification change (relancer le service depuis l'arrière-plan est interdit).
            (context.GetSystemService(Context.NotificationService) as global::Android.App.NotificationManager)
                ?.Notify(NotificationId, Build(context, text));
            return;
        }
        AskNotificationPermission();
        var intent = new Intent(context, typeof(RecordingKeepAliveService)).PutExtra(ExtraText, text);
        context.StartForegroundService(intent);
    }

    /// <summary>Android 13+ : la notification du service demande une autorisation (sans elle, le service fonctionne,
    /// mais sa notification n'apparaît que dans le gestionnaire des tâches).</summary>
    private static void AskNotificationPermission()
    {
        if (_permissionAsked || global::Android.OS.Build.VERSION.SdkInt < global::Android.OS.BuildVersionCodes.Tiramisu) return;
        _permissionAsked = true;
        if (MainActivity.Current is { } activity
            && activity.CheckSelfPermission(global::Android.Manifest.Permission.PostNotifications) != global::Android.Content.PM.Permission.Granted)
            activity.RequestPermissions(new[] { global::Android.Manifest.Permission.PostNotifications }, 4201);
    }

    public override global::Android.OS.IBinder? OnBind(Intent? intent) => null;

    public override global::Android.App.StartCommandResult OnStartCommand(Intent? intent, global::Android.App.StartCommandFlags flags, int startId)
    {
        var notification = Build(this, intent?.GetStringExtra(ExtraText) ?? "MilfTV");
        if (global::Android.OS.Build.VERSION.SdkInt >= global::Android.OS.BuildVersionCodes.Q)
            StartForeground(NotificationId, notification, global::Android.Content.PM.ForegroundService.TypeDataSync);
        else
            StartForeground(NotificationId, notification);
        _running = true;
        try
        {
            _wake ??= (GetSystemService(PowerService) as global::Android.OS.PowerManager)
                ?.NewWakeLock(global::Android.OS.WakeLockFlags.Partial, "milftv:recording");
            if (_wake is { IsHeld: false }) _wake.Acquire();
#pragma warning disable CA1422 // mode déprécié mais encore utile jusqu'à Android 13 (sans effet ensuite)
            _wifi ??= (ApplicationContext?.GetSystemService(WifiService) as global::Android.Net.Wifi.WifiManager)
                ?.CreateWifiLock(global::Android.Net.WifiMode.FullHighPerf, "milftv:recording");
#pragma warning restore CA1422
            if (_wifi is { IsHeld: false }) _wifi.Acquire();
        }
        catch (Exception ex) { Log.Warn("Enregistrement en arrière-plan : verrous impossibles : " + ex.Message); }
        Log.Info("Enregistrement en arrière-plan : service démarré");
        return global::Android.App.StartCommandResult.NotSticky;
    }

    public override void OnDestroy()
    {
        _running = false;
        try
        {
            if (_wake is { IsHeld: true }) _wake.Release();
            if (_wifi is { IsHeld: true }) _wifi.Release();
        }
        catch { /* déjà libérés */ }
        Log.Info("Enregistrement en arrière-plan : service arrêté");
        base.OnDestroy();
    }

    private static global::Android.App.Notification Build(Context context, string text)
    {
        var manager = context.GetSystemService(Context.NotificationService) as global::Android.App.NotificationManager;
        if (manager?.GetNotificationChannel(ChannelId) is null)
            manager?.CreateNotificationChannel(new global::Android.App.NotificationChannel(ChannelId, Loc.T("Rec.ChannelName"),
                global::Android.App.NotificationImportance.Low));
        var open = context.PackageManager!.GetLaunchIntentForPackage(context.PackageName!);
        var pending = global::Android.App.PendingIntent.GetActivity(context, 0, open,
            global::Android.App.PendingIntentFlags.Immutable | global::Android.App.PendingIntentFlags.UpdateCurrent);
        return new global::Android.App.Notification.Builder(context, ChannelId)
            .SetContentTitle("MilfTV")!
            .SetContentText(text)!
            .SetSmallIcon(context.ApplicationInfo!.Icon)!
            .SetOngoing(true)!
            .SetContentIntent(pending)!
            .Build()!;
    }
}
