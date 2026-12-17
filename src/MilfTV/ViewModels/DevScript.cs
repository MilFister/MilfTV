using Avalonia.Threading;
using MilfTV.Core;
using MilfTV.Theming;

namespace MilfTV.ViewModels;

/// <summary>Scénario de test piloté par la variable d'environnement MILFTV_DEV
/// (ex. "wait=3000;nav=live;play=0;wait=8000;close"). Sans effet en utilisation normale :
/// il ne s'exécute qu'avec un dossier de données isolé (MILFTV_DATA), jamais sur les vraies données.</summary>
public static class DevScript
{
    /// <summary>Script présent ET données isolées : seule configuration où les tests peuvent s'exécuter.</summary>
    /// <summary>Outils de test compilés dans cette version : oui pour le développement, non pour les versions publiées
    /// (build/release.ps1 sans -DevTools) : rien ne peut alors être piloté par des variables d'environnement.</summary>
#if DEVTOOLS
    public static readonly bool ToolsCompiled = true;
#else
    public static readonly bool ToolsCompiled = false;
#endif

    public static bool IsEnabled =>
        ToolsCompiled && AppPaths.DevRoot is not null && !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("MILFTV_DEV"));

    public static void TryRun(MainViewModel main)
    {
        if (!IsEnabled) return;
        var script = Environment.GetEnvironmentVariable("MILFTV_DEV")!;
        var started = false;
        void Start()
        {
            // « now; » en tête : démarrage immédiat, sans attendre le catalogue (écran des profils, premier lancement).
            if (started || (Library.Instance.Catalog is null && !script.StartsWith("now;"))) return;
            started = true;
            Dispatcher.UIThread.Post(async () => await RunAsync(main, script));
        }
        Library.Instance.CatalogChanged += Start;
        Start();
    }

    private static async Task RunAsync(MainViewModel main, string script)
    {
        Log.Info("DevScript : " + script);
        foreach (var raw in script.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            // « t: » devant une commande : durée jusqu'à l'image suivante journalisée (fluidité).
            var timed = raw.TrimStart().StartsWith("t:");
            var timer = System.Diagnostics.Stopwatch.StartNew();
            var parts = (timed ? raw.TrimStart()[2..] : raw).Split('=', 2);
            var cmd = parts[0].Trim();
            var arg = parts.Length > 1 ? parts[1].Trim() : "";
            try
            {
                var c = Library.Instance.Catalog!;
                switch (cmd)
                {
                    case "wait": await Task.Delay(int.Parse(arg)); break;
                    case "nav": main.Navigate(arg); break;
                    case "back": main.GoBack(); break;
                    case "theme":
                        var t = arg.Split(',');
                        ThemeService.Apply(t[0], t.Length > 1 ? t[1] : ThemeService.Current.Id);
                        break;
                    case "play":
                        var ch = int.TryParse(arg, out var i) ? c.Channels[i] : c.Channels.First(x => x.Name.Contains(arg, StringComparison.OrdinalIgnoreCase));
                        await main.PlayChannelAsync(ch, null);
                        break;
                    case "movie": main.OpenDetails(c.Movies[int.Parse(arg)]); break;
                    case "series": main.OpenDetails(c.Series[int.Parse(arg)]); break;
                    case "playmovie": await main.PlayMovieAsync(c.Movies[int.Parse(arg)]); break;
                    case "search": main.SearchText = arg; break;
                    case "fullscreen": main.IsFullscreen = !main.IsFullscreen; break;
                    case "pause": main.Player.TogglePauseCommand.Execute(null); break;
                    case "seek": main.Player.SeekByCommand.Execute(arg); break;
                    case "live": main.Player.GoLiveCommand.Execute(null); break;
                    case "panel": main.Player.ToggleSidePanelCommand.Execute(null); break;
                    case "tracks": main.Player.ToggleTracksPanelCommand.Execute(null); break;
                    case "lang": LanguageChoice.Apply(LanguageChoice.Options.First(o => o.Code == arg)); break;
                    case "hittest":
                        var xy = arg.Split(',');
                        var win = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        if (win is null) break;
                        var hit = Avalonia.Input.InputExtensions.InputHitTest(win, new Avalonia.Point(double.Parse(xy[0], System.Globalization.CultureInfo.InvariantCulture), double.Parse(xy[1], System.Globalization.CultureInfo.InvariantCulture))) as Avalonia.Visual;
                        var chain = new List<string>();
                        for (var v = hit; v is not null && chain.Count < 12; v = Avalonia.VisualTree.VisualExtensions.GetVisualParent(v))
                            chain.Add(v.GetType().Name + (v is Avalonia.Controls.Control { Name: { Length: > 0 } n } ? "#" + n : "") + (v is Avalonia.StyledElement { DataContext: Core.LiveChannel lc } ? "[" + lc.Name + "]" : ""));
                        Log.Info("DevScript hittest " + arg + " : " + string.Join(" < ", chain));
                        break;
                    case "hover":
                        // Survol simulé dans l'appli (le vrai curseur ne bouge pas) : mouvement de pointeur brut à x,y.
                        var hxy = arg.Split(',');
                        var hwin = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        if (hwin?.PlatformImpl is { } himpl)
                        {
                            // API internes d'Avalonia, atteintes par réflexion (test uniquement).
                            const System.Reflection.BindingFlags HF = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
                            var ht = himpl.GetType();
                            var hinputProp = ht.GetProperty("Input", HF) ?? ht.GetInterfaces().Select(i => i.GetProperty("Input", HF)).FirstOrDefault(p => p is not null);
                            var hinput = hinputProp?.GetValue(himpl) as Action<Avalonia.Input.Raw.RawInputEventArgs>;
                            object? hdev = null;
                            for (var tt = ht; tt is not null && hdev is null; tt = tt.BaseType)
                                hdev = tt.GetFields(HF).Where(f => typeof(Avalonia.Input.IPointerDevice).IsAssignableFrom(f.FieldType)).Select(f => f.GetValue(himpl)).FirstOrDefault(v => v is Avalonia.Input.MouseDevice);
                            var hctor = typeof(Avalonia.Input.Raw.RawPointerEventArgs).GetConstructors(HF)
                                .First(c => c.GetParameters().Length == 6 && c.GetParameters()[4].ParameterType == typeof(Avalonia.Point));
                            var hpt = new Avalonia.Point(double.Parse(hxy[0], System.Globalization.CultureInfo.InvariantCulture), double.Parse(hxy[1], System.Globalization.CultureInfo.InvariantCulture));
                            Log.Info($"DevScript survol : entrée={(hinput is not null)} périphérique={hdev?.GetType().Name}");
                            if (hinput is null || hdev is null) break;
                            hinput((Avalonia.Input.Raw.RawInputEventArgs)hctor.Invoke(new object[] { hdev, (ulong)Environment.TickCount64, hwin,
                                Avalonia.Input.Raw.RawPointerEventType.Move, hpt, Avalonia.Input.RawInputModifiers.None }));
                            // Glisser : hover=x,y,down puis hover=x,y,drag (bouton tenu) puis hover=x,y,up.
                            var hkind = hxy.Length > 2 ? hxy[2] : "";
                            if (hkind is "down" or "drag" or "up")
                            {
                                var (htype, hmods) = hkind switch
                                {
                                    "down" => (Avalonia.Input.Raw.RawPointerEventType.LeftButtonDown, Avalonia.Input.RawInputModifiers.LeftMouseButton),
                                    "drag" => (Avalonia.Input.Raw.RawPointerEventType.Move, Avalonia.Input.RawInputModifiers.LeftMouseButton),
                                    _ => (Avalonia.Input.Raw.RawPointerEventType.LeftButtonUp, Avalonia.Input.RawInputModifiers.None),
                                };
                                hinput((Avalonia.Input.Raw.RawInputEventArgs)hctor.Invoke(new object[] { hdev, (ulong)Environment.TickCount64, hwin, htype, hpt, hmods }));
                                await Task.Delay(60);
                                break;
                            }
                            if (hxy.Length > 2 && hxy[2] == "click")
                                foreach (var (btn, mods) in new[] { (Avalonia.Input.Raw.RawPointerEventType.LeftButtonDown, Avalonia.Input.RawInputModifiers.LeftMouseButton),
                                                                   (Avalonia.Input.Raw.RawPointerEventType.LeftButtonUp, Avalonia.Input.RawInputModifiers.None) })
                                    hinput((Avalonia.Input.Raw.RawInputEventArgs)hctor.Invoke(new object[] { hdev, (ulong)Environment.TickCount64, hwin, btn, hpt, mods }));
                            await Task.Delay(400);
                            var hov = Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(hwin).OfType<Avalonia.Controls.Panel>().FirstOrDefault(p => p.Name == "Hud");
                            var ov = Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(hwin).OfType<Avalonia.Controls.Control>().FirstOrDefault(p => p.Name == "MiniOverlay");
                            Log.Info($"DevScript survol {arg} : mini survolé={ov?.IsPointerOver} commandes opacité={hov?.Opacity}");
                        }
                        break;
                    case "listbounds":
                        var w2 = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        if (w2 is null) break;
                        foreach (var lbi in Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(w2).OfType<Avalonia.Controls.ListBoxItem>()
                                     .Where(x => x.DataContext is Core.LiveChannel && Avalonia.VisualTree.VisualExtensions.GetVisualAncestors(x).OfType<Avalonia.Controls.Control>().Any(a => a.Name == arg)).Take(3))
                        {
                            var p0 = Avalonia.VisualExtensions.TranslatePoint(lbi, new Avalonia.Point(0, 0), w2);
                            var hitc = p0 is { } pp ? Avalonia.Input.InputExtensions.InputHitTest(w2, new Avalonia.Point(pp.X + 60, pp.Y + lbi.Bounds.Height / 2)) : null;
                            Log.Info($"DevScript listbounds {((Core.LiveChannel)lbi.DataContext!).Name} : {p0} {lbi.Bounds.Size} visible={lbi.IsEffectivelyVisible} enabled={lbi.IsEffectivelyEnabled} hit={hitc?.GetType().Name}");
                        }
                        break;
                    case "profile": _ = main.SelectProfileAsync(Data.SettingsStore.Current.Profiles[int.Parse(arg)]); break;
                    case "addprofile": main.SaveProfile(null, arg, Data.SettingsStore.ProfileColors[Data.SettingsStore.Current.Profiles.Count % 10], false, null, false); break;
                    case "picker": main.ShowProfilePicker(arg.Length > 0 ? arg : null); break;
                    case "pickerclose": main.CloseProfilePicker(); break;
                    case "tab": if (main.CurrentPage is FavoritesViewModel fv) fv.Tab = int.Parse(arg); break;
                    case "section": if (main.CurrentPage is SettingsViewModel ssv) ssv.SelectSectionCommand.Execute(arg); break;
                    case "settingsfilter": if (main.CurrentPage is SettingsViewModel sf) sf.NavFilter = arg; break;
                    case "scroll":
                        var mw2 = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        var sv = mw2 is null ? null : Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(mw2).OfType<Avalonia.Controls.ScrollViewer>().FirstOrDefault(s => (s.Name == "MainScroll" || s.Name == "ContentScroll") && s.IsEffectivelyVisible);
                        if (sv is not null) sv.Offset = new Avalonia.Vector(0, double.Parse(arg, System.Globalization.CultureInfo.InvariantCulture));
                        break;
                    case "addlist": main.Lib.ToggleFavorite(c.Movies[int.Parse(arg)]); break;
                    case "record": main.Player.ToggleRecordCommand.Execute(null); break;
#if DEVTOOLS
                    case "hlsrecord":
                        // hlsrecord=adresse|fichier.ts|qualité|secondes : enregistreur HLS d'Android (attendu jusqu'à la fin).
                        var hlsArgs = arg.Split('|');
                        await Recording.RecordingService.DevRecordHlsAsync(hlsArgs[0], hlsArgs[1], hlsArgs.Length > 2 ? hlsArgs[2] : null, hlsArgs.Length > 3 ? int.Parse(hlsArgs[3]) : 20);
                        break;
#endif
                    case "schedrec":
                        var rc = c.Channels[int.Parse(arg)];
                        main.Recorder.Schedule(rc, "Test programmé", DateTimeOffset.Now.AddMinutes(Data.SettingsStore.Current.RecordingMarginBeforeMin), DateTimeOffset.Now.AddSeconds(25).AddMinutes(-Data.SettingsStore.Current.RecordingMarginAfterMin));
                        break;
                    case "pin": _ = main.RequestPinAsync(); break;
                    case "digit": (main.Dialog as PinDialogViewModel)?.Digit(arg); break;
                    case "activity": main.Player.NotifyActivity(); break;
                    case "hidedelay": Data.SettingsStore.Current.PlayerControlsHideDelay = double.Parse(arg, System.Globalization.CultureInfo.InvariantCulture); break;
                    case "logcontrols":
                        Log.Info($"DevScript commandes visibles={main.Player.ControlsVisible} survol={main.Player.PointerOverControls} pause={main.Player.IsPaused} chargement={main.Player.IsLoading} plein écran={main.IsFullscreen}");
                        break;
                    case "close": main.Player.Close(); break;
                    case "report": main.ShowReport(arg == "idea" ? ReportKind.Idea : ReportKind.Problem); break;
                    case "reporttitle": if (main.Dialog is ReportProblemViewModel repTitle) repTitle.ReportTitle = arg; break;
                    case "reportdesc": if (main.Dialog is ReportProblemViewModel repDesc) repDesc.Description = arg.Replace("\\n", "\n"); break;
                    case "reportqr": if (main.Dialog is ReportProblemViewModel repQr) repQr.ShowQrCommand.Execute(null); break;
                    case "reportplayback": main.Player.ReportPlaybackProblemCommand.Execute(null); break;
                    case "logreport":
                        Log.Info("DevScript signalement plateforme : " + ProblemReport.PlatformSummary());
                        Log.Info("DevScript signalement infos :\n" + ProblemReport.Diagnostics());
                        if (main.Dialog is ReportProblemViewModel repLog)
                        {
                            var repKind = repLog.IsIdea ? ReportKind.Idea : ReportKind.Problem;
                            var repDiag = repLog.IncludeDiagnostics ? repLog.DiagnosticsText : null;
                            var repFull = ProblemReport.BuildUrl(repKind, repLog.ReportTitle, repLog.Description, repDiag, ProblemReport.MaxUrlLength);
                            Log.Info($"DevScript signalement adresse ({repFull.Url.Length} car., raccourcie={repFull.Truncated}) : {repFull.Url}");
                            Log.Info($"DevScript signalement QR ({repLog.QrUrl?.Length ?? 0} car.) : {repLog.QrUrl}");
                            if (repLog.QrUrl is { } repQrUrl)
                            {
                                var repQrCode = Net.Codecrete.QrCodeGenerator.QrCode.EncodeText(repQrUrl, Net.Codecrete.QrCodeGenerator.QrCode.Ecc.Medium);
                                Log.Info($"DevScript signalement QR : version {repQrCode.Version} ({repQrCode.Size} modules), raccourcie={repLog.QrTruncated} | aide : {repLog.QrHint}");
                            }
                            Log.Info($"DevScript signalement état : {repLog.Status} | navigateur={repLog.CanOpenBrowser}");
                        }
                        break;
                    case "reportlog": System.IO.File.WriteAllText(arg, ReportLog.Create()); break;
                    case "sanitize": Log.Info("DevScript masqué : " + ReportLog.Sanitize(arg)); break;
                    case "logcrash": Log.Info("DevScript plantage précédent : " + (ReportLog.PreviousSessionCrash() ?? "aucun")); break;
                    case "crash":
                        // Exception non gérée sur un fil à part : arrêt du processus, comme un vrai plantage.
                        new Thread(() => throw new InvalidOperationException("Plantage de test " + arg)).Start();
                        break;
                    case "zapprev": main.Player.ZapPreviousCommand.Execute(null); break;
                    case "chdigit": main.Player.EnterChannelDigit(int.Parse(arg)); break;
                    case "logzap":
                        Log.Info($"DevScript zap : chaîne={main.Player.CurrentChannel?.Number} {main.Player.CurrentChannel?.Name} précédente={main.Player.PreviousChannel?.Name} bouton={main.Player.HasPreviousChannel} osd={main.Player.OsdMessage}");
                        break;
                    case "addsource": main.AddSource(arg); break;
                    case "advanced": if (main.Dialog is SourceEditorViewModel sev) sev.ShowAdvanced = true; break;
                    case "dialogclose": main.CloseDialog(); break;
                    case "log":
                        var p = main.Player;
                        Log.Info($"DevScript état : open={p.IsOpen} live={p.IsLive} paused={p.IsPaused} pos={p.Position:0.0} range={p.RangeStart:0.0}-{p.RangeEnd:0.0} edge={p.IsAtLiveEdge} behind={p.BehindLiveText} err={p.ErrorMessage} info={p.VideoInfo} hw={p.Engine.HwDecodeCurrent} buffering={p.IsBuffering} engPause={p.Engine.Paused} mpvPause={p.Engine.GetString("pause")} idle={p.Engine.CoreIdle} pfc={p.Engine.PausedForCache}");
                        break;
                    case "shot":
                        // Capture de la fenêtre (rendu Avalonia, sans la vidéo) dans le dossier de données de test.
                        var ws = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        if (ws is null || AppPaths.DevRoot is not { } devRoot) break;
                        var scale = ws.RenderScaling;
                        var size = new Avalonia.PixelSize((int)(ws.Bounds.Width * scale), (int)(ws.Bounds.Height * scale));
                        using (var rtb = new Avalonia.Media.Imaging.RenderTargetBitmap(size, new Avalonia.Vector(96 * scale, 96 * scale)))
                        {
                            rtb.Render(ws);
                            rtb.Save(Path.Combine(devRoot, arg + ".png"));
                        }
                        break;
                    case "size":
                        var wz = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        if (wz is null) break;
                        var wh = arg.Split(',');
                        wz.WindowState = Avalonia.Controls.WindowState.Normal;
                        wz.Width = double.Parse(wh[0], System.Globalization.CultureInfo.InvariantCulture);
                        wz.Height = double.Parse(wh[1], System.Globalization.CultureInfo.InvariantCulture);
                        break;
                    case "dashhide": if (main.CurrentPage is SettingsViewModel d1) d1.DashRows[int.Parse(arg)].IsVisible = false; break;
                    case "dashdown": if (main.CurrentPage is SettingsViewModel d2) d2.MoveRowDownCommand.Execute(d2.DashRows[int.Parse(arg)]); break;
                    case "dashreset": if (main.CurrentPage is SettingsViewModel d3) d3.ResetDashboardCommand.Execute(null); break;
                    case "setpwd":
                        var pw = arg.Split(',', 2);
                        Data.SettingsStore.Current.Profiles[int.Parse(pw[0])].PasswordHash = pw[1].Length > 0 ? Secret.HashPassword(pw[1]) : null;
                        Data.SettingsStore.Save();
                        break;
                    case "pwd":
                        if (main.Dialog is PasswordDialogViewModel pd) { pd.Password = arg; pd.ConfirmCommand.Execute(null); }
                        break;
                    case "logstate":
                        Log.Info($"DevScript profil={main.Lib.Profile?.Name} source={main.Lib.Source?.Name} page={main.CurrentPage?.GetType().Name} dialog={main.Dialog?.GetType().Name} overlay={main.ProfileOverlay?.GetType().Name} sources=[{string.Join(", ", main.Sources.Select(s => s.Name))}] theme={ThemeService.Current.Id}/{Data.SettingsStore.Current.ThemeMode}");
                        break;
                    case "playep":
                        // Ouvre la fiche de la série, attend ses saisons puis lance le premier épisode.
                        main.OpenDetails(c.Series[int.Parse(arg)]);
                        for (var k = 0; k < 80 && (main.CurrentPage as SeriesDetailViewModel)?.HasSeasons != true; k++) await Task.Delay(100);
                        if (main.CurrentPage is SeriesDetailViewModel sdv && sdv.Seasons.FirstOrDefault(s => s.Episodes.Count > 0) is { } sea)
                            await main.PlayEpisodeAsync(sdv.Series, sea.Episodes[0], sea.Episodes);
                        break;
                    case "mini": main.Player.EnterMini(); break;
                    case "leave": main.Player.Leave(); break;
                    case "expand": main.Player.ExpandMini(); break;
                    case "closetrailer": main.CloseTrailer(); break;
                    // ── Profils enfants et code parental ──
                    case "pinset":
                        Data.SettingsStore.Current.ParentalPinHash = arg.Length > 0 ? Secret.HashPin(arg) : null;
                        Library.Instance.RefreshParental();
                        break;
                    case "pincode":
                        foreach (var dg in arg) (main.Dialog as PinDialogViewModel)?.Digit(dg.ToString());
                        break;
                    case "editprofile": main.ShowDialog(new ProfileEditorViewModel(main, Data.SettingsStore.Current.Profiles[int.Parse(arg)])); break;
                    case "editkid":
                        if (main.Dialog is ProfileEditorViewModel ped) { ped.IsKid = arg == "1"; _ = ped.SaveCommand.ExecuteAsync(null); }
                        break;
                    // ── Menu du profil ──
                    case "profilemenu":
                        ((Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow as Views.MainWindow)?.OpenProfileMenu();
                        break;
                    case "menuitem":
                        // edit, avatar, settings, add, manage, logout, switch:i — comme un clic dans le menu du profil.
                        var pm = new ProfileMenuViewModel(main);
                        switch (arg.Split(':')[0])
                        {
                            case "edit": pm.EditCommand.Execute(null); break;
                            case "avatar": pm.EditAvatarCommand.Execute(null); break;
                            case "settings": pm.SettingsCommand.Execute(null); break;
                            case "add": pm.AddCommand.Execute(null); break;
                            case "manage": pm.ManageCommand.Execute(null); break;
                            case "logout": pm.LogOutCommand.Execute(null); break;
                            case "switch": pm.SwitchCommand.Execute(pm.Others[int.Parse(arg.Split(':')[1])]); break;
                        }
                        break;
                    case "logprofile":
                        Log.Info($"DevScript profil : actif={Library.Instance.Profile?.Name} écran={main.ProfileOverlay?.GetType().Name} fermable={main.ProfileOverlay?.CanClose} déconnecté={main.ProfileOverlay?.LoggedOut} "
                            + $"dialogue={main.Dialog?.GetType().Name} page={main.CurrentPage?.GetType().Name} section={(main.CurrentPage as SettingsViewModel)?.Section} lecteur={main.Player.IsOpen}");
                        break;
                    // ── Avatars ──
                    case "avatar":
                        // « #n » : n-ième choix de la galerie (0 = initiale), sinon valeur exacte.
                        if (main.Dialog is ProfileEditorViewModel pav && (arg.StartsWith('#') ? pav.AvatarChoices.ElementAtOrDefault(int.Parse(arg[1..])) : pav.AvatarChoices.FirstOrDefault(a => a.Value == (arg.Length == 0 ? null : arg))) is { } choice)
                            pav.PickAvatarCommand.Execute(choice);
                        break;
                    case "avatarimg":
                        if (main.Dialog is ProfileEditorViewModel pai)
                        {
                            using var fsimg = System.IO.File.OpenRead(arg);
                            if (Controls.ProfileAvatars.Import(fsimg) is { } imported) pai.SetImageAvatar(imported);
                        }
                        break;
                    case "avatarflyout":
                        var wav = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        var pev = wav is null ? null : Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(wav).OfType<Views.ProfileEditorView>().FirstOrDefault();
                        pev?.DevOpenAvatarFlyout();
                        break;
                    case "editsave":
                        if (main.Dialog is ProfileEditorViewModel psv) _ = psv.SaveCommand.ExecuteAsync(null);
                        break;
                    case "editname":
                        if (main.Dialog is ProfileEditorViewModel pnm) pnm.Name = arg;
                        break;
                    case "logavatars":
                        Log.Info($"DevScript avatars : {string.Join(", ", Data.SettingsStore.Current.Profiles.Select(x => x.Name + "=" + (x.Avatar ?? "initiale")))} | fichiers=[{string.Join(", ", System.IO.Directory.GetFiles(AppPaths.Avatars).Select(System.IO.Path.GetFileName))}] | éditeur={(main.Dialog as ProfileEditorViewModel)?.Avatar}");
                        break;
                    case "confirm": (main.Dialog as ConfirmDialogViewModel)?.ConfirmCommand.Execute(null); break;
                    case "editdelete":
                        if (main.Dialog is ProfileEditorViewModel pdel) _ = pdel.DeleteCommand.ExecuteAsync(null);
                        break;
                    case "pickerselect":
                        if (main.ProfileOverlay is { } psel) _ = psel.SelectCommand.ExecuteAsync(Data.SettingsStore.Current.Profiles[int.Parse(arg)]);
                        break;
                    case "logpicker":
                        Log.Info($"DevScript écran profils : affiché={main.ProfileOverlay is not null} commande occupée={main.ProfileOverlay?.SelectCommand.IsRunning} dialogue={main.Dialog?.GetType().Name} actif={Library.Instance.Profile?.Name}");
                        break;
                    case "unlockcat":
                        if (main.CurrentPage is SettingsViewModel sun && sun.LockedCategories.FirstOrDefault() is { } lockedCat)
                            _ = sun.UnlockCommand.ExecuteAsync(lockedCat);
                        Log.Info($"DevScript déverrouillage demandé : dialogue={main.Dialog?.GetType().Name}");
                        break;
                    case "closewin":
                        (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow?.Close();
                        await Task.Delay(300);
                        Log.Info($"DevScript fermeture demandée : dialogue={main.Dialog?.GetType().Name}");
                        break;
                    case "pickeradd": if (main.ProfileOverlay is { } po) _ = po.AddCommand.ExecuteAsync(null); break;
                    case "pickeredit": if (main.ProfileOverlay is { } pe) _ = pe.SelectCommand.ExecuteAsync(Data.SettingsStore.Current.Profiles[int.Parse(arg)]); break;
                    case "removepin": if (main.CurrentPage is SettingsViewModel srp) _ = srp.RemovePinCommand.ExecuteAsync(null); break;
                    case "autolock": if (main.CurrentPage is SettingsViewModel sal) sal.AutoLockAdult = arg == "1"; break;
                    case "logkid":
                        Log.Info($"DevScript enfant : actif={Library.Instance.Profile?.Name} kid={Library.Instance.IsKidProfile} déverrouillé={Library.Instance.ParentalUnlocked} code={Data.SettingsStore.Current.HasPin} "
                            + $"autolock={Data.SettingsStore.Current.AutoLockAdult} dialogue={main.Dialog?.GetType().Name} erreur={(main.Dialog as ProfileEditorViewModel)?.Error} "
                            + $"profils=[{string.Join(", ", Data.SettingsStore.Current.Profiles.Select(x => x.Name + (x.IsKid ? "(enfant)" : "")))}]");
                        break;
                    // ── Menu du clic droit et informations sur la lecture ──
                    case "ctxmenu":
                        var wc = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        main.Player.RefreshAudioDevices();
                        var menu = Views.PlayerContextMenu.Build(main.Player);
                        void Dump(System.Collections.IEnumerable items, string indent)
                        {
                            foreach (var it in items)
                            {
                                if (it is Avalonia.Controls.MenuItem mi)
                                {
                                    var head = mi.Header as string ?? string.Join(" | ", (mi.Header as Avalonia.Controls.Panel)?.Children.OfType<Avalonia.Controls.TextBlock>().Select(t => t.Text) ?? Array.Empty<string?>());
                                    Log.Info($"DevScript menu {indent}{(mi.IsChecked ? "● " : "")}{head}{(mi.InputGesture is { } g ? "  [" + g + "]" : "")}{(mi.IsEnabled ? "" : " (inactif)")}");
                                    Dump(mi.Items, indent + "    ");
                                }
                                else if (it is Avalonia.Controls.Separator) Log.Info($"DevScript menu {indent}────");
                            }
                        }
                        Dump(menu.Items, "");
                        if (arg == "show" && wc is not null)
                        {
                            if (main.Player.IsMini)
                            {
                                var mo = Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(wc).OfType<Views.MiniPlayerOverlay>().FirstOrDefault();
                                if (mo is not null) Views.PlayerContextMenu.Show(main.Player, mo, atPointer: false);
                            }
                            else Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(wc).OfType<Views.PlayerView>().FirstOrDefault()?.DevOpenContextMenu();
                        }
                        break;
                    case "ctxsub":
                        // Ouvre le sous-menu dont le titre commence par arg (capture d'écran).
                        var sub = Views.PlayerContextMenu.Last?.Items.OfType<Avalonia.Controls.MenuItem>().FirstOrDefault(m => (m.Header as string)?.StartsWith(arg, StringComparison.OrdinalIgnoreCase) == true);
                        if (sub is not null) sub.IsSubMenuOpen = true;
                        break;
                    case "topmost":
                    case "pos":
                        // Fenêtre de test visible (au premier plan, sans prendre le focus) / position à l'écran.
                        var wt = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        if (wt is null) break;
                        if (cmd == "topmost") wt.Topmost = arg == "1";
                        else
                        {
                            var pxy = arg.Split(",").Select(int.Parse).ToArray();
                            wt.Position = new Avalonia.PixelPoint(pxy[0], pxy[1]);
                        }
                        break;
                    case "playfile": main.Player.PlayFile(arg, "Test"); break;
                    case "mpvset":
                        var kv = arg.Split(',', 2);
                        main.Player.Engine.SetString(kv[0], kv[1]);
                        break;
                    // ── Déjà vu / filtre des listes ──
                    case "watchfilter":
                        if (main.CurrentPage is VodBrowserViewModel vbw) vbw.SelectedWatchFilter = vbw.WatchFilterOptions.First(o => o.Key == arg);
                        break;
                    case "markwatched":
                    case "markunwatched":
                        if (main.CurrentPage is VodBrowserViewModel vbm && vbm.Items.Count > int.Parse(arg))
                        {
                            var target = vbm.Items[int.Parse(arg)];
                            if (cmd == "markwatched") vbm.MarkWatchedCommand.Execute(target); else vbm.MarkUnwatchedCommand.Execute(target);
                        }
                        break;
                    case "autoplaystart": Library.Instance.Prefs.AutoPlayCountdownStart = arg; Library.Instance.Prefs.AutoPlayCountdown = 8; break;
                    case "cancelnext": main.Player.CancelNextEpisodeCommand.Execute(null); break;
                    case "lognext":
                        Log.Info($"DevScript suivant : épisode={main.Player.CurrentEpisode?.Code} suivant={main.Player.NextEpisode?.Code} décompte={main.Player.NextEpisodeCountdown} texte={main.Player.NextEpisodeText} position={main.Player.Engine.TimePos:0}/{main.Player.Engine.Duration:0} ouvert={main.Player.IsOpen}");
                        break;
                    case "playepat":
                        // playepat=série,saison,épisode (index) : comme « playep », pour un épisode donné ; journalise les saisons.
                        var pa = arg.Split(',').Select(int.Parse).ToArray();
                        main.OpenDetails(c.Series[pa[0]]);
                        for (var k = 0; k < 80 && (main.CurrentPage as SeriesDetailViewModel)?.HasSeasons != true; k++) await Task.Delay(100);
                        if (main.CurrentPage is SeriesDetailViewModel sda)
                        {
                            Log.Info($"DevScript saisons : {sda.Series.Name} → [{string.Join(", ", sda.Seasons.Select(s => s.Number + ":" + s.Episodes.Count))}]");
                            if (pa[1] < sda.Seasons.Count && pa[2] < sda.Seasons[pa[1]].Episodes.Count)
                                await main.PlayEpisodeAsync(sda.Series, sda.Seasons[pa[1]].Episodes[pa[2]], sda.Seasons[pa[1]].Episodes);
                        }
                        break;
                    case "stepbtn":
                        // Bouton Précédent (-1) ou Suivant (1), seulement s'il est actif, comme un clic.
                        var stepCmd = arg == "-1" ? main.Player.GoPreviousCommand : main.Player.GoNextCommand;
                        if (stepCmd.CanExecute(null)) stepCmd.Execute(null); else Log.Info("DevScript précédent/suivant : bouton inactif");
                        break;
                    case "logsteps":
                        var ps = main.Player;
                        Log.Info($"DevScript précédent/suivant : chaîne={ps.CurrentChannel?.Number} épisode={ps.CurrentEpisode?.Code} vu={ps.CurrentEpisode?.IsWatched} boutonsChaîne={ps.ShowChannelSteps} boutonsÉpisode={ps.ShowEpisodeSteps} précédent={ps.GoPreviousCommand.CanExecute(null)} suivant={ps.GoNextCommand.CanExecute(null)} liste=[{string.Join(" ", ps.ZapEpisodes.Select(e => e.Code + (e.IsWatched ? "✓" : "")))}] chaînes={ps.ZapChannels.Count} suivantAnnoncé={ps.NextEpisode?.Code} ouvert={ps.IsOpen}");
                        break;
                    case "themefade": Views.MainWindow.ThemeFadeMs = int.Parse(arg); break;
                    case "markseason": if (main.CurrentPage is SeriesDetailViewModel msd) msd.ToggleSeasonWatchedCommand.Execute(null); break;
                    case "markseries": if (main.CurrentPage is SeriesDetailViewModel msr) msr.ToggleSeriesWatchedCommand.Execute(null); break;
                    case "season": if (main.CurrentPage is SeriesDetailViewModel sse) sse.SelectedSeason = sse.Seasons[int.Parse(arg)]; break;
                    case "logseries":
                        if (main.CurrentPage is SeriesDetailViewModel lsd)
                            Log.Info($"DevScript série : {lsd.Series.Name} saisonVue={lsd.SeasonWatched} sérieVue={lsd.SeriesWatched} bouton={lsd.PlayLabel} " +
                                     string.Join(" ", lsd.Seasons.Select(x => $"S{x.Number}:{x.Episodes.Count(e => e.IsWatched)}/{x.Episodes.Count}")));
                        break;
                    case "logshortcut":
                        Log.Info($"DevScript raccourci : base={AppContext.BaseDirectory} exe={Environment.ProcessPath} installée={Core.DesktopShortcut.IsAvailable} nôtre={Core.DesktopShortcut.Exists} présent={Core.DesktopShortcut.AnyExists} proposé={Data.SettingsStore.Current.DesktopShortcutAsked} premier={Core.DesktopShortcut.FirstRunAfterInstall} dialogue={main.Dialog?.GetType().Name}");
                        break;
                    case "shortcutset": if (main.CurrentPage is SettingsViewModel ssc) ssc.DesktopShortcutOn = arg == "1"; break;
                    case "logvod":
                        if (main.CurrentPage is VodBrowserViewModel vbl)
                            Log.Info($"DevScript liste : {vbl.Title} filtre={vbl.SelectedWatchFilter.Key} éléments={vbl.Items.Count} vus={vbl.Items.Count(x => x is Movie mv ? mv.IsWatched : x.IsInProgress)} premiers=[{string.Join(", ", vbl.Items.Take(4).Select(x => x.Name + (x.IsWatched ? " ✓" : x.IsInProgress ? " …" : "")))}]");
                        break;
                    case "logfps":
                        // Cadence réelle des images de l'interface (rappels d'animation pendant 2 s).
                        var wf = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        if (wf is not null)
                        {
                            var ticks = new List<TimeSpan>();
                            var swf = System.Diagnostics.Stopwatch.StartNew();
                            void OnFrame(TimeSpan ts) { ticks.Add(ts); if (swf.ElapsedMilliseconds < 2000) wf.RequestAnimationFrame(OnFrame); }
                            wf.RequestAnimationFrame(OnFrame);
                            await Task.Delay(2300);
                            var gaps = ticks.Zip(ticks.Skip(1), (a, b) => (b - a).TotalMilliseconds).ToList();
                            Log.Info($"DevScript images interface : {ticks.Count} en 2 s, écart moyen={(gaps.Count > 0 ? gaps.Average() : 0):0.0} ms, max={(gaps.Count > 0 ? gaps.Max() : 0):0.0} ms");
                        }
                        break;
                    case "mpvlog": Player.MpvApi.mpv_request_log_messages(main.Player.Engine.Handle, Player.MpvApi.Utf8(arg)); break;
                    case "logsync":
                        // Fluidité : cadence de l'écran, images perdues / en retard (mesures de mpv).
                        var eng = main.Player.Engine;
                        Log.Info($"DevScript synchro : pos={eng.GetDouble("time-pos"):0.0} écran={eng.GetString("display-fps")} vidéo={eng.GetString("estimated-vf-fps")} "
                            + $"perdues(vo)={eng.GetString("frame-drop-count")} perdues(décodeur)={eng.GetString("decoder-frame-drop-count")} "
                            + $"en retard={eng.GetString("vo-delayed-frame-count")} mal calées={eng.GetString("mistimed-frame-count")} "
                            + $"sync={eng.GetString("video-sync")} hw={eng.GetString("hwdec-current")} gpu-api={eng.GetString("gpu-api")}");
                        Log.Info("DevScript cadence : " + Player.MpvVideoView.Timing.Report());
                        if (arg == "reset") Player.MpvVideoView.Timing.Reset();
                        break;
                    case "stats": main.Player.ToggleStatsCommand.Execute(null); break;
                    case "updatecheck": await Core.Updates.CheckAsync(); break;
                    case "updatechannel": Core.Updates.SetChannel(arg == "beta"); break;
                    case "changelog": main.ShowChangelog(); break;
                    case "logtest": Log.Info("DevScript message : " + arg); break;
                    case "httptest":
                        // Requête avec le client choisi pour cette adresse (strict, sauf source qui accepte un certificat non valide).
                        try
                        {
                            using var hreq = Http.Request(arg);
                            using var hresp = await Http.ForUrl(arg).SendAsync(hreq, System.Net.Http.HttpCompletionOption.ResponseHeadersRead);
                            Log.Info($"DevScript réseau {arg} : HTTP {(int)hresp.StatusCode}");
                        }
                        catch (Exception hex) { Log.Info($"DevScript réseau {arg} : échec, certificat={Http.IsCertificateError(hex)}"); }
                        break;
                    case "allowcert":
                        // allowcert=hôte : marque la source de ce serveur (ou en crée une factice) comme acceptant un certificat non valide.
                        Data.SettingsStore.Current.Sources.Add(new SourceConfig { Name = "Test certificat", Kind = SourceKind.M3u, Url = "https://" + arg + "/x.m3u", AllowInvalidCertificate = true });
                        break;
                    case "logpin": Log.Info($"DevScript code : dialogue={main.Dialog?.GetType().Name} erreur={(main.Dialog as PinDialogViewModel)?.Error ?? (main.Dialog as PasswordDialogViewModel)?.Error} empreinte={Data.SettingsStore.Current.ParentalPinHash?.Split('$')[0]}"); break;
                    case "logbackup":
                        var bsum = (main.Dialog as BackupDialogViewModel)?.Summary ?? "";
                        Log.Info("DevScript sauvegarde : " + bsum.Replace("\n", " | "));
                        break;
                    case "hoverpref": Library.Instance.Prefs.HoverPreview = arg == "1"; break;
                    case "logtip":
                    case "opentip":
                        // État de l'infobulle (fiche de chaîne) des éléments de la liste du lecteur ; opentip=n l'ouvre de force.
                        var tw = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        if (tw is null) break;
                        var tipItems = Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(tw).OfType<Avalonia.Controls.ListBoxItem>()
                            .Where(x => x.DataContext is Core.LiveChannel && Avalonia.VisualTree.VisualExtensions.GetVisualAncestors(x).OfType<Avalonia.Controls.Control>().Any(a => a.Name == "ZapList")).ToList();
                        if (cmd == "opentip") { Avalonia.Controls.ToolTip.SetIsOpen(tipItems[int.Parse(arg)], true); break; }
                        foreach (var ti in tipItems.Take(4))
                            Log.Info($"DevScript infobulle {((Core.LiveChannel)ti.DataContext!).Name} : fiche={Avalonia.Controls.ToolTip.GetTip(ti)?.GetType().Name} ouverte={Avalonia.Controls.ToolTip.GetIsOpen(ti)} transparence={(Avalonia.Controls.ToolTip.GetTip(ti) is Avalonia.Controls.Control tc ? Avalonia.Controls.TopLevel.GetTopLevel(tc)?.ActualTransparencyLevel.ToString() : null)} délai={Avalonia.Controls.ToolTip.GetShowDelay(ti)} survol={ti.IsPointerOver} actif={tw.IsActive}");
                        break;
                    case "channelui":
                        // Comme le choix dans Paramètres (confirmation, puis sauvegarde automatique avant la bêta).
                        if (main.CurrentPage is SettingsViewModel chs) chs.UpdateChannelIndex = int.Parse(arg);
                        break;
                    case "backup":
                        // backup=chemin[|mot de passe]
                        var bka = arg.Split('|');
                        var bkm = await Core.Backup.CreateAsync(bka[0], bka.Length > 1 ? bka[1] : null);
                        Log.Info($"DevScript sauvegarde : secrets={bkm.Secrets} profils={bkm.Profiles} sources={bkm.Sources} avatars={bkm.Avatars} historique={bkm.History} maliste={bkm.MyList} favoris={bkm.Favorites} enregistrements={bkm.Recordings}");
                        break;
                    case "restore":
                        // restore=chemin[|mot de passe] : prépare puis redémarre, comme le dialogue.
                        var rsa = arg.Split('|');
                        await Core.Backup.CreateAutomaticAsync("avant-restauration");
                        Core.Backup.PrepareRestore(rsa[0], rsa.Length > 1 ? rsa[1] : null);
                        main.RestartForRestore();
                        break;
                    case "backupdialog":
                        main.ShowDialog(new BackupDialogViewModel(main, arg == "restore" ? BackupDialogMode.Restore : BackupDialogMode.Create));
                        break;
                    case "backupload": if (main.Dialog is BackupDialogViewModel bdv) await bdv.LoadAsync(arg); break;
                    case "logdata":
                        var ds = Data.SettingsStore.Current;
                        var dcount = Data.UserDataStore.CountUserData();
                        Log.Info($"DevScript données : profils=[{string.Join(", ", ds.Profiles.Select(x => x.Name + (x.HasPassword ? "(mdp)" : "") + (x.Avatar is null ? "" : "(avatar)")))}] "
                            + $"sources=[{string.Join(", ", ds.Sources.Select(x => x.Name + ":" + (string.IsNullOrEmpty(x.PasswordProtected) ? "sans mdp" : x.Password is null ? "mdp illisible" : "mdp ok")))}] "
                            + $"tmdb={(string.IsNullOrEmpty(ds.TmdbKeyProtected) ? "aucune" : ds.TmdbKey is null ? "illisible" : "ok")} code={(ds.HasPin ? "oui" : "non")} canal={ds.ReleaseChannel ?? "auto"}{(Core.Updates.IsBeta ? "(bêta)" : "(stable)")} "
                            + $"avatars={System.IO.Directory.GetFiles(AppPaths.Avatars).Length} " + string.Join(" ", dcount.Select(kv => kv.Key + "=" + kv.Value)));
                        break;
                    case "logupdate":
                        Log.Info($"DevScript mise à jour : source={Core.Updates.Feed} installée={Core.Updates.IsAvailable} état={Core.Updates.State} version={Core.Updates.CurrentVersion} prête={Core.Updates.ReadyVersion} erreur={Core.Updates.Error}");
                        break;
                    case "restartupdate": main.RestartForUpdate(); break;
                    case "logstats":
                        Log.Info($"DevScript entête : {main.Player.VideoInfo}");
                        foreach (var r in main.Player.Stats) Log.Info($"DevScript stats {r.Label} = {r.Value}");
                        break;
                    case "speed": main.Player.SetSpeedCommand.Execute(double.Parse(arg, System.Globalization.CultureInfo.InvariantCulture)); break;
                    case "aspect": main.Player.SetAspectCommand.Execute(arg); break;
                    case "minihud":
                        // Affiche les commandes du mini-lecteur sans survol (capture d'écran).
                        var whud = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        var hud = whud is null ? null : Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(whud).OfType<Avalonia.Controls.Panel>().FirstOrDefault(p => p.Name == "Hud");
                        if (hud is not null) { hud.Transitions = null; hud.Opacity = 1; }
                        break;
                    case "miniback": Data.SettingsStore.Current.MiniPlayerOnBack = arg == "1"; break;
                    case "minisize":
                        Data.SettingsStore.Current.MiniPlayerSize = int.Parse(arg);
                        Data.SettingsStore.Current.MiniPlayerWidth = Data.AppSettings.MiniPresetWidths[int.Parse(arg)];
                        main.Player.NotifyMiniLayoutChanged();
                        break;
                    case "minidrag":
                    case "miniclick":
                    case "miniresize":
                        // Glisser (dx,dy), redimensionner (bord,dx,dy : l r t b tl tr bl br) ou clic sur le mini-lecteur, par événements simulés.
                        var wm = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow as Views.MainWindow;
                        var parts2 = arg.Split(',');
                        var gripArg = cmd == "miniresize" ? parts2[0] : null;
                        var nums = cmd == "miniclick" ? new[] { 0.0, 0.0 } : parts2.Skip(cmd == "miniresize" ? 1 : 0).Select(v => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                        if (wm is not null) await wm.DevMiniGestureAsync(nums[0], nums[1], gripArg);
                        await Task.Delay(400);
                        break;
                    case "logmini":
                        var wmi = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        var host = wmi is null ? null : Avalonia.Controls.ControlExtensions.FindControl<Avalonia.Controls.Border>(wmi, "PlayerHost");
                        var vslider = wmi is null ? null : Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(wmi).OfType<Avalonia.Controls.Slider>().FirstOrDefault(sl => sl.Name == "VolumeSlider");
                        Log.Info($"DevScript mini : volume={main.Player.Volume:0} muet={main.Player.IsMuted} curseur={(vslider is null ? null : Avalonia.VisualExtensions.TranslatePoint(vslider, default, wmi!))}/{vslider?.Bounds.Size} ouvert={main.Player.IsOpen} mini={main.Player.IsMini} appli={main.Player.ShowsApp} pause={main.Player.IsPaused} page={main.CurrentPage?.GetType().Name} largeur={Data.SettingsStore.Current.MiniPlayerWidth} x={Data.SettingsStore.Current.MiniPlayerX} y={Data.SettingsStore.Current.MiniPlayerY} cadre={host?.Bounds} plein={main.IsFullscreen}");
                        break;
                    case "gesture":
                        // Rejoue un geste souris sur l'image du lecteur puis journalise l'état de lecture.
                        var wg = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        var pv = wg is null ? null : Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(wg).OfType<Views.PlayerView>().FirstOrDefault();
                        var before = main.Player.IsPaused;
                        if (pv is not null) await pv.DevGestureAsync(arg);
                        await Task.Delay(700);
                        Log.Info($"DevScript geste={arg} vue={(pv is null ? "absente" : "ok")} pause avant={before} après={main.Player.IsPaused} plein={main.IsFullscreen} panneau={main.Player.IsSidePanelOpen}");
                        break;
                    case "logwin":
                        var wl = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        if (wl is not null) Log.Info($"DevScript fenêtre état={wl.WindowState} pos={wl.Position} taille={wl.Width:0}x{wl.Height:0} plein={main.IsFullscreen}");
                        break;
                    case "preview":
                        var wp = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        var card = wp is null ? null : Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(wp).OfType<Views.PosterCard>()
                            .Where(x => x.IsEffectivelyVisible && x.DataContext is Core.Movie or Core.Series).Skip(int.Parse(arg)).FirstOrDefault();
                        if (card is not null) Views.PosterPreviewController.Current?.DevOpen(card);
                        break;
                    case "previewvol":
                        if (Views.PosterPreviewController.Current?.DevVm is { } pvm) pvm.Volume = int.Parse(arg);
                        break;
                    case "previewmute":
                        if (Views.PosterPreviewController.Current?.DevVm is { } pvm2) pvm2.IsMuted = arg == "1";
                        break;
                    case "previewreport": Views.PosterPreviewController.Current?.DevReportVolume(); break;
                    case "trailer": await main.OpenTrailerAsync(c.Movies[int.Parse(arg)]); break;
                    case "dtrailer": if (main.CurrentPage is DetailViewModelBase dvm) await dvm.OpenTrailerCommand.ExecuteAsync(null); break;
                    case "drag":
                        // drag=x1,y1,x2,y2 : bouton gauche enfoncé en (x1,y1), glissé en 12 pas, relâché en (x2,y2).
                        var dv = arg.Split(',').Select(v => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                        RawMouse(Avalonia.Input.Raw.RawPointerEventType.Move, dv[0], dv[1], Avalonia.Input.RawInputModifiers.None);
                        RawMouse(Avalonia.Input.Raw.RawPointerEventType.LeftButtonDown, dv[0], dv[1], Avalonia.Input.RawInputModifiers.LeftMouseButton);
                        for (var k = 1; k <= 12; k++)
                        {
                            await Task.Delay(12);
                            RawMouse(Avalonia.Input.Raw.RawPointerEventType.Move, dv[0] + (dv[2] - dv[0]) * k / 12, dv[1] + (dv[3] - dv[1]) * k / 12,
                                Avalonia.Input.RawInputModifiers.LeftMouseButton);
                        }
                        RawMouse(Avalonia.Input.Raw.RawPointerEventType.LeftButtonUp, dv[2], dv[3], Avalonia.Input.RawInputModifiers.None);
                        Log.Info($"DevScript glisser {arg} : page={main.CurrentPage?.GetType().Name}");
                        break;
                    case "wheel":
                        // wheel=x,y,dy : un cran de molette (dy > 0 vers le haut) à la position donnée.
                        var wv = arg.Split(',').Select(v => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                        RawMouse(Avalonia.Input.Raw.RawPointerEventType.Move, wv[0], wv[1], Avalonia.Input.RawInputModifiers.None);
                        RawWheel(wv[0], wv[1], wv[2]);
                        break;
                    case "lograils":
                        var rw = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        if (rw is null) break;
                        foreach (var rail in Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(rw).OfType<Controls.Rail>().Where(r => r.IsEffectivelyVisible).Take(int.TryParse(arg, out var rn) ? rn : 4))
                        {
                            var rsv = rail.Children.OfType<Avalonia.Controls.ScrollViewer>().First();
                            var arrows = rail.Children.OfType<Avalonia.Controls.Button>().Select(b => (b.IsHitTestVisible ? "visible" : "cachée") + $"({b.Opacity:0.##}@{b.Bounds})");
                            var bar = Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(rsv).OfType<Avalonia.Controls.Primitives.ScrollBar>().FirstOrDefault(b => b.Orientation == Avalonia.Layout.Orientation.Horizontal);
                            Log.Info($"DevScript rangée à {Avalonia.VisualExtensions.TranslatePoint(rail, default, rw)} taille={rail.Bounds.Size} décalage={rsv.Offset.X:0} sur {Math.Max(0, rsv.Extent.Width - rsv.Viewport.Width):0} survol={rail.IsPointerOver} flèches={string.Join("/", arrows)} ascenseur={bar?.Bounds.Height:0.#}px déployé={bar?.IsExpanded} vignettes créées={Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(rsv).OfType<Views.PosterCard>().Count()}");
                            if (arg == "scroll") rsv.Offset = new Avalonia.Vector(rsv.Offset.X + 1500, 0);
                        }
                        break;
                    // Thèmes : choix (paramètres ouverts), éditeur, import / export de fichiers.
                    case "themeset": if (main.CurrentPage is SettingsViewModel tsv) tsv.ColorTheme = Theming.ThemeService.Find(arg); break;
                    case "themecreate": if (main.CurrentPage is SettingsViewModel tcv) tcv.CreateThemeCommand.Execute(null); break;
                    case "themeedit":
                        if (main.CurrentPage is SettingsViewModel tev && tev.CustomThemes.FirstOrDefault(t => t.Name == arg) is { } tec) tev.EditThemeCommand.Execute(tec);
                        break;
                    case "themeed":
                        // Atelier de thème : name:, author:, target:, hex:, hue:, radius:, dark:, light:, edit:, tab:, font:, textfont:, zoom:,
                        // bg:, bgc:c1,c2[,c3], angle:, hover:, motion:, shadows:, nav:, navhide:key, navlabel:key=Nom, navup:key, css:texte (\n = retour à la ligne), homereset:
                        if (main.CurrentPage is ThemeStudioViewModel ted)
                        {
                            var tkv = arg.Split(':', 2);
                            var tv = tkv.Length > 1 ? tkv[1] : "";
                            double D(string v) => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture);
                            switch (tkv[0])
                            {
                                case "name": ted.Name = tv; break;
                                case "author": ted.Author = tv; break;
                                case "target": ted.Target = tv; break;
                                case "hex": ted.Hex = tv; break;
                                case "hue": ted.Hue = D(tv); break;
                                case "radius": ted.Radius = D(tv); break;
                                case "dark": ted.HasDark = tv == "1"; break;
                                case "light": ted.HasLight = tv == "1"; break;
                                case "edit": ted.EditVariantCommand.Execute(tv); break;
                                case "tab": ted.Section = tv; break;
                                case "font": ted.DisplayFont = ted.Fonts.FirstOrDefault(f => f.Name.Equals(tv, StringComparison.OrdinalIgnoreCase)) ?? ted.Fonts[0]; break;
                                case "textfont": ted.TextFont = ted.Fonts.FirstOrDefault(f => f.Name.Equals(tv, StringComparison.OrdinalIgnoreCase)) ?? ted.Fonts[0]; break;
                                case "zoom": ted.Zoom = D(tv); break;
                                case "bg": ted.BgKind = tv; break;
                                case "bgc":
                                    var bgc = tv.Split(',');
                                    ted.BgColor1 = bgc[0]; ted.BgColor2 = bgc.ElementAtOrDefault(1) ?? ""; ted.BgColor3 = bgc.ElementAtOrDefault(2) ?? "";
                                    break;
                                case "angle": ted.BgAngle = D(tv); break;
                                case "bgimage": using (var bgs = File.OpenRead(tv)) ted.SetBackgroundImage(bgs); break;
                                case "dim": ted.BgDim = D(tv); break;
                                case "blur": ted.BgBlur = D(tv); break;
                                case "hover": ted.EffHover = tv; break;
                                case "motion": ted.EffMotion = tv; break;
                                case "shadows": ted.EffShadows = tv; break;
                                case "nav": ted.NavPosition = tv; break;
                                case "navhide": if (ted.NavEntries.FirstOrDefault(n => n.Key == tv) is { } nh) nh.Visible = false; break;
                                case "navlabel":
                                    var nl = tv.Split('=', 2);
                                    if (ted.NavEntries.FirstOrDefault(n => n.Key == nl[0]) is { } nle) nle.Label = nl[1];
                                    break;
                                case "navup": if (ted.NavEntries.FirstOrDefault(n => n.Key == tv) is { } nu) ted.MoveNavUpCommand.Execute(nu); break;
                                case "css": ted.Css = tv.Replace("\\n", "\n"); break;
                                case "homereset": ted.ResetHomeCommand.Execute(null); break;
                            }
                        }
                        break;
                    case "themesave": if (main.CurrentPage is ThemeStudioViewModel tsave) tsave.SaveCommand.Execute(null); break;
                    case "themecancel": if (main.CurrentPage is ThemeStudioViewModel tcancel) tcancel.CancelCommand.Execute(null); break;
                    case "themeimport": if (main.CurrentPage is SettingsViewModel tiv) tiv.ImportTheme(File.ReadAllText(arg)); break;
                    case "themeexport":
                        var tex = arg.Split(',', 2);
                        if (Theming.ThemeService.Custom.FirstOrDefault(t => t.Name == tex[0]) is { } texp) File.WriteAllText(tex[1], texp.Definition.ToFileJson());
                        break;
                    case "themeexportstyles":
                        // Styles intégrés exportés en fichiers d'exemple (dossier themes/ du dépôt).
                        Directory.CreateDirectory(arg);
                        foreach (var st in Theming.ThemeService.Styles)
                        {
                            var copy = st.Definition.Clone();
                            copy.Name = st.Name;
                            File.WriteAllText(Path.Combine(arg, st.Definition.Name + Theming.ThemeDefinition.Extension), copy.ToFileJson());
                        }
                        break;
                    case "logtheme":
                        var lt = Theming.ThemeService.Current;
                        Log.Info($"DevScript thème : {lt.Id} « {lt.Name} » sombre={Theming.ThemeService.IsDark} arrondi={lt.Radius} perso=[{string.Join(", ", Theming.ThemeService.Custom.Select(t => t.Name))}] réglage={Data.SettingsStore.Current.ColorTheme} dialogue={main.Dialog?.GetType().Name}"
                                 + (main.CurrentPage is ThemeStudioViewModel tl ? $" atelier : {tl.Name} onglet={tl.Section} cible={tl.Target} hex={tl.Hex} sombre={tl.HasDark}/{tl.HasLight} {tl.ContrastText} css={tl.CssStatus} [{string.Join(" | ", tl.CssIssues)}]" : "")
                                 + $" menu={Theming.ThemeService.Nav?.Position ?? "-"} zoom={Theming.ThemeService.Zoom} fond={Theming.ThemeService.Backdrop?.GetType().Name ?? "-"}");
                        break;
                    // Accueil en blocs : édition, déplacement (type,ligne,index,new), largeur (type,colonnes), ajout, retrait, réglages.
                    case "homeedit": if (main.CurrentPage is HomeViewModel he) he.StartEditCommand.Execute(null); break;
                    case "homesave": if (main.CurrentPage is HomeViewModel hs) hs.SaveEditCommand.Execute(null); break;
                    case "homecancel": if (main.CurrentPage is HomeViewModel hc) hc.CancelEditCommand.Execute(null); break;
                    case "homereset": if (main.CurrentPage is HomeViewModel hr) hr.ResetLayoutCommand.Execute(null); break;
                    case "homeadd": if (main.CurrentPage is HomeViewModel ha) ha.AddBlockCommand.Execute(arg); break;
                    case "homeremove":
                        if (main.CurrentPage is HomeViewModel hrm && hrm.Blocks.FirstOrDefault(b => b.Type == arg) is { } hrb) hrm.RemoveBlockCommand.Execute(hrb);
                        break;
                    case "homemove":
                        var hmv = arg.Split(',');
                        if (main.CurrentPage is HomeViewModel hm && hm.Blocks.FirstOrDefault(b => b.Type == hmv[0]) is { } hmb)
                            hm.MoveBlock(hmb.Block, int.Parse(hmv[1]), int.Parse(hmv[2]), hmv.Length > 3 && hmv[3] == "new");
                        break;
                    case "homespan":
                        var hsp = arg.Split(',');
                        if (main.CurrentPage is HomeViewModel hsz && hsz.Blocks.FirstOrDefault(b => b.Type == hsp[0]) is { } hsb)
                            hsz.ResizeBlock(hsb.Block, int.Parse(hsp[1]));
                        break;
                    case "homeoptions":
                        if (main.CurrentPage is HomeViewModel ho && ho.Blocks.FirstOrDefault(b => b.Type == arg) is { } hob) ho.OpenBlockOptionsCommand.Execute(hob);
                        break;
                    case "blockopt":
                        // Réglages du bloc ouvert : card:wide, arrange:grid, size:l, max:12, title:Texte, showtitle:0
                        if (main.Dialog is HomeBlockOptionsViewModel bo)
                        {
                            var bkv = arg.Split(':', 2);
                            switch (bkv[0])
                            {
                                case "card": bo.SetCardCommand.Execute(bkv[1]); break;
                                case "arrange": bo.SetArrangeCommand.Execute(bkv[1]); break;
                                case "size": bo.SetSizeCommand.Execute(bkv[1]); break;
                                case "max": bo.Max = int.Parse(bkv[1]); break;
                                case "title": bo.CustomTitle = bkv[1]; break;
                                case "showtitle": bo.ShowTitle = bkv[1] != "0"; break;
                                case "save": bo.SaveCommand.Execute(null); break;
                            }
                        }
                        break;
                    case "fakewatch":
                        // Reprise simulée d'un épisode : série,saison,épisode,pourcentage (100 = vu).
                        var fw = arg.Split(',');
                        var fws = c.Series[int.Parse(fw[0])];
                        main.OpenDetails(fws);
                        for (var k = 0; k < 80 && (main.CurrentPage as SeriesDetailViewModel)?.HasSeasons != true; k++) await Task.Delay(100);
                        if (main.CurrentPage is SeriesDetailViewModel fwd && fwd.Seasons.ElementAtOrDefault(int.Parse(fw[1])) is { } fwsea
                            && fwsea.Episodes.ElementAtOrDefault(int.Parse(fw[2])) is { } fwe)
                        {
                            var pct = int.Parse(fw[3]);
                            var dur = fwe.DurationSecs is > 0 ? fwe.DurationSecs.Value : 2700;
                            main.Lib.SaveWatch(new Data.WatchEntry
                            {
                                Key = fwe.Key, Kind = ContentKind.Episode, ItemId = fwe.Id, ParentId = fws.Id, Title = TextNorm.StripPrefix(fws.Name),
                                Subtitle = string.IsNullOrWhiteSpace(fwe.Title) ? fwe.Code : $"{fwe.Code} · {fwe.Title}",
                                ImageUrl = fwe.ImageUrl ?? fws.ImageUrl, Position = dur * pct / 100.0, Duration = dur, Watched = pct >= 100,
                            });
                            main.OnWatchChanged();
                        }
                        main.GoBack();
                        break;
                    case "checkstyles":
                        // Feuille de style de chaque style intégré : appliquée en aperçu, remarques journalisées.
                        foreach (var cs in Theming.ThemeService.Styles)
                            foreach (var csDark in new[] { true, false }.Where(d => d ? cs.HasDark : cs.HasLight))
                            {
                                Theming.ThemeService.Preview(cs, csDark);
                                Log.Info($"DevScript style {cs.Definition.Name} {(csDark ? "sombre" : "clair")} : {Theming.ThemeService.StyleIssues.Count} remarque(s) "
                                         + string.Join(" | ", Theming.ThemeService.StyleIssues.Select(i => $"l.{i.Line} {i.Message}"))
                                         + $" menu={Theming.ThemeService.Nav?.Position ?? "-"} fond={Theming.ThemeService.Backdrop?.GetType().Name ?? "-"} blocs={Theming.ThemeService.Home?.Blocks.Count ?? 0}");
                            }
                        Theming.ThemeService.Apply(Theming.ThemeService.CurrentMode, Data.SettingsStore.Current.ColorTheme);
                        break;
                    case "logtopbar":
                        var tbw = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        if (tbw is not null && Avalonia.Controls.ControlExtensions.FindControl<Avalonia.Controls.DockPanel>(tbw, "TopBar") is { } tbg)
                            Log.Info($"DevScript barre : largeur={tbg.Bounds.Width} "
                                     + $"enfants=[{string.Join(", ", tbg.Children.Select(ch => $"{ch.GetType().Name}:{ch.Bounds} désiré={ch.DesiredSize}"))}]");
                        break;
                    // ── Mesures de fluidité ──
                    case "perf": Perf.Enabled = arg != "0"; break;
                    case "rightclick":
                        // Clic droit simulé (menu contextuel) à x,y.
                        {
                            var rc2 = arg.Split(',');
                            double rx = double.Parse(rc2[0], System.Globalization.CultureInfo.InvariantCulture), ry = double.Parse(rc2[1], System.Globalization.CultureInfo.InvariantCulture);
                            var rcw = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)!.MainWindow!;
                            var rcHit = Avalonia.Input.InputExtensions.InputHitTest(rcw, new Avalonia.Point(rx, ry)) as Avalonia.Visual;
                            var owner = rcHit is null ? null : Avalonia.VisualTree.VisualExtensions.GetSelfAndVisualAncestors(rcHit).OfType<Avalonia.Controls.Control>().FirstOrDefault(x => x.ContextMenu is not null || Controls.MenuOnDemand.GetTemplate(x) is not null);
                            RawMouse(Avalonia.Input.Raw.RawPointerEventType.Move, rx, ry, Avalonia.Input.RawInputModifiers.None);
                            RawMouse(Avalonia.Input.Raw.RawPointerEventType.RightButtonDown, rx, ry, Avalonia.Input.RawInputModifiers.RightMouseButton);
                            RawMouse(Avalonia.Input.Raw.RawPointerEventType.RightButtonUp, rx, ry, Avalonia.Input.RawInputModifiers.None);
                            await Task.Delay(400);
                            var entries = owner?.ContextMenu?.Items.OfType<Avalonia.Controls.MenuItem>().Select(mi => $"{mi.Header}[{(mi.IsVisible ? "visible" : "masqué")}, commande={(mi.Command is null ? "AUCUNE" : "ok")}, exécutable={mi.Command?.CanExecute(mi.CommandParameter)}]");
                            Log.Info($"DevScript clic droit : menu ouvert={owner?.ContextMenu?.IsOpen} sur {owner?.GetType().Name} : {string.Join(" | ", entries ?? Array.Empty<string>())}");
                        }
                        break;
                    case "vodcat":
                        // Catégorie de la page Films/Séries : __all, __fav, __recent ou identifiant.
                        if (main.CurrentPage is VodBrowserViewModel vcat) vcat.SelectedCategory = vcat.Categories.FirstOrDefault(x => x.Id == arg) ?? vcat.SelectedCategory;
                        break;
                    case "moviepos":
                        // Film entamé : index,pourcentage.
                        {
                            var mp = arg.Split(',');
                            var posMovie = c.Movies[int.Parse(mp[0])];
                            main.Lib.SaveWatch(new Data.WatchEntry { Key = posMovie.Key, Kind = ContentKind.Movie, ItemId = posMovie.Id, Title = posMovie.Name, ImageUrl = posMovie.ImageUrl, Position = double.Parse(mp[1]) * 60, Duration = 6000 });
                            main.OnWatchChanged();
                        }
                        break;
                    case "cardbench":
                        // cardbench=n : coût de n affiches (création, styles, mise en page), hors écran.
                        {
                            var bw = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                            var layer = bw is null ? null : Avalonia.Controls.ControlExtensions.FindControl<Avalonia.Controls.Canvas>(bw, "HoverLayer");
                            if (layer is null) break;
                            var benchArgs = arg.Split(',');
                            var n = int.Parse(benchArgs[0]);
                            var kind = benchArgs.Length > 1 ? benchArgs[1] : "card";
                            var benchHost = new Avalonia.Controls.WrapPanel { Width = 1400 };
                            Avalonia.Controls.Canvas.SetLeft(benchHost, -6000);
                            layer.Children.Add(benchHost);
                            bw!.UpdateLayout();
                            var cb = System.Diagnostics.Stopwatch.StartNew();
                            var cards = new List<Avalonia.Controls.Control>();
                            for (var k = 0; k < n; k++)
                                cards.Add(kind switch
                                {
                                    "button" => new Avalonia.Controls.Button { Classes = { "cardButton" }, Width = 164, Content = "x" },
                                    "poster" => new Views.PosterCard { Width = 164, DataContext = c.Movies[k % c.Movies.Count] },
                                    "border" => new Avalonia.Controls.Border { Width = 164, Height = 50, Child = new Avalonia.Controls.TextBlock { Text = "x" } },
                                    _ => new Avalonia.Controls.Button { Classes = { "cardButton" }, Width = 164, Content = new Views.PosterCard { DataContext = c.Movies[k % c.Movies.Count] } },
                                });
                            var tCreate = cb.Elapsed.TotalMilliseconds;
                            foreach (var benchCard in cards) benchHost.Children.Add(benchCard);
                            var tAttach = cb.Elapsed.TotalMilliseconds;
                            bw.UpdateLayout();
                            var tLayout = cb.Elapsed.TotalMilliseconds;
                            Log.Info($"DevScript cardbench {n} {kind} thème={ThemeService.Current.Id} : création={tCreate:0} ms, ajout (styles)={tAttach - tCreate:0} ms, mise en page={tLayout - tAttach:0} ms, total={tLayout:0} ms, par affiche={tLayout / n:0.00} ms");
                            layer.Children.Remove(benchHost);
                        }
                        break;
                    case "navtime":
                        // Temps d'affichage d'une page : navigation, puis deux images (la page construite, mise en page et dessinée).
                        {
                            var navSw = System.Diagnostics.Stopwatch.StartNew();
                            if (arg == "back") main.GoBack();
                            else if (arg.StartsWith("movie:")) main.OpenDetails(c.Movies[int.Parse(arg[6..])]);
                            else if (arg.StartsWith("series:")) main.OpenDetails(c.Series[int.Parse(arg[7..])]);
                            else main.Navigate(arg);
                            var tSync = navSw.Elapsed.TotalMilliseconds;
                            await NextFrameAsync();
                            var tFirst = navSw.Elapsed.TotalMilliseconds;
                            await NextFrameAsync();
                            Log.Info($"DevScript navtime {arg} : appel={tSync:0} ms, première image={tFirst:0} ms, image suivante={navSw.Elapsed.TotalMilliseconds:0} ms");
                        }
                        break;
                    case "jank":
                        // jank=start:étiquette / jank=log : blocages du fil de l'interface (saccades ressenties).
                        if (arg.StartsWith("start")) Jank.Start(arg.Length > 6 ? arg[6..] : "");
                        else Jank.Report();
                        break;
                    case "scrollrun":
                        // scrollrun=pas,nombre,délai : défilement de la zone principale de la page, par à-coups comme une molette.
                        {
                            var sr = arg.Split(',');
                            var mws = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                            var target = mws is null ? null : Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(mws).OfType<Avalonia.Controls.ScrollViewer>()
                                .Where(s => s.IsEffectivelyVisible && s.Extent.Height > s.Viewport.Height + 10)
                                .OrderByDescending(s => s.Bounds.Width * s.Bounds.Height).FirstOrDefault();
                            Log.Info($"DevScript défilement : zone={target?.Name ?? target?.GetType().Name} étendue={target?.Extent.Height:0}");
                            if (target is null) break;
                            for (var sri = 0; sri < int.Parse(sr[1]); sri++)
                            {
                                target.Offset = new Avalonia.Vector(target.Offset.X, target.Offset.Y + double.Parse(sr[0], System.Globalization.CultureInfo.InvariantCulture));
                                await Task.Delay(int.Parse(sr[2]));
                            }
                        }
                        break;
                    case "detailwatched":
                        // Fiches : movie (coche du film), series (toute la série), season (saison affichée), ep:N (épisode N).
                        if (main.CurrentPage is MovieDetailViewModel dwm) dwm.MarkWatchedCommand.Execute(null);
                        else if (main.CurrentPage is SeriesDetailViewModel dws)
                        {
                            if (arg == "series") dws.ToggleSeriesWatchedCommand.Execute(null);
                            else if (arg == "season") dws.ToggleSeasonWatchedCommand.Execute(null);
                            else if (arg.StartsWith("ep:") && dws.Episodes.Count > int.Parse(arg[3..])) dws.ToggleWatchedCommand.Execute(dws.Episodes[int.Parse(arg[3..])]);
                        }
                        break;
                    case "dragprobe":
                        // Zone de titre : l'appui est journalisé au lieu de déplacer la fenêtre (le déplacement suit le vrai bouton de la souris).
                        Views.MainWindow.DragProbe = arg != "0";
                        break;
                    case "relayout":
                        var rlw = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        if (rlw is null) break;
                        foreach (var rl in Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(rlw).OfType<Avalonia.Layout.Layoutable>()) rl.InvalidateMeasure();
                        break;
                    case "logclass":
                        // Contrôles portant la classe arg (les 2 premiers) et leurs descendants : type, classes, place dans la fenêtre.
                        var lcw = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
                        if (lcw is null) break;
                        var lca = arg.Split(',');
                        foreach (var lcc in Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(lcw).OfType<Avalonia.Controls.Control>().Where(x => x.Classes.Contains(lca[0])).Skip(lca.Length > 1 ? int.Parse(lca[1]) : 0).Take(2))
                            foreach (var d in new[] { (Avalonia.Visual)lcc }.Concat(Avalonia.VisualTree.VisualExtensions.GetVisualDescendants(lcc)).Take(lca.Length > 2 ? int.Parse(lca[2]) : 25))
                                Log.Info($"DevScript classe {arg} : {d.GetType().Name}.{string.Join('.', (d as Avalonia.StyledElement)?.Classes ?? new Avalonia.Controls.Classes())} " +
                                         $"à {Avalonia.VisualExtensions.TranslatePoint(d, new Avalonia.Point(0, 0), lcw)} taille {d.Bounds.Size} transfo={d.RenderTransform} visible={d.IsVisible}" + (d is Avalonia.Layout.Layoutable ly ? $" ha={ly.HorizontalAlignment} désiré={ly.DesiredSize}" : "") + (d is Avalonia.Controls.ContentControl cco ? $" hca={cco.HorizontalContentAlignment}" : d is Avalonia.Controls.Presenters.ContentPresenter cpr ? $" hca={cpr.HorizontalContentAlignment} pad={cpr.Padding}" : ""));
                        break;
                    case "resume":
                        // Reprise depuis la rangée « Reprendre » de l'accueil (élément arg), comme un clic sur sa vignette.
                        if (main.CurrentPage is HomeViewModel rh && rh.ContinueWatching.ElementAtOrDefault(int.Parse(arg)) is { } resumeEntry)
                            await main.ResumeAsync(resumeEntry);
                        break;
                    case "logrows":
                        if (main.CurrentPage is HomeViewModel lr)
                            Log.Info($"DevScript rangées : reprendre=[{string.Join(", ", lr.ContinueWatching.Select(w => w.Title + " " + w.Subtitle))}] " +
                                     $"séries=[{string.Join(", ", lr.SeriesInProgress.Select(sp => $"{sp.Series.Name} ({sp.State}, vue={sp.Series.IsWatched})"))}]");
                        break;
                    case "logserieslist":
                        Log.Info("DevScript séries : " + string.Join(" | ", c.Series.Take(int.Parse(arg)).Select((x, k) => $"{k}={x.Name}")));
                        break;
                    case "loghome":
                        if (main.CurrentPage is HomeViewModel lh)
                            Log.Info("DevScript accueil : édition=" + lh.IsEditing + " blocs=" + string.Join(" | ", lh.Blocks.Select(b =>
                                $"{b.Type}@{b.Line}/{b.Span} {b.Card} {(b.IsGrid ? "grille" : "rangée")} {b.Block.Size} n={b.Cards.Count} vu={b.IsShown}"
                                + (b.Cards.FirstOrDefault(x => x.HasBadge) is { } bc ? $" [{bc.Badge} {bc.Subtitle} / {bc.State}]" : ""))));
                        break;
                    // Diffusion : recherche (journal), choix de l'appareil, envoi à un appareil dont le nom contient arg.
                    case "castscan":
                        foreach (var cd in await Core.Cast.CastDiscovery.DiscoverAsync(TimeSpan.FromSeconds(4), null, default))
                            Log.Info($"DevScript diffusion : {cd.Name} | {cd.Detail} | {cd.Address}:{cd.Port} | {cd.AvTransportUrl}");
                        break;
                    case "castpicker": main.Cast.OpenPicker(); break;
                    case "castto":
                        var castTarget = (await Core.Cast.CastDiscovery.DiscoverAsync(TimeSpan.FromSeconds(3), null, default))
                            .FirstOrDefault(d => d.Name.Contains(arg, StringComparison.OrdinalIgnoreCase));
                        if (castTarget is null) Log.Warn("DevScript diffusion : appareil introuvable : " + arg);
                        else await main.Cast.StartFromPlayerAsync(castTarget);
                        break;
                    case "castpause": main.Cast.TogglePauseCommand.Execute(null); break;
                    case "castseek": await main.Cast.SeekToAsync(double.Parse(arg, System.Globalization.CultureInfo.InvariantCulture)); break;
                    case "castvol": await main.Cast.SetVolumeAsync(double.Parse(arg, System.Globalization.CultureInfo.InvariantCulture)); break;
                    case "caststop": main.Cast.StopCommand.Execute(null); break;
                    case "logcast":
                        var cv = main.Cast;
                        Log.Info($"DevScript diffusion : active={cv.IsActive} appareil={cv.DeviceName} titre={cv.Title} lecture={cv.IsPlaying} position={cv.Position:0}/{cv.Duration:0} volume={cv.Volume} état={cv.StatusText} erreur={cv.Error} lecteur={main.Player.IsOpen}");
                        break;
                    case "remotedialog": main.ShowDialog(new RemoteConfigDialogViewModel(main, create: arg != "join")); break;
                    case "remotefill":
                        if (main.Dialog is RemoteConfigDialogViewModel rf)
                        {
                            var rkv = arg.Split(':', 2);
                            switch (rkv[0])
                            {
                                case "kind": rf.SelectedKind = rf.Kinds[int.Parse(rkv[1])]; break;
                                case "location": rf.Location = rkv[1]; break;
                                case "user": rf.UserName = rkv[1]; break;
                                case "spass": rf.StoragePassword = rkv[1]; break;
                                case "name": rf.ConfigName = rkv[1]; break;
                                case "pwd": rf.Password = rf.PasswordConfirm = rkv[1]; break;
                                case "pwd2": rf.PasswordConfirm = rkv[1]; break;
                                case "policy": rf.SelectedPolicy = rf.PolicyChoices[int.Parse(rkv[1])]; break;
                                case "insecure": rf.AllowInvalidCertificate = rkv[1] == "1"; break;
                                case "key": rf.PrivateKeyPath = rkv[1]; break;
                            }
                        }
                        break;
                    case "remotetest": if (main.Dialog is RemoteConfigDialogViewModel rt) await rt.TestCommand.ExecuteAsync(null); break;
                    case "remoteconfirm": if (main.Dialog is RemoteConfigDialogViewModel rcf) await rcf.ConfirmCommand.ExecuteAsync(null); break;
                    case "remotejoininstead": if (main.Dialog is RemoteConfigDialogViewModel rj) rj.SwitchToJoinCommand.Execute(null); break;
                    case "remotesync": Log.Info("DevScript synchronisation : " + await Core.RemoteConfig.RemoteConfigService.SyncAsync()); break;
                    case "remoteleave": if (main.CurrentPage is SettingsViewModel rlv) _ = rlv.LeaveRemoteCommand.ExecuteAsync(null); break;
                    case "remoteforget": Core.RemoteConfig.RemoteConfigService.ForgetKey(); break;
                    case "logremote":
                        var rlk = Core.RemoteConfig.RemoteConfigService.Link;
                        var rdg = main.Dialog as RemoteConfigDialogViewModel;
                        Log.Info($"DevScript distante : état={Core.RemoteConfig.RemoteConfigService.State} active={Core.RemoteConfig.RemoteConfigService.IsActive} nom={rlk?.Header.Name} type={rlk?.Kind} politique={rlk?.Header.PasswordPolicy} clé={(rlk?.KeyProtected is null ? "non" : "oui")} validité={rlk?.KeyValidUntil:g} sync={rlk?.LastSync:HH:mm:ss} erreur={rlk?.LastError} redémarrage={Core.RemoteConfig.RemoteConfigService.RestartPending} dialogue={(rdg is null ? "-" : $"erreur={rdg.Error} info={rdg.Info} rejoindre={rdg.OfferJoin} occupé={rdg.IsBusy}")} statut={(main.CurrentPage as SettingsViewModel)?.RemoteStatus}");
                        break;
                    case "logshared":
                        var sst = Data.SettingsStore.Current;
                        var (sw, swl, sfv) = Data.UserDataStore.ExportSharedRows();
                        Log.Info($"DevScript partagé : profils=[{string.Join(", ", sst.Profiles.Select(p => p.Name))}] sources=[{string.Join(", ", sst.Sources.Select(s => s.Name))}] langue={sst.Language} thème={sst.ColorTheme}/{sst.ThemeMode} enfant={sst.AutoLockAdult} historique={sw.Count} [{string.Join(", ", sw.Select(x => x.Title + (x.Watched ? " vu" : $" @{x.Position:0}")))}] maliste={swl.Count} [{string.Join(", ", swl.Select(x => x.Key))}] favoris={sfv.Count} [{string.Join(", ", sfv.Select(x => x.Key))}]");
                        break;
                    case "quit":
                        (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.Shutdown();
                        break;
                }
                if (timed)
                {
                    var tCall = timer.Elapsed.TotalMilliseconds;
                    await NextFrameAsync();
                    await NextFrameAsync();
                    Log.Info($"DevScript durée {raw.Trim()} : appel={tCall:0} ms, affiché={timer.Elapsed.TotalMilliseconds:0} ms");
                }
            }
            catch (Exception ex)
            {
                Log.Error("DevScript " + raw, ex);
            }
        }
    }

    private static void RawWheel(double x, double y, double dy)
    {
        var win = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
        if (win?.PlatformImpl is not { } impl) return;
        const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
        var t = impl.GetType();
        var inputProp = t.GetProperty("Input", F) ?? t.GetInterfaces().Select(i => i.GetProperty("Input", F)).FirstOrDefault(p => p is not null);
        if (inputProp?.GetValue(impl) is not Action<Avalonia.Input.Raw.RawInputEventArgs> input) return;
        object? device = null;
        for (var tt = t; tt is not null && device is null; tt = tt.BaseType)
            device = tt.GetFields(F).Where(fl => typeof(Avalonia.Input.IPointerDevice).IsAssignableFrom(fl.FieldType)).Select(fl => fl.GetValue(impl)).FirstOrDefault(v => v is Avalonia.Input.MouseDevice);
        if (device is null) return;
        var ctor = typeof(Avalonia.Input.Raw.RawMouseWheelEventArgs).GetConstructors(F).First(c => c.GetParameters().Length == 6);
        input((Avalonia.Input.Raw.RawInputEventArgs)ctor.Invoke(new object[] { device, (ulong)Environment.TickCount64, win, new Avalonia.Point(x, y), new Avalonia.Vector(0, dy), Avalonia.Input.RawInputModifiers.None }));
    }

    /// <summary>Attend l'image suivante (rappel d'animation : juste avant la mise en page et le dessin).</summary>
    private static Task NextFrameAsync()
    {
        var tcs = new TaskCompletionSource();
        var win = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
        if (win is null) return Task.CompletedTask;
        win.RequestAnimationFrame(_ => tcs.TrySetResult());
        return tcs.Task;
    }

    /// <summary>Guetteur de saccades : un fil sonde l'interface toutes les 8 ms et note chaque retard de réponse.</summary>
    private static class Jank
    {
        private static CancellationTokenSource? _cts;
        private static readonly List<double> Stalls = new();
        private static string _label = "";
        private static System.Diagnostics.Stopwatch _span = new();

        public static void Start(string label)
        {
            _cts?.Cancel();
            lock (Stalls) Stalls.Clear();
            _label = label;
            _span = System.Diagnostics.Stopwatch.StartNew();
            var cts = _cts = new CancellationTokenSource();
            new Thread(() =>
            {
                var sw = new System.Diagnostics.Stopwatch();
                while (!cts.IsCancellationRequested)
                {
                    sw.Restart();
                    try { Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Input).GetTask().Wait(cts.Token); }
                    catch { break; }
                    var ms = sw.Elapsed.TotalMilliseconds;
                    if (ms > 34) lock (Stalls) Stalls.Add(ms);
                    if (ms > 150) Log.Info($"Perf interface bloquée : {ms:0} ms");
                    Thread.Sleep(8);
                }
            }) { IsBackground = true, Name = "jank" }.Start();
        }

        public static void Report()
        {
            _cts?.Cancel();
            double[] s;
            lock (Stalls) s = Stalls.ToArray();
            Log.Info($"DevScript saccades {_label} : durée={_span.Elapsed.TotalSeconds:0.0} s, blocages>34ms={s.Length}, >100ms={s.Count(x => x > 100)}, "
                     + $">250ms={s.Count(x => x > 250)}, max={(s.Length > 0 ? s.Max() : 0):0} ms, total bloqué={s.Sum():0} ms");
        }

    }

    /// <summary>Événement souris brut injecté dans la fenêtre (le vrai curseur ne bouge pas) : tests uniquement.</summary>
    private static void RawMouse(Avalonia.Input.Raw.RawPointerEventType type, double x, double y, Avalonia.Input.RawInputModifiers mods)
    {
        var win = (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime)?.MainWindow;
        if (win?.PlatformImpl is not { } impl) return;
        const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
        var t = impl.GetType();
        var inputProp = t.GetProperty("Input", F) ?? t.GetInterfaces().Select(i => i.GetProperty("Input", F)).FirstOrDefault(p => p is not null);
        if (inputProp?.GetValue(impl) is not Action<Avalonia.Input.Raw.RawInputEventArgs> input) return;
        object? device = null;
        for (var tt = t; tt is not null && device is null; tt = tt.BaseType)
            device = tt.GetFields(F).Where(fl => typeof(Avalonia.Input.IPointerDevice).IsAssignableFrom(fl.FieldType)).Select(fl => fl.GetValue(impl)).FirstOrDefault(v => v is Avalonia.Input.MouseDevice);
        if (device is null) return;
        var ctor = typeof(Avalonia.Input.Raw.RawPointerEventArgs).GetConstructors(F)
            .First(c => c.GetParameters().Length == 6 && c.GetParameters()[4].ParameterType == typeof(Avalonia.Point));
        input((Avalonia.Input.Raw.RawInputEventArgs)ctor.Invoke(new object[] { device, (ulong)Environment.TickCount64, win, type, new Avalonia.Point(x, y), mods }));
    }
}
