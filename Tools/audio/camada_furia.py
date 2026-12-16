"""The fury layer of a track (L.4j, decision D12 B, stage 2): the pause's drums, doubled.

When the opponent is lethargic the player punches on every half beat (T32); this layer, `<Song>_Fury.wav`, holds the drums
that fill every half beat (kick between the beats, sixteenth hats, the backbeat clap, a clank on each eighth). They are
made for the pause, by the same `synth.song`, with the track's own sounds, key and tempo. The fury comes when the opponent's
stamina ends, on any bar of the fight, so the pause's bars are repeated over every bar of the fight (T51, `spread`). The
game turns the volume up only in the fury. Every layer has the same length (whole bars), so it starts on the same sample.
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


def spread(layer, milli, pause, first_bar, last_bar=None, peak=None):
    """The pause's bars (`pause`: first bar, bars) repeated, on the beat grid, from `first_bar` to the layer's end; `peak`
    keeps the layer under a level. What rings past the pause's end goes on over the repetition after it."""
    start, bars = pause
    a, end = (synth.song_sample(4.0 * bar, milli) for bar in (start, start + bars))
    block = layer[a:end + int(0.04 * synth.SR)]
    out = np.zeros(len(layer))
    stop = len(layer) if last_bar is None else min(len(layer), synth.song_sample(4.0 * last_bar, milli))
    for bar in range(start - bars * ((start - first_bar + bars - 1) // bars), start + len(layer), bars):
        at = synth.song_sample(4.0 * bar, milli)
        if at >= stop:
            break
        low, high = max(at, synth.song_sample(4.0 * first_bar, milli)), min(at + len(block), stop)
        out[low:high] += block[low - at:high - at]
    return out if peak is None else out * min(1.0, peak / max(float(np.max(np.abs(out))), 1e-9))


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
    bars, at, fight_end = {}, 0, 0
    for part in spec["parts"]:
        bars.setdefault(part.get("role"), (at, part["bars"]))
        at += part["bars"]
        if part.get("role") in ("fight", "pause"):
            fight_end = at
    layer = spread(layer, made["milli"], bars["pause"], bars["fight"][0], fight_end)
    file = f"{name}_{LAYER}.wav"
    synth.write_wav(os.path.join(folder, file), layer)
    return file
