"""Track 2 of the game (the second opponent, "Pistão"; L.5a).

    py -3 -X utf8 Tools/audio/faixa_pistao.py [listening folder]

Writes into Assets/BlowsPerMinute/Audio Faixa2_Pistao_Drums/Harmony/Lead/Strike.wav and Faixa2_Pistao_Song.json, in the
format and with the parts of track 1 (faixa_rebite.py: count-in, entry, A, B, the pause, the final and one bar to end on,
every phrase rehearsed first). Its own sound: F sharp minor at 110 BPM, a stamping piston beat and low anvil clanks. The
insistent one (GDD 4.3): the first strikes from above (kind 1, swipe down) and the first pairs half a beat apart. With a
listening folder, also writes the kit's listening page there.
"""
import os
import shutil
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import faixa_rebite  # noqa: E402  (puts the kit's audio tools on the path)
import synth  # noqa: E402
import sound_metrics  # noqa: E402
from faixa_rebite import AUDIO, rehearsed  # noqa: E402
from synth import phrase  # noqa: E402
from trechos_ficha import COUNT, FOUR, OFF_HATS  # noqa: E402

NAME = "Faixa2_Pistao"
STAMP = "x...x...x.x.x..."  # the piston: two beats, then a double stamp

PARTS = [
    dict(name="Gongo e contagem", role="count", bars=1, pad_gain=0.24, hat=[OFF_HATS], count=[COUNT]),
    dict(name="Entrada", role="intro", bars=1, kick=[STAMP], clank=["..x...x...x...x."], bass=["0.0.0...3.3.5..."],
         pad_gain=0.18),
    dict(name="A", role="fight", bars=8, kick=[STAMP], clap=["....x.......x..."], clank=["....X.......X..."],
         hat=[OFF_HATS], bass=["0.0.0...3.3.5...", "0.0.0...-.-.7..."], arp=["0.0.2...0.0.3..."],
         strike=rehearsed("0...0...1.......", "1.......1...0...", "0...1...2.......", "1...3...0.0.....")),
    dict(name="B", role="fight", bars=8, kick=[STAMP], clap=["....x.......x..."], clank=["....X.......X..."],
         hat=["x.x.x.x.x.x.x.x.", "x.x.x.x.x.xxx.x."], bass=["0.0.0...3.3.5...", "0.0.0...7.7.3..."],
         arp=["0.1.0.2.0.1.0.3."],
         lead=phrase([[(0, 7, 0.5), (0.5, 7, 0.5), (1, 7, 1), (2, 10, 2)], [(0, 5, 0.5), (0.5, 5, 0.5), (1, 3, 3)],
                      [(0, 7, 0.5), (0.5, 7, 0.5), (1, 7, 1), (2, 12, 2)], [(0, 10, 2), (2, 7, 2)]] * 2),
         strike=rehearsed("0.0...1...0.0...", "2...1...3...1...", "1.1.....0.0.....", "3...0.0...1.....")),
    dict(name="Pausa", role="pause", bars=4, kick=["x.......x......."], hat=[OFF_HATS], bass=["0-------5-------"],
         pad_gain=0.3, clank=["............X..."]),
    dict(name="Final", role="fight", bars=8, kick=[STAMP, STAMP, STAMP, "x.x.x.x.x.x.x.x."], clap=["....x.......x..."],
         clank=["....X.......X...", "....X...X...X..."], hat=["xxoxxxoxxxoxxxox"],
         bass=["0.0.0.0.3.3.5.5.", "0.0.0.0.7.7.3.3."], stab=["x.....x.....x..."], arp=["0.1.0.2.0.1.0.3."],
         lead=phrase([[(0, 12, 0.5), (0.5, 12, 0.5), (1, 12, 1), (2, 15, 2)], [(0, 10, 2), (2, 7, 2)],
                      [(0, 12, 0.5), (0.5, 12, 0.5), (1, 15, 1), (2, 17, 1), (3, 15, 1)], [(0, 12, 4)]] * 2),
         strike=rehearsed("1...2.2.....0...", "0.0...1.1...0...", "3...1...2.0.....", "1.1...0.0...1...")),
    dict(name="Fim", role="end", bars=1, pad_gain=0.28, hat=[OFF_HATS]),
]

SPEC = dict(
    tonic=30, bpm=110, prog=[0, 0, 5, 3],
    bass_kind="square", bass_cutoff=640.0, bass_gain=0.5, clank_pitch=300.0,
    arp_sound=synth.square_lead, arp_gain=0.06, stab_gain=0.22, pad_cutoff=900.0,
    lead_sound=synth.saw_lead, lead_base=24, lead_gain=0.15, echo=0.22,
    duck=0.55, duck_tau=0.1, room=0.14, drive=1.8,
    parts=PARTS)

ABOUT = "A luta inteira contra o Pistão: contagem, entrada, A, B, pausa, final e fim."


def main(listen_folder):
    made, check = faixa_rebite.write_song(NAME, SPEC, AUDIO)
    print(f"[faixa] {NAME}: {check['seconds']:.3f} s, ok={check['ok']}")
    if listen_folder:
        os.makedirs(listen_folder, exist_ok=True)
        for layer in synth.SONG_LAYERS + ("Fury",):
            shutil.copyfile(os.path.join(AUDIO, f"{NAME}_{layer}.wav"), os.path.join(listen_folder, f"{NAME}_{layer}.wav"))
        sound_metrics.write_song_page(
            os.path.join(listen_folder, "listen.html"), "Faixa 2", "Faixa 2: o Pistão",
            ["Ouça no celular, de preferência com fone. É a luta inteira contra o segundo adversário (nome de trabalho: "
             "Pistão). As camadas tocam juntas; desmarque uma para ouvir sem ela. Os traços no mapa são os golpes; antes "
             "de cada frase vem o compasso de ensaio. Novidades dele: golpes por cima (deslize para baixo) e pares de "
             "golpes com meia batida de distância.",
             "Novo (L.4j): a camada \"Fúria\" é a bateria da pausa dobrada (um som em toda meia batida); no jogo só soa quando o robô cansa e você soca à vontade. Marque-a e escute a pausa do mapa: enche sem atropelar?",
             "O que decidir de ouvido: soa como outro adversário, mais insistente que o Rebite? Dá para acompanhar os "
             "pares rápidos pelo ensaio? A batida de pistão cansa?"],
            [faixa_rebite.page_entry("s1", NAME, ABOUT, made, check)],
            "Feito por síntese própria (só matemática, sem amostras, sem IA): a mesma entrada dá os mesmos bytes.",
            search="Página de escuta da faixa 2 de um jogo de ritmo de luta entre robôs (110 BPM, 31 compassos), feita "
                   "por síntese.")
        print(f"[faixa] listening page: {os.path.join(listen_folder, 'listen.html')}")
    return check["ok"]


if __name__ == "__main__":
    if len(sys.argv) > 2:
        raise SystemExit(__doc__)
    sys.exit(0 if main(sys.argv[1] if len(sys.argv) == 2 else None) else 1)
