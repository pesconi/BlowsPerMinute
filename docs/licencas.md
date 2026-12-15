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
| `Assets/BlowsPerMinute/Audio/Faixa3_Piao_Drums.wav` | `py -3 -X utf8 Tools/audio/faixa_piao.py` (determinístico, como a faixa 1) | L.5b, 2026-12-14: feito pelo script; aguarda a escuta do usuário (regra 5). |
| `Assets/BlowsPerMinute/Audio/Faixa3_Piao_Harmony.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa3_Piao_Lead.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa3_Piao_Strike.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Faixa3_Piao_Fury.wav` | `py -3 -X utf8 Tools/audio/faixa_piao.py` (camada da fúria, `Tools/audio/camada_furia.py`; determinística) | L.4j, 2026-12-15: feito pelo script; aguarda a escuta do usuário (regra 5). |
| `Assets/BlowsPerMinute/Audio/Efeito_EnsaioBaixo.wav` | `py -3 -X utf8 Tools/audio/faixa_rebite.py` | L.5b: ensaio do golpe rasteiro, mesma receita dos outros ensaios. |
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
