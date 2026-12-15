# Estudo: as faixas do Stable Audio dentro do jogo

Estudo de 2026-12-15, sem implementação. Responde o que falta para as quatro faixas aprovadas na escuta (D13) virarem a
música das lutas, com a pauta saindo da grade da própria faixa, e propõe as entregas em ordem.

Como ler: o que tem número foi medido ou lido no código em 2026-12-15 (método no fim); **[C]** é conta feita sobre
esses números; **[I]** é inferência, ainda sem prova. Ninguém na sessão ouviu nada.

## Resumo

1. **Dá para usar as quatro faixas sem mudar o kit.** O kit já toca qualquer `AudioClip` com BPM fixo. Falta uma
   ferramenta de preparo no jogo, que entregue o mesmo formato `blowsperminute.song/2` de hoje.
2. **A grade é boa nas quatro**, inclusive no funk e no dubstep, que estavam em dúvida: andamento constante e o primeiro
   tempo no começo do arquivo.
3. **Camadas:** a mistura da IA vira uma camada só; aviso e batida do golpe, contagem e Fúria continuam feitos por
   script, no BPM da faixa. Não gasta créditos. Multipista fica como plano B.
4. **Duração:** rock, funk e dubstep já cabem na estrutura atual de 31 compassos. Só o rap precisa crescer 8 compassos, e
   ele se repete bem.
5. **Tamanho:** Vorbis descomprimido ao carregar reduziu o disco 5 a 10 vezes com **zero amostras de atraso** (testado no
   Unity do projeto). A mudança é no kit (K.x) e não bloqueia a primeira faixa.
6. **Um bloqueio novo, de licença:** os quatro WAVs trazem uma credencial de conteúdo (C2PA), e os termos da Stability
   proíbem removê-la de propósito. Cortar o arquivo, ou só importá-lo no Unity, produz um som sem ela. Resolver antes de
   pôr qualquer faixa no jogo (seção 7).

## 1. O que o kit já faz e o que falta

| Necessidade | Hoje | Falta |
| --- | --- | --- |
| Tocar uma faixa gravada com o relógio de áudio | `ScheduledAudio.Load(clips, bpm, beatsPerBar)` aceita de 1 a N camadas, com a mesma taxa e o mesmo número de amostras | nada |
| Mistura estéreo com camadas mono | a conferência é só de taxa e amostras, não de canais | provar em aparelho [I]; o importador do kit força mono (seção 5) |
| Deslocamento do primeiro tempo | não existe: a amostra 0 tem de ser o tempo 0 | nada no kit; o preparo corta ali |
| Pauta sem `synth.song` | `synth.strike_events` e `synth.chart_text` geram a pauta de padrões + BPM; `SongImport` lê qualquer JSON `song/2` | ferramenta no jogo |
| Pausa, anúncio, segundo plano | retoma do começo do compasso | nada |
| Laço ou salto de seção em tempo real | não existe | nada: a faixa sai do preparo já no tamanho final |
| BPM que muda no meio | não existe (um BPM por música) | K.x, só se o chefe acelerar |

**Regra 8 ("a pauta sai do mesmo arquivo que faz a música"):** continua valendo com outra leitura. Uma ficha por faixa
(WAV de origem com SHA-256, BPM, corte, partes, padrões de golpe) gera o áudio e a pauta na mesma execução. Se a
leitura for aceita, o texto da regra 8 é atualizado na M.1.

## 2. O que as quatro faixas têm dentro

Todas: 60,000 s (2.646.000 amostras), 44,1 kHz, 16 bits, estéreo.

| | Rock | Rap | Funk | Dubstep |
| --- | --- | --- | --- | --- |
| BPM por regressão | 125,998 | 91,996 | 132,000 | 140,023 |
| BPM a usar | 126 | 92 | 132 | 140 |
| Ataques perto do tempo 1, em relação à amostra 0 | +4 a +5 ms | +1 a +2 ms | +3 a +5 ms | +1 ms |
| Ataques fortes nas outras posições | +3 a +9 ms | 0 a +4 ms | +3 a +15 ms | −1 a +2 ms |
| Compassos inteiros (sobra) | 31 (0,95 s) | 23 (0) | 33 (0) | 35 (0) |
| Caixa, em semicolcheias do compasso | 4 e 12 | 4 e 12 | síncope (0, 4, 6, 11, 12) | 8 |
| Pico / amostras no teto | −3,2 dBFS | −4,9 | 0,0 / 313 | −4,9 |
| Perda ao virar mono | 0,45 dB | 0,26 | 0,11 | 0,74 |

O que isso decide:

- **O tempo 1 está na amostra 0.** Caixa em 4 e 12 (rock, rap) e em 8 (dubstep) confirma que o compasso também começa ali.
  No funk quem confirma são as quebras: quedas de volume nos compassos 8, 16 e 24, o fim de cada frase de 8.
- **Funk: a grade serve.** A medida fraca de antes (coerência 0,102) vinha de medir só o tempo; a música é sincopada. Na
  semicolcheia a concentração dos ataques médios é 0,96, a maior das quatro. Os ataques caem 3 a 15 ms depois da grade:
  adiantar o áudio cerca de 8 ms no corte centra o erro; conferir de ouvido.
- **Dubstep: pauta a 140**, com a caixa no tempo 3 (sensação de 70). Golpe pesado na caixa, golpes rápidos nos tempos.
  Contar a 70 daria uma grade grossa demais, porque o jogo só aceita golpe no tempo e na meia batida.
- **Funk estoura, mas pouco:** no máximo 6 amostras seguidas (0,14 ms). Baixar o volume não desfaz o corte; dá folga.
- **Trecho final do rock é denso:** a faixa de 1 a 4 kHz, onde o aviso do golpe é ouvido, sobe de −34 dB no começo para
  −20 a −24 dB nos 7 últimos compassos. Ali o golpe pode sumir: precisa abaixar a música em cada golpe (seção 3).

## 3. Camadas e Fúria

Hoje cada faixa tem 5 camadas (bateria, harmonia, melodia, golpes, Fúria). Na luta, só a Fúria muda de volume em tempo
real; as outras tocam sempre. Logo, a mistura única não tira nada do que o jogador já tem.

| Opção | Créditos | Prós | Contras |
| --- | --- | --- | --- |
| **A. Mistura + golpes + Fúria por script (recomendada)** | 0 | Mantém as faixas aprovadas; reaproveita `camada_furia.py` e os sons de golpe; 3 camadas em vez de 5 | A bateria sintética sobre bateria "real" pode soar estranha [I]: só o ouvido decide |
| B. Multipista no Stable Audio | ~6 cada (50 ÷ 8) | Permite tirar e pôr instrumentos na pausa | É outra geração, não a faixa aprovada [I]; separação entre pistas desconhecida |
| C. Separar a mistura por IA local | 0 | Mantém a faixa | Sem GPU nem ferramenta instalada, mais uma licença, artefatos. Descartada |

Na opção A, o preparo também:

- **abaixa a música em cada golpe** (o `duck_line` do `synth.py` já faz isso), para o aviso e a batida aparecerem;
- **esvazia a pausa de 4 compassos** (filtro e menos volume na mistura), porque nenhuma faixa traz uma queda de 4 compassos
  no lugar certo, e a Fúria precisa de espaço para entrar;
- **põe o compasso de contagem** antes da música, com os cliques do kit.

**Quando ir para a B:** se, na escuta da primeira faixa preparada, o usuário disser que a Fúria "não é da mesma música".

## 4. Duração e emenda

A luta de hoje tem 31 compassos: contagem 1, entrada 1, A 8, B 8, pausa 4, final 8, fim 1. A contagem é acrescentada
por script, então a faixa precisa dar **30 compassos**.

| Faixa | Compassos disponíveis | Luta de 31 compassos [C] | O que fazer |
| --- | --- | --- | --- |
| Rock 126 | 31 | 59,0 s | cortar no fim do compasso 30; a sobra de 0,95 s some |
| Rap 92 | 23 (o último já é o fim da música) | 80,9 s | repetir 8 compassos (23 + 8 = 31) e tirar 1 do meio ou da entrada |
| Funk 132 | 33 | 56,4 s | cortar em 30, usando as quebras de 8 em 8 como fronteira das partes |
| Dubstep 140 | 35 | 53,1 s | cortar em 30; os 8 primeiros são mais calmos e servem de entrada |

Para comparar, hoje: Rebite 77,5 s, Pistão 67,6 s, Pião 60,0 s. Nenhuma das quatro precisa de geração mais longa.

**Como emendar:** só em fronteira de compasso e em múltiplos de 4 ou 8, com fusão curta (10 a 20 ms) que termina na
fronteira, para não borrar o ataque. A repetição de 8 compassos no rap é segura no papel: a forma de onda de um compasso
e a do compasso 8 à frente têm correlação mediana 0,84 (funk 0,93; rock 0,42; dubstep 0,40). **Rock e dubstep variam
muito: não repetir sem ouvir.** Cada posição sai da conta `compasso × 4 × 60 ÷ BPM`, arredondada uma vez, para a grade não
acumular erro.

**Fim:** rock e dubstep ainda tocam no corte; o preparo põe o acorde final ou uma queda de um compasso.

## 5. Rotina de preparo

Um script no jogo, `Tools/audio/prepara_faixa.py` (nome a fechar na M.1), em Python com numpy e scipy, que já estão na
máquina. Não precisa de ffmpeg, GPU nem conta. O Vorbis fica por conta do Unity.

1. Lê a ficha da faixa e confere o SHA-256 do WAV de origem, que fica fora do repositório.
2. Mede BPM, primeiro tempo e erro por quarto da música. **Reprova** se o BPM fugir mais de 0,05 do declarado, se o erro
   mediano passar de 10 ms em algum quarto ou se o tempo 1 ficar a mais de 15 ms do esperado.
3. Corta na amostra do tempo 1, monta as partes em compassos inteiros e emenda.
4. Iguala o volume entre as faixas (o RMS de hoje varia 1,7 dB) e deixa o pico da mistura em **−4 dBFS**: o Vorbis
   aumentou o pico em até 2,1 dB no teste, e ainda entram as camadas de golpe e Fúria.
5. Sintetiza golpes, contagem e Fúria no BPM da faixa; gera a pauta e os ensaios (D9) dos mesmos padrões.
6. Grava WAVs + JSON `song/2`. Confere: camadas iguais em amostras, golpes a menos de 1 ms da grade (`song_check`), golpe
   acima da música entre 1 e 4 kHz.
7. Gera a página de escuta com três versões: **só a música**, **música + clique na grade** e **luta completa**. O clique
   é o jeito de o usuário conferir a grade de ouvido, que é a dúvida do funk e do dubstep.

## 6. Tamanho, memória e desempenho

**Teste feito:** as quatro faixas importadas num projeto Unity 6000.6.7f1 descartável, `DecompressOnLoad`.

| Formato (por minuto) | Tamanho no disco | Atraso | Amostras |
| --- | --- | --- | --- |
| PCM mono (hoje) | 5,29 MB | — | 2.646.000 |
| Vorbis 0,45 mono | 0,50 a 0,54 MB | 0 | iguais |
| Vorbis 0,70 mono | 0,55 a 0,61 MB | 0 | iguais |
| PCM estéreo | 10,58 MB | — | 2.646.000 |
| Vorbis 0,70 estéreo | 1,70 a 2,12 MB | 0 | iguais |

O atraso foi medido no começo, no meio e no fim de cada faixa. Isso é no Editor: **falta repetir no Android** e medir o
tempo de carga, que cresce porque o telefone descomprime.

- **Disco:** as músicas de hoje somam 97 MB em PCM, quase metade do APK de 196 MB. Em Vorbis mono cairiam para ~10 MB e o
  APK para ~110 MB [C]. Com isso, seis lutas deixam de ser problema de tamanho.
- **Memória não cai com Vorbis:** descomprimido, o som ocupa o mesmo que PCM. Por luta de um minuto: 26 MB hoje (5 camadas
  mono); 16 MB com 3 camadas mono; 21 MB com a mistura estéreo [C].
- **Carregar só a luta atual:** nem o jogo nem o kit chamam `LoadAudioData`/`UnloadAudioData`, e os clipes são
  pré-carregados; é provável que todas as músicas fiquem na memória juntas [I]. Com seis lutas seriam ~100 MB mono ou
  ~140 MB estéreo [C], contra o alarme de 450 MB (D24b: alarme, não limite). Medir antes de mexer; se confirmar, carregar ao escolher o adversário.
- **Durante a luta nada muda:** o som já está descomprimido e agendado no relógio de áudio. Menos camadas é menos mistura.
- **Mono ou estéreo:** começar em mono, que é o que o kit faz hoje. A perda medida é pequena (até 0,74 dB), mas quem
  aprovou ouviu em estéreo: a página da M.1 mostra os dois.

## 7. Licença e gasto

**C2PA (a resolver antes de entrar no jogo).** Cada WAV tem um bloco `C2PA` de 17.966 bytes. Os
[termos da Stability](https://stability.ai/terms-of-service) (vigência 30/09/2026, cobrem o Stable Audio pelo nome), seção
3(b)(10), proíbem "knowingly remove, obscure, disable, or circumvent" marca d'água, credencial ou informação de origem,
salvo o que a Stability, a documentação ou a lei permitirem. Não há exceção escrita para edição comum ou conversão.

- A posse da saída é do usuário (seção 4(a)) e nenhuma cláusula proíbe editar a música.
- O Unity não leva esse bloco para o APK [I], então **qualquer** uso em jogo o perde, mesmo sem corte. Uma licença
  comercial que proibisse isso não serviria para jogo nenhum, mas essa é leitura minha, não permissão escrita [I].
- **Proposta:** o usuário pergunta ao suporte do Stable Audio se cortar e converter para uso em jogo é permitido, e
  guardamos a resposta. Enquanto isso: guardar os originais intactos, registrar a origem em `licencas.md` e dizer nos
  créditos do jogo que há música gerada com IA. A seção 3(b)(9) também proíbe dar a entender que foi feita por humano.

**A registrar em `licencas.md`:** linhas de `rap_1`, `funk_1` e `dubstep_1` (hoje só há a do rock), com SHA-256, prompt,
plano e data; a cláusula C2PA; uma linha por WAV final, que o importador do kit exige, dizendo de que origem saiu. Os
termos próprios do stableaudio.com continuam sem leitura: `www.stableaudio.com/terms` abre, mas só o título veio no texto.
O usuário precisa abrir no navegador.

**A registrar em `gasto-ia.md`:** 0,00 € e os créditos usados por geração, incluindo as descartadas.

**Créditos (plano Free, 50 por mês, 4 por mistura de 1:00):** as quatro faixas usaram ~16 e sobram ~34 neste mês [C]; o
usuário confere o saldo, porque a duplicata do rock pode ter contado.

| Uso | Créditos [C] |
| --- | --- |
| As quatro faixas aprovadas, opção A | 0 |
| Música do chefe, 3 tentativas | 12 |
| Um rock mais lento para o Pistão, 2 tentativas | 8 |
| **Total previsto** | **20 de ~34** |
| Refazer tudo em multipista (6 músicas, 1 tentativa) | ~36, só no mês seguinte |

Plano pago só faria falta para muitas tentativas no mesmo mês ou para algo que o Free não ofereça. O menor é US$ 12 por
mês: cabe no teto de 15 €, mas fica perto ou acima do aviso de 10,50 € conforme o câmbio. **Não recomendado agora.**

## 8. Que gênero para que adversário (decisão do usuário)

Trocar o andamento muda a dificuldade. O que aperta é a distância entre dois golpes à meia batida [C]:

| BPM | 92 | 96 | 110 | 124 | 126 | 132 | 140 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Meia batida (ms) | 326 | 313 | 273 | 242 | 238 | 227 | 214 |

O Pistão ataca em pares à meia batida com janela de ±136 ms, justa para 110 BPM. A 126 a janela teria de cair para ±119 ms,
ou os pares ficarem mais espaçados.

| | Rebite (hoje 96) | Pistão (hoje 110) | Pião (hoje 124) | Malandro (4º) | 5º | Chefe |
| --- | --- | --- | --- | --- | --- | --- |
| **Opção 1** | rap 92 | sintetizada, depois rock a ~110 | rock 126 | funk 132 | dubstep 140 | nova |
| **Opção 2** | rap 92 | rock 126 | sintetizada, depois eletrônica | funk 132 | dubstep 140 | nova |
| **Opção 3** | rap 92 | rock 126 | funk 132 | nova | nova | dubstep 140 |

- **Opção 1:** a que menos mexe no que já foi ajustado (Rebite −4%, Pião +2%) e a dificuldade sobe em ordem. Contra: o
  Pistão fica por último e gasta ~8 créditos; dois robôs com rock se a nova também for rock.
- **Opção 2:** segue o estudo por gênero (rock combina com o peso do Pistão). Contra: o segundo adversário fica mais rápido
  que o terceiro e tem de ser reajustado; o Pião fica sem faixa.
- **Opção 3:** usa as quatro faixas já. O dubstep resolve o chefe em duas fases sem mudar de andamento: armadura em
  meio tempo (70), Rei em tempo cheio (140), na mesma música, **sem esperar o mapa de andamento do kit**. Contra: malandro
  e 5º precisam de faixa nova, Pistão e Pião são reajustados, e o chefe perde a colagem de 120 a 160 do estudo anterior.

**Inclinação da sessão, sem decidir: opção 1.** A ideia do chefe em meio tempo vale em qualquer opção, com outra faixa.

**As três faixas sintetizadas** ficam no jogo até a substituta de cada uma ser aprovada, e saem na mesma entrega, para não
pesar no APK. Os scripts ficam: são a fonte dos golpes, da contagem e da Fúria. A faixa do aquecimento
continua como está. O nome das faixas e os testes que fixam 5 camadas (`FightTests.cs:294`) mudam na M.2.

## 9. Riscos

| Risco | Sinal | Resposta |
| --- | --- | --- |
| C2PA sem permissão escrita | suporte nega ou não responde | não lançar com as faixas; voltar às sintetizadas ou a outra fonte |
| Golpe some dentro da música | conferência de 1 a 4 kHz, ou o usuário não ouve | abaixar mais a música no golpe |
| Fúria não combina | escuta da M.1 | multipista (~6 créditos) |
| Emenda audível no rap | escuta | outra fronteira; ou luta de 23 compassos |
| Grade certa no papel, errada no ouvido | versão com clique | ajustar o deslocamento, 1 ms por vez |
| Telefone demora a descomprimir | tempo de carga na K.x | carregar na escolha do adversário; PCM só nos golpes |
| Janela apertada em 132 e 140 | robôs de pauta fora da faixa de vitória | menos golpes à meia batida |
| Música parecida com a de outro usuário do Stable Audio | os termos não prometem exclusividade | aceitar; a identidade vem dos golpes e da Fúria |

## 10. Entregas propostas, em ordem

Uma sessão escrevendo por vez em cada repositório. Kit e jogo não andam juntos: o Unity do jogo compila o kit da pasta ao
lado. Os números K.x são do kit.

| # | Entrega | Onde | Depende de | Aceite |
| --- | --- | --- | --- | --- |
| 0 | **Decisões:** gênero por adversário (seção 8); pergunta ao suporte sobre C2PA; leitura dos termos do stableaudio.com | usuário | — | respostas em `decisoes.md` e `licencas.md` |
| 1 | **K.x-a: música de ritmo em Vorbis**, descomprimida ao carregar; estéreo opcional | kit | — | 0 amostras de atraso e mesmo tamanho contra o PCM, no Editor **e no aparelho**; tempo de carga medido no OPPO; PCM continua disponível; testes e validador do kit PASS |
| 2 | **M.1: ferramenta de preparo + uma faixa na página de escuta** (nada entra no jogo) | jogo | 0 (a faixa) | conferências da seção 5 PASS; licenças das quatro registradas; usuário aprova grade com clique, Fúria e golpe audível |
| 3 | **M.2: a primeira faixa numa luta** | jogo | 2, resposta do C2PA | importador PASS; robôs de pauta na faixa de vitória; EditMode PASS; build e luta inteira no OPPO; usuário joga e aprova |
| 4 | **M.3: as outras faixas dos adversários que já existem**; músicas na memória só da luta atual, se a medição pedir | jogo | 1, 3 | igual à M.2 por adversário; APK e PSS medidos antes e depois; faixas sintetizadas trocadas saem |
| 5 | **L.5c: malandro** (finta), já com a faixa dele | jogo | 2 | aceite da L.5 |
| 6 | **L.5d: 5º adversário**, já com a faixa dele | jogo | 2 | aceite da L.5 |
| 7 | **K.x-b: mapa de andamento no `BeatMap`**, só se o chefe mudar de BPM | kit | decisão do chefe | juiz, pauta e retomada de pausa certos através da mudança; um BPM só continua idêntico |
| 8 | **Chefe** em duas fases | jogo | 5, 6, e 7 se houver | aceite da L.5 + gate da D7 nos três aparelhos |

- **A K.x-a vem primeiro por ordem, não por necessidade:** M.1 e M.2 funcionam em PCM. Se o kit estiver ocupado, seguem.
- **A faixa da M.1** deve ser uma que não precise de emenda nem de robô reajustado. Na opção 1, o rock no Pião (124 → 126
  BPM); nas outras, o rap no Rebite, já com a emenda.
- **L.5c pode passar na frente da M.2**, com faixa sintetizada, se o C2PA demorar.

## Método

- Faixas em `C:\temp\lutador\ia-teste\`, lidas com `scipy.io.wavfile`. BPM: ataques em 180–2500 Hz e 35–120 Hz, regressão
  sobre a semicolcheia. Posição dos ataques: energia de 800–8000 Hz dobrada por compasso, janela de 1 ms, nas duas metades da
  faixa; um sinal sintético com batida em posição conhecida deu erro de até 1 ms. A banda grave errou 50 ms nesse mesmo
  teste, então **nenhuma posição aqui vem do bumbo**.
- Emenda: correlação entre compassos inteiros da mistura mono.
- Vorbis: projeto descartável em `C:\temp\lutador\vorbis-teste`, `-batchmode -nographics -executeMethod T.Run`; tamanho do
  importador, `AudioClip.GetData` e correlação cruzada com o PCM em três trechos por faixa.
- Código lido: kit `ScheduledAudio.cs`, `SongTransport`, `BeatMap.cs`, `AudioClipImport.cs`, `synth.py`; jogo
  `SongDefinition.cs`, `SongImport.cs`, `StageBeat.cs`, `FightDirector.cs`, `Opponents.cs`, `FightTests.cs`, `Tools/audio`.
- Termos lidos por um agente de leitura de páginas em 2026-12-15; o texto da cláusula deve ser conferido pelo usuário.
