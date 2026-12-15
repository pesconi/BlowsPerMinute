"""The strike sounds a track sheet can ask for (`"impact"` in the sheet; M.3): the kit's own hit (default), the Malandro's
feint and the Martelo's hammer. Moved here from the synthesized tracks they came from (L.5c, L.5d), so a recorded track
gets them as data. Pure synthesis: the same input gives the same bytes.
"""
import os
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
KIT_AUDIO = os.environ.get("STUDIOKIT_AUDIO") or os.path.normpath(os.path.join(
    HERE, "..", "..", "..", "studiokit", "com.jungledegree.studiokit", "Tools~", "audio"))
sys.path.insert(0, KIT_AUDIO)
import synth  # noqa: E402

FEINT = 5


def feint_impact(kind, tonic):
    """The hit of a strike; the feint has none, only a whiff of air where the blow was promised."""
    if kind == FEINT:
        seconds = 0.14
        return synth.bandpass(synth.noise(seconds, 951), 2200.0, 6500.0) * synth.env_ad(seconds, 0.0008, 26.0) * 0.8
    return synth.strike_impact(kind, tonic)


def heavy_impact(kind, tonic):
    """The hammer's fall: the kit's hit with a long, low boom under it (the weight of a heavy strike)."""
    seconds = 0.42
    boom = np.sin(synth.sweep_phase(120.0, 34.0, seconds, 4.0)) * synth.env_ad(seconds, 0.001, 7.0)
    return synth.drive(synth.mix(synth.strike_impact(kind, tonic) * 0.7, boom * 0.9), 1.6)


# The sheet's names; None is the kit's default hit.
IMPACTS = {"default": None, "feint": feint_impact, "heavy": heavy_impact}


def feint_cue(tonic):
    """The rehearsal of the feint: the warning's ping (a tritone above the straight's) over a hollow, airy knock."""
    note = synth.midi(tonic + 48 + 6)
    seconds = 0.09
    ping = synth.lowpass(synth.square(synth.TAU * note * synth.t_axis(seconds), 3), 3200.0) * synth.env_ad(seconds, 0.001, 55.0)
    air = synth.bandpass(synth.noise(0.08, 952), 2400.0, 6000.0) * synth.env_ad(0.08, 0.004, 50.0)
    return synth.mix(ping * 0.5, air * 0.5)


if __name__ == "__main__":  # py -3 -X utf8 Tools/audio/impactos.py: rewrites Assets/.../Efeito_EnsaioFinta.wav (same bytes)
    import trechos_ficha
    audio = os.path.normpath(os.path.join(HERE, "..", "..", "Assets", "BlowsPerMinute", "Audio"))
    cue = synth.normalize(synth.fade(synth.trim_tail(feint_cue(trechos_ficha.ROOKIE["tonic"]))), -4.0)
    synth.write_wav(os.path.join(audio, "Efeito_EnsaioFinta.wav"), cue)
    print("[impactos] Efeito_EnsaioFinta.wav written")
