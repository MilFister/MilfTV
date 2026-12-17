<p align="center"><img src="docs/logo.png" width="96" alt="Logótipo do MilfTV"></p>

<h1 align="center">MilfTV</h1>

<p align="center">Um leitor IPTV moderno para Windows, Android e Android TV: TV em direto com guia de programação, filmes e séries, gravações, perfis e controlo parental.</p>

<p align="center">
  <a href="https://github.com/MilFister/MilfTV/releases"><img alt="Versão mais recente" src="https://img.shields.io/github/v/release/MilFister/MilfTV?include_prereleases&label=versão"></a>
  <img alt="Windows 10 e 11" src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?logo=windows">
  <img alt="Android 8.0 ou posterior, Android TV" src="https://img.shields.io/badge/Android-8.0%2B%20%7C%20TV-3DDC84?logo=android">
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet">
  <a href="LICENSE"><img alt="Licença: GPL-3.0-or-later" src="https://img.shields.io/badge/licença-GPL--3.0--or--later-blue"></a>
</p>

<p align="center"><a href="README.md">English</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <a href="README.de.md">Deutsch</a> · <a href="README.it.md">Italiano</a> · <b>Português</b></p>

> [!IMPORTANT]
> O MilfTV está em **beta**: funciona, mas ainda pode encontrar erros. Comunique-os no separador [Issues](https://github.com/MilFister/MilfTV/issues).
>
> O MilfTV é apenas um leitor: não fornece nenhum canal, filme ou série. Utilize-o com a sua própria subscrição IPTV ou com listas que tenha o direito de ver.

![Ecrã inicial do MilfTV](docs/screenshots/en/home.png)

## Índice

- [Funcionalidades](#funcionalidades)
- [Capturas de ecrã](#capturas-de-ecrã)
- [Transferência e instalação](#transferência-e-instalação)
- [Primeiros passos](#primeiros-passos)
- [Android e Android TV](#android-e-android-tv)
- [Configuração remota](#configuração-remota)
- [Temas](#temas)
- [Atualizações e canal beta](#atualizações-e-canal-beta)
- [Os seus dados e a sua privacidade](#os-seus-dados-e-a-sua-privacidade)
- [Atalhos de teclado](#atalhos-de-teclado)
- [Resolução de problemas](#resolução-de-problemas)
- [Compilar a partir do código-fonte](#compilar-a-partir-do-código-fonte)
- [Notas da versão](#notas-da-versão)
- [Licença](#licença)

## Funcionalidades

**Fontes IPTV**
- Contas Xtream Codes, listas M3U/M3U8 (ligação ou ficheiro local) e portais MAC/Stalker (beta).
- Cada perfil tem as suas próprias fontes, privadas ou partilhadas.

**TV em direto**
- Canais por categoria com o programa em curso e o seu progresso, canais favoritos e vistos recentemente.
- Guia de TV (XMLTV) em grelha, da sua fonte ou de um endereço à sua escolha, utilizável com o rato, o teclado e o comando.
- Diferido: pause, recue e volte ao direto.
- Volte ao canal anterior (tecla Z ou botão do leitor) e aceda diretamente a um canal introduzindo o seu número.

**Filmes e séries**
- Grelhas de cartazes com categorias, ordenação e filtro «vistos / não vistos / em curso».
- Fichas com sinopse, elenco, classificação e trailer, enriquecidas pelo [TMDB](https://www.themoviedb.org) (chave gratuita).
- Pré-visualização ao passar o ponteiro sobre um cartaz, com trailer e controlo de volume.
- Retome onde parou, episódio seguinte automático, temporada e episódio em curso no ecrã inicial, histórico e A minha lista para cada perfil.

**Leitor**
- Motor [mpv](https://mpv.io): descodificação por hardware, fontes 4K e HDR, modo de imagem de alta qualidade.
- Visualização fluida à frequência do ecrã, com alternativa automática nos PC que não a suportam.
- Faixas de áudio, legendas, saída de áudio, formato de imagem, velocidade, volume até 150 %.
- Controlos que se ocultam quando o rato deixa de se mover (atraso ajustável), menu do clique direito, painel de informações de reprodução, atalhos de teclado.
- Botões Anterior e Seguinte: canal vizinho em direto, episódio vizinho numa série, de uma temporada para a outra.
- Minileitor: continue a ver numa janela flutuante e redimensionável enquanto navega.
- Transmissão para um Chromecast, um televisor Google TV ou um televisor inteligente DLNA na mesma rede; o MilfTV serve então de comando.

**Gravações**
- Gravação imediata e gravações agendadas a partir do guia de TV, em TS, MKV ou MP4 (TS no Android).
- Salvaguardas: espaço em disco, limite de gravações simultâneas, dispositivo mantido ativo, confirmação antes de fechar. No Android, a gravação continua com a aplicação em segundo plano ou o ecrã desligado.

**Perfis e controlo parental**
- Vários perfis com avatar, cor, palavra-passe opcional e preferências próprias.
- Perfis infantis, código parental, categorias bloqueadas, bloqueio automático das categorias para adultos.

**Em todos os seus dispositivos**
- Windows (x64 e ARM64), Android para telemóveis e tablets, e Android TV controlado com o comando.
- Configuração remota cifrada: fontes, perfis, preferências, histórico, A minha lista e favoritos partilhados entre os seus dispositivos.

**E ainda**
- 6 idiomas: português, inglês, francês, espanhol, alemão, italiano.
- Onze estilos de interface, um atelier para criar os seus próprios temas e um ecrã inicial que organiza por arrastar e largar.
- Pesquisa global (Ctrl+F), atualizações automáticas no Windows (canais Estável e Beta), cópia de segurança e restauro da configuração, notas da versão na aplicação.

## Capturas de ecrã

| | |
|---|---|
| ![Quem está a ver?](docs/screenshots/en/profiles.png) **Perfis** | ![Filmes com pré-visualização](docs/screenshots/en/movies.png) **Filmes e pré-visualização** |
| ![Ficha de uma série](docs/screenshots/en/series.png) **Ficha de uma série** | ![Leitor e informações de reprodução](docs/screenshots/en/player.png) **Leitor e informações de reprodução** |
| ![Minileitor](docs/screenshots/en/mini.png) **Minileitor** | ![Definições](docs/screenshots/en/settings.png) **Definições: atualizações e cópia de segurança** |

<sub>As capturas mostram a interface em inglês e um catálogo de um servidor de teste com títulos e cartazes inventados. Imagem do trailer: *Big Buck Bunny* © Blender Foundation, CC BY 3.0.</sub>

## Transferência e instalação

Transfira a versão mais recente na página [Releases](https://github.com/MilFister/MilfTV/releases).

### Windows

| Ficheiro | O que é |
|---|---|
| `MilfTV.App-beta-Setup.exe` | **Instalador (recomendado).** Instala o MilfTV para a sua conta Windows, sem direitos de administrador, com um atalho no menu Iniciar e atualizações automáticas; o atalho no ambiente de trabalho é proposto no primeiro arranque. |
| `MilfTV.App-beta-Portable.zip` | **Versão portátil.** Descompacte-a onde quiser e execute `MilfTV.exe`; nada é instalado. |
| `MilfTV.App-beta-arm64-Setup.exe` | **Instalador para Windows em ARM** (PC ARM64, por ex. Snapdragon). Igual ao anterior, em versão ARM64 nativa. |
| `MilfTV.App-beta-arm64-Portable.zip` | **Versão portátil para Windows em ARM.** |

**Requisitos**
- Windows 10 ou 11, num PC de 64 bits (Intel / AMD) ou num PC Windows em ARM (ARM64).
- Uma placa gráfica compatível com Direct3D 11 e com o controlador atualizado.
- O runtime WebView2 (incluído no Windows 10/11) para os trailers.

**Windows SmartScreen.** O instalador ainda não está assinado, por isso o Windows pode mostrar «O Windows protegeu o computador» da primeira vez. Clique em **Mais informações** e depois em **Executar mesmo assim**.

**Desinstalar** a partir de Definições do Windows › Aplicações. Os seus perfis, definições e histórico são mantidos (ver [Os seus dados](#os-seus-dados-e-a-sua-privacidade)).

### Android

| Ficheiro | O que é |
|---|---|
| `MilfTV-<version>-android.apk` | **Telemóveis e tablets** com Android 8.0 ou posterior (processador ARM de 64 bits). |
| `MilfTV-<version>-androidtv.apk` | **Televisores e boxes Android TV / Google TV** com Android 8.0 ou posterior (ARM de 32 e 64 bits). Uma aplicação à parte, concebida para o comando: pode ser instalada ao lado da versão para telemóvel, com os seus próprios dados. |

**Instalação.** O MilfTV não está no Google Play: abra o APK transferido no dispositivo e, quando o Android pedir, permita a instalação a partir dessa origem (navegador ou gestor de ficheiros). Num televisor, copie o APK com uma pen USB e abra-o com um gestor de ficheiros, ou instale-o a partir de um computador com `adb install`.

**Assinatura.** Os APK são assinados com a chave do projeto; a respetiva impressão digital está em [SECURITY.md](SECURITY.md). Para atualizar, instale o novo APK por cima do anterior: os seus dados são mantidos.

## Primeiros passos

1. **Crie o seu perfil** no primeiro arranque (nome, avatar, palavra-passe opcional).
2. **Adicione uma fonte**: uma conta Xtream Codes (servidor, utilizador, palavra-passe), uma lista M3U (ligação ou ficheiro) ou um portal MAC.
3. **Opcional: adicione uma chave TMDB** em Definições › Cartazes e fichas para obter cartazes de qualidade, sinopses, elenco e trailers. A chave é gratuita em [themoviedb.org](https://www.themoviedb.org/settings/api).
4. Explore a **TV em direto**, o **Guia de TV**, os **Filmes** e as **Séries**. No Windows, clique com o botão direito no vídeo para o áudio, as legendas e muito mais.
5. **Vários dispositivos?** Crie uma [configuração remota](#configuração-remota) no primeiro e depois abra-a nos outros: não tem de voltar a introduzir nada.

## Android e Android TV

As versões Android têm o mesmo catálogo, leitor (mpv), perfis, guia de TV, gravações, transmissão e configuração remota que a versão Windows. A versão para telemóvel tem uma interface tátil com uma barra de navegação em baixo; a versão TV foi concebida para o comando.

**Com o comando (Android TV)**
- As setas percorrem o menu, as filas, as grelhas, as fichas e o guia; OK seleciona. Num campo de texto, OK abre o teclado.
- Voltar fecha primeiro um menu, um painel ou os controlos do leitor e depois regressa à página anterior.
- No leitor, com os controlos ocultos: Esquerda recua 10 s, Direita avança 30 s, Cima e Baixo mudam de canal na TV em direto, OK mostra os controlos. As teclas numéricas mudam para o canal com esse número, e Reproduzir/Pausa também funciona. As teclas de faixa anterior / seguinte, se o comando as tiver, passam para o canal ou episódio anterior ou seguinte.

**Gravações no Android**
- Os ficheiros vão para `Android/data/io.github.milfister.milftv/files/Movies/MilfTV` (versão TV: `io.github.milfister.milftv.tv`) e podem ser reproduzidos a partir da página Gravações.
- A gravação continua com a aplicação em segundo plano ou o ecrã desligado, com uma notificação «A gravar: …»: permita as notificações quando o Android pedir (Android 13 e posterior).
- Os ficheiros estão sempre em formato TS: o motor de vídeo do Android não consegue mudar de contentor. Os fluxos HLS são suportados quando usam segmentos MPEG-TS, sem cifragem ou cifrados com AES-128; os fluxos protegidos por DRM, os segmentos fMP4 e os fluxos com áudio separado não podem ser gravados (a mensagem de erro indica-o).
- A gravação abre uma segunda ligação ao seu fornecedor: uma subscrição limitada a uma só ligação pode recusá-la enquanto estiver a ver um canal.

**Convém saber**
- Ainda sem atualizações automáticas: instale o novo APK por cima do anterior.
- Desinstalar apaga os dados da aplicação **e as gravações**: exporte primeiro uma cópia de segurança (Definições › Dados e acerca de) e copie as suas gravações.

## Configuração remota

A configuração remota (Definições › Dados e acerca de) partilha as suas fontes IPTV, perfis, preferências, controlo parental, histórico, A minha lista e favoritos entre os seus PC, telemóveis e televisores.

- **Onde a guardar:** uma pasta local ou de rede (NAS, partilha SMB) ou uma pasta sincronizada pelo OneDrive, Google Drive ou Dropbox (Windows); um servidor WebDAV (Nextcloud, Synology…), FTP/FTPS ou SFTP com palavra-passe ou chave privada (Windows e Android).
- **Cifrada de ponta a ponta** com a palavra-passe escolhida ao criá-la: nunca é enviada, e o armazenamento só vê um ficheiro ilegível. O MilfTV pede-a sempre que abre, uma vez em cada dispositivo ou a cada 7 ou 30 dias, à sua escolha.
- Cada dispositivo guarda uma cópia local, usada quando o armazenamento não responde, e as alterações feitas em vários dispositivos são combinadas. Uma cópia antiga reposta no armazenamento é recusada.
- Com SFTP, a impressão digital da chave do servidor é mostrada no primeiro contacto: compare-a com a do seu servidor e confirme antes de a palavra-passe ser enviada.

## Temas

- **Onze estilos de interface** (Definições › Aspeto e idioma › Tema): cada um muda a posição do menu, o fundo, os tipos de letra, os efeitos e a disposição do início, em versão clara e escura.
- **Atelier de temas**: cores, tipos de letra, imagem de fundo, efeitos e menu, separador a separador, com pré-visualização em tempo real; uma folha de estilos semelhante ao CSS define cada elemento, com a respetiva referência integrada.
- **Ecrã inicial à medida**: «Personalizar o início» permite mover, redimensionar, adicionar ou remover os seus blocos por arrastar e largar.
- Exporte um tema para um ficheiro `.milftv-theme`, importe os de outras pessoas e partilhe os seus no separador [Issues](https://github.com/MilFister/MilfTV/issues/new/choose) (modelo «Share a theme / Partager un thème»).

## Atualizações e canal beta

No Windows, a versão instalada procura atualizações no GitHub pouco depois de arrancar e depois a cada 12 horas. Uma nova versão é transferida em segundo plano e instalada **ao fechar o MilfTV**, por isso nada é interrompido. «Reiniciar para instalar», em Definições › Dados e acerca de, fá-lo de imediato.

- **Estável** recebe as versões testadas; **Beta** recebe as novidades mais cedo, com mais risco de erros. Uma instalação beta mantém-se em Beta por predefinição.
- Mude de canal em Definições › Dados e acerca de › Canal de atualizações. A passagem para Beta cria primeiro uma cópia automática da sua configuração.
- Voltar ao Estável com uma beta instalada reinstala a versão estável mais recente, mesmo que seja mais antiga; os seus perfis e definições são mantidos.

No Android, instale o novo APK por cima do anterior (ver [Android e Android TV](#android-e-android-tv)).

## Os seus dados e a sua privacidade

O MilfTV **não tem conta, publicidade nem telemetria**. Liga-se apenas:
- às suas fontes IPTV e aos endereços de guia de TV que indicar;
- ao TMDB, se tiver introduzido uma chave (cartazes, fichas, pesquisa de trailers);
- ao YouTube (modo de privacidade melhorada) para reproduzir os trailers;
- ao GitHub, para procurar atualizações (Windows);
- ao armazenamento da sua configuração remota, se tiver criado uma;
- aos televisores e dispositivos Chromecast da sua rede local, quando abre o menu Transmissão.

**No Windows**

| Dados | Localização |
|---|---|
| Perfis, fontes, definições | `%APPDATA%\MilfTV\settings.json` |
| Imagens dos perfis | `%APPDATA%\MilfTV\avatars` |
| Histórico, A minha lista, favoritos, lista de gravações, guia de TV | `%LOCALAPPDATA%\MilfTV\milftv.db` |
| Cache de imagens e catálogos, memória do diferido | `%LOCALAPPDATA%\MilfTV\cache` |
| Cópias automáticas | `%LOCALAPPDATA%\MilfTV\backups` |
| Registos | `%LOCALAPPDATA%\MilfTV\logs` |
| Aplicação instalada | `%LOCALAPPDATA%\MilfTV.App` |
| Gravações | `Vídeos\MilfTV` (configurável) |

As palavras-passe das fontes e a chave TMDB são cifradas com a sua conta Windows (DPAPI); as palavras-passe dos perfis e o código parental são guardados apenas como impressões digitais (hashes).

**No Android**, tudo é guardado no armazenamento privado da aplicação, fora do alcance das outras aplicações e excluído da cópia de segurança na nuvem e da transferência para um novo dispositivo (use a cópia de segurança do MilfTV ou a configuração remota). As palavras-passe são cifradas com uma chave do Android Keystore própria do dispositivo.

O controlo parental mantém as crianças afastadas dos conteúdos para adultos e das definições protegidas, mas quem usar a sua sessão do Windows pode sempre alterar o ficheiro de definições. Para uma verdadeira separação, dê a cada criança a sua própria conta Windows.

**Cópia de segurança e restauro** (Definições › Dados e acerca de) guarda os seus perfis, fontes, definições, histórico, A minha lista, favoritos e lista de gravações num ficheiro `.milftv-backup`. Os vídeos gravados, o guia de TV e as caches não são incluídos. Adicione uma palavra-passe à cópia para restaurar as palavras-passe das fontes noutro dispositivo: os endereços dos servidores passam então também a ser cifrados.

## Atalhos de teclado

| Tecla | Ação |
|---|---|
| Espaço | Reproduzir / pausa |
| ← / → | Recuar 10 s / avançar 30 s (Ctrl: 1 min) |
| ↑ / ↓ | Canal anterior / seguinte |
| Page Up / Page Down | Canal ou episódio anterior / seguinte |
| Z | Voltar ao canal que estava a ver imediatamente antes |
| 0 – 9 | Ir para o canal com esse número (TV em direto) |
| Shift+↑ / Shift+↓, roda do rato | Volume |
| F, duplo clique | Ecrã inteiro |
| L | Voltar ao direto |
| C | Lista de canais |
| A | Áudio e legendas |
| R | Gravar |
| M | Sem som |
| I | Minileitor |
| Esc | Sair do ecrã inteiro e depois reduzir ao minileitor |
| Ctrl+F | Pesquisar |

No guia de TV: Cima e Baixo mudam de canal, Esquerda e Direita passam ao programa anterior ou seguinte, Enter seleciona o programa e, uma segunda vez, reproduz o canal se o programa estiver a ser emitido. As teclas do comando são descritas em [Android e Android TV](#android-e-android-tv).

## Resolução de problemas

- **Há som mas não há imagem** (máquina virtual, ambiente de trabalho remoto, controlador muito antigo): o MilfTV precisa da aceleração gráfica Direct3D 11. Atualize o controlador da sua placa gráfica.
- **A janela não aparece**: o MilfTV passa sozinho para o modo de visualização compatível no arranque seguinte. Também o pode iniciar com `MilfTV.exe --safe-mode`.
- **«O certificado de segurança do servidor não é válido»**: o seu fornecedor usa um certificado HTTPS inválido. Se confiar nele, marque «Aceitar um certificado inválido» nas opções avançadas da fonte; numa rede pública, a ligação a esse servidor poderia ser intercetada.
- **Um canal não reproduz**: verifique-o noutro leitor; o MilfTV volta a ligar os diretos automaticamente até 5 vezes em 2 minutos.
- **Android: «Aplicação não instalada»**: já está instalada uma versão do MilfTV assinada com outra chave (uma versão de teste, por exemplo). Exporte uma cópia de segurança, desinstale-a e depois instale o novo APK.
- **Android: a gravação é interrompida quando a aplicação passa para segundo plano**: permita as notificações do MilfTV e, se o seu dispositivo tiver um modo de poupança de energia agressivo, exclua o MilfTV da otimização da bateria.
- **Palavras-passe a introduzir novamente**: o MilfTV avisa quando não consegue decifrar as palavras-passe guardadas (dados copiados de outro dispositivo, chave de cifragem reposta); volte a introduzi-las em Definições › Fontes IPTV.
- **Comunicar um problema a partir da aplicação**: Definições › Dados e acerca de › Comunicar um problema prepara uma comunicação já preenchida no GitHub (é necessária uma conta GitHub) com as informações técnicas, e guarda um registo para anexar em que os endereços dos servidores, os nomes dos perfis e das fontes e as credenciais ficam ocultos. No Android TV, leia o código QR com o telemóvel. Depois de um encerramento inesperado, o MilfTV propõe comunicá-lo no arranque seguinte.
- **Registos**: Definições › Dados e acerca de › Abrir a pasta de registos. Junte o registo mais recente ao seu relatório depois de o ver: pode mencionar o endereço do seu servidor.

## Compilar a partir do código-fonte

**Windows.** Requisitos: Windows, o [SDK .NET 10](https://dotnet.microsoft.com/download) e o runtime WebView2.

1. Transfira uma compilação da **libmpv** (`mpv-dev-x86_64-*.7z` em [shinchiro/mpv-winbuild-cmake](https://github.com/shinchiro/mpv-winbuild-cmake/releases)) e copie `libmpv-2.dll` para `native/`. Com cerca de 120 MB, é demasiado grande para o repositório. `native/vulkan-1.dll` (carregador Vulkan da Khronos) já está incluído. Para a versão **ARM64** (PC Windows em ARM), coloque a `libmpv-2.dll` de `mpv-dev-aarch64-*.7z` em `native/arm64/` (o seu carregador Vulkan ARM64 já está incluído) e execute `release.ps1` com `-Arch arm64`: tem os seus próprios canais de atualização.
2. Compile e execute:

```powershell
dotnet build src/MilfTV -c Debug
```

3. Versão de publicação com o instalador (Velopack, restaurado através de `dotnet tool restore`):

```powershell
.\build\release.ps1 -UpdateRepo https://github.com/MilFister/MilfTV -Version 1.0.0-beta.4 -Channel beta
```

`build\release.ps1` publica um executável único, cria o instalador, a versão portátil e os pacotes de atualização em `artifacts\releases`, junta as notas da versão e pode publicar no GitHub (`-Upload`, com `$env:GITHUB_TOKEN`) ou assinar os ficheiros (`-SignParams`, `-AzureSignFile`). `build\changelog.ps1` gera novamente os ficheiros `CHANGELOG` a partir de `src/MilfTV/Assets/changelog.json`, que a aplicação também mostra.

**Android e Android TV.** Requisitos: o SDK .NET 10 com a carga de trabalho Android (`dotnet workload install android`), o SDK Android (API 36) e o JDK 17.

1. Transfira a **libmpv-android** 1.1.0 (`libmpv-1.1.0.aar`, Maven Central `dev.jdtech.mpv:libmpv`) para `native/android/`.
2. Crie uma única vez a chave de assinatura das versões de publicação: `build\new-android-key.ps1` pede uma palavra-passe e guarda a chave em `%USERPROFILE%\.milftv-signing`, fora do repositório. Guarde uma cópia: sem ela, nenhuma atualização poderá ser instalada por cima de uma instalação existente. Sem chave, o APK é assinado com a chave de depuração do Android (um aviso lembra-o disso).
3. Compile os APK (acrescente `-p:AndroidSdkDirectory=…` e `-p:JavaSdkDirectory=…` se o SDK e o JDK não estiverem nas localizações predefinidas):

```powershell
dotnet publish src/MilfTV.Android -c Release
```

```powershell
dotnet publish src/MilfTV.AndroidTV -c Release
```

O número de versão interno do Android (versionCode) é calculado a partir de `<Version>` em `src\AndroidRelease.props`, que também configura a assinatura.

| Pasta | Conteúdo |
|---|---|
| `src/MilfTV/Core` | Modelos, estado central, atualizações, cópias de segurança, configuração remota (`RemoteConfig`), transmissão (`Cast`) |
| `src/MilfTV/Providers` | Fontes Xtream, M3U e Stalker |
| `src/MilfTV/Epg` | Guia de TV XMLTV |
| `src/MilfTV/Player` | Ligação à libmpv e superfície de vídeo |
| `src/MilfTV/Recording` | Gravações |
| `src/MilfTV/Theming` | Temas, atelier de temas, folha de estilos |
| `src/MilfTV/ViewModels`, `Views`, `Controls` | Interface (Avalonia, MVVM) |
| `src/MilfTV/Assets/i18n` | Traduções (6 idiomas) |
| `src/MilfTV.Android` | Versão Android: atividade, serviços do sistema, interface móvel; reutiliza o código de `src/MilfTV` |
| `src/MilfTV.AndroidTV` | Versão Android TV: interface para o comando, banner do iniciador |

Criado com [Avalonia](https://avaloniaui.net), [mpv](https://mpv.io), [Velopack](https://velopack.io) e [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet).

## Notas da versão

Consulte [CHANGELOG.pt.md](CHANGELOG.pt.md), também disponíveis na aplicação (Definições › Dados e acerca de › Notas da versão).

## Licença

O MilfTV é software livre distribuído sob a [GNU General Public License](LICENSE), versão 3 ou (à sua escolha) qualquer versão posterior (GPL-3.0-or-later). Inclui componentes de terceiros (libmpv, libmpv-android e FFmpeg, o carregador Vulkan, Avalonia, SkiaSharp, SSH.NET…), indicados com as respetivas licenças em [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

Este produto usa a API do TMDB, mas não é aprovado nem certificado pelo TMDB.
