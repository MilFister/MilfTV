<p align="center"><img src="docs/logo.png" width="96" alt="Logo de MilfTV"></p>

<h1 align="center">MilfTV</h1>

<p align="center">Un lecteur IPTV moderne pour Windows, Android et Android TV : TV en direct avec guide des programmes, films et séries, enregistrements, profils et contrôle parental.</p>

<p align="center">
  <a href="https://github.com/MilFister/MilfTV/releases"><img alt="Dernière version" src="https://img.shields.io/github/v/release/MilFister/MilfTV?include_prereleases&label=version"></a>
  <img alt="Windows 10 et 11" src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?logo=windows">
  <img alt="Android 8.0 et plus, Android TV" src="https://img.shields.io/badge/Android-8.0%2B%20%7C%20TV-3DDC84?logo=android">
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet">
  <a href="LICENSE"><img alt="Licence : GPL-3.0-or-later" src="https://img.shields.io/badge/licence-GPL--3.0--or--later-blue"></a>
</p>

<p align="center"><a href="README.md">English</a> · <b>Français</b> · <a href="README.es.md">Español</a> · <a href="README.de.md">Deutsch</a> · <a href="README.it.md">Italiano</a> · <a href="README.pt.md">Português</a></p>

> [!IMPORTANT]
> MilfTV est en **bêta** : il fonctionne, mais vous pouvez encore rencontrer des erreurs. Signalez-les dans l'onglet [Issues](https://github.com/MilFister/MilfTV/issues).
>
> MilfTV est uniquement un lecteur : il ne fournit aucune chaîne, aucun film ni aucune série. Utilisez-le avec votre propre abonnement IPTV ou des playlists que vous avez le droit de regarder.

![Accueil de MilfTV](docs/screenshots/fr/home.png)

## Sommaire

- [Fonctionnalités](#fonctionnalités)
- [Captures d'écran](#captures-décran)
- [Téléchargement et installation](#téléchargement-et-installation)
- [Premiers pas](#premiers-pas)
- [Android et Android TV](#android-et-android-tv)
- [Configuration distante](#configuration-distante)
- [Thèmes](#thèmes)
- [Mises à jour et canal bêta](#mises-à-jour-et-canal-bêta)
- [Vos données et votre vie privée](#vos-données-et-votre-vie-privée)
- [Raccourcis clavier](#raccourcis-clavier)
- [En cas de problème](#en-cas-de-problème)
- [Compiler depuis les sources](#compiler-depuis-les-sources)
- [Notes de version](#notes-de-version)
- [Licence](#licence)

## Fonctionnalités

**Sources IPTV**
- Comptes Xtream Codes, playlists M3U/M3U8 (lien ou fichier local) et portails MAC/Stalker (bêta).
- Chaque profil a ses propres sources, privées ou partagées.

**TV en direct**
- Chaînes par catégorie avec le programme en cours et sa progression, chaînes favorites et regardées récemment.
- Guide TV (XMLTV) en grille, fourni par votre source ou depuis une adresse de votre choix, utilisable à la souris, au clavier et à la télécommande.
- Direct différé : pause, retour en arrière et retour au direct.
- Retour à la chaîne précédente (touche Z ou bouton du lecteur) et accès direct à une chaîne en tapant son numéro.

**Films et séries**
- Grilles d'affiches avec catégories, tri et filtre « vus / pas encore vus / en cours ».
- Fiches avec résumé, distribution, note et bande-annonce, enrichies par [TMDB](https://www.themoviedb.org) (clé gratuite).
- Aperçu au survol des affiches, avec la bande-annonce et un réglage du volume.
- Reprise là où vous vous étiez arrêté, épisode suivant automatique, saison et épisode en cours sur l'accueil, historique et Ma liste propres à chaque profil.

**Lecteur**
- Moteur [mpv](https://mpv.io) : décodage matériel, sources 4K et HDR, mode image haute qualité.
- Affichage fluide à la fréquence de l'écran, avec repli automatique sur les PC qui ne le permettent pas.
- Pistes audio, sous-titres, sortie audio, format d'image, vitesse, volume jusqu'à 150 %.
- Commandes qui s'effacent quand la souris ne bouge plus (délai réglable), menu du clic droit, panneau d'informations de lecture, raccourcis clavier.
- Boutons Précédent et Suivant : chaîne voisine en direct, épisode voisin dans une série, d'une saison à l'autre.
- Mini-lecteur : continuez à regarder dans une fenêtre flottante et redimensionnable pendant que vous naviguez.
- Diffusion vers un Chromecast, un téléviseur Google TV ou un téléviseur connecté DLNA du même réseau ; MilfTV sert alors de télécommande.

**Enregistrements**
- Enregistrement immédiat et enregistrements programmés depuis le guide TV, en TS, MKV ou MP4 (TS sous Android).
- Garde-fous : espace disque, limite d'enregistrements simultanés, appareil maintenu éveillé, confirmation avant de fermer. Sous Android, l'enregistrement continue appli en arrière-plan ou écran éteint.

**Profils et contrôle parental**
- Plusieurs profils avec avatar, couleur, mot de passe facultatif et préférences propres.
- Profils enfants, code parental, catégories verrouillées, verrouillage automatique des catégories adultes.

**Sur tous vos appareils**
- Versions Windows (x64 et ARM64), Android pour téléphones et tablettes, et Android TV pilotée à la télécommande.
- Configuration distante chiffrée : sources, profils, préférences, historique, Ma liste et favoris partagés entre vos appareils.

**Et aussi**
- 6 langues : français, anglais, espagnol, allemand, italien, portugais.
- Onze styles d'interface, un atelier pour créer vos propres thèmes et un accueil composé par glisser-déposer.
- Recherche globale (Ctrl+F), mises à jour automatiques sous Windows (canaux Stable et Bêta), sauvegarde et restauration de la configuration, notes de version dans l'application.

## Captures d'écran

| | |
|---|---|
| ![Qui regarde ?](docs/screenshots/fr/profiles.png) **Profils** | ![Films avec aperçu au survol](docs/screenshots/fr/movies.png) **Films et aperçu au survol** |
| ![Fiche d'une série](docs/screenshots/fr/series.png) **Fiche d'une série** | ![Lecteur et informations de lecture](docs/screenshots/fr/player.png) **Lecteur et informations de lecture** |
| ![Mini-lecteur](docs/screenshots/fr/mini.png) **Mini-lecteur** | ![Paramètres](docs/screenshots/fr/settings.png) **Paramètres : mises à jour et sauvegarde** |

<sub>Le catalogue des captures provient d'un serveur de test, avec des titres et des affiches inventés. Image de bande-annonce : *Big Buck Bunny* © Blender Foundation, CC BY 3.0.</sub>

## Téléchargement et installation

Téléchargez la dernière version depuis la page [Releases](https://github.com/MilFister/MilfTV/releases).

### Windows

| Fichier | Ce que c'est |
|---|---|
| `MilfTV.App-beta-Setup.exe` | **Programme d'installation (recommandé).** Installe MilfTV pour votre compte Windows, sans droits administrateur, avec un raccourci dans le menu Démarrer et les mises à jour automatiques ; un raccourci sur le bureau est proposé au premier lancement. |
| `MilfTV.App-beta-Portable.zip` | **Version portable.** Décompressez-la où vous voulez et lancez `MilfTV.exe` ; rien n'est installé. |
| `MilfTV.App-beta-arm64-Setup.exe` | **Programme d'installation pour Windows sur ARM** (PC ARM64, par ex. Snapdragon). Comme ci-dessus, en version ARM64 native. |
| `MilfTV.App-beta-arm64-Portable.zip` | **Version portable pour Windows sur ARM.** |

**Configuration requise**
- Windows 10 ou 11, sur un PC 64 bits (Intel / AMD) ou un PC Windows sur ARM (ARM64).
- Une carte graphique compatible Direct3D 11 avec un pilote à jour.
- Le runtime WebView2 (inclus dans Windows 10/11) pour les bandes-annonces.

**Windows SmartScreen.** Le programme d'installation n'est pas encore signé : Windows peut afficher « Windows a protégé votre ordinateur » la première fois. Cliquez sur **Informations complémentaires**, puis sur **Exécuter quand même**.

**Désinstallation** depuis Paramètres Windows › Applications. Vos profils, réglages et historique sont conservés (voir [Vos données](#vos-données-et-votre-vie-privée)).

### Android

| Fichier | Ce que c'est |
|---|---|
| `MilfTV-<version>-android.apk` | **Téléphones et tablettes** sous Android 8.0 ou plus récent (processeur ARM 64 bits). |
| `MilfTV-<version>-androidtv.apk` | **Téléviseurs et boîtiers Android TV / Google TV** sous Android 8.0 ou plus récent (ARM 32 et 64 bits). Application à part, pilotée à la télécommande : elle peut être installée à côté de la version téléphone, avec ses propres données. |

**Installation.** MilfTV n'est pas sur Google Play : ouvrez l'APK téléchargé sur l'appareil et, quand Android le demande, autorisez l'installation depuis cette source (navigateur ou gestionnaire de fichiers). Sur un téléviseur, copiez l'APK avec une clé USB et ouvrez-le avec un gestionnaire de fichiers, ou installez-le depuis un ordinateur avec `adb install`.

**Signature.** Les APK sont signés avec la clé du projet ; son empreinte figure dans [SECURITY.md](SECURITY.md). Pour mettre à jour, installez le nouvel APK par-dessus l'ancien : vos données sont conservées.

## Premiers pas

1. **Créez votre profil** au premier lancement (nom, avatar, mot de passe facultatif).
2. **Ajoutez une source** : un compte Xtream Codes (serveur, identifiant, mot de passe), une playlist M3U (lien ou fichier) ou un portail MAC.
3. **Facultatif : ajoutez une clé TMDB** dans Paramètres › Affiches et fiches pour obtenir des affiches de qualité, des résumés, la distribution et les bandes-annonces. La clé est gratuite sur [themoviedb.org](https://www.themoviedb.org/settings/api).
4. Explorez la **TV en direct**, le **guide TV**, les **films** et les **séries**. Sous Windows, faites un clic droit sur la vidéo pour l'audio, les sous-titres et plus encore.
5. **Plusieurs appareils ?** Créez une [configuration distante](#configuration-distante) sur le premier, puis ouvrez-la sur les autres : vous n'avez rien à ressaisir.

## Android et Android TV

Les versions Android ont le même catalogue, le même lecteur (mpv), les profils, le guide TV, les enregistrements, la diffusion et la configuration distante que la version Windows. Le téléphone a une interface tactile avec barre de navigation en bas ; la version TV est pensée pour la télécommande.

**À la télécommande (Android TV)**
- Les flèches parcourent le menu, les rangées, les grilles, les fiches et le guide ; OK sélectionne. Dans un champ de saisie, OK ouvre le clavier.
- Retour referme d'abord un menu, un panneau ou les commandes du lecteur, puis revient à la page précédente.
- Dans le lecteur, commandes masquées : Gauche recule de 10 s, Droite avance de 30 s, Haut et Bas changent de chaîne en direct, OK affiche les commandes. Les touches numériques lancent la chaîne de ce numéro, Lecture/Pause fonctionne aussi. Les touches Piste précédente / suivante, si la télécommande en a, passent à la chaîne ou à l'épisode précédent ou suivant.

**Enregistrements sous Android**
- Les fichiers vont dans `Android/data/io.github.milfister.milftv/files/Movies/MilfTV` (version TV : `io.github.milfister.milftv.tv`) et se relisent depuis la page Enregistrements.
- L'enregistrement continue appli en arrière-plan ou écran éteint, avec la notification « Enregistrement en cours : … » : autorisez les notifications quand Android le demande (Android 13 et plus).
- Les fichiers sont toujours au format TS : le moteur vidéo d'Android ne sait pas changer de conteneur. Les flux HLS sont pris en charge s'ils utilisent des segments MPEG-TS, en clair ou chiffrés en AES-128 ; les flux protégés par DRM, en segments fMP4 ou au son diffusé à part ne peuvent pas être enregistrés (le message d'erreur l'indique).
- L'enregistrement ouvre une seconde connexion vers votre fournisseur : un abonnement limité à une seule connexion peut la refuser pendant que vous regardez une chaîne.

**À savoir**
- Pas encore de mise à jour automatique : installez le nouvel APK par-dessus l'ancien.
- La désinstallation efface les données de l'application **et les enregistrements** : exportez une sauvegarde (Paramètres › Données et à propos) et copiez vos enregistrements avant.

## Configuration distante

La configuration distante (Paramètres › Données et à propos) partage vos sources IPTV, profils, préférences, contrôle parental, historique, Ma liste et favoris entre vos PC, téléphones et téléviseurs.

- **Où la garder :** un dossier local ou réseau (NAS, partage SMB) ou un dossier synchronisé par OneDrive, Google Drive ou Dropbox (Windows) ; un serveur WebDAV (Nextcloud, Synology…), FTP/FTPS ou SFTP avec mot de passe ou clé privée (Windows et Android).
- **Chiffrée de bout en bout** avec le mot de passe choisi à sa création : il n'est jamais envoyé, et le stockage ne voit qu'un fichier illisible. MilfTV le demande à chaque ouverture, une fois par appareil, ou tous les 7 ou 30 jours, selon votre choix.
- Chaque appareil garde une copie locale, utilisée si le stockage ne répond pas, et les modifications faites sur plusieurs appareils sont fusionnées. Une ancienne copie remise dans le stockage est refusée.
- En SFTP, l'empreinte de la clé du serveur s'affiche au premier contact : comparez-la à celle de votre serveur et confirmez avant que le mot de passe ne soit envoyé.

## Thèmes

- **Onze styles d'interface** (Paramètres › Apparence et langue › Thème) : chacun change la place du menu, le fond, les polices, les effets et la disposition de l'accueil, en version claire et sombre.
- **Atelier de thème** : couleurs, polices, fond d'écran, effets et menu, onglet par onglet, avec un aperçu en direct ; une feuille de style proche du CSS règle chaque élément, avec sa référence intégrée.
- **Accueil sur mesure** : « Personnaliser l'accueil » permet de déplacer, redimensionner, ajouter ou retirer ses blocs par glisser-déposer.
- Exportez un thème dans un fichier `.milftv-theme`, importez ceux des autres et partagez les vôtres dans l'onglet [Issues](https://github.com/MilFister/MilfTV/issues/new/choose) (modèle « Partager un thème »).

## Mises à jour et canal bêta

Sous Windows, la version installée cherche les mises à jour sur GitHub peu après son démarrage, puis toutes les 12 heures. Une nouvelle version est téléchargée en arrière-plan et installée **à la fermeture de MilfTV** : rien n'est jamais interrompu. « Redémarrer pour installer », dans Paramètres › Données et à propos, le fait tout de suite.

- **Stable** reçoit les versions éprouvées ; **Bêta** reçoit les nouveautés plus tôt, avec plus de risques d'erreurs. Une installation bêta reste en Bêta par défaut.
- Changez de canal dans Paramètres › Données et à propos › Canal des mises à jour. Le passage en Bêta crée d'abord une sauvegarde automatique de votre configuration.
- Revenir au Stable alors qu'une bêta est installée réinstalle la dernière version stable, même si elle est plus ancienne ; vos profils et réglages sont conservés.

Sous Android, installez le nouvel APK par-dessus l'ancien (voir [Android et Android TV](#android-et-android-tv)).

## Vos données et votre vie privée

MilfTV n'a **ni compte, ni publicité, ni télémétrie**. Il se connecte uniquement :
- à vos sources IPTV et aux adresses de guide TV que vous indiquez ;
- à TMDB, si vous avez saisi une clé (affiches, fiches, recherche des bandes-annonces) ;
- à YouTube (mode de confidentialité renforcée) pour lire les bandes-annonces ;
- à GitHub, pour chercher les mises à jour (Windows) ;
- au stockage de votre configuration distante, si vous en avez créé une ;
- aux téléviseurs et Chromecast de votre réseau local, quand vous ouvrez le menu Diffuser.

**Sous Windows**

| Données | Emplacement |
|---|---|
| Profils, sources, réglages | `%APPDATA%\MilfTV\settings.json` |
| Images des profils | `%APPDATA%\MilfTV\avatars` |
| Historique, Ma liste, favoris, liste des enregistrements, guide TV | `%LOCALAPPDATA%\MilfTV\milftv.db` |
| Cache des images et des catalogues, mémoire du direct différé | `%LOCALAPPDATA%\MilfTV\cache` |
| Sauvegardes automatiques | `%LOCALAPPDATA%\MilfTV\backups` |
| Journaux | `%LOCALAPPDATA%\MilfTV\logs` |
| Application installée | `%LOCALAPPDATA%\MilfTV.App` |
| Enregistrements | `Vidéos\MilfTV` (modifiable) |

Les mots de passe des sources et la clé TMDB sont chiffrés avec votre compte Windows (DPAPI) ; les mots de passe des profils et le code parental ne sont conservés que sous forme d'empreintes.

**Sous Android**, tout est rangé dans l'espace privé de l'application, inaccessible aux autres applis et exclu de la sauvegarde dans le cloud et du transfert vers un nouvel appareil (utilisez la sauvegarde de MilfTV ou la configuration distante). Les mots de passe sont chiffrés par une clé du Keystore d'Android, propre à l'appareil.

Le contrôle parental tient les enfants à l'écart des contenus adultes et des réglages protégés, mais une personne qui utilise votre session Windows peut toujours modifier le fichier des réglages. Pour une vraie séparation, donnez à chaque enfant son propre compte Windows.

**Sauvegarde et restauration** (Paramètres › Données et à propos) enregistre vos profils, sources, réglages, historique, Ma liste, favoris et liste des enregistrements dans un fichier `.milftv-backup`. Les vidéos enregistrées, le guide TV et les caches n'en font pas partie. Ajoutez un mot de passe de sauvegarde pour restaurer les mots de passe des sources sur un autre appareil : les adresses des serveurs sont alors chiffrées elles aussi.

## Raccourcis clavier

| Touche | Action |
|---|---|
| Espace | Lecture / pause |
| ← / → | Reculer de 10 s / avancer de 30 s (Ctrl : 1 min) |
| ↑ / ↓ | Chaîne précédente / suivante |
| Pg préc. / Pg suiv. | Chaîne ou épisode précédent / suivant |
| Z | Revenir à la chaîne regardée juste avant |
| 0 – 9 | Aller à la chaîne de ce numéro (en direct) |
| Maj+↑ / Maj+↓, molette | Volume |
| F, double-clic | Plein écran |
| L | Retour au direct |
| C | Liste des chaînes |
| A | Audio et sous-titres |
| R | Enregistrer |
| M | Couper le son |
| I | Mini-lecteur |
| Échap | Quitter le plein écran, puis réduire en mini-lecteur |
| Ctrl+F | Rechercher |

Dans le guide TV : Haut et Bas changent de chaîne, Gauche et Droite passent au programme précédent ou suivant, Entrée sélectionne le programme puis, une seconde fois, lance la chaîne s'il est en cours. Les touches de la télécommande sont décrites dans [Android et Android TV](#android-et-android-tv).

## En cas de problème

- **Du son mais pas d'image** (machine virtuelle, bureau à distance, pilote très ancien) : MilfTV a besoin de l'accélération graphique Direct3D 11. Mettez à jour le pilote de votre carte graphique.
- **La fenêtre ne s'affiche pas** : MilfTV repasse de lui-même en mode d'affichage compatible au démarrage suivant. Vous pouvez aussi le lancer avec `MilfTV.exe --safe-mode`.
- **« Le certificat de sécurité du serveur n'est pas valide »** : votre fournisseur utilise un certificat HTTPS non valide. Si vous lui faites confiance, cochez « Accepter un certificat non valide » dans les options avancées de la source ; sur un réseau public, la connexion à ce serveur pourrait alors être interceptée.
- **Une chaîne ne se lance pas** : vérifiez-la dans un autre lecteur ; MilfTV relance automatiquement les directs jusqu'à 5 fois en 2 minutes.
- **Android : « Application non installée »** : une version de MilfTV signée avec une autre clé est déjà installée (version de test, par exemple). Exportez une sauvegarde, désinstallez-la, puis installez le nouvel APK.
- **Android : l'enregistrement s'arrête quand l'appli passe en arrière-plan** : autorisez les notifications de MilfTV et, si votre appareil a un mode d'économie d'énergie agressif, excluez MilfTV de l'optimisation de la batterie.
- **Mots de passe à ressaisir** : MilfTV vous prévient s'il ne peut pas déchiffrer les mots de passe enregistrés (données copiées depuis un autre appareil, clé de chiffrement réinitialisée) ; ressaisissez-les dans Paramètres › Sources IPTV.
- **Signaler un problème depuis l'appli** : Paramètres › Données et à propos › Signaler un problème prépare un signalement pré-rempli sur GitHub (compte GitHub nécessaire), avec les informations techniques, et enregistre un journal à joindre où les adresses des serveurs, les noms des profils et des sources et les identifiants sont masqués. Sur Android TV, scannez le QR code avec votre téléphone. Après un plantage, MilfTV propose de le signaler au démarrage suivant.
- **Journaux** : Paramètres › Données et à propos › Ouvrir le dossier des journaux. Joignez le dernier journal à votre signalement après l'avoir parcouru : il peut mentionner l'adresse de votre serveur.

## Compiler depuis les sources

**Windows.** Prérequis : Windows, le [SDK .NET 10](https://dotnet.microsoft.com/download) et le runtime WebView2.

1. Téléchargez une version de **libmpv** (`mpv-dev-x86_64-*.7z` sur [shinchiro/mpv-winbuild-cmake](https://github.com/shinchiro/mpv-winbuild-cmake/releases)) et copiez `libmpv-2.dll` dans `native/`. Avec environ 120 Mo, elle est trop volumineuse pour le dépôt. `native/vulkan-1.dll` (chargeur Vulkan de Khronos) y est déjà. Pour la version **ARM64** (PC Windows sur ARM), placez la `libmpv-2.dll` de `mpv-dev-aarch64-*.7z` dans `native/arm64/` (son chargeur Vulkan ARM64 y est déjà) et lancez `release.ps1` avec `-Arch arm64` : elle a ses propres canaux de mise à jour.
2. Compilez et lancez :

```powershell
dotnet build src/MilfTV -c Debug
```

3. Version de publication avec le programme d'installation (Velopack, restauré par `dotnet tool restore`) :

```powershell
.\build\release.ps1 -UpdateRepo https://github.com/MilFister/MilfTV -Version 1.0.0-beta.5 -Channel beta
```

`build\release.ps1` publie un exécutable unique, construit le programme d'installation, la version portable et les paquets de mise à jour dans `artifacts\releases`, joint les notes de version, et peut publier sur GitHub (`-Upload`, avec `$env:GITHUB_TOKEN`) ou signer les fichiers (`-SignParams`, `-AzureSignFile`). `build\changelog.ps1` régénère les fichiers `CHANGELOG` à partir de `src/MilfTV/Assets/changelog.json`, que l'application affiche aussi.

**Android et Android TV.** Prérequis : le SDK .NET 10 avec la charge de travail Android (`dotnet workload install android`), le SDK Android (API 36) et le JDK 17.

1. Téléchargez **libmpv-android** 1.1.0 (`libmpv-1.1.0.aar`, Maven Central `dev.jdtech.mpv:libmpv`) dans `native/android/`.
2. Créez une fois la clé de signature des versions publiées : `build\new-android-key.ps1` demande un mot de passe et range la clé dans `%USERPROFILE%\.milftv-signing`, hors du dépôt. Gardez-en une copie : sans elle, aucune mise à jour ne pourra s'installer par-dessus une version déjà installée. Sans clé, l'APK est signé avec la clé de test d'Android (un avertissement le rappelle).
3. Construisez les APK (indiquez `-p:AndroidSdkDirectory=…` et `-p:JavaSdkDirectory=…` si le SDK et le JDK ne sont pas aux emplacements par défaut) :

```powershell
dotnet publish src/MilfTV.Android -c Release
```

```powershell
dotnet publish src/MilfTV.AndroidTV -c Release
```

Le numéro de version interne d'Android (versionCode) est calculé à partir de `<Version>` (`src\AndroidRelease.props`) ; la signature y est configurée aussi.

| Dossier | Contenu |
|---|---|
| `src/MilfTV/Core` | Modèles, état central, mises à jour, sauvegarde, configuration distante (`RemoteConfig`), diffusion (`Cast`) |
| `src/MilfTV/Providers` | Sources Xtream, M3U et Stalker |
| `src/MilfTV/Epg` | Guide TV XMLTV |
| `src/MilfTV/Player` | Liaison avec libmpv et surface vidéo |
| `src/MilfTV/Recording` | Enregistrements |
| `src/MilfTV/Theming` | Thèmes, atelier de thème, feuille de style |
| `src/MilfTV/ViewModels`, `Views`, `Controls` | Interface (Avalonia, MVVM) |
| `src/MilfTV/Assets/i18n` | Traductions (6 langues) |
| `src/MilfTV.Android` | Version Android : activité, services du système, interface mobile ; reprend le code de `src/MilfTV` |
| `src/MilfTV.AndroidTV` | Version Android TV : interface pour la télécommande, bannière du lanceur |

Construit avec [Avalonia](https://avaloniaui.net), [mpv](https://mpv.io), [Velopack](https://velopack.io) et [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet).

## Notes de version

Voir [CHANGELOG.fr.md](CHANGELOG.fr.md), également disponibles dans l'application (Paramètres › Données et à propos › Notes de version).

## Licence

MilfTV est un logiciel libre distribué sous la [GNU General Public License](LICENSE), version 3 ou (à votre choix) toute version ultérieure (GPL-3.0-or-later). Il inclut des composants tiers (libmpv, libmpv-android et FFmpeg, le chargeur Vulkan, Avalonia, SkiaSharp, SSH.NET…), listés avec leurs licences dans [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

Ce produit utilise l'API TMDB mais n'est ni approuvé ni certifié par TMDB.
