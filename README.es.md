<p align="center"><img src="docs/logo.png" width="96" alt="Logotipo de MilfTV"></p>

<h1 align="center">MilfTV</h1>

<p align="center">Un reproductor IPTV moderno para Windows, Android y Android TV: TV en directo con guía de programación, películas y series, grabaciones, perfiles y control parental.</p>

<p align="center">
  <a href="https://github.com/MilFister/MilfTV/releases"><img alt="Última versión" src="https://img.shields.io/github/v/release/MilFister/MilfTV?include_prereleases&label=versión"></a>
  <img alt="Windows 10 y 11" src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?logo=windows">
  <img alt="Android 8.0 y posteriores, Android TV" src="https://img.shields.io/badge/Android-8.0%2B%20%7C%20TV-3DDC84?logo=android">
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet">
  <a href="LICENSE"><img alt="Licencia: GPL-3.0-or-later" src="https://img.shields.io/badge/licencia-GPL--3.0--or--later-blue"></a>
</p>

<p align="center"><a href="README.md">English</a> · <a href="README.fr.md">Français</a> · <b>Español</b> · <a href="README.de.md">Deutsch</a> · <a href="README.it.md">Italiano</a> · <a href="README.pt.md">Português</a></p>

> [!IMPORTANT]
> MilfTV está en **beta**: funciona, pero aún puedes encontrar errores. Notifícalos en la pestaña [Issues](https://github.com/MilFister/MilfTV/issues).
>
> MilfTV es solo un reproductor: no ofrece ningún canal, película ni serie. Úsalo con tu propia suscripción IPTV o con listas que tengas derecho a ver.

![Inicio de MilfTV](docs/screenshots/en/home.png)

## Índice

- [Funciones](#funciones)
- [Capturas de pantalla](#capturas-de-pantalla)
- [Descarga e instalación](#descarga-e-instalación)
- [Primeros pasos](#primeros-pasos)
- [Android y Android TV](#android-y-android-tv)
- [Configuración remota](#configuración-remota)
- [Temas](#temas)
- [Actualizaciones y canal beta](#actualizaciones-y-canal-beta)
- [Tus datos y tu privacidad](#tus-datos-y-tu-privacidad)
- [Atajos de teclado](#atajos-de-teclado)
- [Solución de problemas](#solución-de-problemas)
- [Compilar desde el código fuente](#compilar-desde-el-código-fuente)
- [Notas de la versión](#notas-de-la-versión)
- [Licencia](#licencia)

## Funciones

**Fuentes IPTV**
- Cuentas Xtream Codes, listas M3U/M3U8 (enlace o archivo local) y portales MAC/Stalker (beta).
- Cada perfil tiene sus propias fuentes, privadas o compartidas.

**TV en directo**
- Canales por categoría con el programa en curso y su progreso, canales favoritos y vistos recientemente.
- Guía de TV (XMLTV) en cuadrícula, de tu fuente o de una dirección que elijas, utilizable con el ratón, el teclado y el mando a distancia.
- Directo en diferido: pausa, retrocede y vuelve al directo.
- Vuelta al canal anterior (tecla Z o botón del reproductor) y acceso directo a un canal escribiendo su número.

**Películas y series**
- Cuadrículas de carátulas con categorías, orden y filtro «vistas / sin ver / en curso».
- Fichas con sinopsis, reparto, nota y tráiler, enriquecidas con [TMDB](https://www.themoviedb.org) (clave gratuita).
- Vista previa al pasar el puntero por una carátula, con su tráiler y un control de volumen.
- Reanuda donde lo dejaste, reproducción automática del siguiente episodio, temporada y episodio en curso en el inicio, historial y Mi lista para cada perfil.

**Reproductor**
- Motor [mpv](https://mpv.io): decodificación por hardware, fuentes 4K y HDR, modo de imagen de alta calidad.
- Visualización fluida a la frecuencia de la pantalla, con alternativa automática en los PC que no la admiten.
- Pistas de audio, subtítulos, salida de audio, formato de imagen, velocidad, volumen hasta el 150 %.
- Controles que se ocultan cuando el ratón deja de moverse (tiempo ajustable), menú del clic derecho, panel de información de reproducción, atajos de teclado.
- Botones Anterior y Siguiente: canal vecino en directo, episodio vecino en una serie, de una temporada a otra.
- Minirreproductor: sigue viendo en una ventana flotante y redimensionable mientras navegas.
- Transmisión a un Chromecast, un televisor Google TV o un televisor inteligente DLNA de la misma red; MilfTV hace entonces de mando a distancia.

**Grabaciones**
- Grabación inmediata y grabaciones programadas desde la guía de TV, en TS, MKV o MP4 (TS en Android).
- Salvaguardas: espacio en disco, límite de grabaciones simultáneas, dispositivo despierto, confirmación antes de cerrar. En Android, la grabación continúa con la aplicación en segundo plano o la pantalla apagada.

**Perfiles y control parental**
- Varios perfiles con avatar, color, contraseña opcional y preferencias propias.
- Perfiles infantiles, código parental, categorías bloqueadas, bloqueo automático de las categorías para adultos.

**En todos tus dispositivos**
- Windows (x64 y ARM64), Android para teléfonos y tabletas, y Android TV manejada con el mando a distancia.
- Configuración remota cifrada: fuentes, perfiles, preferencias, historial, Mi lista y favoritos compartidos entre tus dispositivos.

**Y además**
- 6 idiomas: español, inglés, francés, alemán, italiano, portugués.
- Once estilos de interfaz, un taller para crear tus propios temas y un inicio que compones arrastrando y soltando.
- Búsqueda global (Ctrl+F), actualizaciones automáticas en Windows (canales Estable y Beta), copia de seguridad y restauración de la configuración, notas de la versión en la aplicación.

## Capturas de pantalla

| | |
|---|---|
| ![¿Quién está viendo?](docs/screenshots/en/profiles.png) **Perfiles** | ![Películas con vista previa](docs/screenshots/en/movies.png) **Películas y vista previa** |
| ![Ficha de una serie](docs/screenshots/en/series.png) **Ficha de una serie** | ![Reproductor e información de reproducción](docs/screenshots/en/player.png) **Reproductor e información de reproducción** |
| ![Minirreproductor](docs/screenshots/en/mini.png) **Minirreproductor** | ![Ajustes](docs/screenshots/en/settings.png) **Ajustes: actualizaciones y copia de seguridad** |

<sub>Las capturas muestran la interfaz en inglés y un catálogo de un servidor de prueba con títulos y carátulas inventados. Imagen del tráiler: *Big Buck Bunny* © Blender Foundation, CC BY 3.0.</sub>

## Descarga e instalación

Descarga la última versión en la página [Releases](https://github.com/MilFister/MilfTV/releases).

### Windows

| Archivo | Qué es |
|---|---|
| `MilfTV.App-beta-Setup.exe` | **Instalador (recomendado).** Instala MilfTV para tu cuenta de Windows, sin derechos de administrador, con un acceso directo en el menú Inicio y actualizaciones automáticas; el acceso directo en el escritorio se ofrece en el primer inicio. |
| `MilfTV.App-beta-Portable.zip` | **Versión portátil.** Descomprímela donde quieras y ejecuta `MilfTV.exe`; no se instala nada. |
| `MilfTV.App-beta-arm64-Setup.exe` | **Instalador para Windows en ARM** (PC ARM64, p. ej. Snapdragon). Igual que arriba, en versión ARM64 nativa. |
| `MilfTV.App-beta-arm64-Portable.zip` | **Versión portátil para Windows en ARM.** |

**Requisitos**
- Windows 10 u 11, en un PC de 64 bits (Intel / AMD) o un PC con Windows en ARM (ARM64).
- Una tarjeta gráfica compatible con Direct3D 11 y con el controlador actualizado.
- El runtime WebView2 (incluido en Windows 10/11) para los tráileres.

**Windows SmartScreen.** El instalador aún no está firmado, así que Windows puede mostrar «Windows protegió su PC» la primera vez. Haz clic en **Más información** y luego en **Ejecutar de todas formas**.

**Desinstalar** desde Configuración de Windows › Aplicaciones. Tus perfiles, ajustes e historial se conservan (consulta [Tus datos](#tus-datos-y-tu-privacidad)).

### Android

| Archivo | Qué es |
|---|---|
| `MilfTV-<version>-android.apk` | **Teléfonos y tabletas** con Android 8.0 o posterior (procesador ARM de 64 bits). |
| `MilfTV-<version>-androidtv.apk` | **Televisores y reproductores Android TV / Google TV** con Android 8.0 o posterior (ARM de 32 y 64 bits). Una aplicación aparte, pensada para el mando a distancia: se puede instalar junto a la versión para teléfono, con sus propios datos. |

**Instalación.** MilfTV no está en Google Play: abre el APK descargado en el dispositivo y, cuando Android lo pida, permite la instalación desde esa fuente (navegador o gestor de archivos). En un televisor, copia el APK con una memoria USB y ábrelo con un gestor de archivos, o instálalo desde un ordenador con `adb install`.

**Firma.** Los APK están firmados con la clave del proyecto; su huella digital figura en [SECURITY.md](SECURITY.md). Para actualizar, instala el nuevo APK sobre el anterior: tus datos se conservan.

## Primeros pasos

1. **Crea tu perfil** en el primer inicio (nombre, avatar, contraseña opcional).
2. **Añade una fuente**: una cuenta Xtream Codes (servidor, usuario, contraseña), una lista M3U (enlace o archivo) o un portal MAC.
3. **Opcional: añade una clave de TMDB** en Ajustes › Carátulas y fichas para obtener carátulas de calidad, sinopsis, reparto y tráileres. La clave es gratuita en [themoviedb.org](https://www.themoviedb.org/settings/api).
4. Explora **TV en directo**, la **Guía de TV**, **Películas** y **Series**. En Windows, haz clic derecho en el vídeo para el audio, los subtítulos y mucho más.
5. **¿Varios dispositivos?** Crea una [configuración remota](#configuración-remota) en el primero y ábrela después en los demás: no hay que volver a escribir nada.

## Android y Android TV

Las versiones para Android tienen el mismo catálogo, el mismo reproductor (mpv), los perfiles, la guía de TV, las grabaciones, la transmisión y la configuración remota que la versión para Windows. La versión para teléfono tiene una interfaz táctil con una barra de navegación inferior; la versión para TV está pensada para el mando a distancia.

**Con el mando a distancia (Android TV)**
- Las flechas recorren el menú, las filas, las cuadrículas, las fichas y la guía; OK selecciona. En un campo de texto, OK abre el teclado.
- Atrás cierra primero un menú, un panel o los controles del reproductor, y luego vuelve a la página anterior.
- En el reproductor, con los controles ocultos: Izquierda retrocede 10 s, Derecha avanza 30 s, Arriba y Abajo cambian de canal en la TV en directo, OK muestra los controles. Las teclas numéricas pasan al canal con ese número, y Reproducir/Pausa también funciona. Las teclas de pista anterior / siguiente, si el mando las tiene, pasan al canal o episodio anterior o siguiente.

**Grabaciones en Android**
- Los archivos se guardan en `Android/data/io.github.milfister.milftv/files/Movies/MilfTV` (versión para TV: `io.github.milfister.milftv.tv`) y se pueden reproducir desde la página Grabaciones.
- La grabación continúa con la aplicación en segundo plano o la pantalla apagada, con una notificación «Grabando: …»: permite las notificaciones cuando Android lo pida (Android 13 y posteriores).
- Los archivos siempre están en formato TS: el motor de vídeo de Android no puede cambiar el contenedor. Los flujos HLS son compatibles si usan segmentos MPEG-TS, sin cifrar o cifrados con AES-128; los flujos protegidos con DRM, los segmentos fMP4 y los flujos con el audio por separado no se pueden grabar (el mensaje de error lo indica).
- La grabación abre una segunda conexión con tu proveedor: una suscripción limitada a una sola conexión puede rechazarla mientras ves un canal.

**A tener en cuenta**
- Aún no hay actualizaciones automáticas: instala el nuevo APK sobre el anterior.
- Al desinstalar se borran los datos de la aplicación **y las grabaciones**: exporta antes una copia de seguridad (Ajustes › Datos y acerca de) y copia tus grabaciones.

## Configuración remota

La configuración remota (Ajustes › Datos y acerca de) comparte tus fuentes IPTV, perfiles, preferencias, control parental, historial, Mi lista y favoritos entre tus PC, teléfonos y televisores.

- **Dónde guardarla:** una carpeta local o de red (NAS, recurso compartido SMB) o una carpeta sincronizada por OneDrive, Google Drive o Dropbox (Windows); un servidor WebDAV (Nextcloud, Synology…), FTP/FTPS o SFTP con contraseña o clave privada (Windows y Android).
- **Cifrada de extremo a extremo** con la contraseña elegida al crearla: nunca se envía, y el almacenamiento solo ve un archivo ilegible. MilfTV la pide cada vez que se abre, una vez por dispositivo, o cada 7 o 30 días, como prefieras.
- Cada dispositivo conserva una copia local, que se usa si el almacenamiento no responde, y los cambios hechos en varios dispositivos se combinan. Se rechaza una copia antigua repuesta en el almacenamiento.
- Con SFTP, la huella de la clave del servidor se muestra en el primer contacto: compárala con la de tu servidor y confirma antes de que se envíe la contraseña.

## Temas

- **Once estilos de interfaz** (Ajustes › Apariencia e idioma › Tema): cada uno cambia la posición del menú, el fondo, las fuentes, los efectos y el diseño del inicio, en versión clara y oscura.
- **Taller de temas**: colores, fuentes, fondo de pantalla, efectos y menú, pestaña por pestaña, con vista previa en directo; una hoja de estilo parecida a CSS ajusta cada elemento, con su referencia integrada.
- **Inicio a medida**: «Personalizar inicio» permite mover, redimensionar, añadir o quitar sus bloques arrastrando y soltando.
- Exporta un tema a un archivo `.milftv-theme`, importa los de otras personas y comparte los tuyos en la pestaña [Issues](https://github.com/MilFister/MilfTV/issues/new/choose) (plantilla «Share a theme»).

## Actualizaciones y canal beta

En Windows, la versión instalada busca actualizaciones en GitHub poco después de iniciarse y luego cada 12 horas. Una nueva versión se descarga en segundo plano y se instala **al cerrar MilfTV**, así que nunca se interrumpe nada. «Reiniciar para instalar», en Ajustes › Datos y acerca de, lo hace al momento.

- **Estable** recibe las versiones probadas; **Beta** recibe las novedades antes, con más riesgo de errores. Una instalación beta se queda en Beta por defecto.
- Cambia de canal en Ajustes › Datos y acerca de › Canal de actualizaciones. Al pasar a Beta se crea antes una copia automática de tu configuración.
- Volver a Estable con una beta instalada reinstala la última versión estable, aunque sea más antigua; tus perfiles y ajustes se conservan.

En Android, instala el nuevo APK sobre el anterior (consulta [Android y Android TV](#android-y-android-tv)).

## Tus datos y tu privacidad

MilfTV **no tiene cuenta, ni publicidad, ni telemetría**. Solo se conecta:
- a tus fuentes IPTV y a las direcciones de guía de TV que indiques;
- a TMDB, si has introducido una clave (carátulas, fichas, búsqueda de tráileres);
- a YouTube (modo de privacidad mejorada) para reproducir los tráileres;
- a GitHub, para buscar actualizaciones (Windows);
- al almacenamiento de tu configuración remota, si has creado una;
- a los televisores y Chromecast de tu red local, cuando abres el menú Transmisión.

**En Windows**

| Datos | Ubicación |
|---|---|
| Perfiles, fuentes, ajustes | `%APPDATA%\MilfTV\settings.json` |
| Imágenes de los perfiles | `%APPDATA%\MilfTV\avatars` |
| Historial, Mi lista, favoritos, lista de grabaciones, guía de TV | `%LOCALAPPDATA%\MilfTV\milftv.db` |
| Caché de imágenes y catálogos, memoria del directo en diferido | `%LOCALAPPDATA%\MilfTV\cache` |
| Copias automáticas | `%LOCALAPPDATA%\MilfTV\backups` |
| Registros | `%LOCALAPPDATA%\MilfTV\logs` |
| Aplicación instalada | `%LOCALAPPDATA%\MilfTV.App` |
| Grabaciones | `Vídeos\MilfTV` (configurable) |

Las contraseñas de las fuentes y la clave de TMDB se cifran con tu cuenta de Windows (DPAPI); las contraseñas de los perfiles y el código parental solo se guardan como huellas.

**En Android**, todo se guarda en el almacenamiento privado de la aplicación, fuera del alcance de las demás aplicaciones y excluido de la copia de seguridad en la nube y de la transferencia a un dispositivo nuevo (usa la copia de seguridad de MilfTV o la configuración remota). Las contraseñas se cifran con una clave del Keystore de Android propia del dispositivo.

El control parental mantiene a los niños alejados del contenido para adultos y de los ajustes protegidos, pero alguien que use tu sesión de Windows siempre puede modificar el archivo de ajustes. Para una separación real, da a cada niño su propia cuenta de Windows.

**Copia de seguridad y restauración** (Ajustes › Datos y acerca de) guarda tus perfiles, fuentes, ajustes, historial, Mi lista, favoritos y lista de grabaciones en un archivo `.milftv-backup`. Los vídeos grabados, la guía de TV y las cachés no se incluyen. Añade una contraseña a la copia para restaurar las contraseñas de las fuentes en otro dispositivo: las direcciones de los servidores también se cifran entonces.

## Atajos de teclado

| Tecla | Acción |
|---|---|
| Espacio | Reproducir / pausa |
| ← / → | Retroceder 10 s / avanzar 30 s (Ctrl: 1 min) |
| ↑ / ↓ | Canal anterior / siguiente |
| Re Pág / Av Pág | Canal o episodio anterior / siguiente |
| Z | Volver al canal que veías justo antes |
| 0 – 9 | Ir al canal con ese número (TV en directo) |
| Mayús+↑ / Mayús+↓, rueda del ratón | Volumen |
| F, doble clic | Pantalla completa |
| L | Volver al directo |
| C | Lista de canales |
| A | Audio y subtítulos |
| R | Grabar |
| M | Silenciar |
| I | Minirreproductor |
| Esc | Salir de pantalla completa y luego reducir al minirreproductor |
| Ctrl+F | Buscar |

En la guía de TV: Arriba y Abajo cambian de canal, Izquierda y Derecha pasan al programa anterior o siguiente, Intro selecciona el programa y, pulsado de nuevo, inicia el canal si se está emitiendo. Las teclas del mando a distancia se describen en [Android y Android TV](#android-y-android-tv).

## Solución de problemas

- **Hay sonido pero no imagen** (máquina virtual, escritorio remoto, controlador muy antiguo): MilfTV necesita la aceleración gráfica Direct3D 11. Actualiza el controlador de tu tarjeta gráfica.
- **La ventana no aparece**: MilfTV pasa por sí solo al modo de visualización compatible en el siguiente inicio. También puedes iniciarlo con `MilfTV.exe --safe-mode`.
- **«El certificado de seguridad del servidor no es válido»**: tu proveedor usa un certificado HTTPS no válido. Si confías en él, marca «Aceptar un certificado no válido» en las opciones avanzadas de la fuente; en una red pública, la conexión con ese servidor podría interceptarse.
- **Un canal no se reproduce**: compruébalo en otro reproductor; MilfTV reconecta los directos automáticamente hasta 5 veces en 2 minutos.
- **Android: «Aplicación no instalada»**: ya hay instalada una versión de MilfTV firmada con otra clave (una versión de prueba, por ejemplo). Exporta una copia de seguridad, desinstálala e instala después el nuevo APK.
- **Android: la grabación se detiene cuando la aplicación pasa a segundo plano**: permite las notificaciones de MilfTV y, si tu dispositivo tiene un modo de ahorro de energía agresivo, excluye MilfTV de la optimización de batería.
- **Hay que volver a introducir las contraseñas**: MilfTV te avisa cuando no puede descifrar las contraseñas guardadas (datos copiados desde otro dispositivo, clave de cifrado restablecida); vuelve a introducirlas en Ajustes › Fuentes IPTV.
- **Informar de un problema desde la aplicación**: Ajustes › Datos y acerca de › Informar de un problema prepara un informe ya rellenado en GitHub (necesitas una cuenta de GitHub) con la información técnica, y guarda un registro para adjuntar en el que se ocultan las direcciones de los servidores, los nombres de los perfiles y de las fuentes y las credenciales. En Android TV, escanea el código QR con tu teléfono. Tras un cierre inesperado, MilfTV propone informar de él en el siguiente inicio.
- **Registros**: Ajustes › Datos y acerca de › Abrir la carpeta de registros. Adjunta el último registro a tu informe tras echarle un vistazo: puede mencionar la dirección de tu servidor.

## Compilar desde el código fuente

**Windows.** Requisitos: Windows, el [SDK de .NET 10](https://dotnet.microsoft.com/download) y el runtime WebView2.

1. Descarga una versión de **libmpv** (`mpv-dev-x86_64-*.7z` en [shinchiro/mpv-winbuild-cmake](https://github.com/shinchiro/mpv-winbuild-cmake/releases)) y copia `libmpv-2.dll` en `native/`. Con unos 120 MB, es demasiado grande para el repositorio. `native/vulkan-1.dll` (cargador Vulkan de Khronos) ya está incluido. Para la versión **ARM64** (PC con Windows en ARM), coloca la `libmpv-2.dll` de `mpv-dev-aarch64-*.7z` en `native/arm64/` (su cargador Vulkan ARM64 ya está incluido) y ejecuta `release.ps1` con `-Arch arm64`: tiene sus propios canales de actualización.
2. Compila y ejecuta:

```powershell
dotnet build src/MilfTV -c Debug
```

3. Versión de publicación con el instalador (Velopack, restaurado mediante `dotnet tool restore`):

```powershell
.\build\release.ps1 -UpdateRepo https://github.com/MilFister/MilfTV -Version 1.0.0-beta.4 -Channel beta
```

`build\release.ps1` publica un ejecutable único, crea el instalador, la versión portátil y los paquetes de actualización en `artifacts\releases`, adjunta las notas de la versión y puede publicar en GitHub (`-Upload`, con `$env:GITHUB_TOKEN`) o firmar los archivos (`-SignParams`, `-AzureSignFile`). `build\changelog.ps1` regenera los archivos `CHANGELOG` a partir de `src/MilfTV/Assets/changelog.json`, que la aplicación también muestra.

**Android y Android TV.** Requisitos: el SDK de .NET 10 con la carga de trabajo de Android (`dotnet workload install android`), el SDK de Android (API 36) y el JDK 17.

1. Descarga **libmpv-android** 1.1.0 (`libmpv-1.1.0.aar`, Maven Central `dev.jdtech.mpv:libmpv`) en `native/android/`.
2. Crea una sola vez la clave de firma de las versiones publicadas: `build\new-android-key.ps1` pide una contraseña y guarda la clave en `%USERPROFILE%\.milftv-signing`, fuera del repositorio. Guarda una copia: sin ella, ninguna actualización podrá instalarse sobre una instalación existente. Sin clave, el APK se firma con la clave de depuración de Android (un aviso te lo recuerda).
3. Compila los APK (añade `-p:AndroidSdkDirectory=…` y `-p:JavaSdkDirectory=…` si el SDK y el JDK no están en sus ubicaciones predeterminadas):

```powershell
dotnet publish src/MilfTV.Android -c Release
```

```powershell
dotnet publish src/MilfTV.AndroidTV -c Release
```

El número de versión interno de Android (versionCode) se calcula a partir de `<Version>` en `src\AndroidRelease.props`, que también configura la firma.

| Carpeta | Contenido |
|---|---|
| `src/MilfTV/Core` | Modelos, estado central, actualizaciones, copias de seguridad, configuración remota (`RemoteConfig`), transmisión (`Cast`) |
| `src/MilfTV/Providers` | Fuentes Xtream, M3U y Stalker |
| `src/MilfTV/Epg` | Guía de TV XMLTV |
| `src/MilfTV/Player` | Enlace con libmpv y superficie de vídeo |
| `src/MilfTV/Recording` | Grabaciones |
| `src/MilfTV/Theming` | Temas, taller de temas, hoja de estilo |
| `src/MilfTV/ViewModels`, `Views`, `Controls` | Interfaz (Avalonia, MVVM) |
| `src/MilfTV/Assets/i18n` | Traducciones (6 idiomas) |
| `src/MilfTV.Android` | Versión para Android: actividad, servicios del sistema, interfaz móvil; reutiliza el código de `src/MilfTV` |
| `src/MilfTV.AndroidTV` | Versión para Android TV: interfaz para el mando a distancia, banner del lanzador |

Creado con [Avalonia](https://avaloniaui.net), [mpv](https://mpv.io), [Velopack](https://velopack.io) y [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet).

## Notas de la versión

Consulta [CHANGELOG.es.md](CHANGELOG.es.md), también disponibles en la aplicación (Ajustes › Datos y acerca de › Notas de la versión).

## Licencia

MilfTV es software libre distribuido bajo la [GNU General Public License](LICENSE), versión 3 o (a tu elección) cualquier versión posterior (GPL-3.0-or-later). Incluye componentes de terceros (libmpv, libmpv-android y FFmpeg, el cargador Vulkan, Avalonia, SkiaSharp, SSH.NET…), enumerados con sus licencias en [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

Este producto usa la API de TMDB, pero TMDB no lo respalda ni lo certifica.
