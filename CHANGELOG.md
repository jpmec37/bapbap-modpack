# Changelog

Formato inspirado em [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/); versão no [SemVer](https://semver.org/lang/pt-BR/).

## [1.1.0]

- **Zook:** o míssil base usa o disparo original. A mira no chão do M1 exige o augment Lmb Mines ativo.
- **Big Jump:** o indicador da queda usa o raio da área de dano do salto.
- **Froggy:** Yuck usa a coloração vermelha nativa no personagem enquanto o próximo básico fortalecido estiver pronto. A cor volta ao normal ao consumir o bônus.
- **Sofia:** Combustion volta ao comportamento nativo de até três ultimates com carga cheia, sem o intervalo adicionado pelo mod.

## [1.0.7]

- Durante a seleção de augments, o botão **Skip** aparece à direita de **Reroll**. Pular consome uma escolha sem conceder um augment nem gastar reroll.

## [1.0.6]

- **HUD de augments:** pressione **J** para recolher ou reabrir a grade de augments adquiridos. Com a grade recolhida, o aviso **J · Mostrar augments** aparece no lugar dos ícones e some ao reabrir. Segurar **J** alterna a grade uma única vez.

## [1.0.5]

- **Zook:** Lmb Mines usa as rotinas nativas de mira e confirmação do Campo Minado. Segure o M1 para mirar e solte para lançar as três minas até 6 unidades.

## [1.0.4] — 2026-12-28

- **Zook:** Lmb Mines volta ao disparo e alcance originais do jogo.

## [1.0.3] — 2026-12-28

- **Zook (Lmb Mines):** o indicador da ultimate marca o destino ao segurar o M1. Solte para lançar as três minas, ou dê um clique rápido para lançar na direção da mira. Alcance de até 6 unidades.

## [1.0.2] — 2026-12-28

### Corrigido
- **Zook (Lmb Mines):** o contorno da área de queda não é mais desenhado por cima do HUD e dos menus. O anel agora fica no chão (espaço do mundo), usando o indicador de piso nativo do jogo, acompanha a mira, fica limitado ao alcance de 6 unidades, aparece só enquanto o M1 está segurado e some ao soltar ou ao sair do modo Training.

## [1.0.1] — 2026-12-28

### Corrigido
- **Zook:** o alcance do Lmb Mines deixou de acumular entre disparos. Segure o M1 para ver o contorno da área de queda e solte para lançar as três minas em arco a até 6 unidades.

## [1.0.0] — 2026-12-28

Primeira versão estável. Reúne a DLL unificada, cinco opções de augment, números pretos de HP, ajustes da Kat, intervalo mínimo do Clone Bomb e o atalho F8 para recolher a grade de augments.

- **Zook:** cast do Big Jump de 0,30 s confirmado no log durante a validação no Training.
- O instalador preserva os dois JSONs e guarda as DLLs anteriores em um backup.
- **Training:** a lista de augments secretos equipados é reiniciada ao trocar de sessão ou de personagem, permitindo adicionar Big Jump novamente.
- **Zook:** Lmb Mines arremessa as três minas em arco na direção da mira, com 25% mais alcance.

## [1.0.0-beta.3] — 2026-12-28

### Alterado
- **Zook:** tempo de cast do Big Jump fixado em 0,30 s.

## [1.0.0-beta.2] — 2026-12-28

### Corrigido
- **Zook:** Big Jump tem tempo de cast igual a 115% do cast do Evacuate base.

## [1.0.0-beta.1] — 2026-12-28

### Adicionado
- **HUD:** F8 recolhe ou expande a grade de augments adquiridos durante a partida.

### Alterado
- **Zook:** Big Jump leva 15% menos tempo para iniciar o salto.

### Corrigido
- **Teevee:** Raycast com Clone Bomb tem intervalo mínimo de 0,25 s entre ativações. Cooldowns maiores continuam valendo.

## [1.0-beta-kat] — 2026-12-28

### Adicionado
- **Kat no Training:** Gato de Resgate reduz o dano do projétil da ult à metade e gera um gato no primeiro inimigo atingido. A descrição da ult acompanha a opção de treino.
- **Documentação de desenvolvimento (`docs/dev/`)**: guia completo para continuar o projeto e para um assistente de IA criar novos augments — lógica interna do BAPBAP (`01-LOGICA-BAPBAP.md`), arquitetura e regras do FiveAugments (`02-FIVEAUGMENTS.md`), BlackHpNumbers (`03-BLACKHPNUMBERS.md`), receitas para criar/liberar/ajustar augments (`04-CRIAR-AUGMENTS.md`), roteiro de atualização do jogo (`05-ATUALIZAR-JOGO.md`), diagnóstico (`06-DIAGNOSTICO.md`), checklist de release/1.0 (`07-CHECKLIST-RELEASE.md`) e handoff (`docs/dev/README.md`). Linkada no `README.md`.

### Alterado
- **Kat:** Attack Speed base +15% dentro do teto nativo. O M1 usa velocidade e tempo de vida nativos do projétil. Hissing Cats passa de 20% para 22% de dano por gato, Polymorph Heal dá 15% mais cura aos gatos que gera e Twin Kittens passa de 75% para 80% de dano. As descrições foram atualizadas junto com os efeitos.
- FiveAugments e BlackHpNumbers passam a integrar `BAPBAPModpack.dll`. O instalador guarda as DLLs anteriores fora de `Mods\` e preserva os dois JSONs do jogador.
- **34 ícones novos** em `UserData\FiveAugments\Icons\` (256×256, fundo transparente): os 30 que já existiam foram refeitos do zero com os prompts individuais ([docs/icones/prompts_individuais](docs/icones/prompts_individuais/LEIA-ME.md)) e entraram os 4 que faltavam — `27` Tether of Agony, `393` Tornado Blast, `394` Bad Breath e `401` Parry Blast — mais o emblema do olho em chamas no `69` (Kiddo).
- Documentação: `docs/icones/prompts_individuais/` com 33 prompts individuais (1 por augment), folhas de referência e sprites-base ampliados.

### Corrigido
- O instalador reconhece caminhos com espaços ao procurar bibliotecas alternativas da Steam.
- **Grade de "Generic Augments" minúscula no Customize**: o mod espremia os 64 augments genéricos em cartas de 64×43 (escala 0,533) para caber numa seção de 400 px de altura. A compressão foi removida: a grade volta ao layout nativo do jogo (cartas 120×80 em 8 colunas, seção com 761 px), e a página rola pelo scroll nativo. Também saíram o botão "Hide/Show" e o redimensionamento de fonte dos nomes das cartas.

## [1.0.0-beta] — 2026-12-27

Primeira versão distribuída para teste com amigos.

### Adicionado
- **FiveAugments**: 5 cartas de augment em vez de 3 (o host gera 5 opções).
- **33 augments secretos/vaulted por personagem** — só o dono pode receber; nunca aparecem em Customize/build; sem duplicatas na mesma seleção.
- Filtro de pool: 64 genéricos ativos + ativos do próprio personagem; nunca oferece `304` (quebrado) nem `359` (Ultimate Recast); vaulted sem descrição bloqueados (`82`, `33`, `65`, `148`, `138`, `50`).
- Limites de stack: 1 stack para `191`, `23`, `376`, `384`; estatísticos nativos `375`, `377`, `378`, `379`, `381`, `382` e fillers menores `307`, `324`, `346` continuam empilhando; fillers nativos `389`/`390`/`391` entram por último quando o pool acaba.
- Nerf da Combustão da Sofia (`123`): máximo de 2 ultimates por carga, countdown de 3 s entre elas reduzido pela redução de cooldown (mínimo 1 s); configurável.
- **BlackHpNumbers**: números de vida em preto com contorno branco acima da barra de HP (ordem barra → vida → nome), substituindo o antigo `BAPBAPHpNumbers`.
- Ícones customizados 256×256 em `UserData\FiveAugments\Icons\` (30 na beta; 34 na versão de 2026-12-28, ver acima).
- Instalador automático (`INSTALAR.bat`) com MelonLoader 0.7.3 embutido e desinstalador (`DESINSTALAR.bat`).
- Runtime **.NET 6.0 portátil (6.0.25)** embutido em `MelonLoader\Dependencies\dotnet` (de [LavaGang/PortableDotnet](https://github.com/LavaGang/PortableDotnet), o mesmo que o MelonLoader 0.7.3 baixaria do GitHub): o MelonLoader usa esse runtime antes do .NET do sistema, então o pack funciona em PCs sem o .NET 6 instalado e sem baixar nada.
- Configs prontas (`FiveAugments.json`, `BlackHpNumbers.json`, `Loader.cfg` com `hide_console = true`).
- Documentação: README, `docs/AUGMENTS.md` (catálogo de 418 augments) e prompts de ícones em `docs/icones/prompts_secretos/`.

### Corrigido
- O instalador reconhece caminhos com espaços ao procurar bibliotecas alternativas da Steam.
- **Fileira de cartas deslocada para o lado** quando o painel de augment abria pela primeira vez na rodada: a centralização agora só é aplicada depois que o container estabiliza (largura ≥ 1000 px), em vez de usar o estado transitório de 432 px.
- `INSTALAR.bat` agora remove o `BAPBAPHpNumbers.dll` antigo, se existir, para não conflitar com o `BlackHpNumbers.dll`.
- `INSTALAR.bat` confere cada etapa da cópia e mostra `[OK]`/`[ERRO]` (antes dizia "instalação concluída com sucesso" mesmo quando a cópia falhava), procura o jogo também nas bibliotecas do Steam e explica o que fazer quando algo falha.
- Scripts `.bat` convertidos para CRLF (mais confiáveis no cmd do Windows).
- **Jogo abrindo sem nenhum mod (3 cartas, sem números de vida) em PCs sem o .NET 6:** o MelonLoader 0.7.3 precisava de um runtime .NET 6; sem ele instalado, tentava baixar o instalador do .NET e depois o runtime portátil do GitHub na hora de abrir o jogo — se o download falhasse, o loader nem carregava. Agora o runtime portátil vai dentro do pacote (por isso o zip passou de ~45 MB para ~77 MB).

### Limitações conhecidas
- Correção do layout precisa de validação em partidas reais (é o objetivo desta beta).
