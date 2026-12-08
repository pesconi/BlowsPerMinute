"""Two listening excerpts for the art sheet (L.1, decision D2): the tone of the game's music, not final tracks.

    py -3 -X utf8 Tools/audio/trechos_ficha.py <output folder>

Writes, per excerpt, <Name>_Drums/Harmony/Lead/Strike.wav and <Name>_Chart.txt with the studio kit's song synthesis
(`synth.song`, beside this repository in ../studiokit, or STUDIOKIT_AUDIO), checks them from the bytes
(`sound_metrics.song_check`) and writes listen.html, the kit's listening page. Same input, same bytes.

Excerpt 1 is the first opponent (the rookie): 96 BPM, straight beat, strikes only on the beats. Excerpt 2 is the
boss's last part: faster, a growling bass, strikes on half beats and a held one. The chart kinds proposed for this game
(the chart's meaning is the game's): 0 parry (tap), 1 strike from above (swipe down), 2 and 3 strikes from the sides
(swipe away from them), 4 heavy strike (hold the guard).
"""
import os
import sys

KIT_AUDIO = os.environ.get("STUDIOKIT_AUDIO") or os.path.normpath(os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "studiokit", "com.jungledegree.studiokit", "Tools~", "audio"))
sys.path.insert(0, KIT_AUDIO)
import synth  # noqa: E402
import sound_metrics  # noqa: E402
from synth import phrase  # noqa: E402

FOUR = "x...x...x...x..."
OFF_HATS = "..x...x...x...x."
COUNT = "x...x...x...X..."

# E minor at 96 BPM: a bar is 2.5 s; 1 bar of count-in and 8 bars = 22.5 s. Heavy, patient, metal clanks on the backbeat.
ROOKIE = dict(
    tonic=28, bpm=96, prog=[0, 0, 3, 5],
    bass_kind="square", bass_cutoff=520.0, bass_gain=0.55, clank_pitch=430.0,
    arp_sound=synth.square_lead, arp_gain=0.07, stab_gain=0.2, pad_cutoff=1100.0,
    lead_sound=synth.square_lead, lead_base=24, lead_gain=0.18, echo=0.3,
    duck=0.5, duck_tau=0.12, room=0.16, drive=1.6,
    parts=[
        dict(name="Gongo e contagem", bars=1, pad_gain=0.28, hat=[OFF_HATS], count=[COUNT]),
        dict(name="Round 1", bars=8, kick=[FOUR], clap=["....x.......x..."], clank=["....X.......X..."],
             hat=[OFF_HATS, "..x...x...x.x.x."], bass=["0-..0-.07-..5-..", "0-..0-..3-..2-.."],
             arp=["0...1...2...1..."],
             lead=phrase([[], [], [(0, 7, 1.5), (1.5, 5, 0.5), (2, 3, 2)], [(0, 2, 3), (3, 3, 1)],
                          [], [], [(0, 7, 1), (1, 10, 1), (2, 7, 2)], [(0, 12, 4)]]),
             strike=["0.......0.......", "0...............", "2.......3.......", "0...0...........",
                     "0.......0.......", "3...............", "2.......0.......", "0...0...0......."]),
    ])

# A minor at 144 BPM: a bar is 5/3 s; 1 bar of count-in and 12 bars = 21.7 s. The boss's last part: growl, stabs, the
# lead up an octave, dense strikes on half beats and one held heavy strike.
BOSS = dict(
    tonic=33, bpm=144, prog=[0, 8, 3, 10],
    bass_kind="growl", wobble=6.0, bass_gain=0.5, clank_pitch=610.0,
    arp_sound=synth.square_lead, arp_gain=0.08, stab_gain=0.24, pad_cutoff=1500.0,
    lead_sound=synth.saw_lead, lead_base=24, lead_gain=0.2, echo=0.3,
    duck=0.55, duck_tau=0.08, room=0.12, drive=1.8,
    parts=[
        dict(name="Contagem", bars=1, pad_gain=0.22, hat=[OFF_HATS], count=[COUNT]),
        dict(name="Final do chefe", bars=12, kick=[FOUR, FOUR, FOUR, "x...x...x...x.x."], clap=["....x.......x..."],
             hat=["xxoxxxoxxxoxxxox"], clank=["......x.......x.", "......x...X...x."],
             bass=["0-.00-.07-.05-.3"], stab=["x.....x.....x..."], arp=["0.1.2.1.0.1.2.1."],
             lead=phrase([[(0, 12, 1.5), (1.5, 15, 0.5), (2, 12, 2)], [(0, 10, 1), (1, 8, 1), (2, 7, 2)],
                          [(0, 12, 1), (1, 15, 1), (2, 17, 1), (3, 15, 1)], [(0, 12, 4)]] * 3),
             strike=["0...0...1.1.....", "2.....3.....0...", "0.0.0...1...2...", "4-----..0...0...",
                     "3...0...0.0.0...", "2.2.3.3.0.......", "0...1...0...2...", "4-----..1...1...",
                     "0.0.0.0.2...3...", "1...0...1...0...", "2.3.2.3.0.......", "0...0...0...0..."]),
    ])

EXCERPTS = (
    ("Trecho1_Novato", ROOKIE, "Adversário 1 (o novato): 96 BPM, batida reta, golpes só nas batidas."),
    ("Trecho2_Chefe", BOSS, "Chefe, parte final: 144 BPM, baixo rosnado, golpes nas meias batidas e golpes pesados seguros."),
)
LAYER_LABELS = dict(Drums="Bateria", Harmony="Baixo e harmonia", Lead="Solo", Strike="Golpes (aviso e batida)")


def main(folder):
    os.makedirs(folder, exist_ok=True)
    songs, ok = [], True
    for k, (name, spec, about) in enumerate(EXCERPTS):
        made = synth.song(spec)
        synth.write_song(folder, name, made)
        check = sound_metrics.song_check(folder, name)
        ok = ok and check["ok"]
        bar = 4 * 60.0 / made["bpm"]
        _, ticks_per_beat, events = sound_metrics.read_chart(made["chart"])
        tick = 60.0 / made["bpm"] / ticks_per_beat
        songs.append(dict(
            id=f"t{k + 1}", name=name, seconds=check["seconds"],
            about=f"{about} {made['bars']} compassos, {len(events)} golpes na pauta.",
            parts=[(n, first * bar, (first + bars) * bar) for n, first, bars in made["parts"]],
            strikes=[t * tick for t, _, _ in events],
            layers=[(layer, LAYER_LABELS[layer], f"{name}_{layer}.wav") for layer in synth.SONG_LAYERS],
            check=(f"Medido nos bytes: {check['seconds']:.3f} s = {check['bars']} compassos exatos; "
                   f"{check['attacks']} ataques da camada de golpes, o pior a {check['worst_grid_ms']:.3f} ms da grade; "
                   f"{check['events']} golpes da pauta, o pior a {check['worst_event_ms']:.3f} ms do seu ataque.")))
        print(f"[trechos] {name}: {check['seconds']:.3f} s, ok={check['ok']}")
    sound_metrics.write_song_page(
        os.path.join(folder, "listen.html"), "Tom do som", "Tom do som: dois trechos",
        ["Ouça no celular, de preferência com fone. As quatro camadas tocam juntas; desmarque uma para ouvir sem ela. "
         "Os traços da faixa colorida são os golpes do adversário: cada um soa como um aviso meia batida antes e uma "
         "batida metálica em cima do tempo.",
         "O que decidir de ouvido: é este o tom do jogo (eletrônico, robô de metal, para 13+)? Dá para ouvir o aviso "
         "antes de cada golpe? O chefe soa mais rápido e mais perigoso que o novato?"],
        songs,
        "Feito por síntese própria (só matemática, sem amostras, sem IA): a mesma entrada dá os mesmos bytes. "
        "Trechos de tom para a ficha de arte; as faixas do jogo vêm depois, cada uma com a sua escuta.",
        search="Página de escuta de dois trechos de música eletrônica feitos por síntese para um jogo de ritmo de luta "
               "entre robôs: o primeiro adversário a 96 BPM e o chefe a 144 BPM. Toca as camadas juntas, liga e "
               "desliga cada uma e mostra num mapa os golpes da pauta.")
    return ok


if __name__ == "__main__":
    if len(sys.argv) != 2:
        raise SystemExit(__doc__)
    sys.exit(0 if main(sys.argv[1]) else 1)
