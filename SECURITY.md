# Security policy / Politique de sécurité

[English](#english) · [Français](#français)

## English

### Supported versions

Only the latest version (stable or beta) receives fixes, on every platform: Windows (x64 and ARM64), Android and Android TV.

### Reporting a vulnerability

Please do not open a public issue. Use [Report a vulnerability](https://github.com/MilFister/MilfTV/security/advisories/new) (Security tab) to report it privately, with:
- the version and platform concerned (Settings › Data and about);
- the steps to reproduce it, and a test file if needed (playlist, backup, theme…);
- what an attacker could achieve.

Never include real IPTV credentials, server addresses or personal logs in a report. Please leave time for a fix to be published before disclosing the issue.

### Scope

In scope, among others: anything that lets an IPTV source, a playlist, a TV guide, a backup file, a theme file, a remote configuration storage or a device on the local network (casting) make MilfTV read or write files, contact a network share, run code, leak passwords, bypass certificate checks or crash repeatedly.

Out of scope: the content served by IPTV providers; parental control bypassed by someone who can use your Windows session or edit the app's files (this limit is documented in the README); attacks that require an already compromised device.

### How MilfTV protects your data

- **Passwords**: source passwords and the TMDB key are encrypted with your Windows account (DPAPI) or with an Android Keystore key bound to the device. Profile passwords and the parental PIN are stored as hashes only.
- **Connections**: HTTPS certificates are checked for providers, streams (including in the video engine), TV guides and remote storage. "Accept an invalid certificate" is an explicit choice made per source, and only applies to that source's server.
- **Untrusted input**: playlists, guides, portals, backups, themes and remote configurations are treated as untrusted: network shares and internal video engine protocols are refused, downloaded documents and files have size limits, and only recording files can be deleted.
- **Remote configuration**: encrypted end to end with AES-256-GCM, with a key derived from your password (PBKDF2-SHA256, 600,000 iterations); the password never leaves the device. An older copy put back into the storage is refused, and the SFTP server key must be confirmed before the password is sent.
- **Backups**: with a backup password, passwords and server addresses are encrypted (AES-256-GCM, PBKDF2-SHA256).
- **Android**: data stays in the app's private storage, excluded from cloud backup and device transfer; the background service only runs while a recording is in progress or scheduled.

### Verifying a download

**Android.** The APKs are signed with the project key. Check the signature with `apksigner verify --print-certs MilfTV-<version>-android.apk` (Android SDK build tools): the certificate's SHA-256 digest must be:

```
dd6eebc5b2892d9e89f24a293f10559ef37c230da478df38f02556a190b2c023
```

If it differs, do not install the file.

**Windows.** The installer is not code-signed yet (see the README about SmartScreen). Download it only from the project's [Releases](https://github.com/MilFister/MilfTV/releases) page; automatic updates are downloaded from the same place over HTTPS.

## Français

### Versions prises en charge

Seule la dernière version (stable ou bêta) reçoit des correctifs, sur toutes les plateformes : Windows (x64 et ARM64), Android et Android TV.

### Signaler une faille

Merci de ne pas ouvrir de ticket public. Utilisez [Report a vulnerability](https://github.com/MilFister/MilfTV/security/advisories/new) (onglet Security) pour la signaler de façon privée, avec :
- la version et la plateforme concernées (Paramètres › Données et à propos) ;
- les étapes pour la reproduire, et un fichier de test si besoin (playlist, sauvegarde, thème…) ;
- ce qu'un attaquant pourrait obtenir.

N'incluez jamais de vrais identifiants IPTV, d'adresses de serveur ni de journaux personnels dans un signalement. Laissez le temps de publier un correctif avant de divulguer le problème.

### Périmètre

Concerné, entre autres : tout ce qui permet à une source IPTV, une playlist, un guide TV, un fichier de sauvegarde, un fichier de thème, un stockage de configuration distante ou un appareil du réseau local (diffusion) de faire lire ou écrire des fichiers à MilfTV, de lui faire contacter un partage réseau, exécuter du code, divulguer des mots de passe, contourner la vérification des certificats ou planter de façon répétée.

Non concerné : le contenu servi par les fournisseurs IPTV ; le contrôle parental contourné par une personne qui utilise votre session Windows ou modifie les fichiers de l'application (cette limite est indiquée dans le README) ; les attaques qui supposent un appareil déjà compromis.

### Comment MilfTV protège vos données

- **Mots de passe** : les mots de passe des sources et la clé TMDB sont chiffrés avec votre compte Windows (DPAPI) ou avec une clé du Keystore d'Android liée à l'appareil. Les mots de passe des profils et le code parental ne sont conservés que sous forme d'empreintes.
- **Connexions** : les certificats HTTPS sont vérifiés pour les fournisseurs, les flux (y compris dans le moteur vidéo), les guides TV et les stockages distants. « Accepter un certificat non valide » est un choix explicite, fait source par source, qui ne vaut que pour le serveur de cette source.
- **Données non fiables** : playlists, guides, portails, sauvegardes, thèmes et configurations distantes sont traités comme non fiables : partages réseau et protocoles internes du moteur vidéo refusés, taille limitée des documents et fichiers téléchargés, et seuls des fichiers d'enregistrement peuvent être supprimés.
- **Configuration distante** : chiffrée de bout en bout en AES-256-GCM, avec une clé dérivée de votre mot de passe (PBKDF2-SHA256, 600 000 itérations) ; le mot de passe ne quitte jamais l'appareil. Une ancienne copie remise dans le stockage est refusée, et la clé du serveur SFTP doit être confirmée avant l'envoi du mot de passe.
- **Sauvegardes** : avec un mot de passe de sauvegarde, les mots de passe et les adresses des serveurs sont chiffrés (AES-256-GCM, PBKDF2-SHA256).
- **Android** : les données restent dans l'espace privé de l'application, exclues de la sauvegarde dans le cloud et du transfert vers un autre appareil ; le service d'arrière-plan ne tourne que pendant un enregistrement en cours ou programmé.

### Vérifier un téléchargement

**Android.** Les APK sont signés avec la clé du projet. Vérifiez la signature avec `apksigner verify --print-certs MilfTV-<version>-android.apk` (outils de compilation du SDK Android) : l'empreinte SHA-256 du certificat doit être :

```
dd6eebc5b2892d9e89f24a293f10559ef37c230da478df38f02556a190b2c023
```

Si elle diffère, n'installez pas le fichier.

**Windows.** Le programme d'installation n'est pas encore signé (voir le README au sujet de SmartScreen). Téléchargez-le uniquement depuis la page [Releases](https://github.com/MilFister/MilfTV/releases) du projet ; les mises à jour automatiques viennent du même endroit, en HTTPS.
