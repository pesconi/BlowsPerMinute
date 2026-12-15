"""Track 3 of the game (the third opponent, "Pião"; L.5b).

    py -3 -X utf8 Tools/audio/faixa_piao.py [listening folder]

Writes into Assets/BlowsPerMinute/Audio Faixa3_Piao_Drums/Harmony/Lead/Strike.wav and Faixa3_Piao_Song.json, in the format
and with the parts of track 1 (faixa_rebite.py: count-in, entry, A, B, the pause, the final and one bar to end on, every
phrase rehearsed first). Its own sound: B minor at 124 BPM, a four-on-the-floor beat under figures that go round and
round. The spinning one (GDD 4.3): hooks chained beat after beat (kinds 2 and 3) and the first low sweeps (kind 4, swipe
up). With a listening folder, also writes the kit's listening page there.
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

NAME = "Faixa3_Piao"
SPIN = "0.1.2.1.0.1.2.1."  # the arpeggio that goes round
WHIRL = "0.1.2.3.2.1.0.1."

PARTS = [
    dict(name="Gongo e contagem", role="count", bars=1, pad_gain=0.24, hat=[OFF_HATS], count=[COUNT]),
    dict(name="Entrada", role="intro", bars=1, kick=[FOUR], hat=[OFF_HATS], arp=[SPIN], bass=["0..0..0.3..3..5."],
         pad_gain=0.18),
    dict(name="A", role="fight", bars=8, kick=[FOUR], clap=["....x.......x..."], clank=["..x.......x....."],
         hat=["..x...x...x...x.", "..x...x...x.x.x."], bass=["0..0..0.3..3..5.", "0..0..0.7..7..3."], arp=[SPIN],
         strike=rehearsed("0...0...4...0...", "2...3...0...0...", "4...0...2...3...", "0...2...3...4...")),
    dict(name="B", role="fight", bars=8, kick=[FOUR], clap=["....x.......x..."], clank=["..x...x...x...x."],
         hat=["x.x.x.x.x.x.x.x.", "x.x.x.x.x.x.xxxx"], bass=["0..0..0.3..3..5.", "0..0..0.7..7..3."], arp=[WHIRL],
         lead=phrase([[(0, 7, 1), (1, 10, 0.5), (1.5, 12, 0.5), (2, 10, 1), (3, 7, 1)], [(0, 5, 1), (1, 7, 1), (2, 3, 2)],
                      [(0, 7, 1), (1, 10, 0.5), (1.5, 12, 0.5), (2, 14, 1), (3, 12, 1)], [(0, 10, 2), (2, 7, 2)]] * 2),
         strike=rehearsed("2...3...2...0...", "0...4...0...4...", "3...2...3...0...", "2...3...4...0...")),
    dict(name="Pausa", role="pause", bars=4, kick=["x.......x......."], hat=[OFF_HATS], bass=["0-------3-------"],
         arp=["0...1...2...1..."], pad_gain=0.3),
    dict(name="Final", role="fight", bars=8, kick=[FOUR, FOUR, FOUR, "x.x.x.x.x.x.x.x."], clap=["....x.......x..."],
         clank=["..x...x...x...x.", "..x...x...x.x.x."], hat=["xxoxxxoxxxoxxxox"],
         bass=["0.0.0.0.3.3.5.5.", "0.0.0.0.7.7.3.3."], stab=["x.....x.....x..."], arp=[WHIRL],
         lead=phrase([[(0, 12, 0.5), (0.5, 15, 0.5), (1, 14, 0.5), (1.5, 12, 0.5), (2, 10, 2)], [(0, 10, 2), (2, 7, 2)],
                      [(0, 12, 0.5), (0.5, 15, 0.5), (1, 17, 1), (2, 19, 1), (3, 17, 1)], [(0, 12, 4)]] * 2),
         strike=rehearsed("2...3...2...3...", "4...0...2...3...", "3...2...3...2...", "2...3...4...0...")),
    dict(name="Fim", role="end", bars=1, pad_gain=0.28, hat=[OFF_HATS]),
]

SPEC = dict(
    tonic=35, bpm=124, prog=[0, 5, 3, 7],
    bass_kind="saw", bass_cutoff=780.0, bass_gain=0.48, clank_pitch=520.0,
    arp_sound=synth.square_lead, arp_gain=0.09, stab_gain=0.2, pad_cutoff=1100.0,
    lead_sound=synth.saw_lead, lead_base=24, lead_gain=0.14, echo=0.28,
    duck=0.6, duck_tau=0.09, room=0.16, drive=1.6,
    parts=PARTS)

ABOUT = "A luta inteira contra o Pião: contagem, entrada, A, B, pausa, final e fim."


def main(listen_folder):
    made, check = faixa_rebite.write_song(NAME, SPEC, AUDIO)
    print(f"[faixa] {NAME}: {check['seconds']:.3f} s, ok={check['ok']}")
    if listen_folder:
        os.makedirs(listen_folder, exist_ok=True)
        for layer in synth.SONG_LAYERS + ("Fury",):
            shutil.copyfile(os.path.join(AUDIO, f"{NAME}_{layer}.wav"), os.path.join(listen_folder, f"{NAME}_{layer}.wav"))
        sound_metrics.write_song_page(
            os.path.join(listen_folder, "listen.html"), "Faixa 3", "Faixa 3: o Pião",
            ["Ouça no celular, de preferência com fone. É a luta inteira contra o terceiro adversário (nome de trabalho: "
             "Pião). As camadas tocam juntas; desmarque uma para ouvir sem ela. Os traços no mapa são os golpes; antes "
             "de cada frase vem o compasso de ensaio. Novidades dele: ganchos um atrás do outro e o golpe rasteiro "
             "(deslize para cima).",
             "Novo (L.4j): a camada \"Fúria\" é a bateria da pausa dobrada (um som em toda meia batida); no jogo só soa quando o robô cansa e você soca à vontade. Marque-a e escute a pausa do mapa: enche sem atropelar?",
             "O que decidir de ouvido: soa como um adversário que gira, diferente dos outros dois? Dá para acompanhar as "
             "sequências de ganchos pelo ensaio?"],
            [faixa_rebite.page_entry("s1", NAME, ABOUT, made, check)],
            "Feito por síntese própria (só matemática, sem amostras, sem IA): a mesma entrada dá os mesmos bytes.",
            search="Página de escuta da faixa 3 de um jogo de ritmo de luta entre robôs (124 BPM, 31 compassos), feita "
                   "por síntese.")
        print(f"[faixa] listening page: {os.path.join(listen_folder, 'listen.html')}")
    return check["ok"]


if __name__ == "__main__":
    if len(sys.argv) > 2:
        raise SystemExit(__doc__)
    sys.exit(0 if main(sys.argv[1] if len(sys.argv) == 2 else None) else 1)
