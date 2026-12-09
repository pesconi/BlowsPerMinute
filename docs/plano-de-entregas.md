# Plano de entregas — BlowsPerMinute ("jogo lutador", nome provisório)

Origem: o plano do kit [`plano.md`](../../studiokit/docs/jogos/lutador/plano.md) (seção 6, fase 2) e o desenho
[`gdd.md`](../../studiokit/docs/jogos/lutador/gdd.md), com as três decisões do usuário de 2026-12-06 (P1–P3 em
[`decisoes.md`](decisoes.md#decididas)). A fase 0 (bancada de latência K.r0) e a fase 1 (peças genéricas K.r1–K.r4 no
kit e as mãos C.1 no elenco) foram feitas no `studiokit` e estão lá. Este arquivo guarda o estado do jogo; o plano do
kit não é atualizado por este repositório. Guia do estúdio para jogo novo, que manda na ordem abaixo:
[`jogo-novo.md`](../../studiokit/docs/jogo-novo.md). Uma entrega por sessão; cada entrega diz **em qual repositório
escreve** e nenhuma roda junto com outra sessão que escreva no mesmo repositório.

## Painel

- **Próxima entrega: L.4 — playtest e sensação** (ponto de decisão). Prompt no fim deste arquivo. Antes dela: o
  aceite no aparelho da L.4a (abaixo), que precisa do OPPO ligado no cabo.
- **Kit em uso:** `studiokit` 0.35.0 e `studiocast` 0.5.0 (pasta ao lado; a L.3 foi compilada com o kit em 9623b77). Nada do jogo espera entrega nova do kit.
- **Pedido ao kit, junto da próxima entrega K:** pôr os termos deste jogo na lista de isolamento do `TestProject` do
  kit (T1; a lista do jogo é `Assets/Editor/StudioKitIsolationTerms.txt`). Este repositório não escreve no kit.
- **Decisões pendentes do usuário:** D5 qual chefe (até a L.5) e D1 nome na loja e application ID definitivo
  ([`decisoes.md`](decisoes.md#pendentes)). Já decididas: D2 (direção de arte), D3 (Brasil e Portugal em foco, loja
  traduzida e aberta ao mundo), D4 (gate no OPPO com folga), D7 (gate enxuto na fazenda, só nos marcos); a D6 foi
  encerrada pela D7.
- **Aceite pendente da L.4a (aparelho):** o OPPO não estava no `adb` quando a entrega fechou (2026-12-09). Com ele no
  cabo: instalar `C:\temp\lutador\BlowsPerMinuteDev.apk` (refazer o APK se o código mudou), rodar a luta pelo robô
  (`-bpmAutoplay`) e conferir a vitória no logcat `[Fight]`, capturar os momentos `aparada`, `sinal-esquiva`, `cartao`,
  `dano` e `furia` e conferir contra a lista "low-cost", uma medida simples de 60 fps, e **deixar o app instalado** para
  o usuário jogar. A sessão da L.4 faz isto primeiro.
- **Aceite da L.3:** o usuário jogou 5 lutas no OPPO em 2026-12-09 (todas derrota, toques ~60 ms adiantados); o que
  ele sentiu virou a L.4a. A escuta da faixa 1 continua na página privada
  https://claude.ai/artifact/UQom4eLuTNf44TPj5MFrZG. Os números de cada luta saem por
  `adb shell run-as com.jungledegree.blowsperminute.dev cat files/lutas.csv`.
- **O que vai exigir o usuário:** escolher o chefe (D5, pode esperar a L.5); ligar o OPPO no cabo para o aceite
  da L.4a; jogar 10 lutas com a esposa e dizer se é divertido (L.4, ponto de parada); o gate da D7 na fazenda antes da
  L.5; ouvir cada faixa (L.5); D1 antes da loja; enviar ao Play Console e ao AdMob (L.9, sempre dele).
- **Aceites pendentes, não bloqueantes, vindos do kit:** confirmação da bancada no Mi 9T Pro (T68 do kit; se reprovar,
  volta como ficha antes da L.3); escuta da música de exemplo (K.r4, T72); olhar a prévia das mãos (C.1, T73).
- **Feitas:** ~~L.0~~ projeto Unity sobre o kit e o elenco (compila em lote; EditMode 4/4; isolamento PASS; cena vazia
  abre no OPPO), regras, este plano e o registro de decisões (2026-12-08). ~~L.1~~ ficha de arte: 14 imagens por script
  (Rebite, dois chefes, mãos enfaixadas, ringue), 3 fontes, 2 trechos de som na página de escuta; fichas D2 e D5 com
  segunda opinião (2026-12-08); D2 aprovada. ~~L.2~~ cena de palco: Rebite, mãos enfaixadas, ringue, plateia de 85
  Bibopzis e luzes pulsando com o relógio de áudio, HUD em Lilita One (2026-12-09); o gate 3× no OPPO passou com a
  folga da D4 só dentro do impulso de abertura; depois dele, o aceite de CPU da L.2 e da L.3 passou ao gate da D7
  (T14). ~~L.3~~ fatia jogável: a luta inteira contra o
  Rebite na faixa 1, aquecimento com calibração, resultado com histograma (2026-12-09). ~~L.4a~~ ajuste de sensação: imagem, som e juiz na mesma hora, esquiva tolerante, sinal de
  "toque" ou "deslize" no preparo, cartão de golpe novo, Rebite se quebrando e a fúria de tela inteira (2026-12-09;
  EditMode 44/44, robôs de pauta e isolamento PASS; aceite no aparelho pendente).
- **Pedido ao kit (K.x), junto da próxima entrega K:** o `scene-measure-run.sh` amostrar também depois do impulso de
  abertura do Android (espera ≥ 40 s) e dizer em que núcleos o Unity rodou; hoje a espera padrão de 8 s mede só o
  aparelho acelerado (T14).
- **Pedido ao kit, para a L.5:** mapa de andamento no `BeatMap` (o chefe acelera de parte em parte; hoje o kit tem um
  andamento por música, T69 do kit).
- **Ordem:** ~~L.0~~ → ~~L.1~~ ficha de arte → ~~L.2~~ cena de palco → ~~L.3~~ fatia jogável (a "primeira versão") → ~~L.4a~~
  ajuste de sensação → L.4 playtest
  (ponto de decisão) → L.5 adversários 2–5 e o chefe → L.6 progressão e economia → L.7 monetização e medição → L.8
  telas e acabamento → L.9 loja.
- **Pontos de parada barata:** depois da L.4 (cerca de 14 sessões gastas no projeto todo), se não for divertido.

---

## Entregas

### L.0 — Projeto e regras (feita em 2026-12-08)

- **Repositório:** este. **Sessões:** 1.
- **Escopo:** consumo do kit e do elenco pela pasta ao lado, lista de termos de isolamento, `CLAUDE.md`, plano de
  entregas do jogo, `decisoes.md`.
- **Aceite:** compila em lote; isolamento PASS; cena vazia abre no aparelho.
- **Feito:** projeto Unity 6000.6.7f1 na raiz (URP com um renderizador, Android ARM64 com IL2CPP, retrato, só o Input
  System, SDK mínimo 26, estatísticas de quadro ligadas para o gate), kit e elenco por `file:`, manifest enxuto (T2),
  assemblies `JungleDegree.BlowsPerMinute` (+ `.Editor`, `.Tests`), cena de entrada vazia, configuração e APK de
  desenvolvimento repetíveis em batchmode (`ProjectSetup.ConfigureAndQuit`, `AndroidSetup.BuildDevelopmentApkAndQuit`),
  App ID de exemplo público do Google para o SDK de anúncios do kit compilar (T3), lista de isolamento (T1),
  `CLAUDE.md`, este plano e o registro de decisões (P1–P3, T1–T3, D1–D4 pendentes). O perfil do maestro
  (`.claude/sessao.md`) foi escrito por esta entrega na pasta de notas e gravado pela sessão do maestro (a pasta
  `.claude` não aceita escrita de sessão filha).
- **Resultado:** configuração PASS (kit 0.35.0, elenco 0.4.0); EditMode 4/4 (identidade de desenvolvimento, retrato
  ARM64 IL2CPP, URP e cena, caminho do APK validado); isolamento do kit PASS com a lista do jogo; APK de
  desenvolvimento (46 MB) instalado no OPPO CPH2791, aberto pelo ícone (atividade em primeiro plano, céu padrão em
  retrato, sem exceção do jogo no logcat) e removido. A cena vazia não é versão do jogo e não foi mostrada ao usuário.

### L.1 — Ficha de arte (D2) (feita em 2026-12-08; D2 aprovada pelo usuário em 2026-12-08)

- **Repositório:** este (documento e prévias); nada no kit. **Sessões:** 1.
- **Escopo:** uma página (`docs/ficha-de-arte.md`) com imagens feitas por código do estúdio (sem IA externa), no
  padrão de [`padrao-de-arte.md`](../../studiokit/docs/padrao-de-arte.md) e
  [`guia-de-estilo-figurinha.md`](../../studiokit/docs/guia-de-estilo-figurinha.md):
  - **adversário 1 e o chefe** (conceitos por script): robôs capangas do Rei Sucata, peças rígidas, quina para vilões,
    frio e escuro com um acento quente, olhos que acendem no preparo; como o Rei Sucata entra no ringue (ele mesmo ou
    uma armadura; GDD 12.9) como opções;
  - **as mãos enfaixadas** do Bibopzi em primeira pessoa (as do `studiocast` 0.4.0, `CastOrder.HandsFolder`, com a
    receita das faixas no jogo) em guarda, esquiva e aparada;
  - **paleta e luz do ringue** (cordas, lona, luzes que pulsam, plateia de Bibopzis);
  - **fonte** (licença livre registrada), **tom do som** (2 trechos na página de escuta do kit, feitos por
    `synth.song`) e **público 13+** (sem cara de infantil na loja).
- **Aceite:** o usuário aprova no celular (ficha D2 pelo `~/.claude/skills/maestro/decisao.md`, imagens numa página
  privada); a resposta é registrada em `decisoes.md`. Nenhuma prévia mostrada tem item da lista "low-cost".
- **Exige o usuário:** decidir a D2 e ouvir os 2 trechos.
- **Feito:** [`ficha-de-arte.md`](ficha-de-arte.md) com as imagens em [`ficha-de-arte/`](ficha-de-arte/) (WebP sem
  perda) e os scripts que as refazem: [`Tools/arte/ficha_arte.py`](../Tools/arte/ficha_arte.py) (Blender 5.3; materiais
  e primitivas do `studiocast`, malhas das mãos e da multidão do elenco, atlas de rostos) e
  [`Tools/audio/trechos_ficha.py`](../Tools/audio/trechos_ficha.py) (`synth.song` do kit). Adversário 1 "Rebite" em
  guarda, preparo e silhueta; chefe A (o próprio Rei Sucata) e B (a armadura) de 3/4, em silhueta e na vista do jogo;
  mãos em guarda, preparo do adversário, esquiva e aparada, com a receita das faixas na cor da pintura (GDD 7.1); o
  ringue com holofotes que pulsam e a plateia de Bibopzis com rosto; paleta; 3 fontes OFL (Lilita One recomendada);
  2 trechos (96 e 144 BPM); público 13+. Fichas D2 (direção, sem o chefe) e D5 (qual chefe, até a L.5) em
  [`decisoes.md`](decisoes.md#pendentes); técnica T4. Página privada: https://claude.ai/artifact/PGAwbaGW1qyJ1kJiX2zEkz.
- **Resultado:** os 2 trechos passam no `song_check` do kit (22,500 s e 21,667 s em compassos exatos; ataques a no
  máximo 0,091 ms da grade; golpes a 0,011 ms do seu ataque) e saem com os mesmos bytes em duas rodadas; as 14 imagens
  conferidas contra a lista "low-cost" (o que falhou foi corrigido antes de mostrar: plateia sem rosto e depois fofa,
  sombra das faixas em lascas, faixa sem a pintura). Segunda opinião (fable): separar o chefe numa ficha própria e
  vê-lo na vista do jogo, feito. Ninguém na sessão ouviu os trechos; o aceite (D2) é do usuário.

### L.2 — Cena de palco (feita em 2026-12-09)

- **Repositório:** este. **Sessões:** 2. **Depende de:** L.1 aprovada; D4 decidida antes do gate.
- **Escopo:** mãos, adversário 1 a pulsar na batida, ringue, plateia, luz, HUD parado. Sem jogo.
- **Aceite:** capturas nos enquadramentos fixos; lista "o que é low-cost" sem nenhuma falta; gate 3× a 60 fps.
- **Feito:** modelos por script na fábrica do kit ([`Tools/blender/rebite.py`](../Tools/blender/rebite.py),
  [`palco.py`](../Tools/blender/palco.py), [`pecas.py`](../Tools/blender/pecas.py); dados em `Tools/blender/out`, com
  o rig do Rebite em JSON e as poses guarda, preparo e golpe), `OpponentDefinition` do Rebite, shader das faixas
  (`BlowsPerMinute/WrappedHands`), scripts do palco (`Runtime/Stage`: batida pelo `BeatClock`, rig rígido, mãos, luzes,
  plateia, ensaio e momentos fixos por `-bpmMoment`), a cena montada pelo Editor na configuração (`StageBuilder`,
  `StageArt`, `StageHud`), capturas do Editor (`StageCapture`), música das três camadas do primeiro trecho da D2
  ([`Tools/audio/musica_palco.py`](../Tools/audio/musica_palco.py)), Lilita One com o `OFL.txt` e o registro
  [`licencas.md`](licencas.md), "rebite" na lista de isolamento. Decisões T5–T9.
- **Resultado:** EditMode 20/20; isolamento PASS; capturas no OPPO dos cinco enquadramentos em
  [`palco/`](palco/) conferidas contra a lista "low-cost" (o que falhou foi corrigido antes: normais exportadas todas
  para cima, cores lavadas em Gamma, enquadramento cortado no 19,5:9). Gate 3× no OPPO CPH2791 (Vulkan), cena ao vivo
  com a música, 20 s por rodada (`Tools~/scene-measure-run.sh L2-palco-runN com.jungledegree.blowsperminute.dev 20 8
  Stage` do kit):

  | Rodada | fps médio | quadro p95 | perdidos | CPU principal p95 | GPU p95 | PSS | alocação |
  |---|---|---|---|---|---|---|---|
  | 1 | 62,5 | 16 ms | 0 | 1,8–1,9 ms | 2,4 ms | 352 MB | 4 KB em 1 quadro por janela de 303, gc+=0 |
  | 2 | 62,5 | 16 ms | 0 | 1,6–1,7 ms | 2,4 ms | 357 MB | idem |
  | 3 | 62,5 | 16 ms | 0 | 1,6 ms | 2,4 ms | 359 MB | idem |

  Dentro da folga da D4 (≤ 2,75 ms), 60 fps firmes, sem queda para 30. A primeira medida, com MSAA 4×, deu GPU p95 8,9
  ms e PSS 447–450 MB; a bisseção achou o MSAA e ele saiu (T9). A alocação é a linha do medidor, uma vez por janela,
  não por quadro. O app foi removido do OPPO no fim. **Fica para o Mi 9T Pro** (D4): o mesmo gate, e olhar se as
  cordas serrilham sem MSAA.

### L.3 — Fatia jogável (a "primeira versão")

- **Repositório:** este. **Sessões:** 2 a 3. **Depende de:** L.2; a confirmação do Mi 9T Pro (T68 do kit), se tiver
  reprovado algum limite, volta antes como ficha.
- **Escopo:** uma luta do começo ao fim: faixa 1, pauta, preparo e aviso, esquiva, aparada, contra-ataque, letargia,
  vida, tela de resultado, aquecimento/calibração na primeira abertura.
- **Aceite:** o usuário joga no Mi 9T Pro (ou no aparelho da D4); depois de calibrar, a média dos erros dele fica
  dentro de ±15 ms e o espalhamento ≤ 40 ms (lido do histograma); gate 3× a 60 fps sem alocação por quadro; nenhuma
  falta de low-cost.
- **Feito (2026-12-09):** a faixa 1 inteira e o aquecimento por síntese (`Tools/audio/faixa_rebite.py`: 4 camadas
  cada, 9 efeitos; pauta do mesmo `synth.song`, sha256 conferido no `SongImport`; T11); a luta em classes puras
  (`FightReferee`, `FightScore`, `StrikeTimeline`, `FightMotion`) e um `FightDirector` (T10); o Rebite prepara (olhos
  amarelos, vapor) uma batida antes e golpeia na batida, reto ou gancho; tocar apara, deslizar esquiva, julgados pela
  hora do toque; contra-ataque na batida seguinte, letargia na pausa ("SOQUE!", fúria), corações, vida e stamina no
  HUD, tremor, borda vermelha e vibração ao levar; nocaute, decisão por pontos e derrota; tela de resultado com
  estrelas, contagens, erro médio, espalhamento e histograma de 21 barras; aquecimento no saco de pancada
  (`Tools/blender/saco.py`) com a calibração do kit na primeira abertura e de novo pelo botão do resultado; perfil de
  latência em PlayerPrefs e registro `lutas.csv` (T12); robô automático e momentos de captura só no build de
  desenvolvimento (T13); poses novas do Rebite (gancho dos dois lados, atordoado) e das mãos (soco, recuo).
- **Resultado:** configuração PASS; EditMode 35/35; robôs de pauta do kit PASS nas 2 pautas (`charts.csv`: o perfeito
  acerta tudo, o típico 95,9%); isolamento PASS. Luta do robô no OPPO: nocaute na pausa, 3 estrelas, 43 defesas
  perfeitas, 29 contra-ataques, 11 de fúria, 54 erros medidos todos 0 ms. Capturas no OPPO em [`luta/`](luta/)
  (guarda, preparo, aparada, contra, esquiva, golpe, letargia, resultado, aquecimento) conferidas contra a lista
  "low-cost"; corrigidos antes: soco que saía da tela, saco cobrindo o contador, texto do contra apagado na captura.
  Gate 3× no OPPO CPH2791 (Vulkan), luta inteira com o robô
  (`SCENE_EXTRA="-e unity -bpmAutoplay" Tools~/scene-measure-run.sh L3-luta-runN com.jungledegree.blowsperminute.dev
  40 10 Fight` do kit, janelas 9–10, depois do impulso; e `L3-impulso-runN ... 20 8 Fight`, janelas 4–5, com o
  impulso, como na L.2):

  | Rodada | fps médio | quadro p95 | perdidos | CPU principal p95 (com impulso / depois) | GPU p95 (idem) | PSS | alocação |
  |---|---|---|---|---|---|---|---|
  | 1 | 62,4–62,5 | 16 ms | 0 | 1,8 / 4,9–5,2 ms | 2,4 / 2,6 ms | 366–374 MB | 4–15 KB em 1–2 quadros por janela de 303, gc+=0 |
  | 2 | 62,5 | 16 ms | 0 | 1,9–2,0 / 4,8–5,3 ms | 2,4 / 2,6 ms | 369–371 MB | idem |
  | 3 | 62,4–62,5 | 16 ms | 0 | 2,1–2,2 / 4,8 ms | 2,4 / 2,6 ms | 368–377 MB | idem |

  60 fps firmes, nenhum quadro perdido, sem queda para 30, sem alocação por quadro (a linha do medidor é por janela).
  **CPU:** dentro da folga da D4 enquanto o Android mantém o impulso de abertura; depois dele (≈ 35 s) o jogo vai para
  os núcleos pequenos e a CPU principal p95 fica em 4,8–5,3 ms (linha de base para alarme de regressão), acima de 2,75 e abaixo do teto de 5,5 da P2 — a mesma
  coisa acontece com a cena da L.2 parada (T14). Como ler isso é a ficha **D6**. A tela de resultado (fora da luta)
  dava GPU p95 5,4 ms; agora a câmera só limpa o fundo atrás do cartão e fica em 4,1 ms (o resto é o próprio cartão;
  rever na L.8). **Fica para o usuário:** jogar, o histograma, a escuta e a D6; **fica para o Mi 9T Pro** (D4): o
  mesmo gate.

### L.4a — Ajuste de sensação (primeira parte da L.4)

- **Repositório:** este. **Sessões:** 1. **Depende de:** L.3. **Não é marco da D7:** sem gate na fazenda; basta uma
  medida simples de 60 fps no OPPO.
- **Origem:** o primeiro playtest do usuário no OPPO (2026-12-09, 5 lutas, todas derrota por 8 golpes levados, 0 a 3
  defesas, todas aparadas; erros −47 a −76 ms com espalhamento de 7 a 12 ms, latência calibrada 103 ms no alto-falante).
  Disse: guiou-se pela música, pelo chefe e pela torcida; viu a esquiva e levou dano mesmo assim; não sabia quando aparar
  e quando esquivar; perguntou se atacar é no ritmo ou sem parar; gostou muito do estilo; quer o chefe se quebrando
  conforme perde vida (com raiva, não mais fraco) e um sinal claro na tela quando a stamina dele acaba.
- **Escopo, nesta ordem:** (1) sincronia: achar a causa do erro de ~−60 ms; imagem, som e julgamento concordando para
  quem se guia pelo som e pela imagem; teste EditMode e robô; causa no registro de decisões; o que faltar no kit vira
  pedido `K.x`; (2) gestos que não contam: por que as esquivas não valeram, e a direção óbvia na tela ou a regra mais
  tolerante; (3) a imagem segue o julgamento: esquiva e aparada só aparecem com acerto do juiz; (4) golpe legível: sinal
  no preparo dizendo "aparar" ou "esquivar e para onde", cartão de cada golpe novo na primeira vez, e o aviso de que o
  contra-ataque é automático e que bater em toda batida é só na fúria; (5) o Rebite se quebrando em estágios de dano
  pela vida (placas soltas, faíscas, olhos de raiva), peças rígidas, como dado no `OpponentDefinition`, sem ficar mais
  fraco; (6) fúria: efeito de tela inteira quando a stamina zera (borda pulsando na batida, "FÚRIA!", plateia, "toque em
  toda batida"), tudo pré-alocado; (7) janelas e antecedência só depois do item 1, com os robôs de pauta do kit passando.
- **Fora:** BPM pelo desempenho, camadas de música pelo desempenho, outros adversários.
- **Aceite:** EditMode e robôs de pauta passando, isolamento PASS; o robô vencendo no OPPO; capturas no OPPO dos sinais
  novos (aparar, esquivar com direção, cartão de golpe novo, chefe danificado, fúria) conferidas contra a lista
  "low-cost"; 60 fps no OPPO (uma medida simples); o APK instalado no OPPO para o usuário jogar de novo.
- **Feito (2026-12-09, duas sessões; a primeira foi pausada pelo limite do plano e a segunda conferiu e fechou):**
  (1) `FightSync`: as regras no relógio do que se ouve agora, a imagem 40 ms à frente (o que se ouve quando o quadro
  chega ao vidro), e os toques de cada luta recentram a latência (T15, com a causa do erro); (2) `AnswerRules` no
  `OpponentDefinition`: gancho esquivado para qualquer lado, deslize julgado 40 ms depois do toque (T16); (3) as mãos
  só aparam ou esquivam quando o juiz aceitou (T17); (4) sinal no preparo ("TOQUE!"/"DESLIZE!" com seta), cartões de
  golpe novo (`StrikeCards`, salvos em `bpm.cards`), "O contra-ataque sai sozinho" no cartão e "TOQUE EM TODA BATIDA!" só
  na fúria; (5) três estágios de dano do Rebite por fração de vida (`damageStages`; peças novas no `rebite.py`); (6)
  fúria de tela inteira, pré-alocada; (7) janelas 50/100/160 ms (aparada) e 70/150/200 ms (esquiva), preparo em 1
  batida. O `lutas.csv` ganhou as colunas `answers` e `recentreMs`. Quatro momentos de captura novos (`cartao`,
  `sinal-esquiva`, `dano`, `furia`).
- **Resultado:** PASS configure; EditMode 44/44 (9 testes novos em `FeelTests`); isolamento PASS; robôs de pauta do
  kit PASS; APK de desenvolvimento compilado. **Não feito:** nada foi rodado no aparelho (o OPPO não estava no `adb`):
  robô vencendo, capturas, 60 fps e a instalação ficam como aceite pendente no Painel. Os 40 ms de atraso de tela da
  T15 vieram da primeira sessão e não foram medidos de novo.

### L.4 — Playtest e sensação (ponto de decisão)

- **Repositório:** este. **Sessões:** 1.
- **Escopo:** acertar janelas, antecedência do preparo, força da vibração, peso do contra-ataque.
- **Aceite:** o usuário e a esposa jogam 10 lutas cada e dizem se é divertido. **Se não for, para-se aqui**, com 1
  luta feita, antes de produzir os outros adversários.

### L.5 — Adversários 2 a 5 e o chefe

- **Repositório:** este. **Sessões:** 4 a 5 (uma por adversário: modelo, rostos, faixa, frases).
- **Aceite de cada:** silhueta reconhecível a 1 cm; faixa aprovada na escuta; robôs de pauta dentro da faixa de
  vitória; gate.

### L.6 — Progressão e economia

- **Repositório:** este. **Sessões:** 1 a 2.
- **Escopo:** escada de 18 lutas, estrelas, moedas, loja de faixas e chapéus, save.
- **Aceite:** save validado e teste de compatibilidade; relatório de economia (lutas até cada compra).

### L.7 — Monetização e medição

- **Repositório:** este. **Sessões:** 1.
- **Escopo:** continuar, dobrar, intersticial com ritmo, consentimento, eventos.
- **Aceite:** com ids de teste do Google no aparelho: derrota → anúncio → volta na parte certa, em sincronia (erro
  ≤ 2 ms); a música pausa e retoma no anúncio; nenhum id real em APK.

### L.8 — Telas e acabamento

- **Repositório:** este. **Sessões:** 1 a 2.
- **Escopo:** menu, ajustes (som, música, vibração, calibração), cartões de novidade por golpe novo.
- **Aceite:** `ScreenFit` nos 4 formatos e a grade; capturas ao usuário.

### L.9 — Loja

- **Repositório:** este. **Sessões:** 1 a 2. **Depende de:** D1 e D3.
- **Escopo:** ficha, gráficos, política de privacidade, segurança dos dados, declarações, classificação, AAB assinado
  (`Tools~/store` do kit).
- **Aceite:** conferências da loja PASS; passo a passo do Console entregue. **O envio ao Play Console e ao AdMob é
  sempre do usuário.**

---

## Histórico

- 2026-12-08 — L.0 feita: projeto Unity sobre o kit 0.35.0 e o elenco 0.4.0, regras, plano e decisões; cena vazia
  abre no OPPO.
- 2026-12-08 — L.1 feita: ficha de arte (14 imagens por script, 3 fontes, 2 trechos de som), fichas D2 e D5 ao
  usuário, página privada de prévia; a L.2 espera a D2.
- 2026-12-09 — L.3 feita: luta inteira contra o Rebite na faixa 1, aquecimento com calibração, resultado com
  histograma; gate a 60 fps firmes, CPU acima da folga da D4 depois do impulso de abertura (ficha D6); APK deixado no
  OPPO para o usuário jogar.
- 2026-12-09 — L.4a feita no código: sincronia (T15), esquiva tolerante (T16), golpe legível, dano e fúria (T17);
  testes, robôs de pauta e isolamento passando; aceite no OPPO pendente (aparelho fora do `adb`).
- 2026-12-09 — L.2 feita: cena de palco com o Rebite, as mãos enfaixadas, o ringue, a plateia e o HUD; gate 3× no
  OPPO com a folga da D4 (GPU p95 2,4 ms, PSS ≤ 359 MB) depois de tirar o MSAA (T9).

---

## Prompt da próxima sessão

Faça a entrega **L.4 — Playtest e sensação** deste repositório (`docs/plano-de-entregas.md`, entrega L.4). Leia antes o
`CLAUDE.md`, o Painel deste plano e `docs/decisoes.md` (D7, T10–T17: a luta é `FightDirector` sobre classes puras em
`Runtime/Fight`, o ajuste fica no `OpponentDefinition` do Rebite e na pauta, os robôs de pauta do kit conferem).
**Primeiro, o aceite no aparelho que a L.4a deixou** (Painel, "Aceite pendente da L.4a"): com o OPPO no `adb`, refazer
e instalar o APK, o robô vencendo (`-bpmAutoplay`), as capturas dos momentos `aparada`, `sinal-esquiva`, `cartao`,
`dano` e `furia` conferidas contra a lista "low-cost", uma medida simples de 60 fps; se o OPPO não estiver no cabo,
encerre com ACEITE PENDENTE pedindo isso ao usuário. Depois, o playtest: deixar o APK no OPPO para o usuário e a esposa
jogarem 10 lutas cada; com o que eles disserem e o `lutas.csv` (colunas `answers` e `recentreMs`: se os toques ainda
saem deslocados, rever os 40 ms de tela da T15), acertar janelas, antecedência do preparo, força da vibração e peso do
contra-ataque. Antes de rodar o Unity, confira `git -C ../studiokit status --short`. Aceite: eles dizem se é divertido;
se não for, para-se aqui. Não escreva no `studiokit`; o que faltar no kit vira pedido `K.x` no Painel.
