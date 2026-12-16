# Registro de licenças

Tudo o que entra no jogo e não é código deste repositório: de onde veio, a licença e o arquivo da licença ao lado. Regra 5
do estúdio: imagens, modelos e áudio saem de código do estúdio; fonte, som ou imagem de terceiros só com a licença
registrada aqui. Os testes EditMode conferem que cada som e a fonte do jogo estão nesta lista.

## Fontes

| Arquivo | Origem | Licença | Conferido |
| --- | --- | --- | --- |
| `Assets/BlowsPerMinute/Fonts/LilitaOne-Regular.ttf` | Lilita One, de Juan Montoreano. Baixada do repositório oficial `github.com/google/fonts`, pasta `ofl/lilitaone`, commit `1179807583d55291a13604e30b6affd988d08bb4` (fonte de origem: `googlefonts/lilitaone`, commit `d3687864827cfeca4a14baaeaee95d151c37a6b9`). SHA-256 `f5b641c45c69d772ee4eda687bc9fda411d5cad6b0b45371491da4580cbc8d59`. | SIL Open Font License 1.1 ("Copyright (c) 2011 Juan Montoreano (juan@remolacha.biz), with Reserved Font Name Lilita"), texto inteiro em `Assets/BlowsPerMinute/Fonts/OFL.txt` (do mesmo commit). O arquivo vai sem modificação; o atlas SDF gerado pelo Unity é uso da fonte, não versão modificada. Não vender a fonte sozinha nem usar o nome "Lilita" em versão modificada. | L.2, 2026-12-08: licença e autor lidos no `METADATA.pb` e no `OFL.txt` baixados (decisão D2). |
| `Assets/TextMesh Pro/Fonts/LiberationSans.ttf` | Recursos essenciais do TextMesh Pro (pacote `com.unity.ugui` 2.6.0, importados pela configuração). Fonte de reserva do TextMesh Pro; o jogo não a usa em nenhum texto. | SIL Open Font License 1.1, texto em `Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt` (vem no pacote). | L.2, 2026-12-08. |

## Sons

Feitos pelo estúdio, por síntese em código (sem IA externa, sem amostras de terceiros), com o sintetizador do kit
(`com.jungledegree.studiokit/Tools~/audio/synth.py`). A faixa 1 segue a especificação do trecho aprovado na ficha de arte
(decisão D2: mesmo andamento, tom e timbres; a parte A é o trecho ouvido); o aquecimento e os efeitos são novos e vão ao
usuário na página de escuta da L.3 antes de serem dados como aprovados. Licença: do estúdio.

| Arquivo | Como refazer | Conferido |
| --- | --- | --- |
| `Assets/BlowsPerMinute/Audio/Faixa2_Pistao_Drums.wav` | `py -3 -X utf8 Tools/audio/faixa_pistao.py` (determinístico, como a faixa 1) | L.5a, 2026-12-14: feito pelo script; aguarda a escuta do usuário (regra 5). |
| `Assets/BlowsPerMinute/Audio/Faixa2_Pistao_Harmony.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa2_Pistao_Lead.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa2_Pistao_Strike.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa2_Pistao_Fury.wav` | `py -3 -X utf8 Tools/audio/faixa_pistao.py` (camada da fúria, `Tools/audio/camada_furia.py`; determinística) | L.4j, 2026-12-15: feito pelo script; aguarda a escuta do usuário (regra 5). |
| `Assets/BlowsPerMinute/Audio/Faixa6_Rei_Drums.wav` | `py -3 -X utf8 Tools/audio/faixa_rei.py` (síntese própria, determinística, sem IA; 124 BPM, faixa provisória do chefe até a de IA do Stable Audio) | L.6, 2026-12-15: feito pelo script; aguarda a escuta do usuário na página de escuta (regra 5). |
| `Assets/BlowsPerMinute/Audio/Faixa6_Rei_Harmony.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa6_Rei_Lead.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa6_Rei_Strike.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa6_Rei_Fury.wav` | `Tools/audio/faixa_rei.py` (camada da fúria, `Tools/audio/camada_furia.py`; determinística) | idem |
| `Assets/BlowsPerMinute/Audio/PiaoRock_Music.wav` | **música gravada por IA (Stable Audio, plano Free, 2026-12-15)**, cortada e normalizada pela `Tools/audio/prepara_faixa.py` (registro completo na seção "Arquivos derivados da M.1" abaixo; SHA-256 `ab88dc67…`) | M.2, 2026-12-15: entrou no jogo **só para desenvolvimento**. Uso comercial confirmado pelo usuário em 2026-12-15 (sem item aberto); C2PA fechada. |
| `Assets/BlowsPerMinute/Audio/PiaoRock_Strike.wav`, `PiaoRock_Fury.wav` | sintetizadas pelo kit na mesma execução da `prepara_faixa.py` (nenhum áudio da IA; golpes e fúria), SHA-256 `ebb46b9f…` e `6428de87…` | M.2: próprias; aguardam a escuta no aparelho (regra 5). |
| `Assets/BlowsPerMinute/Audio/RapRebite_Music.wav` | **música gravada por IA (Stable Audio, plano Free, 2026-12-15)**: `rap_1.wav` (SHA-256 `787e567a…`), rap a 92 BPM, cortada e normalizada pela `Tools/audio/prepara_faixa.py build fichas/rap_rebite.json` (registro na seção "Arquivos derivados da M.3"; SHA-256 `48d10884…`) | M.3, 2026-12-15: entrou no jogo **só para desenvolvimento**, no lugar da faixa sintetizada de Rebite. Uso comercial confirmado pelo usuário em 2026-12-15 (sem item aberto). |
| `Assets/BlowsPerMinute/Audio/RapRebite_Strike.wav`, `RapRebite_Fury.wav` | sintetizadas pelo kit na mesma execução da `prepara_faixa.py` (nenhum áudio da IA), SHA-256 `08a447c1…` e `58d41605…` | M.3: próprias; aguardam a escuta do usuário (regra 5). |
| `Assets/BlowsPerMinute/Audio/FunkMalandro_Music.wav` | **música gravada por IA (Stable Audio, plano Free, 2026-12-15)**: `funk_1.wav` (SHA-256 `c3db7ff7…`), funk a 132 BPM, cortada e normalizada pela `Tools/audio/prepara_faixa.py build fichas/funk_malandro.json` (registro na seção "Arquivos derivados da M.3"; SHA-256 `d82eab59…`) | M.3, 2026-12-15: entrou no jogo **só para desenvolvimento**, no lugar da faixa sintetizada de Malandro. Uso comercial confirmado pelo usuário em 2026-12-15 (sem item aberto). |
| `Assets/BlowsPerMinute/Audio/FunkMalandro_Strike.wav`, `FunkMalandro_Fury.wav` | sintetizadas pelo kit na mesma execução da `prepara_faixa.py` (nenhum áudio da IA), SHA-256 `3d557893…` e `3a91f5d9…` | M.3: próprias; aguardam a escuta do usuário (regra 5). |
| `Assets/BlowsPerMinute/Audio/DubstepMartelo_Music.wav` | **música gravada por IA (Stable Audio, plano Free, 2026-12-15)**: `dubstep_1.wav` (SHA-256 `83f35763…`), dubstep a 140 BPM, cortada e normalizada pela `Tools/audio/prepara_faixa.py build fichas/dubstep_martelo.json` (registro na seção "Arquivos derivados da M.3"; SHA-256 `9e629bc2…`) | M.3, 2026-12-15: entrou no jogo **só para desenvolvimento**, no lugar da faixa sintetizada de Martelo. Uso comercial confirmado pelo usuário em 2026-12-15 (sem item aberto). |
| `Assets/BlowsPerMinute/Audio/DubstepMartelo_Strike.wav`, `DubstepMartelo_Fury.wav` | sintetizadas pelo kit na mesma execução da `prepara_faixa.py` (nenhum áudio da IA), SHA-256 `2203d0b1…` e `62d3cf9e…` | M.3: próprias; aguardam a escuta do usuário (regra 5). |
| (removidos na M.2) `Faixa3_Piao_*.wav` e `faixa_piao.py` | a faixa sintetizada de 124 BPM do Pião, trocada pelo rock gravado (D13, opção 1) | sem uso; fica só no histórico do git. |
| `Assets/BlowsPerMinute/Audio/Efeito_EnsaioBaixo.wav` | `py -3 -X utf8 Tools/audio/faixa_rebite.py` | L.5b: ensaio do golpe rasteiro, mesma receita dos outros ensaios. |
| `Assets/BlowsPerMinute/Audio/Efeito_EnsaioFinta.wav` | `py -3 -X utf8 Tools/audio/impactos.py` (determinístico) | L.5c (receita movida para `impactos.py` na M.3): ensaio da finta (um golpe que se desfaz), mesma receita dos outros ensaios. |
| `Assets/BlowsPerMinute/Audio/Aquecimento_Drums.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Aquecimento_Harmony.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Aquecimento_Lead.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Aquecimento_Strike.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_Aparada.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_Esquiva.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_Golpe.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_Contra.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_Furia.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_Compasso.wav` | `py -3 -X utf8 Tools/audio/faixa_rebite.py` (síntese própria, determinística) | L.7b: o tique que marca cada batida durante a fúria do adversário; **aguarda a escuta do usuário** (regra 5). |
| `Assets/BlowsPerMinute/Audio/Efeito_Gongo.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_Nocaute.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_Vitoria.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_Derrota.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_EnsaioReto.wav` | idem | L.4b, 2026-12-09: feito pelo script (o ensaio da decisão D9); aguarda a escuta do usuário. |
| `Assets/BlowsPerMinute/Audio/Efeito_EnsaioCima.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_EnsaioEsquerda.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_EnsaioDireita.wav` | idem | idem |

## Modelos e imagens

Feitos pelo estúdio em código: os modelos do palco e do adversário (`Tools/blender/palco.py`, `Tools/blender/rebite.py`, `Tools/blender/saco.py`, `Tools/blender/anel.py`,
dados em `Tools/blender/out`) pela fábrica de modelos do kit; o personagem, as mãos e o atlas de rostos vêm do pacote
`com.jungledegree.studiocast`; o círculo, a estrela e a borda vermelha da interface (`Assets/BlowsPerMinute/UI/Circle.png`, `Star.png`, `Edge.png`)
são desenhados pela configuração. Licença: do estúdio.

## Música e som por ferramenta de IA externa (teste M.ia, D13; leitura de 2026-12-15)

Regra 5 (revisada em 2026-12-15): ferramenta externa vale com licença lida e registrada aqui **antes** de o ativo entrar.
Leitura feita por agente nas páginas oficiais; **nenhum arquivo gerado existe ainda**, então nada abaixo aprova ativo
algum. Cada arquivo que vier entra na tabela "Sons" com ferramenta, plano, data e prompt. Gasto: [`gasto-ia.md`](gasto-ia.md).

### Stable Audio (Stability AI)

| Fonte (data da página) | O que diz |
| --- | --- |
| <https://stability.ai/community-license-agreement> ("Last Updated: July 5, 2024"; mesmo texto no `LICENSE.md` do Stable Audio Open 1.0) | Acesso gratuito para quem tem receita anual < US$ 1.000.000 (soma de afiliadas). Uso comercial permitido (Seção III), não exclusivo, revogável; **registro obrigatório** em <https://stability.ai/community-license> para uso comercial. Acima do teto a licença termina e pede licença Enterprise. "You own any outputs" (IV c iii). Proibido usar material ou saídas para criar/melhorar modelo fundacional. Ao distribuir o modelo ou produto que o use: texto da licença, arquivo Notice e "Powered by Stability AI" (leitura minha, [I]: distribuir só arquivos de áudio provavelmente não aciona). |
| <https://stability.ai/license> (sem data) | Tabela: Comunitária (< US$ 1 mi) inclui "Stable Audio 3.0"; Large só por API/Enterprise; **Medium** (música completa) e **Small/Small SFX** com pesos abertos. "Trained on fully licensed data". |
| <https://huggingface.co/stabilityai/stable-audio-open-1.0> e `-small` (sem data) | Licença "stability-ai-community"; para uso comercial remetem a stability.ai/license. Open 1.0: até 47 s, estéreo 44,1 kHz, treinado só com áudio CC0/CC BY/CC Sampling+, "melhor em efeitos do que em música", sem vocais realistas; Open Small: até 11 s. Acesso com login e aceite (gated). Modelo de 2024. |
| <https://stability.ai/terms-of-service> ("Effective: September 30, 2026") | Você é dono da saída (na medida da lei); proibido tirar marca d'água/credenciais de conteúdo; não dizer que a saída é feita por humano; créditos expiram em 1 ano. |
| <https://stableaudio.com/pricing> | **Não lido** (página sem texto para o leitor); `/terms-of-use` deu 404. Planos, preço e se o plano grátis permite uso comercial: **não confirmados** (o usuário confere na tela dele). |

Pendências: Stable Audio 2.0/2.5 não aparecem nas páginas lidas; a página "Core Models" que define "Models" no contrato não foi lida;
a Jungle Degree Lda é a entidade a registrar (o usuário faz o registro).

### Suno

| Fonte (data da página) | O que diz |
| --- | --- |
| <https://suno.com/pricing> (sem data) | Free: 50 créditos/dia, **sem downloads mensais e sem direitos comerciais**. Pro: "$10 / $8 por mês", cobrado US$ 96/ano, 2.500 créditos/mês, **20 downloads/mês**, direitos comerciais, 2 tipos de stems. Premier: US$ 30 / US$ 24, 10.000 créditos, 60 downloads, 3 tipos de stems. Platinum: US$ 120 / US$ 100, 120 downloads. Renovação automática; cancelável. O valor em mês a mês não apareceu no texto lido. |
| <https://suno.com/terms> ("Date of Last Revision: August 10, 2026", "Effective Date: September 3, 2026"; lido literalmente só até ~40 mil de 77 mil caracteres) | Plano grátis: saídas só para fins pessoais e não comerciais. Assinantes Pro/Premier: Suno cede seus direitos sobre a saída, sujeitos aos Termos, **sem garantia de copyright**. Uso comercial só de saída **baixada** pelo canal aprovado, conforme a cota do plano; esse direito é **perpétuo** e não é afetado por cancelar a assinatura. Proibido gravar/stream ripping; proibido usar saída para treinar ou melhorar outra IA; saída pode não ser única; Suno pode marcar com impressão digital. Termos não citam jogos. |
| Ajuda: <https://help.suno.com/en/articles/9601665> e `/9601601` (sem data) | Plano pago: lista "use em filme, TV ou **video games**"; "granting commercial use rights does not guarantee copyright protection". Grátis: não monetizável. Redação do direito difere entre artigos ("baixadas enquanto assinante" × "feitas enquanto assinante"): **seguir a mais estrita: baixar durante a assinatura**. |

Pendências: Platinum não aparece na cláusula de cessão dos Termos; resto do texto dos Termos e 14 artigos de ajuda não lidos;
formato de download (WAV ou MP3 por plano) e controle de BPM não confirmados; nada lido sobre mudanças de acordo com gravadoras.
**Regra de uso aqui:** só plano pago, só faixa baixada com a assinatura ativa, guardar a data do download e o plano em cada linha
da tabela de Sons.

### Registro de arquivos do teste M.ia

| Arquivo (fora do repo, `C:\temp\lutador\ia-teste\`) | Origem | Medidas (2026-12-15) | Situação de licença |
| --- | --- | --- | --- |
| `stableaudio_1.wav` | stableaudio.com, **plano Free**, conta do usuário, prompt de `docs/ia-teste-musica.md`, 1:00, gerado em 2026-12-15 | 60,0 s, 44,1 kHz, pico −3,2 dBFS, BPM 126,0 (deriva da grade 7 ms) | **Uso comercial confirmado** (página de planos e confirmação do usuário em 2026-12-15; ver abaixo); termos do site lidos. Falta só o item aberto da [verificação](#verificação-antes-do-lançamento-faixas-do-stable-audio) (originais intactos). |

### Plano Free do stableaudio.com (confirmação do usuário, 2026-12-15)

| Fonte | Plano | Data | O que lista |
| --- | --- | --- | --- |
| `stableaudio.com/workspace-next/plans`, relatada pelo usuário (captura/leitura dele; **não lida por mim**) | Free ("Your plan") | 2026-12-15 | 50 créditos/mês (~12 gerações de mix completo ou 8 multipista), **"Commercial license"**, **"Unlimited downloads"**. Os planos pagos (Solo US$ 12, Session US$ 30, Producer US$ 90, Studio US$ 199 por mês) listam a mesma licença comercial. |

**Situação:** confirmado na página de planos; **termos completos do site a ler antes do lançamento** (o texto dos Termos do
stableaudio.com não foi lido; `/terms-of-use` deu 404 e os Termos gerais da Stability, lidos, dizem que a saída é do usuário).
Pendente também o registro comunitário em stability.ai/community-license, se aplicável ao uso do site. Gasto: 0,00 €.

**Uso comercial em jogo do áudio do plano Free: confirmado pelo usuário em 2026-12-15** (fato fechado; o usuário disse em chat que a prova já foi confirmada e não deve mais ser exigida). A seção "Stable Audio: o que está confirmado" do kit (`docs/ferramentas-de-ia.md`, sessão K.sa) é a referência de estúdio; não duplicar aqui.

### Credencial de conteúdo (C2PA) nas faixas do Stable Audio (2026-12-15)

Os quatro WAVs do teste M.ia têm um bloco `C2PA` de 17.966 bytes. Cortar ou converter o arquivo gera um som sem ele.

| Fonte | O que diz |
| --- | --- |
| <https://stability.ai/terms-of-service>, seção 3(b)(10) (vigente desde 2026-09-30) | Proíbe remover "knowingly" marca d'água, credencial de conteúdo ou informação de origem, salvo permissão da Stability, da documentação aplicável ou da lei. Não traz exceção escrita para edição ou conversão. |
| <https://stability.ai/explainers/stable-audio-vs-competitors-licensing-export-rights-and-self-hosting-compared> (2026-09-09; lido pela sessão do maestro, não por quem escreve esta linha) | Sobre o Stable Audio 3.0: o usuário é dono das saídas, sem limite de download, e jogos aparecem como caso de uso. Pelo relato, não trata da credencial; falta confirmar que o plano Free do site usa essa versão. |

### Arquivos derivados da M.1 (2026-12-15)

**Uso comercial confirmado pelo usuário em 2026-12-15** (sem item aberto). A questão da credencial C2PA está fechada (ver abaixo): ao cortar e regravar, o bloco `C2PA` se perde, o suporte da Stability confirmou que editar não é remover de propósito. Os originais
ficam **intactos**: a ferramenta [`Tools/audio/prepara_faixa.py`](../Tools/audio/prepara_faixa.py) confere o SHA-256 antes e
depois e recusa gravar na pasta de origem. Gerado em `C:\temp\lutador\faixas\PiaoRock\` (fora do repo). **Desde a M.2 (2026-12-15) os quatro arquivos do jogo (`_Music`, `_Strike`, `_Fury`, `_Song.json`) estão em `Assets/BlowsPerMinute/Audio/` com os mesmos SHA-256 abaixo, só para desenvolvimento**; a escuta e o `_Origem.json` seguem fora do repo.

| Arquivo derivado | Origem | Gerado por | SHA-256 | Situação |
| --- | --- | --- | --- | --- |
| `PiaoRock_Music.wav` | `stableaudio_1.wav` (SHA-256 `d507ff80e60f5b7a…`), cortada em 30 compassos inteiros mais 1 de contagem, 126 BPM, normalizada, pausa filtrada | `prepara_faixa.py build fichas/piao_rock.json` | `ab88dc6766d6e6a51cadea4ba6f82b03ff93e2b7ada4885b0ac299caf0458ea3` | só desenvolvimento; sem credencial C2PA |
| `PiaoRock_Strike.wav` | sintetizada pelo kit (`synth.song`); nenhum áudio da IA | idem | `ebb46b9f2467f6e7328afcb2a56a6f1f276869eb07e0dc5b87dee71b493e3a5c` | próprio |
| `PiaoRock_Fury.wav` | sintetizada pelo kit (bateria da fúria); nenhum áudio da IA | idem | `6428de875106bd353a44825537013a5d445dbbd16cfb4cd46fb32512f7362951` | próprio |
| `PiaoRock_Song.json`, `PiaoRock_Origem.json` | dados do jogo (pauta `blowsperminute.song/2`) e registro de origem (arquivo-fonte, SHA-256, medidas, gasto 0,00 €) | idem | `f1ce4b20…`, `c23981b3…` | próprio |
| `escuta/PiaoRock_Estereo.wav`, `PiaoRock_Clique.wav` | mesma música em estéreo e um clique sobre as batidas, só para a página de escuta | idem | `3e9166d2…`, `13e3285e…` | só escuta, nunca vai ao jogo |

M.1b (2026-12-15): golpes 3 dB mais baixos na ficha (`levels.strikePeakDbfs` -5 para -8; relativo à música, cerca de -3,8 dB) a pedido do usuário; os hashes acima são os da versão M.1b.

### Arquivos derivados da M.3 (2026-12-15)

Mesmo processo da M.1/M.2 (originais intactos, conferidos por SHA-256 antes e depois; nada gerado remove a credencial de propósito). Gerado em `C:\temp\lutador\faixas\<nome>\`; os quatro arquivos do jogo (`_Music`, `_Strike`, `_Fury`, `_Song.json`) estão em `Assets/BlowsPerMinute/Audio/`, só para desenvolvimento. Os SHA-256 dos `_Song.json` são `06280bd3…` (Rap), `3b07ee95…` (Funk) e `c580e15f…` (Dubstep). Gasto: 0,00 €.

| Arquivo derivado | Origem | Gerado por | SHA-256 | Situação |
| --- | --- | --- | --- | --- |
| `RapRebite_Music.wav` | `rap_1.wav` (SHA-256 `787e567a…`), rap a 92 BPM, normalizada | `prepara_faixa.py build fichas/rap_rebite.json` | `48d1088440a5770e9ae9dc594fc4d538f3bef9187972a5fc4fbddf7268a2e9b3` | só desenvolvimento |
| `RapRebite_Strike.wav` | sintetizada pelo kit; nenhum áudio da IA | idem | `08a447c1f5474f86e890464600aa2ce8215b1c7b6177066dc808b601a16a6295` | próprio |
| `RapRebite_Fury.wav` | sintetizada pelo kit; nenhum áudio da IA | idem | `58d41605b7bb8b017498d3eb4c446cad0d1ec3dd087de20956d3cbce8236525c` | próprio |
| `FunkMalandro_Music.wav` | `funk_1.wav` (SHA-256 `c3db7ff7…`), funk a 132 BPM, normalizada | `prepara_faixa.py build fichas/funk_malandro.json` | `d82eab5901fdd978d53aa0d6f1f86661333501700063055b1bb39728431bf675` | só desenvolvimento |
| `FunkMalandro_Strike.wav` | sintetizada pelo kit; nenhum áudio da IA | idem | `3d55789387bf1a9e54dfb444da1d522c70b8334708a7daf8e40025ee769683f5` | próprio |
| `FunkMalandro_Fury.wav` | sintetizada pelo kit; nenhum áudio da IA | idem | `3a91f5d9bc78d1871d531388130542c17284173b13bd840a04c8bb9bc4cf90bb` | próprio |
| `DubstepMartelo_Music.wav` | `dubstep_1.wav` (SHA-256 `83f35763…`), dubstep a 140 BPM, normalizada | `prepara_faixa.py build fichas/dubstep_martelo.json` | `9e629bc2f2bb0fbf3ee62028a109c453762cad6047f9afcecb964916e86f7318` | só desenvolvimento |
| `DubstepMartelo_Strike.wav` | sintetizada pelo kit; nenhum áudio da IA | idem | `2203d0b1d924ee39f5aa8b9df4b5275cb4192c52d6f58f6b3bd1dbd772c8fa4a` | próprio |
| `DubstepMartelo_Fury.wav` | sintetizada pelo kit; nenhum áudio da IA | idem | `62d3cf9e4093909f135e7aa25a453ee973083b37aa9db1765152e41f65dba589` | próprio |

Original de `funk_1.wav` clipa (307 amostras) e o de `dubstep_1.wav` tem o 1º quarto a 12,6 ms da grade quando medido inteiro; o preparo trata os dois (normalização; medida a partir do compasso 7 do dubstep, `measureFromBar`). Os originais seguem intactos.

### Verificação antes do lançamento (faixas do Stable Audio)

A ferramenta de preparo (M.1, feita) pode ser usada; resta só o item de originais intactos abaixo.

**Uso comercial confirmado pelo usuário em 2026-12-15** (sem item aberto; a questão do C2PA está fechada: ver abaixo).

- [x] Pergunta enviada pelo usuário ao suporte: cortar, misturar e converter as faixas para um jogo comercial, perdendo a
      credencial C2PA, é permitido? Enviada em 2026-12-15.
- [x] Resposta do suporte guardada aqui. Data: 2026-12-15 19:58 (Joshua Lopez, stability.ai; relatada ao maestro pelo usuário via maestro do IdleRecycling, texto original no e-mail dele). Texto: "Our terms of service prohibit intentional removal of the C2PA watermark. Editing your audio does not constitute intentional removal."
- [x] A resposta permite o uso: cortar, fazer laço, converter (Vorbis/OGG) e normalizar são permitidos; **remover o bloco C2PA de propósito segue proibido** (nenhuma ferramenta nossa pode ter esse objetivo). Fechado em 2026-12-15, confirmado pelo usuário em chat.
- [x] Termos próprios do stableaudio.com lidos (`www.stableaudio.com/terms`, no navegador do usuário). Data: 2026-12-15. Fonte: informado pelo usuário em chat.
- [ ] WAVs originais guardados intactos, com a credencial.

## L.7g — camadas da fúria espalhadas pela luta (2026-12-16)

As seis `*_Fury.wav` de `Assets/BlowsPerMinute/Audio/` (Rebite, Pistão, Pião, Malandro, Martelo, Rei) foram reescritas por `Tools/audio/espalha_furia.py`, que só repete, na grade de batidas, a bateria da Pausa que o kit já sintetizou (síntese própria, sem amostras e sem IA; nenhum gasto) e a reduz por um ganho. Os SHA-256 novos estão nos `_Song.json`. O usuário ouviu e aprovou esta versão pela página de escuta (regra 5), em 2026-12-16.
