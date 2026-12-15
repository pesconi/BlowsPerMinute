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
| `Assets/BlowsPerMinute/Audio/Faixa1_Rebite_Drums.wav` | `py -3 -X utf8 Tools/audio/faixa_rebite.py` (determinístico; o SHA-256 das camadas fica no `_Song.json` ao lado e a configuração recusa bytes diferentes) | L.3, 2026-12-09: feito pelo script; aguarda a escuta do usuário (regra 5, aceite pendente da L.3). |
| `Assets/BlowsPerMinute/Audio/Faixa1_Rebite_Harmony.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa1_Rebite_Lead.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa1_Rebite_Strike.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa1_Rebite_Fury.wav` | `py -3 -X utf8 Tools/audio/faixa_rebite.py` (camada da fúria, `Tools/audio/camada_furia.py`; determinística) | L.4j, 2026-12-15: feito pelo script; aguarda a escuta do usuário (regra 5). |
| `Assets/BlowsPerMinute/Audio/Faixa2_Pistao_Drums.wav` | `py -3 -X utf8 Tools/audio/faixa_pistao.py` (determinístico, como a faixa 1) | L.5a, 2026-12-14: feito pelo script; aguarda a escuta do usuário (regra 5). |
| `Assets/BlowsPerMinute/Audio/Faixa2_Pistao_Harmony.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa2_Pistao_Lead.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa2_Pistao_Strike.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa2_Pistao_Fury.wav` | `py -3 -X utf8 Tools/audio/faixa_pistao.py` (camada da fúria, `Tools/audio/camada_furia.py`; determinística) | L.4j, 2026-12-15: feito pelo script; aguarda a escuta do usuário (regra 5). |
| `Assets/BlowsPerMinute/Audio/PiaoRock_Music.wav` | **música gravada por IA (Stable Audio, plano Free, 2026-12-15)**, cortada e normalizada pela `Tools/audio/prepara_faixa.py` (registro completo na seção "Arquivos derivados da M.1" abaixo; SHA-256 `ab88dc67…`) | M.2, 2026-12-15: entrou no jogo **só para desenvolvimento**. **REVISAR ANTES DE LANÇAR** (C2PA e termos de stableaudio.com): não está liberada para a loja. |
| `Assets/BlowsPerMinute/Audio/PiaoRock_Strike.wav`, `PiaoRock_Fury.wav` | sintetizadas pelo kit na mesma execução da `prepara_faixa.py` (nenhum áudio da IA; golpes e fúria), SHA-256 `ebb46b9f…` e `6428de87…` | M.2: próprias; aguardam a escuta no aparelho (regra 5). |
| (removidos na M.2) `Faixa3_Piao_*.wav` e `faixa_piao.py` | a faixa sintetizada de 124 BPM do Pião, trocada pelo rock gravado (D13, opção 1) | sem uso; fica só no histórico do git. |
| `Assets/BlowsPerMinute/Audio/Efeito_EnsaioBaixo.wav` | `py -3 -X utf8 Tools/audio/faixa_rebite.py` | L.5b: ensaio do golpe rasteiro, mesma receita dos outros ensaios. |
| `Assets/BlowsPerMinute/Audio/Faixa4_Malandro_Drums.wav` | `py -3 -X utf8 Tools/audio/faixa_malandro.py` (funk a 132 BPM, síntese do kit, determinístico; nenhuma amostra nem IA) | L.5c, 2026-12-15: feito pelo script; aguarda a escuta do usuário (regra 5). Provisória até o funk de IA da M.3. |
| `Assets/BlowsPerMinute/Audio/Faixa4_Malandro_Harmony.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa4_Malandro_Lead.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa4_Malandro_Strike.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa4_Malandro_Fury.wav` | idem (camada da fúria, `Tools/audio/camada_furia.py`; determinística) | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_EnsaioFinta.wav` | `py -3 -X utf8 Tools/audio/faixa_malandro.py` | L.5c: ensaio da finta (um golpe que se desfaz), mesma receita dos outros ensaios. |
| `Assets/BlowsPerMinute/Audio/Faixa5_Martelo_Drums.wav` | `py -3 -X utf8 Tools/audio/faixa_martelo.py` (dubstep a 140 BPM, síntese do kit, determinístico; nenhuma amostra nem IA) | L.5d, 2026-12-15: feito pelo script; aguarda a escuta do usuário (regra 5). Provisória até o dubstep de IA da M.3. |
| `Assets/BlowsPerMinute/Audio/Faixa5_Martelo_Harmony.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa5_Martelo_Lead.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa5_Martelo_Strike.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa5_Martelo_Fury.wav` | idem (camada da fúria, `Tools/audio/camada_furia.py`; determinística) | idem |
| `Assets/BlowsPerMinute/Audio/Aquecimento_Drums.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Aquecimento_Harmony.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Aquecimento_Lead.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Aquecimento_Strike.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_Aparada.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_Esquiva.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_Golpe.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_Contra.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Efeito_Furia.wav` | idem | idem |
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
| `stableaudio_1.wav` | stableaudio.com, **plano Free**, conta do usuário, prompt de `docs/ia-teste-musica.md`, 1:00, gerado em 2026-12-15 | 60,0 s, 44,1 kHz, pico −3,2 dBFS, BPM 126,0 (deriva da grade 7 ms) | **Uso comercial confirmado na página de planos** (ver abaixo); termos completos do site a ler antes do lançamento. **Não lançar** antes da [verificação](#verificação-antes-do-lançamento-faixas-do-stable-audio) (credencial C2PA). |

### Plano Free do stableaudio.com (confirmação do usuário, 2026-12-15)

| Fonte | Plano | Data | O que lista |
| --- | --- | --- | --- |
| `stableaudio.com/workspace-next/plans`, relatada pelo usuário (captura/leitura dele; **não lida por mim**) | Free ("Your plan") | 2026-12-15 | 50 créditos/mês (~12 gerações de mix completo ou 8 multipista), **"Commercial license"**, **"Unlimited downloads"**. Os planos pagos (Solo US$ 12, Session US$ 30, Producer US$ 90, Studio US$ 199 por mês) listam a mesma licença comercial. |

**Situação:** confirmado na página de planos; **termos completos do site a ler antes do lançamento** (o texto dos Termos do
stableaudio.com não foi lido; `/terms-of-use` deu 404 e os Termos gerais da Stability, lidos, dizem que a saída é do usuário).
Pendente também o registro comunitário em stability.ai/community-license, se aplicável ao uso do site. Gasto: 0,00 €.

**Uso comercial em jogo do áudio do plano Free: confirmado pelo usuário em chat, 2026-12-15** (fonte original não vista por quem registra; espaço para anexar a prova: ____). A seção "Stable Audio: o que está confirmado" do kit (`docs/ferramentas-de-ia.md`, sessão K.sa) é a referência de estúdio; não duplicar aqui.

### Credencial de conteúdo (C2PA) nas faixas do Stable Audio (2026-12-15)

Os quatro WAVs do teste M.ia têm um bloco `C2PA` de 17.966 bytes. Cortar ou converter o arquivo gera um som sem ele.

| Fonte | O que diz |
| --- | --- |
| <https://stability.ai/terms-of-service>, seção 3(b)(10) (vigente desde 2026-09-30) | Proíbe remover "knowingly" marca d'água, credencial de conteúdo ou informação de origem, salvo permissão da Stability, da documentação aplicável ou da lei. Não traz exceção escrita para edição ou conversão. |
| <https://stability.ai/explainers/stable-audio-vs-competitors-licensing-export-rights-and-self-hosting-compared> (2026-09-09; lido pela sessão do maestro, não por quem escreve esta linha) | Sobre o Stable Audio 3.0: o usuário é dono das saídas, sem limite de download, e jogos aparecem como caso de uso. Pelo relato, não trata da credencial; falta confirmar que o plano Free do site usa essa versão. |

### Arquivos derivados da M.1 (2026-12-15)

**REVISAR ANTES DE LANÇAR: resposta do suporte sobre C2PA e leitura dos termos de stableaudio.com**. O usuário autorizou, **só para desenvolvimento**, cortar, converter e alterar os arquivos; a questão da credencial
C2PA (ao cortar e regravar, o bloco `C2PA` se perde) é de **lançamento** e está com o suporte da Stability. Os originais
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

Os outros três originais do teste, sem derivados até agora (todos stableaudio.com, plano Free, 2026-12-15, mesma situação do
rock): `rap_1.wav` SHA-256 `787e567a5b70f50bf286739968f8c734fa00efd109ce17329dd2418e38932cbf`; `funk_1.wav`
`c3db7ff785e71d05aea7ab14217d3d440e161213de44de584c7ff09dfc715838` (clipa, 307 amostras); `dubstep_1.wav`
`83f35763ce6604cc0adeb8d0c46e2b3cbbe49ae37d74a8247ae7385c2d701508` (grade do 1º quarto 12,6 ms: reprovaria a regra de 10 ms).

### Verificação antes do lançamento (faixas do Stable Audio)

Até tudo estar marcado, a ferramenta de preparo (M.1, feita) pode ser usada, mas **nada com essas faixas é lançado**.

**REVISAR ANTES DE LANÇAR: resposta do suporte sobre C2PA e leitura dos termos de stableaudio.com**.

- [x] Pergunta enviada pelo usuário ao suporte: cortar, misturar e converter as faixas para um jogo comercial, perdendo a
      credencial C2PA, é permitido? Enviada em 2026-12-15.
- [x] Resposta do suporte guardada aqui. Data: 2026-12-15 19:58 (Joshua Lopez, stability.ai; relatada ao maestro pelo usuário via maestro do IdleRecycling, texto original no e-mail dele). Texto: "Our terms of service prohibit intentional removal of the C2PA watermark. Editing your audio does not constitute intentional removal."
- [x] A resposta permite o uso: cortar, fazer laço, converter (Vorbis/OGG) e normalizar são permitidos; **remover o bloco C2PA de propósito segue proibido** (nenhuma ferramenta nossa pode ter esse objetivo). Fechado em 2026-12-15, confirmado pelo usuário em chat.
- [ ] Termos próprios do stableaudio.com lidos (`www.stableaudio.com/terms`, no navegador do usuário). Data: ____
- [ ] WAVs originais guardados intactos, com a credencial.
