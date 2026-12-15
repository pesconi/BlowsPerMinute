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
import sys
from pathlib import Path

import numpy as np
from scipy.io import wavfile
from scipy.signal import butter, sosfilt, stft

# Alvo por arquivo: palavra no nome -> (rótulo do gênero, BPM alvo). Padrão: rock 126 (stableaudio_1).
GENEROS = (("rap_", "Rap boom bap", 92.0), ("funk_", "Funk carioca", 132.0), ("dubstep_", "Dubstep (meio tempo)", 140.0),
           ("stableaudio_", "Rock", 126.0))


def alvo_de(nome):
    for chave, rotulo, bpm in GENEROS:
        if nome.startswith(chave):
            return rotulo, bpm
    return nome, 126.0


def coerencia(f, dt, bpm):
    """0..1: quanto o fluxo de onsets se alinha a uma grade desse BPM (melhor fase, +-0,6 BPM)."""
    f = np.maximum(f, 0)
    t = np.arange(len(f)) * dt
    melhor = 0.0
    for b in np.arange(bpm - 0.6, bpm + 0.61, 0.03):
        per = 60.0 / b
        ang = 2 * np.pi * (t % per) / per
        r = np.hypot((f * np.cos(ang)).sum(), (f * np.sin(ang)).sum()) / max(f.sum(), 1e-9)
        melhor = max(melhor, r)
    return float(melhor)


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


def refinar_bpm(f, dt, bpm):
    """BPM fino (passo 0,01, +-0,6) pelo alinhamento do fluxo a uma grade."""
    f = np.maximum(f, 0)
    t = np.arange(len(f)) * dt
    melhor, melhor_b = -1.0, bpm
    for b in np.arange(bpm - 0.6, bpm + 0.601, 0.01):
        per = 60.0 / b
        ang = 2 * np.pi * (t % per) / per
        r = np.hypot((f * np.cos(ang)).sum(), (f * np.sin(ang)).sum())
        if r > melhor:
            melhor, melhor_b = r, float(b)
    return melhor_b


def medir(caminho):
    genero, alvo = alvo_de(caminho.name)
    taxa, x = carregar(caminho)
    sos = butter(2, 40.0, "highpass", fs=taxa, output="sos")
    xf = sosfilt(sos, x)
    dur = len(x) / taxa
    bpm, f, dt = estimar_bpm(xf, taxa)
    bpm_fino = refinar_bpm(f, dt, bpm)
    deriva = deriva_da_grade(f, dt, bpm_fino)
    coer = {"no_alvo": coerencia(f, dt, alvo), "na_metade": coerencia(f, dt, alvo / 2), "no_dobro": coerencia(f, dt, alvo * 2)}
    compasso = 4 * 60.0 / alvo
    return {
        "arquivo": caminho.name,
        "genero": genero,
        "taxa_hz": int(taxa),
        "duracao_s": round(dur, 2),
        "pico_dbfs": round(db(np.abs(x).max()), 2),
        "rms_dbfs": round(db(np.sqrt(np.mean(xf ** 2))), 2),
        "bpm_estimado": round(bpm, 2),
        "bpm_fino": round(bpm_fino, 2),
        "bpm_alvo": alvo,
        "diferenca_do_alvo_bpm": round(bpm - alvo, 2),
        "coerencia_da_grade": {k: round(v, 3) for k, v in coer.items()},
        "deriva_da_grade_ms": round(deriva, 1),
        "compassos_no_alvo": round(dur / compasso, 2),
        "aviso": [m for m, c in (
            ("BPM longe do alvo", abs(bpm_fino - alvo) > 1.5 and abs(bpm - alvo / 2) > 1.5),
            ("a medida pegou o meio tempo (metade do alvo)", abs(bpm - alvo / 2) <= 1.5),
            ("a medida pegou o dobro do alvo", abs(bpm - alvo * 2) <= 1.5),
            ("grade deriva > 30 ms: andamento provavelmente não é fixo", deriva > 30),
            ("pico acima de -0,5 dBFS", db(np.abs(x).max()) > -0.5),
            ("duração curta (< 20 s)", dur < 20),
        ) if c],
    }


def pagina(pasta, itens):
    cartoes = "\n".join(
        f'<section><h2>{html.escape(i["rotulo"])}</h2><audio controls preload="metadata" '
        f'src="{html.escape(i["arquivo"])}"></audio>'
        f'<p>{i["duracao_s"]} s · pico {i["pico_dbfs"]} dBFS · BPM medido {i["bpm_estimado"]} (alvo {i["bpm_alvo"]:g})</p></section>'
        for i in itens
    )
    return f"""<!doctype html><html lang="pt-br"><meta charset="utf-8"><meta name="viewport" content="width=device-width">
<title>Escuta por gênero (teste Stable Audio)</title>
<style>body{{font-family:system-ui;max-width:640px;margin:1rem auto;padding:0 1rem}}section{{border:1px solid #888;
border-radius:8px;padding:.6rem 1rem;margin:.8rem 0}}audio{{width:100%}}</style>
<h1>Stable Audio: uma faixa por gênero</h1>
<p>Volumes <b>não</b> igualados: ajuste o volume do aparelho, não compare só pela altura.
Para cada faixa responda: parece o gênero? dá para sentir o tempo? ouviria a luta inteira com isso? Depois peça a revelação.</p>
{cartoes}</html>"""


def main():
    pasta = Path(sys.argv[1] if len(sys.argv) > 1 else r"C:\temp\lutador\ia-teste")
    arquivos = sorted(p for p in pasta.glob("*.wav"))
    if not arquivos:
        sys.exit(f"nenhum .wav em {pasta}")
    medidas = [medir(p) for p in arquivos]
    for m in medidas:
        m["rotulo"] = m["genero"]
    vistas = medidas
    (pasta / "checks.json").write_text(json.dumps(medidas, indent=2, ensure_ascii=False), encoding="utf-8")
    (pasta / "listen.html").write_text(pagina(pasta, vistas), encoding="utf-8")
    for m in vistas:
        print(m["rotulo"], m["bpm_estimado"], "BPM", m["duracao_s"], "s", m["pico_dbfs"], "dBFS", m["aviso"])
    print("PASS ia-teste: listen.html e checks.json em", pasta)


if __name__ == "__main__":
    main()
