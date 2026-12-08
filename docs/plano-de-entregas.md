# Plano de entregas — BlowsPerMinute ("jogo lutador", nome provisório)

Origem: o plano do kit [`plano.md`](../../studiokit/docs/jogos/lutador/plano.md) (seção 6, fase 2) e o desenho
[`gdd.md`](../../studiokit/docs/jogos/lutador/gdd.md), com as três decisões do usuário de 2026-12-06 (P1–P3 em
[`decisoes.md`](decisoes.md#decididas)). A fase 0 (bancada de latência K.r0) e a fase 1 (peças genéricas K.r1–K.r4 no
kit e as mãos C.1 no elenco) foram feitas no `studiokit` e estão lá. Este arquivo guarda o estado do jogo; o plano do
kit não é atualizado por este repositório. Guia do estúdio para jogo novo, que manda na ordem abaixo:
[`jogo-novo.md`](../../studiokit/docs/jogo-novo.md). Uma entrega por sessão; cada entrega diz **em qual repositório
escreve** e nenhuma roda junto com outra sessão que escreva no mesmo repositório.

## Painel

- **Próxima entrega: L.2 — cena de palco**, que **depende da aprovação da D2** (ficha de arte, esperando o usuário) e,
  para o aceite de desempenho (gate 3×), da **D4** (aparelho do gate). Prompt no fim deste arquivo.
- **Kit em uso:** `studiokit` 0.35.0 e `studiocast` 0.4.0 (pasta ao lado). Nada do jogo espera entrega nova do kit.
- **Pedido ao kit, junto da próxima entrega K:** pôr os termos deste jogo na lista de isolamento do `TestProject` do
  kit (T1; a lista do jogo é `Assets/Editor/StudioKitIsolationTerms.txt`). Este repositório não escreve no kit.
- **Decisões pendentes do usuário:** **D2 ficha de arte (bloqueia a L.2; ficha pronta, página de prévia
  https://claude.ai/artifact/PGAwbaGW1qyJ1kJiX2zEkz)**, D4 aparelho do gate enquanto o Mi 9T Pro não volta (antes do
  gate da L.2), D5 qual chefe (até a L.5), D1 nome na loja e application ID definitivo, D3 mercado e idioma
  ([`decisoes.md`](decisoes.md#pendentes)).
- **O que vai exigir o usuário:** aprovar a ficha de arte (D2) pelas imagens e ouvir os 2 trechos de som, e escolher o
  chefe (D5, pode esperar a L.5); D4 antes do gate da L.2; jogar no aparelho (L.3); jogar 10 lutas com a esposa e dizer se é divertido (L.4, ponto de parada);
  ouvir cada faixa (L.5); D1 e D3 antes da loja; enviar ao Play Console e ao AdMob (L.9, sempre dele).
- **Aceites pendentes, não bloqueantes, vindos do kit:** confirmação da bancada no Mi 9T Pro (T68 do kit; se reprovar,
  volta como ficha antes da L.3); escuta da música de exemplo (K.r4, T72); olhar a prévia das mãos (C.1, T73).
- **Feitas:** ~~L.0~~ projeto Unity sobre o kit e o elenco (compila em lote; EditMode 4/4; isolamento PASS; cena vazia
  abre no OPPO), regras, este plano e o registro de decisões (2026-12-08). ~~L.1~~ ficha de arte: 14 imagens por script
  (Rebite, dois chefes, mãos enfaixadas, ringue), 3 fontes, 2 trechos de som na página de escuta; fichas D2 e D5 com
  segunda opinião (2026-12-08).
- **Pedido ao kit, para a L.5:** mapa de andamento no `BeatMap` (o chefe acelera de parte em parte; hoje o kit tem um
  andamento por música, T69 do kit).
- **Ordem:** ~~L.0~~ → ~~L.1~~ ficha de arte (aceite: D2 do usuário) → L.2 cena de palco → L.3 fatia jogável (a "primeira versão") → L.4 playtest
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

### L.1 — Ficha de arte (D2) (feita em 2026-12-08; aceite pendente do usuário: D2)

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

### L.2 — Cena de palco

- **Repositório:** este. **Sessões:** 2. **Depende de:** L.1 aprovada; D4 decidida antes do gate.
- **Escopo:** mãos, adversário 1 a pulsar na batida, ringue, plateia, luz, HUD parado. Sem jogo.
- **Aceite:** capturas nos enquadramentos fixos; lista "o que é low-cost" sem nenhuma falta; gate 3× a 60 fps.

### L.3 — Fatia jogável (a "primeira versão")

- **Repositório:** este. **Sessões:** 2 a 3. **Depende de:** L.2; a confirmação do Mi 9T Pro (T68 do kit), se tiver
  reprovado algum limite, volta antes como ficha.
- **Escopo:** uma luta do começo ao fim: faixa 1, pauta, preparo e aviso, esquiva, aparada, contra-ataque, letargia,
  vida, tela de resultado, aquecimento/calibração na primeira abertura.
- **Aceite:** o usuário joga no Mi 9T Pro (ou no aparelho da D4); depois de calibrar, a média dos erros dele fica
  dentro de ±15 ms e o espalhamento ≤ 40 ms (lido do histograma); gate 3× a 60 fps sem alocação por quadro; nenhuma
  falta de low-cost.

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

---

## Prompt da próxima sessão

**Só comece com a D2 aprovada pelo usuário** (registrada em `docs/decisoes.md`, seção Decididas). Sem ela, pare e diga
que a L.2 espera a ficha de arte. O gate 3× do aceite pede também a D4 (aparelho do gate); sem a D4, faça tudo menos o
aceite de desempenho e deixe-o pendente.

Faça a entrega **L.2 — Cena de palco** deste repositório (`docs/plano-de-entregas.md`, entrega L.2). Leia antes o
`CLAUDE.md`, o Painel deste plano, `docs/decisoes.md` (D2 com a resposta do usuário e os ajustes dele, D4, T1–T4),
`docs/ficha-de-arte.md` (o que foi aprovado: Rebite, mãos com as faixas na cor da pintura, ringue, paleta, luz que
pulsa na batida, plateia, fonte), no kit `docs/jogo-novo.md`, `docs/padrao-de-arte.md`,
`docs/guia-de-estilo-figurinha.md`, o README do kit (fábrica de modelos `Tools~/blender`, figurinhas, `ToonOutline`,
`StickerInstanced`, fonte `SdfFontFactory`, `BeatClock`) e o do `com.jungledegree.studiocast` (mãos `HandsFolder`,
`BibopziStage` para a plateia, atlas de rostos). Escopo: o Rebite como dados simples pela fábrica de modelos do kit (script
em `Tools/` deste repositório, a partir do `Tools/arte/ficha_arte.py`), a pulsar na batida (olhos e preparo por código,
peças rígidas); as mãos do elenco com a receita das faixas num material do jogo sobre o UV0; ringue, lona, cordas,
holofotes e poça de luz que pulsam com o relógio de áudio; plateia de Bibopzis em figurinhas com rosto, saltando no
ritmo; o HUD parado com a fonte aprovada (baixada do repositório oficial `github.com/google/fonts`, com o `OFL.txt` e a
linha no registro de licenças); tudo pré-alocado, sem `Instantiate`/`Destroy` em runtime. Ponha os termos novos do jogo
(nome do adversário) na lista de isolamento. Aceite: capturas nos enquadramentos fixos (os da ficha: guarda, preparo,
esquiva, aparada e o ringue), lista "low-cost" sem nenhuma falta, gate 3× a 60 fps no aparelho da D4 e nenhum app
nosso deixado no aparelho. Não escreva no `studiokit`.
