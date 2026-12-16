# BlowsPerMinute — regras do repositório

Jogo mobile da Jungle Degree (nome de trabalho "jogo lutador"; "BlowsPerMinute" é o nome do repositório e o nome
provisório interno, o nome da loja é a decisão D1): jogo de **ritmo** em primeira pessoa, em retrato. O jogador é o
Bibopzi (só as mãos enfaixadas à vista) e **só defende**: desliza para esquivar e toca no tempo para aparar os golpes de
robôs capangas do Rei Sucata, que atacam **nas batidas da música**. Cada luta é uma música com começo e fim. Unity
6000.6.7f1, URP, Android, retrato, sobre o pacote `com.jungledegree.studiokit` (motor, com o assembly `Rhythm`) e o
`com.jungledegree.studiocast` (o personagem do estúdio e as mãos em primeira pessoa), lidos da pasta ao lado
(`C:\projects\games\studiokit`).

Leia o Painel de [`docs/plano-de-entregas.md`](docs/plano-de-entregas.md) antes de trabalhar. Decisões em
[`docs/decisoes.md`](docs/decisoes.md); perfil de sessão do maestro em [`.claude/sessao.md`](.claude/sessao.md).
Desenho do jogo e plano de origem (no kit, só leitura): [`gdd.md`](../studiokit/docs/jogos/lutador/gdd.md) e
[`plano.md`](../studiokit/docs/jogos/lutador/plano.md). O guia do estúdio para jogo novo manda na ordem das
entregas: [`jogo-novo.md`](../studiokit/docs/jogo-novo.md).

## Regras do estúdio (inegociáveis)

1. **Sem segredos no repositório:** nada de keystores, `signing.properties`, senhas, tokens, chaves, contas de
   serviço nem IDs reais de AdMob/Play (só o App ID de exemplo público do Google). Nunca ler, imprimir nem versionar
   esses arquivos.
2. **Nunca enviar nada ao Play Console nem ao AdMob**, nem clicar/aceitar termos neles. Isso é sempre do usuário.
3. **60 fps obrigatórios, gate enxuto na fazenda de celulares** (P2 do usuário, 2026-12-06, revista pela D7 em
   2026-12-09; estúdio de uma pessoa: provar que não trava, sem perseguir perfeição). Uma luta inteira jogada pelo robô,
   depois do impulso de abertura, nos três aparelhos da D7 na Developer Device Platform do Google (fraco Galaxy A06,
   médio Galaxy A36 5G, forte Pixel 9): quadro p95 ≤ 16,7 ms, nenhum quadro > 50 ms, < 5% de quadros perdidos,
   sem alocação por quadro, o app não fecha nem morre por falta de memória; CPU e GPU registradas, sem reprovar.
   **Memória é alarme, não limite** (usuário, 2026-12-15; D24b do kit, `gate-fazenda.md`): o PSS é medido e registrado em toda
   rodada, com alarme de referência de 450 MB (`--pss-alarm-mb 450` no `devicerun`, só avisa, nunca reprova); o uso pode variar
   por faixa de aparelho (qualidade adaptativa). A aprovação é a fazenda nos 3 aparelhos. O build final com anúncios reais é
   medido no OPPO por orientação, não bloqueio. Uma rodada por aparelho
   (reprovou: mais duas, vale 2 de 3), **só nos marcos** (antes da L.5, depois do chefe, antes da loja). **Sem queda
   para 30 fps durante a luta** (o `FrameRateGovernor` do kit não pode baixar a taxa no round). O OPPO CPH2791 (série
   `3B161Q017KU00000`) é o aparelho do dia a dia e do que precisa de mão humana; é compartilhado com outros jogos:
   **só instalar, medir, capturar e remover o nosso app**. Execução na fazenda com tempo máximo de 10 min; nenhuma
   credencial do Google Cloud no repositório. Compilar ou rodar no Editor não aprova desempenho.
4. **Padrão de arte do estúdio desde a primeira versão**
   ([`padrao-de-arte.md`](../studiokit/docs/padrao-de-arte.md)): nada da lista "low-cost" em nada mostrado ao usuário; vale o **padrão v2 do kit** (checklist P1–P20, alvo: acabamento de jogo mobile casual comercial atual) e a revisão visual por capturas ([`revisao-visual.md`](../studiokit/docs/revisao-visual.md)).
   Protótipo de formas simples só existe dentro de uma sessão, para medir; **nunca é mostrado nem entregue**. Antes de
   mostrar, conferir as capturas contra a lista. A cena vazia da L.0 é só a prova de que o projeto abre no aparelho:
   não é versão do jogo e não vai ao usuário.
5. **Arte e som: ferramentas externas permitidas** (decisão do usuário, 2026-12-15, que revoga o "sem IA externa e só
   código"): vale gerador de IA, biblioteca, banco de sons e síntese própria, o que der a qualidade que o jogo
   precisa. Condições: (a) **a licença de cada asset, com a de uso comercial em jogo, é lida e registrada** em
   `docs/licencas.md` (fonte, plano, data, termos) antes de entrar no jogo; (b) **nenhuma chave, token ou conta** vai
   ao repositório (regra 1); (c) **gasto de IA paga e ferramentas sem teto fixo** (usuário, 2026-12-16; D-K1/T83 do kit, [`ferramentas-de-ia.md`](../studiokit/docs/ferramentas-de-ia.md) seção 3): cada gasto tem motivo (defeito P1–P20 ou entrega), previsão registrada em `docs/gasto-ia.md` antes e valor real depois (sem chaves); o usuário é avisado se o real passar 50% acima da previsão ou ficar fora de previsão; criar conta, assinar, pagar e contratar é sempre do usuário; (d) **nada copiado de obra
   existente** (regra 7): referências só orientam o estilo. **Ninguém na sessão ouve:** toda faixa vai ao usuário pela
   página de escuta antes de entrar no jogo.
6. **Reuso só pelo pacote.** Nunca copiar C# ou assets de outro jogo (jogo de corrida, Runner vs Tower, match-3,
   IdleRecycling). O personagem do estúdio e as mãos vêm do `studiocast`; o ritmo (relógio, pauta, juiz, latência, som
   agendado, gesto, calibração, músicas por síntese, robôs de pauta) vem do kit. O que faltar vira entrega `K.x`/`C.x`
   no `studiokit`, com o aceite de lá; **este jogo nunca escreve no `studiokit`**. O kit nunca cita este jogo; a lista
   de termos do jogo para o validador de isolamento fica aqui (`Assets/Editor/StudioKitIsolationTerms.txt`).
7. **Nada copiado de jogos existentes:** nome, arte, telas, músicas e textos são próprios.
8. **A música manda.** O relógio é o de áudio (`BeatClock` do kit), nunca `Time.time` nem `AudioSource.time`; tudo o que
   soa junto com a batida (aviso, golpe) é agendado com a música; o toque é julgado pela hora do evento
   (`GestureInput`), não pela hora do quadro. A pauta sai do mesmo arquivo que faz a música (`synth.song`).
9. **Nada de `Instantiate`/`Destroy` em runtime** para golpes, efeitos ou UI dinâmica: tudo em pool pré-alocado. Zero
   alocação por quadro nos laços quentes; sem `GetComponent`/LINQ por quadro.
10. `[SerializeField] private` em vez de campos públicos. Mover asset Unity sempre com o `.meta`.
11. **Ajuste como dado:** janelas, antecedência do preparo, dano, stamina e frases do adversário ficam em dados
    (`OpponentDefinition` e a pauta), conferidos pelos robôs de pauta do kit (`RhythmChartValidation`). Saves (chaves e
    formato) preservados depois que existirem, salvo mudança aprovada.

## Padrão de qualidade (maestro)

Todo código aqui é **limpo, escalável e seguro** (`~/.claude/skills/maestro/decisao.md`, seção 5):
- limpo: responsabilidades separadas, sem duplicação, nomes claros, sem código morto;
- escalável: adversários, pautas e ajustes como dados; extensão por lote (arrays fixos, um `Update` percorrendo
  arrays), nunca um componente por golpe;
- seguro: validar toda entrada externa (saves, argumentos de linha de comando, perfis de latência); dependências de
  fonte confiável e com versão fixa; permissões mínimas (**o jogo nunca pede microfone**; só o APK da bancada do kit
  pede).

Decisões técnicas são da sessão, registradas em [`docs/decisoes.md`](docs/decisoes.md) ("técnica — decidida pelo
maestro"). Produto, dinheiro ou algo irreversível vai ao usuário como ficha, na seção "Pendentes" do mesmo arquivo.

## Projeto

- Assemblies: `JungleDegree.BlowsPerMinute` (jogo, `Assets/BlowsPerMinute/Runtime`), `.Editor` (configuração e build
  em batchmode) e `.Tests` (EditMode).
- Configuração repetível, com o Editor fechado:
  `-batchmode -projectPath C:\projects\games\BlowsPerMinute -buildTarget Android -executeMethod JungleDegree.BlowsPerMinute.Editor.ProjectSetup.ConfigureAndQuit`
  (`PASS configure` no log). APK de desenvolvimento:
  `-executeMethod JungleDegree.BlowsPerMinute.Editor.AndroidSetup.BuildDevelopmentApkAndQuit [-bpmApk <caminho .apk fora do projeto>]`
  (padrão `C:\temp\lutador\BlowsPerMinuteDev.apk`).
- Identidade provisória: produto "BlowsPerMinute", application ID de desenvolvimento
  `com.jungledegree.blowsperminute.dev` (o definitivo é a decisão D1 do usuário).
- Arquivos temporários (logs, APKs, capturas, CSV): `C:\temp\lutador`.

## Git e sessões

- Trabalhar **direto em `main`**; não criar branches nem worktrees sem pedido do usuário.
- Início de sessão: `git fetch`, `git pull --ff-only`, `git status`. Divergiu: parar e avisar.
- Push só fast-forward; nunca force-push nem reescrever histórico publicado.
- **Uma sessão escrevendo por repositório** (aqui e no `studiokit`). O kit vem por `file:`: com uma sessão K editando
  o kit, o Unity daqui compila o trabalho dela pela metade; confira `git -C ../studiokit status` antes de rodar o Unity.
- **Um commit por entrega**, só com os arquivos dela; mensagem em inglês `game: <resumo> (L.X)` ou
  `docs: <resumo> (L.X)`, com a linha `Co-Authored-By` do agente. Nunca entram segredos, APKs/AABs, `Library/`,
  `Temp/`, `Logs/`, `UserSettings/` nem `*.csproj` gerados pelo Unity.
- **Fatos vs inferências:** o que não foi lido no código ou medido é marcado como inferência ([I]); números de aparelho
  vêm com o comando que os gerou.
