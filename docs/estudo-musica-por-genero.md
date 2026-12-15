# Estudo: música por gênero, uma por adversário (2026-12-15)

Pedido do usuário (2026-12-15): as faixas de hoje são só "beats" (batidas sincronizadas), não músicas. Cada adversário
deve ter um gênero (um que curte rock, outro dubstep, um brasileiro doido por funk, outro da cena do rap) e a faixa tem
de ser praticamente uma música autoral que passa a energia dele.

Este documento é um estudo: não muda código, plano nem o kit. A decisão que ele pede ao usuário é a ficha **D13**, em
[`decisoes.md`](decisoes.md). Marcação: **fato** é o que foi lido no código ou medido nesta sessão (com o arquivo ou o
comando); **[I]** é inferência. **Ninguém nesta sessão ouviu nada**: todo juízo de "soa como" é [I] até o usuário ouvir.

## Resumo

- O sintetizador do kit é uma caixa de ritmos com um baixo, um arpejo e uma frase curta por cima. Ele não tem as peças
  que fazem um gênero ser reconhecido (caixa de bateria, guitarra, grave que escorrega, balanço, viradas, acordes além
  da tríade menor) nem as que fazem uma faixa parecer música (refrão que volta variado, transições, mixagem por
  instrumento). Por isso as três faixas soam como a mesma batida em três andamentos.
- Dá para chegar a "trilha de jogo com gênero reconhecível" só com síntese em dubstep, rap (linha trap) e funk. Em rock
  e em rap de linha antiga (boom bap) a síntese pura tem teto mais baixo: sem guitarra e bateria gravadas, vira "rock
  de videogame". [I]
- Recomendação: caminho **em etapas** (opção C da ficha). Primeiro um **piloto barato de quatro trechos de 30 s** (um
  por gênero), feito num roteiro do jogo com os blocos do kit, para o usuário ouvir; só depois do sim o trabalho grande
  no kit. Amostras gravadas de licença CC0 (domínio público) só no gênero que o usuário recusar duas vezes por causa
  do timbre.
- Ponto fraco assumido: pelos andamentos do GDD, as **duas primeiras lutas** (as que todo jogador ouve) ficam com os
  dois gêneros de teto mais baixo na síntese, rap antigo e rock. O piloto começa por elas.
- Achado à parte, que vale com ou sem esta decisão: o áudio já pesa **94 MB** no projeto com três adversários e o APK
  de desenvolvimento está em **196 MB**; com seis adversários passa de 250 MB [I]. Ver seção 3.5.

## 1. O que a síntese do kit faz hoje e o que falta

Fonte: `../studiokit/com.jungledegree.studiokit/Tools~/audio/synth.py` (683 linhas, lido inteiro), o `README.md` ao lado
e os três roteiros do jogo (`Tools/audio/faixa_rebite.py`, `faixa_pistao.py`, `faixa_piao.py`, `camada_furia.py`,
`trechos_ficha.py`).

### 1.1 O que existe (fato)

| Assunto | O que há |
|---|---|
| Saída | WAV de 44,1 kHz, 16 bits, **mono**; mesma entrada, mesmos bytes |
| Blocos | senoide, triângulo, dente de serra e quadrada (aditivas), ruído com semente, filtros Butterworth de 2ª ordem (sem ressonância), filtro que fecha por blocos, envelope, sala por convolução, saturação (`drive`), redução de bits (`crush`) |
| Bateria | bumbo saturado (`driven_kick`), palma (`clap`), chimbal fechado e aberto, batida de metal (`clank`), chiado (`hiss`). **Não há caixa, tons, prato de ataque nem prato de condução** |
| Baixo | `synth_bass` (serra ou quadrada com sub e filtro que fecha) e `growl_bass` (rosnado: filtro que abre e fecha de 260 a 1160 Hz; a velocidade `wobble` é um número só para a música inteira, em ciclos por segundo: amarrá-la ao andamento é conta do roteiro, mas **não dá para trocar o desenho por nota**) |
| Harmonia | `pad` (cama), `stab` (acorde curto), arpejo; `power_chord` (fundamental, quinta e oitava) existe mas **nenhuma faixa nem o `bar_voices` o usa** |
| Melodia | `saw_lead`, `square_lead` (com deslize), frase de notas `(tempo, semitom, duração)` com eco |
| Composição | compasso 4/4 em **16 passos retos**; `MINOR` (menor natural) é a única escala dos acordes; `triad` faz as tríades dela (maiores e menores, sem sétima); `prog` dá **um acorde por compasso**; baixo e frase aceitam qualquer semitom; acentos fixos (chimbal, baixo, metal leve ou pesado), sem força livre por nota; `duck` (a música abaixa a cada bumbo) |
| Música inteira | `synth.song`: partes, quatro camadas (`Drums`, `Harmony`, `Lead`, `Strike`), a pauta `B1` sai do mesmo padrão `strike`; um andamento por música (decisão T69 do kit); pico total em -8 dBFS |
| Conferência | `sound_metrics.song_check` confere pelos bytes: erro de grade < 1 ms, compassos inteiros, camadas do mesmo tamanho; `metrics` dá pico, volume e duração |
| Escuta | `write_song_page` (camadas liga/desliga, botões por parte, mapa de golpes) e `write_page` (antes × depois) |

### 1.2 Como as três faixas usam isso (fato)

| | Rebite | Pistão | Pião |
|---|---|---|---|
| Andamento | 96 BPM | 110 BPM | 124 BPM |
| Tom | Mi menor | Fá# menor | Si menor |
| Acordes (`prog`) | 0, 0, 3, 5 | 0, 0, 5, 3 | 0, 5, 3, 7 |
| Bumbo | quatro por compasso | "pisada" com colcheias | quatro por compasso |
| Duração | 77,5 s | 67,6 s | 60,0 s |

As três têm a **mesma forma** (contagem, Entrada, A, B, Pausa, Final, Fim), o **mesmo conjunto de instrumentos** (bumbo,
palma, metal, chimbal, baixo, arpejo, cama, acorde curto, frase de serra ou quadrada) e a mesma escala. A frase melódica
só aparece nas partes B e Final, com 4 a 8 compassos repetidos. O que muda entre elas é tom, andamento, o desenho do
bumbo e alguns números. É por isso que o usuário ouve "beats": o que distingue um adversário do outro é quase só a
velocidade.

### 1.3 O que falta para soar como música

Do mais barato ao mais caro. "Kit" quer dizer entrega `K.x` no `studiokit` (este jogo não escreve lá).

**Composição (o que as notas dizem)**
- **Tema do adversário:** um motivo de 4 a 8 notas que é dele, aparece na entrada, volta no refrão variado e fecha a
  luta. Hoje não existe nada que se possa assobiar. Não precisa de código novo: é escrever melhor a especificação, mas
  depende das peças abaixo.
- **Forma com arco:** entrada, verso, pré-refrão, refrão, quebra, refrão final, em vez de A, B, Pausa. As partes do GDD
  (Intro, A, B, Pausa, Final) continuam sendo as da luta; a música ganha contraste dentro delas.
- **Harmonia:** só tríades da menor natural, um acorde por compasso. Falta: acordes de outros modos (maior, dórico,
  frígio, menor harmônica), sétima e nona, troca de acorde no meio do compasso. Frase e baixo já aceitam qualquer nota
  (pentatônica e blues cabem hoje): aí o que falta é escrever melhor.
- **Ritmo:** só 16 passos retos. Falta: **balanço** (atrasar as semicolcheias ímpares), **tercinas**, repique de chimbal
  em fusas, **força por nota** (hoje só há acentos fixos, o que soa mecânico) e pequenas variações de tempo
  e força (com semente, para continuar repetível).
- **Viradas e transições:** virada de bateria no fim da frase, prato na entrada da parte, subida de ruído antes do
  refrão, silêncio de um tempo antes da queda. Hoje as partes só trocam de padrão.
- **Mapa de andamento:** o chefe do GDD acelera de 120 a 160 BPM por parte; o kit tem um andamento por música (T69).

**Instrumentos (o timbre de cada gênero)**
- Caixa, tons, pratos (bateria de rock e de rap); bumbo grave longo com deslize de altura (o "808" do trap e do funk);
  percussão de mão (conga, atabaque, agogô) para o funk.
- Corda dedilhada (algoritmo de Karplus-Strong) com distorção e filtro de caixa de amplificador, para guitarra e baixo
  elétrico; abafado de palma da mão para o rock.
- Síntese por modulação de frequência (FM) para piano elétrico, sino escuro e os rosnados do dubstep; filtro com
  ressonância e filtro de formante (som de vogal) para "voz de robô".
- Oscilador lento com **desenho por nota** (o rosnado em semínima, colcheia, tercina, trocando a cada compasso) e
  automação por nota.

**Mixagem (o que faz parecer produzido)**
- Hoje: ganhos fixos, uma saturação por camada e um pico final. Falta: equalização por instrumento, compressor e
  limitador no total, eco e sala por instrumento (mandadas), medida de volume percebido, e **estéreo**.
- Estéreo pede mudar também o importador do kit, que força mono (`AudioClipImport.cs`, `forceToMono`), e dobra o
  tamanho em disco e em memória (seção 3.5). No alto-falante do celular não
  faz diferença; no fone faz muita. [I]

**O que a síntese não vai dar:** voz cantada ou falada de gente. Rap e funk sem voz perdem parte da identidade; o que
cabe na regra do estúdio é uma "voz de robô" por formante (vogais picadas, sem palavra), que combina com capangas de
sucata. [I]

## 2. Os quatro gêneros: o que os define e até onde a síntese chega

Os andamentos da coluna "no jogo" são os do GDD (seção 4.3); a proposta de qual adversário fica com qual gênero está na
seção 5.1. Tudo o que é "soa como" é [I].

### 2.1 Rock

- **Andamento:** 100 a 170 BPM. **Batida:** bumbo no 1 e no 3, caixa no 2 e no 4, chimbal ou prato em colcheias, prato
  de ataque na entrada de cada parte, viradas de tons.
- **Baixo:** baixo elétrico tocando a fundamental em colcheias, junto com o bumbo.
- **Timbres:** guitarra distorcida (acordes de quinta, notas abafadas, riff em pentatônica menor ou blues) e solo.
- **Forma:** riff de entrada, verso, refrão, solo, refrão.
- **Só com síntese:** o riff, a batida e a forma chegam; o **timbre** é o problema. Corda dedilhada sintética com
  distorção passa por guitarra pesada porque a distorção esconde a origem; a bateria sintética soa como caixa de
  ritmos, não como bateria de verdade. **Teto: "rock de videogame"** (lembra trilha de jogo de luta dos anos 90), não
  banda gravada. É o gênero em que amostras gravadas de bateria mais ajudam.

### 2.2 Dubstep

- **Andamento:** 140 BPM (até 150) com sensação de metade: bumbo no 1, caixa no 3.
- **Baixo:** é o instrumento principal. Sub grave contínuo e, por cima, o rosnado: filtro e modulação que abrem e fecham
  no ritmo (semínima, colcheia, tercina, semicolcheia), trocando de desenho a cada compasso.
- **Timbres:** tudo sintético: serras empilhadas, FM, formante, ruído.
- **Forma:** entrada calma, subida (rufar de caixa acelerando, ruído subindo), silêncio, **queda** (drop), quebra,
  segunda queda.
- **Só com síntese:** é o gênero **nativo** da síntese; nenhum instrumento gravado faz falta. O kit já tem o rosnado
  (falta variar o desenho por nota) e a redução de volume no bumbo. **Teto: alto.** Cuidado: o sub grave não sai
  no alto-falante do celular; o baixo precisa de harmônicos acima de ~150 Hz para ser ouvido sem fone.

### 2.3 Funk brasileiro

- **Andamento:** 130 BPM (linha clássica do Rio) a 150 BPM (a linha "150"); as vertentes de São Paulo ficam perto de
  130 com timbres estridentes e distorcidos.
- **Batida:** é o que define o gênero. Um desenho sincopado de bumbo e tambores agudos (o "tamborzão"), agrupado em
  3 + 3 + 2 semicolcheias, com palma. Reconhece-se em dois segundos.
- **Baixo:** bumbo grave distorcido fazendo o papel de baixo; pouca harmonia.
- **Timbres:** percussão seca, sintetizador simples e agudo fazendo um "ponto" repetido, voz picada.
- **Forma:** laços curtos, paradas secas, entrada e saída de elementos em vez de mudança de acordes.
- **Só com síntese:** a batida sai inteira com tambores sintéticos (conga e atabaque são tambores afinados curtos,
  fáceis de sintetizar) e o lado estridente das vertentes recentes é sintetizador distorcido, que combina com robô.
  Falta a voz do MC: entra a "voz de robô" por formante. **Teto: médio para alto**; identidade pelo ritmo.
- **Regra 7:** o desenho rítmico é linguagem do gênero, mas nada de copiar um laço, um ponto ou uma frase de funk
  existente; escreve-se o nosso. [I: padrão rítmico genérico não é obra protegida; frase melódica e gravação são.]

### 2.4 Rap / hip-hop

Duas linhas, com teto diferente:

- **Trap (atual):** 130 a 150 BPM com sensação de metade; bumbo grave longo que escorrega de nota (808), palma ou caixa
  no 3, chimbal em colcheias com **repiques** em fusas e tercinas, melodia escura e curta (piano, sino, flauta) em
  menor. **Só com síntese: teto alto**: é quase todo sintético. Pede subdivisão fina e deslize no grave.
- **Boom bap (clássico):** 85 a 96 BPM, **com balanço**, bumbo e caixa "sujos", linha de baixo redonda, acordes com
  sétima de piano elétrico, textura de disco antigo. A identidade vem de trechos de discos sampleados. **Só com
  síntese: teto médio**: o balanço, o piano elétrico por FM e o chiado de disco chegam; o som de bateria gravada, não.
- **Sem rapper:** vira "instrumental de rap". A "voz de robô" pode marcar o ritmo de uma fala sem palavra.
- O README do kit avisa que sino e xilofone "leem-se como para crianças": no trap, sino só escuro, grave e com
  distorção leve.

### 2.5 Quadro

| Gênero | Peças novas no sintetizador | Teto só com síntese [I] | Ganho com amostras CC0 [I] |
|---|---|---|---|
| Dubstep | rosnado no andamento, FM, formante, subida e queda | alto | nenhum |
| Rap (trap) | 808 com deslize, repique de chimbal, FM | alto | pequeno |
| Funk | tambores de mão, 808 distorcido, formante, síncope | médio a alto | pequeno (percussão) |
| Rap (boom bap) | balanço, caixa, piano elétrico FM, chiado | médio | grande (bateria) |
| Rock | caixa, tons, pratos, guitarra e baixo de corda dedilhada, distorção | médio a baixo | grande (bateria e baixo); guitarra continua sintética |

## 3. Opções realistas

Em todas: a pauta continua saindo do mesmo arquivo que faz a música, o relógio continua o `BeatClock`, as camadas
continuam cinco, e o resultado continua sendo WAV feito por código repetível. Sessão = uma sessão de trabalho do maestro.
Os custos são estimativas [I].

### 3.1 A — só síntese: ampliar o sintetizador do kit

Entregas no kit (nomes a dar lá):
1. **Composição:** balanço, tercinas e fusas, força por nota, escalas e acordes, troca de acorde dentro do compasso,
   viradas e transições prontas, e (para o chefe) mapa de andamento ou andamento fixo por parte.
2. **Instrumentos por gênero:** bateria completa, 808 com deslize, percussão de mão, corda dedilhada com distorção e
   caixa de amplificador, FM, filtro com ressonância e de formante, oscilador lento no andamento.
3. **Mixagem:** equalização por instrumento, compressor e limitador, eco e sala por instrumento, medida de volume
   percebido; estéreo opcional.
4. **Conferências de gênero e página A/B** (seção 4).

- Tempo: 5 a 7 sessões no kit, mais 1 a 2 sessões por faixa (seis faixas) e as rodadas de escuta do usuário (12 a 18
  escutas curtas).
- Risco de qualidade: rock e boom bap ficarem com cara de imitação (chance: alta; impacto: médio). Quem compõe não ouve:
  cada faixa pode pedir 2 a 3 rodadas com o usuário (chance: alta; impacto: médio, em tempo).
- Licença: nenhuma (tudo do estúdio). O GDD (seção 8, "sem amostras") fica como está.
- Tamanho: não muda por causa da opção; ver 3.5.

### 3.2 B — amostras gravadas de licença livre (CC0) para bateria e baixo, síntese no resto

O kit ganha um tocador de amostras (um arquivo por batida, com altura e força), e cada amostra entra em
[`licencas.md`](licencas.md) com origem, licença, arquivo da licença e SHA-256. A música continua repetível (amostra é
arquivo fixo). O que foi conferido na web nesta sessão (busca de 2026-12-15; **licença de cada arquivo tem de ser lida na
página de origem antes de entrar**):

| Fonte | O que tem | Licença (como apareceu) | Observação |
|---|---|---|---|
| Versilian Community Sample Library (VCSL), `github.com/sgossner/VCSL` | instrumentos de orquestra, do mundo e percussão | CC0 (o repositório se descreve como biblioteca aberta CC0) | pouca coisa de bateria de rock; serve para percussão de mão |
| Virtuosity Drums (Versilian) | bateria de jazz | CC0 (notícia da KVR) | caráter de jazz, não de rock |
| Karoryfer Samples (Big Rusty Drums, Unruly Drums, Swirly Drums; baixos Black And Blue, Growlybass e outros) | baterias e baixos elétricos | CC0-1.0 no catálogo SFZ Instruments | **divergência:** um artigo de 2015 dizia CC BY 3.0 (exige crédito) para as antigas; conferir uma a uma. Bibliotecas grandes (até 2,3 GB): só as batidas escolhidas entrariam no repositório |
| Freesound, filtro "Creative Commons 0" | de tudo | CC0 por som | quem sobe o som pode não ser o dono: procedência fraca (chance: baixa a média; impacto: alto para a loja) |
| Pacotes "grátis" de 808 e 909 de blogs | caixas de ritmos | **não são CC0** (um deles proíbe redistribuir) | fora; e esses timbres a síntese faz bem |
| Guitarra distorcida CC0 | — | nada encontrado nesta busca | a guitarra seria sintética em qualquer opção |

- Tempo: 2 sessões para o tocador e o registro, mais a curadoria (1 sessão por gênero) e as faixas (como em A). As
  entregas 1, 3 e 4 de A continuam necessárias: amostra melhora o timbre, não a composição.
- Risco de qualidade: menor em rock e boom bap; igual nos outros.
- Licença: CC0 não exige crédito nem restringe uso comercial, mas a regra do estúdio manda registrar. **Muda o GDD
  (seção 8: "sem amostras, sem download") e o que a D2 aprovou**: é decisão do usuário. O timbre deixa de ser todo
  "robô de metal".
- Tamanho: as batidas escolhidas somam poucos MB no repositório [I]; o APK não muda (o jogo leva só as camadas
  prontas).

### 3.3 C — em etapas: piloto barato primeiro, amostra só onde o ouvido reprovar (recomendada)

1. **Referências:** o usuário cita uma ou duas músicas por gênero, só para descrever o clima (seção 4.2).
2. **Piloto barato:** quatro trechos de 30 s, um por gênero, feitos num roteiro do jogo (`Tools/audio/`) que monta os
   blocos do kit e os instrumentos novos ali mesmo, sem pauta e sem `synth.song`, como o jogo já faz com a camada da
   fúria. Vão à página de escuta, lado a lado com a faixa de hoje. O usuário ouve no celular e diz, por gênero:
   passou, ajustar, ou não parece o gênero. Trecho de piloto não entra no jogo.
3. Gênero que passa: suas peças sobem para o kit (entregas 1 e 2 de A, só o que foi aprovado). Gênero recusado **duas
   vezes**: se a queixa é de **timbre** (não parece guitarra, não parece bateria), ganha amostras CC0 nas peças que
   faltam, com o registro de 3.2; se é de **composição** (não tem graça, não gruda), amostra não resolve: volta ao
   usuário com a escolha entre outro gênero para aquele adversário, manter o eletrônico de hoje com tema, ou
   encomendar. É a regra que o GDD já tem para a faixa 1 (seção 11: recusou duas rodadas, reavaliar).
4. Mixagem, conferências e as faixas.

- Tempo: 2 a 3 sessões até o piloto; depois 5 a 7 no kit e as faixas, como em A (mais 2 a 3 se algum gênero pedir
  amostras). Do usuário: uma escuta do piloto e, depois, 2 a 3 rodadas por faixa (12 a 18 escutas curtas no total).
- Risco: o mesmo de A, mas descoberto em 30 s de música e não em seis faixas prontas. A "voz de robô" pode soar
  ridícula (chance: média a alta; impacto: médio): ela entra no piloto do funk e do rap para ser julgada cedo.
- Licença e GDD: só mudam se e onde o piloto reprovar; nesse caso a mudança volta ao usuário já com o trecho ouvido.

### 3.4 D — adiar

Terminar a L.5 (malandro, martelo, chefe) com o sintetizador de hoje e tratar a música depois. Custo agora: zero.
Custo depois: as faixas 4, 5 e do chefe são feitas duas vezes, e o usuário continua jogando com "beats" nos testes.

**Fora das opções:** encomendar as músicas a um compositor ou comprar faixas licenciadas. Custa dinheiro, e a pauta
deixaria de sair do arquivo que faz a música (teria de ser marcada à mão em cima do áudio), o que quebra a regra 8 como
está escrita. Música feita por IA externa está proibida pela regra 5.

### 3.5 Tamanho do APK: problema que já existe

- Medido (`ls -l Assets/BlowsPerMinute/Audio`): cada camada da faixa 1 tem 6,84 MB; a faixa 1 inteira, 34,2 MB; a 2,
  29,8 MB; a 3, 26,5 MB; a pasta, **94 MB**. O APK de desenvolvimento de hoje (`C:\temp\lutador\BlowsPerMinuteDev.apk`)
  tem **196 MB**; o de 2026-12-14 com um adversário tinha 99 MB.
- Causa (fato, `Editor/AudioClipImport.cs` do kit): o papel `RhythmMusic` importa como PCM, sem compressão.
- Com seis adversários no mesmo formato: ~180 MB só de música, APK perto de 280 MB [I]. Em estéreo, o dobro. A ajuda
  do Play Console (busca de 2026-12-15, a conferir na página atual) diz que acima de 200 MB o usuário em dados móveis vê
  um aviso antes de instalar.
- Saída provável, a medir no kit: importar a música comprimida (Vorbis) com **descompressão ao carregar**. Em memória
  fica o mesmo PCM (a sincronia não muda); em disco cai umas dez vezes [I]. Custo: tempo de carga antes da luta, a
  medir no Galaxy A06. É decisão técnica do kit, independente da D13, e fica como pendência para o maestro.

## 4. Como avaliar sem ouvir

Regra do estúdio: ninguém na sessão ouve. A sessão só pode provar que a faixa **está certa**; que ela é **boa** só o
usuário diz. Daí dois níveis.

### 4.1 Conferências automáticas (reprovam antes de ir ao usuário)

Da especificação (as notas):
- andamento dentro da faixa do gênero; caixa onde o gênero manda (2 e 4, ou 3 na sensação de metade);
- toda nota dentro da escala declarada (ou marcada como passagem); extensão da melodia dentro de uma oitava e meia;
- **tema:** o motivo do adversário aparece pelo menos três vezes, pelo menos uma variado;
- **não é laço:** nenhum compasso idêntico (todas as camadas) repetido mais de quatro vezes seguidas; melodia presente
  em pelo menos metade dos compassos fora da entrada e da pausa;
- **transição:** toda troca de parte tem virada, prato, subida ou silêncio.

Dos bytes (o som), ampliando o `sound_metrics` do kit:
- volume percebido por parte e contraste entre partes (o refrão mais forte que o verso; a pausa mais baixa);
- equilíbrio por faixa de frequência contra uma curva-alvo do gênero (o dubstep com mais grave, o rock com mais médio);
- **teste do alto-falante do celular:** o baixo tem energia suficiente acima de ~150 Hz;
- **o golpe se ouve:** em cada golpe da pauta, a camada `Strike` fica N dB acima do resto entre 1 e 4 kHz. É a
  conferência que protege o jogo quando a música fica mais cheia;
- tom detectado no som igual ao declarado; sem estouro; e o `song_check` de hoje (grade, compassos, camadas).

Nada disso mede gosto. Uma faixa pode passar em tudo e ser chata.

### 4.2 Página A/B para o usuário

- Por adversário, o mesmo trecho (fim da parte B e o Final, ~30 s) em duas versões, **"hoje" × "nova"**, com o volume
  igualado (senão a mais alta sempre parece melhor) e troca no meio da música sem perder o ponto.
- As camadas liga/desliga e o mapa de golpes que a página do kit já tem.
- Aberta **no celular**, com e sem fone: é onde o jogo toca.
- Três perguntas por trecho, respondidas no chat: reconhece o gênero em cinco segundos? Dá para ouvir os golpes?
  Ouviria a luta inteira com isso?
- Primeiro o piloto de 30 s por gênero; faixa inteira só depois do sim.
- Referências: o usuário pode citar artistas ou músicas para descrever o clima; a sessão usa só as palavras (andamento,
  peso, timbre) e não copia nada (regra 7).

## 5. Como casar com o jogo

### 5.1 Proposta de gênero por adversário

Os andamentos do GDD (seção 4.3) já caem na faixa dos gêneros pedidos; nada precisa mudar de velocidade.

| Adversário | Andamento (GDD) | Gênero proposto | Por quê |
|---|---|---|---|
| 1 Rebite (novato) | 96 BPM | Rap (boom bap) | 85 a 96 é a casa do gênero; batida paciente para a primeira luta |
| 2 Pistão (insistente) | 110 BPM | Rock | a "pisada" do bumbo dele já é de rock de arena; pares de golpes = bumbo dobrado |
| 3 Pião (giratório) | 124 BPM | Eletrônica de pista | já é bumbo reto com arpejos girando; ganha tema e forma. Quinto gênero, fora dos quatro pedidos |
| 4 Malandro | 138 BPM | Funk brasileiro | o brasileiro do elenco; a síncope do funk é a finta dele |
| 5 Martelo | 150 BPM | Dubstep | sensação de metade (75): cada golpe pesado é uma queda |
| Chefe, Rei Sucata | 120 → 160 BPM | Colagem | feito de sucata: cada parte usa o gênero de um capanga vencido, acelerando |

É **proposta inicial**: o usuário pode trocar qualquer linha, e ela só se confirma depois do piloto. Pontos fracos:

- **As duas primeiras lutas ficam com os gêneros de teto mais baixo** (boom bap e rock), porque 96 e 110 BPM são os
  andamentos deles; trap a 96 não existe. São as faixas que todo jogador ouve, e a faixa 1 é a aprovada na D2 (chance
  de não convencer: alta; impacto: alto). Saídas, na ordem: o piloto começa por elas; amostras CC0 de bateria; ou o
  Rebite fica no eletrônico "robô de metal" aprovado, só ganhando tema e forma.
- **Martelo em sensação de metade:** o adversário mais rápido soaria a 75. No Final a bateria pode correr em tempo
  cheio; a ouvir no piloto.
- **Chefe:** a colagem acelerando é a faixa mais difícil e depende de mapa de andamento que o kit não tem (T69). Fica
  **fora da D13**, como ideia para quando o chefe chegar.
- **Pião:** quinto gênero, que o usuário não pediu.

### 5.2 A pauta no ritmo do gênero

- **Trocar a música sem mexer no jogo:** as faixas 1 a 3 podem ser refeitas no gênero **mantendo o andamento e os
  padrões `strike`**. A pauta sai igual; equilíbrio, ensaio (D9), trilha de batidas (D10) e testes não mudam. [I: vale
  enquanto os padrões `strike` ficarem idênticos; a configuração recusa bytes diferentes, então os SHA mudam e o
  registro é refeito.]
- **Golpe só no tempo e no meio-tempo** (regra de hoje, passos pares): o balanço do rap atrasa só os passos ímpares,
  então a pauta não é afetada. Repiques e tercinas ficam na camada de bateria como enfeite, sem golpe.
- **Funk e fintas:** do 3 + 3 + 2 (passos 0, 3, 6 e 8, 11, 14), os passos 3 e 11 são ímpares e não podem ter golpe;
  os outros podem. Isso vira desenho: nos ímpares a batida "promete" um golpe e ele não vem (a finta do malandro, GDD
  4.3); o golpe vem no acento seguinte. A decidir
  na entrega do malandro, com os robôs de pauta do kit.
- **Sensação de metade (dubstep, trap):** a pauta continua contando a 150; a música parece a 75. Os golpes pesados do
  Martelo caem na caixa (tempo 3), que é onde o gênero bate.
- **Ensaio e ataque (D9):** é pergunta e resposta, forma natural em todos os quatro gêneros: um instrumento "pergunta"
  no compasso do ensaio (riff, rosnado, ponto), os golpes "respondem".
- **Partes do GDD:** Intro = entrada com o tema; A = verso; B = refrão; Pausa = quebra e subida; Final = queda ou
  refrão final. A camada `Fury` (bateria dobrada na pausa) vira, por gênero: bateria em dobro no rock, repique no trap,
  tambores no funk.
- **Camadas:** continuam cinco. O baixo hoje divide a camada `Harmony`; com baixo mais importante (dubstep, funk) vale
  rever o que cada camada carrega, sem criar camada nova (cada uma custa de 5 a 7 MB hoje).
- **O golpe acima de tudo:** música mais cheia esconde o aviso e o impacto. A conferência "o golpe se ouve" (4.1) é
  obrigatória; se ela reprovar, o remédio é abaixar a música em cada golpe, como o kit já faz em cada bumbo
  (`duck_line`; para o golpe ainda não existe, seria peça nova do kit).
- **Dificuldade:** vem da pauta e das janelas (`OpponentDefinition`), não da música. O gênero não deve mudar número de
  golpes nem janelas; se a música nova fizer o jogador errar mais (por esconder a batida), é defeito da faixa.
- **Chefe:** acelerar por parte pede mapa de andamento no `BeatMap` (T69 do kit diz que não há) ou partes com
  andamento fixo emendadas. Decisão técnica do kit quando o chefe chegar.

## 6. Plano de entregas proposto

Proposta para o maestro encaixar; **este estudo não edita o plano**. Vale para a opção C.

| Passo | Onde | O que | Aceite |
|---|---|---|---|
| 1 | jogo | **Piloto barato:** quatro trechos de 30 s (começando por rap antigo e rock) e página A/B, com as referências do usuário | o usuário ouve no celular e responde por gênero |
| 2 | kit | Composição: balanço, subdivisões, força por nota, acordes, viradas e transições | testes do kit; mesma entrada, mesmos bytes; as faixas de hoje saem byte a byte iguais |
| 3 | kit | Instrumentos dos gêneros aprovados, vindos do piloto | idem |
| 4 | kit | Mixagem, conferências de gênero, medida de volume; importação comprimida da música (3.5) | conferências reprovam uma faixa "laço" de propósito; APK e tempo de carga medidos no OPPO |
| 5 | jogo | Faixas 1 a 3 refeitas no gênero, mesma pauta | escuta do usuário; testes de pauta sem mudança |
| 6 | jogo | Malandro e Martelo já nascem no gênero (L.5); o chefe é decidido à parte | como as de hoje, mais a escuta |
| só se o piloto reprovar | kit e jogo | Tocador de amostras e amostras CC0 do gênero reprovado, com registro | licença lida na origem e em `licencas.md` |

Ordem sugerida em relação à L.5: fazer os passos 1 a 3 **antes** da faixa do malandro, para ela não nascer como "beat"
e ser refeita. Total estimado [I]: 14 a 22 sessões, das quais 2 a 3 até o usuário ouvir o piloto.

## 6.1 Segunda opinião

Revisor Fable, somente leitura, em 2026-12-15. Concordou com o caminho em etapas e mudou o estudo em: piloto feito no
jogo antes de ampliar o kit; saída para a recusa por composição; o risco das duas primeiras lutas; o chefe fora da
decisão; o custo em escutas do usuário; e cinco correções de fato (tríades, acentos, rosnado, importador mono, passos
do funk).

## 7. Fontes

- Código: `synth.py`, `sound_metrics.py` e `README.md` em `../studiokit/com.jungledegree.studiokit/Tools~/audio/`;
  `Editor/AudioClipImport.cs` do kit; `Tools/audio/*.py` deste jogo; GDD seções 3.2, 4.3, 5, 8, 11 e 12.
- Medidas: `ls -l Assets/BlowsPerMinute/Audio`, `du -sh Assets/BlowsPerMinute/Audio`, `ls -l C:\temp\lutador\*.apk`.
- Web (busca em 2026-12-15, não é leitura do texto de cada licença):
  [VCSL no GitHub](https://github.com/sgossner/VCSL), [VCSL, Versilian Studios](https://versilian-studios.com/vcsl/),
  [Virtuosity Drums na KVR](https://www.kvraudio.com/news/kvrdc21-versilian-studios-virtuosity-drums---free-jazz-drum-kit-library-for-windows-and-macos-sforzando-and-aria-player-52208),
  [SFZ Instruments, baterias](https://sfzinstruments.github.io/drums),
  [SFZ Instruments, baixos](https://sfzinstruments.github.io/basses),
  [Freesound, perguntas frequentes](https://www.freesound.org/help/faq),
  [BPB, 808 grátis (licença própria)](https://bedroomproducersblog.com/2016/10/26/free-808-samples/),
  [Play Console, tamanho do app](https://support.google.com/googleplay/android-developer/answer/9859372),
  [Android App Bundle](https://developer.android.com/guide/app-bundle).

## Referências de estilo do usuário (2026-12-15)

Só orientam andamento, balanço, timbres e clima; **a música é 100% original e o piloto não reproduz melodia, riff, trecho nem
amostra de nenhuma destas obras** (regras 5 e 7).
- **Dubstep:** Skrillex (Bangarang, Scary Monsters), Flux Pavilion (I Can't Stop), Knife Party (Bonfire), Subtronics, Ray Volpe.
- **Rock:** AC/DC (Back in Black, Thunderstruck), Black Sabbath (Paranoid, Iron Man), Led Zeppelin (Whole Lotta Love), Heart (Barracuda).
- **Funk brasileiro:** Rap da Felicidade (Cidinho & Doca), Nosso Sonho (Claudinho & Buchecha), Melô da Mulher Feia, Créu, Cerol na Mão (Bonde do Tigrão).
- **Rap boom bap:** Pete Rock & CL Smooth, DJ Premier, Run-DMC, Eric B. & Rakim, Public Enemy.

