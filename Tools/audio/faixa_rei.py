"""Track 6 of the game (the boss, "Rei Sucata"; L.6, decision D5 C and technical decision T40), SYNTHESIZED by the kit.

    py -3 -X utf8 Tools/audio/faixa_rei.py [listening folder]

Writes into Assets/BlowsPerMinute/Audio Faixa6_Rei_Drums/Harmony/Lead/Strike/Fury.wav and Faixa6_Rei_Song.json, in the
format and with the parts of the other fights (count-in, entry, A, B, the pause, the final and one bar to end on, every
phrase rehearsed first). TWO PHASES in one fight, at ONE tempo (the kit has no tempo map yet, T40): phase 1 is A and B
(the armor of scrap: a heavy march, whole beats, straights, hooks and lows); the pause is where the
armor falls apart; phase 2 is the Final (the king under it: a full, bright band, the feint, four strikes in every
phrase and the hooks and lows close together). Feints keep a beat from every neighbour (T37). The track is a stand-in for the AI one
the user generates on the Stable Audio site; BPM, windows, life and phrases are data, so the swap changes nothing else.
With a listening folder, also writes the kit's listening page there.
"""
import os
import shutil
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import faixa_rebite  # noqa: E402  (puts the kit's audio tools on the path)
import impactos  # noqa: E402
import synth  # noqa: E402
import sound_metrics  # noqa: E402
from faixa_rebite import AUDIO, rehearsed  # noqa: E402
from synth import phrase  # noqa: E402
from trechos_ficha import COUNT, FOUR, OFF_HATS  # noqa: E402

NAME = "Faixa6_Rei"
MARCH = "x...x...x...x..."
STOMP = "x...x...x.x.x..."

PARTS = [
    dict(name="Gongo e contagem", role="count", bars=1, pad_gain=0.24, hat=[OFF_HATS], count=[COUNT]),
    dict(name="Entrada", role="intro", bars=1, kick=[MARCH], clank=["x...x...x...x..."], bass=["0...0...3...5..."],
         pad_gain=0.2),
    # Phase 1: the armor of scrap. Three or four strikes a phrase, at least a beat apart.
    dict(name="A", role="fight", bars=8, kick=[MARCH], clap=["....x.......x..."], clank=["x...x...x...x..."],
         hat=[OFF_HATS], bass=["0...0...3...5...", "0...0...-...7..."], arp=["0.0.2...0.0.3..."],
         strike=rehearsed("0.......1...0...", "2.......0...3...", "1...0.......4...", "3...0.......2...")),
    dict(name="B", role="fight", bars=8, kick=[STOMP], clap=["....x.......x..."], clank=["x...x...x...x..."],
         hat=["x.x.x.x.x.x.x.x.", "x.x.x.x.x.xxx.x."], bass=["0.0.0...3.3.5...", "0.0.0...7.7.3..."],
         arp=["0.1.0.2.0.1.0.3."],
         lead=phrase([[(0, 7, 1), (1, 7, 1), (2, 10, 2)], [(0, 5, 1), (1, 3, 3)],
                      [(0, 7, 1), (1, 7, 1), (2, 12, 2)], [(0, 10, 2), (2, 7, 2)]] * 2),
         strike=rehearsed("0...0...1...2...", "2...4.......0...", "1...0...3.......", "0...3...0...4...")),
    dict(name="Pausa", role="pause", bars=4, kick=["x.......x......."], hat=[OFF_HATS], bass=["0-------5-------"],
         pad_gain=0.3, clank=["............X..."]),
    # Phase 2: the king. Fuller band, higher lead; the feint, four strikes a phrase, hooks and lows close together.
    dict(name="Final", role="fight", bars=8, kick=[STOMP, STOMP, STOMP, "x.x.x.x.x.x.x.x."], clap=["....x.......x..."],
         clank=["....X.......X...", "....X...X...X..."], hat=["xxoxxxoxxxoxxxox"],
         bass=["0.0.0.0.3.3.5.5.", "0.0.0.0.7.7.3.3."], stab=["x.....x.....x..."], arp=["0.1.0.2.0.1.0.3.", "0.2.0.3.0.2.0.4."],
         lead=phrase([[(0, 12, 0.5), (0.5, 12, 0.5), (1, 15, 1), (2, 19, 2)], [(0, 17, 2), (2, 15, 2)],
                      [(0, 12, 0.5), (0.5, 15, 0.5), (1, 17, 1), (2, 19, 1), (3, 22, 1)], [(0, 19, 4)]] * 2),
         strike=rehearsed("0...1...5...2...", "3...5...0...0...", "1...0...2...5...", "0...5...4...0...")),
    dict(name="Fim", role="end", bars=1, pad_gain=0.3, hat=[OFF_HATS]),
]

SPEC = dict(
    tonic=27, bpm=124, prog=[0, 0, 5, 3],
    bass_kind="square", bass_cutoff=600.0, bass_gain=0.52, clank_pitch=240.0,
    arp_sound=synth.square_lead, arp_gain=0.06, stab_gain=0.24, pad_cutoff=1000.0,
    lead_sound=synth.saw_lead, lead_base=24, lead_gain=0.16, echo=0.25,
    duck=0.55, duck_tau=0.1, room=0.16, drive=1.8, strike_impact=impactos.feint_impact,
    parts=PARTS)

ABOUT = "A luta inteira contra o Rei Sucata: contagem, entrada, fase 1 (A e B), pausa, fase 2 (final) e fim."


def main(listen_folder):
    made, check = faixa_rebite.write_song(NAME, SPEC, AUDIO)
    print(f"[faixa] {NAME}: {check['seconds']:.3f} s, ok={check['ok']}")
    if listen_folder:
        os.makedirs(listen_folder, exist_ok=True)
        for layer in synth.SONG_LAYERS + ("Fury",):
            shutil.copyfile(os.path.join(AUDIO, f"{NAME}_{layer}.wav"), os.path.join(listen_folder, f"{NAME}_{layer}.wav"))
        sound_metrics.write_song_page(
            os.path.join(listen_folder, "listen.html"), "Faixa 6", "Faixa 6: o Rei Sucata (chefe)",
            ["Ouça no celular, de preferência com fone. É a luta inteira contra o chefe (nome de trabalho: Rei Sucata), "
             "que é uma faixa sintetizada provisória: a de IA do Stable Audio entra depois, e BPM, janelas e frases são dado. "
             "As camadas tocam juntas; desmarque uma para ouvir sem ela. Os traços no mapa são os golpes; antes de cada "
             "frase vem o compasso de ensaio.",
             "O chefe tem DUAS FASES no mesmo andamento (124 BPM; o kit ainda não tem mapa de andamento): a fase 1 (A e B) "
             "é uma marcha pesada, com a armadura de sucata; depois da pausa, a armadura cai e a fase 2 (final) é a banda "
             "cheia, mais aguda, com a finta e quatro golpes em toda frase.",
             "O que decidir de ouvido: a fase 2 soa claramente mais intensa que a fase 1? Soa como um chefe, maior que os "
             "outros adversários? A marcha da fase 1 cansa?"],
            [faixa_rebite.page_entry("s1", NAME, ABOUT, made, check)],
            "Feito por síntese própria (só matemática, sem amostras, sem IA): a mesma entrada dá os mesmos bytes.",
            search="Página de escuta da faixa 6 de um jogo de ritmo de luta entre robôs (o chefe, em duas fases, 124 BPM), "
                   "feita por síntese.")
        print(f"[faixa] listening page: {os.path.join(listen_folder, 'listen.html')}")
    return check["ok"]


if __name__ == "__main__":
    if len(sys.argv) > 2:
        raise SystemExit(__doc__)
    sys.exit(0 if main(sys.argv[1] if len(sys.argv) == 2 else None) else 1)
