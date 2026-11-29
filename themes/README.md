# MilfTV themes / Thèmes MilfTV

[English](#english) | [Français](#français)

## English

MilfTV themes are text files with the `.milftv-theme` extension. A theme can change everything you see: colours, fonts and interface size, the background (gradient or image), card effects, the navigation menu (position, order, names), the layout of the home screen, and fine details through a CSS-like style sheet. Create one in the app, export it, share it and import themes made by others.

### Create and share a theme

1. In MilfTV, open **Settings › Appearance and language › Theme**, then click **Create a theme**. The **theme studio** opens, starting from the theme you are using.
2. Go through the tabs: **General** (name, dark/light versions, corners), **Colors**, **Text** (fonts, interface size), **Background**, **Effects**, **Menu**, **Home** and **Style sheet**. Every change applies to the whole app straight away.
3. Save. To compose the home screen, open **Home** and click **Customize home**: drag blocks on the grid, resize them, change their cards. The layout is saved in the theme.
4. Click **Export** (in the studio, or the arrow under the theme in **My themes**) to get the file.
5. To share it, click **Share on GitHub** in MilfTV, or [open a theme proposal](https://github.com/MilFister/MilfTV/issues/new?template=theme.yml) and attach the file. The best ones may be added to the [`community/`](community/) folder and to the themes offered in MilfTV.

To use a theme someone shared, download its file, then click **Import a theme…** in the same place.

### Rules for shared themes

- Use your own name for the theme. Do not reuse the name, logo, typeface or exact colours of a brand, a service or a company. Being *inspired* by a general look (dark cinema room, frosted glass…) is fine; copying it is not.
- Keep text readable: the studio shows the contrast of the text; aim for 4.5:1 or more.
- Background images must be yours or free to share, and are embedded in the file (no web addresses).
- Prefer fonts found on most devices, and give a fallback (`"Georgia, serif"`).
- Shared themes are distributed under the MilfTV licence (GPL-3.0-or-later).

### File format (version 2)

```json
{
  "format": "milftv-theme",
  "version": 2,
  "name": "Sunset",
  "author": "your nickname",
  "radius": 12,
  "dark": { "background": "#141018", "surface": "#221A28", "text": "#F6F2F8", "accent": "#FF7A45" },
  "light": { "background": "#FBF6F2", "surface": "#FFFFFF", "text": "#1E1520", "accent": "#D9541E" },
  "typography": { "display": "Georgia, serif", "text": null, "zoom": 105 },
  "background": { "kind": "gradient", "colors": ["#3A1530", "background"], "angle": 180 },
  "effects": { "hover": "lift", "shadows": true, "motion": "fast" },
  "nav": { "position": "top", "items": [ { "key": "home" }, { "key": "series" }, { "key": "live", "label": "Channels" }, { "key": "guide", "hidden": true } ] },
  "home": { "blocks": [
    { "type": "hero", "line": 0, "span": 12, "size": "l" },
    { "type": "continue", "line": 1, "span": 7, "card": "wide" },
    { "type": "series", "line": 1, "span": 5 },
    { "type": "recentmovies", "line": 2, "arrange": "grid", "card": "mini", "max": 12 }
  ] },
  "css": "card { radius: 4; }\ncard:hover { scale: 1.08; }"
}
```

Only `format`, `name` and one of `dark` / `light` are required; every other part is optional.

- **Colours** — `dark` and `light`: at least one. A theme with only one version keeps it whatever the mode. `background`, `surface`, `text`, `accent` are `#RRGGBB`; the other shades are derived from them. `radius` (0–28) rounds cards, posters, buttons and windows. Advanced: `"colors": { "BorderSubtle": "#…" }` inside `dark` or `light` sets a precise shade (keys: `AppBg`, `AppBgAlt`, `Surface`, `SurfaceHover`, `SurfaceActive`, `SurfaceRaised`, `BorderSubtle`, `BorderStrong`, `TextPrimary`, `TextSecondary`, `TextMuted`, `Accent`, `AccentHover`, `AccentPressed`, `AccentSoft`, `AccentSofter`, `OnAccent`, `Danger`, `Success`, `Warning`, `Live`, `Placeholder`, `PlaceholderText`, `GlassBg`).
- **typography** — `display` (titles) and `text` (everything else): installed font names, comma-separated fallbacks allowed; `zoom`: overall size, 80 to 130 (%).
- **background** — `kind`: `color` (theme background), `gradient` (`colors`: 2–4 colours, `#RRGGBB` or theme colour names such as `accent`, `background`; `angle` in degrees) or `image` (`image`: `data:image/jpeg;base64,…`, embedded; `dim` 0–90 %; `blur` 0–40).
- **effects** — `hover`: `default`, `none`, `zoom`, `lift`, `glow`, `outline`; `shadows`: `true` / `false` (absent = default); `motion`: `default`, `off`, `fast`, `normal`, `slow`.
- **nav** — `position`: `left`, `rail` (icons only) or `top`. On phones the menu stays at the bottom: its first 4 entries are shown, the others are under “More”. `items`: order of the entries (`home`, `live`, `guide`, `movies`, `series`, `favorites`, `recordings`), with an optional `label` and `hidden` (Home cannot be hidden). Missing entries keep their usual place, at the end.
- **home** — blocks on a 12-column grid: `type` (`greeting`, `hero`, `continue`, `series`, `mylist`, `recommended`, `because1`, `because2`, `favchannels`, `recentchannels`, `recentmovies`, `recentseries`, `shortcuts`), `line` (blocks on the same line sit side by side), `span` (3–12 columns), `title`, `showTitle`, `card` (`poster`, `wide`, `mini`), `size` (`s`, `m`, `l`), `arrange` (`rail` or `grid`), `max` (4–40 items). On phones each block takes the full width. Without `home`, the home screen follows the rows chosen in the profile settings.
- **css** — the style sheet, described below (64 KB at most).

A theme only contains colours, text and pictures: nothing in it is ever run, and nothing is downloaded. MilfTV checks every file it imports (a file is limited to 4 MB).

### Style sheet

The style sheet adjusts what the other tabs don't reach. Its syntax looks like CSS:

```css
/* comment */
card { radius: 4; border-width: 0; }
card:hover, tile:hover { scale: 1.08; shadow: 0 16 36 0 alpha(black, 55%); }
@compact {
  hero { height: 360; }
}
```

- A rule: one or more **elements** separated by commas, an optional **state** (`:hover`, `:active`, `:focus`), then `property: value;` pairs.
- **Scopes**: `@compact { … }` (phone screen), `@mobile`, `@desktop`, `@dark`, `@light`.
- Mistakes are reported in the studio, line by line; the rest of the sheet still applies.

**Elements**

| Element | What it is |
| --- | --- |
| `app` | The whole app: `background`, `font-family`, `zoom` |
| `sidebar` | Side menu (bottom bar on phones) |
| `topbar` | Top bar (search; the menu when it is at the top) |
| `panel` | Frames and panels (settings, lists, dialogs) |
| `block` | Home blocks |
| `hero` | Big “spotlight” banner on the home screen |
| `badge` | Badges (“FOR YOU”, “S2 · E5”, “WATCHED”…) |
| `card` | Posters and cards |
| `card-overlay` | Veil and play button when hovering a poster |
| `tile` | Home shortcuts (Live, Guide, Movies & series) |
| `title`, `heading`, `caption` | Page titles, section titles, small secondary texts |
| `hero-title`, `card-title`, `card-subtitle` | Banner title, title and subtitle under a poster |
| `nav-item` | Menu entries (`:active` = current page) |
| `button`, `primary-button` | Secondary and main buttons (`:active` = pressed) |
| `chip` | Choice chips (`:active` = selected) |
| `input`, `search` | Input and search fields (`:focus` = being typed in) |
| `progress` | Progress bars |

**Properties** — boxes (`sidebar`, `topbar`, `panel`, `block`, `hero`, `badge`, `card`, `card-overlay`, `tile`): `background`, `border` (`1 accent`), `border-color`, `border-width`, `radius`, `shadow`, `padding`, `opacity`, `transform`, `scale`, `height`, `min-height`, `width`, `visible`, `blur`, `transition`. Texts: `color`, `font-family`, `font-size`, `font-weight`, `font-style`, `letter-spacing`, `line-height`, `opacity`, `visible`, `transform`, `scale`. Controls: `background`, `color`, `border`, `border-color`, `border-width`, `radius`, `shadow`, `padding`, `font-family`, `font-size`, `font-weight`, `height`, `min-height`, `opacity`, `transform`, `scale`, `visible`.

**Values** — numbers in pixels (`12`, `0 0 1 0` for sides); colours `#RRGGBB`, `#AARRGGBB`, `rgb(…)`, `rgba(…)`, `alpha(accent, 40%)`, `mix(accent, black, 30%)`; gradients `linear-gradient(160deg, accent, background)`, `radial-gradient(accent, transparent)`; shadows `0 8 20 0 black` (x, y, blur, spread, colour; several separated by commas); `transform: scale(1.05) translateY(-4px)`; durations `200ms`; `font-weight` `normal`, `semibold`, `bold`, `black` or 100–950; `visible: false`.

**Theme colours** — `accent`, `accent-hover`, `accent-soft`, `on-accent`, `background`, `background-alt`, `surface`, `surface-hover`, `surface-raised`, `border`, `border-strong`, `text`, `text-secondary`, `muted`, `danger`, `success`, `warning`, `live`, `white`, `black`, `transparent`. They follow the dark or light version in use.

The [`examples/`](examples/) folder contains the styles built into MilfTV (each one shows a different possibility), as a starting point.

## Français

Les thèmes MilfTV sont des fichiers texte d'extension `.milftv-theme`. Un thème peut changer tout ce qui se voit : couleurs, polices et taille de l'interface, fond d'écran (dégradé ou image), effets des affiches, menu de navigation (place, ordre, noms), disposition de l'accueil, et les détails grâce à une feuille de style proche du CSS. Créez-en un dans l'application, exportez-le, partagez-le et importez ceux des autres.

### Créer et partager un thème

1. Dans MilfTV, ouvrez **Paramètres › Apparence et langue › Thème**, puis cliquez sur **Créer un thème**. L'**atelier de thème** s'ouvre, en partant du thème utilisé.
2. Parcourez les onglets : **Général** (nom, versions sombre et claire, arrondis), **Couleurs**, **Texte** (polices, taille de l'interface), **Fond d'écran**, **Effets**, **Menu**, **Accueil** et **Feuille de style**. Chaque changement s'applique aussitôt à toute l'application.
3. Enregistrez. Pour composer l'accueil, ouvrez l'**Accueil** et cliquez sur **Personnaliser l'accueil** : faites glisser les blocs sur la grille, changez leur largeur et leurs vignettes. La disposition est enregistrée dans le thème.
4. Cliquez sur **Exporter** (dans l'atelier, ou la flèche sous le thème dans **Mes thèmes**) pour obtenir le fichier.
5. Pour le partager, cliquez sur **Partager sur GitHub** dans MilfTV, ou [ouvrez une proposition de thème](https://github.com/MilFister/MilfTV/issues/new?template=theme.yml) et joignez le fichier. Les plus réussis pourront rejoindre le dossier [`community/`](community/) et les thèmes proposés dans MilfTV.

Pour utiliser un thème partagé, téléchargez son fichier puis cliquez sur **Importer un thème…** au même endroit.

### Règles pour les thèmes partagés

- Donnez votre propre nom au thème. Ne reprenez pas le nom, le logo, la police ou les couleurs exactes d'une marque, d'un service ou d'une entreprise. S'*inspirer* d'une allure générale (salle de cinéma sombre, verre dépoli…) est permis ; la copier, non.
- Gardez le texte lisible : l'atelier affiche le contraste du texte ; visez 4,5:1 ou plus.
- Les images de fond doivent vous appartenir ou être libres de partage ; elles sont intégrées au fichier (pas d'adresse web).
- Préférez des polices présentes sur la plupart des appareils, avec une police de repli (`"Georgia, serif"`).
- Les thèmes partagés sont diffusés sous la licence de MilfTV (GPL-3.0 ou ultérieure).

### Format du fichier (version 2)

Voir l'exemple de la section anglaise. Seuls `format`, `name` et l'une des versions `dark` / `light` sont obligatoires ; toutes les autres parties sont facultatives.

- **Couleurs** — `dark` et `light` : au moins l'une des deux. Un thème qui n'a qu'une version la garde quel que soit le mode. `background`, `surface`, `text`, `accent` au format `#RRGGBB` ; les autres teintes en sont déduites. `radius` (0 à 28) arrondit cartes, affiches, boutons et fenêtres. Avancé : `"colors": { "BorderSubtle": "#…" }` dans `dark` ou `light` fixe une teinte précise (clés : voir la section anglaise).
- **typography** — `display` (titres) et `text` (tout le reste) : noms de polices installées, polices de repli séparées par des virgules ; `zoom` : taille générale, de 80 à 130 (%).
- **background** — `kind` : `color` (fond du thème), `gradient` (`colors` : 2 à 4 couleurs, `#RRGGBB` ou noms de couleurs du thème comme `accent`, `background` ; `angle` en degrés) ou `image` (`image` : `data:image/jpeg;base64,…`, intégrée ; `dim` 0 à 90 % ; `blur` 0 à 40).
- **effects** — `hover` : `default`, `none`, `zoom`, `lift`, `glow`, `outline` ; `shadows` : `true` / `false` (absent = par défaut) ; `motion` : `default`, `off`, `fast`, `normal`, `slow`.
- **nav** — `position` : `left`, `rail` (icônes seules) ou `top`. Sur téléphone, le menu reste en bas : ses 4 premières entrées y sont visibles, les autres dans « Plus ». `items` : ordre des entrées (`home`, `live`, `guide`, `movies`, `series`, `favorites`, `recordings`), avec `label` et `hidden` facultatifs (l'accueil ne peut pas être masqué). Les entrées absentes gardent leur place habituelle, à la fin.
- **home** — blocs posés sur une grille de 12 colonnes : `type` (`greeting`, `hero`, `continue`, `series`, `mylist`, `recommended`, `because1`, `because2`, `favchannels`, `recentchannels`, `recentmovies`, `recentseries`, `shortcuts`), `line` (les blocs d'une même ligne sont côte à côte), `span` (3 à 12 colonnes), `title`, `showTitle`, `card` (`poster`, `wide`, `mini`), `size` (`s`, `m`, `l`), `arrange` (`rail` ou `grid`), `max` (4 à 40 éléments). Sur téléphone, chaque bloc prend toute la largeur. Sans `home`, l'accueil suit les rangées choisies dans les paramètres du profil.
- **css** — la feuille de style, décrite ci-dessous (64 Ko au plus).

Un thème ne contient que des couleurs, du texte et des images : rien n'y est jamais exécuté ni téléchargé. MilfTV vérifie chaque fichier importé (4 Mo au plus).

### Feuille de style

La feuille de style règle ce que les autres onglets n'atteignent pas. Sa syntaxe ressemble au CSS (voir l'exemple de la section anglaise) :

- Une règle : un ou plusieurs **éléments** séparés par des virgules, un **état** facultatif (`:hover`, `:active`, `:focus`), puis des paires `propriété: valeur;`.
- **Portées** : `@compact { … }` (écran de téléphone), `@mobile`, `@desktop`, `@dark`, `@light`.
- Les erreurs sont signalées dans l'atelier, ligne par ligne ; le reste de la feuille s'applique quand même.

**Éléments** : `app` (toute l'application : `background`, `font-family`, `zoom`), `sidebar` (menu latéral ; barre du bas sur téléphone), `topbar` (barre du haut), `panel` (cadres et panneaux), `block` (blocs de l'accueil), `hero` (grand bandeau de l'accueil), `badge` (pastilles), `card` (affiches et vignettes), `card-overlay` (voile au survol d'une affiche), `tile` (raccourcis de l'accueil), `title`, `heading`, `caption` (titres de page, titres de section, petits textes), `hero-title`, `card-title`, `card-subtitle` (titre du bandeau, titre et sous-titre sous une affiche), `nav-item` (entrées du menu, `:active` = page affichée), `button`, `primary-button` (boutons secondaires et principaux, `:active` = appuyé), `chip` (puces de choix, `:active` = choisie), `input`, `search` (champs, `:focus` = en cours de saisie), `progress` (barres de progression).

**Propriétés, valeurs et couleurs du thème** : identiques à la section anglaise (l'atelier affiche aussi cette référence, onglet Feuille de style).

Le dossier [`examples/`](examples/) contient les styles intégrés à MilfTV (chacun montre une possibilité différente), comme point de départ.
