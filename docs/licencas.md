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

Feitos pelo estúdio, por síntese em código (sem IA externa, sem amostras de terceiros). Ouvidos e aprovados pelo usuário
na página de escuta da ficha de arte (decisão D2). Licença: do estúdio.

| Arquivo | Como refazer | Conferido |
| --- | --- | --- |
| `Assets/BlowsPerMinute/Audio/Trecho1_Novato_Drums.wav` | `python Tools/audio/musica_palco.py` (refaz as camadas do primeiro trecho da ficha e confere o SHA-256 contra os bytes ouvidos) | L.2: mesmos bytes do trecho aprovado. |
| `Assets/BlowsPerMinute/Audio/Trecho1_Novato_Harmony.wav` | idem | idem |
| `Assets/BlowsPerMinute/Audio/Trecho1_Novato_Lead.wav` | idem | idem |

## Modelos e imagens

Feitos pelo estúdio em código: os modelos do palco e do adversário (`Tools/blender/palco.py`, `Tools/blender/rebite.py`,
dados em `Tools/blender/out`) pela fábrica de modelos do kit; o personagem, as mãos e o atlas de rostos vêm do pacote
`com.jungledegree.studiocast`; o círculo da interface (`Assets/BlowsPerMinute/UI/Circle.png`) é desenhado pela
configuração. Licença: do estúdio.
