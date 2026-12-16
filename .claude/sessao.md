# Perfil de sessão — BlowsPerMinute ("jogo lutador")

Usado pela skill global /maestro (modos abrir, fechar e orquestrador). Atualize quando o processo mudar. Regras do
repositório: `CLAUDE.md`.

## Abrir sessão
- Ler: `CLAUDE.md`; `docs/plano-de-entregas.md` (Painel, a entrega marcada como próxima e o "Prompt da próxima
  sessão"); `docs/decisoes.md` (Pendentes e as técnicas T*); no kit, `docs/jogo-novo.md`, o
  `docs/jogos/lutador/gdd.md` nas seções que a entrega citar e o que mais ela citar.
- Mostrar: última entrega feita, a próxima, **em qual repositório ela escreve** (este; o jogo nunca escreve no
  `studiokit`), se ela exige o usuário (ficha, escuta, aparelho, playtest) e as decisões pendentes que a tocam.
- Antes de editar: `git fetch`, `git pull --ff-only` e `git status` aqui; confirmar que nenhuma outra sessão escreve
  neste repositório e que nenhum Unity está com este projeto aberto (`Get-CimInstance Win32_Process -Filter
  "Name='Unity.exe'"` mostra a linha de comando de cada um); `git -C ../studiokit status` limpo antes de rodar o Unity
  (o kit vem por `file:`; uma sessão K no meio do trabalho quebra a compilação daqui); anotar as versões do kit e do
  elenco (`package.json` de cada pacote). Em modo maestro: mostrar o plano e seguir sem esperar.

## Fechar sessão
- Passagem: em `docs/plano-de-entregas.md` — Painel (próxima entrega, decisões e aceites pendentes, entrega feita
  riscada em "Feitas" com o resultado em uma linha), campos **Feito** e **Resultado** na entrega feita, uma linha no
  Histórico e o "Prompt da próxima sessão" (última seção) substituído pelo da entrega seguinte.
- Confirmação: pedir ao usuário; em modo maestro, automática.
- Commit: um por entrega, só com os arquivos dela, mensagem em inglês `game: <resumo> (L.X)` ou
  `docs: <resumo> (L.X)`, com a linha `Co-Authored-By` do agente. Nunca entram segredos, keystores, APKs/AABs,
  `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `*.csproj` do Unity.
- Reverter antes do commit: o que o Unity em batchmode reescrever sem ser da entrega. Se o Unity injetar pacotes no
  `Packages/manifest.json` ou criar `Assets/Resources` vazia, volte ao manifest enxuto (T2) e rode a configuração de
  novo.
- Push: `origin/main`, só fast-forward; nunca force-push.
- Lembretes: remover o app de teste do aparelho antes de encerrar (`adb uninstall com.jungledegree.blowsperminute.dev`);
  avisar quando a próxima entrega exigir o usuário (jogar a L.3 no OPPO; playtest na L.4; gate da D7 na fazenda antes
  da L.5; D5 antes da L.5; escuta das faixas na L.5; D1 antes da loja).

## Maestro
- Branch de trabalho: main
- Plano: `docs/plano-de-entregas.md`; painel:
  `sed -n '/^## Painel/,/^---$/p;/^## Prompt da próxima sessão/,$p' docs/plano-de-entregas.md`
- Entrega: `sed -n '/^### L\.X /,/^### /p' docs/plano-de-entregas.md` (troque X, ex.: `L\.1`)
- Validação: a do campo **Aceite** da entrega e, com o Editor fechado e o `studiokit` sem trabalho pela metade (Unity
  6000.6.7f1, sempre `-buildTarget Android`; `$u='C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe'`,
  rodar com `Start-Process $u -ArgumentList ... -WindowStyle Hidden -Wait -PassThru` e ler o código de saída; sem
  `-WindowStyle Hidden` o Unity rouba o foco da tela do usuário; o Unity Hub precisa estar aberto, senão sai com
  código 198, "No valid Unity Editor license"):
  configuração `-batchmode -projectPath C:\projects\games\BlowsPerMinute -buildTarget Android -executeMethod
  JungleDegree.BlowsPerMinute.Editor.ProjectSetup.ConfigureAndQuit -logFile C:\temp\lutador\configure.log`
  (`PASS configure`); EditMode com `-runTests -testPlatform EditMode -assemblyNames JungleDegree.BlowsPerMinute.Tests
  -testResults C:\temp\lutador\editmode.xml` (sem `-quit`; `result="Passed"`); isolamento com `-executeMethod
  JungleDegree.StudioKit.Editor.EngineIsolationValidation.RunAndQuit` (`PASS engine isolation`); no aparelho, APK com
  `-executeMethod JungleDegree.BlowsPerMinute.Editor.AndroidSetup.BuildDevelopmentApkAndQuit` (`PASS android build`),
  `adb -s 3B161Q017KU00000 install -r 'C:\temp\lutador\BlowsPerMinuteDev.apk'`, abrir pelo ícone (`adb shell monkey -p
  com.jungledegree.blowsperminute.dev -c android.intent.category.LAUNCHER 1`), conferir a atividade em primeiro plano,
  o logcat e uma captura, e remover o app. Medida do dia a dia no OPPO pelo kit (`Tools~/scene-measure-run.sh`, `DevFrameTimingProbe`); o gate
  de desempenho é o da D7, na fazenda, só nos marcos (antes da L.5, depois do chefe, antes da loja). Para documentação: conferir que todo link relativo entre os `.md` existe.
- Custo: **nenhum gasto e nenhuma conta nova.** Liberado sem pedir ok: Unity em batchmode; `adb` no OPPO CPH2791 para
  instalar, medir, capturar e remover o nosso app; nos marcos da D7, o gate na Developer Device Platform do projeto
  Google Cloud do usuário (três aparelhos, uma rodada, tempo máximo de 10 min por execução, com o gcloud dele); arquivos em `C:\temp\lutador`; páginas privadas de
  prévia para o usuário ver e ouvir no celular. Parar e perguntar: qualquer coisa no Play Console ou no AdMob, keystore
  ou senha, publicar ou enviar build, gastar ou assinar algo, conta nova, application ID definitivo.
- Contexto: jogo mobile da Jungle Degree (estúdio de uma pessoa, sem prazo): jogo de ritmo em primeira pessoa, em
  retrato — as mãos enfaixadas do Bibopzi esquivam (deslize) e aparam (toque no tempo) os golpes de robôs capangas do
  Rei Sucata, que atacam nas batidas da música; 60 fps obrigatórios. Sobre o studiokit (assembly `Rhythm`) e o
  studiocast, por `file:` da pasta ao lado; este jogo nunca escreve no kit. Fase 2 do plano do kit: L.0 feita; ficha
  de arte → cena de palco → fatia jogável → playtest (ponto de parada) → conteúdo e loja.
- Concluída quando: commit novo da entrega em `origin/main`, árvore limpa, o Painel do `docs/plano-de-entregas.md`
  apontando a entrega seguinte com o prompt dela, e nenhum app nosso instalado no aparelho.
- Decisões: `docs/decisoes.md` (pendentes em: seção "Pendentes" do mesmo arquivo).
- Revisor: fable
- Qualidade: além do padrão de `decisao.md` seção 5 — padrão de arte do estúdio desde a primeira versão (nada
  "low-cost" mostrado; formas simples só para medir dentro da sessão); **60 fps com o gate enxuto da D7** (quadro p95 ≤
  16,7 ms, nenhum quadro > 50 ms, < 5% perdidos, sem alocação por quadro, sem morte por memória (PSS é alarme em 450 MB, não limite), sem queda para 30 na luta),
  só nos marcos; estúdio de uma pessoa: provar que não trava, sem perseguir perfeição;
  a música manda (relógio de áudio, sons da batida agendados, toque pela hora do evento); pautas conferidas pelos robôs
  do kit; nada de `Instantiate`/`Destroy` em runtime; reuso só pelo pacote; `.meta` sempre junto.
- Canal: celular, com fichas autossuficientes (`~/.claude/skills/maestro/decisao.md`) e uma notificação a cada
  decisão; o usuário não acompanha as sessões.

## Aprendizados
- 2026-12-08 (L.0): o Unity abrindo uma pasta sem `ProjectSettings/` cria o projeto e **injeta pacotes padrão** no
  `Packages/manifest.json` e uma `Assets/Resources` vazia: volte ao manifest enxuto e rode a configuração de novo.
- 2026-12-08 (L.0): no Git Bash, `adb install` com caminho `/c/temp/...` falha ("failed to stat") quando
  `MSYS_NO_PATHCONV=1` está ligado: passe o caminho do Windows entre aspas (`'C:\temp\lutador\...apk'`). O
  `BuildReport.totalSize` do Unity não é o tamanho do APK (deu 704 MB para um APK de 46 MB): leia o arquivo.
- 2026-12-08 (L.0): no OPPO, o logcat do app traz `ClassNotFoundException ... AssetPackManager` na abertura: é o Unity
  procurando o Play Asset Delivery, que o projeto não usa; não é falha do jogo.
- 2026-12-08 (L.0): uma sessão aberta pelo maestro que só compartilha a pasta não pode gravar em `.claude/` (o hook
  recusa); o perfil foi escrito na pasta de notas e gravado pela sessão do maestro.
- 2026-12-09 (L.2): no Blender, faces novas do bmesh têm normal zero até `bm.normal_update()`; sem isso a fábrica do kit
  exporta todas as normais (0,1,0) e o vinil fica lavado. Conferir as normais no JSON antes de olhar cor.
- 2026-12-09 (L.2): `EditorSceneManager.NewScene` descarrega assets não usados: crie a cena primeiro e recarregue os
  assets por `LoadAssetAtPath`. O import do TMP Essentials é assíncrono no batchmode (esperar `importPackageCompleted`).
- 2026-12-09 (L.2): no OPPO (Vulkan, Mali-G1-Ultra) o MSAA da URP sai do tile e custa ~6,5 ms de GPU (T9): medir antes
  de ligar qualquer coisa do pipeline.
- 2026-12-09 (L.3): o OPPO tira o impulso de abertura ~30–35 s depois de abrir o app e passa o Unity para os núcleos
  pequenos (CPU ~2–3× mais lenta). O gate amostra as duas janelas: `... 20 8 Fight` (com impulso) e `... 40 10 Fight`
  (janelas 9–10, depois). Ver T14 e D6.
- 2026-12-09 (L.2/L.3): argumento de lançamento com espaço: aspas duplas por fora e simples por dentro
  (`adb shell am start -n $ACT -e unity "'-bpmMoment guarda'"`); `am start` num app já aberto não reaplica o
  argumento: `am force-stop` antes e confira que `pidof` está vazio.
- 2026-12-16 (L.7f): momentos novos de `-bpmMoment`: `golpe`, `furia`, `dano`, `exaustao`, `recuperacao`, `volta`; e
  `-bpmFreeze <batida>` para em qualquer batida. Para ver a luta em movimento no PC: `-executeMethod
  JungleDegree.BlowsPerMinute.Editor.FightCapture.CaptureAndQuit -bpmAutoplay -bpmOpponent Rei -bpmCaptureFrom 75
  -bpmCaptureTo 100 -bpmCaptureEvery 0.5 -bpmCaptureDir <pasta>` (sem `-quit`; `PASS fight capture` no log; 4 formatos
  por fase e a sequência em 20:9).
- 2026-12-09 (L.3): confira o kit também durante builds longos: uma sessão K começou a escrever no meio de um rebuild e
  a configuração falhou. O maestro combina com o maestro do IdleRecycling quem usa o kit.
- 2026-12-09 (L.2): neste Git Bash o `python` real funciona (com PIL); o aviso herdado abaixo vale só para outras
  máquinas.
- 2026-12-09 (L.4a-f): na fazenda, a corrida conta todo quadro com alocação, inclusive os de primeira vez: a sonda
  `DevFrameTimingProbe` (log a cada 5 s) e textos do TextMeshPro crescendo ou aparecendo pela primeira vez. Para achar
  a origem, rode no OPPO com os mesmos extras (`am start -n <pacote>/com.unity3d.player.UnityPlayerGameActivity --es
  devicerun 1 --es devicerun.warmup 10 --es devicerun.seconds 150`) e leia `"alloc_frames"` no logcat: é de graça e
  dá o mesmo número da fazenda.
- 2026-12-09 (L.4a-f): `devicerun.py run` grava a saída só no fim quando redirecionada; use `python -u`. As capturas
  saem por segundos desde a abertura: a luta da faixa 1 com o robô dura ~54 s (nocaute; fúria em ~48–53 s).
- Herdados dos outros jogos: no Git Bash, o `python` é o atalho da Microsoft Store e fica esperando (não chame); o
  `sed` do Git Bash não casa `…`, então os comandos do painel usam só ASCII; heredoc longo com português pode falhar:
  escreva `.md` com a ferramenta de edição. O OPPO instala por `adb install`, vai à tela inicial por
  `am start -c android.intent.category.HOME`, apaga a tela em 10 min (mande `input keyevent KEYCODE_WAKEUP` antes de
  cada rodada) e guarda só 256 KiB de logcat (`adb logcat -G 16M` antes de medir). O Xiaomi (MIUI) não instala pelo
  cabo: copie o APK para `/sdcard/Download/` e peça ao usuário para instalar.
