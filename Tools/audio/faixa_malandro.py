"""Track 4 of the game (the fourth opponent, "Malandro"; L.5c): a funk at 132 BPM, SYNTHESIZED by the kit.

    py -3 -X utf8 Tools/audio/faixa_malandro.py [listening folder]

Stand-in for the AI-made funk of M.3 (D13, option 1): the opponent's numbers are data, so the song can change later.
Writes into Assets/BlowsPerMinute/Audio Faixa4_Malandro_Drums/Harmony/Lead/Strike/Fury.wav and Faixa4_Malandro_Song.json,
in the format and with the parts of track 1 (faixa_rebite.py: count-in, entry, A, B, the pause, the final and one bar to
end on, every phrase rehearsed first), and Efeito_EnsaioFinta.wav (the rehearsal's sound of the feint).

Its own sound: G minor, the funk's 3+3+2 kick ("x..x..x.x..x..x.": the beat promises a hit at the odd steps, where no
strike can fall) and a slapping bass. The trickster (GDD 3.4): chart kind 5 is the FEINT, a wind-up that comes undone. It
sounds like a strike's warning and its "hit" is only a whiff; whoever answers it is open to the next strike. No two
events are closer than a beat (454 ms): the feint's window never meets a neighbour's.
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
from faixa_rebite import AUDIO, EFFECT_PEAK_DB, ROOKIE, rehearsed  # noqa: E402
from synth import phrase  # noqa: E402
from trechos_ficha import COUNT, OFF_HATS  # noqa: E402

NAME = "Faixa4_Malandro"
FEINT = 5
TAMBORZAO = "x..x..x.x..x..x."  # funk's 3+3+2, twice
HATS = "x.xxx.xxx.xxx.xx"

PARTS = [
    dict(name="Gongo e contagem", role="count", bars=1, pad_gain=0.2, hat=[OFF_HATS], count=[COUNT]),
    dict(name="Entrada", role="intro", bars=1, kick=[TAMBORZAO], hat=[HATS], bass=["0-.0..0-.3-..5-."], pad_gain=0.16),
    dict(name="A", role="fight", bars=8, kick=[TAMBORZAO], clap=["....x.......x..."], hat=[HATS],
         bass=["0-.0..0-.3-..5-.", "0-.0..0-.7-..5-."], stab=["..x.....x......."],
         strike=rehearsed("0...0...2.......", "0...5...0.......", "2...5...3...0...", "0.......5...0...")),
    dict(name="B", role="fight", bars=8, kick=[TAMBORZAO], clap=["....x.......x..."], hat=[HATS, "x.xxx.xxx.xxxxxx"],
         bass=["0-.0..0-.3-..5-.", "0-.0..0-.7-..3-."], stab=["..x.....x.....x."], arp=["0.1.2.1.0.1.2.1."],
         lead=phrase([[(0.5, 7, 0.5), (1, 10, 1), (2, 7, 1), (3, 5, 1)], [(0.5, 7, 0.5), (1, 10, 1), (2, 12, 2)],
                      [(0.5, 7, 0.5), (1, 10, 1), (2, 7, 1), (3, 3, 1)], [(0, 5, 2), (2, 3, 2)]] * 2),
         strike=rehearsed("0...5...1...0...", "2...5...3...4...", "1.......5...0...", "5...0...2...5...")),
    dict(name="Pausa", role="pause", bars=4, kick=["x.......x......."], hat=[OFF_HATS], bass=["0-------3-------"],
         pad_gain=0.3, clank=["............X..."]),
    dict(name="Final", role="fight", bars=8, kick=[TAMBORZAO], clap=["....x.......x..."], hat=["x.xxx.xxx.xxxxxo"],
         bass=["0-.0..0-.3-..5-.", "0-.00-.0-.7-.3-."], stab=["..x...x...x...x."], arp=["0.1.2.1.0.1.2.1."],
         lead=phrase([[(0.5, 12, 0.5), (1, 15, 1), (2, 12, 1), (3, 10, 1)], [(0.5, 12, 0.5), (1, 15, 1), (2, 17, 2)],
                      [(0.5, 12, 0.5), (1, 15, 1), (2, 12, 1), (3, 7, 1)], [(0, 10, 2), (2, 7, 2)]] * 2),
         strike=rehearsed("0...1...5...2...", "5...3...0...5...", "4...5...0...1...", "0...5...2...3...")),
    dict(name="Fim", role="end", bars=1, pad_gain=0.26, hat=[OFF_HATS]),
]


def impact(kind, tonic):
    """The hit of a strike; the feint has none, only a whiff of air where the blow was promised."""
    if kind == FEINT:
        seconds = 0.14
        return synth.bandpass(synth.noise(seconds, 951), 2200.0, 6500.0) * synth.env_ad(seconds, 0.0008, 26.0) * 0.8
    return synth.strike_impact(kind, tonic)


SPEC = dict(
    tonic=31, bpm=132, prog=[0, 0, 3, 5],
    bass_kind="square", bass_cutoff=720.0, bass_gain=0.52, clank_pitch=360.0,
    arp_sound=synth.square_lead, arp_gain=0.06, stab_gain=0.24, pad_cutoff=1000.0,
    lead_sound=synth.square_lead, lead_base=24, lead_gain=0.15, echo=0.25,
    duck=0.5, duck_tau=0.1, room=0.14, drive=1.7, strike_impact=impact,
    parts=PARTS)

ABOUT = "A luta inteira contra o Malandro: contagem, entrada, A, B, pausa, final e fim."


def finta_cue(tonic):
    """The rehearsal of the feint: the warning's ping (a tritone above the straight's) over a hollow, airy knock."""
    note = synth.midi(tonic + 48 + 6)
    seconds = 0.09
    ping = synth.lowpass(synth.square(synth.TAU * note * synth.t_axis(seconds), 3), 3200.0) * synth.env_ad(seconds, 0.001, 55.0)
    air = synth.bandpass(synth.noise(0.08, 952), 2400.0, 6000.0) * synth.env_ad(0.08, 0.004, 50.0)
    return synth.mix(ping * 0.5, air * 0.5)


def main(listen_folder):
    made, check = faixa_rebite.write_song(NAME, SPEC, AUDIO)
    print(f"[faixa] {NAME}: {check['seconds']:.3f} s, ok={check['ok']}")
    cue = synth.normalize(synth.fade(synth.trim_tail(finta_cue(ROOKIE["tonic"]))), EFFECT_PEAK_DB)
    synth.write_wav(os.path.join(AUDIO, "Efeito_EnsaioFinta.wav"), cue)
    if listen_folder:
        os.makedirs(listen_folder, exist_ok=True)
        for layer in synth.SONG_LAYERS + ("Fury",):
            shutil.copyfile(os.path.join(AUDIO, f"{NAME}_{layer}.wav"), os.path.join(listen_folder, f"{NAME}_{layer}.wav"))
        synth.write_wav(os.path.join(listen_folder, "Efeito_EnsaioFinta.wav"), cue)
        sound_metrics.write_song_page(
            os.path.join(listen_folder, "listen.html"), "Faixa 4", "Faixa 4: o Malandro",
            ["Ouça no celular, de preferência com fone. É a luta inteira contra o quarto adversário (nome de trabalho: "
             "Malandro), um funk a 132 BPM feito por síntese; é um substituto: o funk de IA entra depois (M.3). As camadas "
             "tocam juntas; desmarque uma para ouvir sem ela. Os traços no mapa são os golpes; antes de cada frase vem o "
             "compasso de ensaio.",
             "Novidade dele: a FINTA. O aviso soa como o de um golpe, mas no tempo vem só um sopro de ar, sem batida. Na luta "
             "a resposta certa é NÃO responder: quem responde fica aberto ao golpe seguinte. Nas faixas, a finta é o golpe "
             "de tipo 5.",
             "O que decidir de ouvido: soa como funk, e como outro adversário? A finta engana (parece golpe) sem ficar "
             "injusta? Dá para ouvir o ensaio da finta (o som novo, mais soprado)?"],
            [faixa_rebite.page_entry("s1", NAME, ABOUT, made, check)],
            "Feito por síntese própria (só matemática, sem amostras, sem IA): a mesma entrada dá os mesmos bytes.",
            search="Página de escuta da faixa 4 de um jogo de ritmo de luta entre robôs (funk, 132 BPM), feita por síntese.")
        print(f"[faixa] listening page: {os.path.join(listen_folder, 'listen.html')}")
    return check["ok"]


if __name__ == "__main__":
    if len(sys.argv) > 2:
        raise SystemExit(__doc__)
    sys.exit(0 if main(sys.argv[1] if len(sys.argv) == 2 else None) else 1)
