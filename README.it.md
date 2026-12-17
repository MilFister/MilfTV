<p align="center"><img src="docs/logo.png" width="96" alt="Logo di MilfTV"></p>

<h1 align="center">MilfTV</h1>

<p align="center">Un lettore IPTV moderno per Windows, Android e Android TV: TV in diretta con guida TV, film e serie, registrazioni, profili e controllo parentale.</p>

<p align="center">
  <a href="https://github.com/MilFister/MilfTV/releases"><img alt="Ultima versione" src="https://img.shields.io/github/v/release/MilFister/MilfTV?include_prereleases&label=versione"></a>
  <img alt="Windows 10 e 11" src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?logo=windows">
  <img alt="Android 8.0 e successivi, Android TV" src="https://img.shields.io/badge/Android-8.0%2B%20%7C%20TV-3DDC84?logo=android">
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet">
  <a href="LICENSE"><img alt="Licenza: GPL-3.0-or-later" src="https://img.shields.io/badge/licenza-GPL--3.0--or--later-blue"></a>
</p>

<p align="center"><a href="README.md">English</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <a href="README.de.md">Deutsch</a> · <b>Italiano</b> · <a href="README.pt.md">Português</a></p>

> [!IMPORTANT]
> MilfTV è in **beta**: funziona, ma potresti ancora incontrare errori. Segnalali nella scheda [Issues](https://github.com/MilFister/MilfTV/issues).
>
> MilfTV è solo un lettore: non fornisce canali, film né serie. Usalo con il tuo abbonamento IPTV o con playlist che hai il diritto di guardare.

![Schermata iniziale di MilfTV](docs/screenshots/en/home.png)

## Sommario

- [Funzionalità](#funzionalità)
- [Schermate](#schermate)
- [Download e installazione](#download-e-installazione)
- [Primi passi](#primi-passi)
- [Android e Android TV](#android-e-android-tv)
- [Configurazione remota](#configurazione-remota)
- [Temi](#temi)
- [Aggiornamenti e canale beta](#aggiornamenti-e-canale-beta)
- [I tuoi dati e la tua privacy](#i-tuoi-dati-e-la-tua-privacy)
- [Scorciatoie da tastiera](#scorciatoie-da-tastiera)
- [Risoluzione dei problemi](#risoluzione-dei-problemi)
- [Compilare dal codice sorgente](#compilare-dal-codice-sorgente)
- [Note di rilascio](#note-di-rilascio)
- [Licenza](#licenza)

## Funzionalità

**Sorgenti IPTV**
- Account Xtream Codes, playlist M3U/M3U8 (link o file locale) e portali MAC/Stalker (beta).
- Ogni profilo ha le proprie sorgenti, private o condivise.

**TV in diretta**
- Canali per categoria con il programma in corso e il suo avanzamento, canali preferiti e visti di recente.
- Guida TV (XMLTV) a griglia, dalla tua sorgente o da un indirizzo a tua scelta, utilizzabile con il mouse, la tastiera e il telecomando.
- Diretta differita: metti in pausa, torna indietro e raggiungi la diretta.
- Ritorno al canale precedente (tasto Z o pulsante del lettore) e accesso diretto a un canale digitandone il numero.

**Film e serie**
- Griglie di locandine con categorie, ordinamento e filtro «già visti / non ancora visti / in corso».
- Schede con trama, cast, voto e trailer, arricchite da [TMDB](https://www.themoviedb.org) (chiave gratuita).
- Anteprima al passaggio del puntatore su una locandina, con trailer e regolazione del volume.
- Riprendi da dove avevi lasciato, episodio successivo automatico, stagione ed episodio in corso nella home, cronologia e La mia lista per ogni profilo.

**Lettore**
- Motore [mpv](https://mpv.io): decodifica hardware, sorgenti 4K e HDR, modalità immagine di alta qualità.
- Visualizzazione fluida alla frequenza dello schermo, con alternativa automatica sui PC che non la supportano.
- Tracce audio, sottotitoli, uscita audio, formato dell'immagine, velocità, volume fino al 150 %.
- Comandi che scompaiono quando il mouse resta fermo (ritardo regolabile), menu del clic destro, pannello di informazioni sulla riproduzione, scorciatoie da tastiera.
- Pulsanti Precedente e Successivo: canale vicino in diretta, episodio vicino in una serie, da una stagione all'altra.
- Mini lettore: continua a guardare in una finestra mobile e ridimensionabile mentre navighi.
- Trasmissione a un Chromecast, a un televisore Google TV o a una smart TV DLNA sulla stessa rete; MilfTV fa allora da telecomando.

**Registrazioni**
- Registrazione immediata e registrazioni programmate dalla guida TV, in TS, MKV o MP4 (TS su Android).
- Protezioni: spazio libero su disco, limite di registrazioni simultanee, dispositivo tenuto attivo, conferma prima di chiudere. Su Android, la registrazione continua con l'app in background o lo schermo spento.

**Profili e controllo parentale**
- Più profili con avatar, colore, password facoltativa e preferenze proprie.
- Profili bambini, codice parentale, categorie bloccate, blocco automatico delle categorie per adulti.

**Su tutti i tuoi dispositivi**
- Windows (x64 e ARM64), Android per telefoni e tablet, e Android TV da usare con il telecomando.
- Configurazione remota cifrata: sorgenti, profili, preferenze, cronologia, La mia lista e preferiti condivisi tra i tuoi dispositivi.

**E inoltre**
- 6 lingue: italiano, inglese, francese, spagnolo, tedesco, portoghese.
- Undici stili dell'interfaccia, un atelier per creare i tuoi temi e una home che componi con il trascinamento.
- Ricerca globale (Ctrl+F), aggiornamenti automatici su Windows (canali Stabile e Beta), backup e ripristino della configurazione, note di rilascio nell'app.

## Schermate

| | |
|---|---|
| ![Chi sta guardando?](docs/screenshots/en/profiles.png) **Profili** | ![Film con anteprima al passaggio](docs/screenshots/en/movies.png) **Film e anteprima al passaggio** |
| ![Scheda di una serie](docs/screenshots/en/series.png) **Scheda di una serie** | ![Lettore e informazioni sulla riproduzione](docs/screenshots/en/player.png) **Lettore e informazioni sulla riproduzione** |
| ![Mini lettore](docs/screenshots/en/mini.png) **Mini lettore** | ![Impostazioni](docs/screenshots/en/settings.png) **Impostazioni: aggiornamenti e backup** |

<sub>Le schermate mostrano l'interfaccia in inglese e un catalogo da un server di prova con titoli e locandine inventati. Immagine del trailer: *Big Buck Bunny* © Blender Foundation, CC BY 3.0.</sub>

## Download e installazione

Scarica l'ultima versione dalla pagina [Releases](https://github.com/MilFister/MilfTV/releases).

### Windows

| File | Che cos'è |
|---|---|
| `MilfTV.App-beta-Setup.exe` | **Programma di installazione (consigliato).** Installa MilfTV per il tuo account Windows, senza diritti di amministratore, con un collegamento nel menu Start e aggiornamenti automatici; il collegamento sul desktop viene proposto al primo avvio. |
| `MilfTV.App-beta-Portable.zip` | **Versione portatile.** Estraila dove vuoi ed esegui `MilfTV.exe`; non viene installato nulla. |
| `MilfTV.App-beta-arm64-Setup.exe` | **Programma di installazione per Windows su ARM** (PC ARM64, ad es. Snapdragon). Come sopra, in versione ARM64 nativa. |
| `MilfTV.App-beta-arm64-Portable.zip` | **Versione portatile per Windows su ARM.** |

**Requisiti**
- Windows 10 o 11, su un PC a 64 bit (Intel / AMD) o un PC Windows su ARM (ARM64).
- Una scheda grafica compatibile con Direct3D 11 e con il driver aggiornato.
- Il runtime WebView2 (incluso in Windows 10/11) per i trailer.

**Windows SmartScreen.** Il programma di installazione non è ancora firmato, quindi la prima volta Windows potrebbe mostrare «PC protetto da Windows». Fai clic su **Ulteriori informazioni**, poi su **Esegui comunque**.

**Disinstallazione** da Impostazioni di Windows › App. Profili, impostazioni e cronologia vengono conservati (vedi [I tuoi dati](#i-tuoi-dati-e-la-tua-privacy)).

### Android

| File | Che cos'è |
|---|---|
| `MilfTV-<version>-android.apk` | **Telefoni e tablet** con Android 8.0 o successivo (processore ARM a 64 bit). |
| `MilfTV-<version>-androidtv.apk` | **Televisori e box Android TV / Google TV** con Android 8.0 o successivo (ARM a 32 e 64 bit). Un'app a parte, pensata per il telecomando: si può installare accanto alla versione per telefono, con i propri dati. |

**Installazione.** MilfTV non è su Google Play: apri l'APK scaricato sul dispositivo e, quando Android lo chiede, consenti l'installazione da quella fonte (browser o gestore di file). Su un televisore, copia l'APK con una chiavetta USB e aprilo con un gestore di file, oppure installalo da un computer con `adb install`.

**Firma.** Gli APK sono firmati con la chiave del progetto; la sua impronta si trova in [SECURITY.md](SECURITY.md). Per aggiornare, installa il nuovo APK sopra il vecchio: i tuoi dati vengono conservati.

## Primi passi

1. **Crea il tuo profilo** al primo avvio (nome, avatar, password facoltativa).
2. **Aggiungi una sorgente**: un account Xtream Codes (server, nome utente, password), una playlist M3U (link o file) o un portale MAC.
3. **Facoltativo: aggiungi una chiave TMDB** in Impostazioni › Locandine e schede per ottenere locandine di qualità, trame, cast e trailer. La chiave è gratuita su [themoviedb.org](https://www.themoviedb.org/settings/api).
4. Esplora **TV in diretta**, la **Guida TV**, i **Film** e le **Serie**. Su Windows, fai clic destro sul video per audio, sottotitoli e altro.
5. **Più dispositivi?** Crea una [configurazione remota](#configurazione-remota) sul primo, poi aprila sugli altri: non c'è nulla da reinserire.

## Android e Android TV

Le versioni Android hanno lo stesso catalogo, lo stesso lettore (mpv), i profili, la guida TV, le registrazioni, la trasmissione e la configurazione remota della versione Windows. La versione per telefono ha un'interfaccia tattile con una barra di navigazione in basso; la versione TV è pensata per il telecomando.

**Con il telecomando (Android TV)**
- Le frecce scorrono il menu, le righe, le griglie, le schede e la guida; OK seleziona. In un campo di testo, OK apre la tastiera.
- Indietro chiude prima un menu, un pannello o i comandi del lettore, poi torna alla pagina precedente.
- Nel lettore, con i comandi nascosti: Sinistra torna indietro di 10 s, Destra avanza di 30 s, Su e Giù cambiano canale in diretta, OK mostra i comandi. I tasti numerici passano al canale con quel numero, e anche Riproduci/Pausa funziona. I tasti brano precedente / successivo, se il telecomando li ha, passano al canale o all'episodio precedente o successivo.

**Registrazioni su Android**
- I file vanno in `Android/data/io.github.milfister.milftv/files/Movies/MilfTV` (versione TV: `io.github.milfister.milftv.tv`) e si possono riprodurre dalla pagina Registrazioni.
- La registrazione continua con l'app in background o lo schermo spento, con la notifica «Registrazione in corso: …»: consenti le notifiche quando Android lo chiede (Android 13 e successivi).
- I file sono sempre in formato TS: il motore video di Android non può cambiare contenitore. I flussi HLS sono supportati se usano segmenti MPEG-TS, non cifrati o cifrati in AES-128; i flussi protetti da DRM, i segmenti fMP4 e i flussi con l'audio separato non si possono registrare (il messaggio di errore lo indica).
- La registrazione apre una seconda connessione verso il tuo fornitore: un abbonamento limitato a una sola connessione potrebbe rifiutarla mentre guardi un canale.

**Buono a sapersi**
- Per ora niente aggiornamenti automatici: installa il nuovo APK sopra il vecchio.
- La disinstallazione elimina i dati dell'app **e le registrazioni**: prima esporta un backup (Impostazioni › Dati e informazioni) e copia le tue registrazioni.

## Configurazione remota

La configurazione remota (Impostazioni › Dati e informazioni) condivide sorgenti IPTV, profili, preferenze, controllo parentale, cronologia, La mia lista e preferiti tra i tuoi PC, telefoni e televisori.

- **Dove conservarla:** una cartella locale o di rete (NAS, condivisione SMB) o una cartella sincronizzata da OneDrive, Google Drive o Dropbox (Windows); un server WebDAV (Nextcloud, Synology…), FTP/FTPS o SFTP con password o chiave privata (Windows e Android).
- **Cifrata end-to-end** con la password scelta alla creazione: non viene mai inviata, e l'archivio vede solo un file illeggibile. MilfTV la chiede a ogni apertura, una volta per dispositivo, oppure ogni 7 o 30 giorni, come preferisci.
- Ogni dispositivo tiene una copia locale, usata se l'archivio non risponde, e le modifiche fatte su più dispositivi vengono unite. Una vecchia copia rimessa nell'archivio viene rifiutata.
- Con SFTP, l'impronta della chiave del server viene mostrata al primo contatto: confrontala con quella del tuo server e conferma prima che la password venga inviata.

## Temi

- **Undici stili dell'interfaccia** (Impostazioni › Aspetto e lingua › Tema): ognuno cambia la posizione del menu, lo sfondo, i caratteri, gli effetti e la disposizione della home, in versione chiara e scura.
- **Atelier dei temi**: colori, caratteri, sfondo, effetti e menu, scheda per scheda, con anteprima in diretta; un foglio di stile simile al CSS regola ogni elemento, con il suo riferimento integrato.
- **Home su misura**: «Personalizza la home» permette di spostare, ridimensionare, aggiungere o rimuovere i suoi blocchi con il trascinamento.
- Esporta un tema in un file `.milftv-theme`, importa quelli degli altri e condividi i tuoi nella scheda [Issues](https://github.com/MilFister/MilfTV/issues/new/choose) (modello «Share a theme»).

## Aggiornamenti e canale beta

Su Windows, la versione installata cerca gli aggiornamenti su GitHub poco dopo l'avvio, poi ogni 12 ore. Una nuova versione viene scaricata in background e installata **alla chiusura di MilfTV**, quindi nulla viene mai interrotto. «Riavvia per installare», in Impostazioni › Dati e informazioni, lo fa subito.

- **Stabile** riceve le versioni collaudate; **Beta** riceve le novità prima, con più rischi di errori. Un'installazione beta resta su Beta per impostazione predefinita.
- Cambia canale in Impostazioni › Dati e informazioni › Canale degli aggiornamenti. Il passaggio a Beta crea prima un backup automatico della configurazione.
- Tornare a Stabile con una beta installata reinstalla l'ultima versione stabile, anche se più vecchia; profili e impostazioni vengono mantenuti.

Su Android, installa il nuovo APK sopra il vecchio (vedi [Android e Android TV](#android-e-android-tv)).

## I tuoi dati e la tua privacy

MilfTV **non ha account, pubblicità né telemetria**. Si collega solo:
- alle tue sorgenti IPTV e agli indirizzi della guida TV che indichi;
- a TMDB, se hai inserito una chiave (locandine, schede, ricerca dei trailer);
- a YouTube (modalità di privacy avanzata) per riprodurre i trailer;
- a GitHub, per cercare gli aggiornamenti (Windows);
- all'archivio della tua configurazione remota, se ne hai creata una;
- ai televisori e ai Chromecast della tua rete locale, quando apri il menu Trasmissione.

**Su Windows**

| Dati | Posizione |
|---|---|
| Profili, sorgenti, impostazioni | `%APPDATA%\MilfTV\settings.json` |
| Immagini dei profili | `%APPDATA%\MilfTV\avatars` |
| Cronologia, La mia lista, preferiti, elenco delle registrazioni, guida TV | `%LOCALAPPDATA%\MilfTV\milftv.db` |
| Cache di immagini e cataloghi, memoria della diretta differita | `%LOCALAPPDATA%\MilfTV\cache` |
| Backup automatici | `%LOCALAPPDATA%\MilfTV\backups` |
| Log | `%LOCALAPPDATA%\MilfTV\logs` |
| Applicazione installata | `%LOCALAPPDATA%\MilfTV.App` |
| Registrazioni | `Video\MilfTV` (modificabile) |

Le password delle sorgenti e la chiave TMDB sono cifrate con il tuo account Windows (DPAPI); le password dei profili e il codice parentale sono conservati solo come impronte.

**Su Android**, tutto è conservato nello spazio privato dell'app, fuori dalla portata delle altre app ed escluso dal backup nel cloud e dal trasferimento a un nuovo dispositivo (usa il backup di MilfTV o la configurazione remota). Le password sono cifrate con una chiave dell'Android Keystore legata al dispositivo.

Il controllo parentale tiene i bambini lontani dai contenuti per adulti e dalle impostazioni protette, ma chi usa la tua sessione di Windows può comunque modificare il file delle impostazioni. Per una vera separazione, dai a ogni bambino il proprio account Windows.

**Backup e ripristino** (Impostazioni › Dati e informazioni) salva profili, sorgenti, impostazioni, cronologia, La mia lista, preferiti ed elenco delle registrazioni in un file `.milftv-backup`. Video registrati, guida TV e cache non sono inclusi. Aggiungi una password al backup per ripristinare le password delle sorgenti su un altro dispositivo: in questo caso vengono cifrati anche gli indirizzi dei server.

## Scorciatoie da tastiera

| Tasto | Azione |
|---|---|
| Spazio | Riproduci / pausa |
| ← / → | Indietro di 10 s / avanti di 30 s (Ctrl: 1 min) |
| ↑ / ↓ | Canale precedente / successivo |
| Pag ↑ / Pag ↓ | Canale o episodio precedente / successivo |
| Z | Torna al canale che guardavi appena prima |
| 0 – 9 | Vai al canale con quel numero (in diretta) |
| Maiusc+↑ / Maiusc+↓, rotellina | Volume |
| F, doppio clic | Schermo intero |
| L | Torna alla diretta |
| C | Elenco dei canali |
| A | Audio e sottotitoli |
| R | Registra |
| M | Disattiva audio |
| I | Mini lettore |
| Esc | Esci dallo schermo intero, poi riduci al mini lettore |
| Ctrl+F | Cerca |

Nella guida TV: Su e Giù cambiano canale, Sinistra e Destra passano al programma precedente o successivo, Invio seleziona il programma e, premuto di nuovo, avvia il canale se è in onda. I tasti del telecomando sono descritti in [Android e Android TV](#android-e-android-tv).

## Risoluzione dei problemi

- **Audio ma niente immagine** (macchina virtuale, desktop remoto, driver molto vecchio): MilfTV ha bisogno dell'accelerazione grafica Direct3D 11. Aggiorna il driver della scheda grafica.
- **La finestra non compare**: al riavvio successivo MilfTV passa da solo alla modalità di visualizzazione compatibile. Puoi anche avviarlo con `MilfTV.exe --safe-mode`.
- **«Il certificato di sicurezza del server non è valido»**: il tuo fornitore usa un certificato HTTPS non valido. Se ti fidi, seleziona «Accetta un certificato non valido» nelle opzioni avanzate della sorgente; su una rete pubblica, la connessione a quel server potrebbe essere intercettata.
- **Un canale non parte**: verificalo in un altro lettore; MilfTV riconnette automaticamente le dirette fino a 5 volte in 2 minuti.
- **Android: «App non installata»**: è già installata una versione di MilfTV firmata con un'altra chiave (una versione di prova, ad esempio). Esporta un backup, disinstallala, poi installa il nuovo APK.
- **Android: la registrazione si ferma quando l'app passa in background**: consenti le notifiche di MilfTV e, se il tuo dispositivo ha una modalità di risparmio energetico aggressiva, escludi MilfTV dall'ottimizzazione della batteria.
- **Password da reinserire**: MilfTV ti avvisa quando non riesce a decifrare le password salvate (dati copiati da un altro dispositivo, chiave di cifratura reimpostata); inseriscile di nuovo in Impostazioni › Sorgenti IPTV.
- **Segnalare un problema dall'app**: Impostazioni › Dati e informazioni › Segnala un problema prepara una segnalazione già compilata su GitHub (serve un account GitHub) con le informazioni tecniche, e salva un log da allegare in cui indirizzi dei server, nomi dei profili e delle sorgenti e credenziali sono nascosti. Su Android TV, inquadra il codice QR con il telefono. Dopo una chiusura imprevista, MilfTV propone di segnalarla all'avvio successivo.
- **Log**: Impostazioni › Dati e informazioni › Apri la cartella dei log. Allega l'ultimo log alla segnalazione dopo averlo controllato: potrebbe contenere l'indirizzo del tuo server.

## Compilare dal codice sorgente

**Windows.** Requisiti: Windows, l'[SDK .NET 10](https://dotnet.microsoft.com/download) e il runtime WebView2.

1. Scarica una build di **libmpv** (`mpv-dev-x86_64-*.7z` da [shinchiro/mpv-winbuild-cmake](https://github.com/shinchiro/mpv-winbuild-cmake/releases)) e copia `libmpv-2.dll` in `native/`. Con circa 120 MB è troppo grande per il repository. `native/vulkan-1.dll` (loader Vulkan di Khronos) è già presente. Per la versione **ARM64** (PC Windows su ARM), metti la `libmpv-2.dll` di `mpv-dev-aarch64-*.7z` in `native/arm64/` (il suo loader Vulkan ARM64 è già presente) e avvia `release.ps1` con `-Arch arm64`: ha i propri canali di aggiornamento.
2. Compila ed esegui:

```powershell
dotnet build src/MilfTV -c Debug
```

3. Build di rilascio con il programma di installazione (Velopack, ripristinato tramite `dotnet tool restore`):

```powershell
.\build\release.ps1 -UpdateRepo https://github.com/MilFister/MilfTV -Version 1.0.0-beta.5 -Channel beta
```

`build\release.ps1` pubblica un eseguibile singolo, crea il programma di installazione, la versione portatile e i pacchetti di aggiornamento in `artifacts\releases`, allega le note di rilascio e può pubblicare su GitHub (`-Upload`, con `$env:GITHUB_TOKEN`) o firmare i file (`-SignParams`, `-AzureSignFile`). `build\changelog.ps1` rigenera i file `CHANGELOG` da `src/MilfTV/Assets/changelog.json`, mostrato anche dall'app.

**Android e Android TV.** Requisiti: l'SDK .NET 10 con il carico di lavoro Android (`dotnet workload install android`), l'SDK Android (API 36) e il JDK 17.

1. Scarica **libmpv-android** 1.1.0 (`libmpv-1.1.0.aar`, Maven Central `dev.jdtech.mpv:libmpv`) in `native/android/`.
2. Crea una sola volta la chiave di firma di rilascio: `build\new-android-key.ps1` chiede una password e salva la chiave in `%USERPROFILE%\.milftv-signing`, fuori dal repository. Conservane una copia: senza di essa, nessun aggiornamento potrà essere installato sopra un'installazione esistente. Senza chiave, l'APK viene firmato con la chiave di debug di Android (un avviso lo ricorda).
3. Compila gli APK (aggiungi `-p:AndroidSdkDirectory=…` e `-p:JavaSdkDirectory=…` se l'SDK e il JDK non sono nelle posizioni predefinite):

```powershell
dotnet publish src/MilfTV.Android -c Release
```

```powershell
dotnet publish src/MilfTV.AndroidTV -c Release
```

Il numero di versione interno di Android (versionCode) viene calcolato da `<Version>` in `src\AndroidRelease.props`, che configura anche la firma.

| Cartella | Contenuto |
|---|---|
| `src/MilfTV/Core` | Modelli, stato centrale, aggiornamenti, backup, configurazione remota (`RemoteConfig`), trasmissione (`Cast`) |
| `src/MilfTV/Providers` | Sorgenti Xtream, M3U e Stalker |
| `src/MilfTV/Epg` | Guida TV XMLTV |
| `src/MilfTV/Player` | Collegamento a libmpv e superficie video |
| `src/MilfTV/Recording` | Registrazioni |
| `src/MilfTV/Theming` | Temi, atelier dei temi, foglio di stile |
| `src/MilfTV/ViewModels`, `Views`, `Controls` | Interfaccia (Avalonia, MVVM) |
| `src/MilfTV/Assets/i18n` | Traduzioni (6 lingue) |
| `src/MilfTV.Android` | Versione Android: attività, servizi di sistema, interfaccia mobile; riusa il codice di `src/MilfTV` |
| `src/MilfTV.AndroidTV` | Versione Android TV: interfaccia per il telecomando, banner del launcher |

Realizzato con [Avalonia](https://avaloniaui.net), [mpv](https://mpv.io), [Velopack](https://velopack.io) e [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet).

## Note di rilascio

Vedi [CHANGELOG.it.md](CHANGELOG.it.md), disponibili anche nell'app (Impostazioni › Dati e informazioni › Note di rilascio).

## Licenza

MilfTV è software libero rilasciato sotto la [GNU General Public License](LICENSE), versione 3 o (a tua scelta) qualsiasi versione successiva (GPL-3.0-or-later). Include componenti di terze parti (libmpv, libmpv-android e FFmpeg, il loader Vulkan, Avalonia, SkiaSharp, SSH.NET…), elencati con le rispettive licenze in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

Questo prodotto usa l'API di TMDB ma non è approvato né certificato da TMDB.
