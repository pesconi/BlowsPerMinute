# Plano de entregas — BlowsPerMinute ("jogo lutador", nome provisório)

Origem: o plano do kit [`plano.md`](../../studiokit/docs/jogos/lutador/plano.md) (seção 6, fase 2) e o desenho
[`gdd.md`](../../studiokit/docs/jogos/lutador/gdd.md), com as três decisões do usuário de 2026-12-06 (P1–P3 em
[`decisoes.md`](decisoes.md#decididas)). A fase 0 (bancada de latência K.r0) e a fase 1 (peças genéricas K.r1–K.r4 no
kit e as mãos C.1 no elenco) foram feitas no `studiokit` e estão lá. Este arquivo guarda o estado do jogo; o plano do
kit não é atualizado por este repositório. Guia do estúdio para jogo novo, que manda na ordem abaixo:
[`jogo-novo.md`](../../studiokit/docs/jogo-novo.md). Uma entrega por sessão; cada entrega diz **em qual repositório
escreve** e nenhuma roda junto com outra sessão que escreva no mesmo repositório.

## Painel

- **L.5c feita (2026-12-15, T37) — ACEITE PENDENTE (para o usuário):** o malandro (adversário 4, funk a 132 BPM; a faixa sintetizada foi trocada pela de IA na M.3) com a **finta**; ouvir a faixa em `C:/temp/lutador/escuta-m3/` (regra 5), aprovar nome e desenho, jogar e dizer se "não responder" se entende.
- **L.5d feita (2026-12-15, T38) — ACEITE PENDENTE (para o usuário):** o martelo (adversário 5, dubstep a 140 BPM; a faixa sintetizada foi trocada pela de IA na M.3) com o **golpe pesado** (preparo de 2 batidas, só esquiva, 2 meios corações); ouvir a faixa em `C:/temp/lutador/escuta-m3/` (regra 5), aprovar nome e desenho e dizer se o golpe pesado se lê sem texto.
- **M.3 feita (2026-12-15, T39) — ACEITE PENDENTE (para o usuário, no PC e no OPPO):** as faixas de IA já aprovadas (rap 92 BPM, funk 132, dubstep 140) entram nas lutas do Rebite, do Malandro e do Martelo; as sintetizadas saíram; a finta, o golpe pesado e a vida 50 do martelo foram preservados. **O que fazer:** (1) ouvir as grades com clique em `C:/temp/lutador/escuta-m3/` (a do dubstep, a 140 com sensação de 70, é o ponto a julgar); (2) gerar no site a faixa de IA do Pistão (~8 créditos, é gasto seu; depois vira a M.3b); (3) jogar as três lutas no OPPO; (4) decidir sobre o Vorbis (APK de desenvolvimento a 200 MB, [`decisoes.md`](decisoes.md) T39).
- **Chefe feito (2026-12-15, T40) — ACEITE PENDENTE (para o usuário):** o REI SUCATA em duas fases (armadura de sucata que cai na pausa; fase 2 mais intensa, mesmo BPM), faixa sintetizada de 124 BPM (provisória até a de IA). **O que fazer:** (1) ouvir `C:/temp/lutador/escuta5/listen.html` (regra 5); (2) aprovar nome e desenho; (3) jogar as duas fases no OPPO e dizer se a queda da armadura e o ritmo da fase 2 se percebem. Pedidos `K.x` registrados (T40): mapa de andamento no `BeatMap` (fase 2 mais rápida) e várias pausas no juiz (o GDD do chefe se curar).
- **Gate da D7 depois do chefe, feito em 2026-12-15 (T41) — A06 REPROVADO, ficha D14 ao usuário:** luta inteira do Rei pelo robô nos três aparelhos, APK de desenvolvimento do HEAD. **Galaxy A36 5G e Pixel 9 passaram** (p95 16,667 e 16,711 ms; 0 quadros > 50 ms; alocação 0). **Galaxy A06 reprovou nas 3 rodadas (0 de 3):** 1, 4 e 2 quadros > 50 ms (máx 52,7 ms), p95 17,66 a 17,72 ms (o período da tela dele é ~17,57 ms, T26). A causa não foi achada (ver T41); proposta na D14. Tabela abaixo, no Histórico.
- **D14a (2026-12-16, T42): faixa de qualidade por aparelho feita, A06 ainda reprova (0 de 3).** `DeviceQuality`: banda Leve (resolução 0,75) para Mali-G52 e parentes ou ≤ 3 GB; A36 e Pixel 9 ficam Padrão. A GPU do A06 caiu de ~17 para ~13,5 ms, mas restam 0, 1 e 6 quadros > 50 ms (máx 246 ms) de causa desconhecida e p95 17,62 a 17,74 ms. Próximo: pedido K.x ao kit (instantes dos quadros longos no `result.json`, GC do PSS fora da janela), opção b da D14.
- **L.6 feita (2026-12-16, T43); o build do APK foi feito na L.7 (PASS android build):** escada de 18 lutas, moedas, loja de faixas e chapéus e save `BPM1` validado, com teste de compatibilidade e [`economia.md`](economia.md). Sem UI de loja nem equipar (L.8). 
- **L.7 feita (2026-12-16, T44) — ACEITE PENDENTE (aparelho, para quando o OPPO voltar):** continuar após a derrota (volta no compasso, com a música segurada e retomada em sincronia pelo kit), dobrar moedas, intersticial entre lutas, consentimento UMP, botão de privacidade e eventos; só ids de teste do Google. **Passos:** instalar o APK de desenvolvimento no OPPO (série 3B161Q017KU00000), perder uma luta, ver o anúncio de teste, conferir que a música pausa e volta em sincronia (erro ≤ 2 ms) e depois remover o app. **Atenção:** o id real o id de produção legado da constante `LegacyAndroidProductionAdUnitId` do kit (id real de outro jogo; não repetido aqui) ainda aparece no APK, vindo de uma constante do kit; vira o pedido K.x 1 (T44); o critério "nenhum id real em APK" só fecha depois dele.
- **L.8 feita (2026-12-16, T45) — ACEITE PENDENTE (aparelho e olhos do usuário):** menu (lutar, adversário, loja, ajustes), ajustes (música, som, vibração, calibrar, privacidade), loja visual de faixas (6 cores na faixa das mãos) e chapéus (8, retratos do `studiocast`) com comprar e equipar, cartões de novidade por golpe conferidos (já eram uma vez só, T-anterior). `ScreenFit` e a grade PASS nos 4 formatos para menu, ajustes, loja e resultado. **O que fazer:** ver as 16 capturas em `C:/temp/lutador/telas/` (menu, ajustes, loja, resultado × 16:9, 19.5:9, 20:9, 21:9), e jogar no aparelho quando o OPPO voltar: abrir o menu, mexer nos ajustes, comprar e vestir uma faixa (a cor das mãos muda). Limites na T45 (chapéu não aparece em primeira pessoa; sem ajuste fino de adiantado/atrasado).
- **L.7b feita (2026-12-16, T46) — ACEITE PENDENTE (aparelho, para quando o OPPO voltar):** reforma da luta pedida pelo usuário depois de testar a L.7. **Sem anúncio para continuar** (removido, sem código morto; ficam dobrar moedas e o intersticial entre lutas). **Fúria pela stamina do adversário**, não pelo tempo da música: stamina zerada = ele cai em fúria; a fúria dura o que a parte "Pausa" da música dura (padrão 16 batidas) e acaba **exausto** (volta a stamina e perde 6 de vida, dado). Na fúria o jogador bate livre, o golpe grande vem de bater **no tempo**, e a trilha marca o tempo (tique `Efeito_Compasso` a cada batida, camada de fúria, pulso do HUD). **A luta só acaba em nocaute ou derrota**: a música repete (passadas) até alguém cair. Estrelas pelos corações que sobraram. Corrige o defeito de origem (voltar do anúncio perto da fúria deixava o chefe parado, sem morrer, e a música acabava a luta). **Passos no aparelho:** instalar o APK de desenvolvimento (série 3B161Q017KU00000), lutar com o Rei até o fim; conferir (1) a fúria vem quando a barra de stamina zera, em qualquer ponto da música; (2) ouvir o tique em cada batida e bater no tempo tira muito mais vida; (3) a música emenda ao fim de cada passada (emenda de ~0,2 s, T46); (4) só defender também termina a luta (lento); (5) a luta nunca acaba pelo fim da música; (6) ouvir `Efeito_Compasso` na página de escuta (regra 5); (7) sem erros vermelhos no log: `adb logcat -d --pid=<pid do nosso app>` filtrando erros (`adb shell pidof com.jungledegree.blowsperminute.dev`), sem mexer em mais nada no aparelho.
- **L.7c feita (2026-12-16, T47) — ACEITE PENDENTE (aparelho, para quando o OPPO voltar):** dois defeitos da L.7b. (1) **A trilha de notas do alto aparece na fúria**, a mesma da calibração (`BeatTrail`/`BeatTrailView`), com uma nota por batida só do trecho da fúria e a janela justa no alvo. (2) **O chefe não fica mais parado depois da fúria:** a causa era a parte "Pausa" (batidas 72-88) sem nenhum golpe na pauta; a fúria agora costuma acabar ali e ele esperava até a batida 92 (~5 s ou mais). `PauseFill` repete na Pausa os golpes das 16 batidas anteriores (tamanho vindo da parte, dado), com o som do tipo de golpe. **Passos no aparelho:** lutar com o Rei até a fúria; conferir (1) a trilha no alto durante a fúria, as notas chegando ao alvo na batida; (2) ao acabar a fúria o chefe volta a atacar no compasso seguinte, sem espera; (3) ouvir os golpes da Pausa (som de preparo de cada tipo, sem asset novo); (4) a espera restante é só a da introdução quando a música reinicia numa passada (limite do kit, pedido K.x em T47).
- **L.7d feita (2026-12-16, T49) — ACEITE PENDENTE (aparelho, para quando o OPPO voltar):** três defeitos da L.7c. (1) **Fúria justa:** ela não corta mais uma sequência no meio (espera a primeira batida limpa, sem golpe avisado nem elo de sequência em curso; no máximo 4 batidas nas 6 pautas) e, ao acabar, nenhum golpe guardado chega de uma vez: os golpes da zona de saída ficam de fora e os seguintes voltam na grade com o aviso inteiro. (2) **Sem contagem nem introdução nas passadas seguintes:** a música volta direto na parte de luta (laço no jogo, cópia do trecho final; o pedido ao kit está na T49) e o primeiro golpe é avisado na primeira batida da passada. (3) **Menu da luta:** botão II (pausa) na luta com Continuar e Sair (com confirmação, não paga moedas nem estrelas, save BPM1 intacto); no menu, setas entre as 18 lutas, trancadas aparecem com "TRANCADO". **Passos no aparelho:** (a) deixar a stamina do Rei acabar no meio de uma sequência e ver a fúria só começar depois dela; (b) ao fim da fúria, ter tempo de esquivar/aparar o primeiro golpe; (c) deixar a música acabar e ver a passada seguinte começar já em golpes, sem contagem; (d) pausar, continuar, pausar e sair, e abrir outra luta pelo menu.
- **L.7e feita (2026-12-16, T50) — ACEITE PENDENTE (aparelho, para quando o OPPO voltar):** defeito da L.7d: na virada de passada e no fim da fúria o aviso sonoro (ensaio) tocava sem cor nos punhos e sem as notas na trilha do alto, e a sequência só aparecia depois do golpe. **Causa-raiz:** o som do ensaio ignorava o trecho calado do juiz (`FightReferee.Silent`), que a imagem respeitava (punhos e trilha escondidos); a trilha ainda só voltava a uns `windUp` batidas do golpe. **Conserto:** som e imagem perguntam à mesma `WarningAgenda`; a trilha mostra sempre as notas dos golpes lançados (as guardadas pela fúria ou pela abertura saem pela máscara de `BeatTrail.Collect`), com as 4 batidas de antecedência. **Passos no aparelho:** (a) na virada de passada, ouvir o aviso só quando os punhos acendem e ver a sequência na trilha antes do primeiro golpe; (b) o mesmo ao fim da fúria.
- **L.7f feita (2026-12-16, T51) — ACEITE PENDENTE (do usuário: aparelho e escuta):** o fluxo da luta ficou natural. O ciclo é ataque, exaustão, fúria, recuperação e ataque, sempre em batidas inteiras. A exaustão espera terminar todo golpe já avisado, a fúria começa com a trilha limpa e o ataque volta no começo de uma frase com o aviso inteiro (som, punho aceso e nota). O robô e as mãos têm movimento contínuo, e o dano tem reação dos dois lados. A D9 não mudou. **Passos no aparelho** (instalar `C:\temp\lutador\BlowsPerMinuteDev.apk`, lutar com o Rei até o fim): (a) ver o Rei arriar antes da fúria e se recompor depois dela, sem troca seca de pose; (b) na entrada da fúria, nenhuma nota já passada na trilha; (c) ao fim da fúria e na virada de passada, o primeiro golpe com som, punho aceso e nota; (d) levar um golpe e ver a borda vermelha e o tranco nas mãos; (e) na fúria, os socos alternando as mãos. **Escuta:** aprovada pelo usuário em 2026-12-16 e posta no jogo na L.7g. **Arte:** a revisão visual deu NÃO LIBERADA para a loja por sombra dos painéis e número de cores ([registro](revisoes-visuais/2026-12-16-L.7f.md)).
- **L.7g feita (2026-12-16, T52) — ACEITE PENDENTE (aparelho, para quando o OPPO voltar):** a bateria da fúria aprovada na escuta entra no jogo: a camada da fúria de cada uma das 6 músicas soa em todos os compassos de luta e da Pausa (antes, só nos da Pausa), e o jogo continua subindo e descendo o volume dela só na fúria. **Passo no aparelho:** instalar `C:\temp\lutador\BlowsPerMinuteDev.apk`, lutar até a fúria em qualquer ponto da música e ouvir a bateria entrar e sair suave, sem sumir da fúria.
- **Próxima entrega: L.9 (loja do Google Play);** o gate do A06 (D14) segue aberto e a regra 3 pede o gate aprovado antes da loja; D1 (nome) e D3 também.
- **M.1 feita (2026-12-15) — ACEITE PENDENTE (para o usuário, no PC, só de ouvido):** ferramenta
  [`Tools/audio/prepara_faixa.py`](../Tools/audio/prepara_faixa.py) (corta em compassos inteiros, normaliza com folga de pico,
  mede BPM e 1º tempo, gera a pauta `blowsperminute.song/2`, roda as conferências da seção 5 do
  [estudo](estudo-faixas-ia-no-jogo.md) e a `song_check` do kit; 23 testes) e o rock do Pião pronto
  (126 BPM, 31 compassos = 59,048 s, 100 ataques, pior desvio de grade 0,045 ms, camadas Música/Golpe/Fúria). **(Na M.1 nada entrou no
  jogo; a M.2 o pôs na luta do Pião.)** **Para ouvir:** com o servidor parado, rode `py -3 -X utf8 Tools/audio/prepara_faixa.py serve C:\temp\lutador\faixas\PiaoRock\escuta`
  e abra <http://127.0.0.1:8765/listen.html> (só este computador). **O que fazer:** (1) ligar o "Clique" e ouvir se ele cai em
  cima de bumbo e caixa, do começo ao fim; (2) ligar a "Fúria" e ouvir a pausa; (3) ouvir os golpes sobre a música, em
  especial os compassos 25 a 30, onde 5 golpes ficam com folga menor que 3 dB (aviso, não reprovação; a 0,4 dB o mais
  fraco). **O que responder:** "a grade está certa, a fúria e os golpes soam bem" ou o que mudar.
- **M.2 feita (2026-12-15) — ACEITE PENDENTE (para o usuário, no OPPO):** o Pião luta ao rock de IA a 126 BPM
  (`PiaoRock`, camadas Música/Golpe/Fúria, pauta `blowsperminute.song/2` pelo importador de sempre; janelas e vida do Pião
  intactas, como dado). A faixa sintetizada antiga (`Faixa3_Piao_*`, `faixa_piao.py`) saiu. PASS configure; EditMode 102/102;
  isolamento PASS; robôs de pauta PASS (4 pautas, 20 sementes, 0 falhas); PASS android build (APK de desenvolvimento
  184.949.950 bytes, contra cerca de 196 MB antes [I: valor do estudo, não remedido]). **Medida no OPPO CPH2791 (2026-12-15, liberado pelo
  usuário; luta inteira do Pião pelo robô, APK de desenvolvimento de 209.808.151 bytes, sem arquivo de `Assets` mais novo que ele):**
  duas rodadas, quadro p95 16,536 e 16,537 ms, máximo 49,6 e 33,1 ms, 0 quadros > 50 ms, perdidos 3 (0,15%) e 2 (0,10%),
  `alloc_frames` 0, CPU main p95 6,09 e 6,75 ms, GPU p95 3,36 e 3,33 ms; a luta termina em nocaute aos ~44 s. **PSS 471 a 488 MB:
  acima do alarme de 450 MB (só avisa, não reprova; D24b)**, anotado para a qualidade adaptativa. Captura em
  [`luta/m2-piao-oppo.png`](luta/m2-piao-oppo.png); app removido do aparelho. Comando: `am start -n
  com.jungledegree.blowsperminute.dev/com.unity3d.player.UnityPlayerGameActivity --es devicerun 1 --es devicerun.warmup 10 --es
  devicerun.seconds 60 --es unity "'-bpmOpponent piao'"`. **Aceite do usuário:** jogar uma luta inteira com o Pião no
  OPPO e aprovar a música, os golpes audíveis e a sincronia. Uso comercial confirmado (ver abaixo).
- **Uso comercial do Stable Audio: confirmado pelo usuário em 2026-12-15** (D13; fato fechado, sem item aberto). A C2PA não pode ser removida de propósito por nenhuma ferramenta nossa; as faixas derivadas seguem com SHA-256 registrado
  (lista em [`licencas.md`](licencas.md#verificação-antes-do-lançamento-faixas-do-stable-audio)).
  A L.5c pode seguir com faixa sintetizada.
- **M.ia, os quatro estilos aprovados na escuta do usuário (2026-12-15):** rock, rap, funk e dubstep do Stable Audio ("gostei muito"). Falta: conferir a grade do funk (clipa, 30 ms) e do dubstep (140 em meio tempo) antes da pauta; os termos do site já foram lidos pelo usuário (2026-12-15, informado em chat), uso comercial confirmado pelo usuário em 2026-12-15 (sem item aberto).
- **M.ia, 3 faixas novas medidas (2026-12-15):** rap 92,0 BPM, funk 131,9 (deriva 30 ms, clipa), dubstep 70,0 = meio tempo de 140; escuta por gênero pendente do usuário (`docs/ia-teste-musica.md`).
- **M.ia ouvida (2026-12-15): Stable Audio aprovado no rock** (parece rock, sente o tempo, ouviria a luta inteira; BPM 126,0 fixo). Uso comercial em jogo confirmado pelo usuário em 2026-12-15 (`docs/licencas.md`); sem item aberto.
- **(antes da escuta) ACEITE DA M.ia (teste de música por IA, 2026-12-15):** licenças lidas nas páginas oficiais
  (Stable Audio e Suno, em `docs/licencas.md`), registro de gasto criado (`docs/gasto-ia.md`, acumulado 0,00 €), prompt de rock
  126 BPM e passos exatos em [`docs/ia-teste-musica.md`](ia-teste-musica.md). **Falta o usuário:** gerar as faixas (grátis primeiro:
  Stable Audio; pago: Suno Pro, só com o ok dele com valor) e pôr os WAV em `C:\temp\lutador\ia-teste\`; depois rodar
  `Tools/audio/ia_teste/analisa_e_pagina.py` (mede BPM, pico, duração e gera a escuta às cegas). A L.5c segue esperando a D13.
- **ACEITE PENDENTE DO PILOTO DA D13 (para o usuário, no celular, só de ouvido), 2026-12-15:** quatro trechos de ~30 s feitos por
  código, um por gênero (rap boom bap 90 BPM, rock 120, funk brasileiro 130, dubstep 140), cada um ao lado de um trecho da faixa
  de hoje no mesmo volume, com a "voz de robô" sem palavras no rap e no funk (versão com e sem voz). **Ninguém na sessão ouve:**
  a página privada, no seu computador, é `C:\temp\lutador\escuta-d13\listen.html` (abra no celular pela rede local ou copie a
  pasta; as medidas da máquina estão em `checks.json`). **O que responder:** para cada trecho, "soa como o gênero?", "ia ouvir uma
  luta inteira assim?", "o que mudar?", e a voz de robô (aprovo, com ajustes ou ridícula). Só com o sim sai a L.5c com música
  de gênero (a D13 C espera isto). Nada vai ao jogo; o código está em `Tools/audio/piloto_generos/`. Referências de estilo do usuário (só andamento, balanço, timbre e clima; nada é
  reproduzido) estão no fim de `docs/estudo-musica-por-genero.md`; a **rodada 2** (2026-12-15) já as usa: rap 92 BPM com
  recortes curtos de teclado, arranhado de toca-discos e caixa/bumbo mais secos; rock 126 BPM com acordes abertos que soam e pratos;
  funk 132 BPM com melodia de teclado, coro de robô e 808 mais pesado; dubstep com growl mais agressivo e camada "screech". A
  rodada 1 fica na mesma página (`v1_*.wav`) para comparar; seu código é o do commit 2d0d785. Nada é copiado das obras.
- **ACEITE PENDENTE DA L.4j (para o usuário, no PC, só de ouvido), 2026-12-15:** cada faixa ganhou uma quinta camada,
  **"Fúria"** (`<Faixa>_Fury.wav`), a bateria da pausa dobrada (chute entre as batidas, chimbal em semicolcheias, palma no
  contra-tempo, "clank" em toda colcheia); ela fica muda fora da pausa e só soa no jogo quando o robô está cansado e o jogador
  soca à vontade. **Ninguém na sessão ouve:** as páginas de escuta (privadas, no seu computador) estão em
  `C:\temp\lutador\escuta-l4j\rebite\listen.html`, `...\pistao\listen.html` e `...\piao\listen.html`; marque a camada
  "Fúria" junto com as outras e escute a pausa. **O que responder:** "a fúria soa bem" ou o que faltou (enche sem atropelar a
  faixa? dobra demais ou de menos? o volume está certo? vale para as três faixas?). O mesmo vale para o APK novo no OPPO.
- **ACEITE PENDENTE DA L.4i (para o usuário, no celular), 2026-12-15:** o APK novo foi instalado no OPPO como
  "BlowsPerMinute" (o seu salvamento ficou; o app foi removido do aparelho ao fim da L.4j). **Na fúria (o robô cansado na pausa) todo toque agora é um soco**, com som e tranco de cabeça alternado e
  faísca; o toque que cai na batida **ou na meia batida** (janela de 60 ms) sai **"EM CHEIO!"** e vale o dobro; o teto
  é de 4 socos por batida que tiram vida. **O que fazer:** jogar uma luta até a fúria com cada um dos três adversários,
  com um dedo só, e tentar tanto tocar no tempo quanto martelar. **O que responder:** "a fúria está boa" ou o que
  faltou (martelar ganha demais? o "em cheio" é claro? o tranco da cabeça e a faísca ajudam? a dica "TOQUE! NA BATIDA,
  DOBRO!" se lê?).
- **L.4k, conferida por captura no OPPO em 2026-12-15 (sessão da L.4i):** nos três adversários a luta segue legível sem o
  anel (trilha, ensaio laranja do punho e cor do golpe). Ressalva: no Pistão a luva dele cobre parte da trilha e do HUD
  em alguns quadros. **Falta o usuário jogar** e dizer "legível" ou o que faltou.
- **ACEITE PENDENTE DA L.4h (para o usuário, no celular), 2026-12-15:** o APK novo está instalado no OPPO como
  "BlowsPerMinute" (o seu salvamento ficou). Pelo seu pedido de menos poluição visual, **o sinal grande do meio da tela e
  os selos ligados sobre os punhos saíram**: no lugar, uma **trilha** sob o "ROUND", acima da cabeça do robô (no
  aquecimento, acima do saco): o alvo fica à esquerda com a faixa da janela de acerto, os golpes chegam pela direita
  (quatro batidas à frente, cada um com a cor e a forma do gesto) e **tocam o alvo na hora exata**; quatro luzinhas sob
  o alvo contam 1-2-3-4 (a do primeiro tempo é branca); barra grossa liga dois golpes de meia batida e fio fino liga os
  de batida seguinte. O ensaio do robô e o anel no punho continuam. **O que fazer:** abrir o aquecimento no saco e jogar
  uma luta com cada um dos três adversários. **O que responder:** "a trilha marca o tempo e não polui" ou o que ainda
  atrapalha (o anel e o ensaio ainda poluem? a trilha atrapalha a ver o robô? a janela do alvo é clara?).
- **ACEITE PENDENTE DA L.4g (para o usuário, no celular), 2026-12-15:** o APK novo está instalado no OPPO como
  "BlowsPerMinute" (o seu salvamento ficou). Cada gesto agora tem a sua cor e a sua forma em todo sinal: **verde com
  círculo = aparar (toque); roxo com seta para o lado, azul-claro com seta para baixo e rosa com seta para cima =
  esquivar**; o selo aparece também sobre o punho do robô (no ensaio e com o anel), e golpes que vêm juntos ficam
  ligados (barra grossa = meia batida, fio fino = batida seguinte). **O que fazer:** jogar uma luta com cada um dos três
  adversários. **O que responder:** "as cores e as formas ajudam" ou o que confunde (qual cor, em qual momento).
- **ACEITE PENDENTE DA L.5b (para o usuário, no celular), 2026-12-14:** (1) na página privada https://claude.ai/artifact/VuHTx1E7fwdZU2YbBFuLhZ, ouvir a faixa 3
  e aprovar ou trocar o **nome** (provisório: Pião) e o **desenho**; (2) no OPPO, em "BlowsPerMinute", tocar no botão
  "ADVERSÁRIO" até o PIÃO e jogar. **O que responder:** "aprovado" ou o que mudar; e se as sequências de ganchos e o
  golpe rasteiro (deslize para cima) são claros e justos.
- **ACEITE PENDENTE DA L.5a (para o usuário, no celular), 2026-12-14:** (1) na página privada
  https://claude.ai/artifact/JDVnEjGMCAd2DPk8bWqD3F, ouvir a faixa 2 e aprovar ou trocar o **nome** (provisório:
  Pistão) e o **desenho**; (2) no OPPO, em "BlowsPerMinute", tocar no botão "ADVERSÁRIO" em "COMO LUTAR" (ou no
  resultado) e jogar. **O que responder:** "aprovado" ou o que mudar; e se os golpes por cima e os pares rápidos são
  claros e justos.
- **ACEITE PENDENTE DA L.4e (para o usuário, no celular), 2026-12-14:** o APK novo está instalado no OPPO como
  "BlowsPerMinute" (instalação nova: o aquecimento pode aparecer de novo). **O que fazer:** jogar algumas lutas. **O que
  responder:** "agora todo toque responde" ou em que momento um toque ainda sumiu sem aviso.
- **Pedido ao kit (K.x), da L.4e:** o `GestureInput` ler mais de um dedo (hoje o segundo toque simultâneo é ignorado).
- **ACEITE PENDENTE DA L.4d (para o usuário, no celular), 2026-12-09:** o APK para o amigo está em
  `C:\temp\lutador\BlowsPerMinute-teste-amigo.apk` e o mesmo APK ficou instalado no OPPO, **sem calibração salva** (como
  numa primeira abertura). Agora o aquecimento no saco é obrigatório (sem "pular") até uma calibração valer; antes dele,
  uma página explica o que fazer; no saco, contador de toques, aviso de toque fora do tempo e, se for recusado, o motivo
  e "TENTAR DE NOVO"; depois, a página "COMO LUTAR" com os sinais reais (verde aparar, azul-escuro esquivar, ensaio,
  anel, contra-ataque, fúria) e os botões "LUTAR!" e "REFAZER AQUECIMENTO". **O que fazer:** abrir "BlowsPerMinute" no
  OPPO, ler as telas como se nunca tivesse visto o jogo e passar pelo saco; se gostar, enviar o APK ao amigo. **O que
  responder:** "as telas explicam" ou o que ficou confuso (e em qual tela).
- **Observação da L.4d:** o Android restaura o save pelo backup automático numa reinstalação (visto no OPPO: depois de
  desinstalar e instalar, "latency saved True"); para o amigo (instalação nova) não muda nada. [I] Num celular novo
  restaurado de outro, a calibração do aparelho antigo valeria: rever `allowBackup` ou guardar o modelo com a
  calibração antes da loja (L.8).
- **ACEITE PENDENTE DA L.4c (para o usuário, no celular), 2026-12-09:** o APK novo está instalado no OPPO como
  "BlowsPerMinute". Pelo seu pedido ("cada ataque tem que ter sua cor"), o punho do ensaio, o anel e o sinal na tela
  agora têm **uma cor por ação**: **verde = aparar (toque)**, **azul-escuro = esquivar (deslize)**; o lado do golpe é o
  punho que acende e a seta do sinal. **O que fazer:** jogar algumas lutas. **O que responder:** "a cor deixa claro
  aparar × esquivar" ou "ainda confunde" (e onde). A resposta da L.4b ("agora acompanho"/"ainda me perco") vale junto.
- **Observação da L.4f (crash no primeiro lançamento):** no OPPO, o primeiro lançamento logo depois de um
  `adb install -r` fechou uma vez com `UnityFoldingFeaturesWrapper.init() should be called only once` (código do
  Unity, na criação da atividade). Os lançamentos seguintes e a fazenda não fecharam. [I] Atividade recriada no mesmo
  processo; conferir antes da loja (L.8). Log em `C:\temp\lutador\l4f-crash-launch.txt`.
- **Kit em uso:** `studiokit` 0.36.1 (K.29, executor da fazenda; L.4a-f compilada com o kit em c75d018) e `studiocast` 0.5.0 (pasta ao lado). Nada do jogo espera entrega nova do kit.
- **Pedido ao kit, junto da próxima entrega K:** pôr os termos deste jogo na lista de isolamento do `TestProject` do
  kit (T1; a lista do jogo é `Assets/Editor/StudioKitIsolationTerms.txt`). Este repositório não escreve no kit.
- **ESTUDO DE 2026-12-15 (para o usuário, no celular):** depois de jogar, o usuário pediu um sinal visual da hora certa
  com as próximas notas, uma cor por golpe e uma fúria mais livre. O estudo está em
  [`estudo-ritmo-visual.md`](estudo-ritmo-visual.md) e as opções, animadas e tocáveis, na página privada
  https://claude.ai/artifact/4nnt8qtDSWbD48b1HHCnix. **O que responder:** uma letra para cada ficha (D10 indicador,
  D11 cores, D12 fúria). Com as respostas, entram as entregas sugeridas L.4g (cores), L.4h (trilha, primeira etapa) e L.4i e L.4j
  (fúria, em duas etapas), de preferência antes da L.5c. Nada foi implementado.
- **Decisões pendentes do usuário:** **D10, D11 e D12** (estudo acima) e D1 nome na loja e application ID definitivo
  ([`decisoes.md`](decisoes.md#pendentes)). Já decididas: D2 (direção de arte), D3 (Brasil e Portugal em foco, loja
  traduzida e aberta ao mundo), D4 (gate no OPPO com folga), D5 (chefe em duas fases), D7 (gate enxuto na fazenda, só
  nos marcos), D9 (ensaio do robô e anel de tempo); a D6 foi encerrada pela D7 e a D8 pela T26.
- **ACEITE PENDENTE DA L.4 (para o usuário, no celular), preparado em 2026-12-09:** o APK novo (L.4a) está instalado no
  OPPO como "BlowsPerMinute" (validado: configuração, EditMode 44/44, isolamento e build PASS; abriu direto na luta,
  sem queda, sem erro no logcat). **O que fazer:** abrir "BlowsPerMinute"; fazer o aquecimento no saco (calibração);
  você e a esposa jogam 10 lutas cada. **O que observar:** (1) é divertido, dá vontade de jogar de novo? (2) ficou
  claro quando aparar (toque) e quando esquivar (deslize)? (3) os toques parecem no tempo da música (antes ficavam
  ~60 ms adiantados)? **O que responder:** "divertido" ou "não divertido" (cada um), mais uma frase em cada ponto
  (claro/confuso; no tempo/adiantado/atrasado). Se não for divertido, o projeto para aqui. Os números das lutas ficam
  em `lutas.csv` (`adb shell run-as com.jungledegree.blowsperminute.dev cat files/lutas.csv`). O ajuste de janelas,
  preparo, vibração e contra-ataque só vem depois das respostas.
- **Aceite da L.4a:** na fazenda (L.4a-f, 2026-12-09): Galaxy A36 5G e Pixel 9 aprovados no critério da D7, o robô
  vence, capturas conferidas; Galaxy A06 reprovado (~57 por segundo), ficha D8. Falta só o que pede mão humana: o
  playtest da L.4 no OPPO.
- **Aceite da L.3:** o usuário jogou 5 lutas no OPPO em 2026-12-09 (todas derrota, toques ~60 ms adiantados); o que
  ele sentiu virou a L.4a. A escuta da faixa 1 continua na página privada
  https://claude.ai/artifact/UQom4eLuTNf44TPj5MFrZG. Os números de cada luta saem por
  `adb shell run-as com.jungledegree.blowsperminute.dev cat files/lutas.csv`.
- **O que vai exigir o usuário:** ouvir cada faixa (L.5); D1 antes da loja; enviar ao Play Console e ao AdMob (L.9,
  sempre dele).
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
  EditMode 44/44, robôs de pauta e isolamento PASS). ~~L.4a-f~~ aceite da L.4a na fazenda: luta pelo robô nos três
  aparelhos da D7, A36 e Pixel 9 aprovados, A06 a ~57 por segundo (ficha D8), luta sem alocação e um rótulo por vez
  (2026-12-09). ~~L.4b~~ ensaio do robô e anel de tempo (D9, T22; EditMode 49/49, robôs de pauta e isolamento PASS,
  60 fps no OPPO; 2026-12-09). ~~L.4c~~ cor do ensaio por ação (verde aparar, azul esquivar; EditMode 50/50;
  2026-12-09). ~~L.4d~~ aquecimento obrigatório e explicação na tela (T24; EditMode 55/55; 2026-12-09). ~~L.4~~ playtest: o usuário decidiu seguir com o projeto (2026-12-14). ~~L.4e~~ toques que não contam (T25; EditMode 72/72; 2026-12-14). ~~L.4f~~ gate da D7 antes da L.5: alocação zerada e os três
  aparelhos aprovados na fazenda (T26; 2026-12-14). ~~L.5a~~ o adversário 2, Pistão: modelo, faixa 2, golpe por cima e escolha do adversário (T27; EditMode 76/76, robôs de pauta e isolamento PASS; 2026-12-14). ~~L.5b~~ o adversário 3, Pião: modelo, faixa 3 e golpe rasteiro (T28; EditMode 79/79 e isolamento PASS; 2026-12-14). ~~L.4g~~ cores e formas por gesto (D11, T29; EditMode 91/91, isolamento PASS, OPPO p95 16,54 ms e alocação 0; 2026-12-15). ~~L.4h~~ trilha de batidas nos três adversários e no aquecimento, no lugar do sinal do meio e dos selos dos punhos (D10 com ajuste, T30; EditMode 98/98, isolamento PASS, OPPO p95 16,54 ms nos três e alocação 0; 2026-12-15). ~~L.4k~~ sem o anel sobre o punho (T31; 2026-12-15). ~~L.4i~~ fúria em toque livre, "em cheio" na meia batida (D12 B, T32; EditMode 101/101, isolamento PASS, OPPO p95 16,54 ms em Pistão e Pião, alocação 0; Rebite e captura na L.4j; 2026-12-15). ~~L.4j~~ bateria dobrada na pausa, quinta camada "Fúria" nas três faixas (D12 B etapa 2, T33; EditMode 102/102, isolamento PASS, OPPO p95 16,54 ms nas três e alocação 0; escuta pendente; 2026-12-15).
- **Pedido ao kit (K.x), junto da próxima entrega K:** o `scene-measure-run.sh` amostrar também depois do impulso de
  abertura do Android (espera ≥ 40 s) e dizer em que núcleos o Unity rodou; hoje a espera padrão de 8 s mede só o
  aparelho acelerado (T14).
- **Pedido ao kit (K.x), da T21:** o `result.json` do executor da fazenda registrar a taxa da tela e o período de
  vsync do aparelho.
- **Pedido ao kit, para a L.5:** mapa de andamento no `BeatMap` (o chefe acelera de parte em parte; hoje o kit tem um
  andamento por música, T69 do kit).
- **Ordem:** ~~L.0~~ → ~~L.1~~ ficha de arte → ~~L.2~~ cena de palco → ~~L.3~~ fatia jogável (a "primeira versão") → ~~L.4a~~
  ajuste de sensação → ~~L.4a-f~~ aceite na fazenda → ~~L.4b~~ ensaio e anel → ~~L.4c~~ cor por ação → ~~L.4d~~ aquecimento e explicação → L.4 playtest
  (ponto de decisão), ~~L.4e~~ toques que não contam e ~~L.4f~~ gate na fazenda → L.5 adversários 2–5 e o chefe (~~L.5a~~ Pistão, ~~L.5b~~ Pião) → L.6 progressão e economia → L.7 monetização e medição → L.8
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

### L.4a-f — Aceite de aparelho da L.4a na fazenda

- **Repositório:** este. **Sessões:** 1. **Depende de:** L.4a e o kit 0.36.1 (K.29, executor da fazenda). **Origem:**
  pedido do usuário em 2026-12-09 de testar já na fazenda do Google, fora dos marcos da D7 (decisão D7a).
- **Escopo:** ligar o jogo ao executor da fazenda do kit (`DeviceRunRecorder`): com os extras da corrida, o APK de
  desenvolvimento abre direto numa luta jogada pelo robô, mede depois de 10 s de aquecimento e chama `Finish()` quando
  o resultado aparece; sem os extras, abre normal. Rodar nos três aparelhos da D7 com o critério dela e conferir as
  capturas dos sinais da L.4a contra a lista "low-cost".
- **Aceite:** configuração, EditMode, isolamento e APK passando; nos três aparelhos, quadro p95 ≤ 16,7 ms, nenhum
  > 50 ms, < 5% perdidos, sem alocação por quadro, app sem fechar (PSS só alarme em 450 MB), robô vencendo (2 de 3 rodadas);
  capturas sem nada da lista "low-cost" (serrilhado das cordas em 720p no A06 incluso).
- **Feito (2026-12-09):** kit em 0.36.1; `DeviceRunRecorder` na cena (objeto "Device Run", montado pelo
  `StageBuilder`), `FightDirector` com a corrida = robô (cada golpe da pauta respondido no tempo), sem gravar nada do
  jogador e `Finish()` no resultado; `StageBoot` não liga a sonda do dia a dia (`DevFrameTimingProbe`) durante a
  corrida; `FightHud.Prewarm` (textos e peças escondidas preparados na carga) e um rótulo por vez no `FightHud.Pop`
  (T20); veredito do p95 na precisão de 16,7 (T18); escala de renderização adaptativa tentada no A06 e desfeita (T19).
  Abertura normal conferida no OPPO (sem corrida; app removido).
- **Resultado:** PASS configure; EditMode 44/44; isolamento PASS; APK PASS. Fazenda, uma luta inteira por rodada
  (vitória por nocaute em ~54 s; medidos ~44 s depois do aquecimento), aparelhos `a06-35`, `a36xq-35`, `tokay-35`:

  | Rodada | Aparelho | p95 quadro | > 50 ms | perdidos | PSS máx | alocação | CPU p95 | GPU p95 | veredito |
  |---|---|---|---|---|---|---|---|---|---|
  | 1 | Galaxy A06 | 17,648 | 1 | 0,28% | 353 MB | 13 quadros | 8,9 | 17,4 | reprova |
  | 1 | Galaxy A36 5G | 16,668 | 0 | 0% | 341 MB | 13 quadros | 5,7 | 8,6 | reprova |
  | 1 | Pixel 9 | 16,726 | 0 | 0% | 382 MB | 13 quadros | 7,7 | 3,1 | reprova |
  | 2 | Galaxy A06 | 17,713 | 0 | 0,32% | 366 MB | 0 | 8,5 | 17,2 | reprova |
  | 2 | Galaxy A36 5G | 16,668 | 0 | 0% | 340 MB | 0 | 5,6 | 8,5 | **passa** |
  | 2 | Pixel 9 | 16,723 | 0 | 0% | 385 MB | 0 | 4,3 | 5,5 | **passa** (T18) |
  | 3 | Galaxy A06 (escala 0,8) | 17,661 | 4 | 0,88% | 355 MB | 0 | 10,6 | 17,3 | reprova |
  | 3 | Galaxy A36 5G | 16,667 | 0 | 0% | 343 MB | 0 | 5,7 | 8,6 | **passa** |
  | 3 | Pixel 9 | 16,702 | 0 | 0,08% | 386 MB | 0 | 4,0 | 5,5 | **passa** (T18) |

  Galaxy A36 5G e Pixel 9 **aprovados** (2 de 3; a rodada 1 reprovou nos três pela alocação da sonda e dos textos,
  corrigida na T20). Galaxy A06 **reprovado** nas três: quadro fixo em 17,6 ms (~57 por segundo) com ou sem a escala
  0,8; a correção do item 5 da D7 não resolveu e o caso foi à ficha **D8**. Comandos (na pasta do pacote do kit):
  `python Tools~/devicerun/devicerun.py run --app <APK> --test C:\temp\devicerun\devicerun-test.apk --package
  com.jungledegree.blowsperminute.dev --devices a06-35,a36xq-35,tokay-35 --warmup 10 --seconds 150 --shots
  9+18+30+40+50+53 --label l4a-fN --timeout-min 10 --out C:\temp\lutador\farm-rN --criteria
  "frame_p95_ms<=16.7,frames_over_50==0,missed_pct<5,alloc_frames==0,crashed==0" --pss-alarm-mb 450`; o veredito da T18
  por `devicerun.py verdict --results C:\temp\lutador\farm-rN\files --criteria "frame_p95_ms<16.75,..."`. Resultados
  e capturas em `C:\temp\lutador\farm-r1..r3`. Diagnóstico da alocação no OPPO com os mesmos extras
  (`am start ... --es devicerun 1 --es devicerun.warmup 10 --es devicerun.seconds 150`): 13 → 0 quadros.
  Capturas (A06 e Pixel 9, rodada 3): cartão "GOLPE NOVO: DIRETO", sinais "TOQUE!" e "DESLIZE!" com seta, "PERFEITO!" e
  "CONTRA! -4" legíveis, Rebite amassado e de olhos de raiva, fúria de tela inteira; cordas em 720p sem serrilhado
  visível; nada da lista "low-cost". O que o robô não cobre (toque, calibração, som no aparelho) segue no playtest da
  L.4 no OPPO.

### L.4b — Ensaio do robô e anel de tempo

- **Repositório:** este. **Sessões:** 2. **Depende de:** L.4a. **Origem:** playtest da L.4 no OPPO (2026-12-09): o
  usuário achou "jogável e legal", mas se perde depois do 3º ou 4º golpe das sequências; escolheu a D9 (ensaio e anel).
- **Escopo:** antes de cada frase, um compasso de ensaio (o punho acende no ritmo, um som por tipo) e a frase no
  compasso seguinte; um anel sobre o punho que vai bater, fechando na batida; capangas ensaiam tudo, o chefe cada vez
  menos (campo pronto para a L.5). Desenho na T22.
- **Aceite:** configuração, EditMode, isolamento e robôs de pauta passando; no OPPO, APK novo instalado e deixado
  instalado, uma luta conferida, capturas do ensaio e do anel conferidas contra a lista "low-cost", 60 fps numa medida
  simples; sons novos na página privada de escuta. Fica para o usuário: jogar de novo e dizer se agora acompanha as
  sequências.
- **Feito (2026-12-09):** pauta com 12 compassos de ensaio (`blowsperminute.song/2`), `SongDefinition.Rehearsal` e
  validação, `RehearsalRule`/`ringBeats`/cor do ensaio no `OpponentDefinition`, `RehearsalPlan` e `TimingRings`
  (puras), `StrikeRings` (pool de 6 anéis), brilho dos punhos no `OpponentRig`, quatro sons `Efeito_Ensaio*`, modelos
  `anel_tempo` e `rebite_punho_brilho_*`, Rebite com vida 110 e stamina 20, momentos "ensaio" e "anel",
  `RehearsalTests` (5 testes).
- **Resultado:** PASS configure; EditMode 49/49; isolamento PASS; robôs de pauta PASS (2 pautas, 20 sementes, 0
  falhas); PASS android build. No OPPO (`3B161Q017KU00000`), APK instalado e **deixado instalado**; capturas
  `-bpmMoment ensaio` (punho direito aceso em ciano com contorno de tinta, braço esboçando o preparo, olhos frios) e
  `-bpmMoment anel` (anel dourado com aro de tinta e dentes sobre o punho do direto) em `C:\temp\lutador\l4b_*.png`,
  sem nada da lista "low-cost". Luta inteira pelo robô com os extras da corrida (`am start -n
  com.jungledegree.blowsperminute.dev/com.unity3d.player.UnityPlayerGameActivity --es devicerun 1 --es
  devicerun.warmup 10 --es devicerun.seconds 60`): nocaute em 52 s, 42 s medidos, quadro p50/p95/máx 16,54/16,54/16,56
  ms, 0 perdidos, CPU principal p95 4,7 ms, GPU p95 3,0 ms, **1 quadro com 24 bytes alocados** (na L.4a-f eram 0). [I]
  Provável primeira aparição de um texto do cartão depois da janela de aquecimento (a pauta mudou de lugar os cartões:
  direto da batida 6, gancho da 16); conferir e zerar antes do gate da D7 que antecede a L.5. Página de escuta
  atualizada (https://claude.ai/artifact/UQom4eLuTNf44TPj5MFrZG): faixa 1 com os compassos de ensaio e os quatro sons
  de ensaio no começo dos efeitos.

### L.4c — Cor do ensaio por ação

- **Repositório:** este. **Sessões:** 1. **Depende de:** L.4b. **Origem:** o usuário, depois de jogar a L.4b no OPPO: "o
  que achei complicado foi entender se o punho azul-claro significa desvie ou defenda, acho que cada ataque tem que ter
  sua cor". Antes, todo punho do ensaio acendia no mesmo azul-claro e só o anel mudava (dourado e azul, esse último
  parecido com o do ensaio); o sinal do HUD tinha um terceiro par (verde-água e laranja).
- **Escopo:** uma cor por ação, uma fonte só: `OpponentDefinition.parryColor`/`dodgeColor` e `ColorOf(FightKind)` valem
  para o punho do ensaio, o anel e o sinal e o cartão do HUD (`FightHud.UseStrikeColors`); sem constantes duplicadas.
  Verde (`#2FCB5B`, aparar) e azul-escuro (`#4F5BFF`, esquivar): longe do calor do preparo (amarelo e laranja), de
  brilhos muito diferentes e no eixo azul×amarelo, que o daltonismo comum preserva. O lado da esquiva já é legível sem
  cor nova: o punho que acende (o ensaio) e a seta do sinal. Troca da cor do punho só quando o tipo muda (`SetColor` no
  material já resolvido, sem alocação). Novo momento de captura "ensaio-esquiva" (batida 18,2).
- **Aceite:** configuração, EditMode, isolamento e robôs de pauta passando; no OPPO, APK novo instalado e deixado
  instalado, capturas do ensaio de aparar e do de esquivar conferidas contra a lista "low-cost". Fica para o usuário:
  jogar e dizer se a cor deixa claro aparar × esquivar.
- **Feito/Resultado (2026-12-09):** PASS configure; EditMode 50/50 (novo teste `EachActionHasItsOwnColourApartFromTheWindUpHeat`);
  isolamento PASS; PASS android build. No OPPO (`3B161Q017KU00000`), APK instalado e **deixado instalado**; capturas
  `ensaio` (punho verde), `ensaio-esquiva` (punho azul, anel verde do golpe seguinte) e `sinal-esquiva` (anel azul,
  sinal azul) em `C:/temp/lutador/l4c/`, sem nada da lista "low-cost". O gate de desempenho não foi refeito (só
  cores de material, sem alocação nova).

### L.4d — Aquecimento obrigatório e explicação na tela

- **Repositório:** este. **Sessões:** 1. **Depende de:** L.4c. **Origem:** o usuário (2026-12-09), antes de mandar o APK
  a um amigo: "deve ser obrigatório passar pelo saco de treino e explique na tela o que é esperado [...] pra uma pessoa
  aleatória o tutorial/sync tem que ser melhor."
- **Escopo:** aquecimento no saco obrigatório, sem pular, enquanto a saída de som atual não tiver calibração válida
  salva; recusado, diz o motivo e repete até valer; calibrado, a página de regras oferece "REFAZER AQUECIMENTO". Página
  de explicação antes do saco; contador e aviso de toque fora do tempo no saco; página "COMO LUTAR" com os sinais reais
  do jogo nas cores do adversário. Textos como dado (`GuideWords`), tudo pré-alocado, teste EditMode do fluxo.
- **Aceite:** configuração, EditMode, isolamento e robôs de pauta passando; no OPPO, desinstalar e instalar o APK
  (primeira abertura) e deixar instalado; capturas da explicação, do saco e das regras conferidas contra a lista
  "low-cost"; APK também em `C:\temp\lutador\BlowsPerMinute-teste-amigo.apk`. Fica para o usuário: dizer se as telas
  explicam.
- **Feito/Resultado (2026-12-09):** desenho na T24 (`WarmUpFlow` puro, `GuideScreen` com três páginas, `GuideWords`).
  PASS configure; EditMode 55/55 (novos em `GuideTests`: sem calibração o saco é obrigatório, recusa repete até valer,
  calibrado vai às regras e à luta, aviso de toque fora, textos completos); isolamento PASS; robôs de pauta (nos testes
  de luta) passando; PASS android build. No OPPO (`3B161Q017KU00000`): desinstalado e instalado; o backup automático do
  Android devolveu o save antigo e o jogo abriu nas regras (correto para quem já calibrou); apagados só os
  `shared_prefs` do nosso app (`run-as`), a abertura seguinte mostrou a explicação; tocando fora do ritmo pelo `adb`, o
  saco contou os toques e recusou com "FALTARAM TOQUES" e "TENTAR DE NOVO". Capturas `l4d-1-explicacao.png`,
  `l4d-2-saco.png`, `l4d-3-recusado.png` (e a das regras) em `C:\temp\lutador`, sem nada da lista "low-cost" (contorno
  escuro, sem degradê, três cores saturadas por tela no máximo). O aviso de toque fora não aparece numa captura (dura
  1,2 s; coberto pelo teste). APK deixado instalado, sem calibração salva; cópia `BlowsPerMinute-teste-amigo.apk`. O
  gate de desempenho não foi refeito (telas fora da luta; a luta não mudou).

### L.4e — Ajuste do playtest: toques que não contam

- **Repositório:** este. **Sessões:** 1. **Depende de:** L.4d. **Origem:** o playtest da L.4 (respostas na L.4, abaixo):
  "tinha momentos onde eu clicava e não contabilizava".
- **Escopo:** achar por que um toque não conta, corrigir o que for defeito e, para o que for toque fora da janela,
  ajustar como dado e dar retorno na tela (T25).
- **Aceite:** configuração, EditMode, isolamento, robôs de pauta e APK passando; APK novo no OPPO e em
  `BlowsPerMinute-teste-amigo.apk`. Fica para o usuário: jogar e dizer se ainda há toque que some sem aviso.
- **Feito/Resultado (2026-12-14):** Achados (T25): o golpe era dado como perdido com o dedo ainda no vidro; na fúria, 32 de 46 toques
  caíram fora da batida sem aviso; toque cedo demais, tarde demais, repetido ou no ensaio não mostrava nada; 10 respostas
  falharam por serem um pouco cedo (aparadas de −101 a −133 ms). Feito: `OpenTouch` segura o golpe, aparada boa de 100
  para 135 ms, avisos "CEDO!", "TARDE!", "JÁ FOI!", "É ENSAIO!" e "NA BATIDA!", toques sem efeito no `answers` (`N`).
  PASS configure; EditMode 72/72 (17 casos novos em `TouchTests`, com o defeito reproduzido); isolamento PASS; PASS
  android build. No OPPO: desinstalado (assinatura nova; registro salvo em `C:\temp\lutador`), instalado e deixado
  instalado, sem calibração; uma luta do robô com toques extras mostrou "É ENSAIO!" e "NA BATIDA!"
  (`l4e-avisos.png`). "CEDO!", "TARDE!" e "JÁ FOI!" só conferidos em teste; o gate de desempenho não foi refeito.

### L.4 — Playtest e sensação (ponto de decisão)

- **Repositório:** este. **Sessões:** 1.
- **Escopo:** acertar janelas, antecedência do preparo, força da vibração, peso do contra-ataque.
- **Aceite:** o usuário e a esposa jogam 10 lutas cada e dizem se é divertido. **Se não for, para-se aqui**, com 1
  luta feita, antes de produzir os outros adversários.
- **Respostas do playtest (2026-12-14, resumidas):** dá para entender sozinho (penou no início, depois ficou suave); dá
  para ler os golpes; o tempo da música estava certo; dá para acompanhar a sequência, "só senti que tinha momentos onde
  eu clicava e não contabilizava" (L.4e); vontade de jogar de novo: "fiquei curioso pra ver como seria o restante do
  jogo". **Aceite decidido pelo usuário em 2026-12-14: o projeto segue** ("Com certeza seguimos com o projeto.").

### L.4f — Gate da D7 na fazenda antes da L.5 (feita em 2026-12-14)

- **Repositório:** este. **Sessões:** 1. **Depende de:** L.4e e o executor da fazenda do kit (K.29). **Origem:** D7,
  item 4 (marco antes da L.5).
- **Escopo:** zerar o quadro com 24 bytes alocados visto na L.4b; rodar uma luta inteira pelo robô nos três aparelhos da
  D7; no A06, comparar com a cena vazia se o quadro ficar em ~17,6 ms (T21).
- **Aceite:** configuração, EditMode, isolamento e APK passando; alocação zero no OPPO; nos três aparelhos, o critério da
  D7 (p95 ≤ 16,7 ms na precisão da T18, nenhum quadro > 50 ms, < 5% perdidos, sem alocação por quadro, o
  app não fecha; PSS só alarme em 450 MB); no A06, o p95 julgado pelo período real da tela se a cena vazia der os mesmos ~17,6 ms (T21).
- **Feito:** a alocação era a primeira leitura de `.transform` do brilho do punho esquerdo, no primeiro ensaio dele (o
  Unity cria o objeto gerenciado de 24 bytes nessa hora; batida 25,85 da faixa 1). O `OpponentRig` guarda os dois
  transforms na carga. No OPPO (`3B161Q017KU00000`), com os extras da corrida: antes 1 quadro e 24 bytes, depois 0
  (2 554 quadros, p95 16,539 ms, máximo 16,558 ms, 0 perdidos).
- **Resultado:** PASS configure; EditMode 72/72; isolamento PASS; PASS android build. Fazenda, **uma rodada por
  aparelho, os três aprovados** (luta inteira, vitória por nocaute, ~42 s medidos depois de 10 s de aquecimento):

  | Aparelho | p50 / p95 / máx quadro (ms) | > 50 ms | perdidos | PSS máx | alocação | CPU p95 | GPU p95 | veredito |
  |---|---|---|---|---|---|---|---|---|
  | Galaxy A06 | 17,582 / 17,647 / 35,16 | 0 | 0,08% | 362 MB | 0 | 7,2 | 17,6 | **passa** (T21, T26) |
  | Galaxy A36 5G | 16,662 / 16,666 / 16,74 | 0 | 0% | 342 MB | 0 | 5,8 | 8,6 | **passa** |
  | Pixel 9 | 16,675 / 16,718 / 17,00 | 0 | 0% | 386 MB | 0 | 4,0 | 5,5 | **passa** (T18) |
  | A06, cena vazia | 17,580 / 17,650 / 35,14 | 0 | 0,06% | não julgado | 0 | 4,1 | 7,6 | período da tela |

  Comandos (na pasta `Tools~/devicerun` do kit, com a pasta `bin` do gcloud no PATH):
  `python -u -B devicerun.py run --app C:\temp\lutador\BlowsPerMinute-l4f.apk --test C:\temp\devicerun\devicerun-test.apk
  --package com.jungledegree.blowsperminute.dev --devices a06-35,a36xq-35,tokay-35 --warmup 10 --seconds 150 --shots
  9+18+30+40+50+53 --label l4f-r1 --timeout-min 10 --out C:\temp\lutador\farm-l4f-r1 --criteria
  "frame_p95_ms<16.75,frames_over_50==0,missed_pct<5,alloc_frames==0,crashed==0" --pss-alarm-mb 450` (o APK de teste sai
  de `build_test_apk.py`); cena vazia: o mesmo comando com `--app C:\temp\lutador\l4f-empty.apk --devices a06-35
  --seconds 40 --label l4f-vazia --out C:\temp\lutador\farm-l4f-empty` (APK de uma cena só com câmera, o
  `DeviceRunRecorder` e 60 fps, gerado por um script temporário que não fica no repositório); veredito do A06:
  `python -B devicerun.py verdict --results C:\temp\lutador\farm-l4f-r1\files --criteria "frame_p95_ms<17.65,..."`.
  Capturas (18, seis por aparelho) sem nada da lista "low-cost". OPPO: APK de desenvolvimento instalado para o
  playtest; `lutas.csv` copiado antes para `C:\temp\lutador\lutas-antes-L4f.csv`.

### L.4g — Cores e formas por gesto (feita em 2026-12-15)

- **Repositório:** este. **Sessões:** 1. **Depende de:** D11 (A, decidida pelo usuário em 2026-12-15). **Origem:**
  [`estudo-ritmo-visual.md`](estudo-ritmo-visual.md), seção 4.
- **Escopo:** aparar = verde com círculo, lado = roxo com seta lateral, abaixar = azul-claro com seta para baixo, pular =
  rosa com seta para cima, de uma fonte só, em todo sinal (ensaio, anel, sinal do meio, cartões e "COMO LUTAR") e nos três
  adversários; par e sequência ligados (barra grossa e fio fino), sem cor nova; vermelho e branco reservados.
- **Aceite:** configuração, EditMode (com o teste de distância de cor), isolamento e APK passando; capturas no OPPO dos
  três adversários conferidas contra o amarelo e o laranja dos olhos e o vermelho de erro; 60 fps e alocação zero na luta
  pelo robô; o usuário diz se as cores e as formas ajudam (aceite humano).
- **Feito:** `AnswerLook` (cores e giro da seta), `StrikeLinks` (par e sequência), `SignalBadge` (o selo único) e
  `StrikeMarks` (selos e ligações sobre os punhos, pool de 8); `FightHud`, `GuideScreen`, `OpponentRig`, `StrikeRings`,
  `RehearsalPlan` e o `StageHud` do Editor leem a mesma fonte; `OpponentDefinition` perdeu as duas cores. O sinal do
  meio ganhou o selo do golpe seguinte quando ligado; a página "COMO LUTAR" mostra os quatro gestos e a ligação (textos
  das linhas 2 e 3 mudaram). Registro na T29.
- **Resultado:** PASS configure; EditMode 91/91; isolamento PASS; PASS android build. OPPO (extras da corrida, luta
  inteira do Rebite): 2 406 quadros, p95 16,540 ms, máx 16,559 ms, 0 perdidos, **alocação 0**, CPU p95 4,7 ms, GPU p95
  3,3 ms (a alocação inicial de 3 a 4 quadros era o primeiro desenho dos selos: aquecidos na carga). Capturas (Rebite,
  Pistão e Pião; sinal, ensaio, anel, cartões e "COMO LUTAR"): os quatro tons ficam longe do amarelo dos olhos e do
  laranja das luvas, do dourado de "PERFEITO!" e do vermelho de erro; o rosa é o mais perto do vermelho de erro (ver T29
  para os números e para o ciano do olho parado × azul-claro). Pior par para daltonismo: verde × azul-claro, 14,7
  (tritanopia, o tipo raro); a forma o separa. O app novo ficou instalado no OPPO para o usuário; `lutas.csv` não existia
  no aparelho antes.

### L.4h — Trilha de batidas (feita em 2026-12-15)

- **Repositório:** este. **Sessões:** 1. **Depende de:** D10 (A + C, decidida em 2026-12-15, com o ajuste do usuário
  depois de jogar a L.4g: a trilha substitui o sinal grande e os selos ligados). **Origem:**
  [`estudo-ritmo-visual.md`](estudo-ritmo-visual.md), seção 3.
- **Escopo:** trilha horizontal acima da cabeça do robô (no aquecimento, acima do saco), alvo fixo à esquerda com a
  janela de acerto, golpes chegando pela direita, quatro batidas à frente, quatro luzes contando 1-2-3-4; nos três
  adversários e no aquecimento; cada nota com a cor e a forma do `AnswerLook`; par (barra grossa) e sequência (fio fino)
  na própria trilha; saem o sinal do meio e os selos sobre os punhos.
- **Aceite:** configuração, EditMode (com os testes da trilha), isolamento e APK passando; capturas no OPPO sem bater nas
  barras do topo e com as quatro cores legíveis; a luta inteira pelo robô nos três adversários com p95 ≤ 16,7 ms e
  alocação 0; o usuário diz se a trilha marca o tempo sem poluir (aceite humano).
- **Feito:** `BeatTrail` (puro, sobre a pauta ou um toque por batida), `BeatTrailView` (pool de 12 notas e 12 ligações, alvo,
  janela e luzes), `StageHud`/`StageBuilder` (construção), `FightDirector` (luta e aquecimento); saíram `StrikeMarks`, o
  sinal do meio e `RehearsalPlan.LinkOf`; "COMO LUTAR" fala do alvo e da trilha; a instrução do saco subiu e o cartão de
  golpe novo desceu para baixo da trilha. Registro na T30 e o ajuste do usuário na D10.
- **Resultado:** PASS configure; EditMode 98/98; isolamento PASS; PASS android build. OPPO (extras da corrida, luta inteira
  pelo robô, nocaute nas três): Rebite 2 557 quadros, p95 16,537 ms, máx 16,553, 0 perdidos; Pistão 2 407, p95 16,538,
  máx 16,557, 0 perdidos; Pião 2 087, p95 16,539, máx 33,07 (1 quadro perdido, 0,05%); **alocação 0** nas três; CPU p95
  4,8 a 5,0 ms, GPU p95 3,3 a 3,4 ms; nenhuma exceção no logcat. Capturas (`C:\temp\lutador\l4h`): a trilha cabe entre a
  placa do "ROUND" e a cabeça do robô, sem tocar nas barras do topo; verde, roxo, azul-claro e rosa legíveis sobre a placa
  escura; a barra grossa e o fio aparecem entre as notas. O ensaio e o anel ficaram (decisão na T30): nas capturas não
  somam poluição nova. O app ficou instalado no OPPO para o usuário jogar (a remoção apagaria o salvamento dele).

### L.4k — Sem o anel sobre o punho (feita em 2026-12-15)

- **Repositório:** este. **Origem:** pedido do usuário depois de aprovar a trilha (L.4h).
- **Escopo:** remover o anel que fecha sobre o punho até o golpe, em todos os adversários e no aquecimento, com pool,
  dados, código morto e testes; manter o ensaio, a cor do punho, a trilha e o cartão de golpe novo.
- **Feito:** ver T31 (`TimingRings`, `StrikeRings`, `ringBeats`, modelo `anel_tempo`, momento `anel` e a regra do anel em
  "COMO LUTAR"); teste do anel trocado por um do `SideOf`.
- **Resultado:** PASS configure; EditMode PASS (98 testes); PASS engine isolation; PASS android build. **ACEITE PENDENTE:**
  instalar no OPPO quando o usuário avisar "conectado", jogar o Rebite e conferir que o golpe segue legível sem o anel.
  **Conferido em 2026-12-15 (L.4i):** APK instalado no OPPO e capturas dos três adversários (`C:\temp\lutador\cap\l4k_*`,
  aos 14 e 22 s do robô): sem anel, o golpe segue legível pela trilha, pelo ensaio e pela cor do punho; no Pistão a luva
  cobre parte da trilha e do HUD. Fica só o aceite humano.

### L.4i — Fúria em toque livre, etapa 1 (feita em 2026-12-15)

- **Repositório:** este. **Sessões:** 1. **Depende de:** D12 (B). **Origem:** [`estudo-ritmo-visual.md`](estudo-ritmo-visual.md), seção 5.
- **Escopo:** na pausa letárgica todo toque é um soco; o que cai na batida ou na meia batida (janela apertada, dado) sai
  "em cheio" e vale o dobro; teto de socos por batida como dado; só os "em cheio" calibram o atraso; a luta perfeita
  continua nocauteando na pausa; o robô reage a cada soco (tranco de cabeça alternado, faísca) sem alocar; um dedo basta.
- **Aceite:** configuração, EditMode (com os testes de nocaute e de janela), isolamento e APK passando; no OPPO a luta
  inteira pelo robô com p95 ≤ 16,7 ms e alocação 0; aceite humano da fúria.
- **Feito:** ver T32. `FightReferee.FuryTap` (grade de meia batida, `Blow` no lugar de `FuryMiss`, teto por batida),
  `FightTuning`/`OpponentDefinition` (`furyTightMs`, `furyMaxBlowsPerBeat`; dano 1 e 2; os três `.asset`), `FightMotion.BlowSide`,
  `OpponentRig` (tranco da cabeça e faíscas), `FightDirector` (robô soca em toda meia batida; "EM CHEIO!"), dica e regra
  de "COMO LUTAR".
- **Resultado:** PASS configure; EditMode 101/101 (nocaute nas três lutas com o robô de pauta, janela, teto e soco solto);
  PASS engine isolation; PASS android build. **OPPO CPH2791** (`lutar.sh <adv>`, extras `devicerun`, luta inteira pelo
  robô, nocaute): Pistão 2 423 quadros, p95 16,54 ms, máx 49,6 ms, 2 perdidos (0,08%), 0 acima de 50 ms, CPU p95 4,5 ms,
  GPU p95 3,4 ms, **alocação 0**; Pião 2 087 quadros, p95 16,54, máx 16,56, 0 perdidos, CPU p95 4,0, GPU p95 3,4, **alocação 0**;
  nenhuma exceção. **Rebite, medido na L.4j** (`lutar.sh Rebite`, nocaute): 2 556 quadros, p50 16,54 ms, p95 16,54 ms, máx
  33,1 ms, 0 acima de 50 ms, 1 perdido (0,039%), CPU p95 4,4 ms, GPU p95 3,3 ms, **alocação 0**, nenhuma exceção. A captura da fúria
  (`capturar.sh cap/furia.png 60 "-bpmOpponent Rebite -bpmMoment furia"`, em `C:\temp\lutador\cap\furia.png`) mostra
  "FÚRIA!", a tela laranja, o robô guardando com faíscas, o pop "EM CHEIO! −2", a dica "TOQUE! NA BATIDA, DOBRO!" e a vida do
  Rebite quase no fim. O erro de arranque `UnityFoldingFeaturesWrapper.init()` **não** voltou nas cerca de 8 partidas da L.4j
  (frequência 0; segue sendo corrida do reinício do Unity no aparelho, sem investigar).

### L.4j — Bateria dobrada na pausa, fúria etapa 2 (feita em 2026-12-15)

- **Repositório:** este. **Sessões:** 1. **Depende de:** L.4i, D12 (B). **Origem:** [`estudo-ritmo-visual.md`](estudo-ritmo-visual.md), seção 5.
- **Escopo:** cada faixa de luta ganha a camada "Fúria" (`<Faixa>_Fury.wav`: a bateria da pausa dobrada, muda fora dela, mesmo
  tamanho e mesma amostra de início); o jogo a liga só enquanto o adversário está letárgico (`FightScore.Lethargic`); a pausa que é
  só descanso continua calma.
- **Aceite:** configuração, EditMode, isolamento e APK passando; faixas conferidas pelo `song_check` do kit; no OPPO as
  três lutas pelo robô com p95 ≤ 16,7 ms, sem perdidos acima de 5% e alocação 0; escuta do usuário (regra 5).
- **Feito:** ver T33. `Tools/audio/camada_furia.py` (usada pelos três `faixa_*.py`), `SongDefinition.FuryLayer` (índice, −1 sem
  camada; validado), `SongImport` (camada `*_Fury.wav` do JSON), `StageBeat.SetFuryMusic` (volume 0/1 só na troca de estado),
  `FightDirector.FuryMusicWanted` (letárgico, ou um tempo antes da pausa com a energia zerada), `docs/licencas.md` e testes.
- **Resultado:** PASS configure; EditMode 102/102; PASS engine isolation; PASS android build. `song_check` PASS nas três
  faixas (camadas Drums, Fury, Harmony, Lead, Strike do mesmo tamanho). **OPPO CPH2791** (`lutar.sh <adv>`, luta inteira pelo
  robô, nocaute, 0 exceções): Rebite 2 556 quadros, p95 16,54 ms, máx 16,56 ms, 0 perdidos, alocação 0; Pistão 2 423 quadros,
  p95 16,54, máx 16,56, 0 perdidos, alocação 0; Pião 2 087 quadros, p95 16,54, máx 16,56, 0 perdidos, alocação 0; GPU p95
  3,3 a 3,4 ms. Não se ouviu nada na sessão: **escuta pendente** (aceite acima). O app foi removido do OPPO.

### L.5 — Adversários 2 a 5 e o chefe

- **Repositório:** este. **Sessões:** 4 a 5 (uma por adversário: modelo, rostos, faixa, frases).
- **Aceite de cada:** silhueta reconhecível a 1 cm; faixa aprovada na escuta; robôs de pauta dentro da faixa de
  vitória; gate.
- **L.5b — o adversário 3, Pião (feita em 2026-12-14, T28).** **Resultado:** modelo e faixa por script, golpe rasteiro
  com o herói pulando; configuração, EditMode 79/79 (robôs de pauta incluídos), isolamento e build PASS; capturas no
  OPPO em [`luta/piao-capturas.jpg`](luta/piao-capturas.jpg) e silhueta em
  [`luta/piao-silhueta.png`](luta/piao-silhueta.png). APK de ~178 MB. Pendente: o usuário (nome, desenho, escuta e jogo).
- **L.5a — o adversário 2, Pistão (feita em 2026-12-14, T27).** **Resultado:** modelo e faixa por script, golpe por cima
  com o herói abaixando, elenco como dado e botão de troca; configuração, EditMode 76/76, robôs de pauta, isolamento e
  build PASS; capturas no OPPO em [`luta/pistao-capturas.jpg`](luta/pistao-capturas.jpg) e silhueta em
  [`luta/pistao-silhueta.png`](luta/pistao-silhueta.png). Pendente: o usuário (nome, desenho, escuta e jogo). O gate da
  D7 volta depois do chefe.

- **L.5c — o adversário 4, o malandro (feita em 2026-12-15, T37).** **Feito:** modelo por script
  (`Tools/blender/malandro.py`: casaco longo, lenço, chapéu de aba larga, luvas laranja), faixa 4 sintetizada pelo kit (funk, 132 BPM,
  `Tools/audio/faixa_malandro.py`), a **finta** (juiz, pauta, ensaio `Efeito_EnsaioFinta`, cartão, cruz branca no sinal, avisos "NÃO CAIU!"
  e "CAIU NA FINTA!"). **Resultado:** configuração PASS, EditMode 108/108, robôs de pauta PASS (5 pautas), isolamento PASS, build PASS;
  OPPO (`-bpmOpponent malandro`): p95 16,538 ms, máx 33,07 ms, 0 > 50 ms, alocação 0; capturas em
  [`luta/l5c-malandro-oppo.png`](luta/l5c-malandro-oppo.png); app removido do aparelho. **Pendente: o usuário** (escutar, nome, desenho,
  jogar a finta). A M.3 trocou o funk sintetizado pelo de IA.

- **L.5d — o adversário 5, o martelo (feita em 2026-12-15, T38).** **Feito:** modelo por script (`Tools/blender/martelo.py`: bigorna com chifre na cabeça, corpo largo e baixo, marretas laranja, cinto de perigo), faixa 5 sintetizada pelo kit (dubstep, 140 BPM, `Tools/audio/faixa_martelo.py`, 31 compassos = 53,143 s, 24 golpes), golpe pesado como **dado do adversário** (preparo 2 batidas, dano 2, custo de esquiva 2, só esquiva). **Resultado:** configuração PASS, EditMode 112/112, robôs de pauta PASS (6 pautas), isolamento PASS, build PASS; OPPO (`-bpmOpponent martelo` + `devicerun`, luta inteira): p95 16,538 ms, máx 16,559 ms, 0 > 50 ms, 0 perdidos, alocação 0, CPU main p95 4,02 ms, GPU p95 3,22 ms, PSS 496 MB (acima do alarme de 450 MB, que só avisa); capturas em [`luta/l5d-martelo-oppo.png`](luta/l5d-martelo-oppo.png) e [`luta/l5d-martelo-preparo-oppo.png`](luta/l5d-martelo-preparo-oppo.png); app removido do aparelho. **Pendente: o usuário** (escutar, nome, desenho, golpe pesado). A M.3 trocou o dubstep sintetizado pelo de IA (`faixa_martelo.py` saiu).

- **L.5e — o chefe, Rei Sucata (feita em 2026-12-15, T40).** **Feito:** modelo por script (`Tools/blender/rei.py`, com seis peças de armadura), faixa 6 sintetizada pelo kit (`Tools/audio/faixa_rei.py`, 124 BPM, 60 s, 42 golpes, cinco camadas), gancho de armadura no `OpponentRig`/`FightDirector`, adversário `Rei` como dado (vida 120). **Resultado:** configuração PASS, EditMode 115/115, isolamento PASS, build PASS; OPPO (`-bpmOpponent Rei`, luta inteira): p95 16,539 ms, máx 16,559 ms, 0 > 50 ms, 0 perdidos, alocação 0; capturas em [`luta/l6-rei-fase1-oppo.png`](luta/l6-rei-fase1-oppo.png) e [`luta/l6-rei-fase2-oppo.png`](luta/l6-rei-fase2-oppo.png); app removido. **Pendente: o usuário** (escutar, nome, desenho, jogar as duas fases). O gate da D7 **não** foi rodado.

### L.6 — Progressão e economia

- **Repositório:** este. **Sessões:** 1 a 2.
- **Escopo:** escada de 18 lutas, estrelas, moedas, loja de faixas e chapéus, save.
- **Aceite:** save validado e teste de compatibilidade; relatório de economia (lutas até cada compra).
- **Feita em 2026-12-16 (T43).** **Feito:** `Runtime/Progress/` (`Ladder`, `FightReward`, `ShopCatalog`, `PlayerProfile`, `ProfileStore`), `FightTuning.WithLifePercent`, `FightDirector` escolhe a luta pela escada e grava o save no fim de cada luta jogada pelo jogador, `ResultScreen` mostra as moedas e a luta liberada. **Resultado:** configuração PASS, EditMode 163/163 (39 casos novos em `ProgressTests`, com os textos `BPM1` congelados), isolamento PASS; **APK não gerado** (licença do Unity, exit 198 em 4 tentativas, depois de configuração/testes/isolamento passarem na mesma sessão; sem Unity Hub aberto). Relatório em [`economia.md`](economia.md): primeira compra em 2 a 4 lutas, loja inteira (2970 moedas) em 40 a 94 lutas conforme a habilidade. Sem fazenda e sem OPPO (não pedidos).

### L.7 — Monetização e medição

- **Repositório:** este. **Sessões:** 1.
- **Escopo:** continuar, dobrar, intersticial com ritmo, consentimento, eventos.
- **Aceite:** com ids de teste do Google no aparelho: derrota → anúncio → volta na parte certa, em sincronia (erro
  ≤ 2 ms); a música pausa e retoma no anúncio; nenhum id real em APK.
- **Feita em 2026-12-16 (T44).** **Feito:** `Runtime/Monetization/AdsFlow.cs`, `FightScore.Revive`, `FightReferee.ContinueFrom`, `PlayerProfile.AddDoubling`, travas de música em `StageBeat`, botões no resultado, objeto "Ads" no `StageBuilder`, ids de teste em `Data/AdUnits.asset`. **Resultado:** PASS configure; EditMode 167/167; PASS engine isolation; robôs de pauta PASS (7 pautas); PASS android build (limpa a pendência da L.6). **ACEITE PENDENTE:** o teste em aparelho (anúncio de teste, sincronia ≤ 2 ms, pausa e retomada) e o K.x 1 (id real do kit no APK). Detalhes e pedidos K.x na T44.

### L.7b — Reforma da luta

- **Repositório:** este. **Sessões:** 1 (entrega sem número, pedida pelo usuário depois de testar a L.7).
- **Escopo:** tirar o anúncio de continuar; stamina real do adversário; fúria pela stamina; golpe grande por bater no tempo e a trilha marcando o tempo; luta que só acaba por nocaute ou derrota (a música repete). Vale para todos os adversários.
- **Aceite:** testes de EditMode do defeito de origem, da fúria por stamina, das passadas e de que "só defender" termina; no aparelho, os passos do Painel.
- **Feita em 2026-12-16 (T46).** **Feito:** `FightReferee` (fúria por stamina, passadas, `Skipped`), `FightScore` (`BeginFury/EndFury`, exaustão, estrelas pelos corações), `OpponentDefinition.furyExhaustion`, `FightDirector` (repete a música, tique por batida, sem golpes na fúria), `AdsFlow`/`ResultScreen`/`StageHud` sem o botão de continuar, `Efeito_Compasso.wav` (síntese própria). **Resultado:** PASS configure; EditMode 177/177 (15 testes novos ou reescritos em `FightTests`, incluindo o robô perfeito contra os 6 adversários e o robô que só defende); PASS engine isolation; PASS android build. **Não verificado:** nada em aparelho; a escuta do tique.

### L.7c — Trilha na fúria e chefe parado depois dela

- **Repositório:** este. **Sessões:** 1 (correção pedida pelo usuário depois de jogar o APK da L.7b).
- **Escopo:** trilha de notas do alto na fúria, como a da calibração, no relógio de áudio; achar a causa do chefe parado ~5 s depois da fúria e corrigir.
- **Aceite:** teste de EditMode que reproduz a espera ociosa e prova o conserto; no aparelho, os passos do Painel.
- **Feita em 2026-12-16 (T47).** **Feito:** `BeatTrail.Collect` e `BeatTrailView.Show` com recorte `[de, até)`; `FightDirector.ShowFightTrail` (na fúria, trilha de uma nota por batida só do trecho `FuryStartBeat..FuryEndBeat`, janela justa `furyTightMs` no alvo; fora dela, a da pauta); `Runtime/Fight/PauseFill.cs` e `SongDefinition.ReadChart` (a Pausa recebe os golpes das batidas anteriores); `FightDirector.ScheduleFilledStrikes` (som do tipo, agendado com a música). **Validação:** PASS configure; EditMode 187/187 (novos: `PauseFillTests`, recorte da trilha; ajustados `RehearsalTests` e `ARobotThatOnlyDefendsStillEndsTheFight`); PASS engine isolation; robôs de pauta PASS (7 pautas, 20 sementes, 0 falhas); PASS android build. **Não verificado (aparelho):** o aspecto da trilha na fúria, a escuta dos golpes da Pausa.
- **Terceiro defeito, feito em 2026-12-16 (T48): virada de passada sem corte.** Quando a música acabava sem o chefe morto, a música e a animação cortavam e o rótulo voltava a "round 1". **Feito:** `StageBeat` ganhou dois decks de `ScheduledAudio` (o segundo, "Deck 2", montado em `StageBuilder.Beat`, cena regenerada) que se revezam: a próxima passada é agendada no relógio de áudio, uns 0,2 s antes do fim da atual, sem parar o clipe nem recomeçar do zero; a posição da música dobra para o começo (`PassFold`) e `StageBeat.Pass` conta a virada; `FightDirector.TurnPass` só recomeça o que é da passada (golpes, cursores, movimentos), mantendo placar, vida, stamina e fúria; o rótulo do alto vira "ROUND n" contínuo entre passadas (`RoundLabel`, `FightDirector.RoundParts`; "FINAL"/"FIM" saíram). **Testes novos:** `PassTurnoverTests` (rótulo, dobra, `BeginPass` mantém a vida e devolve os golpes, clipe de cada música com compassos inteiros). **Validação:** PASS configure; EditMode 195/195; PASS engine isolation; robôs de pauta PASS (7 pautas, 20 sementes, 0 falhas); PASS android build. **ACEITE PENDENTE (aparelho):** deixar a música acabar sem derrotar o chefe e conferir: sem corte ou salto no som, animação contínua, rótulo "ROUND 4" (e não "ROUND 1") na passada seguinte; o log do `RcsClient` (T48) não é falha do jogo.

### L.7d — Fúria justa, passada sem introdução e menu da luta

- **Repositório:** este. **Sessões:** 1 (três defeitos achados pelo usuário jogando o APK da L.7c).
- **Escopo:** entrada e saída da fúria sem golpe cortado nem despejado; passada seguinte sem contagem/introdução; pausa, saída da luta e seletor de adversário no menu.
- **Aceite:** testes de EditMode (fúria nas 6 pautas, pausa/saída/seleção), robôs de pauta, capturas nos 4 formatos em `C:\temp\lutador\telas`; no aparelho, os passos do Painel.
- **Feita em 2026-12-16 (T49).** **Feito:** `FuryEntry` (primeira batida limpa), `FightReferee` (fúria adiada, zona de saída, `BeginPass(startBeat)`), `FightTuning.furyRecoveryBeats` (dado), `SongDefinition.LoopStartBeat`, `StageBeat` (cauda cortada em tempo de execução para o laço, `Pause`), `PauseFlow`, `PauseScreen`, botão II no `FightHud`, seletor com setas e "TRANCADO" no `MenuScreen`, `Ladder.Step/IsOpen`. **Testes:** `FuryFairnessTests` (6 pautas), `PauseAndMenuTests`, ajustes em `FightTests`/`ScreensTests`; EditMode 213/213. **Não verificado (aparelho):** o laço sem emenda audível e a pausa com a fúria em curso.

### L.7e — Aviso sonoro com cor e trilha na virada de passada e depois da fúria

- **Repositório:** este. **Sessões:** 1 (defeito achado pelo usuário jogando o APK da L.7d).
- **Escopo:** todo golpe com aviso sonoro tem o aviso visual (cor dos punhos, nota e cursores na trilha) na mesma batida e com a antecedência configurada; nenhum golpe cai sem a nota ter estado na trilha o tempo mínimo de reação.
- **Aceite:** teste de EditMode nas 6 pautas, nos dois caminhos (`BeginPass(LoopStartBeat)` e depois da fúria), mais robôs de pauta e isolamento; no aparelho, os passos do Painel.
- **Feita em 2026-12-16 (T50).** **Feito:** `Runtime/Fight/WarningAgenda.cs` (a pergunta única "este ensaio é avisado?": `CueWarned` e `Glow`), `FightDirector` (`ScheduleRehearsal`, brilho dos punhos e trilha usam a agenda; a trilha da pauta não depende mais do trecho calado), `BeatTrail.Collect` e `BeatTrailView.Show` com máscara `wanted` (os golpes guardados saem), `RehearsalPlan.For` (monta o plano de uma música; o diretor e os testes usam o mesmo), `Tests/WarningVisibilityTests.cs`. **Resultados:** PASS configure; EditMode 226/226 (inclui os robôs de pauta); PASS engine isolation; PASS android build (`C:\temp\lutador\BlowsPerMinuteDev.apk`); OPPO e fazenda não usados.

### L.7f — Fluxo natural da luta e transições de fase

- **Repositório:** este. **Sessões:** 2 (pedido do usuário depois de jogar a L.7e: transições sem cara de "slides").
- **Escopo:** transições presas à grade de batidas; nenhuma nota já passada na entrada da fúria; aviso inteiro nos golpes de transição (entrada e saída da fúria, volta ao ataque, virada de passada) e no que o silêncio de uma fase deixou passar; animação contínua do robô e das mãos; reação ao dano. A D9 (menos avisos do que golpes nas frases avançadas) não muda.
- **Aceite:** EditMode nas 6 pautas com a stamina acabando em cada batida da passada; robôs de pauta; isolamento; capturas nos 4 formatos contra o padrão v2; no aparelho, os passos do Painel.
- **Feita em 2026-12-16 (T51).** **Feito:** `FightFlow` (máquina das fases), `FuryPlan` (onde a fúria começa e acaba; substitui `FuryEntry`), `FightReferee.Opening`, `WarningAgenda`, `RehearsalPlan`, `OpponentBody` e `EasedLevel` (pose contínua), `FightMotion` e `HeroHands` (socos alternados e tranco), borda de tela (`Edge.png`), título da fúria abaixo da trilha, punho aceso com volume, câmera um pouco mais alta em telas curtas (`ConstantWidthCamera`), `FightCapture` (captura da luta jogada pelo robô). **Testes:** `FightFlowTests`, `FightRobot` e `FuryPlanTests` (substituem `WarningVisibilityTests` e `FuryFairnessTests`). **Resultados:** PASS configure; EditMode 236/236 (inclui os robôs de pauta); PASS engine isolation; PASS fight capture; PASS android build. **Não verificado:** nada rodado em aparelho (OPPO e fazenda não usados); o tranco das mãos não aparece numa imagem parada.

### L.7g — Bateria da fúria em toda a luta

- **Repositório:** este. **Sessões:** 1.
- **Escopo:** a camada `<Música>_Fury.wav` das 6 músicas, antes só nos compassos da Pausa, passa a ter a bateria da Pausa repetida em todos os compassos de luta (aprovada pelo usuário na página de escuta, regra 5, 2026-12-16). Nada de código do jogo: `FightDirector` já sobe o volume da camada com a transição de 2 batidas (`FuryMusic`) só na fúria.
- **Aceite:** teste EditMode que prova a camada sonora em cada compasso de luta e de Pausa e muda nos demais; Python; configure; EditMode; isolamento; APK.
- **Feita em 2026-12-16 (T52).** **Feito:** `camada_furia.spread`, `Tools/audio/espalha_furia.py` (reescreve a `_Fury.wav` e o SHA-256 no `_Song.json`; ganhos 0,98 / 1,00 / 0,37 / 0,37 / 0,77 / 1,00 para Rebite, Pistão, Pião, Malandro, Martelo e Rei, pelo teto de mistura de -4 dBFS), `FuryLayerTests` e `test_espalha_furia.py`. **Resultados:** EditMode 242/242, isolamento, robôs de pauta e APK PASS (T52). **Não verificado:** nada rodado em aparelho.

### L.8 — Telas e acabamento

- **Repositório:** este. **Sessões:** 1 a 2.
- **Escopo:** menu, ajustes (som, música, vibração, calibração), cartões de novidade por golpe novo.
- **Aceite:** `ScreenFit` nos 4 formatos e a grade; capturas ao usuário.
- **Feita em 2026-12-16 (T45).** **Feito:** `Runtime/UI/` `MenuScreen`, `SettingsScreen`, `ShopScreen`; `Runtime/Progress/GameSettings` (save `BPS1`, chave `bpm.settings`); fase `Menu` no `FightDirector`; `StageBeat.SetMix` (música e som ligados ou não, sem mudar relógio nem regras; as pistas do ensaio são essenciais e o aquecimento sempre tem música); `HeroHands.SetWrapColor` (a faixa comprada tinge a faixa das mãos); `Editor/StageMenus` (as três páginas) e os retratos dos chapéus em `Assets/BlowsPerMinute/Shop/` (kit `BibopziPortraits`); `StageCapture.CapturePagesAndQuit` (capturas dos 4 formatos); o botão de privacidade também nos ajustes. **Resultado:** PASS configure; EditMode 170/170 (novos: `ScreensTests` com `GameSettings`, catálogo e `ScreenFit`/`CheckGrid`/`CheckButtons` nos 4 formatos em menu, ajustes, loja e resultado); PASS engine isolation; robôs de pauta PASS (7 pautas, 20 sementes, 0 falhas); PASS android build. 16 capturas em `C:/temp/lutador/telas/` conferidas contra a lista "low-cost" do padrão de arte. **ACEITE PENDENTE:** passar pelo menu, ajustes e loja no aparelho (sem OPPO nesta sessão) e o usuário ver as capturas.

### L.9 — Loja

- **Repositório:** este. **Sessões:** 1 a 2. **Depende de:** D1 e D3.
- **Escopo:** ficha, gráficos, política de privacidade, segurança dos dados, declarações, classificação, AAB assinado
  (`Tools~/store` do kit).
- **Aceite:** conferências da loja PASS; passo a passo do Console entregue. **O envio ao Play Console e ao AdMob é
  sempre do usuário.**

---

## Histórico

- 2026-12-16 — D14a (T42): `devicerun.py run --devices weak --warmup 10 --seconds 150 --label d14a-a06-rN` com a banda Leve (0,75): r1 p95 17,72, 0 quadros > 50 ms; r2 p95 17,74, 1; r3 p95 17,622, 6 (máx 246 ms); GPU p95 ~13,5 ms (era ~17); PSS ≤ 460 MB (alarme); alocação 0; 0 de 3. A36 e Pixel 9 não repetidos (banda Padrão, sem mudança). Tabela completa na T42.
- 2026-12-15 — Gate da D7 depois do chefe (T41): `devicerun.py run --devices weak,medium,strong --warmup 10 --seconds 150 --label gate-d7-r1 --timeout-min 10 --pss-alarm-mb 450` (APK de desenvolvimento do HEAD, `-bpmOpponent` substituído pelo campo `deviceRunOpponent` = Rei, que a fazenda não consegue passar). Luta inteira do Rei pelo robô, nocaute aos 53 s de sessão, 43 s medidos, sem o app fechar.
  | Aparelho | p50 / p95 / máx (ms) | > 50 ms | perdidos | alocação | PSS máx | CPU main p95 | GPU p95 | veredito |
  |---|---|---|---|---|---|---|---|---|
  | Galaxy A06, r1 | 17,574 / 17,697 / 52,7 | 1 | 0,33% | 0 | 470 MB (alarme) | 9,5 | 17,1 | reprova |
  | Galaxy A06, r2 | n/d / 17,718 / n/d | 4 | 0,45% | 0 | 460 MB (alarme) | 8,9 | 17,0 | reprova |
  | Galaxy A06, r3 | n/d / 17,656 / n/d | 2 | 0,45% | 0 | 462 MB (alarme) | 9,1 | 17,3 | reprova |
  | Galaxy A36 5G | 16,663 / 16,667 / 16,86 | 0 | 0% | 0 | 441 MB | 5,7 | 8,5 | **passa** |
  | Pixel 9 | 16,677 / 16,711 / 33,3 | 0 | 0,08% | 0 | 488 MB (alarme) | 7,5 | 5,8 | **passa** |
  A06 r2 e r3: `--devices a06-35 --shots 18+57 --label gate-d7-a06-rN`. Resultados em `C:\temp\lutador\farm-gate-r1`, `farm-gate-a06-r2`, `farm-gate-a06-r3`.
- 2026-12-15 — Chefe feito (L.5e, T40): REI SUCATA em duas fases (armadura que cai na pausa, fase 2 mais intensa, mesmo BPM; faixa sintetizada de 124 BPM); EditMode 115/115, isolamento e build PASS; OPPO p95 16,539 ms, 0 perdidos, alocação 0; pedidos K.x (mapa de andamento, várias pausas); aceite pendente: escuta, nome, desenho e jogo; gate da D7 é a próxima entrega.
- 2026-12-15 — M.3 feita: rap, funk e dubstep de IA aprovados entram nas lutas do Rebite, do Malandro e do Martelo no lugar das sintetizadas (T39); EditMode 112/112, robôs de pauta, isolamento e build PASS; OPPO nos três: p95 16,537 ms, 0 perdidos, alocação 0, PSS 459 a 466 MB; APK de desenvolvimento 200,2 MB (Vorbis registrado); gasto 0,00 €; aceite pendente: escuta das grades, faixa de IA do Pistão (do usuário), termos do Stable Audio.
- 2026-12-15 — L.5d feita: o martelo (adversário 5) com faixa sintetizada de dubstep a 140 BPM e o golpe pesado como dado (T38); EditMode 112/112, robôs de pauta, isolamento e build PASS; OPPO p95 16,538 ms, alocação 0, PSS 496 MB (alarme). Aceite pendente do usuário.
- 2026-12-15 — L.5c feita: o malandro (adversário 4) com faixa sintetizada de funk a 132 BPM e a finta (T37); EditMode 108/108, robôs de pauta, isolamento e build PASS; OPPO p95 16,538 ms, alocação 0; aceite pendente: escuta, nome, desenho e jogo.
- 2026-12-15 — M.1 feita: `prepara_faixa.py` (corte em compassos inteiros, normalização, medida de BPM e 1º tempo, pauta, conferências da seção 5, página de escuta com clique, Fúria e golpes, servidor só em 127.0.0.1) e `faixa_medidas.py`, 23 testes passando; rock do Pião (126 BPM, 31 compassos) fora do jogo, originais intactos; gasto 0,00 €; aceite pendente: o usuário ouvir.
- 2026-12-15 — M.ia: usuário aprovou na escuta os quatro gêneros do Stable Audio; servidor de escuta encerrado.
- 2026-12-15 — M.ia ouvida: `stableaudio_1` aprovada pelo usuário no rock (BPM 126,0, deriva 7 ms); licença do plano Free a confirmar; servidor de escuta encerrado.
- 2026-12-15 — M.ia (teste de música por IA, D13 reaberta): termos oficiais de Stable Audio e Suno lidos e registrados, `gasto-ia.md`
  criado (0,00 €), prompt e passos do usuário, script de medida e escuta às cegas (autoteste a 126 BPM ok); nenhuma faixa gerada
  (exige conta/pagamento do usuário); aceite pendente: gerar os arquivos e ouvir.
- 2026-12-15 — Piloto da D13, rodada 2: os quatro trechos afinados para as referências de estilo do usuário (T34), rodada 1 mantida
  na página para comparar; pico −1 dBFS, 0 clipe nos oito arquivos; aceite pendente: ouvir.
- 2026-12-15 — Piloto da D13 (C) feito: quatro trechos de gênero (rap, rock, funk, dubstep) por síntese em código com instrumentos de
  protótipo em `Tools/audio/piloto_generos/` (T34), página de escuta privada e medidas (pico −1 dBFS, sem clipe, grade,
  bandas); nada no jogo nem no kit; aceite pendente: o usuário ouvir os quatro trechos.
- 2026-12-15 — L.4j feita: quinta camada "Fúria" (bateria dobrada, só na pausa) nas três faixas, ligada só com o
  adversário letárgico (D12 B etapa 2, T33); EditMode 102/102, isolamento PASS, OPPO p95 16,54 ms nas três lutas, alocação 0;
  números da L.4i (Rebite e captura) fechados; aceite pendente: o usuário ouvir as três camadas.
- 2026-12-15 — L.4k feita: o anel que fecha sobre o punho saiu dos três adversários e do aquecimento (T31), com pool, dado,
  modelo e testes; ficam o ensaio, a cor do punho, a trilha e o cartão; EditMode PASS, isolamento PASS, APK gerado; aceite
  pendente no OPPO.
- 2026-12-15 — L.4i feita: fúria em toque livre (D12 B, T32): todo toque é um soco, "em cheio" na batida e na meia batida
  (dobro), teto por batida, tranco de cabeça e faísca; OPPO p95 16,54 ms (Pistão, Pião), alocação 0; Rebite e captura por
  fazer; aceite pendente: o usuário jogar a fúria.
- 2026-12-15 — L.4h feita: trilha de batidas (D10 com o ajuste do usuário, T30) nos três adversários e no aquecimento,
  no lugar do sinal do meio e dos selos sobre os punhos; OPPO p95 16,54 ms nos três, alocação 0; APK no OPPO; aceite
  pendente: o usuário jogar e dizer se a trilha marca o tempo sem poluir.
- 2026-12-15 — L.4g feita: uma cor e uma forma por gesto (D11, T29) numa fonte só (`AnswerLook`), selo único em todo
  sinal, selos sobre os punhos e ligação de par e sequência; APK no OPPO; aceite pendente: o usuário jogar com os três
  adversários e dizer se as cores e as formas ajudam.
- 2026-12-15 — Estudo de desenho (sem código): indicador visual de ritmo, cores por golpe e fúria; documento
  `estudo-ritmo-visual.md`, página privada e fichas D10, D11 e D12 esperando o usuário.
- 2026-12-14 — L.5b feita: o Pião (adversário 3) com modelo, faixa 3 e golpe rasteiro (T28); APK no OPPO; aceite
  pendente: nome, desenho, escuta e jogo.
- 2026-12-14 — L.5a feita: o Pistão (adversário 2) com modelo, faixa 2 e golpes por cima; escolha do adversário na tela
  (T27); APK no OPPO; aceite pendente: nome, desenho, escuta e jogo.
- 2026-12-14 — L.4f feita: alocação de 24 bytes zerada (`OpponentRig`) e gate da D7 antes da L.5 aprovado nos três
  aparelhos; no A06 a cena vazia deu os mesmos 17,6 ms da luta (T26, D8 encerrada).
- 2026-12-14 — L.4 jogada (respostas na entrega; o usuário decidiu seguir com o projeto) e L.4e feita: o dedo na tela
  segura o golpe, aparada 135 ms, aviso em todo toque que não conta (T25); APK no OPPO.
- 2026-12-08 — L.0 feita: projeto Unity sobre o kit 0.35.0 e o elenco 0.4.0, regras, plano e decisões; cena vazia
  abre no OPPO.
- 2026-12-08 — L.1 feita: ficha de arte (14 imagens por script, 3 fontes, 2 trechos de som), fichas D2 e D5 ao
  usuário, página privada de prévia; a L.2 espera a D2.
- 2026-12-09 — L.3 feita: luta inteira contra o Rebite na faixa 1, aquecimento com calibração, resultado com
  histograma; gate a 60 fps firmes, CPU acima da folga da D4 depois do impulso de abertura (ficha D6); APK deixado no
  OPPO para o usuário jogar.
- 2026-12-09 — L.4a feita no código: sincronia (T15), esquiva tolerante (T16), golpe legível, dano e fúria (T17);
  testes, robôs de pauta e isolamento passando; aceite no OPPO pendente (aparelho fora do `adb`).
- 2026-12-09 — L.4a-f feita: jogo ligado ao executor da fazenda do kit (0.36.1); três rodadas nos três aparelhos da
  D7: A36 e Pixel 9 aprovados, A06 reprovado a ~57 por segundo (ficha D8); alocação da luta zerada (T20), p95 julgado a
  16,7 (T18), escala adaptativa tentada e desfeita (T19).
- 2026-12-09 — L.4d feita: aquecimento no saco obrigatório até uma calibração valer, página de explicação, aviso de
  toque fora, página "COMO LUTAR" com os sinais reais (T24); APK no OPPO e para o amigo; aceite pendente: o usuário
  dizer se as telas explicam.
- 2026-12-09 — L.4c feita: cor do ensaio por ação (verde aparar, azul esquivar; uma fonte no `OpponentDefinition`, mesma no
  punho, no anel e no sinal); APK no OPPO; aceite pendente: o usuário jogar e dizer se a cor deixa claro aparar × esquivar.
- 2026-12-09 — L.4b feita: ensaio do robô e anel de tempo (D9, T22); testes, robôs de pauta e isolamento passando;
  APK deixado no OPPO, 60 fps na medida simples; aceite pendente: o usuário jogar de novo e dizer se acompanha as
  sequências.
- 2026-12-09 — L.2 feita: cena de palco com o Rebite, as mãos enfaixadas, o ringue, a plateia e o HUD; gate 3× no
  OPPO com a folga da D4 (GPU p95 2,4 ms, PSS ≤ 359 MB) depois de tirar o MSAA (T9).

- 2026-12-16 — L.8 feita (T45): menu, ajustes (música, som, vibração, calibrar, privacidade), loja visual de faixas e chapéus com equipar, cartões de novidade conferidos; `ScreenFit` e grade nos 4 formatos; EditMode 170/170; capturas em `C:/temp/lutador/telas/`.
- 2026-12-16 — Nota do maestro à L.8: o usuário testou a L.7 e vai mudar o desenho da luta em entrega própria depois da L.8; o botão "continuar com anúncio" será removido (não foi polido nem levado ao menu); ficam dobrar moedas e o intersticial; lógica de luta, fúria e stamina do chefe não foram mexidas além do fluxo de menu.
- 2026-12-16 — L.7b feita (T46): reforma da luta (sem anúncio de continuar, fúria pela stamina, música em passadas, fim só por nocaute ou derrota, tique de compasso); EditMode 177/177; aceite em aparelho pendente.
- 2026-12-16 — L.7f feita (T51): ciclo da luta na grade de batidas, aviso inteiro nas transições e movimento contínuo; EditMode 236/236; aceite em aparelho e escuta da bateria da fúria pendentes.
- 2026-12-16 — L.7e feita (T50): aviso sonoro e visual da mesma agenda na virada de passada e depois da fúria; EditMode 226/226; aceite em aparelho pendente.
- 2026-12-16 — L.7d feita (T49): fúria justa (entrada e saída), passada sem introdução, pausa/saída e seletor das 18 lutas; EditMode 213/213; aceite em aparelho pendente.
- 2026-12-16 — L.7c, virada de passada sem corte (T48): dois decks de áudio alternados, posição dobrada, rótulo "ROUND n" contínuo; EditMode 195/195; aceite em aparelho pendente.
- 2026-12-16 — L.7c feita (T47): trilha de notas na fúria e fim da espera ociosa do chefe depois dela (a Pausa da música sem golpes; `PauseFill`); EditMode 187/187; aceite em aparelho pendente.
- 2026-12-16 — L.6 feita (T43): escada de 18 lutas (vida 100/110/125% por nível), moedas, loja de 6 faixas e 8 chapéus, save `BPM1` com compatibilidade; relatório de economia em `docs/economia.md`.

---

## Prompt da próxima sessão

Faça a próxima entrega do Painel deste repositório: **L.9, loja do Google Play** (ficha, gráficos, política de privacidade, segurança dos dados, declarações, classificação, AAB assinado com `Tools~/store` do kit; aceite: conferências da loja PASS e passo a passo do Console entregue). Antes, leia o `CLAUDE.md`, o Painel, a seção L.9 do plano, a T45 e a T44 de `docs/decisoes.md` e a ficha D14; confira `git -C ../studiokit status --short`. **Depende de D1 (nome da loja) e D3**: se ainda pendentes em `docs/decisoes.md`, pare com a ficha. **Pendências:** o aceite da L.7f (aparelho, escuta da bateria da fúria e as reprovações de arte em `docs/revisoes-visuais/2026-12-16-L.7f.md`, que precisam fechar antes da loja), o da L.7e, o aceite em aparelho da L.8 (menu, ajustes, loja, equipar faixa) e da L.7 (anúncio de teste no OPPO, sincronia ≤ 2 ms, a música pausando e voltando), o gate do A06 (D14, a regra 3 pede o gate aprovado antes da loja), os pedidos K.x da T44 (principalmente remover do kit o id de produção legado da constante `LegacyAndroidProductionAdUnitId` (id real de outro jogo; não repetido aqui); o critério "nenhum id real em APK" só fecha depois dele) e os aceites antigos (chefe, M.3, L.5d, L.5c). Nenhum id real de AdMob/Play no repositório; **nada é enviado ao Play Console ou ao AdMob** (é sempre do usuário).
