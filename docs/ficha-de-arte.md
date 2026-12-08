# Ficha de arte — BlowsPerMinute ("jogo lutador", nome provisório)

Entrega L.1 (2026-12-08). É a página que o guia do estúdio pede antes da primeira cena
([`jogo-novo.md`](../../studiokit/docs/jogo-novo.md), seção 2, ponto 4): quem é o vilão, como o herói aparece, a paleta
e a luz, a fonte, o tom do som e o público. Vai ao usuário como a decisão **D2** (a direção: tudo menos o chefe) e a **D5** (qual
chefe; não bloqueia a L.2) ([`decisoes.md`](decisoes.md#pendentes)); até ele aprovar, nada aqui entra no jogo. Página privada de prévia (imagens, fontes e escuta), para o celular:
https://claude.ai/artifact/PGAwbaGW1qyJ1kJiX2zEkz Desenho do jogo: [`gdd.md`](../../studiokit/docs/jogos/lutador/gdd.md)
(seções 4, 7 e 8).

**Como foi feita.** Tudo por código do estúdio, sem IA externa: as imagens saem do
[`Tools/arte/ficha_arte.py`](../Tools/arte/ficha_arte.py) (Blender 5.3 por script, no traço figurinha do estúdio: dois
tons com borda dura e um brilho, sombra puxada para o roxo, contorno de tinta, sem brilho especular), que importa os
materiais e as primitivas do `studiocast` (`bibopzi_conceitos.py`) e lê as malhas do próprio elenco (mãos C.1 e o
Bibopzi da multidão, com o atlas de rostos); os sons saem do [`Tools/audio/trechos_ficha.py`](../Tools/audio/trechos_ficha.py)
com a síntese do kit (`synth.song`). São **conceitos para decidir**, não peças do jogo: a cena de palco (L.2) refaz cada
coisa com o shader e as peças do kit, nos enquadramentos fixos, e passa no gate 3×.

Refazer (Git Bash, com o `studiokit` na pasta ao lado):

```sh
"/c/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup -P Tools/arte/ficha_arte.py -- /c/temp/lutador/l1/arte
py -3 -X utf8 Tools/audio/trechos_ficha.py 'C:\temp\lutador\l1\som'
```

As imagens desta página estão em [`ficha-de-arte/`](ficha-de-arte/) (WebP sem perda, convertidas dos PNG do script).

## 1. Adversário 1 — "Rebite", o novato (nome de trabalho)

![Rebite em guarda](ficha-de-arte/adversario1_guarda.webp)
![Rebite no preparo](ficha-de-arte/adversario1_preparo.webp)
![Rebite, silhueta](ficha-de-arte/adversario1_silhueta.webp)

- Capanga de sucata do Rei Sucata: cabeça de balde amassado com aba, tronco em V, ombreiras quadradas, canos de
  escape nas costas, um remendo de ferrugem e rebites no peito. Quina para vilão, metal **frio e escuro** (azul-aço).
- **O que bate é laranja:** as luvas são o único acento quente do corpo (mais a faixa da cintura, o calção do muay
  thai, em vermelho apagado). O jogador aprende uma regra só para todos os adversários: olhe as luvas laranja.
- **Olhos grandes com brilho:** azul frio em guarda; **acendem em amarelo quente no preparo**, com um halo, junto da
  antena e de um sopro de vapor dos canos. É o aviso visual do golpe (pilar 3 do GDD); apagam no nocaute e giram na
  letargia (L.2/L.3).
- Sobrancelhas de chapa inclinadas para o meio (cara de vilão, 13+), boca de grade.
- Silhueta pintada de preto ainda se reconhece (cabeça de balde com antena, ombreiras, luvas): ver o recorte acima, que
  é o tamanho de cerca de 1 cm no celular.
- No ringue mede 1,15 m contra os 0,79 m do Bibopzi: grande de frente, como o GDD pede.

## 2. O chefe — duas opções (GDD 12.9; decisão D5, até a L.5)

O Rei Sucata é, no universo do estúdio, um compactador de ferro-velho que se coroou rei com os próprios parafusos:
vaidoso e resmungão, mais ridículo que assustador, solta fumaça quando se irrita e tenta remendar-se durante a luta (o
GDD já diz que ele "conserta-se nas pausas").

**Opção A — o próprio Rei Sucata no ringue.**
![Rei Sucata](ficha-de-arte/chefe_a_rei.webp) ![Rei Sucata, silhueta](ficha-de-arte/chefe_a_silhueta.webp)

O compactador com esteiras, boca de prensa com dentes de aço, olhos redondos em órbitas, sobrancelhas pesadas, a coroa
de parafusos em latão fosco (o dourado vivo fica só para prêmio), chaminé com fumaça e braços de pistão com punhos de
chapa laranja. Silhueta larga e baixa, **diferente de todos os capangas** (que são de pé, humanoides).

**Opção B — a armadura do Rei Sucata.**
![Armadura do Rei Sucata](ficha-de-arte/chefe_b_armadura.webp) ![Armadura, silhueta](ficha-de-arte/chefe_b_silhueta.webp)

Um lutador de sucata alto, ombros com espetos, capacete com crista de parafusos e visor; o Rei Sucata pequeno pilota de
uma cabine no peito, atrás de um vidro escuro, com a coroa à vista. Silhueta humanoide, mais parecida com a dos capangas.

**Os dois na vista do jogo** (guarda do jogador, chefe no preparo, olhos acesos), um passo mais longe que o Rebite por
serem mais largos:
![Chefe A na vista do jogo](ficha-de-arte/chefe_a_vista.webp) ![Chefe B na vista do jogo](ficha-de-arte/chefe_b_vista.webp)

- A fica baixo e largo: as mãos tapam a parte de baixo dele (as esteiras), mas os olhos, a boca de prensa, a coroa e
  os punhos ficam à vista. Pesa contra ele: corpo de caixa (com rosto e braços, mas sem tronco), na silhueta lê-se
  como bloco com fumaça e a coroa quase some a 1 cm (segunda opinião). B lê-se como lutador, mas o rosto do Rei na
  cabine fica pequeno e a silhueta parece a de um capanga.
- Como o chefe só é modelado na L.5, a escolha vira uma ficha própria (D5), que não segura a cena de palco.

## 3. As mãos enfaixadas do Bibopzi (primeira pessoa)

![Guarda](ficha-de-arte/maos_guarda.webp) ![Preparo do adversário](ficha-de-arte/maos_preparo.webp)
![Esquiva](ficha-de-arte/maos_esquiva.webp) ![Aparada](ficha-de-arte/maos_aparada.webp)

- As malhas são as do `studiocast` 0.4.0 (`CastOrder.HandsFolder`: mão fechada e antebraço por lado, peças rígidas, o
  esquerdo espelho do direito), nas poses de exemplo do elenco: **guarda**, **esquiva** (a cabeça sai para o lado e
  roda; o golpe passa) e **aparada** (a mão cruza e bate na luva, com clarão de estrela: todo golpe tem clarão). A
  segunda imagem é a guarda com o adversário no preparo (olhos acesos).
- **Receita das faixas, do jogo** (o elenco só dá o UV): o UV0 dá a volta no braço (u) e corre ao longo dele (v, em
  metros do pulso). A mão inteira e o antebraço até 8,5 cm do pulso levam **pano na cor da pintura** enrolado em
  diagonal (34 voltas por metro, inclinadas 1,6 por volta) com **costura** num tom escuro da mesma cor; uma **listra
  creme** fecha a faixa; dali ao cotovelo, a tinta do Bibopzi; o punho de aço com rebite é do elenco.
- **A pintura que o jogador troca** (GDD 7.1) é a cor das faixas: aparece em toda tela, que é onde se vende uma
  pintura. Aqui, a de fábrica (verde-azulado). As mãos são uma das três coisas saturadas da tela. (A primeira versão
  tinha pano creme e a pintura só no antebraço, que quase não aparece; a segunda opinião apontou o desvio do GDD e foi
  trocada antes de mostrar.)
- As mãos são as peças rígidas do elenco com a sombra arredondada (subdivisão só na prévia; na L.2 o shader do kit faz
  a borda dura sobre a malha do elenco).
- **Chapéus** (o guia do estúdio pede pinturas e chapéus do herói): em primeira pessoa a cabeça não aparece; o chapéu
  só aparece no retrato do HUD e na plateia. Os chapéus do elenco (`chef`, `heli`, `fire`) entram na loja da L.6; o
  adereço no alto da cabeça dos Bibopzis da plateia é a mola do próprio personagem.
- O rosto do Bibopzi aparece no retrato do HUD (atlas de rostos do elenco), não nesta ficha.

## 4. Paleta e luz do ringue

![O ringue](ficha-de-arte/ringue.webp)

| Papel | Cor | Observação |
|---|---|---|
| Aço escuro / aço / aço claro (vilões) | `#343D57` / `#56617F` / `#8E98B4` | frio e escuro |
| Ferrugem (remendos) | `#7D5446` | quente apagado, secundário |
| Luvas: o que bate | `#FF6A1F` | o acento quente; a família de cor da ameaça |
| Olhos em guarda / no preparo | `#7FD3EE` / `#FFC83A` | o preparo acende |
| Coroa do Rei Sucata | `#C99A3A` | latão fosco; dourado vivo só para prêmio |
| Herói: faixa (a pintura) / costura / listra / antebraço | `#27B39E` / `#17786A` / `#F4EDE1` / `#1E9E8C` | a pintura de fábrica |
| Lona / marca do centro / avental | `#C9C0D6` / `#AEA2C2` / `#4B4363` | lilás claro, fundo |
| Cordas (cima → baixo) | `#4D5D91` / `#E6DFD3` / `#A24B58` | apagadas, 60–70% |
| Postes / protetores | `#4F4C66` / `#8B4552` | |
| Salão | `#17142A` | escuro, roxo |
| Holofote | `#FFF0C8` | branco quente |
| Plateia | as pinturas do Bibopzi a 55% da saturação, 85% da claridade | fileiras do fundo mais escuras |
| Clarão da aparada | `#FFF4B0` | |
| Tinta (contorno) | `#261F33` | a do elenco, nunca preto puro |

- **Luz:** de cima e da esquerda, dois tons de borda dura e um brilho, sombra colorida (para o roxo), sombra de contato
  na lona. **Holofotes que pulsam na batida:** quatro lâmpadas numa treliça e uma poça de luz na lona, cheias na batida
  e a meia força entre batidas (a 2ª, 3ª e 4ª imagens das mãos estão "na batida"; a 1ª, entre batidas). Sem feixes de
  luz transparentes: por cima das figuras eles lavavam o contorno (testado nesta sessão e tirado).
- **Plateia de Bibopzis** do elenco (nível de multidão) com rostos do atlas (neutro, esforço, susto, "ui!": a plateia
  sente os golpes; os rostos de bochecha rosada ficaram de fora para não puxar ao infantil), a 55% da saturação, cinco
  fileiras em arquibancada, as do fundo caindo para o escuro; na cena de palco ela salta no ritmo (figurinhas do kit).
- **Três coisas saturadas por tela:** as mãos (verde-azulado), o laranja das luvas do adversário e, quando houver, o
  prêmio (dourado). Lona, cordas e plateia ficam abaixo (60–70%; a plateia, 55%).

## 5. Fonte

Uma fonte gorda e arredondada, de licença livre registrada, com contorno e sombra, em três tamanhos
([`padrao-de-arte.md`](../../studiokit/docs/padrao-de-arte.md), tipografia). As três candidatas são da biblioteca do
Google Fonts, todas com a **SIL Open Font License 1.1** (uso comercial livre, pode embutir no jogo; só não pode vender a
fonte sozinha nem usar o nome reservado numa versão modificada):

| Fonte | Desenho | Por que |
|---|---|---|
| **Lilita One** (recomendada) | gorda, cantos arredondados, um pouco condensada | tem atitude de cartaz de luta sem perder o redondo do estúdio; números grossos para dano e vereditos |
| Baloo 2 ExtraBold | redonda e macia | a fonte dos outros jogos do estúdio; mais amigável, puxa para o infantil num jogo de luta |
| Titan One | muito gorda e redonda | pesada e divertida; ocupa mais largura nos botões de duas palavras |

A página de prévia mostra as três com contorno e sombra (pela folha de estilos do Google Fonts; nenhum arquivo foi
baixado nesta sessão). **Não verificado nesta sessão:** a licença e os autores vêm de memória; a cobertura de idiomas
também (as três cobrem o latim com acentos do português e do inglês; outros alfabetos dependem da D3, mercado e
idioma). Origem e licença conferem-se no arquivo ao baixar: o arquivo
da fonte escolhida entra no jogo na L.2, baixado do repositório oficial (`github.com/google/fonts`, pasta `ofl/`), com o
`OFL.txt` ao lado e a linha no registro de licenças do jogo. Autores [memória, não verificado; confere-se no `OFL.txt`]:
Lilita One, Juan Montoreano; Baloo 2, Ek Type; Titan One, Rodrigo Fuenzalida.

## 6. Tom do som

Dois trechos por síntese própria (`synth.song` do kit: só matemática, sem amostras, sem IA), em quatro camadas
(bateria, baixo e harmonia, solo, golpes), na **página de escuta do kit**. Ninguém na sessão ouviu: as medidas abaixo
são dos bytes.

| Trecho | O que é | Medido nos bytes |
|---|---|---|
| `Trecho1_Novato` | adversário 1: Mi menor, **96 BPM**, batida reta, metal no contratempo, baixo quadrado; contagem de 1 compasso e 8 de luta; golpes só nas batidas | 22,500 s = 9 compassos exatos; 34 ataques da camada de golpes, o pior a 0,091 ms da grade; 15 golpes da pauta, o pior a 0,011 ms do seu ataque |
| `Trecho2_Chefe` | chefe, parte final: Lá menor, **144 BPM**, baixo rosnado, acordes curtos, solo uma oitava acima; golpes nas meias batidas e dois golpes pesados seguros | 21,667 s = 13 compassos exatos; 89 ataques, o pior a 0,079 ms; 51 golpes, o pior a 0,011 ms |

- Cada golpe soa como um **aviso** meia batida antes (um "ping" cuja altura diz o tipo, e um sopro que cresce) e uma
  **batida metálica** em cima do tempo. Tipos propostos para a pauta deste jogo: 0 aparar (toque), 1 golpe por cima
  (deslizar para baixo), 2 e 3 golpes pelos lados (deslizar para longe deles), 4 golpe pesado (segurar a guarda); o
  significado final é da L.3. Hoje os tipos se distinguem no som só pela altura do "ping" do aviso; para
  quem joga no mudo (GDD 12.13), o tipo tem de se ver no preparo (qual braço recua, de que lado), o que entra na L.3.
- O chefe que acelera de parte em parte (120 → 160 do GDD) pede mapa de andamento no `BeatMap` do kit, que hoje tem um
  andamento por música (T69 do kit): fica como pedido ao kit para a L.5; o trecho 2 é a parte final, num andamento só.
- Os WAV **não são versionados** (8 arquivos, 15 MB de trechos de tom que não entram no jogo), um desvio consciente
  do padrão de arte, seção 3 ("o que é gerado é versionado"), registrado como técnica T4: o script os refaz byte a
  byte e o SHA-256 de cada arquivo fica aqui. As faixas do jogo (L.3 e L.5) são versionadas.

  - `Trecho1_Novato_Drums.wav` `6abcfee356580884cf086f5170b8f312d7fcb332bfec813dca69f4de4fddaa99`
  - `Trecho1_Novato_Harmony.wav` `6242d24131f550003fc5504267ee8d351217e044f56a4d8ad262c8315b7dbba2`
  - `Trecho1_Novato_Lead.wav` `51bf489412a4252d3ea6158ff3427452ecc9ac49046e100b856c5515bd213c02`
  - `Trecho1_Novato_Strike.wav` `9f9a26e6654beae9d9ca7bfd89f94593e399e11f82cafad01ca1ea2d217b0f2b`
  - `Trecho1_Novato_Chart.txt` `575fdceb610b3c39c2e069f5d2d8a0bb7be06ffcd6637c7c562c68a023065a7f`
  - `Trecho2_Chefe_Drums.wav` `2a1776079bdf0d525d9e745c1a1add7919b835dfb6f035ebbf8a1d8f42b18b28`
  - `Trecho2_Chefe_Harmony.wav` `5063f6e1fb477c2c7bf84fc60f24f533d98d76dbb3dd3988ecabd4fd42b7dd46`
  - `Trecho2_Chefe_Lead.wav` `da2958a973cf814f1b94aa5c509b812bb86f58a968b4e43eace3624af409d32e`
  - `Trecho2_Chefe_Strike.wav` `0005ecb9c8103e2fbe708b062f675596511dc16bf6293217c0c0ed4d5c92e8cd`
  - `Trecho2_Chefe_Chart.txt` `af09aa941451ac622671d2568edbbbfc5f21ae586f762a2a7d38f8e8177b7286`

## 7. Público 13+

- Não destinado a crianças, como o jogo de corrida do estúdio. Vilões com **cara de vilão** (sobrancelha de quina, olhos
  que acendem), metal escuro, humor de adolescente (o Rei vaidoso que solta fumaça), sem sino nem xilofone.
- Violência de fantasia leve **entre robôs**: nenhum humano em cena, nada de sangue (faíscas, vapor, peças que voam). O
  Bibopzi só defende; o ataque é o contra-ataque automático.
- Na loja: a classificação indicativa sai do questionário do Google Play (violência de fantasia entre robôs); o
  público-alvo declarado é 13+, "não destinado a crianças", o que mantém os anúncios fora das regras de apps para
  crianças (o kit já trata o consentimento). Isso é da L.7 e da L.9.
- A vitrine da loja (ícone, capturas, vídeo) é revista contra esta lista antes de publicar (L.9).

## 8. Conferência "o que é low-cost" (antes de mostrar)

Feita sobre as 14 imagens, item a item da lista do [`padrao-de-arte.md`](../../studiokit/docs/padrao-de-arte.md),
seção 1:

| Item | Resultado |
|---|---|
| 1. Forma padrão do programa | nenhuma figura é uma primitiva solta: tudo é composto, chanfrado e com detalhe secundário (rebite, remendo, junta, cano) |
| 2. Cor chapada sem luz | dois tons + brilho com contorno em toda figura; lona e poça de luz são cenário, com contorno nas bordas do ringue; o clarão da aparada é uma estrela chapada de efeito (tolerável como efeito, segunda opinião) |
| 3. Personagem sem rosto | adversários com olhos grandes, brilho e sobrancelhas; a plateia com os rostos do atlas do elenco (corrigido nesta sessão: a primeira prévia saiu sem rosto e não foi mostrada) |
| 4. Vilão que é um objeto | o compactador da opção A tem rosto, braços e atitude; a segunda opinião o achou no limite (corpo de caixa sem tronco, silhueta de bloco): é um ponto da D5 |
| 5. Interface do programa | não há interface nas imagens; a fonte vai na página com contorno e sombra |
| 6. Ganho sem festa | a aparada tem clarão; o estouro, o número e o som entram na fatia (L.3) |
| 7. Som de biblioteca ou infantil | síntese própria, peças eletrônicas de metal, sem sino nem xilofone |
| 8. "Depois a gente arruma" | as prévias são conceitos para decidir; nada delas entra no jogo sem refazer no padrão (L.2). A sombra em lascas das faixas (segunda opinião) foi corrigida antes de mostrar |

## 9. O que vem depois da aprovação (L.2, cena de palco)

Modelo do adversário aprovado (e do chefe escolhido, na L.5) como dados simples pela fábrica de modelos do kit;
faixas como material do jogo sobre o UV das mãos do elenco; ringue, lona, cordas, holofotes que pulsam na batida e a
plateia em figurinhas; a fonte baixada com a licença; capturas nos enquadramentos fixos e o gate 3× a 60 fps no aparelho
da D4 (sem a D4 a L.2 faz tudo, menos o aceite de desempenho).
