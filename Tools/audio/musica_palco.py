"""The stage scene's music (L.2): the first excerpt of the art sheet, the one the user heard and approved (decision D2).

    py -3 -X utf8 Tools/audio/musica_palco.py [output folder]

Writes Trecho1_Novato_Drums/Harmony/Lead.wav (default: Assets/BlowsPerMinute/Audio) with the studio kit's song synthesis,
from the same spec as Tools/audio/trechos_ficha.py, and refuses bytes other than the ones on the listening page (their
SHA-256 is in docs/ficha-de-arte.md). The strike layer is left out: the stage has no fight yet; the strikes come with the
playable slice (L.3), with the chart.
"""
import hashlib
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import trechos_ficha  # noqa: E402  (puts the kit's audio tools on the path)
import synth  # noqa: E402

NAME = "Trecho1_Novato"
BPM = 96
LAYERS = {  # the bytes heard on the listening page (docs/ficha-de-arte.md, section 6)
    "Drums": "6abcfee356580884cf086f5170b8f312d7fcb332bfec813dca69f4de4fddaa99",
    "Harmony": "6242d24131f550003fc5504267ee8d351217e044f56a4d8ad262c8315b7dbba2",
    "Lead": "51bf489412a4252d3ea6158ff3427452ecc9ac49046e100b856c5515bd213c02",
}
DEFAULT_FOLDER = os.path.normpath(os.path.join(HERE, "..", "..", "Assets", "BlowsPerMinute", "Audio"))


def main(folder):
    spec = dict(trechos_ficha.EXCERPTS[0][1])
    if trechos_ficha.EXCERPTS[0][0] != NAME or spec["bpm"] != BPM:
        raise SystemExit("the first excerpt is no longer the rookie's")
    made = synth.song(spec)
    scratch = os.path.join(folder, ".musica_palco")
    os.makedirs(scratch, exist_ok=True)
    synth.write_song(scratch, NAME, made)
    ok = True
    for layer, expected in LAYERS.items():
        file_name = f"{NAME}_{layer}.wav"
        with open(os.path.join(scratch, file_name), "rb") as f:
            data = f.read()
        digest = hashlib.sha256(data).hexdigest()
        if digest != expected:
            print(f"[musica] {file_name}: {digest} is not the heard {expected}")
            ok = False
            continue
        with open(os.path.join(folder, file_name), "wb") as f:
            f.write(data)
        print(f"[musica] {file_name}: {len(data)} bytes, the heard ones")
    for leftover in os.listdir(scratch):
        os.remove(os.path.join(scratch, leftover))
    os.rmdir(scratch)
    return ok


if __name__ == "__main__":
    if len(sys.argv) > 2:
        raise SystemExit(__doc__)
    sys.exit(0 if main(sys.argv[1] if len(sys.argv) == 2 else DEFAULT_FOLDER) else 1)
