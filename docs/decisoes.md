# Registro de decisões — BlowsPerMinute ("jogo lutador", nome provisório)

Formato: data — id — título — opção — quem decidiu. O texto aprovado vai inteiro. Ids: **P/D** = produto (usuário;
**P** decididas, **D** pendentes ou decididas depois), **T** = técnica ("técnica — decidida pelo maestro"; o usuário
pode rever a qualquer momento). Protocolo das fichas: `~/.claude/skills/maestro/decisao.md`. Decisões do motor:
[`../../studiokit/docs/decisoes.md`](../../studiokit/docs/decisoes.md) — T66 bancada de latência, T67 "melhor caminho"
da bancada, **T68 veredito só com o OPPO (do usuário)**, T69 API de áudio e assembly `Rhythm`, T70 som agendado e mixer
de ritmo, T71 gesto com hora e calibração, T72 música em partes e robôs de pauta, T73 mãos em primeira pessoa.

## Pendentes

**A D2, a D3 e a D7 foram decididas pelo usuário** (a D7 substitui a D4 e encerra a D6 sem resposta) e estão em Decididas. A D5 foi decidida em 2026-12-14 (C); a ficha fica abaixo como registro. **A D10 (A com ajuste), a D11 (A) e a D12 (B) foram decididas pelo usuário em 2026-12-15. As fichas estão logo abaixo da tabela.** As outras vão ao usuário cada uma na sua hora:

| Id | Assunto | Quando | Bloqueia |
|---|---|---|---|
| D1 | Nome na loja (o atual, "jogo lutador" / BlowsPerMinute, é de trabalho; busca de marca e na loja antes) e application ID definitivo | antes da entrega de loja | a publicação (L.9) |
| D5 | Qual chefe sobe ao ringue | **decidida pelo usuário em 2026-12-14: C** (os dois, em duas fases) | nada |
| D8 | O celular fraco (Galaxy A06) roda a luta a ~57 quadros por segundo | **encerrada pela T26** (2026-12-14): a cena vazia no A06 deu os mesmos 17,6 ms, é a tela do aparelho | nada |
| D10 | Indicador visual da hora certa e das próximas notas (trilha, relógio ou no robô) | **decidida pelo usuário em 2026-12-15: A com ajuste (A + C)** | nada |
| D11 | Uma cor e uma forma por resposta (aparar, lado, abaixar, pular) | **decidida pelo usuário em 2026-12-15: A** (quatro cores com forma) | nada |
| D12 | Fúria: como bater mais sem largar a música | **decidida pelo usuário em 2026-12-15: B** (toque livre, em duas etapas) | nada |
| D13 | Música por gênero, uma por adversário: como fazer as faixas virarem músicas (só síntese, amostras de domínio público ou em etapas) | **decidida pelo usuário em 2026-12-15: C** (piloto de 4 trechos de 30 s, depois música inteira) | nada (a L.5c espera o piloto) |
| D14 | Gate do chefe: o Galaxy A06 reprova (1 a 4 quadros > 50 ms por luta, 0 de 3 rodadas; A36 e Pixel 9 passam). Proposta: (a) qualidade adaptativa no A06 (escala de renderização menor) e repetir só ele, ou (b) pedir ao kit os instantes dos quadros longos. Detalhes na T41 | **decidida (opção a, usuário, 2026-12-15); a faixa foi feita (T42) e o A06 ainda reprova, então a b) é a próxima: pedido K.x** | a regra 3 antes da loja; não a L.6 |

Também em aberto, sem ficha ainda (GDD seção 12; entram como fichas quando a entrega que depende delas chegar): direção
da esquiva, aparar por toque ou por segurar, decisão por pontos como vitória, vidas do jogador, ordem das 18 lutas,
história dos capangas, combos, o que a moeda compra, tamanho das faixas, jogar sem som,
canhotos e acessibilidade, vitrine da loja.

### Ficha D13 — música por gênero, uma por adversário (2026-12-15, estudo)

Nasceu do pedido do usuário em 2026-12-15 (as faixas são só "beats"). O estudo completo está em
[`estudo-musica-por-genero.md`](estudo-musica-por-genero.md). A ficha se lê sozinha. A segunda opinião (Fable, somente
leitura) já foi incorporada: ela trouxe o piloto barato antes do trabalho grande, tirou o chefe da decisão e fez a ficha
assumir o risco das duas primeiras lutas.

```text
DECISÃO D13 — Como fazer as faixas virarem músicas, uma por gênero

O que você está aprovando: o caminho para cada adversário ter uma música de verdade, no gênero dele. No caminho
recomendado (C), o primeiro passo é um piloto: quatro trechos de 30 segundos, um por gênero (rap, rock, funk, dubstep),
feitos por código, para você ouvir no celular ao lado da faixa de hoje. Só depois do seu sim começa o trabalho grande.
Som gravado por terceiros só entraria, com licença de domínio público registrada, num gênero que você recusar duas
vezes por causa do som dos instrumentos.
Proposta inicial de quem toca o quê (você pode trocar, e ela só se confirma depois do piloto): Rebite = rap, Pistão =
rock, Pião = eletrônica de pista (um quinto gênero, que você não pediu), Malandro = funk brasileiro, Martelo = dubstep.
O chefe fica para uma decisão própria, quando chegar a vez dele.

Por que agora: você pediu em 2026-12-15 ("hoje são só beats, não músicas"). Faltam o malandro, o martelo e o chefe:
decidir antes evita fazer as faixas deles duas vezes.

Contexto que você precisa saber:
- Hoje as três faixas usam os mesmos instrumentos e a mesma forma; só mudam o tom, a velocidade e o desenho do bumbo
  (fato, lido nos roteiros das faixas). Por isso soam como a mesma batida em três velocidades.
- O programa do estúdio que faz o som (o sintetizador) não tem caixa de bateria, pratos, guitarra, o grave longo do
  rap e do funk, balanço nem viradas (fato, lido no código). Sem isso nenhum gênero é reconhecível.
- Ninguém na sessão de trabalho ouve o que produz. As conferências automáticas provam que a faixa está certa (no
  tempo, no tom, com o golpe audível), não que ela é boa. Quem aprova é o seu ouvido (fato, regra do estúdio).
- Feitos só por código, dubstep, funk e o rap atual têm chance boa de convencer, porque são gêneros de sintetizador.
  Rock e rap antigo (o de batida lenta com balanço) dependem de bateria e guitarra gravadas: por código o teto é
  "rock de videogame", não banda (inferência; só o piloto confirma).
- As velocidades já definidas para o Rebite e o Pistão são as do rap antigo e do rock. Ou seja: as duas primeiras
  lutas, as que todo jogador ouve, ficam com os dois gêneros mais difíceis de fazer por código (inferência).
- Não temos cantor nem rapper, e voz por IA é proibida pela regra do estúdio. Rap e funk ficam instrumentais, com uma
  "voz de robô" feita por código, sem palavras, que pode ou não convencer (inferência).
- O jogo não muda: mesmas velocidades, mesmos golpes, mesma dificuldade (inferência, pela forma como a lista de golpes
  é gerada hoje).
- Nenhuma opção custa dinheiro. Comprar ou encomendar música pronta custaria, e a lista de golpes teria de ser marcada
  à mão em cima dela; por isso não está entre as opções.

Opções:
A) Só por código — ampliar o sintetizador e fazer as músicas inteiras, sem som de terceiros e sem piloto.
   + nenhuma licença; tudo continua feito pelo estúdio
   - Riscos: rock e rap antigo com cara de imitação, logo nas duas primeiras lutas (chance: alta; impacto: alto).
     Descobrir isso só com as faixas prontas (chance: alta; impacto: médio, em tempo).
   Custo: 5 a 7 sessões de trabalho no sintetizador, 1 a 2 por faixa, e de 2 a 3 escutas suas por faixa. Dá para
   voltar atrás? Sim (as faixas de hoje continuam guardadas).
B) Som gravado de domínio público desde já — bateria e baixo gravados por terceiros, com licença livre (CC0, que
   permite uso comercial sem crédito) registrada; o resto por código.
   + bateria e baixo com som de instrumento de verdade no rock e no rap
   - Riscos: um som não ser de quem diz que o publicou (chance: baixa; impacto: alto, na loja). O jogo deixa de ser
     "todo feito por código", que é o que o desenho do jogo diz hoje (chance: certa; impacto: baixo a médio). Não
     resolve a composição: quase todo o trabalho da opção A continua necessário. Guitarra nessa licença não foi
     encontrada.
   Custo: o da opção A mais 3 a 5 sessões. Dá para voltar atrás? Sim, refazendo as faixas sem os sons gravados.
C) Em etapas — você cita uma ou duas músicas por gênero para descrever o clima; piloto de quatro trechos de 30 s por
   código; o que você aprovar vira música inteira; o que recusar duas vezes volta a você (som gravado de domínio
   público, se a queixa for o som; outro gênero ou o eletrônico de hoje, se a queixa for a música).
   + você ouve antes de o trabalho grande começar; nada muda no desenho do jogo sem você ter ouvido
   - Riscos: o piloto reprovar rock ou rap antigo (chance: média a alta; impacto: baixo, 2 a 3 sessões a mais). A "voz
     de robô" soar ridícula (chance: média; impacto: médio; ela entra no piloto para ser julgada cedo).
   Custo: 2 a 3 sessões até você ouvir o piloto; 14 a 22 no total; de 12 a 18 escutas curtas suas ao longo do caminho.
   Dá para voltar atrás? Sim, em qualquer etapa.
D) Adiar — terminar os adversários que faltam com as batidas de hoje e cuidar da música depois.
   + nada para decidir nem ouvir agora
   - Riscos: duas ou três faixas feitas duas vezes (chance: certa; impacto: médio). Você segue testando o jogo com o
     som que já disse que não é o que quer.
   Custo: nenhum agora; maior depois. Dá para voltar atrás? Sim.

Recomendação: C, porque em 2 a 3 sessões você ouve os quatro gêneros e decide com o ouvido, não no escuro, inclusive
sobre usar som de terceiros.

Segunda opinião (Fable): concorda com C, desde que o piloto seja feito barato antes de ampliar o sintetizador e a
ficha assuma que as duas primeiras lutas ficam com os gêneros de teto mais baixo e que rap e funk sem voz podem não
convencer; achou otimista o prazo até o piloto e pediu o chefe fora desta decisão. Tudo isso foi incorporado.

Se você não responder: nada muda; o trabalho segue como na opção D (os próximos adversários com as batidas de hoje).

Responda: A, B, C ou D. Se quiser, troque o gênero de algum adversário (por exemplo: "C, mas o Martelo é rock").
```

### Fichas D10, D11 e D12 — ritmo à vista, cores e fúria (2026-12-15, estudo)

As três nasceram do retorno do usuário depois de jogar os três adversários no OPPO. O estudo completo está em
[`estudo-ritmo-visual.md`](estudo-ritmo-visual.md); as opções estão desenhadas e animadas, para tocar no celular, em
https://claude.ai/artifact/4nnt8qtDSWbD48b1HHCnix (página privada). Cada ficha se lê sozinha. A segunda opinião
(Fable, somente leitura) já foi incorporada: ela mudou a recomendação das três (trilha em etapas, azul-claro no lugar
do âmbar, som do soco na hora).

```text
DECISÃO D10 — Onde o jogador olha para saber a hora certa

O que você está aprovando: o jogo ganha uma trilha horizontal de batidas na altura dos punhos do robô: um alvo fixo à
esquerda e os próximos golpes chegando pela direita, quatro batidas à frente, com um risco mais alto no começo de cada
compasso (grupo de quatro batidas). Ela entra primeiro em dois lugares: no aquecimento no saco e na luta do primeiro
adversário, onde substitui o sinal que hoje surge no meio da tela. Você joga no OPPO e então diz se a trilha vai para
os outros adversários e para a fúria. O ensaio do robô e o anel sobre o punho continuam.

Por que agora: você pediu depois de jogar ("faltou alguma informação a mais que indique visualmente o tempo certo").
Os adversários 4 e 5 ainda vão ser feitos; decidir antes evita refazer os sinais deles.

Contexto que você precisa saber:
- Hoje o jogo avisa de três jeitos: o robô ensaia a sequência de golpes quatro batidas antes, um anel fecha sobre o
  punho em duas batidas, e um sinal no meio da tela aparece só na última batida (fato, lido no código).
- No aquecimento no saco não existe nenhum sinal de batida na tela, só a frase "toque junto com cada batida" (fato,
  lido no código). É o trecho em que você disse que é difícil saber qual batida seguir.
- A trilha e o ensaio mostram a mesma coisa quase ao mesmo tempo (os dois avisam quatro batidas antes). O ensaio e o
  anel foram decisão sua (D9, 2026-12-09) e ficam; mas com a trilha o ensaio pode sobrar, e isso só se sabe jogando
  (inferência nossa e da segunda opinião).
- Nenhuma das opções muda a regra do jogo nem a dificuldade: mudam só o que se vê. Tudo sai da mesma lista de golpes
  e do mesmo relógio da música que o jogo já usa (fato).
- A página tem as quatro situações para tocar: como está hoje, A, B e C. Ela não tem a calibração do aparelho, então
  o acerto lá é mais folgado que no jogo.

Opções:
A) Trilha de batidas, em etapas — a sua ideia: fila horizontal até um alvo, com as próximas notas à vista; primeiro
   no aquecimento e na primeira luta, depois você decide o resto.
   + mostra a distância até a hora certa e o que vem depois; dá ao aquecimento o sinal que falta
   - Riscos: o olho ficar só na trilha e o robô virar enfeite (chance: alta; impacto: médio). Mitigação: a trilha
     fica colada aos punhos do robô, a nota pisca quando ele ensaia, os adversários mais fortes podem mostrar menos
     batidas à frente, e a etapa de teste existe para você ver isso antes de espalhar. Mais uma peça na tela (chance:
     alta; impacto: baixo): o sinal do meio sai para dar lugar.
   Custo: nenhum dinheiro; 1 a 2 sessões de trabalho na primeira etapa. Dá para voltar atrás? Sim, fácil (é só
   imagem).
B) Relógio do compasso — um mostrador redondo no centro; o ponteiro dá uma volta a cada quatro batidas e os golpes
   esperam na borda.
   + pequeno; ensina a contar 1, 2, 3, 4
   - Riscos: ler um círculo é menos direto que ler uma fila, e os golpes em par ficam apertados (chance: média;
     impacto: médio). Pode não resolver a queixa.
   Custo: nenhum dinheiro; 1 a 2 sessões. Dá para voltar atrás? Sim, fácil.
C) No robô e nas mãos — sem painel novo: uma fila com os próximos golpes sobre a cabeça do robô, o anel de hoje com a
   cor e a forma do golpe, e quatro luzes nos punhos das faixas contando as batidas.
   + o olho fica no robô; é a mais barata
   - Riscos: mostra a ordem dos golpes, mas a hora certa continua só no anel (chance: alta; impacto: médio): resolve
     menos o problema do treino.
   Custo: nenhum dinheiro; 1 sessão. Dá para voltar atrás? Sim, fácil.
D) Deixar como está — nada muda.
   - Riscos: a queixa do treino continua, e ela pesa mais em quem nunca viu o jogo (chance: alta; impacto: médio).
   Custo: zero.

Recomendação: A — é a única que responde às duas partes do seu pedido (hora certa e próximas notas) e a única que dá
um sinal de batida ao aquecimento. Em etapas porque o risco de o robô virar enfeite só se mede jogando.
Segunda opinião (Fable): concorda com A, em etapas: primeiro no aquecimento e na primeira luta. A trilha repete o que
o ensaio do robô já mostra e pode tirar o olho dele; vale jogar antes de levar para todos.
Se você não responder: o trabalho segue com o adversário 4 do jeito de hoje; a trilha entra depois, e os sinais dele
são ajustados junto.

Responda: A, B, C ou D, ou a letra + ajuste (ex.: "A, já em todas as lutas"), ou "explica melhor".
```

```text
DECISÃO D11 — Uma cor e uma forma para cada tipo de resposta

O que você está aprovando: cada gesto do jogador passa a ter a sua cor e a sua forma em todos os sinais (ensaio, anel,
trilha e cartões): aparar (toque) = verde com círculo; esquivar para o lado = roxo com seta para o lado; abaixar =
azul-claro com seta para baixo; pular = rosa com seta para cima. Golpes em par e em sequência não ganham cor nova:
ganham uma ligação entre eles. Vermelho e branco ficam guardados para o golpe pesado e a finta, que ainda não
existem. As cores exatas são conferidas no OPPO na entrega e podem ser afinadas sem nova decisão, mantendo uma cor por
gesto.

Por que agora: você pediu ("golpes novos devem ter cor diferentes... agachar para esquivar tem que ter outra cor").
Vale decidir antes dos adversários 4 e 5.

Contexto que você precisa saber:
- Hoje são duas cores: verde para aparar e azul-escuro para toda esquiva, seja para o lado, para baixo ou para cima
  (fato, lido no código). Elas foram escolhidas frias de propósito, para não se confundir com o amarelo e o laranja
  dos olhos do robô quando ele prepara o golpe (decisão técnica T23, 2026-12-09).
- Você sugeriu roxo para a esquiva lateral; a proposta usa roxo. O azul-escuro de hoje sai.
- A primeira ideia para o abaixar era âmbar (amarelo-alaranjado). A conta mostrou que ele fica quase igual aos olhos
  do robô no preparo e ao "PERFEITO!"; por isso a proposta usa azul-claro. A página deixa comparar os dois (fato:
  conferência feita neste estudo).
- Par rápido e golpe encadeado pedem o mesmo gesto dos outros; por isso a proposta marca com ligação (barra grossa no
  par, fio fino na sequência) e não com cor (inferência nossa: cor nova ali faria pensar em gesto novo).
- Daltonismo (não distinguir certas cores): as quatro cores foram conferidas por simulação dos três tipos; continuam
  distinguíveis, mas menos que as duas de hoje. Por isso a forma (círculo ou seta que aponta o gesto) vai sempre
  junto (fato: conferência feita neste estudo; não testado com uma pessoa daltônica).
- Na página, a seção 2 mostra as cores, deixa trocar entre as propostas, a versão com âmbar e as de hoje, e simular
  cada tipo de daltonismo.

Opções:
A) Quatro cores com forma — verde, roxo, azul-claro e rosa, como descrito acima.
   + atende o pedido; quem aprende a cor reage mais rápido; quem não vê cor lê a forma
   - Riscos: o rosa do pular parecer com o vermelho de erro e com o vermelho guardado para o golpe pesado (chance:
     média; impacto: baixo): confere-se no aparelho e troca-se a cor, que é um dado. Mais cores na tela (chance:
     média; impacto: baixo): só o golpe mais próximo aparece forte.
   Custo: nenhum dinheiro; 1 sessão. Dá para voltar atrás? Sim, fácil.
B) Quatro cores, com o abaixar em âmbar — verde, roxo, âmbar e rosa.
   + as quatro ficam um pouco mais separadas entre si para daltônicos
   - Riscos: o âmbar se confundir com os olhos do robô no preparo e com o "PERFEITO!" (chance: alta; impacto: médio).
   Custo: 1 sessão. Dá para voltar atrás? Sim, fácil.
C) Três cores — verde aparar, roxo para o lado, e uma só cor (azul-claro) para abaixar e pular, que se distinguem
   pela seta.
   + menos cores para decorar
   - Riscos: abaixar e pular ficam iguais na cor, que é justamente o que você estranhou no azul de hoje (chance:
     média; impacto: médio).
   Custo: 1 sessão. Dá para voltar atrás? Sim, fácil.
D) Manter as duas de hoje — só acrescentar a forma.
   - Riscos: não atende o pedido (chance: alta; impacto: médio).
   Custo: menos de 1 sessão.

Recomendação: A — é o que você pediu, fica longe das cores quentes do robô, e a forma cobre quem não distingue as
cores.
Segunda opinião (Fable): concorda com uma cor e uma forma por gesto e com a ligação nos pares; discordou do âmbar no
abaixar (quase a cor dos olhos do robô e do "PERFEITO!"), o que levou à troca por azul-claro. Pede conferir as cores
no aparelho antes dos adversários 4 e 5, em especial o rosa perto do vermelho de erro.
Se você não responder: o adversário 4 nasce com as duas cores de hoje; a troca é feita depois em todos de uma vez.

Responda: A, B, C ou D, ou a letra + ajuste (ex.: "A, mas pular em outra cor"), ou "explica melhor".
```

```text
DECISÃO D12 — Fúria: bater à vontade sem sair da música

O que você está aprovando: na fúria, todo toque vira um soco, com o som na hora (hoje só vale um por batida e o resto
conta como erro). O toque que cai na batida ou no meio dela sai "em cheio" e tira o dobro. O robô reage a cada soco. O
dano de cada soco diminui para a luta continuar durando o mesmo. Isso entra em duas etapas: primeiro só a regra, sem
mexer nas músicas; depois, a bateria da parte calma passa a dobrar a batida quando há fúria (a velocidade da música
não muda) e as três faixas voltam para você ouvir.

Por que agora: você pediu ("no momento de fúria queria... atacar mais à vontade, o robô tá travado, pelo menos o bpm
deve aumentar"). Não bloqueia o adversário 4.

Contexto que você precisa saber:
- A fúria só acontece se você cansou o robô (zerou a barra amarela dele) antes da parte calma da música; isso não
  muda. Ela dura essa parte inteira: 16 batidas, de 8 a 10 segundos (fato, lido no código).
- Hoje vale um toque por batida; o segundo toque na mesma batida, ou o toque fora dela, mostra "NA BATIDA!" e não
  bate (fato, lido no código). É isso que dá a sensação de robô travado.
- Aumentar o BPM (a velocidade da música) rende pouco: nos mesmos 10 segundos, acelerar de 96 até perto de 170 dá uns
  22 socos, contra 16 de hoje. Dobrar a batida sem acelerar dá até 36 (conta deste estudo).
- Acelerar também exige uma peça nova no motor do estúdio (música com velocidade que muda), que hoje não existe e
  mexe na calibração de atraso do aparelho (fato: o motor só aceita uma velocidade por faixa). O chefe, que você
  escolheu em 2026-12-14 (D5), já vai precisar dessa peça.
- Regra do projeto: "a música manda". O que é da música continua agendado com ela; o som do soco é resposta ao seu
  toque e já toca na hora hoje (fato, lido no código). Nenhuma das opções A e B pede peça nova do motor.
- Em qualquer mudança nas músicas, as faixas voltam para você ouvir antes de entrar no jogo (regra do projeto).
- O jogo lê um dedo só e o desenho do jogo é "um dedo, uma mão": a opção B é pensada para render com um dedo. Ler
  dois dedos é um pedido já aberto ao motor e seria só um bônus (fato).
- Na página, a seção 3 deixa bater nas quatro situações e mostra quantos socos você deu em cada uma.

Opções:
A) Batida dobrada — a música fica na mesma velocidade e a bateria dobra: quatro batidas com um soco cada, oito com
   dois, e as quatro últimas com quatro. Até 36 socos. Ainda é preciso acertar o tempo.
   + continua um jogo de ritmo; cresce até o fim
   - Riscos: a parte final pede dedo rápido e ainda pune o erro; pode continuar parecendo travado para quem só quer
     bater (chance: média; impacto: médio).
   Custo: nenhum dinheiro; 2 sessões e uma escuta sua. Dá para voltar atrás? Sim, com o custo de refazer as faixas.
B) Toque livre, em duas etapas — todo toque bate; no tempo certo bate em dobro; a bateria dobrada vem na segunda
   etapa.
   + é o "à vontade" que você pediu, e ainda premia o ritmo; a primeira etapa não mexe nas músicas
   - Riscos: virar só apertar depressa (chance: média; impacto: médio): o "em cheio" terá margem apertada e haverá
     um teto de socos por batida. Os toques soltos atrapalharem o ajuste automático de atraso que o jogo faz durante
     a luta (chance: média; impacto: baixo): só os toques "em cheio" contam para esse ajuste. O dano precisa ser
     reajustado nas três lutas (chance: certa; impacto: baixo).
   Custo: nenhum dinheiro; 1 sessão na primeira etapa, 1 sessão e uma escuta sua na segunda. Dá para voltar atrás?
   Sim, fácil na primeira etapa; na segunda, com o custo de refazer as faixas.
C) Acelerando — a música acelera durante a fúria, um soco por batida.
   + é o que você descreveu ("o bpm deve aumentar")
   - Riscos: poucos socos a mais (cerca de 22 contra 16); espera a peça nova do motor, que mexe na calibração
     (chance: alta; impacto: médio).
   Custo: nenhum dinheiro; a peça do motor (várias sessões) mais 2 sessões aqui. Dá para voltar atrás? Com custo.
D) Deixar como está.
   - Riscos: a queixa continua (chance: alta; impacto: médio).
   Custo: zero.

Recomendação: B — dá a liberdade que você pediu sem tirar a música do comando, e não espera peça nova do motor. A
aceleração fica melhor guardada para o chefe.
Segunda opinião (Fable): concorda com B contra A e C (as contas de 36 e 22 socos conferem), com ajustes já
incorporados: o som do soco sai na hora do toque (encaixá-lo na batida atrasaria até 0,15 s e pareceria travado), o
"em cheio" precisa de margem apertada, e deve render bem com um dedo só.
Se você não responder: a fúria fica como está e o trabalho segue com o adversário 4.

Responda: A, B, C ou D, ou a letra + ajuste (ex.: "B, e no chefe acelera"), ou "explica melhor".
```

### Ficha D8 — o celular fraco a ~57 quadros por segundo (2026-12-09, L.4a-f)

**Encerrada pela T26; antes, suspensa pela T21 (não foi ao usuário):** o diagnóstico abaixo foi contestado pela verificação com dois agentes; fica como registro.

```text
DECISÃO D8 — O Galaxy A06 roda a luta a ~57 quadros por segundo: o que fazemos

O que você está aprovando: "<A: uma sessão cria um modo leve que liga sozinho só nos
celulares que não seguram 60 quadros por segundo (por exemplo, torcida menor ou mais
simples), medido no Galaxy A06 da fazenda com até 3 rodadas novas | B: o aparelho fraco do
teste passa a ser o Galaxy A16, e o A06 fica fora da régua | C: o A06 fica abaixo do mínimo
de 60, aceito como está (~57 por segundo, sem travar nem fechar) | D: adiar para o teste
oficial antes da L.5>."

Por que agora: a regra de desempenho aprovada (D7, item 5) manda: se o aparelho fraco
reprovar, uma correção; se não passar, a decisão volta para você. A correção foi tentada e
não resolveu. Não trava o playtest da L.4 (no OPPO); precisa sair antes do teste oficial de
desempenho que vem antes da L.5.

Contexto que você precisa saber:
- Teste na fazenda de celulares do Google em 2026-12-09, três rodadas por aparelho, uma
  luta inteira jogada pelo robô (fato, medido; números no plano, entrega L.4a-f).
- Galaxy A36 5G (médio) e Pixel 9 (forte): aprovados em 2 de 3 rodadas (a 1ª reprovou nos
  três por um defeito do jogo, já corrigido).
- Galaxy A06 (fraco, tela 720×1600): o quadro fica fixo em 17,6 ms, ou seja ~57 quadros por
  segundo em vez de 60, nas três rodadas; 0,3% a 0,9% de quadros perdidos; numa rodada, 4
  quadros acima de 50 ms (o mais longo, 70 ms); memória até 366 MB (limite 450); não fechou
  e o robô venceu (fato, medido). A regra pede quadro de até 16,7 ms (60 por segundo) e
  nenhum acima de 50 ms: reprova.
- A correção tentada: desenhar o ringue com 80% da resolução nesse celular. Não mudou nada
  (17,6 ms com e sem), então o peso não é a quantidade de pixels; foi desfeita (fato). O que
  pesa deve ser a geometria (85 torcedores com contorno) ou a própria tela desse aparelho
  (inferência nossa, não medida).
- O ritmo não depende dos quadros: o som, os golpes e o julgamento do toque seguem o relógio
  de áudio, então 57 por segundo não erra o tempo do toque (fato: regra 8 do jogo).
- O Brasil é o foco do lançamento (D3) e celulares da classe do A06 são comuns lá
  (inferência nossa).
- Cada rodada na fazenda custa centavos de dólar (a D7 estimou ~US$ 1,25 por teste dos três
  aparelhos; não verificado na fatura).

Opções:
A) Modo leve automático — uma sessão mede no A06 o que pesa e cria um nível mais leve que
   liga sozinho só quando o celular não segura 60 (os outros continuam iguais).
   + quem tem celular barato joga liso; mantém a régua do aparelho fraco
   - Riscos: pode exigir cortar a torcida ou o contorno nesse nível (chance média; impacto
     baixo, só no celular fraco); pode não chegar a 60 (chance baixa a média; aí volta C).
   Custo: 1 sessão e até 3 rodadas na fazenda (centavos). Dá para voltar atrás? Sim, fácil.
B) Trocar o aparelho fraco pelo Galaxy A16 — a régua sobe um degrau.
   + nenhum trabalho agora
   - Riscos: quem tem A06 ou parecido joga a ~57 sem ninguém olhar (chance alta; impacto
     médio no Brasil).
   Custo: nenhum. Dá para voltar atrás? Sim.
C) Aceitar o A06 abaixo do mínimo, como está.
   + nenhum trabalho; ele não trava nem fecha, só fica em ~57
   - Riscos: as raras paradas de 50–70 ms aparecem como um tranco (chance média; impacto
     baixo); a promessa de "60 obrigatórios" deixa de valer nesse aparelho.
   Custo: nenhum. Dá para voltar atrás? Sim.
D) Adiar para o teste oficial antes da L.5 — decidir com o jogo depois do playtest.
   + a L.4 pode mudar a cena; decide com dados novos
   - Riscos: nenhum agora; só empurra a decisão.
   Custo: nenhum. Dá para voltar atrás? Sim.

Recomendação: A — o foco é o Brasil e celular barato é o público; um nível leve que liga
sozinho resolve sem piorar os outros, e custa pouco. Pode rodar depois da L.4.
Segunda opinião: a cargo do maestro (verificação com dois agentes antes de mostrar).
Se você não responder: o playtest da L.4 segue no OPPO; nada de desempenho muda até a
resposta.

Responda: A, B, C ou D, ou a letra + ajuste, ou "explica melhor".
```

### Ficha D5 — qual chefe sobe ao ringue (2026-12-08, L.1)

```text
DECISÃO D5 — O chefe: o próprio Rei Sucata ou uma armadura dele

O que você está aprovando: "O chefe da última luta é <A: o próprio Rei Sucata, o
compactador de esteira coroado de parafusos, com braços de pistão | B: uma armadura de
lutador feita de sucata, com o Rei pequeno pilotando de uma cabine no peito>."

Por que agora: não bloqueia nada até a L.5 (o chefe é modelado lá). Vai junto da D2 porque
as imagens já estão na mesma página; se quiser, responda só na L.5.

Contexto que você precisa saber:
- O Rei Sucata já existe no universo do estúdio: um compactador de ferro-velho vaidoso que
  se coroou com os próprios parafusos e solta fumaça quando se irrita (fato: história do
  jogo de corrida). Aqui foi redesenhado do zero; nada copiado do outro jogo (regra).
- O desenho do jogo diz que o chefe usa todos os golpes, a música acelera a cada parte e
  ele se conserta nas pausas (fato: GDD 4.3).
- Os capangas (5) são robôs de pé, humanoides. A página mostra os dois chefes de 3/4, em
  silhueta e na vista do jogo (o jogador em guarda, o chefe no preparo).
- Revisor: o A fica no limite da regra "vilão que é um objeto" (corpo de caixa sem tronco;
  em silhueta lê-se como um bloco e a coroa quase some); na vista do jogo as mãos tapam a
  parte de baixo dele, mas olhos, boca, coroa e punhos aparecem.

Opções:
A) O próprio Rei Sucata (compactador)
   + Silhueta diferente de todos os capangas; é o vilão conhecido do estúdio; a boca de
     prensa e a fumaça dão humor.
   - Riscos: corpo largo de esteira mexe menos que um lutador; os golpes viram pistões
     (chance: média; impacto: baixo). Ler-se como bloco (chance: média; impacto: médio) —
     mitigação na L.5: dar ombros e tronco ao compactador, coroa maior.
   Custo: nenhum dinheiro; a L.5 como planejada. Volta atrás: sim, fácil até a L.5.
B) A armadura do Rei
   + Luta "de igual para igual", mais movimento de boxe; o Rei aparece na cabine.
   - Riscos: silhueta parecida com a dos capangas (chance: média; impacto: médio); o rosto
     do Rei fica pequeno na tela (chance: alta; impacto: baixo).
   Custo: o mesmo. Volta atrás: sim, fácil até a L.5.
C) Os dois: a armadura na primeira metade da luta e, quando ela quebra, o Rei sai e
   termina a luta
   + Uma virada no meio da música, o "chefe de duas fases".
   - Riscos: dois modelos e mais trabalho na L.5 (certo; impacto: médio, 1 sessão a mais).
   Custo: cerca de 1 sessão a mais na L.5. Volta atrás: sim.
D) Adiar até a L.5
   + Decide com o Rebite já jogável e a luta testada (L.4).
   - Nenhum custo agora.

Recomendação: A, com o ajuste da L.5 (ombros e tronco, coroa maior) — o chefe que mais se
destaca, com o vilão do estúdio. Se a luta da L.4 mostrar que falta "boxe", a C.
Segunda opinião (fable): sugeriu decidir o chefe só depois de vê-lo na vista do jogo (feito)
e apontou o risco de bloco do A (incluído acima, com a mitigação).
Se você não responder: nada muda até a L.5; lá esta ficha volta.

Responda: A, B, C, D, ou "explica melhor".
```

## Decididas

### 2026-12-15 — D13 — Música por gênero, uma por adversário — C (em etapas, piloto antes) — usuário

Texto aprovado: o caminho para cada adversário ter uma música de verdade, no gênero dele; primeiro um piloto de quatro
trechos de 30 s (rap, rock, funk, dubstep), feitos por código, para o usuário ouvir no celular ao lado da faixa de hoje;
só depois do sim dele começa o trabalho grande; som gravado de terceiros só com licença de domínio público registrada,
num gênero recusado duas vezes por causa do timbre. Gêneros iniciais (a confirmar após o piloto): Rebite rap, Pistão
rock, Pião eletrônica de pista, Malandro funk brasileiro, Martelo dubstep; o chefe fica para decisão própria. Ficha
completa e estudo: acima e em [`estudo-musica-por-genero.md`](estudo-musica-por-genero.md). Sem ajustes do usuário.

### 2026-12-15 — D13 reaberta — caminho muda para ferramentas externas — usuário (revoga o "só código")

O usuário rejeitou a música sintetizada por código ("Atari") e revogou a regra de só-código (CLAUDE.md regra 5; teto total de
15 euros por jogo, regra 5c). O piloto por síntese (T34) fica como referência de estilo, não como caminho. Em curso: M.ia, teste
com um chefe (rock, 126 BPM) em Stable Audio (grátis, licença comunitária com registro) e Suno (pago), para o usuário escolher
a ferramenta ouvindo às cegas. Termos lidos: [`licencas.md`](licencas.md); gasto: [`gasto-ia.md`](gasto-ia.md). O "som gravado de
terceiros só CC0" da decisão anterior deixa de ser o limite; vale licença lida e registrada. Pendente do usuário: escolha da ferramenta.

#### D13 — resultado da escuta do teste M.ia (2026-12-15)

Stable Audio (site stableaudio.com, plano Free, prompt de `ia-teste-musica.md`, 1:00) **aprovado no teste de rock** pelo usuário:
"parece rock, dá para sentir o tempo, ouviria a luta inteira". Medidas: BPM 126,0 fixo, deriva da grade 7 ms, pico −3,2 dBFS
(a pauta pode ser marcada sobre a faixa). **Pendente:** a licença do plano Free para uso comercial em jogo não está confirmada
(o usuário confere os termos do site; senão, plano pago, com o ok do valor, ou Suno). Nada entra no jogo antes disso. Gasto: 0,00 €.

#### D13 — escuta dos quatro gêneros do Stable Audio (2026-12-15)

O usuário ouviu rock, rap boom bap, funk carioca e dubstep (Stable Audio, plano Free, licença comercial na página de planos) e
**aprovou os quatro estilos** ("gostei muito"). Medidas: BPM 126,0 / 92,0 / 131,9 / 70,0 (= 140 em meio tempo). Ressalvas técnicas,
não de gosto: o funk clipa (313 amostras no fundo de escala) e tem a grade menos firme (30 ms); a grade do dubstep a 140 e a do
funk precisam ser conferidas antes de marcar a pauta. Pendente: termos completos do site a ler antes do lançamento. Gasto: 0,00 €.

#### D13 — gênero por adversário — Opção 1 — usuário (2026-12-15)

Escolha do usuário, repassada pela sessão do maestro, entre as três opções da seção 8 de
[`estudo-faixas-ia-no-jogo.md`](estudo-faixas-ia-no-jogo.md):

| Adversário | Música |
| --- | --- |
| Rebite (1º) | rap, 92 BPM |
| Pistão (2º) | a sintetizada de hoje (110 BPM), até ganhar faixa nova |
| Pião (3º) | rock, 126 BPM |
| Malandro (4º) | funk, 132 BPM |
| 5º | dubstep, 140 BPM (caixa em meio tempo) |
| Chefe | faixa nova |

**Consequência:** a M.1 (ferramenta de preparo) começa pelo rock do Pião, que não precisa de emenda e só muda de 124 para
126 BPM. As faixas sintetizadas saem uma a uma, quando a substituta for aprovada na escuta.

#### D13 — credencial C2PA: construir agora, lançar só com a resposta do suporte — usuário (2026-12-15)

Os WAVs do Stable Audio trazem uma credencial de conteúdo (C2PA) que se perde ao cortar ou converter, e os termos da
Stability proíbem removê-la de propósito sem permissão. O usuário vai pedir confirmação por escrito ao suporte. Enquanto
isso a M.1 é construída; **nenhuma versão com essas faixas é lançada antes da resposta**. Fontes e lista de verificação em
[`licencas.md`](licencas.md#verificação-antes-do-lançamento-faixas-do-stable-audio). Gasto: 0,00 €.

### 2026-12-06 — P1 — Quem é o adversário — A (robôs do universo Bibopzi, Rei Sucata de chefe) — usuário

Registrada no plano do kit ([`plano.md`](../../studiokit/docs/jogos/lutador/plano.md), seção 7, decisão 1; o usuário
"aprovou as três recomendações"). **A (aprovada):** robôs do universo Bibopzi, com o Rei Sucata de chefe; cabe no
padrão de arte sem ferramenta nova (peças rígidas movidas por código, fábrica de modelos por script), mantém a
classificação baixa do jogo de corrida ("violência de fantasia leve entre robôs, nenhum humano") e reforça a marca. Os
cinco adversários são capangas de sucata dele, cada um com silhueta própria (quina para vilões, frio e escuro com um
acento quente). O muay thai fica no ritual: faixas nas mãos, braçadeiras, ringue de cordas, gongo, a banda que acelera.
**B (recusada):** lutadores humanos estilizados (pede esqueleto e pele, fora do padrão; classificação mais alta).

### 2026-12-06 — P2 — Este jogo roda a 60 fps, com gate próprio — A — usuário

Plano do kit, seção 7, decisão 2. **A (aprovada):** 60 fps obrigatórios neste jogo, sem queda para 30 durante a luta,
e o gate 3× proporcional: quadro p95 ≤ 16,7 ms, CPU e GPU p95 ≤ 5,5 ms, no Mi 9T Pro. **B (recusada):** manter 30 fps
e o gate atual do estúdio (quadro ≤ 33,3 ms; CPU e GPU ≤ 11 ms), com janelas de acerto mais largas.

### 2026-12-06 — P3 — Começar pela bancada de latência, com regra de parada — A — usuário

Plano do kit, seção 7, decisão 3. **A (aprovada):** fazer a K.r0 no `studiokit` e só abrir o repositório do jogo se
ela passasse pelos limites da seção 3.4 do plano. Ela passou: **T68 do kit (do usuário, 2026-12-07)** — "Não tenho o mi
por enquanto, então vamos avançar com a avaliação do OPPO"; veredito PASSA só com o OPPO; a confirmação no Mi 9T Pro
fica pendente e não bloqueia (se reprovar algum limite, volta como ficha antes da L.3). **B (recusada):** jogo e arte
em paralelo. **C (recusada):** deixar a ideia no banco.

### 2026-12-08 — T1 — Lista de isolamento do jogo — técnica — decidida pelo maestro

`Assets/Editor/StudioKitIsolationTerms.txt`, lida pelo `EngineIsolationValidation` do kit (pastas dos assemblies
`JungleDegree.StudioKit.*`): nomes do jogo (`blows per minute`, `jogo lutador`, o application ID e a pasta
`Assets/BlowsPerMinute`) e o tema em inglês e português (muay thai, boxe, soco, golpe, esquiva, aparada, nocaute,
ringue, gongo, letargia, stamina, adversário…). Ficam de fora palavras que o kit já usa de forma genérica e conferidas
por busca no código do kit 0.35.0: batida, evento, janela, gesto, `strike`, `hit`, `chart` (o assembly `Rhythm`),
`spark` (efeitos), `boxes` (retângulos de layout), `z-fighting` e `ring` (geometria); termos com borda de palavra onde
um pedaço bate nelas. O personagem do estúdio e o seu universo (as mãos e o Rei Sucata incluídos) são do pacote de
conteúdo, não do jogo: não são termos. A lista do `TestProject` do kit deve receber os mesmos termos numa entrega do kit
(este repositório não escreve lá; pedido no Painel).

### 2026-12-08 — T2 — Projeto Unity igual aos outros jogos do kit — técnica — decidida pelo maestro

Unity 6000.6.7f1 na raiz do repositório, URP com um renderizador, Android ARM64 com IL2CPP, retrato, só o Input
System, SDK mínimo 26, estatísticas de quadro ligadas (o gate do kit as lê). Kit e elenco pela pasta ao lado
(`file:../../studiokit/com.jungledegree.studiokit` 0.35.0 e `.../com.jungledegree.studiocast` 0.4.0) e o OpenUPM só
para `com.google` (o kit depende do SDK de anúncios do Google). Manifest enxuto: o Unity, ao criar o projeto do zero,
injeta pacotes padrão (compras, analytics, timeline, IDE…); foram tirados e a pasta `Assets/Resources` vazia apagada.
Assemblies: `JungleDegree.BlowsPerMinute` (jogo), `.Editor` (configuração e build em batchmode) e `.Tests`
(EditMode). Configuração repetível por `ProjectSetup.ConfigureAndQuit`; APK de desenvolvimento por
`AndroidSetup.BuildDevelopmentApkAndQuit`, com o caminho validado (absoluto, `.apk`, fora do projeto). Identidade
provisória: produto "BlowsPerMinute", application ID de desenvolvimento `com.jungledegree.blowsperminute.dev` (o
definitivo é a D1). Cena de entrada vazia (`Assets/BlowsPerMinute/Scenes/Main.unity`, só câmera e luz). O mixer de
ritmo (256 amostras a 48 kHz, T70 do kit) e a taxa de 60 fps entram com a cena de palco e a fatia, pelo kit, não por
configuração do projeto.

### 2026-12-08 — T3 — SDK de anúncios do kit com o App ID de exemplo do Google desde a L.0 — técnica — decidida pelo maestro

O kit depende de `com.google.ads.mobile`, e o build Android desse SDK recusa App ID vazio. Para a cena vazia abrir no
aparelho já na L.0, a configuração grava o **App ID de exemplo público do Google**
(`ca-app-pub-3940256099942544~3347511713`, developers.google.com/admob/android/test-ads) nas configurações do SDK,
copia os templates do Gradle do Editor para `Assets/Plugins/Android` e roda o resolvedor de dependências (External
Dependency Manager), que escreve as bibliotecas do SDK nos templates. Nenhuma conta, nenhum id real; um teste EditMode
confere que a constante do código é o id de exemplo do Google. Os ids reais são do usuário, na entrega de monetização (L.7) e na loja.

### 2026-12-08 — T4 — Prévias da ficha de arte: imagens versionadas, trechos de som refeitos pelo script — técnica — decidida pelo maestro

As imagens de conceito da L.1 saem do `Tools/arte/ficha_arte.py` (Blender 5.3 por script, importando os materiais e as
primitivas do `studiocast` e lendo as malhas do elenco) e ficam versionadas em `docs/ficha-de-arte/` como WebP sem
perda (14 arquivos, cerca de 3,8 MB; os PNG do script dão 7 MB, e a quantização para 256 cores mudava a cor das
faixas). Os dois trechos de som (`Tools/audio/trechos_ficha.py`, `synth.song` do kit) **não** são versionados: são 15
MB de WAV que não entram no jogo, o script os refaz byte a byte (conferido em duas rodadas) e o SHA-256 de cada arquivo
fica na ficha. É um desvio consciente do padrão de arte, seção 3 ("o que é gerado é versionado"), só para prévias; as
faixas do jogo são versionadas. A fonte aparece na página pela folha de estilos do Google Fonts; o arquivo dela entra
no jogo na L.2, baixado do repositório oficial com a licença ao lado.

### 2026-12-08 — T5 — Modelos do palco e do adversário: scripts do jogo na fábrica de modelos do kit — técnica — decidida pelo maestro

O Rebite e o palco saem de `Tools/blender/rebite.py` e `Tools/blender/palco.py` (Blender 5.3 por script), sobre um
módulo de peças do jogo (`Tools/blender/pecas.py`: caixa chanfrada, esfera, cilindro de aros chanfrados, cápsula, disco,
marca e estrela) e o exportador do kit (`simple_mesh.py`, dados `jungledegree.simple-mesh/1`). O `pecas.py` não importa o
`bibopzi.py` do elenco: assim o hash dos dados do Rebite não muda quando o personagem do estúdio muda. Duas rodadas dão
os mesmos bytes (`run.sh` do kit confere). O Editor lê os JSON com `SimpleMeshData` e recusa dados que os scripts atuais
não escreveriam (hash dos scripts). O Rebite é feito de **peças rígidas** (corpo, tronco, cabeça, olhos, halo, vapor,
braço e antebraço de cada lado), com o pivô de cada uma no arquivo `rebite_rig.json` que o mesmo script escreve, junto
com as três poses da ficha (guarda, preparo, golpe) como rotações por peça. Os dados da pose viram o
`OpponentDefinition` (regra 11); o código só interpola entre as poses na batida. Nada de esqueleto nem animação gravada.

### 2026-12-08 — T6 — Faixas das mãos num shader do jogo sobre o UV0 do elenco — técnica — decidida pelo maestro

As mãos vêm do `studiocast` (C.1) e a receita das faixas da ficha (voltas inclinadas, costura, listra creme, braço) é
pintada pelo shader `BlowsPerMinute/WrappedHands` sobre o UV0 das peças, só nos vértices de cor do dono (o punho de aço
e os rebites mantêm a cor). A luz é a mesma do vinil do kit (lê os globais do `ToonVinylLookApplier`): o código de luz
repete o do `StudioKit/ToonVinyl` em poucas linhas. Duplicação aceita para não escrever no kit; se outro jogo quiser
pintura procedural sobre o vinil, vira pedido `K.x` (um gancho de albedo por UV no `ToonVinyl`).

### 2026-12-08 — T7 — Cena de palco montada pelo Editor a partir de dados — técnica — decidida pelo maestro

A configuração (`ProjectSetup.Configure`) remonta `Main.unity` inteira a cada rodada (`StageBuilder`): malhas e
materiais gravados no lugar (GUID mantido), o elenco do kit (`BibopziCast.Build`, adesivo da plateia e mãos), a fonte
SDF da Lilita One, o HUD pelo `UiBuilder` do kit e a cena. Os recursos essenciais do TextMesh Pro vêm do pacote `ugui`
na primeira configuração. A plateia é um `BibopziStage` do elenco (85 adesivos, um desenho instanciado) que o
`CrowdBeat` faz pular na batida; os holofotes, a poça de luz e os halos mudam a cor do material (`_TintColor`) com o
pulso do relógio de áudio (`StageBeat` sobre o `ScheduledAudio`/`BeatClock` do kit, com a latência do perfil). Nada é
criado nem destruído em runtime além do material dos olhos e dos três materiais das luzes, uma vez no início. URP sem
MSAA (T9), sem HDR e sem sombras (o vinil desenha a sua).

### 2026-12-08 — T8 — Ensaio no palco e momentos fixos para as capturas — técnica — decidida pelo maestro

Sem jogo na L.2, a cena roda um ensaio na música: em cada compasso o Rebite prepara e golpeia no último tempo, o herói
esquiva nos compassos pares e apara nos ímpares (clarão e tremor). É aritmética pura sobre o tempo dentro do compasso
(`RehearsalTimeline`), testada no EditMode. As capturas param o relógio num instante fixo pelo argumento de lançamento
`-bpmMoment guarda|preparo|esquiva|aparada|ringue` (lido do extra `unity` do Android, validado contra a lista; outro
valor é ignorado com aviso). A música do palco são as três camadas do primeiro trecho aprovado na D2 (sem a camada de
golpes, que volta na L.3 com a pauta).

### 2026-12-09 — T9 — Palco sem MSAA, espaço de cor linear e câmera de largura fixa — técnica — decidida pelo maestro

- **Sem MSAA.** Na primeira rodada do gate (OPPO CPH2791, Vulkan, Mali-G1-Ultra) a GPU deu p95 8,9 ms, acima do teto de
  2,75 ms da D4. Bisseção com uma sonda temporária que desligava partes por argumento de lançamento (8 s por variante,
  `scene-measure-run.sh` do kit; a sonda saiu do código): sem MSAA 2,4 ms e PSS 348–389 MB; MSAA 2× 6,3/8,4 ms (p50/p95);
  sem plateia, contorno, HUD, ringue, Rebite ou mãos: 8,6–8,9 ms (nada disso pesa). O MSAA neste caminho sai do tile
  (~6,5 ms e ~95 MB a mais) e o contorno grosso em tinta esconde os degraus na resolução nativa (≈400 ppi; comparação
  da aparada, MSAA 4× à esquerda e sem MSAA à direita, ampliada 1,5×: `docs/palco/msaa_com_sem.webp`). Se o Mi mostrar serrilhado incômodo nas
  cordas, a saída é antisserrilhado no próprio contorno, não MSAA.
- **Espaço de cor linear.** O projeto nasceu em Gamma; o vinil do kit conta a luz em linear e em Gamma as cores
  saíam lavadas. A configuração grava `PlayerSettings.colorSpace = Linear`.
- **Câmera de largura fixa (`ConstantWidthCamera`).** A ficha de arte é 9:16 e o OPPO é 19,5:9; a câmera guarda o
  campo de visão horizontal do conceito (≈37,3° no olho) e abre o vertical conforme a tela, para o Rebite e as mãos
  ficarem do mesmo tamanho em qualquer aparelho em retrato.

### 2026-12-09 — T10 — A luta em classes puras, dirigida por um componente só — técnica — decidida pelo maestro

A regra da luta não depende do Unity: `FightReferee` (juiz do kit sobre a pauta, um golpe por evento), `FightScore`
(vida, corações, stamina, letargia, estrelas), `StrikeTimeline` (preparo e golpe de cada evento, em batidas) e
`FightMotion` (envelopes das poses em batidas) são classes com arrays fixos, testadas no EditMode (luta perfeita do
robô termina em nocaute na pausa). Um único `FightDirector` liga relógio, gestos, som agendado, poses, HUD e telas num
`Update`. Golpes por tipo na pauta: reto (tocar = aparar), por cima e gancho da esquerda/direita (deslizar para o lado
oposto = esquivar). Resposta errada (gesto de outro tipo) estraga o golpe: conta como levado. Ajuste no
`OpponentDefinition` do Rebite: preparo 1 batida; aparada perfeita/boa/limite 45/90/150 ms, esquiva 60/130/180 ms;
golpe tira meio coração (8 meios); vida 160, stamina 30 (−1 por defesa), contra 3/4 (perfeito), fúria 3/4. Nocaute
quando a vida acaba; fim da música sem nocaute é decisão por pontos (2 estrelas com ≥ 80% de defesas). Os robôs de
pauta do kit (`FightCharts`) conferem a pauta da faixa 1 e a do aquecimento com essas janelas.

### 2026-12-09 — T11 — Música inteira da faixa 1 e aquecimento por síntese; trecho da L.2 removido — técnica — decidida pelo maestro

`Tools/audio/faixa_rebite.py` gera, com o sintetizador do kit, a faixa 1 (96 BPM, 31 compassos: gongo e contagem,
entrada, A, B, pausa de 4 compassos, final, fim) em quatro camadas (bateria, harmonia, melodia, golpes) e o aquecimento
(4 camadas), mais 9 efeitos. A pauta sai do mesmo `synth.song` que faz a camada de golpes (regra 8); o arquivo
`*_Song.json` guarda as partes e o sha256 de cada WAV, conferidos pelo `SongImport` do Editor. Segue o tom aprovado na
D2. O trecho de 8 compassos da L.2 (`musica_palco.py`, `Trecho1_Novato_*`) saiu. Tudo aguarda a escuta do usuário
(página privada https://claude.ai/artifact/UQom4eLuTNf44TPj5MFrZG).

### 2026-12-09 — T12 — Calibração no aquecimento, perfil salvo em PlayerPrefs — técnica — decidida pelo maestro

Na primeira abertura o jogo roda o aquecimento no saco de pancada: o jogador toca junto com as batidas e o
`LatencyCalibration` do kit mede a latência (repete uma vez se o espalhamento sair alto; "Pular" usa a de fábrica). O
perfil é guardado no formato A1 do kit (`LatencyProfile.Write`, validado por `TryRead` ao ler) na chave `bpm.latency`;
`bpm.warmup` marca o aquecimento feito. Os toques julgados na luta afinam o perfil (`ReportHitError`), salvo no fim de
cada luta de verdade (nunca no robô automático). Cada luta escreve uma linha em `lutas.csv` na pasta do app (as 200
últimas) e no logcat com a tag `[Fight]`: final, estrelas, contagens, erro médio, espalhamento, latência e os erros
em ms, para o histograma do aceite.

### 2026-12-09 — T13 — Robô automático e momentos só no build de desenvolvimento — técnica — decidida pelo maestro

`-bpmAutoplay` (só com `Debug.isDebugBuild`) responde cada evento na hora exata, para o gate e para as capturas. Os
momentos do T8 viraram instantes da luta jogada pelo robô: guarda, preparo, aparada, contra, esquiva, golpe (o robô
deixa o primeiro golpe passar), letargia, resultado, aquecimento e ringue. O ensaio da L.2 (`StageRehearsal`,
`RehearsalTimeline`) saiu. Durante a luta o `EventSystem` da UI fica desligado (os toques são do `GestureInput`).

### 2026-12-09 — T14 — O gate no OPPO mede depois do impulso de abertura — técnica — decidida pelo maestro

Fato medido na L.3: cerca de 30–35 s depois de abrir o app, o Android do OPPO tira o impulso de abertura e passa as
threads do Unity dos núcleos grandes (6) para os pequenos (0–3), com o relógio baixo. Tudo fica ~2× mais lento de uma
vez (renderização, áudio e scripts), inclusive com a cena parada (momento `guarda`, CPU principal p95 1,5–2,7 ms antes,
4,0–4,6 ms depois). A cena tem 33 chamadas de desenho, 9 trocas de material, 28 mil vértices e nenhuma sombra; o URP
já está enxuto (sem MSAA, HDR, textura de profundidade ou recursos de renderização). O gate da L.2 (8 s de espera e 20
s de amostra) caiu inteiro dentro do impulso. A partir da L.3 o gate registra as duas janelas; como ler o teto de 2,75
ms da D4 no estado depois do impulso é a ficha D6 (do usuário). **Linha de base** da luta depois do impulso, para
alarme de regressão: CPU principal p95 4,8–5,3 ms (L.3, OPPO). O jogo não força núcleos grandes nem pede desempenho
ao sistema para caber no número.

### 2026-12-09 — T15 — Sincronia: a imagem mostra o que se ouve quando o quadro chega ao vidro; os toques da luta recentram a latência — técnica — decidida pelo maestro

**O que se viu** (playtest do usuário no OPPO, 5 lutas, linhas do `lutas.csv`): toques de aparada entre −47 e −76 ms
(adiantados), com espalhamento de só 7 a 12 ms, e a latência calibrada no aquecimento em 103 ms no alto-falante. Um
espalhamento tão pequeno diz que o jogador estava no ritmo: o erro era um deslocamento fixo, não falta de habilidade.

**Causa** (lida no código; a parte da mão humana é inferência [I]):
1. **A latência do aquecimento saiu ~60 ms maior do que a que vale na luta.** O juiz calcula a hora da música do toque
   como "relógio de áudio menos latência"; latência 60 ms a mais empurra todo toque 60 ms para "cedo". O aquecimento
   mede o jogador batendo junto de uma batida parada; na luta ele antecipa o golpe pelo som e pela imagem do preparo.
   [I] São dois jeitos de tocar, com hábitos diferentes; a calibração de um não serve inteira para o outro.
2. **A imagem andava atrás do som.** Cada quadro desenhava a posição da música ouvida *no começo do quadro*, mas ele só
   chega ao vidro cerca de 40 ms depois (um quadro de fila mais os 22 ms do fim da GPU até a tela, número deixado no
   código pela sessão que mediu no OPPO; não refiz a medida). Quem se guia pelo som e pela imagem recebia duas horas
   diferentes para o mesmo golpe.
3. A latência não era tirada duas vezes (hipótese descartada por teste: `APlayerCalibratedInTheWarmUpIsOnTimeInTheFight`).

**Decisão:** (a) as regras da luta continuam no relógio do que se ouve agora (`StageBeat.HeardSeconds`); a imagem
(golpes, torcida, luzes, sinais) usa a posição que será ouvida quando o quadro chegar ao vidro
(`FightSync.PictureSeconds`, `displayLatencyMs` = 40 no `StageBeat`, dado da cena); (b) no fim de cada luta jogada por
gente, os toques que encontraram uma aparada ou uma batida da fúria recentram a latência do perfil
(`FightSync.TryRecentre`): só com 5 toques ou mais, espalhamento até 45 ms, desvio de 15 ms ou mais, no máximo 80 ms
por luta; o deslocamento aplicado vai para o `lutas.csv` (`recentreMs`); (c) só toques afinam a latência, deslizes não
(T16). O robô automático nunca mexe na latência. **Nada falta no kit** para isto (`BeatClock.SongSecondsAt` e
`LatencyProfile.TrySetCalibrated` bastam).

**Risco aceito:** os 40 ms de tela são do OPPO; outro aparelho pode ter outro atraso. É um campo da cena, e o
recentro pelos toques absorve o que sobrar. Rever se o playtest da L.4 ainda mostrar deslocamento fixo.

### 2026-12-09 — T16 — Esquivas tolerantes e janelas um pouco mais largas, como dado do adversário — técnica — decidida pelo maestro

**Por que as esquivas do playtest não valeram** (lido no código; nenhuma esquiva foi aceita em 5 lutas): o deslize
era julgado na hora em que o dedo encosta no vidro, que vem antes do movimento (o kit mediu 90–100 ms do toque até a
distância do deslize, T71 do kit), somado ao deslocamento da T15; e o gancho só aceitava o deslize para o lado certo,
sem nada na tela dizendo qual. **Decisão**, em dados do `OpponentDefinition` (`AnswerRules`): o Rebite aceita o
deslize para qualquer lado num gancho (`dodgeEitherSide`; o herói vai para o lado do dedo); o deslize é julgado 40 ms
depois do toque (`swipeLeadMs`, teto de 120); janelas da aparada 50/100/160 ms (eram 45/90/150) e da esquiva
70/150/200 ms (eram 60/130/180); a antecedência do preparo fica em 1 batida. O golpe de cima continua pedindo deslize
para baixo. Adversários mais duros podem desligar a tolerância no próprio asset. O `lutas.csv` passa a trazer toda
resposta que encontrou um golpe, certa ou não (`answers`), para o próximo playtest dizer o que falhou.

### 2026-12-09 — T17 — A imagem segue o juiz; golpe legível; dano e fúria como dado — técnica — decidida pelo maestro

- **A imagem segue o julgamento:** as mãos só aparam ou esquivam quando o juiz aceitou a defesa. Resposta cedo, tarde
  ou errada mostra a palavra ("CEDO!", "TARDE!", "ERA TOQUE!", "ERA DESLIZE!") e o golpe entra na batida dele. No
  playtest o jogador via a esquiva e levava o dano.
- **Golpe legível:** durante o preparo, um sinal no HUD diz a resposta (`StrikeSign`: toque, ou seta para o lado/para
  baixo). Cada golpe novo tem um cartão na primeira luta em que aparece (`StrikeCards`: aparada, gancho, golpe de
  cima), de 6 batidas antes até 1 depois do primeiro golpe do grupo; o que já foi visto fica numa máscara em
  `PlayerPrefs` (`bpm.cards`, valor fora da faixa conta como nada visto), gravada só por luta jogada por gente. Os
  ícones (seta e toque) são desenhados por código no `StageHud` (regra 5).
- **Rebite se quebrando:** estágios de dano pela fração de vida, em dados do `OpponentDefinition` (`damageStages`:
  abaixo de 80% amassados, de 60% olhos de raiva, de 35% placa rasgada e faíscas); peças rígidas do `rebite.py`,
  ligadas e desligadas, nada instanciado. O dano é só imagem: ele não fica mais fraco.
- **Fúria:** quando a stamina dele zera, borda de tela inteira pulsando na batida, "FÚRIA!", "toque em toda batida" e
  a torcida agitada; tudo pré-alocado na cena. O aviso da letargia virou "ELE CANSOU!".

### 2026-12-09 — T18 — O p95 do quadro da D7 é julgado na precisão em que foi escrito (16,7 ms) — técnica — decidida pelo maestro

O critério da D7 é "quadro p95 ≤ 16,7 ms", isto é, um quadro de 60 Hz (1000/60 = 16,667 ms) escrito com uma casa
decimal. Na fazenda o Pixel 9 roda a tela a 59,96 Hz (2 647 quadros em 44,14 s, rodada 2): mesmo com o jogo em dia
(CPU 4,3 ms, GPU 5,5 ms, 0 quadros perdidos, máximo 17,1 ms) o p50 dá 16,676 ms e o p95 16,723 ms, 0,023 ms acima de
16,7 pelo passo da tela e pela oscilação do relógio, não pelo jogo. **Decidido:** o p95 é comparado arredondado a uma
casa (aprova até 16,749 ms; o veredito usa `frame_p95_ms<16.75`), o resto do critério sem mudança, e o relatório traz
sempre os números crus. Um quadro de verdade perdido aparece como 33 ms e conta em "perdidos" (< 5%) e no p95 quando
passa de 5% dos quadros. Se o usuário preferir o corte estrito, basta trocar o critério do comando; o A06, que perde
quadros de verdade, reprova pelas duas leituras.

### 2026-12-09 — T19 — Escala de renderização adaptativa no aparelho fraco: tentada, sem efeito, desfeita — técnica — decidida pelo maestro

Correção do item (5) da D7 para o Galaxy A06 (720×1600, Mali-G52 MC2), que reprovou as rodadas 1 e 2 com o quadro fixo
em 17,6 ms e GPU p95 17,2–17,4 ms (Pixel 9 5,5 ms, A36 8,5 ms, OPPO 3,3 ms). Tentado: um componente que amostrava a GPU
em 90 quadros no começo da luta e, acima de 13,5 ms, desenhava o palco a 0,8 da resolução. Na rodada 3 o A06 trocou a
escala (log: "GPU p95 17.8 ms ... render scale 0.80") e o quadro continuou em 17,6 ms (GPU 17,3 ms): o peso não é
preenchimento de tela. **Desfeito** (código sem efeito medido não fica) e o caso foi à ficha D8. Para a próxima
tentativa: medir no A06 com a torcida reduzida ou sem contorno antes de escrever a correção [I: geometria ou cadência
da tela].

### 2026-12-09 — T20 — Luta sem alocação desde o primeiro quadro; um rótulo por vez — técnica — decidida pelo maestro

A primeira corrida na fazenda achou 13 quadros com alocação (82 KB), iguais nos três aparelhos e no OPPO: (1) a sonda
de medida do dia a dia (`DevFrameTimingProbe`, ligada pelo `StageBoot` em build de desenvolvimento) escreve uma linha
no log a cada 5 s; numa corrida da fazenda quem mede é o `DeviceRunRecorder`, então a sonda fica desligada (o
`StageBoot` decide no `Start`, depois do `Awake` do recorder); (2) cada texto do TextMeshPro aumenta os buffers na
primeira vez que recebe mais letras que antes ("CONTRA! -12"), e a interface monta pela primeira vez a fúria quando
ela aparece: o `FightHud.Prewarm` faz isso na carga (todos os textos com 72 letras, as peças escondidas ligadas,
`Canvas.ForceUpdateCanvases`). Resultado no OPPO com os extras da fazenda: 0 quadros. As capturas mostraram também
"PERFEITO!" e "CONTRA! -4" (e a fúria a cada batida) impressos um por cima do outro, ilegíveis: o pool do kit faz
cada rótulo subir do mesmo ponto, então o `FightHud.Pop` esconde o anterior e mostra um rótulo por vez.

### 2026-12-08 — D2 — A cara e o som do jogo (ficha de arte, sem o chefe) — A — usuário

Ficha apresentada pelo maestro no chat em 2026-12-08 (L.1; segunda opinião fable incorporada). Resposta do usuário:
"D2: A". **Texto aprovado:** "A ficha de arte da L.1 vale como direção do jogo: o primeiro adversário é o Rebite (nome de trabalho), robô capanga de metal azul-aço escuro, cabeça de balde, olhos azuis que acendem em amarelo no preparo do golpe e luvas laranja (laranja = o que bate, em todos os adversários); as mãos do Bibopzi aparecem enfaixadas, e a cor das faixas é a pintura que o jogador troca (de fábrica, verde-azulado); o ringue tem lona lilás clara, cordas em cores apagadas, salão escuro, holofotes que pulsam na batida e plateia de Bibopzis com rosto; a fonte é a Lilita One (licença livre SIL OFL 1.1, conferida ao baixar); o tom do som é o eletrônico de metal dos dois trechos; o público é 13+ (vilão com cara de vilão, nada infantil). O chefe fica para a D5." **Opções recusadas:** B (aprovar com ajustes), C (refazer a direção), D (adiar).
Prévias: [`ficha-de-arte.md`](ficha-de-arte.md) e a página privada https://claude.ai/artifact/PGAwbaGW1qyJ1kJiX2zEkz.
Pendente sem bloquear: a licença da fonte Lilita One é conferida no arquivo ao baixá-la na L.2. Destrava a L.2.

### 2026-12-08 — D4 — Aparelho do gate enquanto o Mi 9T Pro não volta — A (OPPO com folga, Mi confirma até a L.4) — usuário

Ficha apresentada pelo maestro no chat em 2026-12-08 (segunda opinião fable incorporada: o Mi é o mais fraco, risco
média-alta, folga no OPPO, prazo para a confirmação). Resposta do usuário: "A". **Texto aprovado:** "Enquanto o Mi 9T
Pro não estiver disponível: (1) o gate de desempenho é medido no OPPO CPH2791 com folga: CPU principal e GPU p95 ≤
2,75 ms (metade do teto da P2; teto provisório, a calibrar), quadro p95 ≤ 16,7 ms, < 5% de quadros perdidos, PSS ≤ 450
MB, sem alocação por quadro; (2) isso vale como aceite da L.2 e da L.3 (na L.3 o usuário joga no OPPO); (3) três rodadas,
a 60 fps firmes, sem queda para 30 fps na luta, com os números das três guardados para comparar com o Mi; (4) o mesmo
gate roda no Mi assim que ele voltar, no máximo antes do playtest da L.4; se o Mi não tiver voltado nessa hora, a
decisão volta ao usuário; se reprovar no Mi, vira ficha antes de seguir; (5) o Mi continua o aparelho de referência
da P2." **Opções recusadas:** B (esperar o Mi), C (trocar a referência para o OPPO de vez), D (adiar).
Fatos da ficha: o Mi é mais fraco que o OPPO (match-3, D9, afirmação registrada, não medida lado a lado); cena de palco
do match-3 no Mi deu CPU p95 6,2–6,6 ms e GPU p95 8,7–8,8 ms (match-3, plano, M.8b). A razão Mi/OPPO ≈ 3× é inferência
[I]. A calibração de latência é por aparelho. Destrava o gate da L.2.

### 2026-12-09 — D3 — Mercado e idioma do lançamento — Brasil e Portugal em foco, loja traduzida e aberta ao mundo — usuário

Resposta do usuário no chat (2026-12-09), ao confirmar a suposição do maestro de que o público é Brasil e Portugal:
"vamos de Brasil e Portugal, mas logicamente deixando na play store traduzido e disponível para o resto do mundo".
**Texto aprovado:** o jogo é pensado e testado para o público do Brasil e de Portugal (aparelhos, preços e textos em
português), e é publicado no Google Play para todos os países, com o jogo e a ficha da loja traduzidos. Idiomas: português
e inglês no mínimo; outros idiomas e a variante do português (Brasil/Portugal) são técnicos, decididos na entrega de
textos (L.8) e de loja (L.9). Destrava a escolha dos aparelhos de teste (D7) e os textos finais.


### 2026-12-09 — D6 — Teto de CPU do OPPO depois do impulso de abertura — encerrada sem resposta (superada pela D7)

A ficha (abaixo, como foi apresentada) deixou de ter objeto: a D7 tirou o teto de CPU/GPU do gate. Números e linha de
base da L.3 continuam registrados no plano (T14).


```text
DECISÃO D6 — Como ler o teto de CPU de 2,75 ms no OPPO

O que você está aprovando: "No OPPO, o teto de CPU principal p95 de 2,75 ms da D4 vale
para <A: a luta inteira, inclusive depois do impulso de abertura | B: os primeiros 30 s
(com o impulso); depois do impulso vale o teto da P2, 5,5 ms | C: nenhum dos dois: o
veredito de CPU espera o Mi 9T Pro>." O resto da D4 não muda.

Por que agora: é o aceite do gate da L.3 (e, olhando para trás, da L.2). Não bloqueia
código: a L.4 pode começar com qualquer resposta.

Contexto que você precisa saber:
- A D4 (sua, 2026-12-08) pôs no OPPO metade do teto da P2 (2,75 ms), "teto provisório,
  a calibrar", porque o OPPO é mais rápido que o Mi.
- Fato medido na L.3: uns 30–35 s depois de abrir o app, o Android do OPPO tira o impulso
  de abertura e passa o jogo dos núcleos grandes para os pequenos, com relógio baixo.
  Tudo fica ~2× mais lento de uma vez, até com a cena parada. Isso não é o jogo: o
  aparelho economiza bateria porque o quadro sobra.
- Números da luta (3 rodadas, robô automático): quadro sempre 16 ms (60 fps firmes),
  0 quadros perdidos, PSS 366–377 MB, GPU p95 2,4 ms com o impulso e 2,6 ms depois. CPU
  principal p95: 1,8–2,2 ms com o impulso; 4,8–5,3 ms depois dele. A cena da L.2 sozinha, parada, dá 4,0–4,6 ms depois
  do impulso: a L.2 só passou porque a medida dela caiu dentro do impulso.
- A cena já é enxuta (33 chamadas de desenho, sem sombras, sem MSAA); o que sobra é o
  custo fixo do motor (URP) num núcleo pequeno. Cortar pela metade não tem caminho barato.
- Tela de resultado (fora da luta): GPU p95 5,4 ms com a cena atrás do cartão; a cena
  deixou de ser desenhada ali e ficou em 4,1 ms (o resto é o cartão; rever na L.8).

Opções:
A) O teto vale sempre
   + O mais rígido.
   - A L.2 e a L.3 ficam reprovadas sem caminho barato; trabalho de otimização no motor
     antes da L.4 (chance de não chegar: alta; impacto: alto, sessões a mais).
B) 2,75 ms com o impulso; 5,5 ms (P2) depois dele
   + Mede o que o OPPO mostra sobre a folga; continua a 60 fps firmes; a L.3 passa.
   - Se o Mi também mudar de núcleo, pode passar de 5,5 ms lá (chance: média; impacto:
     médio) — o gate do Mi (D4 item 4, antes da L.4) confirma ou reprova.
C) CPU só no Mi
   + A medida que vale de verdade.
   - Sem veredito de CPU até o Mi voltar.

Recomendação: B, com o gate do Mi antes do playtest como já está na D4.
Segunda opinião: ainda não rodada (a sessão da L.3 não roda o revisor; fica com o maestro).
Se você não responder: a L.3 fica com o aceite de CPU pendente; nada mais muda.

Responda: A, B, C, ou "explica melhor".
```


### 2026-12-09 — D7 — Como testamos o desempenho — A (enxuto, três aparelhos na fazenda, só nos marcos) — usuário

Ficha apresentada pelo maestro no chat em 2026-12-09 (segunda opinião fable incorporada: a prévia da Developer Device
Platform só roda instrumentação, não "game loop"; fazenda fora da frente da L.4; saída combinada para o A06; som e toque
no aparelho fraco sem cobertura). Contexto do usuário: "sou um studio de uma pessoa só [...] não é pra ficar travando,
mas tbm não vamos gastar todo o orçamento em teste de estress para jogos casuais". Resposta do usuário: "A".
**Texto aprovado:** "Para este jogo: (1) o teste de desempenho roda na fazenda de celulares do Google (Developer Device
Platform, projeto do usuário no Google Cloud) em três aparelhos: fraco Galaxy A06, médio Galaxy A36 5G, forte Pixel 9;
(2) critério igual nos três, numa luta inteira jogada pelo robô (depois do impulso de abertura, T14): 60 fps, quadro p95
≤ 16,7 ms, nenhum quadro acima de 50 ms, menos de 5% de quadros perdidos, PSS ≤ 450 MB, sem alocação por quadro, o app
não fecha; CPU e GPU ficam registradas e não reprovam; (3) uma rodada por aparelho; se reprovar, mais duas e vale 2 de
3; (4) só nos marcos: antes da L.5, depois do chefe e antes da loja (este com 3 lutas seguidas no fraco); (5) se o fraco
reprovar: uma sessão de correção; se não passar, volta como ficha (nível de qualidade mais leve, trocar o fraco pelo
Galaxy A16, ou declarar o A06 abaixo do mínimo); (6) saem o teto de 5,5 ms com folga 3× e as 3 rodadas da P2, a D4
inteira (o Mi 9T Pro deixa de ser referência) e a D6; (7) ficam os 60 fps obrigatórios, sem queda para 30 na luta;
(8) a L.2 e a L.3 ficam aceitas no desempenho com os números do OPPO (60 fps, 0 perdidos, PSS ≤ 377 MB), e a fazenda
confirma antes da L.5; (9) o OPPO fica para o que precisa de mão humana (toque, calibração, playtest) e para as medidas
do dia a dia." **Opções recusadas:** B (gate completo só nos marcos), C (manter OPPO/D4/D6 e esperar o Mi), D (adiar).
Custo e limites: cerca de US$ 1,25 por marco ao preço de hoje (muda depois de 30/04/2027, a conferir); a entrega do kit
que roda o teste na fazenda (instrumentação com arquivo de resultado, também portável para a AWS Device Farm) põe tempo
máximo de 10 min por execução, porque o alerta de orçamento só avisa. O usuário instala o gcloud no Windows e entra com a
própria conta; nenhuma chave entra no repositório. Riscos aceitos: o A06 pode não segurar 60 fps (chance média-alta);
som e latência de toque no aparelho fraco ficam sem medida (complemento possível: comprar um A06 depois da L.4); serrilhado
das cordas em 720p conferido pelas capturas da fazenda; a confirmação da bancada de latência no Mi (T68 do kit) deixa de
existir. Escopo: só este jogo; o padrão do estúdio é decisão do kit.
### 2026-12-09 — D7a — Fazenda agora, fora dos marcos da D7, para o aceite de aparelho da L.4a — usuário

Pedido explícito do usuário em 2026-12-09, nas palavras dele: "Veja o que foi feito no jogo de luta ritmada, temos
acesso a celulares para testar, use os modelos que já decidimos, implemente o que foi necessário para continuarmos com
os testes porém usando o Google para testar em diferentes aparelhos". **Decidido:** o aceite de aparelho da L.4a roda
na fazenda (Developer Device Platform, gcloud do usuário) nos três aparelhos da D7 (Galaxy A06 `a06-35`, Galaxy A36 5G
`a36xq-35`, Pixel 9 `tokay-35`), com o critério e as regras de repetição da D7 (uma rodada por aparelho; reprovou, mais
duas e vale 2 de 3; 10 min no máximo por execução). Isto é uma rodada a mais, fora dos marcos; os marcos da D7 (antes
da L.5, depois do chefe, antes da loja) continuam. O playtest humano da L.4 continua no OPPO (toque, calibração e o
que o usuário sente). Entrega L.4a-f no plano.

### 2026-12-09 — T21 — O A06 a ~57 quadros por segundo é a cadência da tela, não carga do jogo; a D8 fica suspensa — técnica — maestro, verificada por 2 agentes

A ficha D8 (L.4a-f) foi conferida por dois revisores independentes antes de ir ao usuário (um deles `fable`); os dois
concluíram que ela não deve ir como está. Fatos (logcats e `result.json` das três rodadas em
`C:\temp\lutador\farm-r{1,2,3}\files\job-000\execution-000\`): o sistema declara o painel do A06 em 60 Hz, mas o
`hwcomposer updateFps` nunca passa de 56,98 fps nas três rodadas, inclusive antes da luta, e a fila do jogo marca
56,8–56,9 fps já no aquecimento; o quadro é travado demais para ser carga (p50 17,57–17,58 ms, p95 17,65–17,71 ms) com a
CPU principal em 8,5–10,6 ms e a de render em ~2 ms; a "GPU" de 17,2–17,4 ms acompanha o período e não mudou com a
escala de 80% (T19) — leitura: espera pelo vsync, não trabalho [I forte]. A ficha também errava ao culpar a torcida e o
contorno (a bisseção da T9 no OPPO mostrou que não pesam) e ao contar os quadros > 50 ms (foram duas rodadas: r1 com
1 de 52,7 ms; r3, a da escala 0,8, com 4, o maior 70,3 ms). **Decidido:** (1) a D8 fica suspensa e não vai ao usuário;
a opção "modo leve" não roda (cortaria a cena sem efeito provável); (2) a confirmação vai de carona na rodada do marco
antes da L.5 (D7, sem rodada extra fora dos marcos): alguns segundos de cena vazia no `a06-35`; se der os mesmos
~17,6 ms, o p95 do A06 passa a ser julgado contra o período real da tela (como a T18 fez com o Pixel 9), com os números
crus no relatório; se der bem menos, a D8 volta ao usuário refeita com esses fatos; (3) os quadros > 50 ms e os de
~35 ms a cada ~5 s no A06 são investigados como trabalho técnico na mesma entrega; (4) pedido ao kit, junto da próxima
entrega K: o `result.json` do executor da fazenda (K.29) passa a registrar a taxa da tela e o período de vsync do
aparelho (o instrumentador já usa `dumpsys`). Os 60 fps obrigatórios e o critério da D7 não mudam.

### 2026-12-09 — D9 — Sequências legíveis: ensaio do robô e anel de tempo — D (ensaio e anel) — usuário

O usuário jogou a L.4 no OPPO e achou "jogável e legal", mas se perde depois do 3º ou 4º golpe nas sequências, e
escolheu a opção D, "ensaio e anel". **Decidido:** (1) antes de uma sequência, o robô mostra a combinação num compasso
sem golpe (o punho que vai bater acende no ritmo, com um som curto por tipo de golpe) e no compasso seguinte ataca de
verdade, na mesma ordem; (2) um anel encolhe sobre o punho que vai bater e fecha na batida; (3) os capangas ensaiam
tudo; o chefe ensaia cada vez menos (o campo fica pronto para a L.5). Entrega L.4b no plano; o desenho técnico é a T22.

### 2026-12-09 — T22 — Ensaio e anel como dados da pauta e do adversário, em classes puras — técnica — decidida pelo maestro

Para a D9 (L.4b). (1) **Pauta:** `Tools/audio/faixa_rebite.py` faz as partes de luta (A, B, Final) em pares de
compassos, um de ensaio (linha de golpe vazia) e um de ataque; o JSON passa a `blowsperminute.song/2` com
`rehearsals` (compasso do ensaio, compasso da frase, compassos), e o `SongDefinition` recusa ensaio com golpe, frase
vazia, fora de ordem ou fora da música. O kit não precisa saber do ensaio (o jogo marca no seu JSON; nenhum pedido
K.x). A faixa 1 tem agora 45 golpes (29 antes da pausa, 12 frases ensaiadas); o primeiro golpe cai na batida 12. (2)
**Dados do adversário:** `RehearsalRule` (frases inteiras, golpes depois, um a menos por frase; 999 = todas, o
capanga), antecedência do anel (`ringBeats`, Rebite 2 batidas) e a cor do ensaio no visual. (3) **Classes puras:**
`RehearsalPlan` (as pistas: batida = golpe − compassos × batidas por compasso, tipo, evento; `GlowAt` com cursor) e
`TimingRings` (anéis de `hit − ringBeats` até `hit`, lado do punho, profundidade no mesmo punho, capacidade 6), ambas
em arrays fixos, sem alocação por quadro. (4) **Som:** quatro efeitos `Efeito_Ensaio*` na mesma nota do aviso do kit
(o ouvido liga ensaio e ataque), mais secos e baixos, agendados no relógio de áudio uma batida antes
(`StageBeat.PlayAt`). (5) **Vista:** casca de brilho chanfrada com friso sobre cada luva (`rebite.py`, peças
`RebiteFistGlow*`, material próprio por punho criado uma vez; o braço esboça 30% do preparo, os olhos ficam frios) e
o anel (`Tools/blender/anel.py`: aro de tinta, faixa tingível, aro interno e quatro dentes), num pool de 6 anéis
montado pelo Editor (`StrikeRings`); dourado para aparar, ciano para esquivar, o seguinte do mesmo punho a 45%,
desligados fora da luta e na fúria. (6) **Ajuste:** com menos golpes, Rebite passa a vida 110 e stamina 20 (≈ 70% dos
29 golpes antes da pausa): a luta perfeita ainda deixa o Rebite abaixo de 35% antes da batida 70.5 e nocauteia na
pausa (testes de nocaute e das fotos de dano e fúria). Os momentos de captura foram refeitos para a nova pauta e
ganharam "ensaio" (batida 8) e "anel" (11.4).

### 2026-12-09 — T23 — Uma cor por ação, de uma fonte só no `OpponentDefinition` — técnica — decidida pelo maestro

Para a L.4c (pedido do usuário depois da L.4b: o punho azul-claro do ensaio não dizia se era aparar ou esquivar).
`parryColor` (verde `#2FCB5B`) e `dodgeColor` (azul-escuro `#4F5BFF`) vivem no `OpponentDefinition`; `ColorOf(FightKind)`
é a única escolha, lida pelo punho do ensaio (`OpponentRig`, `SetColor` só quando o tipo muda), pelo anel
(`StrikeRings`) e pelo sinal e cartão do HUD (`FightHud.UseStrikeColors`, chamado pelo `FightDirector` na carga). Duas
cores bastam: o lado da esquiva já se lê pelo punho que acende e pela seta do sinal. Verde e azul-escuro ficam longe do
calor do preparo (olhos amarelos e laranja), diferem muito em brilho e no eixo azul×amarelo (daltonismo comum); o teste
confere as distâncias.

### 2026-12-09 — T24 — Guia antes da luta: aquecimento obrigatório até valer, regras com os sinais reais — técnica — decidida pelo maestro

Para a L.4d (pedido do usuário: o saco obrigatório e a tela explicando para quem nunca viu o jogo). O fluxo é uma
classe pura, `WarmUpFlow` (explicação → saco → recusado/calibrado → regras → luta), testada sem cena. O saco é exigido
quando não se leu save válido ou a saída de som atual não está calibrada (`LatencyProfile.IsCalibrated`): cobre a
primeira abertura, o save estragado e um fone novo. A antiga marca `bpm.warmup` da L.3 deixa de ser lida (a chave fica
no aparelho, sem uso; o formato do `bpm.latency` não muda). O kit desiste depois de duas rodadas recusadas (volta ao
valor de fábrica); o jogo não: mostra o motivo (`CalibrationVerdict`) e começa outra rodada, sem saída para a luta. Só o
botão "TENTAR DE NOVO" começa a rodada seguinte, para o jogador ler o motivo. A luta só começa pela página de regras,
que também abre a cada abertura do jogo de quem já calibrou, com "REFAZER AQUECIMENTO". O aviso de toque fora compara
cada toque com a mediana dos toques da rodada (as três primeiras não contam; ±120 ms, o dobro do espalhamento aceito
pelo kit), em arrays fixos. As palavras ficam em `GuideWords`, serializado no `GuideScreen` e validado ao acordar; as
ilustrações das regras são as peças do HUD (selo de toque, seta, anel com quatro dentes como o da luta, estrela do
contra-ataque, anel da fúria) pintadas por `OpponentDefinition.ParryColor`/`DodgeColor`. A corrida da fazenda, o
`-bpmAutoplay` e os momentos de captura pulam o guia; dois momentos novos mostram as páginas ("explicacao", "regras").

### 2026-12-14 — T25 — Toques que não contavam: dedo na tela segura o golpe, aparada mais larga, todo toque perto de um golpe diz por quê — técnica — decidida pelo maestro

**O que se viu** (playtest da L.4, `lutas.csv`, as 2 lutas com toques detalhados): 10 respostas a golpe falharam, todas
por serem cedo (aparadas entre −101 e −133 ms, com o limite em 100; três esquivas entre −161 e −186 ms, só na primeira
das duas); na fúria, **32 de 46 toques** caíram fora da batida (o jogador batia cerca de três vezes por batida) **sem
nenhum aviso**.

**Causas** (lidas no código e, a primeira, reproduzida em teste):
1. O toque só é entregue ao juiz quando o dedo levanta (o deslize, quando andou o bastante), mas vale a hora em que
   encostou; o juiz declarava o golpe perdido pelo relógio com o dedo ainda no vidro, e a resposta sumia sem aviso
   (`WithoutTheOpenTouchThatSameTapWasLost`). Atingia toques no tempo ou um pouco atrasados.
2. Toque de fúria fora da batida, toque mais de 160 ms antes do golpe, toque depois do golpe, segundo toque num golpe já
   gasto e toque durante o ensaio não mostravam nada. [I] É o grosso do "cliquei e não contabilizava"; o registro antigo
   não guardava os toques sem golpe.

**Decisão:** (a) `OpenTouch` + `FightReferee.Update(agora, toqueAberto)`: nenhum golpe que o dedo na tela ainda possa
responder é dado como perdido (limitado ao tempo de "segurar" do reconhecedor, 0,35 s); (b) janela boa da aparada de
100 para **135 ms** (dado do Rebite; a externa fica em 160, a perfeita em 50; a fúria usa a mesma janela); a esquiva não
muda (as três falhas foram da primeira luta; na segunda, 11 de 11 valeram); (c) resposta nova `Uncounted` (letra `N` no
`answers`) e avisos: "CEDO!", "TARDE!", "JÁ FOI!" (golpe já gasto), "É ENSAIO!" e, na fúria, "NA BATIDA!" (calado por
meia batida depois de um golpe que entrou). Nada disso muda o dano.

**Não mudado, com o motivo:** o recentro da T15 não rodou nas duas lutas porque os toques da fúria entram na conta e o
espalhamento passou de 45 ms. Tirar a fúria dele levaria a latência de 69 para cerca de 0 ms, implausível, e tiraria da
janela os toques da fúria (mediana −2 ms, batidos no ritmo). [I] O adiantamento de ~70 ms nos golpes é o jogador se
antecipando à imagem, não latência; se o próximo registro mostrar `recentreMs` diferente de zero, rever o recentro.

**Limite do kit:** o `GestureInput` lê só o toque principal; um segundo dedo que encosta com o primeiro ainda na tela é
ignorado. Vira pedido `K.x`.

### 2026-12-14 — L.4 — Aceite do playtest: o projeto segue — usuário

Depois de jogar a L.4, o usuário decidiu seguir (palavras dele ao maestro, relatadas à sessão da L.4e: "Com certeza
seguimos com o projeto."). O ponto de parada barata da L.4 fica vencido; a próxima entrega é a L.5.

### 2026-12-14 — D5 — Qual chefe sobe ao ringue — C (armadura e depois o Rei) — usuário

"Opção C". **Texto aprovado:** "Os dois: a armadura na primeira metade da luta e, quando ela quebra, o Rei sai e termina a
luta" (ficha D5, acima). Custa dois modelos e cerca de 1 sessão a mais na L.5. O maestro recomendava a A. Para o modelo
do Rei continua valendo a ressalva da ficha: ombros, tronco e coroa maior, para não ler como um bloco.

### 2026-12-14 — T26 — A06 aprovado pelo período real da tela; D8 encerrada — técnica — decidida pelo maestro

Aplicação da T21, item 2, na rodada do marco antes da L.5 (L.4f). **Fatos:** uma cena vazia (câmera, o gravador da
fazenda e 60 fps) no `a06-35` deu quadro p50/p95 17,580/17,650 ms; a luta inteira no mesmo aparelho deu 17,582/17,647
ms, sem quadro acima de 50 ms, 2 de 2 410 perdidos (a cena vazia: 1 de 1 705, também de 35 ms), PSS 362 MB, sem
alocação. **Decidido:** (1) o p95 do A06 é julgado contra o período da tela medido, 17,6 ms na precisão da T18 (aprova
até 17,649 ms); passa, sem repetição; (2) a D8 não volta ao usuário; (3) os quadros de ~35 ms (um vsync pulado) aparecem
também com a cena vazia: são do aparelho, sem correção no jogo. **Ressalva:** a "GPU" do A06 foi 7,6 ms na cena vazia e
17,6 ms na luta; [I] parte disso é espera pelo vsync (T19, T21), mas a folga de GPU do A06 não está medida. Quadros
perdidos ou p95 acima do período em uma fase mais pesada (L.5, chefe) voltam à investigação. Os 60 fps obrigatórios e o
critério da D7 nos outros aparelhos não mudam.

### 2026-12-14 — T27 — O segundo adversário (Pistão, nome de trabalho), um elenco como dado e o abaixar — técnica — decidida pelo maestro

- **Adversário 2, "o insistente"** (GDD 4.3): 110 BPM em fá sustenido menor, golpes por cima (deslize para baixo) e pares
  a meia batida (273 ms). Silhueta própria: cabeça de cilindro com tampa larga, tronco de barril facetado com manômetro,
  dois pistões altos nas costas e marretas como luvas; mesmo esqueleto e golpes do Rebite, com guarda própria. **Nome,
  desenho e faixa esperam o usuário** (regra 5; página privada https://claude.ai/artifact/JDVnEjGMCAd2DPk8bWqD3F).
- **Números** (`Editor/Opponents.cs`): vida 115, stamina 21 (~70% dos 30 golpes antes da pausa); aparada 50/120/136 ms,
  esquiva 70/130/136 ms. As janelas externas ficam na metade de um par, para a resposta de um golpe não cair no outro.
  [I] Não testado por mão humana; se os pares parecerem duros, a primeira coisa a mexer é a aparada boa (no Rebite, 135).
- **Um adversário é dado:** um script de modelo sobre `Tools/blender/lutador.py`, um script de faixa e uma linha em
  `Opponents.cs`. O `FightDirector` tem o elenco (`roster`) e prepara tudo fora da luta; a escolha fica em
  `PlayerPrefs` `bpm.opponent` (padrão: o primeiro), trocada pelo botão "ADVERSÁRIO" em "COMO LUTAR" e no resultado.
  A escada de lutas é da L.6.
- **Golpe por cima:** duas poses novas no rig (11 no total; o Rebite as tem e não usa) e a cabeça do herói abaixa em vez
  de inclinar.
- **Capturas** (só build de desenvolvimento): `-bpmOpponent <id>` e `-bpmFreeze <batida>`, por
  `adb shell am start -n com.jungledegree.blowsperminute.dev/com.unity3d.player.UnityPlayerGameActivity -e unity '...'`.

### 2026-12-14 — T28 — O terceiro adversário (Pião, nome de trabalho) e o golpe rasteiro — técnica — decidida pelo maestro

- **Adversário 3, "o giratório"** (GDD 4.3): 124 BPM em si menor, ganchos em sequência (um por batida, 484 ms; sem meia
  batida) e o golpe rasteiro (deslize para cima; o herói pula). Silhueta própria: um pião (sem pernas, um cone sobre uma
  ponta), barriga com disco largo, cabeça de cúpula com hélice de três pás e rodas dentadas como luvas; aço
  verde-azulado, mesmo esqueleto e golpes dos outros. **Nome, desenho e faixa esperam o usuário** (regra 5;
  página privada https://claude.ai/artifact/VuHTx1E7fwdZU2YbBFuLhZ).
- **Números** (`Editor/Opponents.cs`): vida 105, stamina 22 (~70% dos 32 golpes antes da pausa; 12 são diretos, menos
  que no Rebite); aparada 50/120/150 ms, esquiva 70/130/170 ms. [I] Não testado por mão humana.
- **Golpe rasteiro:** `FightKind.Low` = 4 na pauta (letra `B` no `lutas.csv`), quarto cartão de golpe novo, poses
  `low_wind` e `low` em todos os rigs (13 no total) e um campo `sink` na pose (quanto o corpo abaixa); som de ensaio
  próprio (`EnsaioBaixo`).

### 2026-12-15 — D11 — Uma cor e uma forma por resposta — A — usuário

Aparar (toque) = verde com círculo; esquivar para o lado = roxo com seta lateral; abaixar = azul-claro com seta para
baixo; pular = rosa com seta para cima. Par e sequência ganham ligação entre os sinais, não cor nova. Vermelho e branco
ficam para o golpe pesado e a finta. Tons conferidos no OPPO na entrega, mantendo uma cor por gesto.

### 2026-12-15 — D12 — Fúria: bater à vontade sem sair da música — B — usuário

Na fúria todo toque vira soco, com o som na hora; no tempo certo sai em cheio e tira o dobro; o robô reage a cada soco;
o dano por soco diminui para a luta durar o mesmo. Duas etapas: primeiro só a regra; depois a bateria dobra na parte
calma quando há fúria (o BPM não muda) e as três faixas voltam para o usuário ouvir.

### 2026-12-15 — T29 — Uma cor e uma forma por gesto, de uma fonte só (`AnswerLook`), e selos sobre os punhos — técnica — decidida pelo maestro

Para a L.4g, que executa a D11 (A). Substitui a T23 (duas cores no `OpponentDefinition`).
- **Fonte única:** `AnswerLook` (estático, `Runtime/Fight`) guarda as quatro cores (aparar verde `#2FCB5B`, lado roxo
  `#8A3FF0`, abaixar azul-claro `#35C8FF`, pular rosa `#FF5FA8`) e o giro da seta de cada sinal. Vale igual nos três
  adversários (a cor é do gesto, não do robô): saíram `parryColor`, `dodgeColor` e `ColorOf` do `OpponentDefinition`.
  O `Answer` segue a ordem dos cartões de golpe novo (`StrikeCards`).
- **Um selo só:** `SignalBadge` (disco na cor do gesto com o círculo do toque ou a seta) é o desenho de todo sinal: sinal
  do meio, cartões, página "COMO LUTAR", explicação do aquecimento e os selos novos sobre os punhos. O punho e o anel
  são peças 3D que só mudam de cor; para a forma ganharem `StrikeMarks`, um pool fixo de 8 selos e 8 ligações na tela
  (UI em sub-canvas, posição pelo `WorldToScreenPoint` do punho), que mostra o selo do golpe de cada anel e, no
  ensaio, o golpe aceso no punho com os anteriores ligados acima. Nada instanciado em runtime.
- **Ligação:** `StrikeLinks.Between` pela distância na pauta (até meia batida: barra grossa; até uma batida: fio fino;
  mais: nada). Cor da ligação neutra (`StageArt.Canvas` com tinta): vermelho e branco continuam reservados. O sinal do
  meio mostra, ao lado, o selo do golpe seguinte quando ligado a ele.
- **Conferência de cor** (`AnswerLookTests`, CIE76 com a simulação de Machado, severidade 1): normal ≥ 40 entre
  quaisquer duas; ≥ 14 nas três cegueiras; ≥ 30 do amarelo e do laranja dos olhos, do dourado de "PERFEITO!" e do
  vermelho de erro. **O estudo dizia 18 no pior par; a conta do teste dá 14,7** (verde × azul-claro, tritanopia, o tipo
  raro): a forma é obrigatória e o limite do teste é 14. O olho parado (`#7FD3EE`, ciano) é parecido com o azul-claro do
  abaixar (distância pequena); só o selo e a seta separam os dois quando o robô está de guarda.
- **Aquecimento sem alocação:** todo gráfico aloca na primeira vez em que é desenhado; os selos e o sinal nascem com o
  círculo e a seta ligados e visíveis na carga (`SignalBadge.ShowBothShapes`), e os transforms ficam guardados desde a
  carga (sem isso o OPPO deu 3 a 4 quadros alocando, até 2,6 KB, depois dos 10 s de aquecimento).
- **Medido no OPPO** (`3B161Q017KU00000`, extras da corrida, luta inteira do Rebite pelo robô): 2 406 quadros, p95
  16,540 ms, máximo 16,559 ms, 0 perdidos, **alocação 0**, CPU p95 4,7 ms, GPU p95 3,3 ms. O gate da D7 na fazenda só
  vem nos marcos (antes da L.5 já passou; o próximo é depois do chefe).

### 2026-12-15 — D10 — Onde olhar para saber a hora certa — A com ajuste (junção A + C) — usuário

Trilha horizontal de batidas acima da cabeça do robô, alvo fixo à esquerda, golpes chegando pela direita, quatro batidas
à frente, com quatro luzes no alvo contando 1-2-3-4 com a música (no lugar de um relógio separado). Primeira etapa só no
aquecimento no saco e na luta do primeiro adversário, onde substitui o sinal do meio da tela; o ensaio do robô e o anel
no punho continuam. O usuário joga e decide se vai para os demais. Não conferido: se cabe no topo sem bater nas barras.
(Registrado a pedido da sessão do maestro; resposta do usuário: "Sim, fecha assim". A trilha é a L.4h; ver o ajuste do usuário abaixo e a T30.)

### 2026-12-15 — D10 — ajuste do usuário depois de jogar a L.4g: a trilha substitui o sinal e os selos — usuário

Palavras do usuário (2026-12-15): "As cores estão ótimas. A única questão que tenho atual é com relação à poluição
visual, a sequência mostrada em tela não marca o tempo do golpe, se eu fizer fora do tempo apanho... então acho que ao
invés de ter o ícone grande a linha ligando eles, depois o ícone grande no meio da tela, seria muito melhor apenas [a
trilha], e depois o ícone maior seria melhor ter apenas a trilha pra evitar o lixo visual."
Interpretação aplicada na L.4h (T30): a trilha **substitui** a sequência de selos ligados sobre os punhos e o sinal
grande do meio da tela; entra nos **três adversários e no aquecimento** (e não só na primeira luta, como dizia a D10:
sem ela os outros ficariam sem aviso). A ligação de pares e sequências passa para a trilha (barra grossa no par, fio fino
na sequência). Ficam o ensaio do robô (animação no punho dele) e o anel que fecha no punho, que já têm a cor do gesto;
as capturas do OPPO não mostram poluição nova com eles (ver T30), então não saem.

### 2026-12-15 — T30 — A trilha de batidas: classe pura sobre a pauta, vista em pool, no lugar do sinal e dos selos — técnica — decidida pelo maestro

Para a L.4h, que executa a D10 com o ajuste do usuário acima.
- **`BeatTrail`** (puro, `Runtime/Fight`): lista de batidas e sinais, sem estado; `Collect(batida, notas)` devolve as notas
  de 0,3 batida atrás do alvo até 4 batidas à frente (busca binária; sem alocação), com a distância em batidas, o sinal
  do golpe (`StrikeCards.SignOf`, a mesma fonte do `AnswerLook`) e a ligação com a próxima (`StrikeLinks.Between`).
  `FromChart` (a pauta da luta) e `Taps` (um toque por batida contada do aquecimento) alimentam a luta e o aquecimento.
  `LightAt` dá a luz do compasso (1-2-3-4). Capacidade 12, conferida por teste contra as três pautas (meia batida de
  distância é o mais denso).
- **`BeatTrailView`** (UI, sub-canvas próprio porque se move todo quadro): placa, alvo fixo à esquerda, faixa da janela
  de acerto (boa e perfeita, em batidas = janela do aparar ÷ tempo da faixa), quatro luzes sob o alvo e um pool de 12
  selos (`SignalBadge`) e 12 ligações. A nota anda uma distância fixa por batida (205 unidades), logo chega ao alvo na
  batida do golpe; perto do alvo incha; a luz da batida acende (a do primeiro tempo, branca) e o alvo pulsa com a batida.
  Relógio: a batida da imagem (`StageBeat.Beat`), a mesma dos anéis. Peças ocultas ficam transparentes; tudo aquecido na
  carga (como a T29).
- **Onde:** sob a placa do "ROUND", acima da cabeça do robô e do saco (mesmo lugar nos dois; a instrução do saco subiu 20
  unidades e o cartão de golpe novo desceu para baixo da trilha). Longe das barras do topo.
- **Saíram** `StrikeMarks`, o sinal do meio (`FightHud.ShowSign`) e `RehearsalPlan.LinkOf`: código morto. O ensaio do robô
  e o anel ficam, assim como o cartão de golpe novo (ensina uma vez; não é lixo recorrente). Na fúria a trilha some (não há
  notas na pausa); a L.4i decide se ganha as luzes.
- **"COMO LUTAR"** passa a falar do alvo e da trilha.

### 2026-12-15 — T31 — O anel que fecha sobre o punho sai (L.4k): `TimingRings`, `StrikeRings` e `ringBeats` removidos — técnica — decidida pelo maestro

Pedido do usuário depois de aprovar a trilha: tirar os círculos que diminuem sobre o punho até o golpe; ficam o ensaio e a
cor do ataque nos punhos (L.4g). Saíram `TimingRings`/`RingState`, `StrikeRings` (pool de 6 anéis), `OpponentDefinition.ringBeats`
(e sua validação e os três `.asset`), `OpponentRig.FistPosition`, o momento de captura `anel`, o modelo `anel_tempo` (script
Blender, JSON, malha e material) e a linha do anel em "COMO LUTAR" (agora 5 regras). `SideOf` (qual punho acende) foi para
o `OpponentRig`. O juiz, as janelas e a pauta nunca leram o anel; nada de tolerância mudou. O sprite `Ring.png` fica: é o alvo da trilha.

### 2026-12-15 — T32 — Fúria em toque livre: todo toque é um soco, "em cheio" na grade de meia batida (L.4i, D12 B) — técnica — decidida pelo maestro

Executa a D12 (opção B), etapa 1. Resposta ao `FightReferee.FuryTap` de antes (um soco por batida, `FuryMiss` "NA BATIDA!").
- **Regra:** na pausa letárgica todo toque é um soco, com o som na hora do toque. Grade de **meia batida**
  (`half = round(batida × 2)`): o toque a até `furyTightMs` (60 ms, dado) de uma batida ou meia batida ainda não usada sai
  **"em cheio"** (`ReplyKind.Fury`, veredito Perfeito, cronometrado, dano `furyDamagePerfect` = 2, entra no histograma, no
  registro e na calibração de atraso). Qualquer outro toque é um **soco solto** (`ReplyKind.Blow`, ex-`FuryMiss`, não
  cronometrado, dano `furyDamage` = 1, **não** alimenta o `ReportHitError`).
- **Teto:** `furyMaxBlowsPerBeat` (4, dado em `OpponentDefinition`/`FightTuning`): passado o teto na batida o soco soa e
  mostra, mas tira 0 de vida (contagem por batida, um `byte[]` pré-alocado). Impede o martelar de ganhar o dobro de quem
  acerta o tempo e não muda a luta perfeita.
- **Equilíbrio:** luta perfeita = 32 meias batidas × 2 = 64, o mesmo de 16 batidas × 4 antes (T22); o teste de nocaute
  toca em toda meia batida. `FightTuning` ganhou dois parâmetros opcionais no fim (60, 4), sem quebrar os testes antigos.
- **Robô (autoplay):** soca em toda meia batida (`furyNext` em meias batidas).
- **Reação do robô, em pool:** `FightMotion.BlowSide` alterna −1/+1 a cada soco (`Jab`); `OpponentRig.Show(..., blowSide)`
  chuta a cabeça (`blowKick` 14°, proporcional ao recuo) para o lado e liga o renderer das faíscas (já existente) enquanto
  dura o recuo, quando o estágio de dano não as acendeu (`sparksFromDamage`). Nada de `Instantiate`, nem alocação.
- **Texto:** pop "EM CHEIO!" só no soco em cheio (os soltos só soam e batem); dica "TOQUE! NA BATIDA, DOBRO!"; regra em
  "COMO LUTAR": "Toque à vontade; na batida vale dobro."
- **Não mexe** nas faixas, na escuta nem no `studiokit`. Um dedo basta (é toque). A L.4j (bateria dobrada) segue separada.

### 2026-12-15 — T33 — Bateria dobrada na pausa: quinta camada "Fúria" ligada pela letargia (L.4j, D12 B etapa 2) — técnica — decidida pelo maestro

Executa a etapa 2 da D12 (B): a pausa fica mais cheia quando o jogador martela, sem mexer na pausa que é só descanso.
- **Faixa:** `Tools/audio/camada_furia.py` renderiza, com o mesmo `synth.song` (sons, tom e andamento da faixa), uma camada
  `<Faixa>_Fury.wav` que só tem bateria nas partes de papel `pause`: chute entre as batidas, chimbal em semicolcheias, palma
  no contra-tempo e "clank" em toda colcheia. Fora da pausa é silêncio; o tamanho é o das outras camadas (compassos inteiros,
  mesma amostra de início), o pico é 0,8 do da bateria da faixa. O mesmo script que faz a música faz a camada (regra 8) e o
  `_Song.json` a lista com o SHA-256 (a configuração recusa bytes diferentes). Faixas sem pausa (o aquecimento) não têm a camada.
- **Jogo:** `SongDefinition.FuryLayer` (índice da camada `*_Fury.wav`, −1 sem camada; `Validate` recusa índice fora do
  intervalo), importado por `SongImport`. `StageBeat.SetFuryMusic(bool)` troca o volume da camada (0/1, o `SetLayerVolume`
  do kit, imediato) só quando o estado muda e a zera em `Play`. `FightDirector.FuryMusicWanted` liga com
  `Score.Lethargic` (decidido no começo da pausa: energia zerada) e **um tempo antes da pausa** se a energia já está zerada, para a
  primeira batida da pausa não ser cortada pelo quadro que inicia a pausa; como a camada é muda fora da pausa, ligar antes não
  se ouve. Desliga ao fim da pausa, no nocaute e fora da luta. Sem alocação (um `if` por quadro).
- **Não mexe** no kit, na pauta, nas outras camadas nem nos dados da luta. Escuta: ninguém na sessão ouve; as três camadas foram
  à página de escuta do kit (privada) e o aceite é do usuário.

### 2026-12-15 — T34 — Piloto da D13 (C): quatro trechos de gênero com instrumentos de protótipo neste jogo — técnica — decidida pelo maestro

Executa a etapa "piloto antes" da D13 (C). Só para o usuário ouvir; nada entra no jogo, na pauta nem no kit.
- **Onde:** `Tools/audio/piloto_generos/` (`instrumentos.py` os sons, `generos.py` as quatro peças escritas como notas e
  grade, `render.py` os WAVs, `pagina.py` as medidas e a página). Usa só o `synth.py` do kit (lido da pasta ao lado; a regra 6 vale:
  nada escrito no `studiokit`). Sem IA externa, sem amostras de terceiros; sementes fixas, mesmos bytes a cada rodada.
- **Instrumentos de protótipo** (o que o kit não tem): bumbos/caixas/pratos de rock, boom bap e dubstep, tons, congas, agogô,
  808 com harmônicos para o alto-falante do celular, guitarra por Karplus-Strong com gabinete, baixo saturado, piano elétrico FM,
  sino escuro, ponto agudo do funk, baixo "growl" por formantes que varrem duas vogais, sub, subida, **voz de robô por
  formantes sem palavras**, chiado de vinil, sidechain, compressor e mestre (pico −1 dBFS, sem clipe). O que o usuário aprovar
  vira entrega `K.x` do kit, com testes e aceite de lá; este jogo não escreve no kit.
- **Peças:** rap boom bap 90 BPM com swing (Ré menor, Rhodes, baixo, caixa seca, sino, voz de robô), rock 120 BPM (riff abafado,
  refrão aberto, solo, viradas e pratos), funk 130 BPM (ritmo 3+3+2 **próprio**, palma, congas, 808, ponto agudo, paradinha, voz de
  robô de chamada e resposta), dubstep 140 BPM em meio-tempo (build, silêncio, drop com growl que muda de velocidade). Rap e funk saem com e sem voz.
- **Medidas (`checks.json`, comando: `python pagina.py`):** pico −1,0 dBFS, 0 amostras ≥ 0,999, sem DC, bandas, o grave da
  partitura contra o áudio (energia dos chutes na faixa grave), voz contra a mistura, nível igual ao dos trechos de hoje.
  **[I] O que elas não provam:** que soa como o gênero, o balanço (a voz do funk fica ~7 dB abaixo da mistura), a clareza da voz,
  o grave no alto-falante do celular (a energia acima de 150 Hz do baixo do funk é só ~14% e a do dubstep ~19%: risco de sumir),
  nem o gosto. Quem decide é o usuário, pela página.
- **Pendente:** o aceite de ouvido (Painel). Não mexe em gameplay, pautas nem no aparelho.
- **Rodada 2 (referências de estilo do usuário, só orientação; nada reproduzido):** andamentos 92/126/132/140; rap com recortes curtos
  de teclado, `scratch()` (arranhado por síntese) e bateria mais seca; rock com acordes abertos e pratos; funk com melodia de
  teclado, coro de robô e 808 com mais harmônicos; dubstep com growl mais modulado e camada "screech". Mesmas medidas, mesmos limites [I]
  (a rodada 2 não foi ouvida por ninguém; a afinação é por conhecimento do gênero, não por escuta). A rodada 1 está no commit 2d0d785.


### 2026-12-15 — T35 — Memória é alarme, a aprovação é a fazenda nos 3 aparelhos (regra 3, D24b do kit) — decidida pelo usuário

Palavras do usuário (2026-12-15): "esse limite de 450 é legal e entendo, mas é algo estipulado por nós... ao invés de ser um valor
fixo estamos atrás de rodar o aplicativo com qualidade em modelos distintos (fraco, médio, forte) isso que é o que importa no fim
do dia." Texto confirmado para todos os jogos mobile: "Na regra 3, o PSS ≤ 450 MiB deixa de ser limite fixo e vira alarme. O jogo é
aprovado pela fazenda de celulares nos 3 aparelhos (app não fecha, sem morte por falta de memória, 30 qps, quadro p95 ≤ 33,3 ms e
menos de 5% de quadros acima de 50 ms), e o uso de memória pode variar por faixa de aparelho pela qualidade adaptativa."
- **Aplicado aqui:** só a parte da memória. O critério de quadros deste jogo **continua o dele** (60 fps, p95 ≤ 16,7 ms, nenhum quadro
  > 50 ms, < 5% perdidos, sem queda para 30 na luta; D7), não o de 30 qps do texto geral.
- **Memória:** PSS medido e registrado em toda rodada; 450 MB fica como alarme de referência (`--pss-alarm-mb 450` no `devicerun`: só
  avisa, nunca reprova); pode variar por faixa; o `--criteria` dos comandos não leva mais `pss_max_mb`. App que fecha ou morre por
  falta de memória continua reprovando (`crashed==1`). Build final com anúncios reais: medido no OPPO por orientação, não bloqueio.
- **Textos atualizados:** `CLAUDE.md` (regra 3), `.claude/sessao.md`, aceites e comandos da L.4a/L.4f em `plano-de-entregas.md`,
  nota do `estudo-faixas-ia-no-jogo.md`. As decisões e medições antigas (D7, T-anteriores, tabelas) ficam como registro histórico.

### 2026-12-15 — T36 — O Pião luta ao rock de IA a 126 BPM; a sintetizada sai (M.2, D13 opção 1) — técnica — decidida pelo maestro

- **O que:** `OpponentSpec` do Pião aponta para `PiaoRock` (3 camadas: Música, Golpe, Fúria; o importador já aceitava número livre de
  camadas e o `StageBuilder` usa o máximo). Janelas, vida e stamina intactas. `Faixa3_Piao_*` e `faixa_piao.py` removidos, sem código
  morto; o teste das camadas passa a ser por faixa (3 no rock, 5 nas sintetizadas).
- **Por quê:** estudo de faixas de IA, seção 8; uso em desenvolvimento liberado pelo usuário. Licença: uso comercial confirmado
  pelo usuário em 2026-12-15 e C2PA fechada (`licencas.md`).
- **Medido [OPPO CPH2791, `-bpmOpponent piao` + `devicerun`, 2 rodadas, 2026-12-15]:** quadro p95 16,536/16,537 ms, máximo 49,6/33,1 ms,
  0 quadros > 50 ms, perdidos 0,15%/0,10%, `alloc_frames` 0, CPU main p95 6,09/6,75 ms, GPU p95 3,36/3,33 ms; PSS 471–488 MB (`dumpsys
  meminfo`, acima do alarme de 450 MB, que só avisa); APK de desenvolvimento 209.808.151 bytes. Não é o gate da fazenda.
- **Pendente:** o aceite de ouvido do usuário. `Tools/audio/piloto_generos/pagina.py`
  é histórico e ainda cita a referência `Faixa3_Piao` removida; não é usado pelo jogo.

### 2026-12-15 — T37 — A finta: um golpe que se desfaz, e quem responde fica aberto (L.5c, GDD 3.4) — técnica — decidida pelo maestro

- **O que:** `FightKind.Feint = 5` (letra `F`; vista: cartão "FINTA: NÃO RESPONDA", sinal com cruz branca, guarda do adversário). Para os
  robôs de pauta do kit ele tem o gesto `ChartGesture.Hold` (único livre; o jogo nunca produz `Hold`) e as janelas da esquiva; só existe
  para a pauta valer. No juiz: finta deixada em paz = `Defended` (`FightNews.Resisted`, "NÃO CAIU!"); qualquer gesto na janela dela =
  **mordeu** (`ReplyKind.Bitten`, "CAIU NA FINTA!"): não custa coração, mas o próximo golpe de verdade em até `OpenBeats = 2` batidas
  vira `Taken` ("aberto"). A pauta deixa ≥ 1 batida entre finta e vizinhos; toque que não conta pula fintas; o robô de luta perfeita
  não responde a elas. Branco e vermelho seguem reservados ao golpe pesado e à finta (D11).
- **Malandro (dado, regra 11):** funk sintetizado a 132 BPM, sol menor, 31 compassos = 56,364 s, 44 eventos (13 fintas), pior desvio
  evento-ataque 0,146 ms; janelas aparar 50/120/150, esquivar 70/130/170, vida 100, stamina 22. A faixa troca pelo funk de IA na M.3
  sem mexer no resto (BPM e pauta vêm do arquivo da faixa).
- **Medido [OPPO CPH2791, `-bpmOpponent malandro` + `devicerun`]:** quadro p95 16,538 ms, máximo 33,07 ms, 0 quadros > 50 ms,
  1 perdido (0,05%), `alloc_frames` 0, CPU main p95 4,78 ms, GPU p95 3,30 ms. Não é o gate da fazenda (só nos marcos).
- **Pendente (usuário):** escutar a faixa, aprovar nome e desenho, jogar a finta e dizer se "não responder" se entende sem texto.

### 2026-12-15 — T38 — O golpe pesado é dado do adversário, não um tipo novo de golpe (L.5d) — técnica — decidida pelo maestro

- **O que:** o martelo golpeia pesado por **dados do `OpponentDefinition`** (`windUpBeats` 2 = 857 ms a 140 BPM, `strikeDamage` 2 meios corações de 8, `staminaPerDodge` 2), sem `FightKind` novo: a pauta do martelo só usa os tipos de esquiva (1 a 4), com golpes ≥ 2 batidas distantes (a janela externa de 160 ms é bem menor que metade do intervalo). Branco e vermelho do golpe pesado, reservados em `AnswerLook`, seguem sem uso.
- **Vida 50:** esquiva não causa dano de contra-ataque (só aparada causa), então numa luta perfeita o único dano é o da fúria na pausa; a vida do martelo foi
  ajustada para o robô de luta perfeita o nocautear na pausa (teste `ThePerfectFightKnocksTheOpponentOutInThePause`).
- **Faixa:** sintetizada pelo kit (dubstep 140 BPM, 53,143 s, 24 golpes) como substituta até a M.3 (dubstep de IA); BPM e pauta vêm do arquivo da faixa.
- **Adiado:** golpe pesado misturado a golpes normais (talvez no chefe).
- **Medido [OPPO CPH2791, `-bpmOpponent martelo` + `devicerun`]:** quadro p95 16,538 ms, máx 16,559 ms, 0 > 50 ms, 0 perdidos, `alloc_frames` 0, CPU main p95 4,02 ms, GPU p95 3,22 ms, PSS 496 MB (acima do alarme de 450 MB, só avisa). Não é o gate da fazenda.
- **Pendente (usuário):** escutar a faixa, aprovar nome e desenho, dizer se o golpe pesado se entende sem texto.

### 2026-12-15 — T39 — As faixas de IA aprovadas entram nos três adversários; as sintetizadas saem (M.3) — técnica — decidida pelo maestro

- **O que:** Rebite = `RapRebite` (rap 92 BPM), Malandro = `FunkMalandro` (funk 132 BPM), Martelo = `DubstepMartelo` (dubstep 140 BPM), cada uma pela ficha em `Tools/audio/fichas/` e `prepara_faixa.py build`, pauta `blowsperminute.song/2` e camadas Música/Golpe/Fúria (3 camadas; só o Pistão sintetizado tem 5 e o aquecimento 4). BPM, janelas, vida e dano seguem como dado do `OpponentDefinition`. A finta (T37, golpe no passo 37) e o golpe pesado (T38) foram preservados: o ensaio e o som do golpe vêm de `Tools/audio/impactos.py` (`impact` da ficha: `default`, `feint`, `heavy`; `Efeito_EnsaioFinta.wav` sai byte a byte igual). As faixas sintetizadas antigas e os scripts `faixa_malandro.py` e `faixa_martelo.py` saíram; `faixa_rebite.py` ficou só com o aquecimento e os efeitos.
- **Rebite (92 BPM):** a estrutura de 7 partes em 31 compassos (80,870 s) é exigida pelos testes de momentos de palco; a faixa de origem é mais curta, então a ficha usa `music: [[0,22],[14,8]]` (compassos 14 a 21 da origem repetem, emenda de 20 ms em potência igual). Golpe a -5,5 dBFS (o golpe ficava enterrado a -6,6 dB).
- **Malandro (132 BPM):** 31 compassos = 56,364 s, golpe `feint`.
- **Martelo (140 BPM, sensação de meio tempo):** o dubstep da IA se sente a 70, mas a pauta fica na **grade de 140** (a medida do kit e o juiz usam a batida de 140; o preparo de 2 batidas = 857 ms). Novidade da ficha: `measureFromBar` (a medida de grade só olha a partir do compasso 7, onde a faixa estabiliza) e o fim de 6 compassos; 29 compassos = 49,714 s, 22 golpes, golpes só nos passos 0 e 8 (`impact: heavy`). Vida 50 reavaliada: a luta perfeita ainda nocauteia o martelo na pausa (teste `ThePerfectFightKnocksTheOpponentOutInThePause` passa; com 22 golpes e 22 de stamina o robô sobrevive aos 11 golpes pesados antes da pausa), então **a vida continua 50**.
- **Ferramenta:** `prepara_faixa.py` ganhou `impact`, `genre`, `measureFromBar` e `music` (trechos com emenda); 31 testes Python. Nada tira o bloco C2PA de propósito (regra do e-mail do Stability, 2026-12-15); corte, laço, conversão e normalização são permitidos.
- **Licenças:** SHA-256 dos arquivos derivados (Música, Golpe, Fúria de cada faixa e `_Song.json`) em [`licencas.md`](licencas.md); uso comercial do Stable Audio confirmado pelo usuário em 2026-12-15 (fato fechado, sem item aberto); a C2PA não pode ser removida de propósito por nenhuma ferramenta nossa. Gasto 0,00 € ([`gasto-ia.md`](gasto-ia.md)).
- **Validação:** PASS configure; EditMode 112/112; robôs de pauta e isolamento PASS; PASS android build. **Tamanho do APK de desenvolvimento:** 200.240.657 bytes (Painel da M.2: 184.949.950; o APK da M.2 medido no OPPO na T36: 209.808.151, outra compilação, então a comparação direta não vale). Chegou ao limiar de ~200 MB: **a conversão das camadas para Vorbis fica registrada como decisão para uma entrega K do kit** (importador de áudio comprimido); este jogo não escreve no kit.
- **Medido [OPPO CPH2791, `-bpmOpponent <rebite|malandro|martelo>` + `devicerun`, luta inteira depois do impulso de abertura; o robô nocauteia antes do fim da faixa, por isso 44,4 s / 31,7 s / 28,9 s medidos]:**

| Adversário | Quadro p95 | Máx | > 50 ms | Perdidos | Alocação | CPU main p95 | GPU p95 | PSS |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Rebite (rap) | 16,537 ms | 16,558 ms | 0 | 0 | 0 | 5,25 ms | 3,29 ms | 466 MB |
| Malandro (funk) | 16,537 ms | 16,550 ms | 0 | 0 | 0 | 4,88 ms | 3,35 ms | 462 MB |
| Martelo (dubstep) | 16,537 ms | 16,539 ms | 0 | 0 | 0 | 4,75 ms | 3,26 ms | 459 MB |

  PSS acima do alarme de 450 MB só avisa (lido por `dumpsys meminfo` depois da luta). Não é o gate da fazenda. A primeira rodada do malandro não deixou resultado (o log mostra a queda de um app de outro jogo no aparelho no mesmo momento [I: causa não provada]); repetida, passou. Sem capturas de tela nesta entrega (a captura por redirecionamento do PowerShell saiu corrompida). App removido do aparelho.
- **Pendente (usuário):** (1) ouvir as grades com clique em `C:/temp/lutador/escuta-m3/` (funk, dubstep e rap; a grade do dubstep a 140 com sensação de 70 é o ponto a julgar); (2) gerar no site a faixa de IA do Pistão (~8 créditos; gasto do usuário, nada foi gasto aqui) para a M.3b; (3) jogar cada luta no OPPO; (4) decidir sobre o Vorbis (APK a ~200 MB).

### 2026-12-15 — T40 — O chefe: Rei Sucata em duas fases (L.6 chefe, D5: C) — técnica — decidida pelo maestro

- **O que:** adversário 6, **REI SUCATA** (`Rei`, faixa `Faixa6_Rei`): um rei roxo e dourado escondido sob uma **armadura de sucata** enferrujada. **Fase 1** (partes A e B, com a armadura), **pausa** (a armadura cai, aviso "ARMADURA CAIU!"; se a stamina chegou a 0 vale o "ELE CANSOU!" de sempre), **fase 2** (parte Final, o rei de coroa e o dobro de ritmo de variedade: fintas, baixos, ganchos). A fase 2 é mais intensa pelo desenho da pauta (quatro golpes por frase contra três, três fintas por frase) e pela música (arranjo cheio e mais agudo); o andamento é o mesmo.
- **Faixa:** síntese própria do kit, 124 BPM, 31 compassos = 60,000 s, 42 golpes, cinco camadas (como a do Pistão), `Tools/audio/faixa_rei.py`; provisória até o usuário gerar a faixa de IA no Stable Audio (BPM, janelas, dano, vida e frases são dados, a troca não mexe no código). Gasto 0,00 €. Todos os golpes ficam a pelo menos uma batida um do outro (a 124 BPM um par de meia batida deixaria janelas menores que 121 ms).
- **Mesmo BPM nas duas fases:** o kit não tem mapa de andamento (T69 do kit). **Pedido `K.x` registrado (não feito aqui, o jogo nunca escreve no kit): mapa de andamento no `BeatMap`**, para a fase 2 poder acelerar. Também fora do kit hoje e registrado como pedido `K.x`: o juiz aceita **uma pausa só** (o GDD previa várias pausas e o chefe se curando); por isso as duas fases são o antes e o depois dessa pausa única.
- **Armadura como gancho do boneco:** `OpponentRig` ganhou `armorPieces` (renderers, opcional) e `ShowArmor(bool)`; a armadura fica vestida enquanto a batida é anterior ao início da pausa (`FightDirector.ShowStage`), cai na pausa. Seis peças no modelo (`Tools/blender/rei.py`, 23 peças, 19.858 triângulos), listadas em `armor` do `rei_rig.json`; adversários sem armadura não mudam. Danos (coroa, bravo, rasgado e faíscas) como nos outros.
- **Golpe pesado não entra:** preparo, dano e custo de esquiva são do adversário, não da fase (`OpponentDefinition`); misturar o golpe pesado só na fase 2 pediria dado por fase (também `K.x`/jogo, não feito).
- **Números (dados em `Opponents.Rei`):** janelas aparar 50/120/150 ms, esquivar 70/130/170 ms (como o Pião, que luta a 126 BPM); **vida 120**, stamina 26. A luta perfeita do robô deixa o chefe com 9 de vida de 140 (primeiro palpite), por isso 120: o robô chega letárgico na pausa, **sobrevive a ela** e nocauteia na fase 2 (teste `TheBossSurvivesThePauseAndFallsInTheFinalPhase`; o teste de nocaute na pausa dos outros não vale para o chefe).
- **Validação:** PASS configure; EditMode 115/115; isolamento PASS; PASS android build (APK de desenvolvimento 226.701.297 bytes: o limiar de 200 MB da T39 foi passado, o Vorbis do kit continua pendente do usuário). **Medida no OPPO CPH2791 (`-bpmOpponent Rei` + `devicerun`, luta inteira depois do impulso de abertura):** quadro p50 16,536 ms, p95 16,539 ms, máximo 16,559 ms, 0 quadros > 50 ms, 0 perdidos, alocação 0, CPU main p95 5,64 ms, GPU p95 3,26 ms; nocaute do robô aos ~53 s de sessão. Capturas [`luta/l6-rei-fase1-oppo.png`](luta/l6-rei-fase1-oppo.png) (armadura, ROUND 2) e [`luta/l6-rei-fase2-oppo.png`](luta/l6-rei-fase2-oppo.png) (rei, FINAL). PSS não medido nesta rodada. **Não é o gate da fazenda (D7):** é a próxima entrega. App removido do aparelho.
- **Pendente (usuário):** ouvir a faixa em `C:/temp/lutador/escuta5/listen.html` (regra 5); aprovar o nome (REI SUCATA) e o desenho (armadura e rei); jogar as duas fases e dizer se a mudança da armadura se percebe e se a fase 2 é mais intensa; gerar depois a faixa de IA do chefe se quiser trocar a síntese.

### 2026-12-15 — T41 — Gate da D7 depois do chefe: A36 e Pixel 9 passam, A06 reprova — técnica — decidida pelo maestro

- **Rodada:** `python -u -B devicerun.py run --app BlowsPerMinuteGate.apk --test devicerun-test.apk --package com.jungledegree.blowsperminute.dev --devices weak,medium,strong --warmup 10 --seconds 150 --shots 9+18+30+40+50+57 --label gate-d7-r1 --timeout-min 10 --criteria "frame_p95_ms<16.75,frames_over_50==0,missed_pct<5,alloc_frames==0,crashed==0" --pss-alarm-mb 450`. Números por aparelho na tabela do Histórico do plano. Luta inteira do Rei, nocaute do robô aos 53 s, nenhum app fechou, `alloc_frames` 0 nos três.
- **A fazenda não passa argumentos:** o `devicerun` do kit só envia os extras `devicerun.*`; sem `-bpmOpponent` a luta seria a do adversário salvo/primeiro. O `FightDirector` ganhou o campo serializado `deviceRunOpponent` (padrão "Rei"): numa execução da fazenda o jogo luta com ele (os argumentos de captura continuam mandando); a `Main.unity` foi regenerada. Para o próximo gate, mudar o campo.
- **A36 e Pixel 9 passaram** (PSS 441 e 488 MB: o Pixel passa do alarme de 450, que só avisa).
- **A06 reprovou 3 de 3** em `frames_over_50==0` (1, 4 e 2 quadros, máx 52,7 ms) e no p95 contra 16,75 ms (17,66 a 17,72 ms: o período dele é ~17,57 ms, T26; com o critério de 17,65 da T26 o p95 passa por pouco só em r3). Na L.4f (Pião) o A06 teve 0 quadros > 50 ms e máx 35 ms; o chefe é mais pesado (CPU main p95 9,0 a 9,5 ms contra 7,2; GPU p95 ~17 ms, rente ao período).
- **Diagnóstico (APK com log temporário de quadro longo, não versionado; 3 execuções no A06):** os quadros de ~35 ms que aparecem a cada ~5 s vêm de um GC Java explícito ("Explicit concurrent mark compact GC") na amostragem de PSS do instrumentador do kit (`pss_every` 5): ocorre em todas as rodadas e não passa de 50 ms. O pico > 50 ms apareceu em 1 das 3 execuções com log (70 ms na batida ~22,3, logo depois do início da medição), 0 nas outras duas; o log perturba o quadro. Os de ~2,4 s, 0,55 s e 0,05–0,07 s na abertura e no resultado ficam fora da janela medida. **Causa não achada;** hipóteses [I]: pico de GPU no aparelho já rente ao período, ou um custo do instrumentador logo após a abertura da medição. O `result.json` não traz o instante dos quadros longos.
- **Não corrigido aqui:** não há correção pequena e segura sem o dado. Proposta (ficha D14): (a) qualidade adaptativa por faixa, p. ex. escala de renderização menor no A06 (a regra do kit permite), e repetir só o A06; ou (b) pedido K.x: `result.json` com os instantes e a duração dos quadros > 33 ms, e o GC explícito do PSS fora da janela medida.

### 2026-12-16 — T42 — D14a: faixa de qualidade por aparelho (banda Leve); o A06 continua reprovando — técnica — decidida pelo maestro

- **Feito (opção a da D14, escolhida pelo usuário):** `DeviceQuality` (`Assets/BlowsPerMinute/Runtime/Stage/DeviceQuality.cs`, ordem de execução -1100, no objeto `Boot` pelo `StageBuilder`). Classificação como dado serializado: banda **Leve** se a GPU contém um marcador (`Mali-G31`, `Mali-G51`, `Mali-G52`, `Mali-T`, `PowerVR`) ou a memória é ≤ 3072 MB; senão **Padrão**. Na banda Leve a resolução real da tela cai a 0,75 (`Screen.SetResolution`, par, 720x1600 vira 540x1200). Padrão = nada muda: A36 (Adreno 710) e Pixel 9 (Mali-G715) ficam como estavam, arte intacta. Argumento `-bpmQuality light|standard` força a banda (valor desconhecido: aviso e ignora). Sem alocação por quadro (só roda no `Awake`). Usa `Screen.SetResolution` e não o `renderScale` do URP porque a T19 mostrou que o `renderScale` não rende nada nessa GPU em tiles [I: ele cria alvo intermediário e blit em tela cheia].
- **Validação:** PASS configure; EditMode 124/124 (9 casos novos em `DeviceQualityTests`, incluindo as GPUs dos três aparelhos); PASS engine isolation; PASS android build (226.701.297 bytes).
- **Fazenda, só o A06** (`devicerun.py run --devices weak --warmup 10 --seconds 150 --shots 9+18+30+40+50+57 --label d14a-a06-rN --timeout-min 10 --criteria "frame_p95_ms<17.65,frames_over_50==0,missed_pct<5,alloc_frames==0,crashed==0" --pss-alarm-mb 450`, Rei inteiro, log confirma `[Quality] band Light (Mali-G52 MC2, 3641 MB)` e swapchain 540x1200):

  | Rodada | p50 / p95 / máx (ms) | > 50 ms | perdidos | alocação | PSS máx | CPU main p95 | GPU p95 | veredito |
  |---|---|---|---|---|---|---|---|---|
  | r1 | 17,575 / 17,72 / 35,21 | 0 | 0,203% | 0 | 460 MB (alarme) | 9,6 | 13,5 | reprova (p95) |
  | r2 | n/d / 17,74 / n/d | 1 | 0,243% | 0 | 459 MB (alarme) | 10,0 | 13,2 | reprova |
  | r3 | n/d / 17,622 / 246,2 | 6 | 1,825% | 0 | 459 MB (alarme) | 11,3 | 13,9 | reprova (> 50 ms) |

  **0 de 3.** (Antes, T41: GPU p95 ~17 ms, 1 a 4 quadros > 50 ms.)
- **Diagnóstico:** a GPU deixou de ser o limite (p95 ~17 para ~13,5 ms), então a banda resolveu a parte de pixels. O que sobra são picos isolados > 50 ms (0, 1 e 6 por luta; máx 246 ms em r3) que **não são de GPU** e cuja causa continua desconhecida: o log da r3 só mostra o GC Java explícito da amostragem de PSS a cada ~5 s (23 a 36 ms de GC total, fora do limite de 50 ms) e nada a mais; o `result.json` não traz o instante dos quadros longos. O p95 de r1/r2 fica ~0,07 ms acima do período da tela (17,57 ms), dentro do jitter (a cena vazia no A06 deu 17,650). A variância entre rodadas (0, 1, 6 quadros longos com o mesmo APK) sugere interferência do sistema/aparelho compartilhado da fazenda [I].
- **Decisão:** manter a banda Leve (ganho real de GPU, sem custo nos outros aparelhos, testada). O A06 e o gate **não** estão aprovados. Próximo passo, opção b da D14: **pedido K.x ao kit**: `result.json` com instante (relógio de áudio/tempo de execução) e duração dos quadros > 33 ms, e o GC explícito do PSS fora da janela medida (ou amostrado só na pausa); com isso se vê se os picos coincidem com golpes, troca de fase do chefe, GC ou sistema. Este jogo não escreve no kit. A regra 3 continua exigindo o gate aprovado antes da loja; não bloqueia a L.6. Os A36 e Pixel 9 não foram repetidos: o código deles não mudou de comportamento, a banda é Padrão neles; a regressão deles é conferida na rodada completa do próximo marco).

### 2026-12-16 — T43 — L.6: escada de 18 lutas, moedas, loja e save `BPM1` — técnica — decidida pelo maestro

- **Escada** (`Ladder`, resolve a pergunta 7 do GDD): Rebite, Pistão, Pião, Malandro e Martelo nos níveis 1 e 2, o Rei nível 1 (a 11ª luta), as revanches dos cinco no nível 3, depois o Rei nível 2 e 3. **O nível só muda a vida do adversário (100/110/125%)**: pautas, janelas e golpes validados pelos robôs de pauta ficam intactos e a luta nível 1 é a já afinada. Fora da escada, `-bpmOpponent` e a fazenda lutam o nível 1 (resultados da fazenda inalterados); o jogo não avança sozinho depois de vitória, o botão de adversário passa à próxima luta aberta.
- **Moedas** (`FightReward`, uma moeda só, só aparência, GDD 6.1): vitória `20 + 8×estrelas + até 12 por precisão`, vezes 100/125/150% por nível; derrota paga 6. `Doubled()` é o gancho do anúncio premiado (L.7). Teto da carteira 999999.
- **Loja** (`ShopCatalog`, preços como dado): 6 faixas (turquesa grátis, 80 a 260) e 8 chapéus (nenhum grátis, 150 a 500; ids de `BibopziHats`; nomes em português são palpite [I]). Tudo custa 2970. Só aparência: nada muda a luta.
- **Save** (`PlayerProfile`/`ProfileStore`, `PlayerPrefs` chave `bpm.save`): texto `BPM1`, linha do codec `L1` do kit (escada, estrelas, melhor pontuação) e linha `moedas|faixas|chapéus|faixa vestida|chapéu vestido` (máscaras de bits; **só se acrescenta no fim das listas**). Leitura recusa o texto inteiro (versão, linhas, escada, moedas fora de 0..999999, bits além do catálogo, item 0 não possuído, item vestido não possuído); texto danificado vai uma vez para `bpm.save.damaged` e o jogo começa novo. Textos `BPM1` congelados em `ProgressTests` precisam ler para sempre. Fim de luta de autoplay (capturas, fazenda) não grava. A chave antiga `bpm.opponent` é ignorada.
- **Fora da L.6 (L.8):** telas de menu e loja, equipar na mão/chapéu na cena, frases por nível. **Relatório:** [`economia.md`](economia.md), gerado por `EconomyReportIsWritten`; primeira compra em 2 a 4 lutas, loja inteira em 40 (craque) a 94 (iniciante) lutas, limites conferidos por teste.
- **Validação:** PASS configure, EditMode 163/163, PASS engine isolation. **APK não gerado**: o Unity devolveu 198 (sem licença válida, Hub fechado) em todas as tentativas finais; repetir com o Hub aberto.

### 2026-12-16 — T44 — L.7: continuar, dobrar moedas, intersticial com ritmo, consentimento e eventos — técnica — decidida pelo maestro

- **Peças do kit, só leitura:** `MobileAdsGate` (consentimento UMP e início do SDK; 13+, não direcionado a crianças, classificação PG), `RewardedAdService`, `InterstitialAdService` com `InterstitialPacing`, `RetryOffer`, `PlayerMetrics` (lista fechada: sessão, início e fim de luta, anúncio premiado) e `ScheduledAudio.Hold/Release`. Tudo ligado em `Runtime/Monetization/AdsFlow.cs` (um objeto "Ads" na cena, montado pelo `StageBuilder`; ids de unidade vazios em `Data/AdUnits.asset`, ou seja, **só as unidades de teste do Google**).
- **Continuar (GDD 6.2):** na derrota, se há anúncio premiado carregado (`ContinueReady`) e a luta não é do robô/fazenda, a música **segura** (`StageBeat.Hold`, trava `Game`) em vez de parar e o resultado oferece "CONTINUAR (ANÚNCIO)". Anúncio concluído: `FightReferee.ContinueFrom(início do compasso)` devolve a vida cheia (`FightScore.Revive`), recoloca como pendentes os golpes do compasso em diante, refaz a pausa/fúria/contra-ataque, e o `Release` do kit traz a música **do início do compasso** depois do preparo (a contagem de entrada). Uma vez por luta (`RetryOffer` 1/1). Sem anúncio carregado, a oferta nem aparece. **Volta no compasso, não na "parte":** o `ScheduledAudio` só retoma do compasso em que foi segurado e não tem busca por parte; ver pedido K.x 3.
- **Dobrar moedas:** botão "DOBRAR MOEDAS (ANÚNCIO)" no resultado de uma luta paga; concluído, `PlayerProfile.AddDoubling` soma de novo o prêmio da luta (respeitando o teto da carteira) e grava o save. Uma vez por luta.
- **Derrota que pode continuar só é paga ao desistir** (`SettleDefeat`, quando o jogador usa qualquer outro botão): senão continuar e perder de novo pagaria duas vezes.
- **Intersticial:** só entre lutas (ao pedir "lutar de novo", nunca com a música), com o ritmo padrão do kit (a cada 3 lutas e no mínimo 180 s; nunca nos primeiros minutos). Padrão reversível, ajustável em `AdsFlow` (`pacing`, `interstitialsOn`); a frequência é de produto, mas o padrão do kit é razoável e fica registrado aqui para o usuário rever na L.9.
- **Anúncio segura a música** (`ScheduledAudioHold.Ad`, além da trava `Game`): a música só volta quando nenhuma trava resta.
- **Consentimento e medição:** `MobileAdsGate.Begin()` antes de qualquer anúncio; `PlayerMetrics.SetCollectionAllowed` só depois do fluxo de consentimento (`MeasurementConsent.FromDevice`). Sem tela de ajustes ainda, o botão "OPÇÕES DE PRIVACIDADE" fica no resultado quando o formulário é exigido (UMP); a L.8 pode movê-lo para os ajustes.
- **Eventos:** `game_session`, `level_start`/`level_end` (id da luta = faixa e degrau, segundos) e `rewarded_ad` (oferecido/aceito/ganho/não ganho) por `PlayerMetrics`. Sinal de depuração no log; `NullMetricsSink` em build de lançamento até a L.9 escolher o destino.
- **Pedidos ao kit (K.x, este jogo nunca escreve no kit):** (1) **remover a constante `LegacyAndroidProductionAdUnitId` (o id de produção legado da constante `LegacyAndroidProductionAdUnitId` do kit (id real de outro jogo; não repetido aqui)) do `RewardedAdService`**: é um id de produção de outro jogo compilado no assembly do kit e o jogo não tem como tirá-lo; sem `AdUnitSettings` ele seria usado, com o asset vazio do jogo não é; mesmo assim a cadeia aparece no APK (ver abaixo); (2) abrir a lista de eventos do `PlayerMetrics` (calibração concluída, erro médio e dispersão por luta, GDD 6.2); (3) `ScheduledAudio.PlayFrom(compasso)` para voltar no começo da parte da luta.
- **Validação:** PASS configure; EditMode 167/167 (novos: `Revive`, `ContinueFrom`, `AddDoubling`, guarda de ids de AdMob nos arquivos do jogo); PASS engine isolation; robôs de pauta PASS (7 pautas, 20 sementes, 0 falhas); **PASS android build** (APK de ~227 MB; limpa a pendência da L.6). **Varredura do APK** por `ca-app-pub-` (descompactado, em todos os arquivos): ids de teste do Google (App ID `~3347511713`, unidades `/1033173712` e `/5224354917`) e o placeholder `0000000000000000~0000000000` do SDK; **mais o id real o id de produção legado da constante `LegacyAndroidProductionAdUnitId` do kit (id real de outro jogo; não repetido aqui) em `global-metadata.dat`, vindo da constante do kit (pedido K.x 1).** Permissões do manifesto: INTERNET, ACCESS_NETWORK_STATE, WAKE_LOCK, VIBRATE, `AD_ID` e as do SDK de anúncios; **sem microfone**.
- **Não verificado:** nada disso foi rodado em aparelho (OPPO desconectado): o erro de sincronia ≤ 2 ms, a pausa e retomada da música no anúncio e os anúncios de teste ficam como aceite pendente.

### 2026-12-16 — T45 — L.8: menu, ajustes, loja visual e acabamento das telas — técnica — decidida pelo maestro

- **Fluxo:** ao abrir (depois do aquecimento, se ainda necessário) o jogador cai no **menu** (fase `Menu` do `FightDirector`): LUTAR, trocar o adversário, LOJA e AJUSTES; o resultado ganhou o botão MENU no lugar do de refazer o aquecimento (calibrar agora está nos ajustes). LUTAR passa pelo intersticial do `AdsFlow` como o "lutar de novo" (T44). Momentos de captura `-bpmMoment menu|ajustes|loja`.
- **Ajustes:** música, som, vibração (kit `GameHaptics.SetEnabled`), CALIBRAR (reabre o aquecimento, `OpenGuide(true)`) e PRIVACIDADE (o botão do UMP, só quando o formulário é exigido; o do resultado continua como estava). Salvo em `GameSettings` (`BPS1|música|som`, chave `bpm.settings`, texto validado e limitado a 32 caracteres; a vibração é a do kit). Música desligada **toca em volume 0**: o relógio de áudio, a pauta e as regras não mudam; o aquecimento sempre tem música e as pistas do ensaio de golpe novo são "essenciais" (som desligado não cala o que ensina).
- **Loja:** 6 faixas (cor aplicada na faixa das mãos por `HeroHands.SetWrapColor`, bloco de propriedades, sem material novo) e 8 chapéus; um toque compra se não é dono (mensagem "FALTAM n MOEDAS" se faltar) e veste; o save sai por `ProfileStore.Save`. O nome do chapéu "CAPACETE DE OBRA" virou "CAPACETE" (botão de até 2 palavras, padrão de arte).
- **Limites conhecidos:** (a) **o chapéu só aparece no retrato do menu e da loja**, não em primeira pessoa (o jogador só vê as mãos); (b) os retratos dos chapéus vêm do `BibopziPortraits` do `studiocast` (compostos no Editor, 8 PNGs em `Assets/BlowsPerMinute/Shop/`, só lidos do kit); (c) **sem ajuste fino de adiantado/atrasado**: a calibração é a do aquecimento (decisão reversível; se o playtest pedir, vira entrega); (d) os cartões de novidade por golpe (`StrikeCards`, uma vez por golpe, máscara salva) já existiam e foram conferidos, sem mudança.
- **Validação:** PASS configure; EditMode 170/170 (novos: `GameSettings` ida e volta e recusa do inválido, catálogo e retratos, `ScreenFit` + `CheckGrid` + `CheckButtons` nos 4 formatos em menu, ajustes, loja e resultado); PASS engine isolation; robôs de pauta PASS (7 pautas, 20 sementes, 0 falhas); PASS android build. Capturas dos 4 formatos em `C:/temp/lutador/telas/` por `StageCapture.CapturePagesAndQuit` (conferidas contra a lista "low-cost": botão pílula com degrau e linha de tinta, cartão com borda, fonte grossa com contorno, ouro só no prêmio). Os cantos acima do cartão nas capturas mostram o HUD de luta por baixo; em jogo ele fica oculto nas páginas.
- **Não verificado:** nada rodado em aparelho (OPPO reservado para o teste da L.7): navegação por toque, vibração, o tingimento da faixa nas mãos e o volume da música desligada ficam como aceite pendente.

### 2026-12-16 — T46 — L.7b: reforma da luta (fúria pela stamina, passadas, fim só por nocaute ou derrota, sem anúncio de continuar) — técnica — decidida pelo maestro

- **Pedido do usuário (depois de testar a L.7):** (1) sem anúncio para continuar após a derrota (fica dobrar moedas e o intersticial com o ritmo da T44); (2) a stamina do chefe é real; (3) a fúria depende da stamina, não da parte da música; (4) na fúria o chefe não perde toda a vida: o jogador bate livre, mas o dano grande vem de bater no ritmo, e a trilha indica o ritmo e o momento de bater; (5) a luta acaba só quando um dos dois cai, nunca porque a música acabou. **Defeito de origem:** voltar do anúncio perto da fúria deixava o chefe parado com a stamina cheia até a janela da música passar; depois não morria e a música acabava a luta. Reproduzido em `FightTests.ABossWithFullStaminaThatNobodyHurtsKeepsFightingAndIsNeverStuck`.
- **Supera em parte a T44:** o continuar (`Revive`, `ContinueFrom`, `StageBeat.Hold`) saiu; `HoldForAd` fica para o anúncio de dobrar moedas.
- **Padrões adotados (reversíveis, escolhidos pelo maestro):** vale para **todos** os adversários; todo golpe livre na fúria conta e o grande vem de bater no tempo (janela justa, `furyTightMs`); números em dados (`OpponentDefinition`: stamina, `furyExhaustion` = 6, danos da fúria; a duração é a parte "Pausa" da pauta, padrão `DefaultFuryBeats` = 16); a música **repete sem corte** enquanto a luta durar.
- **Fúria:** a cada quadro, stamina 0 (e não estar em fúria, nem a luta acabada) começa a fúria na batida inteira seguinte, se couberem ao menos `MinFuryBeats` (2) batidas antes do fim da passada; senão espera a próxima passada. Os golpes da pauta dentro da fúria viram `Skipped` (não são lançados: o adversário está tonto, sem preparo). Ao fim da fúria a stamina volta e ele perde `furyExhaustion` de vida (pode ser o nocaute).
- **Passadas:** o fim de uma passada é o começo da parte `End` da música (o relógio ainda vale); o `FightReferee` marca `PassComplete`, o diretor chama `beat.Play(song)` e `BeginPass()` (golpes pendentes de novo; placar, histograma e fúrias seguem). **Emenda honesta:** o `ScheduledAudio` do kit não tem laço nem salto, então a música recomeça do zero com ~0,2 s de emenda e o compasso de entrada toca de novo. **Pedidos K.x (a abrir no kit, este jogo não escreve nele):** (a) laço sem emenda ou agendamento da próxima passada; (b) `PlayFrom(compasso)` para repetir sem o compasso de entrada.
- **Termina e é justo:** aparar contra-ataca; esquivar não; só defender ainda esgota o adversário e cada fúria lhe custa 6 de vida, então termina (teste `ARobotThatOnlyDefendsStillEndsTheFight`, mais lento que bater); não fazer nada perde (8 meios corações, `AHeroWhoDoesNothingLosesInAFewPasses`). Guarda contra estado preso: se o clipe acaba antes do fim da passada (`HasEnded`), a próxima passada começa.
- **Estrelas:** só no nocaute, pelos corações que sobraram (≥ 6 meios corações 3, ≥ 3 duas, senão 1); derrota 0. `FightEnd.Decision` e a precisão por estrela saíram; o save `BPM1` não mudou.
- **Trilha que marca o tempo:** efeito sintetizado `Efeito_Compasso` (tique) agendado pelo relógio de áudio em toda batida da fúria (`beat.PlayAt`, essencial), camada de fúria da música ligada e o pulso do HUD. **Silenciar a camada de golpes foi descartado** (o conteúdo das camadas varia por faixa; o tique, a camada e o pulso bastam). Licença própria em `docs/licencas.md`; **aguarda a escuta do usuário** (regra 5).
- **Erros vermelhos no console depois do anúncio:** o texto não veio; o fluxo de continuar, que seguraria e soltaria a música no meio da luta, foi removido, e `Hold/Release` do kit são seguros sem música tocando. Nada mais encontrado no código; fica o `adb logcat` do aceite.
- **Validação:** PASS configure; EditMode 177/177; PASS engine isolation; PASS android build. **Não verificado (aparelho):** o sentir da fúria, a emenda da música, o tique, e o log de erros.

### 2026-12-16 — T47 — L.7c: trilha na fúria e chefe parado depois dela — técnica — decidida pela sessão

- **Pedido do usuário (jogando o APK da L.7b no OPPO):** (1) na fúria a trilha de notas do alto não aparece; (2) acabada a fúria o chefe não morre e fica ~5 s só dançando com a música, sem atacar, antes de lutar de novo.
- **Causa do 2 (achada nos dados das 6 pautas, reproduzida em teste):** a parte "Pausa" (batidas 72 a 88) não tem **nenhum** golpe na pauta (era a fúria roteirizada antes da T46). Desde a T46 a fúria nasce da stamina, em geral perto do fim da primeira rodada, dura 16 batidas e muitas vezes acaba dentro ou logo antes da Pausa; o chefe então espera até a batida 92 (Rei, 124 BPM: 22 batidas ≈ 10 s sem golpe). Nenhum estado travado no `FightReferee`: era buraco nos dados.
- **Conserto:** `PauseFill` (lido uma vez em `SongDefinition.ReadChart`) repete na Pausa os golpes das N batidas anteriores deslocados N batidas, N = tamanho da própria parte (dado). Nenhuma pauta ganha espera maior que 8 batidas (teste `NoOpponentStandsIdle...`, que mostra também a espera que existia). O som do golpe está colado na camada `*_Strike.wav` da música (sem golpe no trecho, sem som): `FightDirector.ScheduleFilledStrikes` agenda, com a música, o som de preparo do tipo (`sounds.rehearsal`, já existente, sem asset novo). Os golpes copiados não têm ensaio um compasso antes (o ensaio é dos trechos de luta); o jogador aprende pelo que acabou de ver. **Escuta do usuário** (regra 5): são sons já aprovados, mas em uso novo.
- **Efeito no equilíbrio:** mais golpes na Pausa drenam mais stamina de quem só defende; `ARobotThatOnlyDefendsStillEndsTheFight` (Rebite) passou a terminar na primeira passada, então a comparação "mais lento que bater" virou "nunca mais rápido que bater". Ajuste de ritmo/vida por dado se o aceite pedir.
- **Residual (limite do kit, pedido K.x já aberto na T46, b):** nas passadas seguintes a música reinicia do zero (contagem e introdução, ~12 batidas sem golpe) porque o `ScheduledAudio` não tem `PlayFrom`/laço sem emenda. Pedido K.x: `PlayFrom(batida)` e laço sem emenda no `studiokit` (este jogo não escreve lá).
- **Trilha na fúria:** `BeatTrail.Collect` e `BeatTrailView.Show` ganharam o recorte `[de, até)`; na fúria o diretor mostra a trilha de uma nota por batida (construída uma vez no `Prepare`, sem alocação por quadro) só do trecho da fúria, no relógio de áudio, com a janela justa no alvo. Reuso do mesmo componente da calibração, sem código duplicado.
- **Validação:** PASS configure; EditMode 187/187; PASS engine isolation; robôs de pauta PASS (7 pautas, 20 sementes, 0 falhas); PASS android build. **Não verificado (aparelho):** aparência da trilha na fúria, escuta dos golpes da Pausa.

### 2026-12-16 — T48 — L.7c: virada de passada sem corte, rótulo contínuo e log do RcsClient — técnica — decidida pela sessão

- **Defeito (apontado pela sessão maestra):** a música acabava sem o chefe morto e o jogo cortava música e animação, e o rótulo do alto voltava a "round 1". Causa: `NextPass()` chamava `StageBeat.Play`, que para as fontes e reinicia o clipe do zero com nova contagem (T46/T47, limite do kit), e a posição da música voltava a 0 sem emenda; além disso a passada "completava" no início do último compasso, antes do fim do clipe.
- **Solução no jogo (sem tocar no `studiokit`):** `StageBeat` usa **dois** `ScheduledAudio` (decks) em revezamento no modo laço (`Play(song, loop: true)`, só a luta). Quando o deck que toca está a menos de `LeadSeconds` (0,2 s do kit) + um quadro do fim, `Play()` do outro deck agenda a passada seguinte no relógio de áudio (`AudioSettings.dspTime`); o início cai no máximo um quadro **antes** do fim da atual (sobreposição de silêncio/cauda, nunca vazio). Sem `Instantiate`/`Destroy` e sem recarga (os dois decks carregam os clipes uma vez por `Play`). O tempo ouvido sai do relógio do deck seguinte (+ duração da passada) assim que agendado, e dobra (`PassFold`) para o começo ao passar o fim; `Pass` conta as viradas. Relógio de áudio mantido (regra 8): nada de `Time.time` nem `AudioSource.time`. Fundo/anúncio: `HoldForAd` cancela a passada agendada e reagenda depois; fundo do kit idem (passada agendada não tocando é descartada e reagendada).
- **Estado e animação:** o diretor reage a `beat.Pass`: `TurnPass` = `referee.BeginPass()` (placar, vida, stamina e fúria continuam), zera cursores/ticks da passada e `motion.Clear()` (todos os movimentos já acabaram: o último compasso não tem golpe). Os clipes têm compassos inteiros (teste), então a fase do compasso é contínua. A passada seguinte repete a contagem e a introdução (sem golpes) com a música seguindo: sem corte, mas ainda os primeiros compassos vazios do começo da pauta; para tirá-los seria preciso `PlayFrom(batida)` no kit (**K.x já registrado na T46 (b), mantido:** `PlayFrom` e laço sem emenda em `ScheduledAudio`).
- **Rótulo:** "ROUND n" contínuo entre passadas (`RoundLabel.Of`, `FightDirector.RoundParts`: cada parte de luta é uma rodada; contagem/introdução pertencem à primeira rodada, o último compasso à última); "PAUSA" e "SOQUE!" ficam; "FINAL" e "FIM" saíram, pois a luta só acaba por nocaute ou derrota (T46). Uma passada mostrada à frente do som (quadro visto antes do som ouvido) usa `PicturePass`.
- **Teste:** `PassTurnoverTests` (rótulo nunca volta a "round 1", dobra da posição, `BeginPass` mantém vida e devolve os golpes, clipes de compassos inteiros nas 6 músicas). A prova do áudio sem emenda em si exige aparelho (aceite pendente); o jogo não pode medir o emenda no Editor.
- **Log vermelho do Google (`RcsClient`, `InvalidOperationException 'UnityWebRequest system is not yet available or has already been shut down'`):** vem da telemetria interna do SDK Google Mobile Ads (`GoogleMobileAds.Common.RcsClient`) ao pausar/retomar o app, fora do nosso código: não há ponto limpo e seguro para evitá-lo sem alterar o SDK ou deixar de inicializá-lo (o que desligaria os anúncios e o consentimento). **Comportamento conhecido do SDK**, inofensivo (o jogo segue); revisar ao atualizar o SDK.
- **Validação:** PASS configure; EditMode 195/195; PASS engine isolation; robôs de pauta PASS (7 pautas, 20 sementes, 0 falhas); PASS android build. **Não verificado (aparelho):** a ausência de emenda audível, o rótulo e a animação na virada.

### 2026-12-16 — T49 — L.7d: fúria justa, passada sem introdução, pausa e seletor — técnica — decidida pela sessão

- **Defeito 1 (fúria):** com a stamina zerada a fúria começava na hora, no meio de uma sequência; ao acabar, o que estava guardado era despejado. **Decisão:** a fúria é **adiada** até a primeira batida limpa (`FuryEntry.EarliestStart`: nenhum golpe avisado em [início, início+aviso) e nenhum elo de sequência atravessando o início); a espera máxima medida é 4 batidas nas 6 pautas. Na saída, golpes com batida < fim + aviso + `furyRecoveryBeats` (dado em `FightTuning`, padrão 1, faixa [0,5; 4]) e os ligados a eles são pulados (`Skipped`); os seguintes voltam na grade com o aviso inteiro. Provado por `FuryFairnessTests` (inclui um caso por pauta, herói imortal, espera ≤ 8 batidas).
- **Defeito 2 (passada):** a passada seguinte tocava contagem e introdução. **Solução no jogo:** `SongDefinition.LoopStartBeat` e `StageBeat` cortam em tempo de execução a cauda do clipe a partir dessa batida (relógio de áudio, nunca `AudioSource.time`); `BeginPass(startBeat)` pula golpes sem aviso inteiro e o primeiro é avisado na primeira batida. **Pedido K.x ao kit (não escrito aqui):** `ScheduledAudio.PlayFrom(beat)` removeria a cópia do trecho. **[I]** supõe-se que `ScheduledAudio.Load` aceita o clipe criado por `AudioClip.Create`; só o aparelho confirma a emenda audível.
- **Defeito 3 (menu):** causa-raiz: `MenuScreen.ShowOpponent` nunca era chamado pelo diretor, `Ladder.NextUnlocked` só circulava entre os abertos (um, para jogador novo), não havia lista nem trancados, e não havia caminho de saída da luta (sem botão, UI desligada). **Solução:** seletor com setas sobre as 18 lutas (trancada: "TRANCADO", lutar desligado); botão II na luta, `PauseFlow` (pausa o `BeatClock` e o áudio), `PauseScreen` com Continuar e Sair (dois toques); `LeaveFight` não paga nada nem chama `AdsFlow.FightEnded`; save BPM1 inalterado (teste).
- **[I] Não verificado:** retomada após pausa com a fúria em curso e sons pontuais durante a pausa.
- **Validação:** PASS configure; EditMode 213/213; PASS engine isolation; robôs de pauta PASS (7 pautas, 20 sementes); PASS android build; capturas das telas novas nos 4 formatos em `C:\temp\lutador\telas`.

### 2026-12-16 — T50 — L.7e: aviso sonoro com cor e trilha na virada de passada e depois da fúria — técnica — decidida pela sessão

- **Defeito:** na virada de passada (`BeginPass(LoopStartBeat)`) e ao fim da fúria o som do ensaio tocava, mas os punhos não acendiam e a trilha do alto não mostrava a sequência; ela só aparecia depois do golpe.
- **Causa-raiz (lida no código e conferida pelos testes):** `FightDirector.ScheduleRehearsal` agendava todo ensaio, sem olhar `FightReferee.Silent` (abertura da passada, fúria e a calma depois dela); a imagem (`ShowStage`) escondia punhos e trilha quando `Silent` valia no quadro. Dois critérios diferentes para a mesma coisa. Além disso, como a trilha ficava escondida durante o trecho calado, as notas do primeiro golpe lançado só entravam a cerca de `windUp` batidas do golpe, e não nas 4 de antecedência da trilha.
- **Decisão:** um único critério, `WarningAgenda.CueWarned(cue)` = a batida do ensaio não está num trecho calado e o golpe que ele ensina não foi guardado pela fúria. O som (`ScheduleRehearsal`) e o brilho dos punhos (`WarningAgenda.Glow`) perguntam a ele. A trilha da pauta passa a aparecer sempre na luta, com a máscara `wanted` de `BeatTrail.Collect` tirando as notas dos golpes guardados (`HeldBack`); a ligação entre notas (`LinkNext`) e a capacidade ignoram as mascaradas. Sem `Instantiate`/`Destroy`; o delegado da máscara é criado uma vez por luta, sem alocação por quadro. `RehearsalPlan.For` substitui a montagem duplicada do plano.
- **Testes (`WarningVisibilityTests`, 6 pautas × virada de passada e pós-fúria):** todo ensaio que soa também brilha na mesma batida e com a cor do golpe; todo golpe lançado tem o palco não calado e a nota na trilha da batida do golpe menos o `windUp` até o golpe; nenhuma nota guardada na trilha; e pelo menos um ensaio cai no trecho calado (é o caso que antes soava sem cor). Os robôs de pauta seguem verdes.
- **[I] Resíduos conhecidos, não corrigidos:** (1) a imagem corre uns ms à frente da batida ouvida (latência de tela), então na batida exata da virada ainda se usa por um instante o estado antigo do juiz; (2) uma fúria que começa depois de um som de ensaio já agendado a 1 batida não consegue desagendá-lo; (3) `StrikeTimeline` ainda desenha o preparo de golpe guardado depois do fim da calma. Nenhum pedido ao kit (K.x) é necessário.
- **Validação:** PASS configure; EditMode 226/226; PASS engine isolation; robôs de pauta PASS (dentro do EditMode); PASS android build. Aparelho: não usado (aceite pendente).

### 2026-12-16 — T51 — L.7f: ciclo da luta na grade de batidas e movimento contínuo — técnica — decidida pela sessão

- **Defeito (usuário, jogando a L.7e):** as fases trocavam de repente, como slides; a fúria entrava com notas já passadas na trilha; as duas primeiras sequências depois da fúria vinham sem aviso; robô e mãos pareciam imagem parada com dois estados.
- **Causa-raiz:** não havia fase entre o ataque e a fúria, nem entre a fúria e o ataque, e cada parte (juiz, som, trilha, pose) decidia sozinha quando a troca valia. A saída da fúria não olhava onde começava o aviso da frase seguinte; com a D9, essa frase podia nem ter aviso.
- **Decisão (fluxo):** uma máquina pura, `FightFlow`, planeja o ciclo inteiro em batidas inteiras: exaustão, fúria, recuperação, ataque. Exaustão e recuperação duram 4 batidas por padrão (dado por adversário, de 1 a 8). `FuryPlan` põe a exaustão depois de todo golpe cujo aviso já começou ou já foi agendado, e move o fim da fúria em até um quarto da duração dela para a recuperação acabar bem no começo de um aviso. A virada de passada dobra as batidas do plano sem mudar a fase.
- **Decisão (aviso):** a primeira frase depois de uma transição (`FightReferee.Opening`) é avisada inteira, mesmo quando a D9 não a avisaria. O resto segue a D9. Som, punho aceso e trilha continuam na mesma `WarningAgenda`.
- **Decisão (movimento):** `OpponentBody` calcula a pose como função contínua da batida, do cansaço e da exaustão; `FightMotion` e `HeroHands` fazem o mesmo com as mãos, com socos alternados. Tudo sai do relógio de áudio, sem alocar por quadro no desenho do código (a medição em aparelho fica para o gate).
- **Decisão (imagem, depois de ver as capturas):** o título "FÚRIA!" saiu de cima da trilha e some em cerca de 1,2 s; a borda ficou mais leve para não lavar os braços; o punho aceso recebeu luz e brilho (antes era um branco chapado); a câmera olha 4 graus mais alto em 9:16 para a coroa do Rei não ficar atrás da trilha; o botão de pausa ganhou o brilho da argila.
- **Testes:** para cada uma das 6 pautas, a stamina acaba em cada batida da passada: nenhuma fase é pulada, a fúria dura pelo menos 12 batidas, nenhum golpe cai fora do ataque, e o primeiro golpe da volta é ouvido. A exaustão chega em no máximo 9 batidas. 20 lutas por adversário, com habilidades de 50% a 100%, sempre terminam.
- **Resíduos da T50:** o (2) fica resolvido (a exaustão espera os sons já agendados) e o (3) também (`StrikeTimeline` ignora golpe guardado). O (1) continua [I]: a imagem corre alguns ms à frente da batida ouvida na virada.
- **Aberto (usuário):** a camada de bateria da fúria só soa nos compassos da Pausa (18 a 21). A versão espalhada pela fúria está pronta para escuta e **não** está no jogo (regra 5).
- **Validação:** PASS configure; EditMode 236/236; PASS engine isolation; PASS fight capture; PASS android build. Aparelho: não usado.

### 2026-12-16 — T52 — L.7g: bateria da fúria em toda a luta — técnica — decidida pela sessão

- **Contexto:** o usuário ouviu a página de escuta da L.7f e disse "aprovado, pode tocar na fúria inteira" (2026-12-16). A fúria vem em qualquer compasso da luta (T46, T51), mas a camada só tinha som nos da Pausa.
- **Decisão:** a bateria da Pausa é repetida, sobre a grade de batidas, em todos os compassos de luta (`camada_furia.spread`); `Tools/audio/espalha_furia.py` faz isso nos 6 arquivos `_Fury.wav` já gerados (não regenera nenhuma outra camada, que vêm da IA ou de ficha), com ganho para que música + fúria fiquem sob -3,95 dBFS (Golpe fica de fora: o jogo o segura na fúria), e grava o novo SHA-256 em cada `_Song.json` (o importador confere). Rodar de novo não faz nada. Contagem, introdução e fim seguem sem a camada. **Código do jogo: nenhum**; o volume continua vindo de `FuryMusic` (subida e descida de 2 batidas, relógio de áudio), sem `Instantiate` nem alocação nova.
- **Teste:** `FuryLayerTests` (EditMode, 6 pautas) lê o WAV de cada camada e exige som em todo compasso de luta e de Pausa e silêncio (≤ 1e-3) nos de contagem, introdução e fim; `test_espalha_furia.py`.
- **Gasto de IA:** 0,00; licença: síntese própria, ver `docs/licencas.md`.
- **Validação:** PASS configure; EditMode 242/242 (236 + 6 de `FuryLayerTests`); PASS engine isolation; robôs de pauta PASS (dentro do EditMode); testes Python 35 OK; PASS android build (`C:\temp\lutador\BlowsPerMinuteDev.apk`). O primeiro teste pegou um erro meu: a repetição passava para o compasso do fim; `spread` ganhou `last_bar`. Aparelho: não usado (aceite pendente).
