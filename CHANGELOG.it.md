# MilfTV - Note di rilascio

[English](CHANGELOG.md) | [Français](CHANGELOG.fr.md) | [Español](CHANGELOG.es.md) | [Deutsch](CHANGELOG.de.md) | [Italiano](CHANGELOG.it.md) | [Português](CHANGELOG.pt.md)

Tutte le modifiche rilevanti di MilfTV, dalla più recente.

## 1.0.0-beta.5

*Pubblicata il 2026-12-17*

Pulsanti Precedente e Successivo nel lettore: cambia canale in diretta, o episodio in una serie, da una stagione all'altra.

### Novità

- Pulsanti Precedente e Successivo nel lettore, ai lati di Indietro / Avanti: in diretta passano al canale vicino nell'elenco attuale; in una serie, all'episodio vicino, anche all'inizio o alla fine di una stagione. Scorciatoie: Pag ↑ / Pag ↓ e i tasti brano precedente / successivo delle tastiere multimediali e dei telecomandi.

### Modifiche

- Alla fine dell'ultimo episodio di una stagione, l'episodio successivo proposto è il primo della stagione seguente.
- Il pulsante che torna al canale guardato subito prima (tasto Z) si chiama ora «Ultimo canale guardato», per non confonderlo con i nuovi pulsanti.

## 1.0.0-beta.4

*Pubblicata il 2026-12-05*

Segnala un problema o proponi un'idea dall'app: un modulo prepara la segnalazione su GitHub, con le informazioni tecniche e un log in cui indirizzi e credenziali sono nascosti; su Android TV, un codice QR da inquadrare con il telefono.

### Novità

- Segnala un problema e Proponi un'idea (Impostazioni › Dati e informazioni): titolo, descrizione e informazioni tecniche (versione, sistema, dispositivo, impostazioni video, tipi di sorgenti, mai indirizzi né credenziali), mostrate prima dell'invio. «Apri su GitHub» apre la segnalazione già compilata nel browser: basta accedere e inviare.
- Log da allegare: «Salva il log» prepara una copia della parte finale del log in cui sono nascosti indirizzi dei server, indirizzi IP e MAC, e-mail, nomi dei profili e delle sorgenti e credenziali. Funziona anche su Android, dove il log non era accessibile.
- Android TV e dispositivi senza browser: un codice QR apre la segnalazione già compilata sul telefono. Nella schermata «Riproduzione impossibile», il pulsante Segnala riporta il tipo di contenuto e il messaggio di errore; e se MilfTV si è chiuso per un errore, una notifica propone di segnalarlo all'avvio successivo.

### Modifiche

- La playlist gratuita «TV gratuite France» non viene più aggiunta automaticamente ai profili senza sorgenti: MilfTV è solo un lettore e non fornisce alcun canale. Un profilo senza sorgenti si apre sulla schermata di benvenuto, che propone di aggiungerne una. I profili che hanno già questa playlist la conservano: eliminala in Impostazioni › Sorgenti IPTV se non la usi.
- Licenza precisata: MilfTV è distribuito sotto la GPL, versione 3 o qualsiasi versione successiva (GPL-3.0-or-later). Le note di licenza indicano ora le versioni esatte di libmpv incluse su Windows e Android e dove trovarne il codice sorgente. Il codice sorgente completo di libmpv per Windows è allegato a questa versione.

### Correzioni

- Una serie finita esce da «Le tue serie in corso» nella schermata iniziale appena termina il suo ultimo episodio, anche se avviato dalla schermata iniziale; prima bisognava aprirne la scheda e riavviare MilfTV. Allo stesso modo, una serie segnata come vista (o di nuovo in corso) dalla sua scheda viene aggiornata subito nella schermata iniziale.

## 1.0.0-beta.3

*Pubblicata il 2026-11-29*

Configurazione remota: condividi sorgenti, profili, cronologia e liste tra i tuoi dispositivi, cifrati con una password. Temi completi e atelier dei temi: menu, sfondo, caratteri, effetti, foglio di stile e una home che componi con il trascinamento. E inoltre: MilfTV arriva su Android, per telefoni, tablet e televisori (Android TV, da usare con il telecomando), trasmissione a un Chromecast o a un televisore DLNA, stagione ed episodio delle tue serie sulla home e link al codice sorgente su GitHub.

### Novità

- Configurazione remota (Impostazioni › Dati e informazioni): condividi sorgenti IPTV, profili, preferenze, controllo parentale, cronologia, La mia lista e preferiti tra i tuoi dispositivi. È conservata dove vuoi: cartella locale o di rete (NAS, condivisione SMB, NFS montato), cartella sincronizzata da OneDrive, Google Drive o Dropbox, server WebDAV (Nextcloud, Synology…), FTP/FTPS o SFTP (password o chiave privata).
- Cifrata end-to-end con una password scelta alla creazione, richiesta a ogni apertura di MilfTV, una volta per dispositivo, oppure ogni 7 o 30 giorni, come preferisci. Ogni dispositivo ne tiene una copia locale, usata se l'archivio non risponde, e le modifiche fatte su più dispositivi vengono unite.
- Trasmissione al televisore: nel lettore, il pulsante Trasmetti invia il canale, il film o l'episodio a un Chromecast, a un televisore Google TV o a una smart TV DLNA (Samsung, LG, Sony, Philips…) sulla stessa rete. MilfTV fa allora da telecomando: riproduzione, pausa, avanzamento, volume e ripresa da dove eri rimasto. Durante la trasmissione, tutto ciò che avvii va al televisore. Su Windows e su Android.
- Versione Android per telefoni e tablet (Android 8.0 o successivo): lo stesso catalogo, lo stesso lettore, i profili, la guida TV, le registrazioni, la trasmissione e la configurazione remota di Windows, in un'interfaccia touch con barra di navigazione in basso. Il video si riproduce a schermo intero in orizzontale, le password sono cifrate con il Keystore di Android, e backup e ripristino usano il selettore di file del sistema. L'APK si installa dalla pagina Releases del progetto.
- Versione Android TV: un'app a parte, pensata per il telecomando, che si installa accanto alla versione per telefono, con i propri dati. Compare nella fila delle app del televisore; il menu laterale si apre quando ci si torna, l'elemento selezionato è ben evidenziato e le frecce scorrono righe, griglie, schede e guida. Nel lettore, con i comandi nascosti: Sinistra torna indietro di 10 s, Destra avanza di 30 s, Su e Giù cambiano canale in diretta, OK mostra i comandi; Indietro chiude prima i pannelli e i comandi, poi il lettore. La sorgente e il profilo si scelgono in una finestra adatta al telecomando.
- Guida TV con tastiera e telecomando: Su e Giù cambiano canale, Sinistra e Destra passano al programma precedente o successivo, Invio seleziona il programma e, premuto di nuovo, avvia il canale se è in onda.
- Undici stili dell'interfaccia (Impostazioni › Aspetto e lingua › Tema): Cinema, Vetro, Costellazione, Orizzonte, Neon, Elettrico, Agrume, Studio, Mosaico, Retrò e Carta. Ognuno cambia molto più dei colori: posizione del menu (a sinistra, solo icone o in alto), sfondo sfumato, caratteri, effetti al passaggio sulle locandine e layout della home. Alcuni riprendono l'aspetto generale delle grandi piattaforme video, con nomi e colori propri; Mosaico, Retrò e Carta mostrano cos'altro può fare un tema.
- Atelier dei temi: crea un tema completo, scheda per scheda — colori delle versioni scura e chiara, caratteri e dimensione dell'interfaccia, sfondo (sfumatura o immagine integrata, scurita e sfocata), effetti (passaggio del mouse, ombre, animazioni), menu (posizione, ordine, nomi, voci nascoste) — con anteprima in diretta su tutta l'app. Per andare oltre, un foglio di stile simile al CSS regola ogni elemento (locandine, banner, pulsanti, menu…), con riferimento integrato, esempi da inserire ed errori segnalati riga per riga. Esporta il tema in un file .milftv-theme, importa quelli degli altri e condividi le tue creazioni sulla pagina GitHub di MilfTV.
- Home su misura: «Personalizza la home» trasforma la home in una griglia di blocchi da spostare con il trascinamento, con il mouse o con il dito. Affianca i blocchi e regolane la larghezza, aggiungine o rimuovine (in evidenza, continua a guardare, serie in corso, La mia lista, suggerimenti, canali preferiti o recenti, novità, scorciatoie…) e scegli per ciascuno titolo, miniature (locandine, larghe o piccole), dimensione e disposizione (fila o griglia). Il layout viene salvato nel tema e viaggia con lui.
- Serie in corso: la home mostra a che punto sei — «S2 · E5» sulla locandina, «Stagione 2 · Episodio 5» sotto, con il tempo rimanente o «Episodio finito» — sia in Continua a guardare sia in Le tue serie in corso.
- Cambio di tema morbido: il passaggio dal tema scuro a quello chiaro, e viceversa, e il cambio del tema di colore avvengono ora con una dissolvenza incrociata. Nessuna dissolvenza se gli effetti di animazione sono disattivati in Windows.
- Link al codice sorgente di MilfTV su GitHub in Impostazioni › Dati e informazioni.
- Visto a colpo d'occhio: nelle schede, la casella di spunta di un film visto diventa verde, come i pulsanti di una serie, di una stagione o di un episodio segnati come visti. Con un tema verde (Smeraldo…), è esattamente il verde del tema.
- Canale precedente e numero di canale: il tasto Z (o il nuovo pulsante del lettore) riporta al canale che guardavi poco prima, e digitare un numero con la tastiera o il telecomando passa a quel canale («Nessun canale n. 99» se non esiste).
- Film e serie: nuovo filtro «In corso», accanto a «Già visti» e «Non ancora visti», per ritrovare ciò che hai iniziato senza finirlo.
- Android: si registrano anche i flussi HLS, dal lettore o dalla guida TV, compresi quelli cifrati AES-128, nella qualità scelta in Impostazioni › Registrazioni. I flussi protetti da DRM, in segmenti fMP4 o con l'audio separato non si possono registrare: un messaggio lo spiega.

### Correzioni

- Navigazione molto più fluida, soprattutto con un catalogo grande: le pagine già aperte (Home, Film, Serie, TV in diretta, Guida TV, Impostazioni) ricompaiono subito invece di essere ricostruite, le locandine sono circa 5 volte più leggere, le file della home creano solo le miniature visibili, lo scorrimento della griglia di film e serie non va più a scatti e la ricerca in un elenco attende la fine della digitazione. Su Windows, il codice dell'app ora è precompilato: all'avvio la finestra è pronta due volte più in fretta.
- Sotto le locandine delle file (home, schede), l'ultima riga di testo — anno, stagione ed episodio, tempo rimanente — non viene più tagliata.
- La finestra si sposta afferrandola in qualsiasi punto della barra superiore, e non più solo dal logo, come durante la riproduzione; un doppio clic la ingrandisce o la ripristina.
- Android: la freccia indietro del lettore chiude il video. Prima lo lasciava bloccato sullo schermo, senza comandi, e bisognava forzare la chiusura dell'app.
- Lettore: le barre superiore e inferiore e il puntatore si nascondono in modo affidabile quando il mouse resta fermo, a schermo intero come in finestra (potevano restare visibili per tutta la riproduzione). Il tempo si regola in Impostazioni › Riproduzione e video (3 s per impostazione predefinita); restano visibili finché il puntatore è su un pulsante.
- Android: backup e ripristino funzionano (la scelta del file non faceva nulla), come la scelta di una playlist M3U sul dispositivo; le registrazioni si possono riprodurre.
- Android TV: durante la riproduzione, premere Indietro non chiude più insieme video e pagina. Su telefono e televisore, tornare alla schermata Home del sistema mette sempre in pausa, anche durante il caricamento.
- Sicurezza: il certificato dei flussi https viene verificato, su Windows e su Android (una sorgente impostata per accettare un certificato non valido mantiene la scelta). Un backup o una configurazione remota manomessi non possono più far contattare una condivisione di rete, eliminare un file né mandare in crash l’app con un tema malformato.
- Guida TV con tastiera e telecomando: nessun errore dopo un cambio di categoria o di giorno. Le pagine lasciate liberano le loro risorse: meno lavoro in background dopo qualche andirivieni.
- Configurazione remota: una vecchia copia rimessa nell'archivio viene rifiutata (avrebbe riportato il vecchio PIN parentale e i vecchi profili) e il file non può più allentare la regola della password. Cronologia, La mia lista e preferiti provenienti da un altro dispositivo compaiono subito, senza riavviare.
- Lettore, home e registrazioni: dopo un cambio di canale rapido, il programma mostrato è quello del canale che stai guardando; la home si aggiorna senza ricostruire tutto (più fluida); Annulla ferma una registrazione avviata dal lettore e un annullamento non viene più segnato come errore.
- Android: le registrazioni continuano con l’app in background o lo schermo spento (notifica «Registrazione in corso») e la registrazione dal lettore scrive finalmente un file (flussi MPEG-TS e HLS). Il video va in pausa durante una chiamata, quando un’altra app prende l’audio o quando si scollegano le cuffie. Indietro chiude prima un menu aperto e la diretta differita dispone di tutta la durata impostata.
- Android: compatibile con i dispositivi Android 16 che usano pagine di memoria da 16 KB (libreria grafica aggiornata, come richiesto da Google Play).
- Sicurezza, seguito: in SFTP l'impronta della chiave del server viene mostrata al primo contatto e va confermata prima dell'invio della password; in FTP passivo MilfTV si connette solo all'indirizzo del server; la ricerca dei televisori ignora le risposte che indicano un altro dispositivo o un indirizzo fuori dalla rete locale; un backup protetto da password cifra anche gli indirizzi dei server; un'immagine di sfondo o di avatar spropositata viene rifiutata.
- Android: se le password salvate non possono più essere decifrate (dati copiati da un altro dispositivo, chiave di cifratura reimpostata), MilfTV lo segnala perché le si reinserisca; i dati dell'app sono esclusi dal backup di Google e dal trasferimento a un nuovo dispositivo, dove sarebbero illeggibili; «Licenze dei componenti» si apre in Impostazioni › Dati e informazioni; l'archivio «Cartella» della configurazione remota, inutilizzabile su Android, non viene più proposto.
- Lettore e trasmissione: quando il video viene fermato dal televisore, la barra di trasmissione scompare e la posizione viene salvata (visto solo se l'arresto avviene vicino alla fine); «Stai ancora guardando?» non resta più sullo schermo all'apertura di un altro video; in inglese le date seguono l'ordine inglese (Monday, March 3).

## 1.0.0-beta.2

*Pubblicata il 2026-11-24*

Aggiornamento di sicurezza dopo una verifica completa dell'applicazione, con novità: informazioni sul contenuto in schede e anteprime, scheda dei programmi al passaggio sui canali, stagione o serie intera segnata come vista in un colpo solo, collegamento sul desktop a scelta e una versione nativa per i PC Windows su ARM. È consigliato a tutti.

### Novità

- Nell'elenco dei canali del lettore, lascia il mouse un attimo su un canale per vederne la scheda: il programma in corso (orario, avanzamento, tempo restante, genere, episodio, trama e immagine quando la guida li fornisce) e i programmi successivi. Segue l'impostazione «Anteprima al passaggio» e il suo ritardo, come le locandine.
- Serie: segna in un colpo solo un'intera stagione o tutta la serie come vista (o non vista), con i pulsanti della scheda della serie. Il menu contestuale della locandina di una serie offre anche «Segna tutta la serie come vista». Il pulsante di riproduzione riparte quindi dal primo episodio non visto.
- Installazione: il collegamento sul desktop non è più imposto. Al primo avvio MilfTV ti chiede se ne vuoi uno, e puoi aggiungerlo o toglierlo in qualsiasi momento in Impostazioni › Dati e informazioni. Viene rimosso alla disinstallazione. Il collegamento nel menu Start viene sempre creato.
- Home: le file orizzontali si scorrono più facilmente. La barra di scorrimento è stata ridisegnata con i colori dell'applicazione (una maniglia nel colore d'accento che si ingrossa al passaggio del mouse) ed è sempre visibile, al passaggio del mouse compaiono delle frecce per avanzare di una schermata, e puoi trascinare una fila di lato con il mouse (tasto sinistro premuto, anche su una locandina). Lo stesso vale per Cast e Nella stessa categoria nelle schede.
- Mini lettore: regola il volume direttamente, con un cursore accanto al pulsante dell'audio (e la percentuale quando c'è spazio), oppure con la rotellina del mouse sul mini lettore.
- Schede di film e serie: informazioni sul contenuto. Etichette sotto il titolo (4K, HDR, HEVC, 5.1, lingue) e una sezione Informazioni sul contenuto: risoluzione, video, audio, lingue audio, sottotitoli, durata, bitrate, formato e lingua originale. Le indica il tuo fornitore e la prima riproduzione le completa (tutte le lingue audio e i sottotitoli). Per le serie, ogni episodio ha la sua riga tecnica e la scheda riassume la stagione.
- Tutte le barre di scorrimento dell'applicazione adottano il nuovo stile: una traccia discreta e una maniglia nel colore d'accento che si ingrossa al passaggio del mouse.
- Anteprima al passaggio sulle locandine: mostra anche le informazioni sul contenuto (risoluzione, HDR, codec, audio, lingue) e, per le serie, la durata di un episodio.
- Riproduzione automatica: scegli quando parte il conto alla rovescia dell'episodio successivo (Impostazioni › Riproduzione automatica): alla fine dell'episodio, come prima, o prima della fine, durante i titoli di coda, così l'episodio successivo inizia appena questo finisce. Il conto alla rovescia può ora durare fino a 60 secondi.
- Windows su ARM: una versione ARM64 nativa per i PC con processori Snapdragon e altri chip ARM, con il proprio programma di installazione e i propri aggiornamenti automatici.

### Sicurezza

- Gli indirizzi dei flussi di playlist e portali vengono ora controllati: le cartelle di rete e i protocolli interni del motore video sono rifiutati. Una playlist malevola non può più far inviare da Windows l'impronta della password del tuo account a un server sconosciuto.
- I certificati HTTPS dei server IPTV vengono ora verificati. Se il tuo fornitore usa un certificato non valido, seleziona «Accetta un certificato non valido» nelle opzioni avanzate della sorgente (sconsigliato).
- Nomi utente, password e token sono mascherati nel log, che può quindi essere allegato a una segnalazione.
- Il codice parentale è conservato come impronta con sale, e gli errori ripetuti di codice o di password del profilo impongono ora un'attesa crescente (da 5 secondi a 5 minuti).
- Playlist, cataloghi o guide TV smisurati vengono rifiutati invece di saturare la memoria.
- Il lettore dei trailer rifiuta i download e le richieste di fotocamera, microfono, posizione o notifiche.
- Gli strumenti di test non sono più inclusi nelle versioni pubblicate.
- Prima di un ripristino vengono mostrati i server delle sorgenti del backup e, se presente, la sua cartella di rete per le registrazioni.

### Correzioni

- Il titolo «Chi sta guardando?» segue il cambio di lingua.
- In La mia lista, «Segna come visto» non faceva nulla su una serie: ora segna tutti i suoi episodi.

## 1.0.0-beta.1

*Pubblicata il 2026-11-23*

Prima beta pubblica di MilfTV, un lettore IPTV per Windows. Questa versione riunisce tutto ciò che è stato realizzato finora; ecco una panoramica completa di ciò che sa fare. Come ogni beta, può ancora contenere errori: segnalali nella scheda Issues su GitHub.

### Sorgenti IPTV

- Account Xtream Codes (server, nome utente, password), playlist M3U/M3U8 (link web o file locale) e portali MAC/Stalker (beta).
- Ogni profilo ha le proprie sorgenti, private o condivise con gli altri profili; solo il profilo che ha aggiunto una sorgente può modificarla.
- Un profilo senza sorgenti riceve automaticamente la playlist gratuita «TV gratuite France» (circa 230 canali francesi gratuiti del progetto iptv-org).
- Le password delle sorgenti sono cifrate con il tuo account Windows.

### TV in diretta e guida TV

- Canali per categoria con il programma in corso e il suo avanzamento; scheda del canale con ciò che va in onda ora e dopo.
- Guida TV (XMLTV) a griglia, fornita dalla sorgente o da un indirizzo a tua scelta.
- Diretta differita: metti in pausa, torna indietro e raggiungi la diretta (memoria di 60 minuti per impostazione predefinita).
- Canali preferiti e canali visti di recente.

### Film e serie

- Griglie di locandine con categorie, ordinamento e filtro Tutti / Non ancora visti / Visti, più un badge «Visto» e una barra di avanzamento.
- Schede con trama, cast, voto e trailer, arricchite da TMDB (chiave gratuita da inserire nelle Impostazioni).
- Serie: stagioni ed episodi con miniature; l'episodio successivo parte da solo, con conto alla rovescia e domanda «Sei ancora lì?».
- Lascia il puntatore un attimo su una locandina per vedere un'anteprima con il trailer, un pulsante audio e un cursore del volume.
- La riproduzione riprende da dove l'avevi lasciata; cronologia e La mia lista per ogni profilo.

### Lettore

- Motore mpv: decodifica hardware, sorgenti 4K e HDR, modalità «Immagine di alta qualità» con riduzione delle bande nelle sfumature.
- Visualizzazione fluida che segue la frequenza dello schermo, con ritorno automatico a una modalità compatibile sui PC dove non funziona.
- Traccia audio, sottotitoli, dispositivo di uscita audio, formato dell'immagine, velocità e volume fino al 150 %.
- Menu del clic destro sul video e pannello di informazioni sulla riproduzione in tempo reale (codec, risoluzione, bitrate, fotogrammi persi…).
- Trascina il video per spostare la finestra, doppio clic per lo schermo intero, scorciatoie da tastiera (Spazio, frecce, F, M, R…).
- Le dirette che si interrompono vengono riaperte automaticamente.

### Mini lettore

- Il video continua in una finestra mobile mentre navighi nell'app.
- Spostalo dove vuoi e ridimensionalo dai bordi e dagli angoli; passandoci sopra compaiono i comandi (riproduci/pausa, salti, audio, torna al lettore completo, ferma).

### Registrazioni

- Registrazione immediata dal lettore e registrazioni programmate dalla guida TV.
- Formato TS, MKV o MP4, scelta della qualità per i flussi a più bitrate, nomi dei file a tuo piacimento, arresto automatico a fine programma.
- Protezioni: spazio minimo su disco, limite di registrazioni simultanee (le successive attendono il loro turno), PC tenuto attivo, conferma prima di chiudere, avviso se il file smette di crescere.

### Profili e controllo parentale

- Più profili, ognuno con avatar (emoji o immagine), colore, password facoltativa e preferenze proprie (tema, lingua, schermata iniziale, cronologia…).
- Profili bambini: contenuti per adulti nascosti, codice parentale richiesto per modificare le impostazioni protette o il tipo di profilo.
- Categorie bloccate, blocco automatico delle categorie per adulti, impostazioni protette dal codice.
- Menu del profilo in basso a sinistra: modifica il profilo, cambia profilo, esci.

### Interfaccia

- Disponibile in 6 lingue: francese, inglese, spagnolo, tedesco, italiano e portoghese.
- Temi chiaro e scuro con colore a scelta; schermata iniziale personalizzabile.
- Ricerca tra canali, film, serie e programmi (Ctrl+F).
- Impostazioni organizzate in sezioni, con casella di ricerca.

### Installazione, aggiornamenti e backup

- Installazione in un clic, senza diritti di amministratore; è disponibile anche una versione portatile.
- Aggiornamenti automatici da GitHub, installati alla chiusura di MilfTV per non interrompere nulla; canali Stabile e Beta, con ritorno a Stabile in qualsiasi momento.
- Backup e ripristino della configurazione (profili, sorgenti, impostazioni, cronologia, La mia lista…), con password facoltativa per trasferirla su un altro PC.
- Note di rilascio nell'app (Impostazioni › Dati e informazioni › Note di rilascio).

### Limiti noti

- Solo Windows 10 e 11 a 64 bit.
- I contenuti HDR sono visualizzati in SDR (con conversione dei toni).
- Il programma di installazione non è ancora firmato: al primo avvio Windows SmartScreen può mostrare un avviso (fai clic su «Ulteriori informazioni», poi su «Esegui comunque»).
- Le registrazioni avvengono solo mentre MilfTV è aperto.
