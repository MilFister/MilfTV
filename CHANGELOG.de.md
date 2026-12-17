# MilfTV - Versionshinweise

[English](CHANGELOG.md) | [Français](CHANGELOG.fr.md) | [Español](CHANGELOG.es.md) | [Deutsch](CHANGELOG.de.md) | [Italiano](CHANGELOG.it.md) | [Português](CHANGELOG.pt.md)

Alle wichtigen Änderungen an MilfTV, die neueste zuerst.

## 1.0.0-beta.5

*Veröffentlicht am 2026-12-17*

Schaltflächen „Zurück“ und „Weiter“ im Player: Sender im Live-TV oder Folge einer Serie wechseln, auch von einer Staffel zur nächsten.

### Neu

- Schaltflächen „Zurück“ und „Weiter“ im Player, links und rechts von Zurückspulen / Vorspulen: im Live-TV wechseln sie zum benachbarten Sender der aktuellen Liste, in einer Serie zur benachbarten Folge, auch am Anfang oder Ende einer Staffel. Tastenkürzel: Bild ↑ / Bild ↓ sowie die Tasten „Vorheriger / Nächster Titel“ von Multimedia-Tastaturen und Fernbedienungen.

### Änderungen

- Am Ende der letzten Folge einer Staffel wird als nächste Folge die erste der folgenden Staffel angeboten.
- Die Schaltfläche, die zum zuvor gesehenen Sender zurückkehrt (Taste Z), heißt jetzt „Zuletzt gesehener Sender“, damit sie nicht mit den neuen Schaltflächen verwechselt wird.

## 1.0.0-beta.4

*Veröffentlicht am 2026-12-05*

Melden Sie ein Problem oder schlagen Sie eine Idee direkt in der App vor: Ein Formular bereitet die Meldung auf GitHub vor, mit den technischen Informationen und einem Protokoll, in dem Ihre Adressen und Zugangsdaten unkenntlich gemacht sind; unter Android TV ein QR-Code zum Scannen mit dem Smartphone.

### Neu

- Problem melden und Idee vorschlagen (Einstellungen › Daten und Info): Titel, Beschreibung und technische Informationen (Version, System, Gerät, Videoeinstellungen, Quellentypen, niemals Adressen oder Zugangsdaten), die vor dem Senden angezeigt werden. „Auf GitHub öffnen“ öffnet die vorausgefüllte Meldung im Browser: Sie müssen sich nur anmelden und absenden.
- Protokoll zum Anhängen: „Protokoll speichern“ erstellt eine Kopie vom Ende des Protokolls, in der Serveradressen, IP- und MAC-Adressen, E-Mail-Adressen, Profil- und Quellennamen sowie Zugangsdaten unkenntlich gemacht sind. Das funktioniert auch unter Android, wo das Protokoll bisher nicht erreichbar war.
- Android TV und Geräte ohne Browser: Ein QR-Code öffnet die vorausgefüllte Meldung auf Ihrem Smartphone. Auf dem Bildschirm „Wiedergabe nicht möglich“ übernimmt die Schaltfläche Melden die Art des Inhalts und die Fehlermeldung; und wurde MilfTV wegen eines Fehlers beendet, bietet eine Benachrichtigung beim nächsten Start an, ihn zu melden.

### Änderungen

- Die kostenlose Playlist „TV gratuite France“ wird Profilen ohne Quelle nicht mehr automatisch hinzugefügt: MilfTV ist nur ein Player und stellt keine Sender bereit. Ein Profil ohne Quelle öffnet den Willkommensbildschirm, der anbietet, eine Quelle hinzuzufügen. Profile, die diese Playlist bereits haben, behalten sie: Löschen Sie sie unter Einstellungen › IPTV-Quellen, wenn Sie sie nicht verwenden.
- Lizenz präzisiert: MilfTV steht unter der GPL, Version 3 oder jeder späteren Version (GPL-3.0-or-later). Die Lizenzhinweise nennen jetzt die genauen Versionen von libmpv unter Windows und Android und wo ihr Quellcode zu finden ist. Der vollständige Quellcode von libmpv für Windows liegt dieser Version bei.

### Korrekturen

- Eine fertig geschaute Serie verschwindet aus „Ihre angefangenen Serien“ auf der Startseite, sobald ihre letzte Folge endet, auch wenn sie von der Startseite aus gestartet wurde; bisher musste man ihre Seite öffnen und MilfTV neu starten. Ebenso wird eine auf ihrer Seite als gesehen (oder wieder angefangen) markierte Serie sofort auf der Startseite aktualisiert.

## 1.0.0-beta.3

*Veröffentlicht am 2026-11-29*

Entfernte Konfiguration: Teilen Sie Ihre Quellen, Profile, Ihren Verlauf und Ihre Listen zwischen Ihren Geräten, mit einem Passwort verschlüsselt. Komplette Designs und ein Design-Atelier: Menü, Hintergrund, Schriften, Effekte, Stylesheet und eine Startseite, die Sie per Drag & Drop gestalten. Außerdem: MilfTV für Android, auf Smartphones, Tablets und Fernsehern (Android TV, mit der Fernbedienung bedienbar), Übertragung auf Chromecast oder DLNA-Fernseher, Staffel und Folge Ihrer Serien auf der Startseite und ein Link zum Quellcode auf GitHub.

### Neu

- Entfernte Konfiguration (Einstellungen › Daten und Info): Teilen Sie Ihre IPTV-Quellen, Profile, Einstellungen, den Jugendschutz, Ihren Verlauf, Meine Liste und Favoriten zwischen Ihren Geräten. Sie liegt, wo Sie möchten: in einem lokalen oder Netzwerkordner (NAS, SMB-Freigabe, eingebundenes NFS), einem von OneDrive, Google Drive oder Dropbox synchronisierten Ordner, auf einem WebDAV-Server (Nextcloud, Synology…) oder per FTP/FTPS bzw. SFTP (Passwort oder privater Schlüssel).
- Ende-zu-Ende verschlüsselt mit einem Passwort, das Sie beim Erstellen wählen und das bei jedem Start von MilfTV, einmal pro Gerät oder alle 7 bzw. 30 Tage abgefragt wird, ganz nach Wunsch. Jedes Gerät behält eine lokale Kopie, die verwendet wird, wenn der Speicher nicht antwortet, und Änderungen auf mehreren Geräten werden zusammengeführt.
- Übertragung auf den Fernseher: Im Player sendet die Schaltfläche Übertragen den Sender, Film oder die Folge an einen Chromecast, einen Google-TV-Fernseher oder einen DLNA-Smart-TV (Samsung, LG, Sony, Philips…) im selben Netzwerk. MilfTV dient dann als Fernbedienung: Wiedergabe, Pause, Spulen, Lautstärke und Fortsetzen an der letzten Stelle. Solange übertragen wird, läuft alles, was Sie starten, auf dem Fernseher. Unter Windows und Android.
- Android-Version für Smartphones und Tablets (Android 8.0 oder neuer): derselbe Katalog, derselbe Player, Profile, TV-Programm, Aufnahmen, Übertragung und entfernte Konfiguration wie unter Windows, in einer Touch-Oberfläche mit Navigationsleiste unten. Videos laufen im Querformat im Vollbild, Passwörter werden mit dem Android-Keystore verschlüsselt, und Sicherung und Wiederherstellung nutzen die Dateiauswahl des Systems. Die APK wird von der Releases-Seite des Projekts installiert.
- Android-TV-Version: eine eigene App für die Fernbedienung, die neben der Smartphone-Version mit eigenen Daten installiert wird. Sie erscheint in der App-Leiste des Fernsehers; das Seitenmenü klappt auf, wenn man zu ihm zurückkehrt, das ausgewählte Element ist deutlich hervorgehoben, und die Pfeiltasten bewegen sich durch Reihen, Raster, Detailseiten und den Programmführer. Im Player bei ausgeblendeten Bedienelementen: Links springt 10 s zurück, Rechts 30 s vor, Hoch und Runter wechseln den Live-Sender, OK zeigt die Bedienelemente; Zurück schließt zuerst Bereiche und Bedienelemente, dann den Player. Quelle und Profil wählen Sie in einem für die Fernbedienung gestalteten Fenster.
- Programmführer mit Tastatur und Fernbedienung: Hoch und Runter wechseln den Sender, Links und Rechts springen zur vorherigen oder nächsten Sendung, Enter wählt die Sendung aus und startet beim zweiten Drücken den Sender, wenn sie gerade läuft.
- Elf Oberflächenstile (Einstellungen › Darstellung und Sprache › Design): Kino, Glas, Sternbild, Horizont, Neon, Elektrisch, Zitrus, Studio, Mosaik, Retro und Papier. Jeder ändert weit mehr als die Farben: Position des Menüs (links, nur Symbole oder oben), Verlaufshintergrund, Schriften, Effekte beim Überfahren der Poster und das Layout der Startseite. Einige orientieren sich am allgemeinen Look der großen Videoplattformen, mit eigenen Namen und Farben; Mosaik, Retro und Papier zeigen, was ein Design sonst noch kann.
- Design-Atelier: Erstellen Sie ein komplettes Design, Tab für Tab – Farben der dunklen und hellen Variante, Schriften und Größe der Oberfläche, Hintergrund (Verlauf oder eingebettetes Bild, abgedunkelt und weichgezeichnet), Effekte (Überfahren, Schatten, Animationen), Menü (Position, Reihenfolge, Namen, ausgeblendete Einträge) – mit Live-Vorschau in der ganzen App. Für Fortgeschrittene passt ein CSS-ähnliches Stylesheet jedes Element an (Poster, Banner, Schaltflächen, Menü…), mit eingebauter Referenz, Beispielen zum Einfügen und zeilenweise gemeldeten Fehlern. Exportieren Sie das Design als .milftv-theme-Datei, importieren Sie Designs anderer und teilen Sie Ihre Werke auf der GitHub-Seite von MilfTV.
- Startseite nach Maß: „Startseite anpassen“ verwandelt die Startseite in ein Raster aus Blöcken, die Sie per Drag & Drop verschieben, mit der Maus oder dem Finger. Ordnen Sie Blöcke nebeneinander an und stellen Sie ihre Breite ein, fügen Sie Blöcke hinzu oder entfernen Sie sie (Highlight, Weiterschauen, laufende Serien, Meine Liste, Vorschläge, Lieblings- oder zuletzt gesehene Sender, Neuheiten, Verknüpfungen…) und wählen Sie für jeden Titel, Kacheln (Poster, breit oder klein), Größe und Anordnung (Reihe oder Raster). Das Layout wird im Design gespeichert und reist mit ihm.
- Laufende Serien: Die Startseite zeigt, wo Sie stehen – „S2 · F5“ auf dem Poster, „Staffel 2 · Folge 5“ darunter, mit der Restzeit oder „Folge beendet“ – unter Weiterschauen ebenso wie unter Ihre laufenden Serien.
- Sanfter Themenwechsel: Der Wechsel zwischen dunklem und hellem Thema sowie der Wechsel des Farbthemas werden jetzt überblendet statt abrupt umgeschaltet. Keine Überblendung, wenn die Animationseffekte in Windows ausgeschaltet sind.
- Link zum Quellcode von MilfTV auf GitHub unter Einstellungen › Daten und Info.
- Gesehen auf einen Blick: Auf den Detailseiten wird das Häkchenfeld eines gesehenen Films grün, ebenso die Schaltflächen einer als gesehen markierten Serie, Staffel oder Folge. Bei einem grünen Design (Smaragd …) ist es genau dessen Grün.
- Vorheriger Sender und Sendernummer: Die Taste Z (oder die neue Schaltfläche im Player) führt zum zuletzt geschauten Sender zurück, und eine mit Tastatur oder Fernbedienung eingegebene Nummer schaltet auf diesen Sender um („Kein Sender Nr. 99“, wenn es ihn nicht gibt).
- Filme und Serien: neuer Filter „Angefangen“ neben „Bereits gesehen“ und „Noch nicht gesehen“, um wiederzufinden, was Sie begonnen, aber nicht beendet haben.
- Android: Auch HLS-Streams lassen sich aufnehmen, aus dem Player oder dem TV-Programm, auch mit AES-128 verschlüsselte, in der unter Einstellungen › Aufnahmen gewählten Qualität. DRM-geschützte Streams, fMP4-Segmente und Streams mit separatem Ton gehen nicht: Eine Meldung erklärt das.

### Korrekturen

- Deutlich flüssigere Navigation, besonders bei großen Katalogen: Bereits geöffnete Seiten (Startseite, Filme, Serien, Live-TV, TV-Programm, Einstellungen) erscheinen sofort wieder, statt neu aufgebaut zu werden, Poster sind etwa fünfmal leichter, die Reihen der Startseite erzeugen nur die sichtbaren Vorschaubilder, das Scrollen im Film- und Serienraster ruckelt nicht mehr, und die Suche in einer Liste wartet, bis Sie mit dem Tippen fertig sind. Unter Windows ist der Programmcode jetzt vorkompiliert: Das Fenster ist beim Start doppelt so schnell bereit.
- Unter den Postern in Reihen (Startseite, Detailseiten) wird die letzte Textzeile – Jahr, Staffel und Folge, Restzeit – nicht mehr abgeschnitten.
- Das Fenster lässt sich an jeder freien Stelle der oberen Leiste verschieben, nicht mehr nur am Logo, wie während der Wiedergabe; ein Doppelklick maximiert es oder stellt es wieder her.
- Android: Der Zurück-Pfeil des Players schließt das Video. Bisher blieb es ohne Bedienelemente eingefroren auf dem Bildschirm, und die App musste zwangsweise beendet werden.
- Player: Die obere und untere Leiste und der Mauszeiger blenden sich zuverlässig aus, sobald die Maus stillsteht, im Vollbild wie im Fenster (sie konnten während der ganzen Wiedergabe sichtbar bleiben). Die Zeit lässt sich unter Einstellungen › Wiedergabe und Video festlegen (Standard 3 s); solange der Zeiger auf einer Schaltfläche liegt, bleiben sie sichtbar.
- Android: Sicherung und Wiederherstellung funktionieren (die Dateiauswahl bewirkte nichts), ebenso die Auswahl einer M3U-Playlist auf dem Gerät; Aufnahmen lassen sich abspielen.
- Android TV: Während der Wiedergabe schließt die Zurück-Taste nicht mehr gleichzeitig Video und Seite. Auf Smartphone und Fernseher pausiert die Rückkehr zum Startbildschirm des Systems die Wiedergabe immer, auch während des Ladens.
- Sicherheit: Das Zertifikat von https-Streams wird unter Windows und Android geprüft (eine Quelle, die ungültige Zertifikate akzeptieren soll, behält diese Wahl). Eine manipulierte Sicherung oder entfernte Konfiguration kann keine Netzwerkfreigabe mehr kontaktieren lassen, keine Datei löschen und die App nicht mit einem fehlerhaften Design abstürzen lassen.
- Programmführer mit Tastatur und Fernbedienung: kein Fehler mehr nach dem Wechsel von Kategorie oder Tag. Verlassene Seiten geben ihre Ressourcen frei: weniger Arbeit im Hintergrund nach einigem Hin und Her.
- Entfernte Konfiguration: Eine ältere, in den Speicher zurückgelegte Kopie wird abgelehnt (sie hätte die alte Kinderschutz-PIN und die alten Profile zurückgebracht), und die Datei kann die Passwortregel nicht mehr lockern. Verlauf, Meine Liste und Favoriten von einem anderen Gerät erscheinen sofort, ohne Neustart.
- Player, Startseite und Aufnahmen: Nach schnellem Senderwechsel wird die Sendung des gerade geschauten Senders angezeigt; die Startseite aktualisiert sich, ohne alles neu aufzubauen (flüssiger); „Abbrechen“ stoppt eine im Player gestartete Aufnahme, und ein Abbruch gilt nicht mehr als Fehler.
- Android: Aufnahmen laufen weiter, wenn die App im Hintergrund oder der Bildschirm aus ist (Benachrichtigung „Aufnahme läuft“), und die Aufnahme aus dem Player schreibt endlich eine Datei (MPEG-TS- und HLS-Streams). Das Video pausiert bei einem Anruf, wenn eine andere App den Ton übernimmt oder der Kopfhörer abgezogen wird. Zurück schließt zuerst ein geöffnetes Menü, und zeitversetztes Fernsehen nutzt die volle eingestellte Dauer.
- Android: kompatibel mit Android-16-Geräten, die 16-KB-Speicherseiten verwenden (aktualisierte Zeichenbibliothek, wie von Google Play verlangt).
- Sicherheit, Fortsetzung: Bei SFTP wird der Fingerabdruck des Serverschlüssels beim ersten Kontakt angezeigt und muss bestätigt werden, bevor das Passwort gesendet wird; bei passivem FTP verbindet sich MilfTV nur mit der Adresse des Servers; die Fernsehersuche ignoriert Antworten, die auf ein anderes Gerät oder eine Adresse außerhalb des lokalen Netzes verweisen; eine passwortgeschützte Sicherung verschlüsselt auch die Serveradressen; ein übergroßes Hintergrund- oder Avatarbild wird abgelehnt.
- Android: Wenn gespeicherte Passwörter nicht mehr entschlüsselt werden können (Daten von einem anderen Gerät kopiert, Schlüssel zurückgesetzt), weist MilfTV darauf hin, damit Sie sie neu eingeben; die App-Daten sind von der Google-Sicherung und der Übertragung auf ein neues Gerät ausgenommen, wo sie unlesbar wären; „Lizenzen der Komponenten“ öffnet sich unter Einstellungen › Daten und Info; der unter Android unbrauchbare Speicher „Ordner“ der entfernten Konfiguration wird nicht mehr angeboten.
- Player und Übertragung: Wird das Video am Fernseher gestoppt, verschwindet die Übertragungsleiste und die Position wird gespeichert (als gesehen nur kurz vor dem Ende); „Schaust du noch?“ bleibt beim Öffnen eines anderen Videos nicht mehr stehen; auf Englisch folgen Datumsangaben der englischen Reihenfolge (Monday, March 3).

## 1.0.0-beta.2

*Veröffentlicht am 2026-11-24*

Sicherheitsupdate nach einer vollständigen Prüfung der Anwendung, mit Neuerungen: Medieninformationen auf Detailseiten und in Vorschauen, Programmübersicht beim Überfahren der Sender, ganze Staffel oder Serie auf einmal als gesehen markieren, Desktop-Verknüpfung nach Wahl und eine native Version für Windows-on-ARM-PCs. Es wird allen empfohlen.

### Neu

- Bleiben Sie in der Senderliste des Players kurz mit der Maus auf einem Sender, um seine Übersicht zu sehen: die laufende Sendung (Uhrzeit, Fortschritt, Restzeit, Genre, Folge, Inhalt und Bild, wenn der Programmführer sie liefert) und die nächsten Sendungen. Sie folgt der Einstellung „Vorschau beim Überfahren“ und ihrer Verzögerung, wie bei den Postern.
- Serien: Markieren Sie eine ganze Staffel oder die ganze Serie auf einmal als gesehen (oder nicht gesehen), mit den Schaltflächen auf der Serienseite. Das Kontextmenü eines Serienposters bietet außerdem „Ganze Serie als gesehen markieren“. Die Wiedergabe-Schaltfläche beginnt dann mit der ersten nicht gesehenen Folge.
- Installation: Die Desktop-Verknüpfung wird nicht mehr erzwungen. Beim ersten Start fragt MilfTV, ob Sie eine möchten, und Sie können sie jederzeit unter Einstellungen › Daten und Info hinzufügen oder entfernen. Beim Deinstallieren wird sie entfernt. Die Verknüpfung im Startmenü wird weiterhin angelegt.
- Startseite: Die horizontalen Reihen lassen sich leichter blättern. Ihre Bildlaufleiste wurde in den Farben der Anwendung neu gestaltet (ein Griff in der Akzentfarbe, der beim Überfahren breiter wird) und ist immer sichtbar, beim Überfahren erscheinen Pfeile, um eine Bildschirmbreite weiterzugehen, und Sie können eine Reihe mit der Maus seitlich ziehen (linke Taste gedrückt halten, auch auf einem Poster). Dasselbe gilt für Besetzung und In derselben Kategorie auf den Detailseiten.
- Mini-Player: Stellen Sie die Lautstärke direkt ein, mit einem Schieberegler neben der Ton-Schaltfläche (und der Prozentangabe, wenn genug Platz ist) oder mit dem Mausrad über dem Mini-Player.
- Film- und Serienseiten: Medieninformationen. Markierungen unter dem Titel (4K, HDR, HEVC, 5.1, Sprachen) und ein Abschnitt Medieninformationen: Auflösung, Video, Audio, Audiosprachen, Untertitel, Dauer, Bitrate, Format und Originalsprache. Ihr Anbieter liefert sie, und die erste Wiedergabe ergänzt sie (alle Audiosprachen und Untertitel). Bei Serien hat jede Folge ihre technische Zeile und die Seite fasst die Staffel zusammen.
- Alle Bildlaufleisten der Anwendung haben den neuen Stil: eine dezente Spur und ein Griff in der Akzentfarbe, der beim Überfahren breiter wird.
- Vorschau beim Überfahren der Poster: Sie zeigt jetzt auch die Medieninformationen (Auflösung, HDR, Codec, Ton, Sprachen) und bei Serien die Länge einer Folge.
- Automatische Wiedergabe: Wählen Sie, wann der Countdown zur nächsten Folge beginnt (Einstellungen › Automatische Wiedergabe): am Ende der Folge, wie bisher, oder vor dem Ende, während des Abspanns, damit die nächste Folge direkt am Ende startet. Der Countdown kann jetzt bis zu 60 Sekunden dauern.
- Windows on ARM: eine native ARM64-Version für PCs mit Snapdragon-Prozessoren und anderen ARM-Chips, mit eigenem Installationsprogramm und eigenen automatischen Updates.

### Sicherheit

- Stream-Adressen aus Playlists und Portalen werden jetzt geprüft: Netzwerkfreigaben und interne Protokolle der Video-Engine werden abgelehnt. Eine bösartige Playlist kann Windows nicht mehr dazu bringen, einen Hash Ihres Kontopassworts an einen unbekannten Server zu senden.
- HTTPS-Zertifikate von IPTV-Servern werden jetzt überprüft. Verwendet Ihr Anbieter ein ungültiges Zertifikat, aktivieren Sie „Ungültiges Zertifikat akzeptieren“ in den erweiterten Optionen der Quelle (nicht empfohlen).
- Benutzernamen, Passwörter und Tokens werden im Protokoll maskiert, sodass es einer Fehlermeldung beigefügt werden kann.
- Die Jugendschutz-PIN wird als gesalzener Hash gespeichert, und wiederholte falsche PINs oder Profilpasswörter erzwingen jetzt eine zunehmende Wartezeit (von 5 Sekunden bis 5 Minuten).
- Übergroße Playlists, Kataloge oder Programmführer werden abgelehnt, statt den Speicher zu füllen.
- Der Trailer-Player lehnt Downloads sowie Zugriffe auf Kamera, Mikrofon, Standort oder Benachrichtigungen ab.
- Testwerkzeuge sind in veröffentlichten Versionen nicht mehr enthalten.
- Vor einer Wiederherstellung werden die Quellserver der Sicherung und gegebenenfalls ihr Netzwerkordner für Aufnahmen angezeigt.

### Korrekturen

- Der Titel „Wer schaut zu?“ folgt einem Sprachwechsel.
- In Meine Liste bewirkte „Als gesehen markieren“ bei einer Serie nichts: Jetzt werden alle ihre Folgen markiert.

## 1.0.0-beta.1

*Veröffentlicht am 2026-11-23*

Erste öffentliche Beta von MilfTV, einem IPTV-Player für Windows. Diese Version vereint alles, was bisher entstanden ist; hier ein vollständiger Überblick über ihre Funktionen. Wie jede Beta kann sie noch Fehler enthalten: Bitte melden Sie sie im Reiter „Issues“ auf GitHub.

### IPTV-Quellen

- Xtream-Codes-Konten (Server, Benutzername, Passwort), M3U/M3U8-Playlists (Weblink oder lokale Datei) und MAC/Stalker-Portale (Beta).
- Jedes Profil hat eigene Quellen, privat oder mit den anderen Profilen geteilt; nur das Profil, das eine Quelle hinzugefügt hat, kann sie bearbeiten.
- Ein Profil ohne Quelle erhält automatisch die kostenlose Playlist „TV gratuite France“ (rund 230 kostenlose französische Sender aus dem Projekt iptv-org).
- Die Passwörter der Quellen werden mit Ihrem Windows-Konto verschlüsselt.

### Live-TV und Programmführer

- Sender nach Kategorien mit der laufenden Sendung und ihrem Fortschritt; Senderseite mit dem aktuellen und dem nächsten Programm.
- Programmführer (XMLTV) als Raster, von der Quelle oder von einer Adresse Ihrer Wahl.
- Zeitversetztes Fernsehen: anhalten, zurückspulen und wieder zum Live-Bild (standardmäßig 60 Minuten Puffer).
- Lieblingssender und zuletzt gesehene Sender.

### Filme und Serien

- Poster-Raster mit Kategorien, Sortierung und dem Filter Alle / Noch nicht gesehen / Gesehen, dazu ein „Gesehen“-Abzeichen und ein Fortschrittsbalken.
- Detailseiten mit Inhalt, Besetzung, Bewertung und Trailer, ergänzt durch TMDB (kostenloser Schlüssel, in den Einstellungen einzugeben).
- Serien: Staffeln und Folgen mit Vorschaubildern; die nächste Folge startet von selbst, mit Countdown und der Frage „Schauen Sie noch?“.
- Bleiben Sie kurz mit dem Mauszeiger auf einem Poster, um eine Vorschau mit Trailer, Ton-Schaltfläche und Lautstärkeregler zu sehen.
- Die Wiedergabe wird dort fortgesetzt, wo Sie aufgehört haben; Verlauf und Meine Liste für jedes Profil.

### Player

- mpv-Engine: Hardware-Dekodierung, 4K- und HDR-Quellen, Modus „Hohe Bildqualität“ mit Entbänderung von Farbverläufen.
- Flüssige Anzeige, die der Bildwiederholrate folgt, mit automatischem Wechsel in einen kompatiblen Modus auf PCs, auf denen sie nicht funktioniert.
- Tonspur, Untertitel, Audio-Ausgabegerät, Seitenverhältnis, Geschwindigkeit und Lautstärke bis 150 %.
- Rechtsklickmenü auf dem Video und Live-Informationen zur Wiedergabe (Codec, Auflösung, Bitrate, verlorene Bilder…).
- Video ziehen, um das Fenster zu verschieben, Doppelklick für Vollbild, Tastenkürzel (Leertaste, Pfeile, F, M, R…).
- Abgebrochene Live-Streams werden automatisch neu geöffnet.

### Mini-Player

- Das Video läuft in einem schwebenden Fenster weiter, während Sie in der App unterwegs sind.
- Verschieben Sie ihn beliebig und ändern Sie seine Größe über Ränder und Ecken; beim Darüberfahren erscheinen die Bedienelemente (Wiedergabe/Pause, Sprünge, Ton, zurück zum großen Player, Stopp).

### Aufnahmen

- Sofortaufnahme aus dem Player und geplante Aufnahmen aus dem Programmführer.
- Format TS, MKV oder MP4, Qualitätswahl bei Streams mit mehreren Bitraten, frei wählbare Dateinamen, automatischer Stopp am Ende der Sendung.
- Schutzmechanismen: Mindest-Speicherplatz, Begrenzung gleichzeitiger Aufnahmen (weitere warten), PC bleibt wach, Bestätigung vor dem Schließen, Warnung, wenn die Datei nicht mehr wächst.

### Profile und Jugendschutz

- Mehrere Profile, jedes mit Avatar (Emoji oder Bild), Farbe, optionalem Passwort und eigenen Einstellungen (Design, Sprache, Startseite, Verlauf…).
- Kinderprofile: Erwachseneninhalte ausgeblendet, Jugendschutz-PIN nötig, um geschützte Einstellungen oder den Profiltyp zu ändern.
- Gesperrte Kategorien, automatische Sperre von Erwachsenenkategorien, durch die PIN geschützte Einstellungen.
- Profilmenü unten links: Profil bearbeiten, Profil wechseln, abmelden.

### Oberfläche

- Verfügbar in 6 Sprachen: Französisch, Englisch, Spanisch, Deutsch, Italienisch und Portugiesisch.
- Helles und dunkles Design mit wählbarer Farbe; anpassbare Startseite.
- Suche in Sendern, Filmen, Serien und Sendungen (Strg+F).
- Einstellungen in Bereiche gegliedert, mit Suchfeld.

### Installation, Updates und Sicherung

- Installation mit einem Klick, ohne Administratorrechte; eine portable Version ist ebenfalls verfügbar.
- Automatische Updates von GitHub, installiert beim Schließen von MilfTV, damit nichts unterbrochen wird; Kanäle Stabil und Beta, mit jederzeitiger Rückkehr zu Stabil.
- Sicherung und Wiederherstellung der Konfiguration (Profile, Quellen, Einstellungen, Verlauf, Meine Liste…), mit optionalem Passwort für den Umzug auf einen anderen PC.
- Versionshinweise in der App (Einstellungen › Daten und Info › Versionshinweise).

### Bekannte Einschränkungen

- Nur Windows 10 und 11, 64 Bit.
- HDR-Inhalte werden in SDR angezeigt (Tone-Mapping).
- Das Installationsprogramm ist noch nicht signiert: Beim ersten Start kann Windows SmartScreen eine Warnung anzeigen (auf „Weitere Informationen“ und dann „Trotzdem ausführen“ klicken).
- Aufnahmen laufen nur, solange MilfTV geöffnet ist.
