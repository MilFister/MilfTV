# MilfTV - Notas da versão

[English](CHANGELOG.md) | [Français](CHANGELOG.fr.md) | [Español](CHANGELOG.es.md) | [Deutsch](CHANGELOG.de.md) | [Italiano](CHANGELOG.it.md) | [Português](CHANGELOG.pt.md)

Todas as alterações relevantes do MilfTV, da mais recente para a mais antiga.

## 1.0.0-beta.5

*Publicada em 2026-12-17*

Botões Anterior e Seguinte no leitor: mude de canal em direto, ou de episódio numa série, de uma temporada para a outra.

### Novidades

- Botões Anterior e Seguinte no leitor, de cada lado de Recuar / Avançar: em direto passam para o canal vizinho da lista atual; numa série, para o episódio vizinho, também no início ou no fim de uma temporada. Atalhos: Page Up / Page Down e as teclas de faixa anterior / seguinte dos teclados multimédia e dos comandos.

### Alterações

- No fim do último episódio de uma temporada, o episódio seguinte proposto é o primeiro da temporada seguinte.
- O botão que volta ao canal visto logo antes (tecla Z) passa a chamar-se «Último canal visto», para não ser confundido com os novos botões.

## 1.0.0-beta.4

*Publicada em 2026-12-05*

Comunique um problema ou sugira uma ideia a partir da aplicação: um formulário prepara a comunicação no GitHub, com as informações técnicas e um registo em que os seus endereços e credenciais ficam ocultos; no Android TV, um código QR para ler com o telemóvel.

### Novidades

- Comunicar um problema e Sugerir uma ideia (Definições › Dados e acerca de): título, descrição e informações técnicas (versão, sistema, dispositivo, definições de vídeo, tipos de fontes, nunca endereços nem credenciais), mostradas antes do envio. «Abrir no GitHub» abre a comunicação já preenchida no navegador: basta iniciar sessão e submeter.
- Registo para anexar: «Guardar o registo» prepara uma cópia do fim do registo em que ficam ocultos os endereços dos servidores, os endereços IP e MAC, os e-mails, os nomes dos perfis e das fontes e as credenciais. Também serve no Android, onde o registo não estava acessível.
- Android TV e dispositivos sem navegador: um código QR abre a comunicação já preenchida no telemóvel. No ecrã «Reprodução impossível», o botão Comunicar inclui o tipo de conteúdo e a mensagem de erro; e se o MilfTV se fechou devido a um erro, uma notificação propõe comunicá-lo no arranque seguinte.

### Alterações

- A lista gratuita «TV gratuite France» já não é adicionada automaticamente aos perfis sem fonte: o MilfTV é apenas um leitor e não fornece nenhum canal. Um perfil sem fonte abre no ecrã de boas-vindas, que propõe adicionar uma. Os perfis que já têm esta lista mantêm-na: elimine-a em Definições › Fontes IPTV se não a utilizar.
- Licença clarificada: o MilfTV é distribuído sob a GPL, versão 3 ou qualquer versão posterior (GPL-3.0-or-later). Os avisos de licença indicam agora as versões exatas da libmpv incluídas no Windows e no Android, e onde encontrar o respetivo código-fonte. O código-fonte completo da libmpv para Windows está anexado a esta versão.

### Correções

- Uma série terminada sai de «As suas séries em curso» no ecrã inicial assim que acaba o último episódio, mesmo iniciado a partir do ecrã inicial; antes era preciso abrir a sua ficha e reiniciar o MilfTV. Da mesma forma, uma série marcada como vista (ou de novo em curso) na sua ficha é atualizada de imediato no ecrã inicial.

## 1.0.0-beta.3

*Publicada em 2026-11-29*

Configuração remota: partilhe as suas fontes, perfis, histórico e listas entre os seus dispositivos, cifrados com uma palavra-passe. Temas completos e atelier de temas: menu, fundo, tipos de letra, efeitos, folha de estilo e um início que compõe arrastando os blocos. E ainda: o MilfTV chega ao Android, para telemóveis, tablets e televisores (Android TV, para usar com o comando), transmissão para um Chromecast ou um televisor DLNA, temporada e episódio das suas séries no início e ligação ao código-fonte no GitHub.

### Novidades

- Configuração remota (Definições › Dados e acerca de): partilhe as suas fontes IPTV, perfis, preferências, controlo parental, histórico, A minha lista e favoritos entre os seus dispositivos. Fica guardada onde quiser: pasta local ou de rede (NAS, partilha SMB, NFS montado), pasta sincronizada pelo OneDrive, Google Drive ou Dropbox, servidor WebDAV (Nextcloud, Synology…), FTP/FTPS ou SFTP (palavra-passe ou chave privada).
- Cifrada de ponta a ponta com uma palavra-passe escolhida na criação, pedida sempre que o MilfTV abre, uma vez por dispositivo, ou a cada 7 ou 30 dias, à sua escolha. Cada dispositivo guarda uma cópia local, usada se o armazenamento não responder, e as alterações feitas em vários dispositivos são combinadas.
- Transmissão para o televisor: no leitor, o botão Transmitir envia o canal, o filme ou o episódio para um Chromecast, um televisor Google TV ou uma smart TV DLNA (Samsung, LG, Sony, Philips…) da mesma rede. O MilfTV serve então de comando: reproduzir, pausa, avançar, volume e retomar onde ficou. Durante a transmissão, tudo o que iniciar vai para o televisor. No Windows e no Android.
- Versão Android para telemóveis e tablets (Android 8.0 ou mais recente): o mesmo catálogo, o mesmo leitor, os perfis, o guia de TV, as gravações, a transmissão e a configuração remota que no Windows, numa interface tátil com barra de navegação em baixo. O vídeo é reproduzido em ecrã inteiro na horizontal, as palavras-passe são cifradas pelo Keystore do Android, e a cópia de segurança e o restauro usam o seletor de ficheiros do sistema. O APK instala-se a partir da página Releases do projeto.
- Versão Android TV: uma aplicação à parte, pensada para o comando, que se instala ao lado da versão para telemóvel, com os seus próprios dados. Aparece na fila de aplicações do televisor; o menu lateral abre-se quando se volta a ele, o elemento selecionado fica bem visível e as setas percorrem as filas, as grelhas, as fichas e o guia. No leitor, com os controlos ocultos: Esquerda recua 10 s, Direita avança 30 s, Cima e Baixo mudam de canal em direto, OK mostra os controlos; Voltar fecha primeiro os painéis e os controlos, depois o leitor. A fonte e o perfil escolhem-se numa janela adaptada ao comando.
- Guia de programação com o teclado e o comando: Cima e Baixo mudam de canal, Esquerda e Direita passam ao programa anterior ou seguinte, Enter seleciona o programa e, premido de novo, inicia o canal se estiver a ser emitido.
- Onze estilos de interface (Definições › Aspeto e idioma › Tema): Cinema, Vidro, Constelação, Horizonte, Néon, Elétrico, Citrino, Estúdio, Mosaico, Retro e Papel. Cada um muda muito mais do que as cores: posição do menu (à esquerda, só ícones ou em cima), fundo em gradiente, tipos de letra, efeitos ao passar sobre os cartazes e disposição do início. Alguns seguem o aspeto geral das grandes plataformas de vídeo, com nomes e cores próprios; Mosaico, Retro e Papel mostram o que mais um tema consegue fazer.
- Atelier de temas: crie um tema completo, separador a separador — cores das versões escura e clara, tipos de letra e tamanho da interface, fundo (gradiente ou imagem integrada, escurecida e desfocada), efeitos (ao passar o rato, sombras, animações), menu (posição, ordem, nomes, entradas ocultas) — com pré-visualização em direto em toda a aplicação. Para ir mais longe, uma folha de estilo parecida com CSS ajusta cada elemento (cartazes, destaque, botões, menu…), com referência integrada, exemplos para inserir e erros assinalados linha a linha. Exporte o tema para um ficheiro .milftv-theme, importe os de outras pessoas e partilhe as suas criações na página GitHub do MilfTV.
- Início à medida: «Personalizar o início» transforma o início numa grelha de blocos que se movem arrastando, com o rato ou com o dedo. Coloque blocos lado a lado e ajuste a largura, adicione ou remova blocos (destaque, continuar a ver, séries em curso, A minha lista, sugestões, canais favoritos ou recentes, novidades, atalhos…) e escolha para cada um o título, as miniaturas (cartazes, largas ou pequenas), o tamanho e a apresentação (fila ou grelha). A disposição é guardada no tema e segue com ele.
- Séries em curso: o início mostra onde vai — «T2 · E5» no cartaz, «Temporada 2 · Episódio 5» por baixo, com o tempo restante ou «Episódio terminado» — tanto em Continuar a ver como nas suas séries em curso.
- Mudança de tema suave: a passagem do tema escuro para o claro, e vice-versa, bem como a mudança do tema de cor, fazem-se agora com uma transição gradual. Sem transição se os efeitos de animação estiverem desativados no Windows.
- Ligação para o código-fonte do MilfTV no GitHub em Definições › Dados e acerca de.
- Visto num relance: nas fichas, a caixa de visto de um filme visto fica verde, tal como os botões de uma série, temporada ou episódio marcados como vistos. Com um tema verde (Esmeralda…), é exatamente o verde do tema.
- Canal anterior e número do canal: a tecla Z (ou o novo botão do leitor) volta ao canal que estava a ver antes, e escrever um número no teclado ou no comando muda para esse canal («Nenhum canal n.º 99» se não existir).
- Filmes e séries: novo filtro «Em curso», ao lado de «Já vistos» e «Ainda não vistos», para encontrar o que começou sem acabar.
- Android: os fluxos HLS também são gravados, a partir do leitor ou do guia de TV, incluindo os cifrados com AES-128, na qualidade escolhida em Definições › Gravações. Os fluxos protegidos por DRM, em segmentos fMP4 ou com o som à parte não podem ser gravados: uma mensagem explica porquê.

### Correções

- Navegação muito mais fluida, sobretudo com um catálogo grande: as páginas já abertas (Início, Filmes, Séries, TV em direto, Guia de TV, Definições) reaparecem de imediato em vez de serem reconstruídas, os cartazes são cerca de 5 vezes mais leves, as filas do início só criam as miniaturas visíveis, o deslocamento da grelha de filmes e séries já não dá solavancos e a pesquisa numa lista espera que acabe de escrever. No Windows, o código da aplicação passa a ser pré-compilado: a janela fica pronta duas vezes mais depressa no arranque.
- Sob os cartazes das filas (início, fichas), a última linha de texto — ano, temporada e episódio, tempo restante — já não é cortada.
- A janela desloca-se agarrando-a em qualquer ponto da barra superior, e não apenas pelo logótipo, como durante a reprodução; um duplo clique maximiza-a ou restaura-a.
- Android: a seta de retroceder do leitor fecha o vídeo. Antes deixava-o congelado no ecrã, sem controlos, e era preciso forçar o fecho da aplicação.
- Leitor: as barras superior e inferior e o ponteiro ocultam-se de forma fiável quando o rato fica parado, em ecrã inteiro e em janela (podiam ficar visíveis durante toda a reprodução). O tempo ajusta-se em Definições › Reprodução e vídeo (3 s por predefinição); continuam visíveis enquanto o ponteiro estiver sobre um botão.
- Android: a cópia de segurança e o restauro funcionam (escolher o ficheiro não fazia nada), tal como escolher uma lista M3U do dispositivo; as gravações podem ser reproduzidas.
- Android TV: durante a reprodução, premir Voltar já não fecha ao mesmo tempo o vídeo e a página. No telemóvel e no televisor, voltar ao ecrã inicial do sistema põe sempre a reprodução em pausa, mesmo durante o carregamento.
- Segurança: o certificado dos fluxos https é verificado, no Windows e no Android (uma fonte definida para aceitar um certificado inválido mantém essa escolha). Uma cópia de segurança ou uma configuração remota adulterada já não consegue fazer contactar uma partilha de rede, apagar um ficheiro nem bloquear a aplicação com um tema mal formado.
- Guia de TV com teclado e comando: já não há erro depois de mudar de categoria ou de dia. As páginas que se deixam libertam os seus recursos: menos trabalho em segundo plano depois de algumas idas e voltas.
- Configuração remota: uma cópia antiga reposta no armazenamento é recusada (traria de volta o antigo PIN parental e os perfis antigos) e o ficheiro já não pode tornar a regra da palavra-passe menos exigente. O histórico, A minha lista e os favoritos vindos de outro dispositivo aparecem logo, sem reiniciar.
- Leitor, início e gravações: depois de uma mudança rápida de canal, o programa mostrado é o do canal que está a ver; o início atualiza-se sem reconstruir tudo (mais fluido); Cancelar para uma gravação iniciada no leitor, e um cancelamento já não é marcado como falha.
- Android: as gravações continuam com a aplicação em segundo plano ou o ecrã desligado (notificação «A gravar») e gravar a partir do leitor finalmente escreve um ficheiro (fluxos MPEG-TS e HLS). O vídeo entra em pausa durante uma chamada, quando outra aplicação usa o som ou quando os auscultadores são desligados. Voltar fecha primeiro um menu aberto, e o direto em diferido tem toda a duração definida.
- Android: compatível com os dispositivos Android 16 que usam páginas de memória de 16 KB (biblioteca de desenho atualizada, como exige o Google Play).
- Segurança, continuação: em SFTP, a impressão digital da chave do servidor é mostrada no primeiro contacto e tem de ser confirmada antes de a palavra-passe ser enviada; em FTP passivo, o MilfTV só se liga ao endereço do servidor; a procura de televisores ignora as respostas que apontam para outro dispositivo ou para um endereço fora da rede local; uma cópia de segurança protegida por palavra-passe também cifra os endereços dos servidores; uma imagem de fundo ou de avatar desmesurada é recusada.
- Android: se as palavras-passe guardadas já não puderem ser decifradas (dados copiados de outro dispositivo, chave de cifragem reposta), o MilfTV avisa para que as volte a introduzir; os dados da aplicação ficam excluídos da cópia de segurança da Google e da transferência para um novo dispositivo, onde seriam ilegíveis; «Licenças dos componentes» abre-se em Definições › Dados e acerca de; o armazenamento «Pasta» da configuração remota, inutilizável no Android, deixa de ser proposto.
- Leitor e transmissão: quando o vídeo é parado a partir do televisor, a barra de transmissão desaparece e a posição é guardada (visto só se parar perto do fim); «Ainda está a ver?» já não fica no ecrã ao abrir outro vídeo; em inglês, as datas seguem a ordem inglesa (Monday, March 3).

## 1.0.0-beta.2

*Publicada em 2026-11-24*

Atualização de segurança após uma auditoria completa da aplicação, com novidades: informações do conteúdo nas fichas e pré-visualizações, ficha de programas ao passar sobre os canais, temporada ou série inteira marcada como vista de uma só vez, atalho no ambiente de trabalho opcional e uma versão nativa para PC Windows em ARM. É recomendada a todos.

### Novidades

- Na lista de canais do leitor, deixe o rato um momento sobre um canal para ver a sua ficha: o programa em curso (horário, progresso, tempo restante, género, episódio, sinopse e imagem quando o guia os fornece) e os programas seguintes. Segue a definição «Pré-visualização ao passar o rato» e o seu atraso, como os cartazes.
- Séries: marque de uma só vez uma temporada inteira ou toda a série como vista (ou não vista), com os botões da ficha da série. O menu de contexto do cartaz de uma série também oferece «Marcar toda a série como vista». O botão de reprodução recomeça então no primeiro episódio não visto.
- Instalação: o atalho no ambiente de trabalho deixou de ser imposto. No primeiro arranque, o MilfTV pergunta se quer um, e pode adicioná-lo ou removê-lo a qualquer momento em Definições › Dados e acerca de. É removido ao desinstalar o MilfTV. O atalho do menu Iniciar continua a ser criado.
- Início: as filas horizontais deslocam-se com mais facilidade. A barra de deslocamento foi redesenhada com as cores da aplicação (uma pega na cor de destaque que engrossa ao passar o rato) e está sempre visível, aparecem setas ao passar o rato para avançar um ecrã, e pode arrastar uma fila para o lado com o rato (botão esquerdo premido, mesmo sobre um cartaz). O mesmo vale para Elenco e Na mesma categoria nas fichas.
- Minileitor: ajuste o volume diretamente, com um cursor ao lado do botão de som (e a percentagem quando há espaço), ou com a roda do rato sobre o minileitor.
- Fichas de filmes e séries: informações do conteúdo. Etiquetas sob o título (4K, HDR, HEVC, 5.1, idiomas) e uma secção Informações do conteúdo: resolução, vídeo, áudio, idiomas de áudio, legendas, duração, taxa de bits, formato e idioma original. O seu fornecedor indica-as e a primeira reprodução completa-as (todos os idiomas de áudio e as legendas). Nas séries, cada episódio tem a sua linha técnica e a ficha resume a temporada.
- Todas as barras de deslocamento da aplicação adotam o novo estilo: uma pista discreta e uma pega na cor de destaque que engrossa ao passar o rato.
- Pré-visualização ao passar sobre os cartazes: mostra também as informações do conteúdo (resolução, HDR, codec, som, idiomas) e, nas séries, a duração de um episódio.
- Reprodução automática: escolha quando começa a contagem decrescente do episódio seguinte (Definições › Reprodução automática): no fim do episódio, como antes, ou antes do fim, durante o genérico, para que o episódio seguinte comece assim que este acaba. A contagem pode agora durar até 60 segundos.
- Windows em ARM: uma versão ARM64 nativa para PC com processadores Snapdragon e outros chips ARM, com o seu próprio instalador e as suas próprias atualizações automáticas.

### Segurança

- Os endereços de fluxo das listas e portais passam a ser verificados: as partilhas de rede e os protocolos internos do motor de vídeo são recusados. Uma lista maliciosa já não consegue fazer o Windows enviar a impressão digital da palavra-passe da sua conta para um servidor desconhecido.
- Os certificados HTTPS dos servidores IPTV passam a ser verificados. Se o seu fornecedor usar um certificado inválido, marque «Aceitar um certificado inválido» nas opções avançadas da fonte (não recomendado).
- Os utilizadores, palavras-passe e tokens são ocultados no registo, que pode assim ser anexado a um relatório de erro.
- O código parental é guardado como impressão digital com sal, e os erros repetidos de código ou de palavra-passe de perfil impõem agora uma espera crescente (de 5 segundos a 5 minutos).
- Listas, catálogos ou guias de TV desmesurados são recusados em vez de saturarem a memória.
- O leitor de trailers recusa transferências e pedidos de câmara, microfone, localização ou notificações.
- As ferramentas de teste já não são incluídas nas versões publicadas.
- Antes de um restauro, são mostrados os servidores das fontes da cópia e, se existir, a sua pasta de rede de gravações.

### Correções

- O título «Quem está a ver?» acompanha a mudança de idioma.
- Em A minha lista, «Marcar como visto» não fazia nada numa série: agora marca todos os seus episódios.

## 1.0.0-beta.1

*Publicada em 2026-11-23*

Primeira beta pública do MilfTV, um leitor IPTV para Windows. Esta versão reúne tudo o que foi construído até agora; eis uma visita completa ao que sabe fazer. Como qualquer beta, ainda pode conter erros: comunique-os no separador Issues do GitHub.

### Fontes IPTV

- Contas Xtream Codes (servidor, utilizador, palavra-passe), listas M3U/M3U8 (ligação web ou ficheiro local) e portais MAC/Stalker (beta).
- Cada perfil tem as suas próprias fontes, privadas ou partilhadas com os outros perfis; só o perfil que adicionou uma fonte a pode alterar.
- Um perfil sem nenhuma fonte recebe automaticamente a lista gratuita «TV gratuite France» (cerca de 230 canais franceses gratuitos do projeto iptv-org).
- As palavras-passe das fontes são cifradas com a sua conta Windows.

### TV em direto e guia de TV

- Canais por categoria com o programa em curso e o seu progresso; ficha do canal com o que está a dar agora e a seguir.
- Guia de TV (XMLTV) em grelha, da própria fonte ou de um endereço à sua escolha.
- Diferido: pause, recue e volte ao direto (memória de 60 minutos por predefinição).
- Canais favoritos e canais vistos recentemente.

### Filmes e séries

- Grelhas de cartazes com categorias, ordenação e filtro Todos / Ainda não vistos / Vistos, além de um selo «Visto» e de uma barra de progresso.
- Fichas com sinopse, elenco, classificação e trailer, enriquecidas pelo TMDB (chave gratuita a introduzir nas Definições).
- Séries: temporadas e episódios com miniaturas; o episódio seguinte começa sozinho, com contagem decrescente e a pergunta «Ainda está aí?».
- Deixe o ponteiro um momento sobre um cartaz para ver uma pré-visualização com o trailer, um botão de som e um controlo de volume.
- A reprodução retoma onde parou; histórico e A minha lista para cada perfil.

### Leitor

- Motor mpv: descodificação por hardware, fontes 4K e HDR, modo «Imagem de alta qualidade» com redução de bandas nos gradientes.
- Visualização fluida que acompanha a frequência do ecrã, com regresso automático a um modo compatível nos PC onde não funciona.
- Faixa de áudio, legendas, dispositivo de saída de áudio, formato de imagem, velocidade e volume até 150 %.
- Menu do clique direito no vídeo e painel de informações de reprodução em tempo real (codec, resolução, débito, imagens perdidas…).
- Arraste o vídeo para mover a janela, faça duplo clique para ecrã inteiro, atalhos de teclado (Espaço, setas, F, M, R…).
- Os diretos que caem são reabertos automaticamente.

### Minileitor

- O vídeo continua numa janela flutuante enquanto navega na aplicação.
- Mova-o para onde quiser e redimensione-o pelas margens e cantos; ao passar o ponteiro surgem os comandos (reproduzir/pausa, saltos, som, voltar ao leitor completo, parar).

### Gravações

- Gravação imediata a partir do leitor e gravações agendadas a partir do guia de TV.
- Formato TS, MKV ou MP4, escolha da qualidade para fluxos com vários débitos, nomes de ficheiro à sua escolha, paragem automática no fim do programa.
- Salvaguardas: espaço mínimo em disco, limite de gravações simultâneas (as seguintes aguardam a vez), PC mantido ativo, confirmação antes de fechar, alerta se o ficheiro deixar de crescer.

### Perfis e controlo parental

- Vários perfis, cada um com avatar (emoji ou imagem), cor, palavra-passe opcional e preferências próprias (tema, idioma, painel inicial, histórico…).
- Perfis infantis: conteúdos para adultos ocultos, código parental exigido para alterar as definições protegidas ou o tipo de perfil.
- Categorias bloqueadas, bloqueio automático das categorias para adultos, definições protegidas pelo código.
- Menu do perfil em baixo à esquerda: editar o perfil, mudar de perfil, terminar sessão.

### Interface

- Disponível em 6 idiomas: francês, inglês, espanhol, alemão, italiano e português.
- Temas claro e escuro com cor à escolha; painel inicial personalizável.
- Pesquisa em canais, filmes, séries e programas (Ctrl+F).
- Definições organizadas em secções, com pesquisa.

### Instalação, atualizações e cópia de segurança

- Instalador num clique, sem direitos de administrador; também existe uma versão portátil.
- Atualizações automáticas a partir do GitHub, instaladas ao fechar o MilfTV para não interromper nada; canais Estável e Beta, com regresso ao Estável a qualquer momento.
- Cópia de segurança e restauro da configuração (perfis, fontes, definições, histórico, A minha lista…), com palavra-passe opcional para a levar para outro PC.
- Notas da versão na aplicação (Definições › Dados e acerca de › Notas da versão).

### Limitações conhecidas

- Apenas Windows 10 e 11 de 64 bits.
- Os conteúdos HDR são apresentados em SDR (com conversão de tons).
- O instalador ainda não está assinado: no primeiro arranque, o Windows SmartScreen pode mostrar um aviso (clique em «Mais informações» e depois em «Executar mesmo assim»).
- As gravações só são feitas enquanto o MilfTV estiver aberto.
