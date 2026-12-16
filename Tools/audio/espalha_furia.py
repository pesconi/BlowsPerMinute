"""Spreads each track's fury layer over the whole fight (L.7g, T51 and the user's listening approval of 2026-12-16).

The fury comes when the opponent's stamina ends, on any bar of the fight, so the pause's drums (`<Song>_Fury.wav`, made for
the pause) are repeated over every bar of the fight (`camada_furia.spread`), then scaled so that the song's own layers plus
the fury stay under the mix ceiling. The Strike layer is not counted: the game holds it back during a fury. Rewrites the
Fury wav and its SHA-256 in `<Song>_Song.json`. Run again, it does nothing (the fury is already spread). Nothing is
synthesized here that was not there: the same drums, repeated on the beat grid.

    py -3 -X utf8 Tools/audio/espalha_furia.py [Name ...]     (default: the six tracks with a fury)
"""
import hashlib
import json
import os
import sys
import wave

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import trechos_ficha  # noqa: E402,F401  (puts the studio kit's audio tools on the path)
import camada_furia  # noqa: E402
import synth  # noqa: E402

AUDIO = os.path.join(HERE, "..", "..", "Assets", "BlowsPerMinute", "Audio")
TRACKS = ("RapRebite", "Faixa2_Pistao", "PiaoRock", "FunkMalandro", "DubstepMartelo", "Faixa6_Rei")
CEILING = 10 ** (-3.95 / 20)  # the sheets' mix peak (-4 dBFS) with the test's tolerance


def read(path):
    with wave.open(path) as w:
        assert w.getnchannels() == 1 and w.getsampwidth() == 2, path
        return np.frombuffer(w.readframes(w.getnframes()), "<i2") / 32767.0


def spread_track(name, folder=AUDIO):
    """Returns True when the track's fury was spread now, False when it already was."""
    song_path = os.path.join(folder, f"{name}_Song.json")
    with open(song_path, encoding="utf-8") as f:
        song = json.load(f)
    milli = song["milliBpm"]
    first = {}
    for p in song["parts"]:
        first.setdefault(p["role"], (p["firstBar"], p["bars"]))
        if p["role"] in ("fight", "pause"):
            fight_end = p["firstBar"] + p["bars"]
    layers = {f: read(os.path.join(folder, f)) for f in song["layers"]}
    fury_file = f"{name}_{camada_furia.LAYER}.wav"
    fury = layers[fury_file]
    fight = first["fight"][0]
    if np.max(np.abs(fury[synth.song_sample(4.0 * fight, milli):synth.song_sample(4.0 * first["pause"][0], milli)])) > 1e-3:
        return False
    out = camada_furia.spread(fury, milli, first["pause"], fight, fight_end)
    music = sum(v for k, v in layers.items() if not k.endswith(("_Fury.wav", "_Strike.wav")))
    gain = 1.0
    while np.max(np.abs(music + gain * out)) > CEILING and gain > 0.05:
        gain -= 0.01
    synth.write_wav(os.path.join(folder, fury_file), np.clip(out * gain, -1, 1))
    song["sha256"][song["layers"].index(fury_file)] = hashlib.sha256(open(os.path.join(folder, fury_file), "rb").read()).hexdigest()
    with open(song_path, "w", encoding="utf-8", newline="\n") as f:
        json.dump(song, f, indent=1, ensure_ascii=False)
        f.write("\n")
    print(f"{name}: fury spread over the fight, gain {gain:.2f}")
    return True


if __name__ == "__main__":
    for track in sys.argv[1:] or TRACKS:
        spread_track(track)
