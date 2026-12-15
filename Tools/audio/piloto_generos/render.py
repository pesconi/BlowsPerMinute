"""Renders the four pilot excerpts. Usage: python render.py [outdir]"""
import os, sys, time
import numpy as np
import generos as G, instrumentos as I, synth
out = sys.argv[1] if len(sys.argv) > 1 else r"C:\temp\lutador\escuta-d13"
os.makedirs(out, exist_ok=True)
for fn in (G.boom_bap, G.rock, G.funk, G.dubstep):
    t0 = time.time()
    r = fn()
    n = int((r["sc"].length + 1.4) * synth.SR)
    synth.write_wav(os.path.join(out, f"{r['name']}.wav"), r["mix"][:n] if hasattr(synth, "write_wav") else r["mix"])
    if r["voice"] is not None:
        wv = I.master(r["pre"] + G.lvl(r["voice"], 0.0))[:n]
        synth.write_wav(os.path.join(out, f"{r['name']}_voz.wav"), wv)
    print(r["name"], "ok", round(time.time() - t0, 1), "s", flush=True)
