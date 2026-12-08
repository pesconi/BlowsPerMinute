# Registro de decisões — BlowsPerMinute ("jogo lutador", nome provisório)

Formato: data — id — título — opção — quem decidiu. O texto aprovado vai inteiro. Ids: **P/D** = produto (usuário;
**P** decididas, **D** pendentes ou decididas depois), **T** = técnica ("técnica — decidida pelo maestro"; o usuário
pode rever a qualquer momento). Protocolo das fichas: `~/.claude/skills/maestro/decisao.md`. Decisões do motor:
[`../../studiokit/docs/decisoes.md`](../../studiokit/docs/decisoes.md) — T66 bancada de latência, T67 "melhor caminho"
da bancada, **T68 veredito só com o OPPO (do usuário)**, T69 API de áudio e assembly `Rhythm`, T70 som agendado e mixer
de ritmo, T71 gesto com hora e calibração, T72 música em partes e robôs de pauta, T73 mãos em primeira pessoa.

## Pendentes

Nenhuma ficha bloqueia a próxima entrega (L.1). Já se sabe que vão ao usuário, cada uma na sua hora:

| Id | Assunto | Quando | Bloqueia |
|---|---|---|---|
| D1 | Nome na loja (o atual, "jogo lutador" / BlowsPerMinute, é de trabalho; busca de marca e na loja antes) e application ID definitivo | antes da entrega de loja | a publicação (L.9) |
| D2 | Ficha de arte do jogo (adversário 1 e o chefe, mãos enfaixadas, paleta e luz do ringue, fonte, tom do som, público 13+), com imagens | é a entrega L.1 | a cena de palco (L.2) |
| D3 | Mercado e idioma do lançamento (Brasil ou global; português e/ou inglês) | antes dos textos finais da fatia jogável | textos finais e loja |
| D4 | Aparelho do gate enquanto o Mi 9T Pro não volta (a P2 manda medir no Mi; o OPPO é o único disponível) | antes do gate da L.2 | o aceite de desempenho da L.2 |

Também em aberto, sem ficha ainda (GDD seção 12; entram como fichas quando a entrega que depende delas chegar): direção
da esquiva, aparar por toque ou por segurar, decisão por pontos como vitória, vidas do jogador, ordem das 18 lutas,
história dos capangas, o Rei Sucata no ringue, combos, o que a moeda compra, tamanho das faixas, jogar sem som,
canhotos e acessibilidade, vitrine da loja.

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
