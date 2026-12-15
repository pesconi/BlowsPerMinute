"""Track 1 of the game (the first opponent, Rebite), the warm-up and the fight's effects (L.3).

    py -3 -X utf8 Tools/audio/faixa_rebite.py [listening folder]

Writes into Assets/BlowsPerMinute/Audio, with the studio kit's song synthesis (`synth.song`, ../studiokit or
STUDIOKIT_AUDIO):
- Faixa1_Rebite_Drums/Harmony/Lead/Strike.wav and Faixa1_Rebite_Song.json: the whole fight. The sounds, key and tempo are
  the approved excerpt's (Trecho1_Novato, decision D2: the same ROOKIE spec of trechos_ficha.py); its parts are the GDD's
  (3.2): count-in, entry, A (the excerpt's own eight bars of strikes), B, the pause (no strikes: lethargy or rest) and the
  final, then one bar to end on. Rebite strikes only on the beats (GDD 4.3): kinds 0 straight (tap), 2 from the player's
  left (swipe right), 3 from the right (swipe left).
- Aquecimento_Drums/Harmony/Lead/Strike.wav and Aquecimento_Song.json: the warm-up (GDD 9.4): one bar of count-in and six
  bars with the punching bag's thump on every beat (the calibration's sixteen beats start on the second bar).
- Efeito_<name>.wav: the fight's effects (parry, dodge, hit taken, counter, fury, gong, knockout, victory, defeat).
The JSON is what the game's Editor reads: the B1 chart (the same strike pattern made the strike layer), the parts with
their role, the layer files and their SHA-256 (the Editor refuses layers that are not these bytes). Every song passes
`sound_metrics.song_check`; same input, same bytes. With a listening folder, also writes the kit's listening page there
(listen.html with the WAV files): nobody in a session listens, the user does (rule 5).
"""
import hashlib
import json
import os
import shutil
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import trechos_ficha  # noqa: E402  (puts the kit's audio tools on the path)
import camada_furia  # noqa: E402
import synth  # noqa: E402
import sound_metrics  # noqa: E402
from synth import phrase  # noqa: E402

AUDIO = os.path.normpath(os.path.join(HERE, "..", "..", "Assets", "BlowsPerMinute", "Audio"))
FORMAT = "blowsperminute.song/2"
FOUR = trechos_ficha.FOUR
OFF_HATS = trechos_ficha.OFF_HATS
COUNT = trechos_ficha.COUNT
EFFECT_PEAK_DB = -4.0

# The approved excerpt: its sounds (Round 1) are the fight's part A.
ROOKIE = trechos_ficha.ROOKIE
ROUND = ROOKIE["parts"][1]
REST = "................"


def rehearsed(*phrases):
    """Decision D9: every phrase is shown first. Each pair of bars is a rehearsal bar (no strike: the robot lights its
    fists in the phrase's rhythm, one sound per kind) and the attack bar (the same phrase, for real)."""
    return [line for phrase in phrases for line in (REST, phrase)]


TRACK_PARTS = [
    dict(ROOKIE["parts"][0], role="count"),
    dict(name="Entrada", role="intro", bars=1, kick=[FOUR], hat=[OFF_HATS], bass=["0-..0-.07-..5-.."], pad_gain=0.2),
    dict(ROUND, name="A", role="fight", strike=rehearsed("0...0...0.......", "0...0...2.......", "0.......3...0...",
                                                         "2...0...0...3...")),
    dict(name="B", role="fight", bars=8, kick=[FOUR], clap=["....x.......x..."], clank=["....X.......X..."],
         hat=["..x...x...x.x.x.", "..x.x.x...x.x.x."], bass=["0-..0-.07-..5-..", "0-..0-..3-..2-.."],
         arp=["0...1...2...1...", "0.1.2.1.0.1.2.1."],
         lead=phrase([[(0, 7, 1), (1, 10, 1), (2, 7, 2)], [(0, 5, 2), (2, 3, 2)], [(0, 7, 1.5), (1.5, 5, 0.5), (2, 3, 2)],
                      [(0, 2, 3), (3, 3, 1)], [(0, 12, 2), (2, 10, 1), (3, 7, 1)], [(0, 7, 4)],
                      [(0, 7, 1), (1, 10, 1), (2, 12, 2)], [(0, 14, 2), (2, 12, 2)]]),
         strike=rehearsed("0...0...2...0...", "3...0...0...2...", "0...2...0...3...", "0...0...0...0...")),
    dict(name="Pausa", role="pause", bars=4, kick=["x.......x......."], hat=[OFF_HATS], bass=["0-------3-------"],
         pad_gain=0.3, clank=["............X..."]),
    dict(name="Final", role="fight", bars=8, kick=[FOUR, FOUR, FOUR, "x...x...x...x.x."], clap=["....x.......x..."],
         clank=["....X.......X...", "....X...X...X..."], hat=["xxoxxxoxxxoxxxox"],
         bass=["0-.00-.07-.05-.3", "0-.00-..3-.02-.."], stab=["x.....x.....x..."], arp=["0.1.2.1.0.1.2.1."],
         lead=phrase([[(0, 12, 1.5), (1.5, 10, 0.5), (2, 7, 2)], [(0, 10, 1), (1, 7, 1), (2, 5, 2)],
                      [(0, 7, 1), (1, 10, 1), (2, 12, 1), (3, 14, 1)], [(0, 12, 4)]] * 2),
         strike=rehearsed("2...0...3...0...", "0...0...2...3...", "3...2...0...0...", "0...3...0...2...")),
    dict(name="Fim", role="end", bars=1, pad_gain=0.28, hat=[OFF_HATS]),
]


def silent_warning(kind, seconds, tonic):
    """The warm-up's bag gives no warning: only its thump on the beat (a one-sample zero, which the gate keeps silent)."""
    return np.zeros(1)


def bag_thump(kind, tonic):
    """The punching bag: a soft low body and a slap of leather, no metal."""
    body = np.sin(synth.sweep_phase(120.0, 52.0, 0.18, 3.0)) * synth.env_ad(0.18, 0.001, 18.0)
    slap = synth.lowpass(synth.clap(800 + kind, 0.12), 2600.0)
    return synth.drive(synth.mix(body * 0.9, slap * 0.45), 1.5)


WARMUP_PARTS = [
    dict(ROOKIE["parts"][0], role="count"),
    dict(name="Aquecimento", role="warmup", bars=6, kick=[FOUR], hat=[OFF_HATS], bass=["0-......0-......"], pad_gain=0.18,
         strike=["0...0...0...0..."]),
]

SONGS = (
    ("Faixa1_Rebite", dict(ROOKIE, parts=TRACK_PARTS),
     "A luta inteira contra o Rebite: contagem, entrada, A (os oito compassos do trecho aprovado), B, pausa, final e fim."),
    ("Aquecimento", dict(ROOKIE, parts=WARMUP_PARTS, strike_warning=silent_warning, strike_impact=bag_thump),
     "O aquecimento da primeira abertura: um compasso de contagem e seis com a pancada do saco em toda batida."),
)


# ---- effects ----------------------------------------------------------------------------------------------------------
def gong(seconds=2.4, root=98.0):
    """An inharmonic bell: the ring's gong."""
    t = synth.t_axis(seconds)
    partials = ((1.0, 1.0, 1.6), (2.76, 0.55, 2.4), (5.4, 0.3, 3.6), (8.93, 0.18, 5.0), (1.5, 0.35, 2.0))
    tone = sum(g * np.sin(synth.TAU * root * r * t + r) * np.exp(-d * t) for r, g, d in partials)
    strike = synth.bandpass(synth.noise(seconds, 41), 300.0, 2400.0) * synth.env_ad(seconds, 0.001, 30.0)
    return synth.mix(tone, strike * 0.25)


def cheer(seconds, seed):
    """The crowd: a band of noise that swells and falls, with a shimmer of claps."""
    t = synth.t_axis(seconds)
    swell = np.sin(np.pi * np.clip(t / seconds, 0.0, 1.0)) ** 1.5
    roar = synth.bandpass(synth.noise(seconds, seed), 500.0, 3200.0) * swell
    claps = np.zeros(len(t))
    for k in range(14):
        synth.place(claps, synth.clap(seed + k, 0.12) * 0.5, 0.15 + k * seconds / 16.0)
    return synth.mix(roar * 0.7, claps * swell * 0.5)


def notes(sound, semitones, step, tonic=40):
    """A short motif: `sound(freq, seconds)` per semitone above the tonic, `step` seconds apart."""
    out = np.zeros(int((step * len(semitones) + 0.6) * synth.SR))
    for i, n in enumerate(semitones):
        synth.place(out, synth.fade(sound(synth.midi(tonic + n), step * 1.6)), i * step)
    return out


REHEARSAL_SOUNDS = (("EnsaioReto", 0), ("EnsaioCima", 1), ("EnsaioEsquerda", 2), ("EnsaioDireita", 3),
                    ("EnsaioBaixo", 4))


def rehearsal_cue(kind, tonic):
    """The rehearsal of a strike: the warning's ping note (so the ear ties the rehearsal to the attack), drier and
    softer, over a short dull knock of metal. No bell, no xylophone."""
    note = synth.midi(tonic + 48 + (0, 3, 7, 10, 5)[kind])
    seconds = 0.09
    ping = synth.lowpass(synth.square(synth.TAU * note * synth.t_axis(seconds), 3), 3200.0) * synth.env_ad(seconds, 0.001, 55.0)
    knock = synth.lowpass(synth.clank(synth.midi(tonic + 24 + 2 * kind), 0.08, 930 + kind, 60.0), 2400.0)
    return synth.mix(ping * 0.55, knock * 0.45)


def effects():
    tonic = ROOKIE["tonic"]
    cues = {name: rehearsal_cue(kind, tonic) for name, kind in REHEARSAL_SOUNDS}
    return cues | {
        "Aparada": synth.mix(synth.clank(synth.midi(tonic + 43), 0.22, 901, 26.0) * 0.8, synth.tick(902) * 0.6,
                             synth.zap(2400.0, 900.0, 0.08) * 0.25),
        "Esquiva": synth.bandpass(synth.noise(0.22, 903), 900.0, 5200.0)
                   * np.sin(np.pi * np.clip(synth.t_axis(0.22) / 0.22, 0, 1)) ** 2,
        "Golpe": synth.drive(synth.mix(synth.driven_kick(0.3, 120.0, 38.0), synth.crush(synth.noise(0.12, 904), 6)
                                       * synth.env_ad(0.12, 0.001, 30.0) * 0.5), 1.4),
        "Contra": synth.mix(synth.driven_kick(0.22, 230.0, 60.0, gain=2.0), synth.clap(905, 0.16) * 0.7,
                            synth.clank(synth.midi(tonic + 38), 0.14, 906, 34.0) * 0.4),
        "Furia": synth.mix(synth.driven_kick(0.16, 260.0, 80.0, gain=2.2), synth.clap(907, 0.12) * 0.6,
                           synth.zap(1800.0, 600.0, 0.06) * 0.3),
        "Gongo": gong(),
        "Nocaute": synth.mix(gong(2.8, 82.0), cheer(2.8, 910) * 0.8),
        "Vitoria": synth.mix(notes(synth.square_lead, [12, 19, 24, 31], 0.14), cheer(1.6, 920) * 0.5),
        "Derrota": notes(synth.square_lead, [12, 10, 7, 3], 0.2),
    }


def sha256(path):
    with open(path, "rb") as f:
        return hashlib.sha256(f.read()).hexdigest()


def write_song(name, spec, folder):
    made = synth.song(spec)
    synth.write_song(folder, name, made)
    fury = camada_furia.write(folder, name, spec, made) if camada_furia.has_pause(spec) else None
    made["fury"] = fury
    check = sound_metrics.song_check(folder, name)
    chart_path = os.path.join(folder, f"{name}_Chart.txt")
    with open(chart_path, encoding="ascii") as f:
        chart = f.read()
    os.remove(chart_path)  # the chart lives in the JSON, next to its parts
    roles = {p["name"]: p["role"] for p in spec["parts"]}
    layers = [f"{name}_{layer}.wav" for layer in synth.SONG_LAYERS] + ([fury] if fury else [])
    data = {
        "format": FORMAT, "name": name, "milliBpm": made["milli"], "beatsPerBar": 4, "chart": chart,
        "parts": [{"name": n, "role": roles[n], "firstBar": first, "bars": bars} for n, first, bars in made["parts"]],
        "rehearsals": [{"bar": first + i, "phraseBar": first + i + 1, "bars": 1}
                       for n, first, bars in made["parts"] if roles[n] == "fight" for i in range(0, bars, 2)],
        "layers": layers, "sha256": [sha256(os.path.join(folder, f)) for f in layers],
    }
    with open(os.path.join(folder, f"{name}_Song.json"), "w", encoding="utf-8", newline="\n") as f:
        f.write(json.dumps(data, indent=1) + "\n")
    return made, check


def page_entry(entry_id, name, about, made, check):
    """A song of `write_song` as an entry of the kit's listening page (its WAV layers beside the page)."""
    bar = 4 * 60.0 / made["bpm"]
    _, ticks_per_beat, events = sound_metrics.read_chart(made["chart"])
    tick = 60.0 / made["bpm"] / ticks_per_beat
    return dict(
        id=entry_id, name=name, seconds=check["seconds"], about=f"{about} {len(events)} golpes na pauta.",
        parts=[(n, first * bar, (first + bars) * bar) for n, first, bars in made["parts"]],
        strikes=[t * tick for t, _, _ in events],
        layers=[(layer, trechos_ficha.LAYER_LABELS[layer], f"{name}_{layer}.wav") for layer in synth.SONG_LAYERS]
        + ([(camada_furia.LAYER, camada_furia.LABEL, f"{name}_{camada_furia.LAYER}.wav")] if made.get("fury") else []),
        check=(f"Medido nos bytes: {check['seconds']:.3f} s = {check['bars']} compassos exatos; {check['attacks']} ataques "
               f"da camada de golpes, o pior a {check['worst_grid_ms']:.3f} ms da grade; {check['events']} golpes da "
               f"pauta, o pior a {check['worst_event_ms']:.3f} ms do seu ataque."))


def main(listen_folder):
    ok = True
    page = []
    for k, (name, spec, about) in enumerate(SONGS):
        made, check = write_song(name, spec, AUDIO)
        ok = ok and check["ok"]
        page.append(page_entry(f"s{k + 1}", name, about, made, check))

    made_effects = effects()
    gap = 0.5
    reel, parts, at = [], [], 0.0
    for name, sound in made_effects.items():
        sound = synth.normalize(synth.fade(synth.trim_tail(sound)), EFFECT_PEAK_DB)
        synth.write_wav(os.path.join(AUDIO, f"Efeito_{name}.wav"), sound)
        parts.append((name, at, at + len(sound) / synth.SR))
        reel.append(np.concatenate([sound, np.zeros(int(gap * synth.SR))]))
        at += len(sound) / synth.SR + gap
        print(f"[faixa] Efeito_{name}.wav: {len(sound) / synth.SR:.3f} s")

    if listen_folder:
        os.makedirs(listen_folder, exist_ok=True)
        for name, _, _ in SONGS:
            for layer in synth.SONG_LAYERS + (camada_furia.LAYER,):
                source = os.path.join(AUDIO, f"{name}_{layer}.wav")
                if os.path.exists(source):
                    shutil.copyfile(source, os.path.join(listen_folder, f"{name}_{layer}.wav"))
        synth.write_wav(os.path.join(listen_folder, "Efeitos.wav"), np.concatenate(reel))
        page.append(dict(id="ef", name="Efeitos da luta", seconds=at, about="Ensaio do reto, de cima, da esquerda e da direita; "
                         "aparada, esquiva, golpe levado, contra-ataque, fúria, gongo, nocaute, vitória e derrota, um depois do outro (toque no nome para pular).",
                         parts=parts, strikes=[], layers=[("Efeitos", "Efeitos", "Efeitos.wav")],
                         check="Cada efeito sai do mesmo código toda vez; nada de amostra nem de biblioteca."))
        sound_metrics.write_song_page(
            os.path.join(listen_folder, "listen.html"), "Faixa 1 e efeitos", "Faixa 1 (Rebite), aquecimento e efeitos",
            ["Ouça no celular, de preferência com fone. É a luta inteira contra o Rebite, feita com os sons e o andamento "
             "do primeiro trecho que você aprovou (o trecho virou a parte A). As camadas tocam juntas; desmarque uma "
             "para ouvir sem ela. Os traços no mapa são os golpes: aviso meia batida antes e a batida metálica no tempo.",
             "Novo: antes de cada frase de golpes vem um compasso de ensaio, sem golpe: o robô mostra a combinação "
             "com um som curto por tipo de golpe (na mesma nota do aviso), e no compasso seguinte ataca na mesma ordem. "
             "Os quatro sons de ensaio abrem a lista de efeitos.",
             "Novo (L.4j): a camada \"Fúria\" é a bateria da pausa dobrada (um som em toda meia batida). No jogo ela só soa quando o robô cansa e você soca à vontade; marque-a e escute a pausa (compassos 18 a 21, o trecho \"Pausa\" do mapa) para ver se enche sem atropelar.",
             "O que decidir de ouvido: dá para acompanhar a combinação pelo ensaio? a luta inteira tem o mesmo tom do trecho? A pausa soa calma o bastante? O "
             "aquecimento deixa claro onde tocar? Algum efeito soa infantil ou de biblioteca?"],
            page,
            "Feito por síntese própria (só matemática, sem amostras, sem IA): a mesma entrada dá os mesmos bytes.",
            search="Página de escuta da faixa 1 de um jogo de ritmo de luta entre robôs (96 BPM, 31 compassos), do "
                   "aquecimento e dos efeitos da luta, todos feitos por síntese.")
        print(f"[faixa] listening page: {os.path.join(listen_folder, 'listen.html')}")
    return ok


if __name__ == "__main__":
    if len(sys.argv) > 2:
        raise SystemExit(__doc__)
    sys.exit(0 if main(sys.argv[1] if len(sys.argv) == 2 else None) else 1)
