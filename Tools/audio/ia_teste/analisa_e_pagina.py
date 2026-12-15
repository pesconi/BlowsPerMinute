"""Teste de música por IA (M.ia, D13): mede os WAV de uma pasta e gera a página de escuta às cegas.

Uso:  py -3 -X utf8 Tools/audio/ia_teste/analisa_e_pagina.py [pasta]   (padrão C:\\temp\\lutador\\ia-teste)

Entrada: arquivos .wav da pasta (16/24/32 bits ou float; mono ou estéreo). MP3 não é lido (sem ffmpeg na máquina):
converta antes ou baixe em WAV. Saída: `checks.json` (medidas) e `listen.html` (faixas lado a lado com rótulos
neutros X1, X2... em ordem embaralhada; o mapa rótulo->arquivo fica só em `checks.json`, para o usuário revelar depois).
Sem segredos, sem rede. Medidas: duração, pico (dBFS), volume RMS ponderado simples (dBFS, não é LUFS), BPM estimado
por autocorrelação do fluxo de onsets e deriva da grade (BPM fixo é obrigatório para a pauta). Ninguém aqui "ouve".
"""
import html
import json
import random
import sys
from pathlib import Path

import numpy as np
from scipy.io import wavfile
from scipy.signal import butter, sosfilt, stft

BPM_ALVO = 126.0


def carregar(caminho):
    taxa, dados = wavfile.read(caminho)
    if dados.dtype.kind == "i":
        dados = dados.astype(np.float64) / float(np.iinfo(dados.dtype).max)
    elif dados.dtype == np.uint8:
        dados = (dados.astype(np.float64) - 128.0) / 128.0
    else:
        dados = dados.astype(np.float64)
    if dados.ndim == 2:
        dados = dados.mean(axis=1)
    return taxa, dados


def db(x):
    return float(20.0 * np.log10(max(x, 1e-9)))


def fluxo_de_onsets(x, taxa):
    """Fluxo espectral positivo (passo ~11,6 ms) a partir de 80 Hz."""
    passo = 512
    _, _, z = stft(x, fs=taxa, nperseg=2048, noverlap=2048 - passo)
    mag = np.log1p(np.abs(z[3:, :]) * 50.0)
    fluxo = np.maximum(np.diff(mag, axis=1), 0).sum(axis=0)
    fluxo = fluxo - np.convolve(fluxo, np.ones(32) / 32, mode="same")
    return np.maximum(fluxo, 0), passo / taxa


def estimar_bpm(x, taxa):
    f, dt = fluxo_de_onsets(x, taxa)
    f = f - f.mean()
    ac = np.correlate(f, f, mode="full")[len(f) - 1:]
    melhor, melhor_v = 0.0, -1.0
    for bpm in np.arange(70.0, 190.0, 0.25):
        lag = 60.0 / bpm / dt
        i = int(lag)
        if i + 1 >= len(ac):
            continue
        v = ac[i] * (1 - (lag - i)) + ac[i + 1] * (lag - i)
        # soma também o dobro do período (compasso de 2 tempos) para firmar a escolha
        j = int(2 * lag)
        if j + 1 < len(ac):
            v += 0.5 * (ac[j] * (1 - (2 * lag - j)) + ac[j + 1] * (2 * lag - j))
        if v > melhor_v:
            melhor, melhor_v = bpm, v
    return float(melhor), f, dt


def deriva_da_grade(f, dt, bpm):
    """Ajusta fase da grade ao fluxo e mede quanto o melhor ajuste muda entre quartos da faixa (ms)."""
    per = 60.0 / bpm
    n = len(f)
    quartos = np.array_split(np.arange(n), 4)
    fases = []
    for q in quartos:
        t = q * dt
        ang = 2 * np.pi * (t % per) / per
        c = (f[q] * np.cos(ang)).sum()
        s = (f[q] * np.sin(ang)).sum()
        fases.append(np.arctan2(s, c) / (2 * np.pi) * per)
    fases = np.unwrap(np.array(fases) * 2 * np.pi / per) * per / (2 * np.pi)
    return float((fases.max() - fases.min()) * 1000.0)


def medir(caminho):
    taxa, x = carregar(caminho)
    sos = butter(2, 40.0, "highpass", fs=taxa, output="sos")
    xf = sosfilt(sos, x)
    dur = len(x) / taxa
    bpm, f, dt = estimar_bpm(xf, taxa)
    deriva = deriva_da_grade(f, dt, bpm)
    compasso = 4 * 60.0 / bpm
    return {
        "arquivo": caminho.name,
        "taxa_hz": int(taxa),
        "duracao_s": round(dur, 2),
        "pico_dbfs": round(db(np.abs(x).max()), 2),
        "rms_dbfs": round(db(np.sqrt(np.mean(xf ** 2))), 2),
        "bpm_estimado": round(bpm, 2),
        "bpm_alvo": BPM_ALVO,
        "diferenca_do_alvo_bpm": round(bpm - BPM_ALVO, 2),
        "deriva_da_grade_ms": round(deriva, 1),
        "compassos_no_bpm_estimado": round(dur / compasso, 2),
        "aviso": [m for m, c in (
            ("BPM longe do alvo", abs(bpm - BPM_ALVO) > 1.5),
            ("grade deriva > 30 ms: andamento provavelmente não é fixo", deriva > 30),
            ("pico acima de -0,5 dBFS", db(np.abs(x).max()) > -0.5),
            ("duração curta (< 20 s)", dur < 20),
        ) if c],
    }


def pagina(pasta, itens):
    cartoes = "\n".join(
        f'<section><h2>{html.escape(i["rotulo"])}</h2><audio controls preload="metadata" '
        f'src="{html.escape(i["arquivo"])}"></audio>'
        f'<p>{i["duracao_s"]} s · pico {i["pico_dbfs"]} dBFS · BPM medido {i["bpm_estimado"]}</p></section>'
        for i in itens
    )
    return f"""<!doctype html><html lang="pt-br"><meta charset="utf-8"><meta name="viewport" content="width=device-width">
<title>Escuta às cegas: rock 126 BPM</title>
<style>body{{font-family:system-ui;max-width:640px;margin:1rem auto;padding:0 1rem}}section{{border:1px solid #888;
border-radius:8px;padding:.6rem 1rem;margin:.8rem 0}}audio{{width:100%}}</style>
<h1>Chefe de rock, 126 BPM: faixas às cegas</h1>
<p>Rótulos neutros, ordem embaralhada. Volumes <b>não</b> igualados: ajuste o volume do aparelho, não compare só pela altura.
Para cada faixa responda: parece rock? dá para sentir o tempo? ouviria a luta inteira com isso? Depois peça a revelação.</p>
{cartoes}</html>"""


def main():
    pasta = Path(sys.argv[1] if len(sys.argv) > 1 else r"C:\temp\lutador\ia-teste")
    arquivos = sorted(p for p in pasta.glob("*.wav"))
    if not arquivos:
        sys.exit(f"nenhum .wav em {pasta}")
    medidas = [medir(p) for p in arquivos]
    ordem = list(range(len(medidas)))
    random.Random().shuffle(ordem)
    for rotulo_n, idx in enumerate(ordem, 1):
        medidas[idx]["rotulo"] = f"X{rotulo_n}"
    vistas = sorted(medidas, key=lambda m: m["rotulo"])
    (pasta / "checks.json").write_text(json.dumps(medidas, indent=2, ensure_ascii=False), encoding="utf-8")
    (pasta / "listen.html").write_text(pagina(pasta, vistas), encoding="utf-8")
    for m in vistas:
        print(m["rotulo"], m["bpm_estimado"], "BPM", m["duracao_s"], "s", m["pico_dbfs"], "dBFS", m["aviso"])
    print("PASS ia-teste: listen.html e checks.json em", pasta)


if __name__ == "__main__":
    main()
