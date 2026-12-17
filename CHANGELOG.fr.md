# MilfTV - Notes de version

[English](CHANGELOG.md) | [Français](CHANGELOG.fr.md) | [Español](CHANGELOG.es.md) | [Deutsch](CHANGELOG.de.md) | [Italiano](CHANGELOG.it.md) | [Português](CHANGELOG.pt.md)

Toutes les modifications notables de MilfTV, la plus récente en premier.

## 1.0.0-beta.5

*Publiée le 2026-12-17*

Boutons Précédent et Suivant dans le lecteur : changez de chaîne en direct, ou d'épisode dans une série, d'une saison à l'autre.

### Nouveautés

- Boutons Précédent et Suivant dans le lecteur, de part et d'autre de Reculer / Avancer : en direct, ils passent à la chaîne voisine dans la liste en cours ; dans une série, à l'épisode voisin, y compris au début ou à la fin d'une saison. Raccourcis : Pg préc. / Pg suiv., et les touches Piste précédente / suivante des claviers multimédias et des télécommandes.

### Changements

- À la fin du dernier épisode d'une saison, l'épisode suivant proposé est le premier de la saison suivante.
- Le bouton qui revient à la chaîne regardée juste avant (touche Z) s'appelle désormais « Dernière chaîne regardée », pour ne pas le confondre avec les nouveaux boutons.

## 1.0.0-beta.4

*Publiée le 2026-12-05*

Signalez un problème ou proposez une idée depuis l'application : un formulaire prépare le signalement sur GitHub, avec les informations techniques et un journal où vos adresses et identifiants sont masqués ; sur Android TV, un QR code à scanner avec votre téléphone.

### Nouveautés

- Signaler un problème et Proposer une idée (Paramètres › Données et à propos) : titre, description et informations techniques (version, système, appareil, réglages vidéo, types de sources, jamais d'adresse ni d'identifiant), affichées avant l'envoi. « Ouvrir sur GitHub » ouvre le signalement déjà rempli dans le navigateur : il ne reste qu'à se connecter et à valider.
- Journal à joindre : « Enregistrer le journal » prépare une copie de la fin du journal où sont masqués les adresses des serveurs, les adresses IP et MAC, les e-mails, les noms des profils et des sources et les identifiants. Elle sert aussi sous Android, où le journal n'était pas accessible.
- Android TV et appareils sans navigateur : un QR code ouvre le signalement pré-rempli sur votre téléphone. Sur l'écran « Lecture impossible », le bouton Signaler reprend le type de contenu et le message d'erreur ; et si MilfTV s'est fermé sur une erreur, une notification propose de la signaler au démarrage suivant.

### Changements

- La playlist gratuite « TV gratuite France » n'est plus ajoutée d'office aux profils sans source : MilfTV est uniquement un lecteur et ne fournit aucune chaîne. Un profil sans source arrive sur l'écran d'accueil, qui propose d'en ajouter une. Les profils qui ont déjà cette playlist la gardent : supprimez-la dans Paramètres › Sources IPTV si vous ne l'utilisez pas.
- Licence précisée : MilfTV est distribué sous la GPL, version 3 ou toute version ultérieure (GPL-3.0-or-later). Les mentions de licence indiquent maintenant les versions exactes de libmpv livrées sous Windows et Android, et où trouver leur code source. Le code source complet de libmpv pour Windows est joint à cette version.

### Corrections

- Une série terminée quitte « Vos séries en cours » de l'accueil dès la fin de son dernier épisode, même lancé depuis l'accueil ; il fallait auparavant ouvrir sa fiche puis redémarrer MilfTV. De même, une série marquée vue (ou de nouveau en cours) depuis sa fiche est mise à jour aussitôt sur l'accueil.

## 1.0.0-beta.3

*Publiée le 2026-11-29*

Configuration distante : partagez vos sources, profils, historique et listes entre vos appareils, chiffrés par un mot de passe. Thèmes complets et atelier de thème : menu, fond, polices, effets, feuille de style, et un accueil que vous composez par glisser-déposer. Et aussi : MilfTV arrive sur Android, pour téléphones, tablettes et téléviseurs (Android TV, pilotée à la télécommande), diffusion vers un Chromecast ou un téléviseur DLNA, saison et épisode de vos séries sur l'accueil, et lien vers le code source sur GitHub.

### Nouveautés

- Configuration distante (Paramètres › Données et à propos) : partagez vos sources IPTV, profils, préférences, contrôle parental, historique, Ma liste et favoris entre vos appareils. Elle est gardée où vous voulez : dossier local ou réseau (NAS, partage SMB, NFS monté), dossier synchronisé par OneDrive, Google Drive ou Dropbox, serveur WebDAV (Nextcloud, Synology…), FTP/FTPS ou SFTP (mot de passe ou clé privée).
- Chiffrée de bout en bout avec un mot de passe choisi à sa création, et demandé à chaque ouverture de MilfTV, une fois par appareil, ou tous les 7 ou 30 jours, selon votre choix. Chaque appareil en garde une copie locale, utilisée si le stockage ne répond pas, et les modifications faites sur plusieurs appareils sont fusionnées.
- Diffusion vers un téléviseur : dans le lecteur, le bouton Diffuser envoie la chaîne, le film ou l'épisode à un Chromecast, un téléviseur Google TV ou un téléviseur connecté DLNA (Samsung, LG, Sony, Philips…) du même réseau. MilfTV sert alors de télécommande : lecture, pause, avance, volume et reprise là où vous en étiez. Tant que la diffusion est active, tout ce que vous lancez part sur le téléviseur. Sur Windows comme sur Android.
- Version Android pour téléphones et tablettes (Android 8.0 ou plus récent) : le même catalogue, le même lecteur, les profils, le guide TV, les enregistrements, la diffusion et la configuration distante que sous Windows, dans une interface tactile avec barre de navigation en bas. La vidéo passe en plein écran à l'horizontale, les mots de passe sont chiffrés par le Keystore d'Android, et la sauvegarde et la restauration passent par le sélecteur de fichiers du système. L'APK s'installe depuis la page Releases du projet.
- Version Android TV : une application à part, pensée pour la télécommande, qui s'installe à côté de la version téléphone, avec ses propres données. Elle apparaît dans la rangée des applications du téléviseur ; le menu latéral se déplie quand on y revient, l'élément sélectionné est bien visible, et les flèches parcourent les rangées, les grilles, les fiches et le guide. Dans le lecteur, commandes masquées : Gauche recule de 10 s, Droite avance de 30 s, Haut et Bas changent de chaîne en direct, OK affiche les commandes ; Retour referme d'abord les panneaux et les commandes, puis le lecteur. Le choix de la source et du profil se fait dans une fenêtre adaptée à la télécommande.
- Guide des programmes au clavier et à la télécommande : Haut et Bas changent de chaîne, Gauche et Droite passent au programme précédent ou suivant, Entrée sélectionne le programme puis, une seconde fois, lance la chaîne s'il est en cours.
- Onze styles d'interface (Paramètres › Apparence et langue › Thème) : Cinéma, Verre, Constellation, Horizon, Néon, Électrique, Agrume, Studio, Mosaïque, Rétro et Papier. Chacun change bien plus que les couleurs : place du menu (à gauche, en icônes seules ou en haut), fond en dégradé, polices, effets au survol des affiches et disposition de l'accueil. Certains reprennent l'allure générale des grandes plateformes de vidéo, sous leurs propres noms et couleurs ; Mosaïque, Rétro et Papier montrent ce qu'un thème peut faire d'autre.
- Atelier de thème : créez un thème complet, onglet par onglet — couleurs des versions sombre et claire, polices et taille de l'interface, fond d'écran (dégradé ou image intégrée, assombrie et floutée), effets (survol, ombres, animations), menu (place, ordre, noms, entrées masquées) — avec un aperçu en direct sur toute l'application. Pour aller plus loin, une feuille de style proche du CSS règle chaque élément (affiches, bandeau, boutons, menu…), avec sa référence intégrée, des exemples à insérer et ses erreurs signalées ligne par ligne. Exportez le thème dans un fichier .milftv-theme, importez ceux des autres et partagez vos créations sur la page GitHub de MilfTV.
- Accueil sur mesure : « Personnaliser l'accueil » transforme l'accueil en grille de blocs à déplacer par glisser-déposer, à la souris comme au doigt. Placez les blocs côte à côte et réglez leur largeur, ajoutez ou retirez-en (mise en avant, reprises, séries en cours, Ma liste, suggestions, chaînes favorites ou récentes, nouveautés, raccourcis…) et choisissez pour chacun son titre, ses vignettes (affiches, larges ou petites), sa taille et sa présentation (rangée ou grille). La disposition est enregistrée dans le thème et voyage avec lui.
- Séries en cours : l'accueil montre où vous en êtes — « S2 · É5 » sur l'affiche, « Saison 2 · Épisode 5 » dessous, avec le temps restant ou « Épisode terminé » — dans Reprendre la lecture comme dans Vos séries en cours.
- Changement de thème en douceur : le passage du thème sombre au thème clair, et inversement, ainsi que le changement de thème graphique se font maintenant en fondu enchaîné. Pas de fondu si les effets d'animation sont désactivés dans Windows.
- Lien vers le code source de MilfTV sur GitHub dans Paramètres › Données et à propos.
- Déjà vu en un coup d'œil : sur les fiches, la case coche d'un film vu devient verte, comme les boutons d'une série, d'une saison ou d'un épisode marqués comme vus. Avec un thème vert (Émeraude…), c'est exactement le vert du thème.
- Chaîne précédente et numéro de chaîne : la touche Z (ou le nouveau bouton du lecteur) ramène à la chaîne regardée juste avant, et taper un numéro au clavier ou à la télécommande lance la chaîne correspondante (« Aucune chaîne n° 99 » si elle n'existe pas).
- Films et séries : nouveau filtre « En cours », à côté de « Déjà vus » et « Pas encore vus », pour retrouver ce que vous avez commencé sans le finir.
- Android : les flux HLS s'enregistrent aussi, depuis le lecteur ou le guide TV, y compris chiffrés en AES-128, dans la qualité choisie dans Paramètres › Enregistrements. Les flux protégés par DRM, en segments fMP4 ou au son diffusé à part ne peuvent pas l'être : un message l'explique.

### Corrections

- Navigation beaucoup plus fluide, surtout avec un gros catalogue : les pages déjà ouvertes (Accueil, Films, Séries, TV en direct, Guide TV, Paramètres) se réaffichent aussitôt au lieu d'être reconstruites, les affiches sont environ 5 fois plus légères, les rangées de l'accueil ne créent que les vignettes visibles, le défilement de la grille des films et séries ne saccade plus, et la recherche dans une liste attend la fin de la frappe. Sous Windows, le code de l'application est désormais précompilé : la fenêtre est prête deux fois plus vite au démarrage.
- Sous les affiches des rangées (accueil, fiches), la dernière ligne de texte — année, saison et épisode, temps restant — n'est plus coupée.
- La fenêtre se déplace en la saisissant n'importe où dans la barre du haut, et plus seulement par le logo, comme pendant la lecture ; un double-clic l'agrandit ou la rétablit.
- Android : la flèche de retour du lecteur ferme la vidéo. Elle la laissait figée à l'écran, sans commandes, et il fallait forcer la fermeture de l'application.
- Lecteur : les bandes du haut et du bas et le pointeur se masquent de façon fiable quand la souris ne bouge plus, en plein écran comme en fenêtre (elles pouvaient rester affichées pendant toute la lecture). Le délai se règle dans Paramètres › Lecture et vidéo (3 s par défaut) ; elles restent affichées tant que le pointeur est posé sur un bouton.
- Android : la sauvegarde et la restauration fonctionnent (le choix du fichier ne faisait rien), comme le choix d'une playlist M3U sur l'appareil ; les enregistrements se relisent.
- Android TV : pendant la lecture, un appui sur Retour ne ferme plus à la fois la vidéo et la page. Sur téléphone et téléviseur, revenir à l'écran d'accueil du système met toujours la lecture en pause, même pendant un chargement.
- Sécurité : le certificat des flux https est vérifié, sous Windows comme sous Android (une source réglée pour accepter un certificat invalide garde ce choix). Une sauvegarde ou une configuration distante piégée ne peut plus faire contacter un partage réseau, supprimer un fichier ni faire planter l'application avec un thème malformé.
- Guide TV au clavier et à la télécommande : plus d'erreur après un changement de catégorie ou de jour. Les pages quittées libèrent leurs ressources : moins de travail en arrière-plan après quelques allers-retours.
- Configuration distante : une ancienne copie remise dans le stockage est refusée (elle aurait ramené l'ancien code parental et les anciens profils), et le fichier ne peut plus assouplir la règle du mot de passe. L'historique, « Ma liste » et les favoris venus d'un autre appareil apparaissent aussitôt, sans redémarrer.
- Lecteur, accueil et enregistrements : après un changement de chaîne rapide, le programme affiché est bien celui de la chaîne regardée ; l'accueil se met à jour sans tout reconstruire (plus fluide) ; « Annuler » arrête un enregistrement lancé depuis le lecteur, et une annulation n'est plus notée comme un échec.
- Android : les enregistrements continuent appli en arrière-plan ou écran éteint (notification « Enregistrement en cours »), et l'enregistrement depuis le lecteur écrit enfin un fichier (flux MPEG-TS et HLS). La vidéo se met en pause pendant un appel, quand une autre appli prend le son ou quand le casque est débranché. Retour referme d'abord un menu ouvert, et le direct différé dispose de toute la durée réglée.
- Android : compatible avec les appareils Android 16 qui utilisent des pages mémoire de 16 Ko (bibliothèque de dessin mise à jour, comme l'exige Google Play).
- Sécurité, suite : en SFTP, l'empreinte de la clé du serveur s'affiche au premier contact et doit être confirmée avant l'envoi du mot de passe ; en FTP passif, MilfTV ne se connecte qu'à l'adresse du serveur ; la recherche de téléviseurs ignore les réponses qui désignent un autre appareil ou une adresse hors du réseau local ; une sauvegarde protégée par mot de passe chiffre aussi les adresses des serveurs ; une image de fond ou d'avatar démesurée est refusée.
- Android : si les mots de passe enregistrés ne peuvent plus être déchiffrés (données copiées d'un autre appareil, clé de chiffrement réinitialisée), MilfTV le signale pour qu'on les ressaisisse ; les données de l'application sont exclues de la sauvegarde Google et du transfert vers un nouvel appareil, où elles seraient illisibles ; « Licences des composants » s'ouvre dans Paramètres › Données et à propos ; le stockage « Dossier » de la configuration distante, inutilisable sur Android, n'est plus proposé.
- Lecteur et diffusion : quand la vidéo est arrêtée depuis le téléviseur, la barre de diffusion disparaît et la position est enregistrée (vue seulement si l'arrêt intervient près de la fin) ; « Vous regardez toujours ? » ne reste plus affiché à l'ouverture d'une autre vidéo ; en anglais, les dates suivent l'ordre anglais (Monday, March 3).

## 1.0.0-beta.2

*Publiée le 2026-11-24*

Mise à jour de sécurité, à la suite d'un audit complet de l'application, avec des nouveautés : informations sur le média dans les fiches et les aperçus, fiche des programmes au survol des chaînes, saison ou série entière marquée comme vue d'un coup, raccourci sur le bureau au choix, et une version native pour les PC Windows sur ARM. Elle est recommandée à tous.

### Nouveautés

- Dans la liste des chaînes du lecteur, laissez la souris un instant sur une chaîne pour voir sa fiche : le programme en cours (horaire, progression, temps restant, genre, épisode, résumé et image quand le guide les fournit) et les programmes suivants. Elle suit le réglage « Aperçu au survol » et son délai, comme les affiches.
- Séries : marquez d'un coup toute une saison ou toute la série comme vue (ou non vue), avec les boutons de la fiche de la série. Le menu d'une affiche de série (clic droit) propose aussi « Marquer toute la série comme vue ». Le bouton de lecture repart alors du premier épisode non vu.
- Installation : le raccourci sur le bureau n'est plus imposé. Au premier lancement, MilfTV vous demande si vous en voulez un, et vous pouvez l'ajouter ou le retirer à tout moment dans Paramètres › Données et à propos. Il est retiré à la désinstallation. Le raccourci du menu Démarrer est toujours créé.
- Accueil : les rangées horizontales se font défiler plus facilement. Leur ascenseur a été redessiné aux couleurs de l'application (une poignée à la couleur d'accent, qui s'épaissit au survol) et reste toujours visible, des flèches apparaissent au survol pour avancer d'un écran, et vous pouvez faire glisser une rangée sur le côté avec la souris (clic gauche maintenu, même sur une affiche). Il en va de même pour Distribution et Dans la même catégorie sur les fiches.
- Mini-lecteur : réglez le volume directement, avec un curseur à côté du bouton du son (et le pourcentage quand la place le permet), ou avec la molette de la souris sur le mini-lecteur.
- Fiches des films et des séries : informations sur le média. Des pastilles sous le titre (4K, HDR, HEVC, 5.1, langues) et une section Informations sur le média : résolution, vidéo, audio, langues audio, sous-titres, durée, débit, format et langue originale. Votre fournisseur les indique, et la première lecture les complète (toutes les langues audio et les sous-titres). Pour les séries, chaque épisode a sa ligne technique et la fiche résume la saison.
- Tous les ascenseurs de l'application adoptent le nouveau style : une piste discrète et une poignée à la couleur d'accent, qui s'épaissit au survol.
- Aperçu au survol des affiches : il montre aussi les informations sur le média (résolution, HDR, codec, son, langues) et, pour les séries, la durée d'un épisode.
- Lecture automatique : choisissez quand démarre le compte à rebours de l'épisode suivant (Paramètres › Lecture automatique) : à la fin de l'épisode, comme avant, ou avant la fin, pendant le générique, pour que l'épisode suivant commence dès la fin. Le compte à rebours peut maintenant durer jusqu'à 60 secondes.
- Windows sur ARM : une version ARM64 native pour les PC à processeur Snapdragon et autres puces ARM, avec son propre programme d'installation et ses propres mises à jour automatiques.

### Sécurité

- Les adresses de flux des playlists et des portails sont désormais vérifiées : les partages réseau et les protocoles internes du moteur vidéo sont refusés. Une playlist malveillante ne peut plus faire envoyer par Windows l'empreinte du mot de passe de votre compte à un serveur inconnu.
- Les certificats HTTPS des serveurs IPTV sont désormais vérifiés. Si votre fournisseur utilise un certificat non valide, cochez « Accepter un certificat non valide » dans les options avancées de la source (déconseillé).
- Les identifiants, mots de passe et jetons sont masqués dans le journal : il peut être joint à un signalement de bug.
- Le code parental est conservé sous forme d'empreinte salée, et les erreurs répétées de code ou de mot de passe de profil imposent désormais une attente croissante (de 5 secondes à 5 minutes).
- Les playlists, catalogues ou guides TV démesurés sont refusés au lieu de saturer la mémoire.
- Le lecteur de bandes-annonces refuse les téléchargements et les demandes d'accès à la caméra, au micro, à la position ou aux notifications.
- Les outils de test ne sont plus inclus dans les versions publiées.
- Avant une restauration, les serveurs des sources de la sauvegarde et, s'il y en a un, son dossier réseau d'enregistrement sont affichés.

### Corrections

- Le titre « Qui regarde ? » suit le changement de langue.
- Dans Ma liste, « Marquer comme vu » ne faisait rien sur une série : tous ses épisodes sont maintenant marqués.

## 1.0.0-beta.1

*Publiée le 2026-11-23*

Première bêta publique de MilfTV, un lecteur IPTV pour Windows. Cette version rassemble tout ce qui a été construit jusqu'ici ; voici le tour complet de ce qu'elle sait faire. Comme toute bêta, elle peut encore contenir des erreurs : signalez-les dans l'onglet Issues sur GitHub.

### Sources IPTV

- Comptes Xtream Codes (serveur, identifiant, mot de passe), playlists M3U/M3U8 (lien web ou fichier) et portails MAC/Stalker (bêta).
- Chaque profil a ses propres sources, privées ou partagées avec les autres profils ; seul le profil qui a ajouté une source peut la modifier.
- Un profil sans aucune source reçoit automatiquement la playlist gratuite « TV gratuite France » (environ 230 chaînes françaises gratuites du projet iptv-org).
- Les mots de passe des sources sont chiffrés avec votre compte Windows.

### TV en direct et guide TV

- Chaînes par catégorie avec le programme en cours et sa progression ; fiche de chaîne avec ce qui passe maintenant et ensuite.
- Guide TV (XMLTV) en grille, fourni par la source ou depuis une adresse de votre choix.
- Direct différé : mettez en pause, revenez en arrière et rattrapez le direct (mémoire de 60 minutes par défaut).
- Chaînes favorites et chaînes regardées récemment.

### Films et séries

- Grilles d'affiches avec catégories, tri et filtre Tout / Pas encore vus / Déjà vus, badge « Vu » et barre de progression.
- Fiches détaillées avec résumé, distribution, note et bande-annonce, enrichies par TMDB (clé gratuite à saisir dans les Paramètres).
- Séries : saisons et épisodes avec vignettes ; l'épisode suivant démarre tout seul, avec compte à rebours et question « Toujours là ? ».
- Laissez le pointeur un instant sur une affiche pour voir un aperçu avec sa bande-annonce, un bouton son et un curseur de volume.
- Reprise de la lecture là où vous vous étiez arrêté ; historique et Ma liste propres à chaque profil.

### Lecteur

- Moteur mpv : décodage matériel, sources 4K et HDR, mode « Image haute qualité » avec atténuation des bandes dans les dégradés.
- Affichage fluide qui suit la fréquence de l'écran, avec retour automatique à un mode compatible sur les PC où il ne fonctionne pas.
- Piste audio, sous-titres, périphérique de sortie audio, format d'image, vitesse et volume jusqu'à 150 %.
- Menu du clic droit sur la vidéo et panneau d'informations de lecture en direct (codec, définition, débit, images perdues…).
- Glissez la vidéo pour déplacer la fenêtre, double-cliquez pour le plein écran, raccourcis clavier (Espace, flèches, F, M, R…).
- Les directs qui coupent sont relancés automatiquement.

### Mini-lecteur

- La vidéo continue dans une fenêtre flottante pendant que vous naviguez dans l'application.
- Déplacez-le où vous voulez et redimensionnez-le par ses bords et ses coins ; au survol, ses commandes apparaissent (lecture/pause, sauts, son, retour au lecteur complet, arrêt).

### Enregistrements

- Enregistrement immédiat depuis le lecteur et enregistrements programmés depuis le guide TV.
- Format TS, MKV ou MP4, choix de la qualité pour les flux multi-débits, nom des fichiers à votre goût, arrêt automatique à la fin du programme.
- Garde-fous : espace disque minimal, limite d'enregistrements simultanés (les suivants attendent leur tour), PC maintenu éveillé, confirmation avant de fermer, alerte si le fichier n'avance plus.

### Profils et contrôle parental

- Plusieurs profils, chacun avec son avatar (émoji ou image), sa couleur, un mot de passe facultatif et ses préférences (thème, langue, tableau de bord, historique…).
- Profils enfants : contenus adultes masqués, code parental exigé pour modifier les réglages protégés ou le type de profil.
- Catégories verrouillées, verrouillage automatique des catégories adultes, paramètres protégés par le code.
- Menu du profil en bas à gauche : modifier le profil, changer de profil, se déconnecter.

### Interface

- Disponible en 6 langues : français, anglais, espagnol, allemand, italien et portugais.
- Thèmes clair et sombre avec couleur au choix ; tableau de bord de l'accueil personnalisable.
- Recherche dans les chaînes, films, séries et programmes (Ctrl+F).
- Paramètres organisés en rubriques, avec une recherche.

### Installation, mises à jour et sauvegarde

- Programme d'installation en un clic, sans droits administrateur ; une version portable est aussi disponible.
- Mises à jour automatiques depuis GitHub, installées à la fermeture de MilfTV pour ne rien interrompre ; canaux Stable et Bêta, avec retour au Stable à tout moment.
- Sauvegarde et restauration de la configuration (profils, sources, réglages, historique, Ma liste…), avec un mot de passe facultatif pour la transférer sur un autre PC.
- Notes de version dans l'application (Paramètres › Données et à propos › Notes de version).

### Limites connues

- Windows 10 et 11 en 64 bits uniquement.
- Les contenus HDR sont affichés en SDR (conversion des tons).
- Le programme d'installation n'est pas encore signé : au premier lancement, Windows SmartScreen peut afficher un avertissement (cliquez sur « Informations complémentaires », puis « Exécuter quand même »).
- Les enregistrements ne se font que si MilfTV est ouvert.
