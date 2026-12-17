# MilfTV - Notas de la versión

[English](CHANGELOG.md) | [Français](CHANGELOG.fr.md) | [Español](CHANGELOG.es.md) | [Deutsch](CHANGELOG.de.md) | [Italiano](CHANGELOG.it.md) | [Português](CHANGELOG.pt.md)

Todos los cambios destacados de MilfTV, del más reciente al más antiguo.

## 1.0.0-beta.5

*Publicada el 2026-12-17*

Botones Anterior y Siguiente en el reproductor: cambia de canal en directo, o de episodio en una serie, de una temporada a otra.

### Novedades

- Botones Anterior y Siguiente en el reproductor, a ambos lados de Retroceder / Avanzar: en directo pasan al canal vecino de la lista actual; en una serie, al episodio vecino, también al principio o al final de una temporada. Atajos: Re Pág / Av Pág y las teclas de pista anterior / siguiente de los teclados multimedia y los mandos a distancia.

### Cambios

- Al final del último episodio de una temporada, el episodio siguiente propuesto es el primero de la temporada siguiente.
- El botón que vuelve al canal que veías justo antes (tecla Z) se llama ahora «Último canal visto», para no confundirlo con los nuevos botones.

## 1.0.0-beta.4

*Publicada el 2026-12-05*

Informa de un problema o propón una idea desde la aplicación: un formulario prepara el informe en GitHub, con la información técnica y un registro en el que se ocultan tus direcciones y credenciales; en Android TV, un código QR para escanear con tu teléfono.

### Novedades

- Informar de un problema y Proponer una idea (Ajustes › Datos y acerca de): título, descripción e información técnica (versión, sistema, dispositivo, ajustes de vídeo, tipos de fuentes, nunca una dirección ni credenciales), mostrada antes del envío. «Abrir en GitHub» abre el informe ya rellenado en el navegador: solo queda iniciar sesión y enviarlo.
- Registro para adjuntar: «Guardar el registro» prepara una copia del final del registro en la que se ocultan las direcciones de los servidores, las direcciones IP y MAC, los correos, los nombres de los perfiles y de las fuentes y las credenciales. También sirve en Android, donde el registro no era accesible.
- Android TV y dispositivos sin navegador: un código QR abre el informe ya rellenado en tu teléfono. En la pantalla «Reproducción imposible», el botón Informar incluye el tipo de contenido y el mensaje de error; y si MilfTV se cerró por un error, una notificación propone informar de él en el siguiente inicio.

### Cambios

- La lista gratuita «TV gratuite France» ya no se añade automáticamente a los perfiles sin fuente: MilfTV es solo un reproductor y no proporciona ningún canal. Un perfil sin fuente se abre en la pantalla de bienvenida, que propone añadir una. Los perfiles que ya tienen esta lista la conservan: elimínala en Ajustes › Fuentes IPTV si no la usas.
- Licencia precisada: MilfTV se distribuye bajo la GPL, versión 3 o cualquier versión posterior (GPL-3.0-or-later). Los avisos de licencia indican ahora las versiones exactas de libmpv incluidas en Windows y Android, y dónde encontrar su código fuente. El código fuente completo de libmpv para Windows se adjunta a esta versión.

### Correcciones

- Una serie terminada sale de «Tus series en curso» en la pantalla de inicio en cuanto acaba su último episodio, aunque se haya iniciado desde el inicio; antes había que abrir su ficha y reiniciar MilfTV. Del mismo modo, una serie marcada como vista (o de nuevo en curso) desde su ficha se actualiza enseguida en el inicio.

## 1.0.0-beta.3

*Publicada el 2026-11-29*

Configuración remota: comparte tus fuentes, perfiles, historial y listas entre tus dispositivos, cifrados con una contraseña. Temas completos y taller de temas: menú, fondo, fuentes, efectos, hoja de estilo y un inicio que compones arrastrando y soltando. Y también: MilfTV llega a Android, para teléfonos, tabletas y televisores (Android TV, que se maneja con el mando), transmisión a un Chromecast o un televisor DLNA, temporada y episodio de tus series en el inicio, y enlace al código fuente en GitHub.

### Novedades

- Configuración remota (Ajustes › Datos y acerca de): comparte tus fuentes IPTV, perfiles, preferencias, control parental, historial, Mi lista y favoritos entre tus dispositivos. Se guarda donde quieras: carpeta local o de red (NAS, recurso compartido SMB, NFS montado), carpeta sincronizada por OneDrive, Google Drive o Dropbox, servidor WebDAV (Nextcloud, Synology…), FTP/FTPS o SFTP (contraseña o clave privada).
- Cifrada de extremo a extremo con una contraseña elegida al crearla, que se pide cada vez que se abre MilfTV, una vez por dispositivo, o cada 7 o 30 días, como prefieras. Cada dispositivo conserva una copia local, que se usa si el almacenamiento no responde, y los cambios hechos en varios dispositivos se combinan.
- Transmisión a un televisor: en el reproductor, el botón Transmitir envía el canal, la película o el episodio a un Chromecast, un televisor Google TV o un televisor inteligente DLNA (Samsung, LG, Sony, Philips…) de la misma red. MilfTV hace entonces de mando: reproducir, pausa, avanzar, volumen y reanudar donde lo dejaste. Mientras dura la transmisión, todo lo que inicies va al televisor. En Windows y en Android.
- Versión Android para teléfonos y tabletas (Android 8.0 o posterior): el mismo catálogo, reproductor, perfiles, guía de TV, grabaciones, transmisión y configuración remota que en Windows, en una interfaz táctil con barra de navegación inferior. El vídeo se reproduce a pantalla completa en horizontal, las contraseñas se cifran con el Keystore de Android, y la copia de seguridad y la restauración usan el selector de archivos del sistema. El APK se instala desde la página Releases del proyecto.
- Versión Android TV: una aplicación aparte, pensada para el mando a distancia, que se instala junto a la versión para teléfono, con sus propios datos. Aparece en la fila de aplicaciones del televisor; el menú lateral se despliega al volver a él, el elemento seleccionado se ve claramente y las flechas recorren las filas, las cuadrículas, las fichas y la guía. En el reproductor, con los controles ocultos: Izquierda retrocede 10 s, Derecha avanza 30 s, Arriba y Abajo cambian de canal en directo, OK muestra los controles; Atrás cierra primero los paneles y los controles, y luego el reproductor. La fuente y el perfil se eligen en una ventana adaptada al mando.
- Guía de programas con el teclado y el mando: Arriba y Abajo cambian de canal, Izquierda y Derecha pasan al programa anterior o siguiente, Intro selecciona el programa y, pulsado de nuevo, inicia el canal si se está emitiendo.
- Once estilos de interfaz (Ajustes › Apariencia e idioma › Tema): Cine, Cristal, Constelación, Horizonte, Neón, Eléctrico, Cítrico, Estudio, Mosaico, Retro y Papel. Cada uno cambia mucho más que los colores: posición del menú (a la izquierda, solo iconos o arriba), fondo degradado, fuentes, efectos al pasar sobre los carteles y diseño del inicio. Algunos se inspiran en el aspecto general de las grandes plataformas de vídeo, con sus propios nombres y colores; Mosaico, Retro y Papel muestran qué más puede hacer un tema.
- Taller de temas: crea un tema completo, pestaña por pestaña —colores de las versiones oscura y clara, fuentes y tamaño de la interfaz, fondo (degradado o imagen integrada, oscurecida y desenfocada), efectos (al pasar el ratón, sombras, animaciones), menú (posición, orden, nombres, entradas ocultas)— con vista previa en directo en toda la aplicación. Para ir más lejos, una hoja de estilo parecida a CSS ajusta cada elemento (carteles, cartel destacado, botones, menú…), con su referencia integrada, ejemplos para insertar y errores señalados línea por línea. Exporta el tema a un archivo .milftv-theme, importa los de otros y comparte tus creaciones en la página de GitHub de MilfTV.
- Inicio a medida: «Personalizar inicio» convierte el inicio en una cuadrícula de bloques que se mueven arrastrando y soltando, con el ratón o con el dedo. Coloca bloques uno al lado del otro y ajusta su ancho, añade o quita bloques (destacado, seguir viendo, series en curso, Mi lista, sugerencias, canales favoritos o recientes, novedades, accesos directos…) y elige para cada uno su título, miniaturas (carteles, anchas o pequeñas), tamaño y presentación (fila o cuadrícula). El diseño se guarda en el tema y viaja con él.
- Series en curso: el inicio muestra por dónde vas —«T2 · E5» en el cartel, «Temporada 2 · Episodio 5» debajo, con el tiempo restante o «Episodio terminado»— tanto en Seguir viendo como en Tus series en curso.
- Cambio de tema suave: pasar del tema oscuro al claro, y viceversa, así como cambiar el tema de color, se hace ahora con un fundido encadenado. Sin fundido si los efectos de animación están desactivados en Windows.
- Enlace al código fuente de MilfTV en GitHub en Ajustes › Datos y acerca de.
- Visto de un vistazo: en las fichas, la casilla de verificación de una película vista se vuelve verde, al igual que los botones de una serie, una temporada o un episodio marcados como vistos. Con un tema verde (Esmeralda…), es exactamente el verde del tema.
- Canal anterior y número de canal: la tecla Z (o el nuevo botón del reproductor) vuelve al canal que veías justo antes, y escribir un número con el teclado o el mando cambia a ese canal («Ningún canal n.º 99» si no existe).
- Películas y series: nuevo filtro «En curso», junto a «Ya vistas» y «Sin ver», para encontrar lo que empezaste sin terminar.
- Android: también se graban los flujos HLS, desde el reproductor o la guía de TV, incluidos los cifrados con AES-128, en la calidad elegida en Ajustes › Grabaciones. Los flujos protegidos con DRM, con segmentos fMP4 o con el sonido aparte no se pueden grabar: un mensaje lo explica.

### Correcciones

- Navegación mucho más fluida, sobre todo con un catálogo grande: las páginas ya abiertas (Inicio, Películas, Series, TV en directo, Guía de TV, Ajustes) vuelven a aparecer al instante en lugar de reconstruirse, los carteles son unas 5 veces más ligeros, las filas del inicio solo crean las miniaturas visibles, el desplazamiento de la cuadrícula de películas y series ya no da tirones y la búsqueda dentro de una lista espera a que termines de escribir. En Windows, el código de la aplicación ahora viene precompilado: la ventana está lista el doble de rápido al iniciar.
- Bajo los carteles de las filas (inicio, fichas), la última línea de texto —año, temporada y episodio, tiempo restante— ya no se corta.
- La ventana se mueve agarrándola desde cualquier punto de la barra superior, y no solo desde el logotipo, como durante la reproducción; un doble clic la maximiza o la restaura.
- Android: la flecha de volver del reproductor cierra el vídeo. Antes lo dejaba congelado en pantalla, sin controles, y había que forzar el cierre de la aplicación.
- Reproductor: las barras superior e inferior y el puntero se ocultan de forma fiable cuando el ratón deja de moverse, en pantalla completa y en ventana (podían quedarse visibles durante toda la reproducción). El tiempo se ajusta en Ajustes › Reproducción y vídeo (3 s por defecto); siguen visibles mientras el puntero está sobre un botón.
- Android: la copia de seguridad y la restauración funcionan (elegir el archivo no hacía nada), igual que elegir una lista M3U del dispositivo; las grabaciones se pueden reproducir.
- Android TV: durante la reproducción, pulsar Atrás ya no cierra a la vez el vídeo y la página. En teléfonos y televisores, volver a la pantalla de inicio del sistema siempre pausa la reproducción, incluso durante la carga.
- Seguridad: se verifica el certificado de los flujos https, en Windows y en Android (una fuente configurada para aceptar un certificado no válido conserva esa opción). Una copia de seguridad o una configuración remota manipulada ya no puede hacer contactar un recurso de red, borrar un archivo ni bloquear la aplicación con un tema mal formado.
- Guía de TV con el teclado y el mando: ya no hay error tras cambiar de categoría o de día. Las páginas que se dejan liberan sus recursos: menos trabajo en segundo plano tras varias idas y vueltas.
- Configuración remota: se rechaza una copia antigua repuesta en el almacenamiento (habría devuelto el antiguo PIN parental y los perfiles), y el archivo ya no puede relajar la regla de la contraseña. El historial, Mi lista y los favoritos que llegan de otro dispositivo aparecen al instante, sin reiniciar.
- Reproductor, inicio y grabaciones: tras un cambio rápido de canal, el programa mostrado es el del canal que estás viendo; el inicio se actualiza sin reconstruirlo todo (más fluido); Cancelar detiene una grabación iniciada desde el reproductor, y una cancelación ya no se marca como fallo.
- Android: las grabaciones continúan con la aplicación en segundo plano o la pantalla apagada (notificación «Grabando»), y grabar desde el reproductor por fin escribe un archivo (flujos MPEG-TS y HLS). El vídeo se pausa durante una llamada, cuando otra aplicación toma el sonido o al desconectar los auriculares. Atrás cierra primero un menú abierto, y el directo en diferido dispone de toda la duración configurada.
- Android: compatible con los dispositivos Android 16 que usan páginas de memoria de 16 KB (biblioteca de dibujo actualizada, como exige Google Play).
- Seguridad, continuación: en SFTP, la huella de la clave del servidor se muestra en el primer contacto y debe confirmarse antes de enviar la contraseña; en FTP pasivo, MilfTV solo se conecta a la dirección del servidor; la búsqueda de televisores ignora las respuestas que apuntan a otro dispositivo o a una dirección fuera de la red local; una copia de seguridad protegida con contraseña también cifra las direcciones de los servidores; se rechaza una imagen de fondo o de avatar desmesurada.
- Android: si las contraseñas guardadas ya no se pueden descifrar (datos copiados de otro dispositivo, clave de cifrado restablecida), MilfTV lo indica para que las vuelvas a escribir; los datos de la aplicación quedan excluidos de la copia de seguridad de Google y de la transferencia a un nuevo dispositivo, donde serían ilegibles; «Licencias de los componentes» se abre en Ajustes › Datos y acerca de; el almacenamiento «Carpeta» de la configuración remota, inutilizable en Android, ya no se ofrece.
- Reproductor y transmisión: cuando el vídeo se detiene desde el televisor, la barra de transmisión desaparece y se guarda la posición (vista solo si se detiene cerca del final); «¿Sigues viendo?» ya no se queda en pantalla al abrir otro vídeo; en inglés, las fechas siguen el orden inglés (Monday, March 3).

## 1.0.0-beta.2

*Publicada el 2026-11-24*

Actualización de seguridad tras una auditoría completa de la aplicación, con novedades: información del medio en las fichas y vistas previas, ficha de programas al pasar sobre los canales, temporada o serie entera marcada como vista de una vez, acceso directo en el escritorio opcional y una versión nativa para PC con Windows en ARM. Se recomienda a todos.

### Novedades

- En la lista de canales del reproductor, deja el ratón un momento sobre un canal para ver su ficha: el programa en curso (horario, progreso, tiempo restante, género, episodio, sinopsis e imagen cuando la guía los ofrece) y los siguientes programas. Sigue el ajuste «Vista previa al pasar el ratón» y su retardo, como las carátulas.
- Series: marca de una vez toda una temporada o toda la serie como vista (o no vista) con los botones de la ficha de la serie. El menú contextual del cartel de una serie también ofrece «Marcar toda la serie como vista». El botón de reproducción empieza entonces por el primer episodio no visto.
- Instalación: el acceso directo en el escritorio ya no es obligatorio. En el primer inicio, MilfTV te pregunta si quieres uno, y puedes añadirlo o quitarlo en cualquier momento en Ajustes › Datos y acerca de. Se elimina al desinstalar MilfTV. El acceso directo del menú Inicio se sigue creando.
- Inicio: las filas horizontales se desplazan más fácilmente. Su barra de desplazamiento se ha rediseñado con los colores de la aplicación (un control del color de acento que se ensancha al pasar el ratón) y siempre está visible, aparecen flechas al pasar el ratón para avanzar una pantalla, y puedes arrastrar una fila hacia un lado con el ratón (botón izquierdo pulsado, incluso sobre un cartel). Lo mismo vale para Reparto y En la misma categoría en las fichas.
- Minirreproductor: ajusta el volumen directamente, con un control deslizante junto al botón de sonido (y el porcentaje cuando hay sitio), o con la rueda del ratón sobre el minirreproductor.
- Fichas de películas y series: información del medio. Etiquetas bajo el título (4K, HDR, HEVC, 5.1, idiomas) y una sección Información del medio: resolución, vídeo, audio, idiomas de audio, subtítulos, duración, tasa de bits, formato e idioma original. Tu proveedor la indica y la primera reproducción la completa (todos los idiomas de audio y los subtítulos). En las series, cada episodio tiene su línea técnica y la ficha resume la temporada.
- Todas las barras de desplazamiento de la aplicación adoptan el nuevo estilo: una pista discreta y un control del color de acento que se ensancha al pasar el ratón.
- Vista previa al pasar sobre los carteles: ahora muestra también la información del medio (resolución, HDR, códec, sonido, idiomas) y, en las series, la duración de un episodio.
- Reproducción automática: elige cuándo empieza la cuenta atrás del siguiente episodio (Ajustes › Reproducción automática): al final del episodio, como antes, o antes del final, durante los créditos, para que el siguiente episodio empiece en cuanto acaba este. La cuenta atrás puede durar ahora hasta 60 segundos.
- Windows en ARM: una versión ARM64 nativa para PC con procesadores Snapdragon y otros chips ARM, con su propio instalador y sus propias actualizaciones automáticas.

### Seguridad

- Ahora se comprueban las direcciones de flujo de las listas y los portales: se rechazan las carpetas de red y los protocolos internos del motor de vídeo. Una lista maliciosa ya no puede hacer que Windows envíe la huella de la contraseña de tu cuenta a un servidor desconocido.
- Ahora se verifican los certificados HTTPS de los servidores IPTV. Si tu proveedor usa un certificado no válido, marca «Aceptar un certificado no válido» en las opciones avanzadas de la fuente (no recomendado).
- Los usuarios, contraseñas y tokens se ocultan en el registro, así que puede adjuntarse a un informe de error.
- El código parental se guarda como huella con sal, y los errores repetidos de código o de contraseña de perfil imponen ahora una espera creciente (de 5 segundos a 5 minutos).
- Las listas, catálogos o guías de TV desmesurados se rechazan en lugar de saturar la memoria.
- El reproductor de tráileres rechaza las descargas y las solicitudes de cámara, micrófono, ubicación o notificaciones.
- Las herramientas de prueba ya no se incluyen en las versiones publicadas.
- Antes de restaurar, se muestran los servidores de las fuentes de la copia y, si lo hay, su carpeta de red de grabaciones.

### Correcciones

- El título «¿Quién está viendo?» sigue el cambio de idioma.
- En Mi lista, «Marcar como visto» no hacía nada en una serie: ahora marca todos sus episodios.

## 1.0.0-beta.1

*Publicada el 2026-11-23*

Primera beta pública de MilfTV, un reproductor IPTV para Windows. Esta versión reúne todo lo construido hasta ahora; aquí tienes un recorrido completo por lo que sabe hacer. Como toda beta, aún puede contener errores: notifícalos en la pestaña Issues de GitHub.

### Fuentes IPTV

- Cuentas Xtream Codes (servidor, usuario, contraseña), listas M3U/M3U8 (enlace web o archivo local) y portales MAC/Stalker (beta).
- Cada perfil tiene sus propias fuentes, privadas o compartidas con los demás perfiles; solo el perfil que añadió una fuente puede modificarla.
- Un perfil sin ninguna fuente recibe automáticamente la lista gratuita «TV gratuite France» (unos 230 canales franceses gratuitos del proyecto iptv-org).
- Las contraseñas de las fuentes se cifran con tu cuenta de Windows.

### TV en directo y guía de TV

- Canales por categoría con el programa en curso y su progreso; ficha del canal con lo que se emite ahora y a continuación.
- Guía de TV (XMLTV) en cuadrícula, de la propia fuente o de una dirección que elijas.
- Directo en diferido: pausa, retrocede y vuelve al directo (memoria de 60 minutos por defecto).
- Canales favoritos y canales vistos recientemente.

### Películas y series

- Cuadrículas de pósteres con categorías, orden y filtro Todo / Sin ver / Vistas, además de una insignia «Visto» y una barra de progreso.
- Fichas con sinopsis, reparto, nota y tráiler, enriquecidas con TMDB (clave gratuita que se introduce en Ajustes).
- Series: temporadas y episodios con miniaturas; el siguiente episodio empieza solo, con cuenta atrás y la pregunta «¿Sigues ahí?».
- Deja el puntero un momento sobre un póster para ver una vista previa con su tráiler, un botón de sonido y un control de volumen.
- La reproducción se reanuda donde la dejaste; historial y Mi lista para cada perfil.

### Reproductor

- Motor mpv: decodificación por hardware, fuentes 4K y HDR, modo «Imagen de alta calidad» con reducción de bandas en los degradados.
- Visualización fluida que sigue la frecuencia de la pantalla, con vuelta automática a un modo compatible en los PC donde no funciona.
- Pista de audio, subtítulos, dispositivo de salida de audio, formato de imagen, velocidad y volumen hasta el 150 %.
- Menú del clic derecho sobre el vídeo y panel de información de reproducción en directo (códec, resolución, tasa de bits, fotogramas perdidos…).
- Arrastra el vídeo para mover la ventana, doble clic para pantalla completa, atajos de teclado (Espacio, flechas, F, M, R…).
- Los directos que se cortan se reabren automáticamente.

### Minirreproductor

- El vídeo sigue reproduciéndose en una ventana flotante mientras navegas por la aplicación.
- Muévelo donde quieras y cambia su tamaño por los bordes y esquinas; al pasar el puntero aparecen sus controles (reproducir/pausa, saltos, sonido, volver al reproductor completo, detener).

### Grabaciones

- Grabación inmediata desde el reproductor y grabaciones programadas desde la guía de TV.
- Formato TS, MKV o MP4, elección de calidad para flujos de varias tasas de bits, nombres de archivo a tu gusto, parada automática al final del programa.
- Salvaguardas: espacio mínimo en disco, límite de grabaciones simultáneas (las siguientes esperan su turno), PC despierto, confirmación antes de cerrar, aviso si el archivo deja de crecer.

### Perfiles y control parental

- Varios perfiles, cada uno con su avatar (emoji o imagen), su color, una contraseña opcional y sus preferencias (tema, idioma, panel de inicio, historial…).
- Perfiles infantiles: contenido adulto oculto, código parental necesario para cambiar los ajustes protegidos o el tipo de perfil.
- Categorías bloqueadas, bloqueo automático de las categorías para adultos, ajustes protegidos por el código.
- Menú del perfil abajo a la izquierda: editar el perfil, cambiar de perfil, cerrar sesión.

### Interfaz

- Disponible en 6 idiomas: francés, inglés, español, alemán, italiano y portugués.
- Temas claro y oscuro con color a elegir; panel de inicio personalizable.
- Búsqueda en canales, películas, series y programas (Ctrl+F).
- Ajustes organizados por secciones, con buscador.

### Instalación, actualizaciones y copias de seguridad

- Instalador en un clic, sin derechos de administrador; también hay una versión portátil.
- Actualizaciones automáticas desde GitHub, instaladas al cerrar MilfTV para no interrumpir nada; canales Estable y Beta, con vuelta a Estable en cualquier momento.
- Copia de seguridad y restauración de la configuración (perfiles, fuentes, ajustes, historial, Mi lista…), con contraseña opcional para llevarla a otro PC.
- Notas de la versión en la aplicación (Ajustes › Datos y acerca de › Notas de la versión).

### Limitaciones conocidas

- Solo Windows 10 y 11 de 64 bits.
- El contenido HDR se muestra en SDR (con conversión de tonos).
- El instalador aún no está firmado: en el primer inicio, Windows SmartScreen puede mostrar un aviso (haz clic en «Más información» y luego en «Ejecutar de todas formas»).
- Las grabaciones solo se hacen mientras MilfTV está abierto.
