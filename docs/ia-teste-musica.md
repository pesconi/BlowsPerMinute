# Teste de música por IA, um chefe (M.ia, D13 reaberta) — 2026-12-15

Objetivo: o usuário escolher a ferramenta ouvindo **a mesma encomenda** (chefe de rock, 126 BPM fixo) em cada uma. Ninguém
na sessão ouve. Nada disto entra no jogo antes da escuta, do registro em `licencas.md` e da pauta (a pauta exige BPM fixo).

## Prompt de estilo (copiar como está; sem artista, sem título, sem letra)

Rock instrumental de luta de chefe, 126 BPM fixo e constante, compasso 4/4, sem mudança de andamento nem de compasso.
Bateria seca e potente (bumbo no 1 e no 3, caixa no 2 e no 4, pratos no começo de cada parte), baixo elétrico em colcheias
junto com o bumbo, guitarras distorcidas com acordes abertos e um riff curto e marcante em pentatônica menor, clima
sombrio e metálico de robôs de sucata. Estrutura: introdução de 4 compassos só com bateria e riff, laço de 16 compassos
com o riff e acordes (bom para repetir), quebra de 4 compassos mais calma, clímax de 16 compassos mais cheio com
virada de bateria, fim seco. Sem vocal, sem letra, sem efeitos de multidão. Mixagem com bateria e baixo bem à frente.
(Negativo, onde a ferramenta tiver: voz, coro, letra, andamento variável, rallentando, fade lento.)

Duração pedida: 60 a 90 s. Se a ferramenta só der 30 a 47 s, vale o que vier e valem várias gerações do mesmo prompt.

## Estado das ferramentas (páginas oficiais, lidas em 2026-12-15; detalhe em `licencas.md`)

| | Stable Audio (Stability AI) | Suno |
| --- | --- | --- |
| Custo | Pesos abertos: grátis (licença comunitária, receita < US$ 1 mi, **registro obrigatório**). Site stableaudio.com: planos **não obtidos** (página sem texto para o leitor) | Grátis: **sem direitos comerciais**. Pro: US$ 10/mês (US$ 8 no anual, US$ 96/ano), 20 downloads/mês; Premier US$ 30 (US$ 24 no anual) |
| Uso em jogo | Comunitária permite uso comercial e o usuário é dono da saída; exige registro e, se distribuir o modelo/produto que o usa, "Powered by Stability AI" (só arquivos de áudio: leitura minha, provavelmente não aciona) | Ajuda oficial lista "video games" entre os usos do plano pago; direito vale para **download** feito com plano pago e é perpétuo (Termos); Suno não garante copyright |
| Pontos fracos | Open 1.0: até 47 s, "melhor em efeitos que em música" (modelo de 2024); Open Small: 11 s. **Stable Audio 3.0** (Medium, pesos abertos, "música completa") está na tabela comunitária, mas não li o modelo na Hugging Face. Máquina sem GPU NVIDIA (CPU: lento) | BPM só por texto (sem controle numérico confirmado): **o risco para a pauta**. Termos proíbem usar a saída para treinar outra IA (não é o nosso caso) |

## O que o usuário precisa fazer (a sessão não cria conta, não digita senha, não paga)

**Caminho 1, grátis, tentar primeiro (Stable Audio por pesos abertos ou pelo site):**
1. No navegador dele, abrir <https://stability.ai/stable-audio>, escolher a forma que ele preferir: (a) site stableaudio.com
   (plano grátis, se houver; **ele confere se o plano grátis permite uso comercial e me diz** antes de a faixa entrar no jogo), ou
   (b) baixar os pesos abertos "Stable Audio 3.0 Medium" (Hugging Face, exige login e aceitar a licença) e rodar local.
2. Se for usar para o jogo: registrar-se em <https://stability.ai/community-license> (obrigatório para uso comercial).
3. Colar o prompt acima; gerar 3 a 5 versões; baixar em **WAV**.
4. Colocar os arquivos em `C:\temp\lutador\ia-teste\` (nomes livres; anotar de que ferramenta cada um veio, num `origem.txt` na mesma pasta).

**Caminho 2, pago (Suno): `MAESTRO: PRECISA DO USUARIO`**
1. Decidir se paga **Pro: US$ 10 no mês a mês [I: a página lida só mostrava o efetivo do anual, US$ 8 ou 96 por ano; confira o valor na tela antes de pagar]**. Entra inteiro no teto de 15 euros do jogo
   (e no teto de 10 desta entrega). Recebe: 2.500 créditos/mês, 20 downloads/mês com direito comercial.
   Cancelar logo depois do teste: os downloads feitos continuam com direito (Termos, lidos em 2026-12-15).
2. Ele mesmo faz login e pagamento em <https://suno.com/pricing>, cola o prompt, gera, **baixa só o que servir** (cada download
   gasta cota e é o que concede o direito) em WAV se o plano der, senão MP3 (aí preciso do ffmpeg; ver abaixo).
3. Colocar em `C:\temp\lutador\ia-teste\` e anotar a origem em `origem.txt`.

Cota de teste enxuta: 3 versões baixadas no Suno bastam.

## Depois de os arquivos estarem na pasta

```powershell
py -3 -X utf8 Tools/audio/ia_teste/analisa_e_pagina.py
```

Mede duração, pico, volume, BPM e deriva da grade (aviso se o BPM não for 126 fixo) e gera `listen.html` às cegas (rótulos X1…,
mapa em `checks.json`). Servir por http local numa porta livre, só durante a escuta, e encerrar o servidor depois.
MP3 não é lido (a máquina não tem ffmpeg): preferir WAV, ou o usuário instala ffmpeg por sua conta.
Autoteste do script em WAV sintético de 126 BPM: BPM medido 126,0 (2026-12-15).

## Resultado das medidas, quatro gêneros (2026-12-15, plano Free, 60 s cada, 44,1 kHz, estéreo)

Todas pelo `analisa_e_pagina.py` (arquivos em `C:\temp\lutador\ia-teste\`: `stableaudio_1` = rock, `rap_1`, `funk_1`, `dubstep_1`).
Ninguém aqui ouviu; a escuta por gênero é do usuário. O BPM é estimado pelo fluxo de onsets (passo fino de 0,01).

| Gênero | Alvo | BPM medido | Deriva da grade | Pico (dBFS) | RMS (dBFS) | Aviso |
| --- | --- | --- | --- | --- | --- | --- |
| Rock | 126 | 126,0 | 7 ms | −3,2 | −17,1 | nenhum; 31,5 compassos |
| Rap boom bap | 92 | 92,0 | 10 ms | −4,9 | −16,1 | nenhum; 23 compassos |
| Funk carioca | 132 | 131,9 | 30 ms (no limite do aviso) | 0,0 (313 amostras no fundo de escala: **clipe**) | −15,9 | grade menos firme; 33 compassos |
| Dubstep, meio tempo | 140 | 70,0 | 14,5 ms | −4,9 | −17,6 | a medida pegou o **meio tempo** (70 = 140/2), esperado em half-time; a pauta conta a 140 |

Leitura: o andamento ficou fixo e no alvo nos quatro; o funk é o menos firme (30 ms de deriva, e clipa: normalizar ou
regerar); o dubstep só prova o 70 por onset, então a grade de 140 precisa ser conferida de ouvido. Marcar batidas para a pauta é
viável em rock, rap e dubstep; no funk, só depois de conferir a grade na escuta.
