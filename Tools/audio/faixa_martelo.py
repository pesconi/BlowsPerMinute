"""Track 5 of the game (the fifth opponent, "Martelo"; L.5d): a dubstep at 140 BPM, SYNTHESIZED by the kit.

    py -3 -X utf8 Tools/audio/faixa_martelo.py [listening folder]

Stand-in for the AI-made dubstep of M.3 (D13, option 1): the opponent's numbers are data, so the song can change later.
Writes into Assets/BlowsPerMinute/Audio Faixa5_Martelo_Drums/Harmony/Lead/Strike/Fury.wav and Faixa5_Martelo_Song.json,
in the format and with the parts of track 1 (faixa_rebite.py: count-in, entry, A, B, the pause, the final and one bar to
end on, every phrase rehearsed first).

Its own sound: E minor, half-time (the kick on the one, the clap on the three: the song "feels" 70 BPM) and a growling,
wobbling bass. The heavy one (GDD 3.4): every strike is a hammer that is raised for TWO beats (857 ms) and falls on the
clap; it is only dodged (kinds 1 to 4, no parry), costs the hero a whole heart and drains a lot of its stamina. So the
chart has two strikes a bar at most, never closer than two beats (857 ms): the wind-up of one starts as the last one lands.
"""
import os
import shutil
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import faixa_rebite  # noqa: E402  (puts the kit's audio tools on the path)
import synth  # noqa: E402
import sound_metrics  # noqa: E402
from faixa_rebite import AUDIO  # noqa: E402
from faixa_rebite import rehearsed  # noqa: E402
from synth import phrase  # noqa: E402
from trechos_ficha import COUNT, OFF_HATS  # noqa: E402

NAME = "Faixa5_Martelo"
HALF_TIME = "x.....x........."  # kick on the one, a ghost, the clap alone on the three
CLAP = "........x......."
HATS = "..x...x...x...x."
BASS = "0-------0-3-5---"

PARTS = [
    dict(name="Gongo e contagem", role="count", bars=1, pad_gain=0.2, hat=[OFF_HATS], count=[COUNT]),
    dict(name="Entrada", role="intro", bars=1, kick=[HALF_TIME], hat=[HATS], bass=["0---------------"], pad_gain=0.2),
    dict(name="A", role="fight", bars=8, kick=[HALF_TIME], clap=[CLAP], hat=[HATS], bass=[BASS, "0-------0-3-7---"],
         strike=rehearsed("1.......2.......", "3.......1.......", "2.......4.......", "1.......3.......")),
    dict(name="B", role="fight", bars=8, kick=[HALF_TIME], clap=[CLAP], hat=[HATS, "x.x.x.x.x.x.x.xx"],
         bass=[BASS, "0-------0-3-7---", BASS, "0---0---0-3-5-3-"], stab=["x.......x......."],
         lead=phrase([[(0, 12, 3)], [(0, 10, 2), (2, 12, 2)], [(0, 15, 3)], [(0, 10, 2), (2, 7, 2)]] * 2),
         strike=rehearsed("2.......1.......", "4.......3.......", "1.......2.......", "3.......4.......")),
    dict(name="Pausa", role="pause", bars=4, kick=["x.......x......."], hat=[OFF_HATS], bass=["0---------------"],
         pad_gain=0.3, clank=["............X..."]),
    dict(name="Final", role="fight", bars=8, kick=[HALF_TIME, HALF_TIME, HALF_TIME, "x.....x.x.x....."], clap=[CLAP],
         hat=["x.x.x.x.x.x.x.xx"], bass=[BASS, "0---0---0-3-7-5-"], stab=["x.....x.x......."],
         lead=phrase([[(0, 15, 3)], [(0, 12, 2), (2, 15, 2)], [(0, 17, 3)], [(0, 15, 2), (2, 12, 2)]] * 2),
         strike=rehearsed("4.......1.......", "2.......3.......", "3.......2.......", "1.......4.......")),
    dict(name="Fim", role="end", bars=1, pad_gain=0.26, hat=[OFF_HATS]),
]


def impact(kind, tonic):
    """The hammer's fall: the kit's hit with a long, low boom under it (the weight of a heavy strike)."""
    seconds = 0.42
    boom = np.sin(synth.sweep_phase(120.0, 34.0, seconds, 4.0)) * synth.env_ad(seconds, 0.001, 7.0)
    return synth.drive(synth.mix(synth.strike_impact(kind, tonic) * 0.7, boom * 0.9), 1.6)


SPEC = dict(
    tonic=28, bpm=140, prog=[0, 0, 8, 5],
    bass_kind="growl", wobble=4.67, bass_cutoff=720.0, bass_gain=0.55, clank_pitch=300.0,
    stab_gain=0.2, pad_cutoff=900.0,
    lead_sound=synth.square_lead, lead_base=24, lead_gain=0.13, echo=0.3,
    duck=0.6, duck_tau=0.12, room=0.16, drive=1.8, strike_impact=impact,
    parts=PARTS)

ABOUT = "A luta inteira contra o Martelo: contagem, entrada, A, B, pausa, final e fim."


def main(listen_folder):
    made, check = faixa_rebite.write_song(NAME, SPEC, AUDIO)
    print(f"[faixa] {NAME}: {check['seconds']:.3f} s, ok={check['ok']}")
    if listen_folder:
        os.makedirs(listen_folder, exist_ok=True)
        for layer in synth.SONG_LAYERS + ("Fury",):
            shutil.copyfile(os.path.join(AUDIO, f"{NAME}_{layer}.wav"), os.path.join(listen_folder, f"{NAME}_{layer}.wav"))
        sound_metrics.write_song_page(
            os.path.join(listen_folder, "listen.html"), "Faixa 5", "Faixa 5: o Martelo",
            ["Ouça no celular, de preferência com fone. É a luta inteira contra o quinto adversário (nome de trabalho: "
             "Martelo), um dubstep a 140 BPM feito por síntese; é um substituto: o dubstep de IA entra depois (M.3). As "
             "camadas tocam juntas; desmarque uma para ouvir sem ela. Os traços no mapa são os golpes; antes de cada frase "
             "vem o compasso de ensaio.",
             "Novidade dele: o GOLPE PESADO. O martelo sobe por duas batidas (quase um segundo) e cai junto com a palma, "
             "no tempo lento (meio-tempo: a música \"sente\" 70). Só se esquiva (nada de aparar), tira um coração inteiro "
             "e cansa muito o martelo quando você acerta. Por isso são só dois golpes por compasso, nunca mais perto que "
             "duas batidas.",
             "O que decidir de ouvido: soa como dubstep, e como outro adversário? O baixo que ronca e balança agrada? A "
             "queda do martelo (a batida grave) tem peso?"],
            [faixa_rebite.page_entry("s1", NAME, ABOUT, made, check)],
            "Feito por síntese própria (só matemática, sem amostras, sem IA): a mesma entrada dá os mesmos bytes.",
            search="Página de escuta da faixa 5 de um jogo de ritmo de luta entre robôs (dubstep, 140 BPM), feita por síntese.")
        print(f"[faixa] listening page: {os.path.join(listen_folder, 'listen.html')}")
    return check["ok"]


if __name__ == "__main__":
    if len(sys.argv) > 2:
        raise SystemExit(__doc__)
    sys.exit(0 if main(sys.argv[1] if len(sys.argv) == 2 else None) else 1)
