"""Checks of the pilot excerpts and the private listening page (kit standard, mobile). Usage: python pagina.py [outdir]

Runs after render.py. Writes `checks.json`, the reference excerpts of today's tracks (`ref_*.wav`) and `listen.html`.
The checks measure what a machine can: peak, clipping, bands, the written grid against the audio, voice level.
They do not say whether it sounds like the genre (that is the page's questions).
"""
import json, os, sys, html
import numpy as np
from scipy.signal import sosfilt, butter
import generos as G, instrumentos as I, synth, sound_metrics as M

OUT = sys.argv[1] if len(sys.argv) > 1 else r"C:\temp\lutador\escuta-d13"
L4J = r"C:\temp\lutador\escuta-l4j"
SR = synth.SR
BANDS = [("<100", 0, 100), ("100-250", 100, 250), ("250-2k", 250, 2000), ("2k-8k", 2000, 8000), (">8k", 8000, 20000)]


def band_shares(x):
    spec = np.abs(np.fft.rfft(x)) ** 2
    fr = np.fft.rfftfreq(len(x), 1 / SR)
    tot = spec.sum()
    return {n: round(float(spec[(fr >= a) & (fr < b)].sum() / tot * 100), 1) for n, a, b in BANDS}


def lowband_onset_ratio(x, times):
    """Mean low-band (<150 Hz) envelope in 30 ms after each written kick, over the mean of the whole file (>1 = the kick is heard there)."""
    low = sosfilt(butter(4, 150, "low", fs=SR, output="sos"), x)
    env = np.abs(low)
    k = int(0.03 * SR)
    hits = [env[int(t * SR):int(t * SR) + k].mean() for t in times if int(t * SR) + k < len(env)]
    return round(float(np.mean(hits) / env.mean()), 2) if hits else None


def grid_error_ms(times, step, swing):
    """How far each written time is from the nearest sixteenth (swing taken in): 0 for the score, so the checks catch a broken sequencer."""
    errs = []
    for t in times:
        s = t / step
        nearest = round(s)
        late = swing * step if nearest % 2 else 0.0
        errs.append(abs(t - (nearest * step + late)) * 1000)
    return round(float(np.max(errs)), 1) if errs else None


def window_rms(x, win=4.0):
    n = int(win * SR)
    return [round(float(20 * np.log10(np.sqrt(np.mean(x[i:i + n] ** 2)) + 1e-9)), 1) for i in range(0, len(x) - n + 1, n)]


def ref_excerpt(track, short, start, seconds, name, target_rms_db):
    d = os.path.join(L4J, track)
    parts = []
    for layer in ("Drums", "Harmony", "Lead", "Strike"):
        x, sr = M.read_wav(os.path.join(d, f"{short}_{layer}.wav"))
        parts.append(x[int(start * sr):int((start + seconds) * sr)])
    x = synth.mix(*parts)
    x = G.lvl(x, 0)
    act = x[np.abs(x) > 10 ** (-40 / 20)]
    rms = 20 * np.log10(np.sqrt(np.mean(act ** 2)))
    x = x * 10 ** ((target_rms_db - rms) / 20)
    x = np.tanh(x * 1.0)  # only guards the peak; the references are not remastered
    pk = np.max(np.abs(x))
    if pk > 10 ** (-1 / 20):
        x = x * 10 ** (-1 / 20) / pk
    x = synth.fade(x, 0.01, 0.4) if hasattr(synth, "fade") else x
    synth.write_wav(os.path.join(OUT, f"{name}.wav"), x)
    return M.metrics(os.path.join(OUT, f"{name}.wav"))


PIECES = [  # (function, reference track folder, layer prefix, start, label, question hint)
    (G.boom_bap, "rebite", "Faixa1_Rebite", 10.0, "Rebite (96 BPM)"),
    (G.rock, "pistao", "Faixa2_Pistao", 8.727, "Pistão (110 BPM)"),
    (G.funk, "piao", "Faixa3_Piao", 15.48, "Pião (124 BPM)"),
    (G.dubstep, "piao", "Faixa3_Piao", 30.97, "Pião (124 BPM)"),
]


def main():
    checks, cards = {}, []
    for fn, trk, pre, start, ref_label in PIECES:
        r = fn()
        nm = r["name"]
        wav = os.path.join(OUT, f"{nm}.wav")
        x, _ = M.read_wav(wav)
        met = M.metrics(wav)
        info = r["info"]
        c = dict(genre=r["genre"], seconds=round(float(met["seconds"]), 1), peak_db=round(float(met["peak"]), 2),
                 loudness_db=round(float(met["loudness"]), 1), clipped_samples=int(np.sum(np.abs(x) >= 0.999)),
                 dc=round(float(np.mean(x)), 5), bands_pct=band_shares(x), bpm=info["bpm"],
                 grid_error_ms_max=grid_error_ms(info["kick"], info["step"], info["swing"]),
                 kick_lowband_ratio=lowband_onset_ratio(x, info["kick"]),
                 rms_4s_windows_db=window_rms(x), end_fade_db=round(float(20 * np.log10(np.abs(x[-int(0.05 * SR):]).max() + 1e-9)), 1))
        # bass share above 150 Hz (does a phone speaker have something to play?)
        bass_names = [n for n in ("bass", "b808", "growl", "sub") if n in r["sc"].buses]
        if bass_names:
            b = sum(G.lvl(r["sc"].buses[n], r["plan"][n][0]) for n in bass_names)
            sp = np.abs(np.fft.rfft(b)) ** 2
            fr = np.fft.rfftfreq(len(b), 1 / SR)
            c["bass_energy_above_150hz_pct"] = round(float(sp[fr >= 150].sum() / sp.sum() * 100), 1)
        if r["voice"] is not None:
            wv = os.path.join(OUT, f"{nm}_voz.wav")
            xv, _ = M.read_wav(wv)
            vm = M.metrics(wv)
            c["voice"] = dict(peak_db=round(float(vm["peak"]), 2), loudness_db=round(float(vm["loudness"]), 1),
                              clipped_samples=int(np.sum(np.abs(xv) >= 0.999)))
            v = r["voice"]
            active = np.abs(v) > 0.01
            if active.sum():
                dv = xv - x[:len(xv)] if len(xv) == len(x) else xv[:len(x)] - x
                c["voice"]["voice_over_mix_db"] = round(float(20 * np.log10(np.sqrt(np.mean(v[active] ** 2)) / np.sqrt(np.mean(x[:len(v)][active[:len(x)]] ** 2)))), 1)
            c["voice"]["voice_seconds"] = round(float(active.sum() / SR), 1)
        ref = ref_excerpt(trk, pre, start, float(met["seconds"]) - 1.4, f"ref_{nm}", float(met["loudness"]))
        c["ref_loudness_db"] = round(float(ref["loudness"]), 1)
        checks[nm] = c
        cards.append((nm, r["genre"], ref_label, r["voice"] is not None))
    with open(os.path.join(OUT, "checks.json"), "w", encoding="utf-8") as f:
        json.dump(checks, f, indent=1, ensure_ascii=False)
    page(checks, cards)
    print(json.dumps(checks, indent=1, ensure_ascii=False))


HINT = {
    "rap": "Boom bap: 90 BPM com swing, piano elétrico em acordes de sétima, baixo, caixa seca, chiado de vinil e um sino de melodia. A \"voz de robô\" é um ritmo de sílabas sem palavras.",
    "rock": "Rock: 120 BPM, riff abafado de guitarra com baixo, caixa no 2 e no 4, tom-toms, refrão com acordes abertos e guitarra solo, pratos.",
    "funk": "Funk brasileiro: 130 BPM, ritmo de bumbo 3+3+2 (feito aqui, não copiado), palma, congas e agogô, 808 sujo, um \"ponto\" agudo de sintetizador, paradinha no meio. A voz de robô chama e responde.",
    "dubstep": "Dubstep: 140 BPM em meio-tempo, build com subida e rufo, silêncio, drop com baixo \"growl\" que muda de velocidade e sub grave.",
}
Q = ("<div class='q'><b>Soa como o gênero?</b> <label><input type='radio' name='{n}g'> sim</label> <label><input type='radio' name='{n}g'> mais ou menos</label> "
     "<label><input type='radio' name='{n}g'> não</label><br><b>Energia / ia ouvir uma luta inteira assim?</b> <label><input type='radio' name='{n}e'> sim</label> "
     "<label><input type='radio' name='{n}e'> talvez</label> <label><input type='radio' name='{n}e'> não</label><br>"
     "{voz}<b>O que mudar?</b><br><textarea rows='2' placeholder='escreva aqui, depois mande para a sessão'></textarea></div>")
VOZ = ("<b>Voz de robô:</b> <label><input type='radio' name='{n}v'> aprovo</label> <label><input type='radio' name='{n}v'> com ajustes</label> "
       "<label><input type='radio' name='{n}v'> ridícula</label><br>")


def page(checks, cards):
    o = ["<!doctype html><html lang='pt'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1'>",
         "<title>Piloto de músicas por gênero (D13)</title>",
         "<style>body{font:16px system-ui;margin:16px;max-width:760px;background:#fff;color:#111}"
         "@media(prefers-color-scheme:dark){body{background:#111;color:#eee}}"
         ".c{border:1px solid #8886;border-radius:10px;padding:10px 12px;margin:14px 0}"
         "h2{font-size:18px;margin:0 0 4px}small{opacity:.75}audio{width:100%;margin:4px 0}"
         ".q{margin-top:10px;line-height:2}textarea{width:100%;box-sizing:border-box;font:inherit}label{white-space:nowrap;margin-right:8px}</style></head><body>",
         "<h1>Piloto: músicas por gênero</h1>",
         "<p>Quatro trechos de cerca de 30 s (rodada 2, afinada para o estilo das suas referências: música toda original, nada copiado), feitos só por código (sem IA externa, sem amostras de terceiros). Cada cartão tem o trecho novo e, embaixo, "
         "um trecho de uma faixa de hoje, no mesmo volume, para comparar. Nada disso está no jogo.</p>",
         "<p><small>Dica: ouça primeiro no alto-falante do celular, depois com fone. Se o grave sumir no alto-falante, anote.</small></p>"]
    for nm, genre, ref_label, has_voice in cards:
        c = checks[nm]
        o.append(f"<div class='c'><h2>{html.escape(genre)}</h2><small>{html.escape(HINT[nm])}</small>")
        o.append(f"<div><b>Nova (rodada 2)</b> <small>{c['bpm']} BPM, {c['seconds']} s, mais perto do estilo das suas referências</small><audio controls preload='none' src='{nm}.wav'></audio></div>")
        if has_voice:
            o.append(f"<div><b>Nova, com voz de robô</b> <small>mesmo trecho, com a voz por cima</small><audio controls preload='none' src='{nm}_voz.wav'></audio></div>")
        o.append(f"<div><b>Anterior (rodada 1)</b> <small>a versão que você ainda não ouviu, para comparar</small><audio controls preload='none' src='v1_{nm}.wav'></audio></div>")
        if has_voice:
            o.append(f"<div><b>Anterior, com voz de robô</b> <small>rodada 1</small><audio controls preload='none' src='v1_{nm}_voz.wav'></audio></div>")
        o.append(f"<div><b>De hoje</b> <small>{html.escape(ref_label)}, sem a camada Fúria</small><audio controls preload='none' src='ref_{nm}.wav'></audio></div>")
        o.append(Q.format(n=nm, voz=VOZ.format(n=nm) if has_voice else ""))
        o.append("</div>")
    o.append("<p><small>Medidas feitas pela máquina estão em checks.json (pico, clipe, bandas, grade). Elas não dizem se soa como o gênero: isso é com você.</small></p></body></html>")
    with open(os.path.join(OUT, "listen.html"), "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(o))


main()
