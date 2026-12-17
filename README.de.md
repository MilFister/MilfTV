<p align="center"><img src="docs/logo.png" width="96" alt="MilfTV-Logo"></p>

<h1 align="center">MilfTV</h1>

<p align="center">Ein moderner IPTV-Player für Windows, Android und Android TV: Live-TV mit Programmführer, Filme und Serien, Aufnahmen, Profile und Jugendschutz.</p>

<p align="center">
  <a href="https://github.com/MilFister/MilfTV/releases"><img alt="Neueste Version" src="https://img.shields.io/github/v/release/MilFister/MilfTV?include_prereleases&label=Version"></a>
  <img alt="Windows 10 und 11" src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?logo=windows">
  <img alt="Android 8.0 und neuer, Android TV" src="https://img.shields.io/badge/Android-8.0%2B%20%7C%20TV-3DDC84?logo=android">
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet">
  <a href="LICENSE"><img alt="Lizenz: GPL-3.0-or-later" src="https://img.shields.io/badge/Lizenz-GPL--3.0--or--later-blue"></a>
</p>

<p align="center"><a href="README.md">English</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <b>Deutsch</b> · <a href="README.it.md">Italiano</a> · <a href="README.pt.md">Português</a></p>

> [!IMPORTANT]
> MilfTV ist in der **Beta-Phase**: Es funktioniert, kann aber noch Fehler enthalten. Bitte melden Sie sie im Reiter [Issues](https://github.com/MilFister/MilfTV/issues).
>
> MilfTV ist nur ein Player: Es stellt keine Sender, Filme oder Serien bereit. Nutzen Sie es mit Ihrem eigenen IPTV-Abonnement oder mit Playlists, die Sie ansehen dürfen.

![Startseite von MilfTV](docs/screenshots/en/home.png)

## Inhalt

- [Funktionen](#funktionen)
- [Screenshots](#screenshots)
- [Download und Installation](#download-und-installation)
- [Erste Schritte](#erste-schritte)
- [Android und Android TV](#android-und-android-tv)
- [Entfernte Konfiguration](#entfernte-konfiguration)
- [Designs](#designs)
- [Updates und Beta-Kanal](#updates-und-beta-kanal)
- [Ihre Daten und Ihre Privatsphäre](#ihre-daten-und-ihre-privatsphäre)
- [Tastenkürzel](#tastenkürzel)
- [Fehlerbehebung](#fehlerbehebung)
- [Aus dem Quellcode erstellen](#aus-dem-quellcode-erstellen)
- [Versionshinweise](#versionshinweise)
- [Lizenz](#lizenz)

## Funktionen

**IPTV-Quellen**
- Xtream-Codes-Konten, M3U/M3U8-Playlists (Link oder lokale Datei) und MAC/Stalker-Portale (Beta).
- Jedes Profil hat eigene Quellen, privat oder geteilt.

**Live-TV**
- Sender nach Kategorien mit der laufenden Sendung und ihrem Fortschritt, Lieblingssender und zuletzt gesehene Sender.
- Programmführer (XMLTV) als Raster, von Ihrer Quelle oder von einer Adresse Ihrer Wahl, bedienbar mit Maus, Tastatur und Fernbedienung.
- Zeitversetztes Fernsehen: anhalten, zurückspulen und wieder zum Live-Bild.
- Zurück zum vorherigen Sender (Taste Z oder Schaltfläche im Player) und direkter Wechsel zu einem Sender durch Eintippen seiner Nummer.

**Filme und Serien**
- Poster-Raster mit Kategorien, Sortierung und dem Filter „gesehen / nicht gesehen / angefangen“.
- Detailseiten mit Inhalt, Besetzung, Bewertung und Trailer, ergänzt durch [TMDB](https://www.themoviedb.org) (kostenloser Schlüssel).
- Vorschau beim Darüberfahren über ein Poster, mit Trailer und Lautstärkeregler.
- Fortsetzen, wo Sie aufgehört haben, automatische nächste Folge, aktuelle Staffel und Folge auf der Startseite, Verlauf und Meine Liste für jedes Profil.

**Player**
- [mpv](https://mpv.io)-Engine: Hardware-Dekodierung, 4K- und HDR-Quellen, Modus für hohe Bildqualität.
- Flüssige Anzeige mit der Bildwiederholrate des Bildschirms, mit automatischem Ausweichmodus auf PCs, die sie nicht unterstützen.
- Tonspuren, Untertitel, Audioausgabe, Seitenverhältnis, Geschwindigkeit, Lautstärke bis 150 %.
- Bedienelemente, die sich ausblenden, sobald die Maus stillsteht (einstellbare Verzögerung), Rechtsklickmenü, Informationen zur Wiedergabe, Tastenkürzel.
- Schaltflächen „Zurück“ und „Weiter“: benachbarter Sender im Live-TV, benachbarte Folge einer Serie, auch über Staffelgrenzen hinweg.
- Mini-Player: Schauen Sie in einem schwebenden, größenveränderbaren Fenster weiter, während Sie navigieren.
- Übertragung auf einen Chromecast, einen Google-TV-Fernseher oder einen DLNA-Smart-TV im selben Netzwerk; MilfTV dient dann als Fernbedienung.

**Aufnahmen**
- Sofortaufnahme und geplante Aufnahmen aus dem Programmführer, in TS, MKV oder MP4 (unter Android TS).
- Schutzmechanismen: Speicherplatz, Begrenzung gleichzeitiger Aufnahmen, Gerät bleibt wach, Bestätigung vor dem Schließen. Unter Android läuft die Aufnahme weiter, wenn die App im Hintergrund oder der Bildschirm aus ist.

**Profile und Jugendschutz**
- Mehrere Profile mit Avatar, Farbe, optionalem Passwort und eigenen Einstellungen.
- Kinderprofile, Jugendschutz-PIN, gesperrte Kategorien, automatische Sperre von Erwachsenenkategorien.

**Auf all Ihren Geräten**
- Windows (x64 und ARM64), Android für Smartphones und Tablets sowie Android TV, bedient mit der Fernbedienung.
- Verschlüsselte entfernte Konfiguration: Quellen, Profile, Einstellungen, Verlauf, Meine Liste und Favoriten, geteilt zwischen Ihren Geräten.

**Außerdem**
- 6 Sprachen: Deutsch, Englisch, Französisch, Spanisch, Italienisch, Portugiesisch.
- Elf Oberflächenstile, ein Atelier zum Erstellen eigener Designs und eine Startseite, die Sie per Drag & Drop gestalten.
- Globale Suche (Strg+F), automatische Updates unter Windows (Kanäle Stabil und Beta), Sicherung und Wiederherstellung der Konfiguration, Versionshinweise in der App.

## Screenshots

| | |
|---|---|
| ![Wer schaut zu?](docs/screenshots/en/profiles.png) **Profile** | ![Filme mit Vorschau](docs/screenshots/en/movies.png) **Filme und Vorschau** |
| ![Serienseite](docs/screenshots/en/series.png) **Serienseite** | ![Player mit Wiedergabeinformationen](docs/screenshots/en/player.png) **Player und Wiedergabeinformationen** |
| ![Mini-Player](docs/screenshots/en/mini.png) **Mini-Player** | ![Einstellungen](docs/screenshots/en/settings.png) **Einstellungen: Updates und Sicherung** |

<sub>Die Screenshots zeigen die englische Oberfläche und einen Katalog von einem Testserver mit erfundenen Titeln und Postern. Trailerbild: *Big Buck Bunny* © Blender Foundation, CC BY 3.0.</sub>

## Download und Installation

Laden Sie die neueste Version auf der Seite [Releases](https://github.com/MilFister/MilfTV/releases) herunter.

### Windows

| Datei | Was es ist |
|---|---|
| `MilfTV.App-beta-Setup.exe` | **Installationsprogramm (empfohlen).** Installiert MilfTV für Ihr Windows-Konto, ohne Administratorrechte, mit einer Verknüpfung im Startmenü und automatischen Updates; eine Desktop-Verknüpfung wird beim ersten Start angeboten. |
| `MilfTV.App-beta-Portable.zip` | **Portable Version.** An beliebiger Stelle entpacken und `MilfTV.exe` starten; es wird nichts installiert. |
| `MilfTV.App-beta-arm64-Setup.exe` | **Installationsprogramm für Windows on ARM** (ARM64-PCs, z. B. Snapdragon). Wie oben, als native ARM64-Version. |
| `MilfTV.App-beta-arm64-Portable.zip` | **Portable Version für Windows on ARM.** |

**Voraussetzungen**
- Windows 10 oder 11, auf einem 64-Bit-PC (Intel / AMD) oder einem Windows-on-ARM-PC (ARM64).
- Eine Grafikkarte mit Direct3D 11 und aktuellem Treiber.
- Die WebView2-Laufzeit (in Windows 10/11 enthalten) für Trailer.

**Windows SmartScreen.** Das Installationsprogramm ist noch nicht signiert, daher zeigt Windows beim ersten Mal möglicherweise „Der Computer wurde durch Windows geschützt“. Klicken Sie auf **Weitere Informationen** und dann auf **Trotzdem ausführen**.

**Deinstallation** über Windows-Einstellungen › Apps. Ihre Profile, Einstellungen und Ihr Verlauf bleiben erhalten (siehe [Ihre Daten](#ihre-daten-und-ihre-privatsphäre)).

### Android

| Datei | Was es ist |
|---|---|
| `MilfTV-<version>-android.apk` | **Smartphones und Tablets** mit Android 8.0 oder neuer (64-Bit-ARM-Prozessor). |
| `MilfTV-<version>-androidtv.apk` | **Fernseher und Boxen mit Android TV / Google TV** mit Android 8.0 oder neuer (32- und 64-Bit-ARM). Eine eigene App, gestaltet für die Fernbedienung: Sie lässt sich neben der Smartphone-Version installieren, mit eigenen Daten. |

**Installation.** MilfTV ist nicht bei Google Play erhältlich: Öffnen Sie die heruntergeladene APK auf dem Gerät und erlauben Sie, wenn Android danach fragt, Installationen aus dieser Quelle (Browser oder Dateimanager). Auf einem Fernseher kopieren Sie die APK mit einem USB-Stick und öffnen sie mit einem Dateimanager, oder Sie installieren sie von einem Computer aus mit `adb install`.

**Signatur.** Die APKs sind mit dem Schlüssel des Projekts signiert; sein Fingerabdruck steht in [SECURITY.md](SECURITY.md). Zum Aktualisieren installieren Sie die neue APK über die alte: Ihre Daten bleiben erhalten.

## Erste Schritte

1. **Erstellen Sie Ihr Profil** beim ersten Start (Name, Avatar, optionales Passwort).
2. **Fügen Sie eine Quelle hinzu**: ein Xtream-Codes-Konto (Server, Benutzername, Passwort), eine M3U-Playlist (Link oder Datei) oder ein MAC-Portal.
3. **Optional: Fügen Sie einen TMDB-Schlüssel hinzu** unter Einstellungen › Poster und Details, um hochwertige Poster, Inhaltsangaben, Besetzung und Trailer zu erhalten. Der Schlüssel ist kostenlos auf [themoviedb.org](https://www.themoviedb.org/settings/api).
4. Entdecken Sie **Live-TV**, das **TV-Programm**, **Filme** und **Serien**. Unter Windows öffnet ein Rechtsklick auf das Video Ton, Untertitel und mehr.
5. **Mehrere Geräte?** Erstellen Sie auf dem ersten eine [entfernte Konfiguration](#entfernte-konfiguration) und öffnen Sie sie dann auf den anderen: Sie müssen nichts erneut eingeben.

## Android und Android TV

Die Android-Versionen bieten denselben Katalog, denselben Player (mpv), die Profile, den Programmführer, die Aufnahmen, die Übertragung und die entfernte Konfiguration wie die Windows-Version. Die Smartphone-Version hat eine Touch-Oberfläche mit einer Navigationsleiste am unteren Rand; die TV-Version ist für die Fernbedienung gestaltet.

**Mit der Fernbedienung (Android TV)**
- Die Pfeiltasten bewegen sich durch das Menü, die Reihen, Raster, Detailseiten und den Programmführer; OK wählt aus. In einem Textfeld öffnet OK die Tastatur.
- Zurück schließt zuerst ein Menü, einen Bereich oder die Bedienelemente des Players und kehrt dann zur vorherigen Seite zurück.
- Im Player bei ausgeblendeten Bedienelementen: Links springt 10 s zurück, Rechts 30 s vor, Hoch und Runter wechseln im Live-TV den Sender, OK zeigt die Bedienelemente. Die Zifferntasten schalten auf den Sender mit dieser Nummer, und Wiedergabe/Pause funktioniert ebenfalls. Die Tasten „Vorheriger / Nächster Titel“, sofern die Fernbedienung sie hat, wechseln zum vorherigen oder nächsten Sender bzw. zur vorherigen oder nächsten Folge.

**Aufnahmen unter Android**
- Die Dateien landen in `Android/data/io.github.milfister.milftv/files/Movies/MilfTV` (TV-Version: `io.github.milfister.milftv.tv`) und lassen sich auf der Seite Aufnahmen abspielen.
- Die Aufnahme läuft weiter, wenn die App im Hintergrund oder der Bildschirm aus ist, mit der Benachrichtigung „Aufnahme läuft: …“: Erlauben Sie Benachrichtigungen, wenn Android danach fragt (Android 13 und neuer).
- Die Dateien liegen immer im TS-Format vor: Die Video-Engine von Android kann den Container nicht wechseln. HLS-Streams werden unterstützt, wenn sie MPEG-TS-Segmente verwenden, unverschlüsselt oder mit AES-128 verschlüsselt; per DRM geschützte Streams, fMP4-Segmente und Streams mit separatem Ton lassen sich nicht aufnehmen (die Fehlermeldung weist darauf hin).
- Eine Aufnahme öffnet eine zweite Verbindung zu Ihrem Anbieter: Ein auf eine Verbindung begrenztes Abonnement kann sie ablehnen, während Sie einen Sender ansehen.

**Gut zu wissen**
- Noch keine automatischen Updates: Installieren Sie die neue APK über die alte.
- Beim Deinstallieren werden die Daten der App **und die Aufnahmen** gelöscht: Exportieren Sie vorher eine Sicherung (Einstellungen › Daten und Info) und kopieren Sie Ihre Aufnahmen.

## Entfernte Konfiguration

Die entfernte Konfiguration (Einstellungen › Daten und Info) teilt Ihre IPTV-Quellen, Profile, Einstellungen, den Jugendschutz, Ihren Verlauf, Meine Liste und Favoriten zwischen Ihren PCs, Smartphones und Fernsehern.

- **Speicherort:** ein lokaler oder Netzwerkordner (NAS, SMB-Freigabe) oder ein von OneDrive, Google Drive oder Dropbox synchronisierter Ordner (Windows); ein WebDAV-Server (Nextcloud, Synology…), FTP/FTPS oder SFTP mit Passwort oder privatem Schlüssel (Windows und Android).
- **Ende-zu-Ende verschlüsselt** mit dem Passwort, das Sie beim Erstellen wählen: Es wird nie übertragen, und der Speicher sieht nur eine unlesbare Datei. MilfTV fragt es bei jedem Start, einmal pro Gerät oder alle 7 bzw. 30 Tage ab, ganz nach Wunsch.
- Jedes Gerät behält eine lokale Kopie, die verwendet wird, wenn der Speicher nicht antwortet, und Änderungen auf mehreren Geräten werden zusammengeführt. Eine ältere, in den Speicher zurückgelegte Kopie wird abgelehnt.
- Bei SFTP wird beim ersten Kontakt der Fingerabdruck des Serverschlüssels angezeigt: Vergleichen Sie ihn mit dem Ihres Servers und bestätigen Sie, bevor das Passwort gesendet wird.

## Designs

- **Elf Oberflächenstile** (Einstellungen › Darstellung und Sprache › Design): Jeder ändert die Position des Menüs, den Hintergrund, die Schriften, die Effekte und das Layout der Startseite, in heller und dunkler Variante.
- **Design-Atelier**: Farben, Schriften, Hintergrundbild, Effekte und Menü, Tab für Tab, mit Live-Vorschau; ein CSS-ähnliches Stylesheet passt jedes Element an, mit eingebauter Referenz.
- **Startseite nach Maß**: Mit „Startseite anpassen“ verschieben Sie ihre Blöcke per Drag & Drop, ändern ihre Größe, fügen Blöcke hinzu oder entfernen sie.
- Exportieren Sie ein Design als `.milftv-theme`-Datei, importieren Sie Designs anderer und teilen Sie Ihre eigenen im Reiter [Issues](https://github.com/MilFister/MilfTV/issues/new/choose) (Vorlage „Share a theme“).

## Updates und Beta-Kanal

Unter Windows sucht die installierte Version kurz nach dem Start und dann alle 12 Stunden auf GitHub nach Updates. Eine neue Version wird im Hintergrund heruntergeladen und **beim Schließen von MilfTV** installiert, sodass nie etwas unterbrochen wird. „Zum Installieren neu starten“ unter Einstellungen › Daten und Info erledigt das sofort.

- **Stabil** erhält getestete Versionen; **Beta** erhält Neuheiten früher, mit höherem Fehlerrisiko. Eine Beta-Installation bleibt standardmäßig auf Beta.
- Ändern Sie den Kanal unter Einstellungen › Daten und Info › Update-Kanal. Beim Wechsel zu Beta wird zuerst automatisch eine Sicherung Ihrer Konfiguration erstellt.
- Die Rückkehr zu Stabil bei installierter Beta installiert die neueste stabile Version neu, auch wenn sie älter ist; Ihre Profile und Einstellungen bleiben erhalten.

Unter Android installieren Sie die neue APK über die alte (siehe [Android und Android TV](#android-und-android-tv)).

## Ihre Daten und Ihre Privatsphäre

MilfTV hat **kein Konto, keine Werbung und keine Telemetrie**. Es verbindet sich nur mit:
- Ihren IPTV-Quellen und den von Ihnen angegebenen Programmführer-Adressen;
- TMDB, wenn Sie einen Schlüssel eingegeben haben (Poster, Details, Trailersuche);
- YouTube (erweiterter Datenschutzmodus), um Trailer abzuspielen;
- GitHub, um nach Updates zu suchen (Windows);
- dem Speicher Ihrer entfernten Konfiguration, falls Sie eine erstellt haben;
- den Fernsehern und Chromecasts in Ihrem lokalen Netzwerk, wenn Sie das Menü Übertragung öffnen.

**Unter Windows**

| Daten | Speicherort |
|---|---|
| Profile, Quellen, Einstellungen | `%APPDATA%\MilfTV\settings.json` |
| Profilbilder | `%APPDATA%\MilfTV\avatars` |
| Verlauf, Meine Liste, Favoriten, Aufnahmeliste, Programmführer | `%LOCALAPPDATA%\MilfTV\milftv.db` |
| Bild- und Katalog-Cache, Puffer für zeitversetztes Fernsehen | `%LOCALAPPDATA%\MilfTV\cache` |
| Automatische Sicherungen | `%LOCALAPPDATA%\MilfTV\backups` |
| Protokolle | `%LOCALAPPDATA%\MilfTV\logs` |
| Installierte Anwendung | `%LOCALAPPDATA%\MilfTV.App` |
| Aufnahmen | `Videos\MilfTV` (einstellbar) |

Quellpasswörter und der TMDB-Schlüssel werden mit Ihrem Windows-Konto verschlüsselt (DPAPI); Profilpasswörter und die Jugendschutz-PIN werden nur als Hashwerte gespeichert.

**Unter Android** liegt alles im privaten Speicher der App, für andere Apps unzugänglich und von der Cloud-Sicherung sowie vom Umzug auf ein neues Gerät ausgeschlossen (nutzen Sie die Sicherung von MilfTV oder die entfernte Konfiguration). Passwörter werden mit einem Schlüssel aus dem Android-Keystore verschlüsselt, der an das Gerät gebunden ist.

Der Jugendschutz hält Kinder von Erwachseneninhalten und geschützten Einstellungen fern, doch wer Ihre Windows-Sitzung nutzt, kann die Einstellungsdatei trotzdem bearbeiten. Für eine echte Trennung geben Sie jedem Kind ein eigenes Windows-Konto.

**Sicherung und Wiederherstellung** (Einstellungen › Daten und Info) speichert Ihre Profile, Quellen, Einstellungen, Ihren Verlauf, Meine Liste, Favoriten und die Aufnahmeliste in einer `.milftv-backup`-Datei. Aufgenommene Videos, der Programmführer und Caches sind nicht enthalten. Vergeben Sie ein Passwort für die Sicherung, um Quellpasswörter auf einem anderen Gerät wiederherzustellen: Die Serveradressen werden dann ebenfalls verschlüsselt.

## Tastenkürzel

| Taste | Aktion |
|---|---|
| Leertaste | Wiedergabe / Pause |
| ← / → | 10 s zurück / 30 s vor (Strg: 1 min) |
| ↑ / ↓ | Vorheriger / nächster Sender |
| Bild ↑ / Bild ↓ | Vorheriger / nächster Sender oder Folge |
| Z | Zurück zum Sender, den Sie direkt davor gesehen haben |
| 0 – 9 | Zum Sender mit dieser Nummer (Live-TV) |
| Umschalt+↑ / Umschalt+↓, Mausrad | Lautstärke |
| F, Doppelklick | Vollbild |
| L | Zurück zum Live-Bild |
| C | Senderliste |
| A | Ton und Untertitel |
| R | Aufnehmen |
| M | Stumm |
| I | Mini-Player |
| Esc | Vollbild verlassen, dann zum Mini-Player verkleinern |
| Strg+F | Suchen |

Im Programmführer: Hoch und Runter wechseln den Sender, Links und Rechts springen zur vorherigen oder nächsten Sendung, die Eingabetaste wählt die Sendung aus und startet beim zweiten Drücken den Sender, wenn sie gerade läuft. Die Tasten der Fernbedienung sind unter [Android und Android TV](#android-und-android-tv) beschrieben.

## Fehlerbehebung

- **Ton, aber kein Bild** (virtuelle Maschine, Remotedesktop, sehr alter Treiber): MilfTV benötigt Direct3D-11-Grafikbeschleunigung. Aktualisieren Sie Ihren Grafiktreiber.
- **Das Fenster erscheint nicht**: MilfTV wechselt beim nächsten Start von selbst in den kompatiblen Anzeigemodus. Sie können es auch mit `MilfTV.exe --safe-mode` starten.
- **„Das Sicherheitszertifikat des Servers ist ungültig“**: Ihr Anbieter verwendet ein ungültiges HTTPS-Zertifikat. Wenn Sie ihm vertrauen, aktivieren Sie „Ungültiges Zertifikat akzeptieren“ in den erweiterten Optionen der Quelle; in einem öffentlichen Netzwerk könnte die Verbindung zu diesem Server dann abgefangen werden.
- **Ein Sender spielt nicht ab**: Prüfen Sie ihn in einem anderen Player; MilfTV verbindet Live-Streams automatisch bis zu 5-mal in 2 Minuten neu.
- **Android: „App nicht installiert“**: Eine mit einem anderen Schlüssel signierte Version von MilfTV ist bereits installiert (zum Beispiel ein Test-Build). Exportieren Sie eine Sicherung, deinstallieren Sie diese Version und installieren Sie dann die neue APK.
- **Android: Die Aufnahme stoppt, wenn die App in den Hintergrund wechselt**: Erlauben Sie die Benachrichtigungen von MilfTV und nehmen Sie MilfTV von der Akkuoptimierung aus, falls Ihr Gerät einen aggressiven Energiesparmodus hat.
- **Passwörter müssen neu eingegeben werden**: MilfTV weist Sie darauf hin, wenn gespeicherte Passwörter nicht entschlüsselt werden können (von einem anderen Gerät kopierte Daten, zurückgesetzter Verschlüsselungsschlüssel); geben Sie sie unter Einstellungen › IPTV-Quellen erneut ein.
- **Problem in der App melden**: Einstellungen › Daten und Info › Problem melden bereitet eine vorausgefüllte Meldung auf GitHub vor (GitHub-Konto nötig), mit den technischen Informationen, und speichert ein Protokoll zum Anhängen, in dem Serveradressen, Profil- und Quellennamen sowie Zugangsdaten unkenntlich gemacht sind. Unter Android TV scannen Sie den QR-Code mit Ihrem Smartphone. Nach einem Absturz bietet MilfTV beim nächsten Start an, ihn zu melden.
- **Protokolle**: Einstellungen › Daten und Info › Protokollordner öffnen. Hängen Sie das neueste Protokoll nach einem kurzen Blick an Ihre Fehlermeldung an: Es kann die Adresse Ihres Servers enthalten.

## Aus dem Quellcode erstellen

**Windows.** Voraussetzungen: Windows, das [.NET 10 SDK](https://dotnet.microsoft.com/download) und die WebView2-Laufzeit.

1. Laden Sie einen **libmpv**-Build herunter (`mpv-dev-x86_64-*.7z` von [shinchiro/mpv-winbuild-cmake](https://github.com/shinchiro/mpv-winbuild-cmake/releases)) und kopieren Sie `libmpv-2.dll` nach `native/`. Mit rund 120 MB ist sie zu groß für das Repository. `native/vulkan-1.dll` (Vulkan-Loader von Khronos) ist bereits enthalten. Für die **ARM64**-Version (Windows-on-ARM-PCs) legen Sie die `libmpv-2.dll` aus `mpv-dev-aarch64-*.7z` nach `native/arm64/` (ihr ARM64-Vulkan-Loader ist bereits enthalten) und starten `release.ps1` mit `-Arch arm64`: Sie hat eigene Update-Kanäle.
2. Erstellen und starten:

```powershell
dotnet build src/MilfTV -c Debug
```

3. Release-Build mit Installationsprogramm (Velopack, wiederhergestellt über `dotnet tool restore`):

```powershell
.\build\release.ps1 -UpdateRepo https://github.com/MilFister/MilfTV -Version 1.0.0-beta.4 -Channel beta
```

`build\release.ps1` veröffentlicht eine einzelne ausführbare Datei, erstellt das Installationsprogramm, die portable Version und die Update-Pakete in `artifacts\releases`, fügt die Versionshinweise bei und kann auf GitHub veröffentlichen (`-Upload`, mit `$env:GITHUB_TOKEN`) oder die Dateien signieren (`-SignParams`, `-AzureSignFile`). `build\changelog.ps1` erzeugt die `CHANGELOG`-Dateien aus `src/MilfTV/Assets/changelog.json`, das auch die App anzeigt.

**Android und Android TV.** Voraussetzungen: das .NET 10 SDK mit dem Android-Workload (`dotnet workload install android`), das Android SDK (API 36) und JDK 17.

1. Laden Sie **libmpv-android** 1.1.0 (`libmpv-1.1.0.aar`, Maven Central `dev.jdtech.mpv:libmpv`) nach `native/android/` herunter.
2. Erstellen Sie einmalig den Signaturschlüssel für Releases: `build\new-android-key.ps1` fragt nach einem Passwort und legt den Schlüssel in `%USERPROFILE%\.milftv-signing` ab, außerhalb des Repositorys. Bewahren Sie eine Kopie davon auf: Ohne ihn lässt sich kein Update über eine bestehende Installation installieren. Ohne Schlüssel wird die APK mit dem Debug-Schlüssel von Android signiert (eine Warnung erinnert daran).
3. Erstellen Sie die APKs (fügen Sie `-p:AndroidSdkDirectory=…` und `-p:JavaSdkDirectory=…` hinzu, wenn SDK und JDK nicht an ihrem Standardort liegen):

```powershell
dotnet publish src/MilfTV.Android -c Release
```

```powershell
dotnet publish src/MilfTV.AndroidTV -c Release
```

Die interne Versionsnummer von Android (versionCode) wird aus `<Version>` in `src\AndroidRelease.props` berechnet; dort wird auch die Signierung eingerichtet.

| Ordner | Inhalt |
|---|---|
| `src/MilfTV/Core` | Modelle, zentraler Zustand, Updates, Sicherung, entfernte Konfiguration (`RemoteConfig`), Übertragung (`Cast`) |
| `src/MilfTV/Providers` | Quellen Xtream, M3U und Stalker |
| `src/MilfTV/Epg` | XMLTV-Programmführer |
| `src/MilfTV/Player` | libmpv-Anbindung und Videofläche |
| `src/MilfTV/Recording` | Aufnahmen |
| `src/MilfTV/Theming` | Designs, Design-Atelier, Stylesheet |
| `src/MilfTV/ViewModels`, `Views`, `Controls` | Oberfläche (Avalonia, MVVM) |
| `src/MilfTV/Assets/i18n` | Übersetzungen (6 Sprachen) |
| `src/MilfTV.Android` | Android-Version: Activity, Systemdienste, mobile Oberfläche; nutzt den Code von `src/MilfTV` |
| `src/MilfTV.AndroidTV` | Android-TV-Version: Oberfläche für die Fernbedienung, Banner für den Startbildschirm |

Erstellt mit [Avalonia](https://avaloniaui.net), [mpv](https://mpv.io), [Velopack](https://velopack.io) und [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet).

## Versionshinweise

Siehe [CHANGELOG.de.md](CHANGELOG.de.md), auch in der App verfügbar (Einstellungen › Daten und Info › Versionshinweise).

## Lizenz

MilfTV ist freie Software unter der [GNU General Public License](LICENSE), Version 3 oder (nach Ihrer Wahl) jeder späteren Version (GPL-3.0-or-later). Es enthält Komponenten von Drittanbietern (libmpv, libmpv-android und FFmpeg, den Vulkan-Loader, Avalonia, SkiaSharp, SSH.NET…), die mit ihren Lizenzen in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) aufgeführt sind.

Dieses Produkt verwendet die TMDB-API, wird aber von TMDB weder unterstützt noch zertifiziert.
