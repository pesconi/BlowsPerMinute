"""The fury layer of a track (L.4j, decision D12 B, stage 2): the pause's drums, doubled.

A track's pause is calm (a kick on beats 1 and 3, off-beat hats). When the opponent is lethargic the player punches on
every half beat (T32); this fifth layer, `<Song>_Fury.wav`, holds the drums that fill every half beat in that pause only
(kick between the beats, sixteenth hats, the backbeat clap, a clank on each eighth) and is silent everywhere else. The game
turns its volume up only when there is fury, so a pause that is only a rest stays calm. Made by the same `synth.song`, with
the track's own sounds, key and tempo; every layer has the same length (whole bars), so it starts on the same sample.
"""
import os

import numpy as np

import synth

LAYER = "Fury"
LABEL = "Fúria (bateria dobrada na pausa)"
LEVEL = 0.8  # the layer's peak, as a share of the track's own drum layer peak
FURY = dict(kick=["..x...x...x...x."], hat=["xxxxxxxxxxxxxxxx"], clap=["....x.......x..."],
            clank=["x.x.x.x.x.x.x.x."])


def has_pause(spec):
    return any(p.get("role") == "pause" for p in spec["parts"])


def write(folder, name, spec, made):
    """Writes `<name>_Fury.wav` (same length as the other layers) and returns its file name."""
    parts = []
    for part in spec["parts"]:
        # the strike pattern stays (synth.song needs a chart); it sounds on the Strike layer, which is not used here
        extra = FURY if part.get("role") == "pause" else {}
        parts.append(dict(name=part["name"], bars=part["bars"], strike=part.get("strike"), **extra))
    quiet = synth.song(dict(spec, parts=parts))
    drums = quiet["layers"]["Drums"]
    main_peak = float(np.max(np.abs(made["layers"]["Drums"])))
    layer = drums * (LEVEL * main_peak / max(float(np.max(np.abs(drums))), 1e-9))
    assert len(layer) == len(made["layers"]["Drums"])
    file = f"{name}_{LAYER}.wav"
    synth.write_wav(os.path.join(folder, file), layer)
    return file
