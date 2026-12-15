"""The four genre excerpts of the pilot (D13 C): boom bap rap, rock, Brazilian funk, dubstep. Each is ~30 s, written as notes.

Each function returns `dict(mix=<mono samples>, voice=<robot voice stem or None>, info=<what the checks need>)`.
`info` is the score as data (bpm, kick/snare times, bass notes), so the checks read the written music, not only the audio.
Everything is original: patterns and phrases are written here (rule 7); genre language (tempo, backbeat, 3+3+2, swing) is not.
"""
import numpy as np

import instrumentos as I
import synth
from synth import SR, place

V = {".": 0.0, "g": 0.35, "o": 0.55, "x": 0.75, "X": 1.0}
V.update({str(d): d / 9.0 for d in range(1, 10)})


def steps(pattern):
    """'X..x' -> [(step, velocity)]."""
    return [(i, V[c]) for i, c in enumerate(pattern) if c != "."]


class Score:
    def __init__(self, bpm, bars, swing=0.0, tail=1.6, jitter=0.0, seed=1):
        self.bpm, self.bars, self.swing, self.jitter = bpm, bars, swing, jitter
        self.step = 60.0 / bpm / 4.0
        self.length = bars * 16 * self.step
        self.n = int((self.length + tail) * SR)
        self.rng = np.random.default_rng(seed)
        self.buses = {}
        self.log = {}  # name -> list of seconds (for the checks)

    def when(self, bar, step):
        t = (bar * 16 + step) * self.step
        if int(step) % 2 == 1:
            t += self.swing * self.step  # swing: odd sixteenths late
        return t + (self.rng.normal(0.0, self.jitter) if self.jitter else 0.0)

    def bus(self, name):
        return self.buses.setdefault(name, np.zeros(self.n))

    def put(self, name, sample, bar, step, gain=1.0, log=None):
        t = self.when(bar, step)
        place(self.bus(name), sample, max(t, 0.0), gain)
        if log:
            self.log.setdefault(log, []).append(t)

    def pattern(self, name, make, pat, bar, gain=1.0, log=None):
        for s, v in steps(pat):
            self.put(name, make(v), bar, s, gain * (0.55 + 0.45 * v) if v < 1 else gain, log)

    def dur(self, steps_):
        return steps_ * self.step


def lvl(x, db):
    return x * 10 ** (db / 20.0)


def finish(sc, plan, voice=None, room=0.1):
    """plan: name -> (gain dB, room wet, highpass or None). Sums the buses, adds a room to the whole, masters."""
    total = np.zeros(sc.n)
    for name, bus in sc.buses.items():
        if name == "voice":
            continue
        db, wet, hp = plan[name]
        x = bus if hp is None else synth.highpass(bus, hp)
        if wet:
            x = synth.room(x, wet, 0.7, 5)[:sc.n]
        total += lvl(x, db)
    out = I.master(total)
    v = None
    if "voice" in sc.buses:
        db, wet, hp = plan["voice"]
        v = synth.room(sc.buses["voice"], wet, 0.6, 9)[:sc.n] if wet else sc.buses["voice"]
        v = lvl(synth.highpass(v, hp or 150.0), db)
    return out, v, total


def with_voice(mix_stem, voice_stem, total_pre, db=0.0):
    """The mix with the voice laid over it, mastered together (so the result never passes the same peak)."""
    return I.master(total_pre + lvl(voice_stem, db))


# =========================================================================================== rap, boom bap

def boom_bap():
    sc = Score(bpm=92, bars=12, swing=0.2, jitter=0.0035, seed=11)
    root = [38, 34, 43, 33]                       # D, Bb, G, A (bass roots, MIDI)
    chords = [[62, 65, 69, 72, 76], [58, 65, 69, 74], [67, 70, 74, 77, 81], [61, 64, 67, 70]]  # Dm9, Bbmaj7, Gm9, A7b9
    bass = [[(0, 0, 5), (6, 0, 2), (10, 3, 3), (14, 2, 2)], [(0, 0, 5), (6, 0, 2), (10, 4, 3), (14, 2, 2)],
            [(0, 0, 4), (6, 0, 2), (10, 3, 3), (14, 2, 2)], [(0, 0, 4), (6, 0, 2), (10, 4, 3), (14, 7, 2)]]
    melody = [[(2, 69, 3), (6, 72, 2), (8, 69, 4)], [(2, 70, 3), (6, 69, 2), (8, 65, 4)],
              [(2, 67, 3), (6, 70, 2), (8, 69, 2), (10, 67, 4)], [(0, 64, 2), (3, 65, 2), (6, 64, 2), (8, 61, 6)]]
    melody2 = [[(2, 72, 3), (6, 76, 2), (8, 74, 2), (10, 72, 4)], [(2, 74, 3), (6, 72, 2), (8, 70, 4)],
               [(2, 70, 3), (6, 74, 2), (8, 77, 2), (10, 74, 4)], [(0, 73, 2), (3, 76, 2), (6, 73, 2), (8, 69, 6)]]
    kick_a, kick_b = "X.....x...x.....", "X..g..x...x..g.."
    sn = "....X.......X..g"
    hat_a = "x.g.x.g.x.g.x.g."
    sections = {0: "intro", 2: "verse", 6: "hook", 10: "outro"}
    kk = I.kick("bb")
    voice_syl = {  # verse: a rhythm of syllables (no words), pitch near-monotone like spoken rap
        0: [(0, 1, "a"), (2, 1, "o"), (3, 1, "e"), (5, 2, "a"), (8, 1, "o"), (10, 1, "u"), (11, 1, "a"), (13, 2, "e")],
        1: [(0, 2, "o"), (3, 1, "a"), (4, 1, "e"), (6, 1, "i"), (8, 1, "a"), (9, 1, "o"), (11, 2, "u"), (14, 1, "a")],
    }
    hook_syl = [(0, 2, "o"), (3, 1, "e"), (8, 2, "a"), (11, 1, "o")]
    for bar in range(sc.bars):
        sec = [v for k, v in sections.items() if k <= bar][-1]
        c = bar % 4
        last = bar == 11
        # keys: comping on the swing, a long chord and two short ones
        if not last:
            for stp, ln, g in (((0, 6, 1.0), (7, 2, 0.6), (10, 4, 0.7)) if sec in ('intro', 'outro') else ((0, 2, 1.0), (3, 1, 0.7), (6, 2, 0.9), (10, 1, 0.6), (11, 3, 0.8))):
                if sec == "outro" and bar == 10 and stp == 10:
                    continue
                for n in chords[c]:
                    sc.put("keys", I.epiano(I.mtof(n), sc.dur(ln) + 0.4), bar, stp, 0.22 * g)
        else:
            for n in chords[0]:
                sc.put("keys", I.epiano(I.mtof(n), 3.2), bar, 0, 0.24)
        # bass from the second bar
        if bar >= 1 and not last:
            for stp, semi, ln in bass[c]:
                sc.put("bass", I.bass_guitar(I.mtof(root[c] + semi), sc.dur(ln)), bar, stp, 0.9, log="bass")
        # drums
        if sec == "intro":
            if bar == 1:
                sc.pattern("hat", lambda v: I.hat(v), hat_a, bar, 0.6)
                sc.put("kick", kk, bar, 0, 0.8, "kick")
                sc.put("snare", I.snare("bb"), bar, 12, 0.6, "snare")
        elif not last:
            thin = sec == "outro" and bar == 10
            sc.pattern("kick", lambda v: kk, kick_a if c % 2 == 0 else kick_b, bar, 0.95, "kick")
            sc.pattern("snare", lambda v: I.snare("bb"), sn, bar, 1.0, "snare")
            sc.pattern("hat", lambda v: I.hat(v, seed=bar), hat_a if not thin else "x...x...x...x...", bar, 0.7)
            if bar % 2 == 1:
                sc.put("hat", I.hat(0.8, True), bar, 14, 0.55)
        # fill at the end of the hook (bar 9): snare roll and a stop
        if bar == 9:
            for s, v in ((12, 0.5), (13, 0.6), (14, 0.8), (15, 1.0)):
                sc.put("snare", I.snare("bb"), bar, s, 0.7 * v)
        # melody: hook (twice, the second a step higher), a quiet echo of it in the outro
        if sec == "hook" and bar % 2 == 1:
            for k, stp in enumerate((12, 13, 14, 15)):
                sc.put("scratch", I.scratch(sc.dur(1) * 1.1, seed=bar * 4 + k, rate=6 + 2 * k), bar, stp, 0.8)
        if sec == "hook":
            m = melody if bar < 8 else melody2
            for stp, n, ln in m[c]:
                sc.put("lead", I.dark_bell(I.mtof(n), sc.dur(ln) + 0.5), bar, stp, 0.5, log="lead")
        # voice: the verse says a rhythm, the hook calls
        if sec == "verse" and bar >= 2:
            for stp, ln, vw in voice_syl[bar % 2] + [(s_ + 1, 1, "e") for s_, _, _ in voice_syl[bar % 2][::2]]:
                sc.put("voice", I.robot_syllable(118 + 6 * (stp % 3), sc.dur(ln) * 0.9, vw, glide=-1.0), bar, stp, 0.9)
        if sec == "hook" and bar % 2 == 0:
            for stp, ln, vw in hook_syl:
                sc.put("voice", I.robot_syllable(165 if stp < 6 else 140, sc.dur(ln) * 0.95, vw, glide=-2.0), bar, stp, 1.0)
    sc.put("lead", I.dark_bell(I.mtof(62), 3.0), 11, 0, 0.45)
    sc.bus("vinyl")
    sc.buses["vinyl"] = I.vinyl(sc.n / SR, 5) * 1.0
    plan = {"keys": (-4.0, 0.12, 120.0), "bass": (-1.0, 0.0, None), "kick": (2.0, 0.0, None),
            "snare": (1.0, 0.08, 120.0), "hat": (-11.0, 0.04, 300.0), "lead": (-5.0, 0.25, 200.0), "scratch": (-8.0, 0.05, 300.0),
            "vinyl": (-27.0, 0.0, None), "voice": (0.0, 0.12, 150.0)}
    mix, voice, pre = finish(sc, plan)
    return dict(mix=mix, voice=voice, pre=pre, plan=plan, sc=sc, genre="Rap boom bap", name="rap",
                info=dict(bpm=92, swing=sc.swing, kick=sc.log["kick"], snare=sc.log["snare"], bass=sc.log["bass"],
                          lead=sc.log["lead"], bars=12, backbeat=(4, 12), step=sc.step))


# =========================================================================================== rock

def rock():
    sc = Score(bpm=126, bars=16, swing=0.0, jitter=0.002, seed=21)
    E = 40  # E2
    riff_a = [(0, 0, 2, 1), (2, 0, 1, 1), (3, 0, 1, 1), (4, 0, 2, 1), (6, 3, 1, 0), (8, 0, 2, 1), (10, 0, 1, 1),
              (11, 0, 1, 1), (12, 5, 2, 0), (14, 3, 2, 0)]
    riff_b = [(0, 0, 2, 1), (2, 0, 1, 1), (3, 0, 1, 1), (4, 0, 2, 1), (6, 3, 1, 0), (8, 5, 2, 0), (10, 7, 2, 0),
              (12, 5, 2, 0), (14, 3, 1, 0), (15, 2, 1, 0)]
    chorus_roots = [E + 8, E + 15, E + 10, E]         # C5, G5, D5, E5 (power chords, MIDI roots)
    chorus_hits = [0, 3, 6, 8, 11, 14]
    lead_phrase = [[(0, 79, 4), (4, 76, 2), (6, 72, 2), (8, 76, 4), (12, 79, 4)],
                   [(0, 79, 3), (3, 81, 1), (4, 79, 2), (6, 74, 2), (8, 79, 8)],
                   [(0, 74, 4), (4, 79, 2), (6, 81, 2), (8, 79, 4), (12, 74, 4)],
                   [(0, 76, 8), (8, 83, 4), (12, 81, 2), (14, 79, 2)]]
    kk, sn = I.kick("rock"), I.snare("rock")
    sec_of = lambda b: "intro" if b < 2 else "verse" if b < 8 else "chorus" if b < 14 else "last"
    for bar in range(sc.bars):
        sec = sec_of(bar)
        riff = riff_a if bar % 2 == 0 else riff_b
        if sec in ("intro", "verse"):
            for stp, semi, ln, mute in riff:
                dur = sc.dur(ln) if mute else sc.dur(ln) + 0.35
                root = E + semi
                sc.put("gtr", I.power_chord(root, dur, bool(mute)), bar, stp, 0.9 if mute else 1.0, log="gtr")
                if sec == "verse":
                    sc.put("bass", I.bass_guitar(I.mtof(root - 12), dur + (0.05 if mute else 0.2)), bar, stp, 0.9, log="bass")
        elif sec == "chorus":
            c = (bar - 8) % 4
            ln = (bar - 8) // 4
            for stp in chorus_hits:
                sc.put("gtr", I.power_chord(chorus_roots[c], sc.dur(3 if stp in (0, 8) else 2), False), bar, stp,
                       1.0 if stp in (0, 8) else 0.8, log="gtr")
            sc.put("bass", I.bass_guitar(I.mtof(chorus_roots[c] - 12), sc.dur(7)), bar, 0, 0.95, log="bass")
            sc.put("bass", I.bass_guitar(I.mtof(chorus_roots[c] - 12), sc.dur(7)), bar, 8, 0.95, log="bass")
            if bar >= 10:  # a lead guitar line from the second pass of the chorus
                for stp, n, ln_ in lead_phrase[c]:
                    sc.put("lead", I.lead_guitar(I.mtof(n), sc.dur(ln_), bend_from=-1.5 if stp == 0 else 0.0), bar, stp,
                           0.5, log="lead")
        else:  # last: chorus hits on the bar, then everything stops on a hit
            if bar == 14:
                for stp in chorus_hits:
                    sc.put("gtr", I.power_chord(chorus_roots[3], sc.dur(3), False), bar, stp, 0.9, "gtr")
                sc.put("bass", I.bass_guitar(I.mtof(E - 12), sc.dur(15)), bar, 0, 0.95, "bass")
            else:
                sc.put("gtr", I.power_chord(E, 3.0, False), bar, 0, 1.0, "gtr")
                sc.put("bass", I.bass_guitar(I.mtof(E - 12), 3.0), bar, 0, 1.0, "bass")
        # drums
        if sec == "intro":
            if bar == 1:
                for s in (0, 8):
                    sc.put("hat", I.hat(0.6), bar, s)
                for s, f in ((12, 190.0), (13, 170.0), (14, 150.0), (15, 130.0)):
                    sc.put("tom", I.tom(f), bar, s, 0.8)
            else:
                sc.put("crash", I.crash(), bar, 0, 0.6)
        elif sec == "verse":
            if bar % 2 == 0:
                sc.put("crash", I.crash(), bar, 0, 0.45)
            sc.pattern("kick", lambda v: kk, "X.....x.x.x.....", bar, 1.0, "kick")
            sc.pattern("snare", lambda v: sn, "....X.......X...", bar, 1.0, "snare")
            sc.pattern("hat", lambda v: I.hat(v, seed=bar), "X.x.x.x.X.x.x.x.", bar, 0.8)
            if bar == 7:  # tom fill into the chorus
                for s, f in ((12, 210.0), (13, 190.0), (14, 160.0), (15, 130.0)):
                    sc.put("tom", I.tom(f), bar, s, 0.9)
        elif sec == "chorus":
            sc.put("crash", I.crash(), bar, 0, 0.8 if bar % 4 == 0 else 0.35)
            sc.pattern("kick", lambda v: kk, "X.x...x.X.x...x.", bar, 1.0, "kick")
            sc.pattern("snare", lambda v: sn, "....X.......X...", bar, 1.0, "snare")
            sc.pattern("ride", lambda v: I.ride(), "x.x.x.x.x.x.x.x.", bar, 0.6)
        elif bar == 14:
            sc.put("crash", I.crash(), bar, 0, 0.9)
            sc.pattern("kick", lambda v: kk, "X.x...x.X.x...x.", bar, 1.0, "kick")
            sc.pattern("snare", lambda v: sn, "....X.......XXXX", bar, 1.0, "snare")
            sc.pattern("ride", lambda v: I.ride(), "x.x.x.x.x.x.x.x.", bar, 0.6)
        else:
            sc.put("crash", I.crash(), bar, 0, 1.0)
            sc.put("kick", kk, bar, 0, 1.0, "kick")
            sc.put("snare", sn, bar, 0, 0.9)
    plan = {"gtr": (-4.5, 0.12, None), "bass": (-3.0, 0.0, None), "kick": (-1.0, 0.0, None), "snare": (1.5, 0.14, 150.0),
            "hat": (-9.0, 0.05, 400.0), "tom": (-3.0, 0.1, 80.0), "crash": (-11.0, 0.1, 600.0), "ride": (-12.0, 0.1, 600.0),
            "lead": (-8.0, 0.2, 200.0)}
    mix, _, _ = finish(sc, plan)
    return dict(mix=mix, voice=None, plan=plan, sc=sc, genre="Rock", name="rock",
                info=dict(bpm=126, swing=0.0, kick=sc.log["kick"], snare=sc.log.get("snare", []), bass=sc.log["bass"],
                          lead=sc.log.get("lead", []), bars=16, backbeat=(4, 12), step=sc.step))


# =========================================================================================== funk brasileiro

def funk():
    sc = Score(bpm=132, bars=16, swing=0.0, jitter=0.0015, seed=31)
    kick_p = "X..x..x.X..x..x."                    # 3+3+2, twice
    conga_hi, conga_lo = "..x..g.x..x..g.x", "...x..x...x..x.."
    agogo_p = "..x..x.x..x..x.x"
    clap_p = "....X.......X.g."
    root = 33  # A1
    b808 = [[(0, 0, 5, 0), (6, 0, 2, 0), (10, 3, 4, 0)], [(0, 0, 5, 0), (6, 0, 2, 0), (8, -2, 6, 3)]]
    ponto = [(0, 84, 1), (3, 81, 1), (6, 84, 1), (8, 79, 1), (11, 81, 1), (14, 79, 1)]
    voice_calls = {0: [(0, 1, "o", 1.0), (2, 1, "e", 1.0), (6, 1, "o", 1.0), (8, 2, "a", 1.0), (12, 1, "e", 1.0)],
                   1: [(0, 1, "e", 1.0), (3, 1, "o", 1.0), (6, 2, "a", 1.0), (11, 1, "o", 1.0), (14, 1, "e", 1.0)]}
    kk = I.kick("funk")
    cl = synth.clap(41, 0.2)
    for bar in range(sc.bars):
        intro, lap1, lap2 = bar < 2, 2 <= bar < 6, 6 <= bar < 10
        brk, fin, end = 10 <= bar < 12, 12 <= bar < 15, bar == 15
        halfstop = bar == 5                       # the "paradinha": the second half of the bar goes quiet
        for s, v in steps(agogo_p):
            sc.put("perc", I.agogo(1180.0 if s % 2 else 880.0), bar, s, 0.55 * (0.5 + v * 0.5))
        for s, v in steps(conga_hi):
            if not (halfstop and s >= 8):
                sc.put("perc", I.conga(330.0), bar, s, 0.8 * v)
        for s, v in steps(conga_lo):
            if not (halfstop and s >= 8):
                sc.put("perc", I.conga(210.0), bar, s, 0.9 * v)
        hats = "gxgxgxgxgxgxgxgx"
        for s, v in steps(hats):
            if not (halfstop and s >= 8):
                sc.put("hat", I.hat(v, seed=s), bar, s, 0.6)
        if not intro and not brk and not end:
            for s, v in steps(kick_p):
                if not (halfstop and s >= 8):
                    sc.put("kick", kk, bar, s, 0.9 * (0.6 + 0.4 * v), "kick")
            for s, v in steps(clap_p):
                if not (halfstop and s >= 8):
                    sc.put("clap", cl, bar, s, 0.8 * v, "snare")
            for stp, semi, ln, gl in b808[bar % 2]:
                if halfstop and stp >= 8:
                    continue
                f = I.mtof(root + semi)
                sc.put("b808", I.eight_oh_eight(f, sc.dur(ln), glide_from=f * 1.5 if gl else None, decay=2.0, gain=3.5),
                       bar, stp, 0.9, "bass")
        # synth "point" and calls
        if not brk:
            for stp, n, ln in ponto:
                if bar >= 2 or stp in (0, 8):
                    if not (halfstop and stp >= 8):
                        sc.put("ponto", I.pointed(I.mtof(n), sc.dur(ln) + 0.06), bar, stp, 0.5, "lead")
        else:
            for s, v in steps("x.x.x.x.x.x.x.x."):
                sc.put("hat", I.hat(0.7, True, s), bar, s, 0.5)
            if bar == 11:
                sc.put("riser", I.riser(sc.dur(16), 400.0, 9000.0), bar, 0, 0.7)
        if lap2 or fin:
            for stp, ln, vw, g in voice_calls[bar % 2]:
                sc.put("voice", I.robot_syllable(300 if stp < 8 else 250, sc.dur(ln) * 0.9, vw, glide=3.0), bar, stp, 1.0)
                if stp in (0, 8):
                    sc.put("voice", I.robot_syllable(150, sc.dur(2) * 0.9, "o", glide=-2.0), bar, stp + 2, 0.9)
        if bar == 12:
            sc.put("crash", I.crash(), bar, 0, 0.6)
        if bar == 10:
            sc.put("crash", I.crash(), bar, 0, 0.5)
        if 2 <= bar < 15 and not brk:
            hook = [(0, 69, 2), (3, 72, 1), (4, 76, 3), (8, 74, 2), (11, 72, 1), (12, 69, 3)] if bar % 2 == 0 else \
                   [(0, 67, 2), (3, 71, 1), (4, 74, 3), (8, 72, 2), (11, 69, 1), (12, 64, 3)]
            for stp, n, ln in hook:
                if not (halfstop and stp >= 8):
                    sc.put("melody", I.epiano(I.mtof(n), sc.dur(ln) + 0.2), bar, stp, 0.45, "lead")
        if end:
            sc.put("kick", kk, bar, 0, 1.0, "kick")
            sc.put("b808", I.eight_oh_eight(I.mtof(root), 3.0, decay=1.2, gain=2.8), bar, 0, 1.0, "bass")
            sc.put("crash", I.crash(), bar, 0, 0.9)
            sc.put("ponto", I.pointed(I.mtof(84), 0.4), bar, 0, 0.55, "lead")
    plan = {"perc": (-7.0, 0.06, 150.0), "hat": (-12.0, 0.04, 500.0), "kick": (-1.0, 0.0, None), "clap": (-1.0, 0.1, 300.0),
            "b808": (-0.5, 0.0, None), "ponto": (-13.0, 0.12, 400.0), "melody": (-8.0, 0.15, 200.0), "crash": (-13.0, 0.1, 600.0),
            "riser": (-12.0, 0.1, 300.0), "voice": (0.0, 0.1, 200.0)}
    mix, voice, pre = finish(sc, plan)
    return dict(mix=mix, voice=voice, pre=pre, plan=plan, sc=sc, genre="Funk brasileiro", name="funk",
                info=dict(bpm=132, swing=0.0, kick=sc.log["kick"], snare=sc.log["snare"], bass=sc.log["bass"],
                          lead=sc.log["lead"], bars=16, backbeat=(4, 12), step=sc.step))


# =========================================================================================== dubstep

def dubstep():
    sc = Score(bpm=140, bars=18, swing=0.0, jitter=0.0, seed=41)
    A1 = 33
    drop_roots = [0, 0, 3, -2]                  # A, A, C, G (relative to A1)
    bpmhz = sc.bpm / 60.0
    drop1 = [
        [(0, 0, 6, 1), (6, 0, 2, 4), (8, 0, 4, 2), (12, 0, 4, 3)],
        [(0, 0, 3, 3), (4, 0, 4, 2), (8, 0, 6, 1), (14, 0, 2, 4)],
        [(0, 0, 8, 2), (8, 0, 4, 4), (12, 0, 4, 3)],
        [(0, 0, 4, 1.5), (4, 0, 4, 2), (8, 0, 2, 4), (10, 0, 2, 4), (12, 0, 4, 6)]]
    drop2 = [
        [(0, 0, 4, 4), (4, 0, 4, 3), (8, 0, 4, 4), (12, 0, 4, 6)],
        [(0, 0, 2, 4), (2, 0, 2, 4), (4, 0, 4, 2), (8, 0, 8, 1)],
        [(0, 0, 8, 3), (8, 0, 2, 4), (10, 0, 2, 4), (12, 0, 4, 2)],
        [(0, 0, 6, 2), (6, 0, 2, 4), (8, 0, 6, 1), (14, 0, 2, 6)]]
    arp = [57, 60, 64, 67, 64, 60, 64, 60]       # Am7 arpeggio (A3 C4 E4 G4)
    mel = [(0, 76, 4), (4, 72, 4), (8, 76, 2), (10, 79, 6), (16, 77, 4), (20, 76, 4), (24, 72, 8)]  # two bars, E5 C5 ... G5
    kk, sn = I.kick("dub"), I.snare("dub")
    section = lambda b: ("intro" if b < 2 else "build" if b < 4 else "drop1" if b < 8 else "break" if b < 10
                         else "build2" if b < 12 else "drop2" if b < 16 else "outro")
    kicks = []
    for bar in range(sc.bars):
        sec = section(bar)
        c = bar % 4
        if sec in ("intro", "break"):
            ch = [57, 60, 64, 67] if bar % 2 == 0 else [53, 57, 60, 64]
            sc.put("pad", I.pad_chord(ch, sc.dur(16)), bar, 0, 0.55)
            for i in range(8):
                sc.put("arp", I.dark_bell(I.mtof(arp[i] + (12 if bar % 2 else 0)), 0.5), bar, i * 2, 0.35)
            sc.pattern("hat", lambda v: I.hat(v, seed=bar), "x.......x......." if sec == "intro" else "........x.......", bar, 0.5)
            if sec == "break":
                for stp, n, ln in (mel[:4] if bar % 2 == 0 else mel[4:]):
                    sc.put("lead", I.pointed(I.mtof(n - 12), sc.dur(ln) + 0.1, 0.6), bar, stp % 16, 0.25, log="lead")
                    sc.put("lead", I.dark_bell(I.mtof(n), sc.dur(ln) + 0.4), bar, stp % 16, 0.5, log="lead")
        elif sec in ("build", "build2"):
            first = bar % 2 == 0
            ch = [57, 60, 64, 67]
            sc.put("pad", I.pad_chord(ch, sc.dur(16 if first else 12), cutoff=900 + 600 * (not first)), bar, 0, 0.5)
            sc.put("riser", I.riser(sc.dur(16 if first else 12)), bar, 0, 0.8)
            if first:
                sc.put("kick", kk, bar, 0, 0.9, "kick")
                for s in (8, 12):
                    sc.put("snare", sn, bar, s, 0.6)
            else:
                pos = [0, 2, 4, 6, 8, 9, 10, 11]            # the roll speeds up, then the last beat is empty
                for k, s in enumerate(pos):
                    sc.put("snare", sn, bar, s, 0.45 + 0.5 * k / len(pos))
                    if k < 6:
                        sc.put("kick", kk, bar, s, 0.5, None)
        else:
            drop = drop1 if sec == "drop1" else drop2
            first_drop_bar = bar in (4, 12)
            if first_drop_bar:
                sc.put("impact", I.sub(I.mtof(A1 - 12 + 12), 1.6, 1.3), bar, 0, 0.8)
                sc.put("crash", I.crash(), bar, 0, 0.9)
            for stp, semi, ln, rate in drop[c]:
                f = I.mtof(A1 + drop_roots[c] + semi + 12)
                dur = sc.dur(ln)
                vow = (350.0, 900.0, 700.0, 2300.0) if sec == "drop1" else (300.0, 1100.0, 900.0, 2700.0)
                sc.put("growl", I.growl(f, dur, rate * bpmhz, vow, fm=2.6 if sec == "drop1" else 3.6, q=7.0, seed=bar), bar, stp, 0.9, "bass")
            sc.put("sub", I.sub(I.mtof(A1 + drop_roots[c]), sc.dur(16) - 0.03, 0.9), bar, 0, 0.9)
            if sec == "drop2" or bar >= 6:
                for stp, semi, ln, rate in drop[c][::2]:
                    f = I.mtof(A1 + drop_roots[c] + 24)
                    sc.put("screech", I.growl(f, sc.dur(ln), rate * 2 * bpmhz, (600.0, 2400.0, 1800.0, 3800.0), fm=4.0, q=9.0, seed=bar + 3),
                           bar, stp, 0.7)
            sc.pattern("kick", lambda v: kk, "X.........x....." if sec == "drop1" else "X.....x...x.....", bar, 1.0, "kick")
            sc.put("snare", sn, bar, 8, 1.0, "snare")
            sc.pattern("hat", lambda v: I.hat(v, seed=bar), "x.x.x.x.x.x.x.x." if sec == "drop1" else "xgxgxgxgxgxgxgxg", bar, 0.5)
            if sec == "drop2":
                sc.put("hat", I.hat(0.9, True), bar, 14, 0.6)
            if c == 3:
                for s, f in ((12, 220.0), (13, 190.0), (14, 160.0), (15, 130.0)):
                    sc.put("tom", I.tom(f), bar, s, 0.6)
        if sec == "outro":
            sc.put("pad", I.pad_chord([57, 60, 64, 67], sc.dur(16) if bar == 16 else 3.0), bar, 0, 0.6)
            if bar == 16:
                for i in range(8):
                    sc.put("arp", I.dark_bell(I.mtof(arp[i]), 0.5), bar, i * 2, 0.3)
                sc.put("kick", kk, bar, 0, 0.8, "kick")
            else:
                sc.put("sub", I.sub(I.mtof(A1), 3.0, 0.9), bar, 0, 0.9)
                sc.put("crash", I.crash(), bar, 0, 0.7)
    kicks = sc.log.get("kick", [])
    # the pad and the arpeggio duck under the kick in the drops' vicinity
    sc.buses["pad"] = I.sidechain(sc.buses["pad"], kicks, depth=0.55, tau=0.1)
    plan = {"pad": (-9.0, 0.2, 150.0), "arp": (-11.0, 0.25, 250.0), "hat": (-12.0, 0.04, 500.0), "lead": (-9.0, 0.2, 250.0),
            "riser": (-14.0, 0.15, 250.0), "kick": (-1.0, 0.0, None), "snare": (1.0, 0.12, 150.0),
            "growl": (-2.0, 0.04, 70.0), "sub": (-8.0, 0.0, None), "screech": (-9.0, 0.06, 400.0), "impact": (-3.0, 0.0, None),
            "crash": (-12.0, 0.1, 600.0), "tom": (-6.0, 0.1, 80.0)}
    mix, _, _ = finish(sc, plan)
    return dict(mix=mix, voice=None, plan=plan, sc=sc, genre="Dubstep", name="dubstep",
                info=dict(bpm=140, swing=0.0, kick=sc.log["kick"], snare=sc.log["snare"], bass=sc.log["bass"],
                          lead=sc.log.get("lead", []), bars=18, backbeat=(8,), step=sc.step))
