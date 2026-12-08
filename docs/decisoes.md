# Registro de decisões — BlowsPerMinute ("jogo lutador", nome provisório)

Formato: data — id — título — opção — quem decidiu. O texto aprovado vai inteiro. Ids: **P/D** = produto (usuário;
**P** decididas, **D** pendentes ou decididas depois), **T** = técnica ("técnica — decidida pelo maestro"; o usuário
pode rever a qualquer momento). Protocolo das fichas: `~/.claude/skills/maestro/decisao.md`. Decisões do motor:
[`../../studiokit/docs/decisoes.md`](../../studiokit/docs/decisoes.md) — T66 bancada de latência, T67 "melhor caminho"
da bancada, **T68 veredito só com o OPPO (do usuário)**, T69 API de áudio e assembly `Rhythm`, T70 som agendado e mixer
de ritmo, T71 gesto com hora e calibração, T72 música em partes e robôs de pauta, T73 mãos em primeira pessoa.

## Pendentes

**A D2 espera o usuário** (ficha abaixo; bloqueia a L.2); a D5 vai junto, mas só bloqueia a L.5. As outras vão ao usuário cada uma na sua hora:

| Id | Assunto | Quando | Bloqueia |
|---|---|---|---|
| D1 | Nome na loja (o atual, "jogo lutador" / BlowsPerMinute, é de trabalho; busca de marca e na loja antes) e application ID definitivo | antes da entrega de loja | a publicação (L.9) |
| D2 | Ficha de arte do jogo (adversário 1, mãos enfaixadas, paleta e luz do ringue, fonte, tom do som, público 13+), com imagens | **ficha pronta (L.1, 2026-12-08), esperando o usuário** | a cena de palco (L.2) |
| D3 | Mercado e idioma do lançamento (Brasil ou global; português e/ou inglês) | antes dos textos finais da fatia jogável | textos finais e loja |
| D4 | Aparelho do gate enquanto o Mi 9T Pro não volta (a P2 manda medir no Mi; o OPPO é o único disponível) | antes do gate da L.2 | o aceite de desempenho da L.2 |
| D5 | Qual chefe sobe ao ringue: o próprio Rei Sucata ou uma armadura dele (GDD 12.9), com imagens | ficha pronta (L.1, 2026-12-08); pode esperar a L.5 | o modelo do chefe (L.5) |

Também em aberto, sem ficha ainda (GDD seção 12; entram como fichas quando a entrega que depende delas chegar): direção
da esquiva, aparar por toque ou por segurar, decisão por pontos como vitória, vidas do jogador, ordem das 18 lutas,
história dos capangas, combos, o que a moeda compra, tamanho das faixas, jogar sem som,
canhotos e acessibilidade, vitrine da loja.

### Ficha D2 — a cara e o som do jogo (2026-12-08, L.1)

```text
DECISÃO D2 — A cara e o som do jogo (ficha de arte, sem o chefe)

O que você está aprovando: "A ficha de arte da L.1 vale como direção do jogo: o primeiro
adversário é o Rebite (nome de trabalho), robô capanga de metal azul-aço escuro, cabeça de
balde, olhos azuis que acendem em amarelo no preparo do golpe e luvas laranja (laranja = o
que bate, em todos os adversários); as mãos do Bibopzi aparecem enfaixadas, e a cor das
faixas é a pintura que o jogador troca (de fábrica, verde-azulado); o ringue tem lona lilás
clara, cordas em cores apagadas, salão escuro, holofotes que pulsam na batida e plateia de
Bibopzis com rosto; a fonte é a Lilita One (licença livre SIL OFL 1.1, conferida ao baixar);
o tom do som é o eletrônico de metal dos dois trechos; o público é 13+ (vilão com cara de
vilão, nada infantil). O chefe fica para a D5."

Por que agora: a cena de palco (L.2), que constrói o Rebite, as mãos e o ringue no jogo de
verdade, só começa com a direção aprovada. Sem prazo; enquanto isso nada de arte entra.

Contexto que você precisa saber:
- Página de prévia no celular: https://claude.ai/artifact/PGAwbaGW1qyJ1kJiX2zEkz — 14 imagens, as 3 fontes, os 2 trechos de som.
  Tudo feito por código do estúdio, sem IA (fato: scripts em Tools/arte e Tools/audio).
- São conceitos para decidir, não o jogo: na L.2 cada peça é refeita com o shader do kit e
  tem de passar nos 60 fps do aparelho. O traço é o do Bibopzi (figurinha: dois tons,
  contorno escuro, sombra roxa) (fato: mesmo material do pacote do personagem).
- Já decidido (P1, 2026-12-06): adversários são robôs capangas do Rei Sucata, nenhum humano;
  o muay thai fica no ritual (faixas, ringue, gongo).
- Faixas: o desenho do jogo (GDD 7.1) diz que a cor das faixas é a pintura que se troca e
  se vende; por isso as faixas inteiras levam a cor (uma primeira versão creme foi trocada
  antes de mostrar, pela segunda opinião).
- Fonte: as 3 candidatas são gratuitas para uso comercial (SIL OFL 1.1: pode embutir, não
  pode vender a fonte sozinha) — de memória, não verificado; confere-se no arquivo de
  licença ao baixar na L.2. A Baloo 2 é a dos outros jogos do estúdio; a Lilita One tem mais
  cara de cartaz de luta (inferência nossa). Outros alfabetos dependem da D3 (idioma).
- Som: trecho 1 = adversário 1 a 96 batidas por minuto (BPM); trecho 2 = final do chefe a
  144 BPM. Cada golpe tem um aviso meia batida antes. Ninguém na sessão ouviu: só medimos
  que todo golpe cai no tempo (erro < 0,1 ms). O chefe que acelera durante a música precisa
  de uma peça nova no kit, pedida para a L.5 (fato: hoje o kit tem um andamento por música).
- 13+ na loja: público declarado "não destinado a crianças" (anúncios fora das regras de
  apps infantis); classificação pelo questionário do Google Play (L.7 e L.9).
- As 14 imagens foram conferidas contra a lista "low-cost" do estúdio e por um revisor
  independente; o que ele apontou (plateia fofa, sombra em lascas nas faixas, faixa sem a
  pintura) foi corrigido antes de mostrar.
- A L.2 também precisa da D4 (aparelho do teste de desempenho) para fechar o aceite.

Opções:
A) Aprovar como está (fonte Lilita One)
   + A L.2 começa com uma regra visual simples para o jogador: laranja bate, olho aceso avisa.
   - Riscos: mudar o Rebite, a paleta ou a fonte depois da L.2 custa refazer a cena e o teste
     de desempenho (chance: baixa; impacto: médio, 1 sessão). Nome "Rebite" pode colidir com
     marcas (chance: baixa; impacto: baixo) — é de trabalho, a busca vem com a D1. Plateia
     colorida pode disputar atenção com as mãos (chance: baixa; impacto: baixo) — a L.2 mede.
   Custo: nenhum dinheiro; a L.2 segue (cerca de 2 sessões). Volta atrás? Sim; barato até a
   L.2, com custo depois.
B) Aprovar com ajustes (diga o quê: outro nome, a Baloo 2 ou a Titan One, outra cor de
   faixa de fábrica, outro tom de som...)
   + Você corrige o que não gostou sem refazer o resto.
   - Riscos: ajuste grande de traço (ex.: menos "desenho animado") pede nova ficha (chance:
     baixa; impacto: médio, uma sessão a mais).
   Custo: uma sessão curta se o ajuste mudar imagem. Volta atrás: sim.
C) Refazer a direção (não gostou do adversário, da paleta ou do som)
   + Nada entra no jogo de que você não goste.
   - Riscos: atrasa a cena de palco e a primeira versão jogável em 1 a 2 sessões (certo;
     impacto: médio).
   Custo: 1 a 2 sessões. Volta atrás: sim.
D) Adiar
   - A L.2 não começa; o resto do jogo depende dela.

Recomendação: A — o traço já aprovado do Bibopzi, uma regra visual clara para o jogador e a
pintura à vista em toda tela.
Segunda opinião (fable): concorda com o Rebite, a paleta, o ringue e a fonte; discordou de
fechar o chefe junto, sem vê-lo na vista do jogo — por isso o chefe saiu desta ficha (D5) e
ganhou as imagens na vista do jogo.
Se você não responder: nada de arte entra no jogo; a L.2 espera.

Responda: A, B + ajuste, C, D, ou "explica melhor".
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
