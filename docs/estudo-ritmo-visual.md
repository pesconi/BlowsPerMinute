# Estudo — ritmo à vista, cores por golpe e fúria (2026-12-15)

Estudo de desenho pedido pelo usuário depois de jogar os três adversários no OPPO. **Nada foi implementado no jogo.**
As opções estão desenhadas e animadas, no tempo da batida, na página privada
https://claude.ai/artifact/4nnt8qtDSWbD48b1HHCnix (aceita toque e deslize; som de demonstração da própria página, não
é a faixa do jogo). As três decisões do usuário são as fichas D10, D11 e D12 em [`decisoes.md`](decisoes.md#pendentes).

## 1. O que o usuário disse

Gostou da dificuldade. Pediu: (1) cor diferente para cada golpe novo (esquiva lateral pode ser roxa; abaixar tem de
ter outra cor); (2) na fúria, poder atacar mais à vontade ("o robô tá travado, pelo menos o bpm deve aumentar");
(3) no treino inicial, uma informação visual da hora certa de bater e defender, com as próximas notas à vista; a ideia
dele é uma trilha horizontal que vem ao encontro do ponto de toque, "ou alguma outra ideia que passe o mesmo
sentimento".

## 2. O que foi lido (fatos, com a origem)

| Assunto | Como está hoje | Onde |
|---|---|---|
| Ensaio | o punho do robô acende 4 batidas antes (um compasso de ensaio por frase; todos os capangas ensaiam tudo) | `RehearsalPlan`, D9/T22 |
| Anel | fecha sobre o punho em 2 batidas (`ringBeats` = 2 nos três adversários; 1,25 s a 96 BPM, 0,97 s a 124) | `TimingRings`, `StrikeRings` |
| Sinal do meio | selo com toque ou seta e a palavra, só na última batida (`windUpBeats` = 1) | `FightHud.ShowSign` |
| Aquecimento no saco | **nenhum indicador de batida**: só o saco, a frase "TOQUE JUNTO COM CADA BATIDA" e o contador | `WarmUpFlow`, `GuideWords` |
| Página "COMO LUTAR" | seis linhas com figuras paradas; nada se move na batida | `StageHud`, T24 |
| Cores de golpe | **duas**: aparar `#2FCB5B`, toda esquiva `#4F5BFF`; abaixar, pular e ganchos usam a mesma | `OpponentDefinition.ColorOf`, T23 |
| Outras cores em cena | olhos `#7FD3EE` / `#FFC83A` (preparo) / `#FF5A2E`; perfeito `#FFD94D`, fora `#FF7373`, fúria `#FFB340`; laranja do estúdio `#FF9F43`; mãos `#1E9E8C` | `OpponentDefinition`, `FightDirector`, `UiRoleColors` |
| Golpes e gestos | direto = toque; por cima = deslize para baixo; ganchos = deslize para o lado (qualquer lado vale); rasteiro = deslize para cima. Par e encadeado não são tipos, são espaçamento na pauta | `FightKind`, `Opponents.cs` |
| Toque | tela inteira, um dedo só (o segundo dedo é ignorado; pedido ao kit já aberto na L.4e) | `GestureInput` (kit) |
| Pauta | texto `B1\|bpm\|4\|tick:tipo`, um andamento por faixa; sai do mesmo script que faz a música | `BeatMap` (kit), `Tools/audio/faixa_*.py` |
| Próximas notas | não há função pronta, mas `BeatMap.FirstAtOrAfter` e o `TimingRings.Collect` já dão os eventos à frente | kit e jogo |
| Andamento | 96, 110 e 124 BPM; **o kit não tem mapa de andamento** (o chefe da D5 já depende dele) | `BeatClock` (kit) |
| Fúria | só acontece se o fôlego do robô zerou antes da pausa; dura a pausa inteira (16 batidas, 7,7 a 10 s); **um toque por batida**, o segundo toque ou o toque fora vira erro ("NA BATIDA!"); dano 3 ou 4; o som do soco toca na hora do toque; anel e sinal ficam desligados; a pausa tem bumbo em 1 e 3 | `FightScore.BeginPause`, `FightReferee` 657-678, `FightDirector`, `faixa_rebite.py` |
| Camadas de som | o kit já liga e desliga uma camada no tempo (`ScheduledAudio.SetLayerVolume`) | kit |
| Tela | 1080×1920; sinal no centro; placas no topo; não há contador de combo | `StageHud` |

## 3. Indicador da hora certa

Regra comum às três opções: tudo sai da pauta e do relógio de imagem que o jogo já usa (`StageBeat.Beat`), em uma classe
pura com arrays fixos, como o `TimingRings`; nenhum relógio novo, nenhuma alocação por quadro. O ensaio e o anel da D9
continuam; o que muda é o que se soma a eles.

| Opção | O que é | Ganha | Risco |
|---|---|---|---|
| **A · Trilha de batidas** | faixa horizontal na altura dos punhos do robô (onde hoje fica o sinal); alvo fixo à esquerda, golpes vindo da direita, 4 batidas à frente; risco alto no começo do compasso; o que passou fica com a cor do resultado | mostra a distância até a hora e as próximas notas; serve igual no aquecimento, na luta e na fúria; substitui o sinal do meio | o olho largar o robô e jogar só na trilha (alta); repetir o que o ensaio já mostra; mais uma coisa saturada na tela (o GDD pede no máximo três) |
| B · Relógio do compasso | mostrador redondo no centro; o ponteiro dá uma volta por compasso; os golpes esperam na borda | pequeno; ensina a contar o compasso; casa com o par ensaio/ataque | leitura menos direta que uma fila; pares a meia batida ficam apertados; pouca antecedência útil |
| C · No robô e nas mãos | sem painel novo: fila dos próximos golpes sobre a cabeça do robô, o anel de hoje com cor e forma, quatro luzes do compasso nos punhos das faixas | o olho fica no robô; mais barato | mostra a ordem, mas a hora continua só no anel: resolve menos a queixa do treino |

Ideias descartadas: trilha vertical ou em profundidade (o usuário pediu para não ser vertical, e ela cobre o robô) e
dois fluxos convergindo para o centro (metade da antecedência em cada lado numa tela de retrato).

**Recomendação: A, em etapas.** É a que responde às duas partes do pedido (hora certa e próximas notas) e a única que
dá ao aquecimento um sinal de batida. Primeira etapa: o aquecimento e a luta do primeiro adversário; o usuário joga no
OPPO e decide se ela vai para os outros e para a fúria. Motivo da cautela (segunda opinião): a trilha mostra 4 batidas
à frente e o ensaio acontece 4 batidas antes, então os dois dizem a mesma coisa ao mesmo tempo; o ensaio (D9) pode
ficar redundante e o olho sair do robô, contra o pilar do GDD de que quem ouve a música sabe quando defender. Para
segurar isso: a trilha fica colada aos punhos, a nota pisca quando o robô ensaia aquele golpe, e a antecedência é dado
do adversário (o chefe pode mostrar menos, como já faz com o ensaio).

## 4. Código de cores

Uma cor por gesto do jogador, e junto uma forma que aponta o gesto (o daltônico lê a forma):

| Resposta | Golpe | Cor | Forma |
|---|---|---|---|
| Aparar (toque) | direto | verde `#2FCB5B` (a de hoje) | círculo com alvo |
| Esquivar ao lado | ganchos | roxo `#8A3FF0` | etiqueta apontando para o lado |
| Abaixar | por cima | azul-claro `#35C8FF` | etiqueta apontando para baixo |
| Pular | rasteiro | rosa `#FF5FA8` | etiqueta apontando para cima |
| (reserva) pesado / finta | ainda não existem | vermelho / branco | a definir na entrega deles |

- **Par e encadeado** não ganham cor (a resposta é a mesma): ganham ligação, como notas ligadas numa partitura. Barra
  grossa entre dois golpes a meia batida; fio fino entre golpes de batidas seguidas.
- **Conferência de daltonismo** (simulação de Machado para os três tipos, distância CIE76): entre as quatro cores, o
  pior par dá 26 (azul-claro e rosa, para quem não vê vermelho) e 18 (verde e azul-claro, para quem não vê azul, o
  tipo raro). As duas cores de hoje dão 38 no pior caso. Quatro cores nunca ficam tão separadas quanto duas: por isso
  a forma é obrigatória.
- **Por que não âmbar no abaixar** (primeira proposta, derrubada pela segunda opinião e pela conta): `#FFC300` fica a
  11 dos olhos do robô no preparo (`#FFC83A`) e a 17 do "PERFEITO!" (`#FFD94D`), quase a mesma cor. A T23 já tinha
  escolhido cores frias para ficar longe do calor do preparo. A página deixa comparar as duas.
- **Risco que fica:** o rosa do pular fica a 36 do vermelho de erro (`#FF7373`) e perto do vermelho reservado ao golpe
  pesado; em nota pequena a cor pesa mais que a forma. Conferir no OPPO na entrega; a troca é um dado.
- A regra de "três coisas saturadas por tela" do GDD continua valendo: só o golpe mais próximo aparece a 100%.

## 5. Fúria

O "robô travado" tem duas causas lidas no código: só vale um soco por batida e a música da pausa é a mais parada da
faixa. Quatro caminhos (na página dá para bater em cada um):

| Opção | O que muda | Socos em 16 batidas | Música e pauta | "A música manda" |
|---|---|---|---|---|
| Hoje | nada | 16 | pausa calma | sim |
| A · Batida dobrada | 1 compasso a um soco por batida, 2 a dois, o último a quatro | até 36 | mesma faixa e BPM; a bateria da pausa dobra; a grade da fúria vira dado | sim: toda casa é uma subdivisão da batida |
| **B · Toque livre** | todo toque é um soco; o que cai na batida ou no meio dela sai "em cheio" e tira o dobro | quantos o dedo der (teto por batida como dado) | etapa 1: nada muda na música; etapa 2: a bateria da pausa dobra | sim: o som do soco é resposta a toque e toca na hora, como hoje; o que é da música continua agendado |
| C · Acelerando | o andamento sobe durante a pausa | cerca de 22 no mesmo tempo | a faixa é refeita com andamento variável | sim, mas pede mapa de andamento no kit |

- **Acelerar rende pouco:** no mesmo tempo de pausa, subir de 96 até perto de 170 BPM dá uns 22 socos; dobrar a
  batida dá 36 sem mexer no andamento. E o mapa de andamento mexe no relógio, na calibração e nos robôs de pauta do
  kit. Fica melhor guardado para o chefe (D5), que já precisa dele.
- **Recomendação: B, em duas etapas.** É o que mais se parece com "atacar à vontade" e ainda paga quem bate no tempo.
  Etapa 1: só a regra (todo toque bate, com o som na hora), sem mexer nas faixas e sem escuta. Etapa 2: a bateria
  dobrada na pausa das três faixas, que só soa quando há fúria; aí **as três faixas voltam à página de escuta**
  (regra 5). A primeira ideia deste estudo era encaixar o som de cada soco na subdivisão seguinte; a segunda opinião
  derrubou: a espera (até 156 ms a 96 BPM) pareceria o mesmo "travado", e o jogo já trata som de resposta a toque como
  imediato.
- **Cuidados de desenho:** (1) o "em cheio" precisa de janela apertada e de grade larga (meia batida), senão apertar
  depressa acerta quase sempre; (2) tem de render com um dedo só (meia batida a 124 BPM são 4 toques por segundo; o
  pilar do GDD é "um dedo, uma mão"), então dois dedos são bônus, não requisito; (3) hoje os toques da fúria afinam a
  calibração de atraso (`ReportHitError`): no toque livre só os "em cheio" podem alimentá-la, ou nenhum; (4) o dano
  por soco cai (hoje 3 ou 4) para a conta fechar igual (T22: a luta perfeita nocauteia na pausa); (5) o robô reage a
  cada soco (tranco de cabeça alternado, faísca), dentro do pool.

## 6. O que é do jogo e o que é do kit

| Peça | Onde | Observação |
|---|---|---|
| Cores e formas por gesto | jogo | `OpponentDefinition` (quatro cores), selo novo no HUD, anel e ensaio leem a mesma fonte (T23) |
| Trilha | jogo | classe pura sobre a pauta (como `TimingRings`), vista em pool no HUD; entra também no aquecimento e na página "COMO LUTAR" |
| Fúria em toque livre | jogo | regras no `FightReferee`, dados no `OpponentDefinition`; na etapa 2, camada nova nos scripts das faixas, ligada por `SetLayerVolume` |
| K — dois dedos no `GestureInput` | kit | já pedido (L.4e); melhora a fúria B, mas ela não depende dele |
| K — mapa de andamento | kit | só para a fúria C e para o chefe; não entra se a decisão for A ou B |

Nenhuma das recomendações pede entrega nova do kit.

## 7. Tamanho, em entregas

| Entrega sugerida | Conteúdo | Tamanho | Exige o usuário |
|---|---|---|---|
| L.4g — cores e formas | quatro cores, selos, anel e cartões; testes de distância de cor | pequena (1 sessão) | olhar no OPPO |
| L.4h — trilha (feita; o usuário pediu nos três adversários, no lugar do sinal e dos selos: T30) | classe, vista, aquecimento, "COMO LUTAR" e a luta do primeiro adversário (o sinal do meio sai onde a trilha entra) | média (1 a 2 sessões) | jogar no OPPO e dizer se estende |
| L.4i — fúria, etapa 1 | toque livre, reação do robô, ajuste de dano, testes de nocaute | pequena a média (1 sessão) | jogar no OPPO |
| L.4j — fúria, etapa 2 | camada dobrada na pausa das três faixas | pequena (1 sessão) | escutar as três faixas |

Ordem sugerida: L.4g, L.4h, L.4i e L.4j, antes da L.5c, para os adversários 4 e 5 já nascerem com as cores e a
trilha. O gate da D7 não é exigido fora dos marcos, mas a trilha soma peças ao HUD: medir no OPPO na própria entrega.

## 8. Limites deste estudo

- A página é desenho para sentir as opções: não tem a calibração de latência do jogo e usa janelas mais largas.
- Nada foi medido no aparelho nem jogado por mão humana; legibilidade real e custo de quadro são [I] até a entrega.
- Os números de dano e o teto de socos da fúria na página são exemplos.
- Segunda opinião (Fable, somente leitura) sobre as três fichas; o que ela mudou está dito em cada seção.
