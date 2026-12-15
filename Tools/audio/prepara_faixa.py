"""Prepares a recorded (AI-made) track for a fight: cut, level, chart and a listening page (M.1; nothing enters the game).

    py -3 -X utf8 Tools/audio/prepara_faixa.py build <sheet.json> [--source-dir DIR] [--out DIR]
    py -3 -X utf8 Tools/audio/prepara_faixa.py measure <track.wav> <bpm> [backbeat steps, e.g. 4,12]
    py -3 -X utf8 Tools/audio/prepara_faixa.py serve <folder> [--port 8765]     (127.0.0.1 only; Ctrl+C stops it)
    py -3 -X utf8 -m unittest discover -s Tools/audio -p "test_*.py"

`build` reads a track sheet (Tools/audio/fichas/*.json: the source WAV with its SHA-256, the declared tempo, the parts, the
strike phrases, the levels) and, in one run, from the same grid:
1. refuses the track if the declared tempo, the first beat, the grid error per quarter or the backbeat phase do not fit
   (faixa_medidas.py); the source file is only read, never written;
2. cuts it at its first beat into whole bars, behind the count-in bar; shapes the pause (filter and gain) and the ending
   (a fade over the last bar); lowers the music at every strike so the warning is heard;
3. levels it (equal RMS between tracks, peak headroom for the Vorbis the engine will make and for the strike and fury
   layers) and writes the game layers (Music, Strike, Fury: mono, same length, whole bars) and the JSON `song/2` the game
   reads, with the chart made from the same strike phrases that make the strike layer (`synth.song`, the studio kit's);
4. checks the result from its bytes (layers, whole bars, strikes on the grid, strike audible over the music at 1-4 kHz,
   peak) and writes a listening page with the music in stereo, the game's mono mix, a click on every beat to check the
   grid by ear, and the strike and fury layers. Nobody in a session listens: the user does (rule 5).
Same input, same bytes.
"""
import argparse
import functools
import hashlib
import http.server
import json
import os
import re
import shutil
import socketserver
import sys

import numpy as np
from scipy import signal

HERE = os.path.dirname(os.path.abspath(__file__))
KIT_AUDIO = os.environ.get("STUDIOKIT_AUDIO") or os.path.normpath(os.path.join(
    HERE, "..", "..", "..", "studiokit", "com.jungledegree.studiokit", "Tools~", "audio"))
sys.path.insert(0, KIT_AUDIO)
sys.path.insert(0, HERE)
import synth  # noqa: E402
import sound_metrics  # noqa: E402
import faixa_medidas as medidas  # noqa: E402
from impactos import IMPACTS  # noqa: E402

FORMAT = "blowsperminute.song/2"
DEFAULT_SOURCE_DIR = r"C:\temp\lutador\ia-teste"
DEFAULT_OUT = r"C:\temp\lutador\faixas"
ROLES = ("count", "intro", "fight", "pause", "end")
REST = "." * 16
STRIKE_ALPHABET = "012345.-"  # 5 is the Malandro's feint
XFADE_MS = 20.0  # the equal-power crossfade at each splice of the music
STRIKE_BAND = (1000.0, 4000.0)
MARGIN_WINDOW_S = 0.06
# Allowed range of every level and check a sheet can set (dB unless said): a typo cannot make a track painfully loud.
RANGES = {
    "levels": dict(targetRmsDbfs=(-40, -6), musicPeakDbfs=(-20, -1), mixPeakDbfs=(-12, -1), strikePeakDbfs=(-30, -2),
                   clickPeakDbfs=(-40, -3), furyLevel=(0, 1.5)),
    "checks": dict(maxBpmError=(0, 1), maxQuarterMedianMs=(0, 50), maxOffsetMs=(0, 50), minStrikeMarginDb=(-60, 30),
                   buriedBelowDb=(-6, 12), hitFloorDb=(-12, 12)),
    "duck": dict(depth=(0, 0.95), tauS=(0.005, 1)),
    "pause": dict(gainDb=(-60, 0), lowpassHz=(100, 20000), rampMs=(0, 1000)),
}
DENSE_BARS = (25, 30)  # the song's densest bars (0 is the count-in): their strike margins are always reported
PORT = 8765
# Page layers that start muted (a click on the grid and the mono mix: the stereo music is what was approved by ear).
MUTED_LAYERS = ("Clique", "Music")


class SheetError(ValueError):
    """The track sheet is wrong: nothing is cut."""


# ---- the track sheet --------------------------------------------------------------------------------------------------
def _number(value, name, low, high):
    if isinstance(value, bool) or not isinstance(value, (int, float)) or not low <= value <= high:
        raise SheetError(f"{name}: a number from {low} to {high} is required (got {value!r})")
    return float(value)


def _rows(rows, name, alphabet):
    if not isinstance(rows, list) or not rows:
        raise SheetError(f"{name}: a list of 16-step rows is required")
    for row in rows:
        if not isinstance(row, str) or len(row) != 16 or any(c not in alphabet for c in row):
            raise SheetError(f"{name}: row {row!r} is not 16 steps of {alphabet!r}")


def rehearsed(phrases):
    """Decision D9: each phrase is shown first, a bar with no strike, then attacked in the bar after it."""
    return [row for phrase in phrases for row in (REST, phrase)]


def validate_sheet(sheet):
    """Checks a track sheet (an untrusted JSON file) and returns it with the defaults filled in."""
    if not isinstance(sheet, dict):
        raise SheetError("the sheet is not a JSON object")
    if not isinstance(sheet.get("name"), str) or not re.fullmatch(r"[A-Za-z][A-Za-z0-9_]{0,40}", sheet["name"]):
        raise SheetError("name: letters, digits and underscore, starting with a letter")
    source = sheet.get("source")
    if not isinstance(source, dict) or not isinstance(source.get("file"), str) or os.path.basename(source["file"]) != source["file"] \
            or not source["file"].lower().endswith(".wav"):
        raise SheetError("source.file: a WAV file name, without a folder")
    if not isinstance(source.get("sha256"), str) or not re.fullmatch(r"[0-9a-f]{64}", source["sha256"]):
        raise SheetError("source.sha256: 64 lowercase hex digits")
    bpm = _number(sheet.get("bpm"), "bpm", 30, 300)
    if abs(bpm * 1000 - round(bpm * 1000)) > 1e-6:
        raise SheetError("bpm: at most three decimals")
    steps = sheet.get("backbeatSteps")
    if not isinstance(steps, list) or not steps or any(isinstance(s, bool) or not isinstance(s, int) or not 0 <= s < 16 for s in steps):
        raise SheetError("backbeatSteps: a list of steps 0-15")
    _number(sheet.get("tonic"), "tonic", 12, 60)
    parts = sheet.get("parts")
    if not isinstance(parts, list) or len(parts) < 3:
        raise SheetError("parts: at least a count-in, a fight part and an ending")
    for i, p in enumerate(parts):
        if not isinstance(p, dict) or not isinstance(p.get("name"), str) or not p["name"] or p.get("role") not in ROLES:
            raise SheetError(f"parts[{i}]: a name and a role of {ROLES}")
        _number(p.get("bars"), f"parts[{i}].bars", 1, 64)
        if p["bars"] != int(p["bars"]):
            raise SheetError(f"parts[{i}].bars: a whole number")
        if "count" in p:
            _rows(p["count"], f"parts[{i}].count", "xX.")
        if "strike" in p and "phrases" in p:
            raise SheetError(f"parts[{i}]: `strike` and `phrases` are alternatives")
        if "strike" in p:
            _rows(p["strike"], f"parts[{i}].strike", STRIKE_ALPHABET)
        if "phrases" in p:
            _rows(p["phrases"], f"parts[{i}].phrases", STRIKE_ALPHABET)
    if parts[0]["role"] != "count" or parts[0]["bars"] != 1 or any(p["role"] == "count" for p in parts[1:]):
        raise SheetError("the first part is the one-bar count-in, and the only one")
    if parts[-1]["role"] != "end" or any(p["role"] == "end" for p in parts[:-1]):
        raise SheetError("the last part is the ending, and the only one")
    if not any(p["role"] == "fight" and ("strike" in p or "phrases" in p) for p in parts):
        raise SheetError("a fight part with strikes is required")
    out = dict(sheet)
    out["impact"] = sheet.get("impact", "default")
    if out["impact"] not in IMPACTS:
        raise SheetError(f"impact: one of {sorted(IMPACTS)}")
    out["genre"] = sheet.get("genre", "música")
    if not isinstance(out["genre"], str) or not 0 < len(out["genre"]) <= 40:
        raise SheetError("genre: a short text")
    out["measureFromBar"] = int(_number(sheet.get("measureFromBar", 0), "measureFromBar", 0, 200))
    music_bars = int(sum(p["bars"] for p in parts)) - 1
    out["music"] = sheet.get("music", [[0, music_bars]])
    segments = out["music"]
    if not isinstance(segments, list) or not segments or any(
            not isinstance(g, list) or len(g) != 2 or any(isinstance(v, bool) or not isinstance(v, int) for v in g)
            or g[0] < 0 or g[1] < 1 for g in segments):
        raise SheetError("music: a list of [first source bar, bars] segments")
    if sum(g[1] for g in segments) != music_bars:
        raise SheetError(f"music: the segments add up to {sum(g[1] for g in segments)} bars; the parts need {music_bars}")
    out["offsetAdjustMs"] = _number(sheet.get("offsetAdjustMs", 0), "offsetAdjustMs", -20, 20)
    out["endFadeBars"] = _number(sheet.get("endFadeBars", 1), "endFadeBars", 0, 4)
    for key, defaults in (("pause", dict(gainDb=-9.0, lowpassHz=900.0, rampMs=120.0)),
                          ("duck", dict(depth=0.45, tauS=0.09)),
                          ("levels", dict(targetRmsDbfs=-18.0, musicPeakDbfs=-4.5, mixPeakDbfs=-4.0, strikePeakDbfs=-6.0,
                                          clickPeakDbfs=-12.0, furyLevel=0.8)),
                          ("checks", dict(maxBpmError=0.05, maxQuarterMedianMs=10.0, maxOffsetMs=15.0,
                                          minStrikeMarginDb=3.0, buriedBelowDb=0.0, hitFloorDb=-6.0))):
        merged = dict(defaults, **(sheet.get(key) or {}))
        if set(merged) != set(defaults):
            raise SheetError(f"{key}: unknown keys {sorted(set(merged) - set(defaults))}")
        out[key] = {k: _number(v, f"{key}.{k}", *RANGES[key][k]) for k, v in merged.items()}
    return out


def expand_parts(sheet):
    """The parts with their strike rows (phrases become rehearsal + attack bar pairs)."""
    parts = []
    for p in sheet["parts"]:
        q = dict(name=p["name"], role=p["role"], bars=int(p["bars"]))
        if "count" in p:
            q["count"] = p["count"]
        if "phrases" in p:
            q["strike"] = rehearsed(p["phrases"])
        elif "strike" in p:
            q["strike"] = p["strike"]
        parts.append(q)
    return parts


# ---- building ---------------------------------------------------------------------------------------------------------
def part_samples(parts, milli):
    """(part, first sample, end sample) of every part, each boundary rounded once from its exact time."""
    out, first = [], 0
    for p in parts:
        out.append((p, synth.song_sample(first * 4.0, milli), synth.song_sample((first + p["bars"]) * 4.0, milli)))
        first += p["bars"]
    return out


def cut_music(source, rate, offset_ms, start, total):
    """The source from its first beat, laid from sample `start` to `total` (silence before): (total, channels)."""
    shift = int(round(offset_ms * rate / 1000.0))
    length = total - start
    out = np.zeros((total, source.shape[1]))
    if shift >= 0:
        if shift + length > len(source):
            raise SheetError(f"the source has {len(source)} samples; the cut needs {shift + length}")
        out[start:] = source[shift:shift + length]
    else:  # the first beat comes before sample 0: the music starts that much later
        if length + shift > len(source):
            raise SheetError("the source is too short for the cut")
        out[start - shift:] = source[:length + shift]
    return out


def cut_segments(source, rate, offset_ms, milli, start, total, segments):
    """The music as `segments` ([first source bar, bars], bars counted from the source's first beat), laid back to back
    from sample `start`. Each splice is an equal-power crossfade of XFADE_MS centred on the bar line, both sides playing
    the source in its own time (the bars are whole, so the beat does not move)."""
    shift = int(round(offset_ms * rate / 1000.0))
    out = np.zeros((total, source.shape[1]))
    half = int(round(XFADE_MS * rate / 2000.0))

    def piece(first_sample, length):  # source from sample `first_sample` (grid origin), zeros outside the file
        a = shift + first_sample
        got = np.zeros((length, source.shape[1]))
        lo, hi = max(a, 0), min(a + length, len(source))
        if hi > lo:
            got[lo - a:hi - a] = source[lo:hi]
        return got

    dest = 0  # music bars already laid
    for k, (first, bars) in enumerate(segments):
        src_a = synth.song_sample(first * 4.0, milli)
        src_b = synth.song_sample((first + bars) * 4.0, milli)
        at = start + synth.song_sample(dest * 4.0, milli)
        length = src_b - src_a
        if shift + src_b > len(source) or shift + src_a < 0:
            raise SheetError(f"the source has {len(source)} samples; segment {first}+{bars} needs {shift + src_b}")
        if at + length > total:
            raise SheetError("the segments are longer than the song")
        out[at:at + length] = piece(src_a, length)
        if k:  # splice with the segment before it: its own continuation fades out, this one's lead-in fades in
            prev_first, prev_bars = segments[k - 1]
            prev_end = synth.song_sample((prev_first + prev_bars) * 4.0, milli)
            tail = piece(prev_end - half, 2 * half)
            head = piece(src_a - half, 2 * half)
            t = np.linspace(0.0, np.pi / 2, 2 * half)[:, None]
            out[at - half:at + half] = tail * np.cos(t) + head * np.sin(t)
        dest += bars
    return out


def raised(length, rising):
    ramp = 0.5 - 0.5 * np.cos(np.linspace(0.0, np.pi, max(length, 2)))
    return ramp if rising else ramp[::-1]


def shape_pause(music, rate, spans, pause):
    """The pause emptied: the music filtered and lowered inside each (first, end) span, easing in the last `rampMs` before it
    and back out in the last `rampMs` of it, so the part after it starts at full level on its downbeat."""
    if not spans:
        return music
    sos = signal.butter(4, pause["lowpassHz"], btype="low", fs=rate, output="sos")
    quiet = signal.sosfiltfilt(sos, music, axis=0) * 10 ** (pause["gainDb"] / 20.0)
    wet = np.zeros(len(music))
    ramp = int(round(pause["rampMs"] * rate / 1000.0))
    for first, end in spans:
        wet[first:end] = 1.0
        if ramp:
            r = min(ramp, first, end - first)
            wet[first - r:first] = raised(r, True)
            wet[end - r:end] = np.minimum(wet[end - r:end], raised(r, False))
    return music * (1.0 - wet[:, None]) + quiet * wet[:, None]


def fade_ending(music, bars, ending_first, ending_end):
    """A smooth fade to silence over the last `bars` bars of the ending part (a recording that does not end by itself)."""
    if bars <= 0:
        return music
    length = min(int(round((ending_end - ending_first) * bars)), ending_end - ending_first)
    out = music.copy()
    out[ending_end - length:ending_end] *= np.cos(np.linspace(0.0, np.pi / 2, length))[:, None] ** 2
    return out


def pause_mask(total, spans, rate, tail_ms=30.0):
    """1 inside each pause, 0 elsewhere; the last hit's ring is faded out over `tail_ms` past the pause's end."""
    mask = np.zeros(total)
    tail = int(tail_ms * rate / 1000.0)
    for first, end in spans:
        mask[first:end] = 1.0
        n = min(tail, total - end)
        mask[end:end + n] = np.linspace(1.0, 0.0, n)
    return mask


def script_layers(sheet, parts, milli, total):
    """The strike layer (count-in clicks, warnings and hits) and the chart, from `synth.song`; the fury layer: the pause's
    drums doubled (every half beat), silent elsewhere. Both in the studio kit's own sounds, at this track's tempo."""
    base = dict(tonic=int(sheet["tonic"]), bpm=sheet["bpm"], prog=[0], duck=0.0, room=0.0)
    strike_parts = [dict(name=p["name"], bars=p["bars"], strike=p.get("strike"), count=p.get("count")) for p in parts]
    impact = IMPACTS[sheet.get("impact", "default")]
    made = synth.song(dict(base, parts=strike_parts, **({"strike_impact": impact} if impact else {})))
    fury_parts = [dict(name=p["name"], bars=p["bars"], strike=p.get("strike"),
                       **(dict(kick=["..x...x...x...x."], hat=["xxxxxxxxxxxxxxxx"], clap=["....x.......x..."],
                               clank=["x.x.x.x.x.x.x.x."]) if p["role"] == "pause" else {})) for p in parts]
    fury = synth.song(dict(base, drive=1.6, parts=fury_parts))["layers"]["Drums"]  # the pause has no strikes: no impact here
    if len(made["layers"]["Strike"]) != total or len(fury) != total:
        raise SheetError("the script layers do not have the song's length")
    return made, fury


def event_times(chart, milli, warn_lead=2):
    """Seconds of every chart event's hit and of its warning (the kit's default: `warn_lead` ticks before)."""
    _, ticks_per_beat, events = sound_metrics.read_chart(chart)
    tick = 60.0 * 1000.0 / milli / ticks_per_beat
    return [t * tick for t, _, _ in events], [(t - warn_lead) * tick for t, _, _ in events]


def scaled_to(x, target_db, reference=None):
    reference = x if reference is None else reference
    return x * 10 ** (target_db / 20.0) / max(float(np.max(np.abs(reference))), 1e-12)


def click_layer(total, milli, bars, tonic, peak_db):
    """A short ping on every beat, the bar's first one an octave up, on the exact grid samples."""
    out = np.zeros(total + synth.SR)
    for beat in range(bars * 4):
        sound = synth.count_click(beat % 4 == 0, tonic)
        i = synth.song_sample(float(beat), milli)
        out[i:i + len(sound)] += sound
    return scaled_to(out[:total], peak_db)


def build_track(source, rate, sheet, offset_ms):
    """The tracks's layers from the source samples (frames, channels) at the offset the measurement found. Pure: no files."""
    if rate != synth.SR:
        raise SheetError(f"the source is {rate} Hz; the game's audio is {synth.SR} Hz")
    parts = expand_parts(sheet)
    milli = synth.milli_bpm(sheet["bpm"])
    bars = sum(p["bars"] for p in parts)
    total = synth.song_sample(bars * 4.0, milli)
    spans = part_samples(parts, milli)
    if "music" in sheet and sheet["music"] != [[0, bars - 1]]:
        music = cut_segments(source, rate, offset_ms, milli, spans[1][1], total, sheet["music"])
    else:
        music = cut_music(source, rate, offset_ms, spans[1][1], total)
    fade_in = int(0.002 * rate)  # 2 ms: the cut starts inside the source's signal, never on a step
    music[spans[1][1]:spans[1][1] + fade_in] *= np.linspace(0.0, 1.0, fade_in)[:, None]
    music = shape_pause(music, rate, [(a, b) for p, a, b in spans if p["role"] == "pause"], sheet["pause"])
    music = fade_ending(music, sheet["endFadeBars"], spans[-1][1], spans[-1][2])
    made, fury = script_layers(sheet, parts, milli, total)
    hits, warnings = event_times(made["chart"], milli)
    fury = fury * pause_mask(total, [(a, b) for p, a, b in spans if p["role"] == "pause"], rate)
    music = music * synth.duck_line(total, sorted(hits + warnings), sheet["duck"]["depth"], sheet["duck"]["tauS"])[:, None]

    lv = sheet["levels"]
    body = slice(spans[1][1], total)  # the music's own bars, not the count-in
    gain = 10 ** ((lv["targetRmsDbfs"] - medidas.rms_db(medidas.mono(music)[body])) / 20.0)
    limited = medidas.peak_db(music) + 20 * np.log10(gain) > lv["musicPeakDbfs"]
    if limited:
        gain = 10 ** ((lv["musicPeakDbfs"] - medidas.peak_db(music)) / 20.0)
    music = music * gain
    music_mono = medidas.mono(music)
    strike = scaled_to(made["layers"]["Strike"], lv["strikePeakDbfs"])
    fury = fury * (lv["furyLevel"] * float(np.max(np.abs(music_mono))) / max(float(np.max(np.abs(fury))), 1e-12))
    mix_peak = float(np.max(np.abs(music_mono + strike + fury)))
    final = min(1.0, 10 ** (lv["mixPeakDbfs"] / 20.0) / max(mix_peak, 1e-12))
    return dict(parts=parts, spans=spans, milli=milli, bars=bars, total=total, chart=made["chart"], hits=hits,
                warnings=warnings, music_stereo=music * final, music=music_mono * final, strike=strike * final,
                fury=fury * final, click=click_layer(total, milli, bars, int(sheet["tonic"]), lv["clickPeakDbfs"]),
                level_limited_by_peak=bool(limited), final_gain_db=float(20 * np.log10(final)))


# ---- checks -----------------------------------------------------------------------------------------------------------
def check(name, ok, detail, warn=False):
    return dict(name=name, ok=bool(ok), detail=detail, warn=bool(warn))


def from_bar(samples, rate, sheet):
    """The source from the sheet's `measureFromBar` (a whole bar at the declared tempo): a recording with a free intro is
    measured where its grid is. The phase is the same, bars being whole."""
    first = synth.song_sample(sheet["measureFromBar"] * 4.0, synth.milli_bpm(sheet["bpm"]))
    return samples[first:]


def source_checks(m, sheet):
    c = sheet["checks"]
    quarters = ", ".join(f"{q['median_ms']:.1f}" for q in m["quarters"])
    return [
        check("tempo", abs(m["bpm_error"]) <= c["maxBpmError"] and not m["bpm_at_edge"],
              f"measured {m['bpm']:.4f} BPM against {sheet['bpm']} declared (error {m['bpm_error']:+.4f}, limit {c['maxBpmError']})"),
        check("first beat", abs(m["offset_ms"]) <= c["maxOffsetMs"],
              f"the grid sits {m['offset_ms']:+.2f} ms from sample 0 (limit {c['maxOffsetMs']} ms); the cut starts there"),
        check("grid error per quarter", all(q["median_ms"] <= c["maxQuarterMedianMs"] for q in m["quarters"]),
              f"median error per quarter {quarters} ms (limit {c['maxQuarterMedianMs']} ms)"),
        check("backbeat phase", m["backbeat_ok"],
              f"backbeat steps {sheet['backbeatSteps']}: strength {m['backbeat_score']:.2f} against {m['backbeat_other']:.2f} "
              "for the best other rotation"),
    ]


def strike_margin(music, strike, rate, times):
    """Per event time: dB of the strike layer over the music at 1-4 kHz in the 60 ms that follow it."""
    ms = medidas.band_energy(music, rate, STRIKE_BAND)
    ss = medidas.band_energy(strike, rate, STRIKE_BAND)
    n = int(MARGIN_WINDOW_S * rate)
    margins = []
    for t in times:
        i = int(round(t * rate))
        margins.append(10 * np.log10(max(ss[i:i + n].mean(), 1e-18)) - 10 * np.log10(max(ms[i:i + n].mean(), 1e-18)))
    return np.array(margins)


def dense_check(built, hit_margin, warn_margin, cue_margin):
    """Always-on report of the densest bars (DENSE_BARS): per bar, the weakest hit, warning and best cue. Informational."""
    bar_s = built["total"] / built["bars"] / synth.SR
    bars = np.floor(np.array(built["hits"]) / bar_s).astype(int)
    rows = []
    for b in range(DENSE_BARS[0], DENSE_BARS[1] + 1):
        here = bars == b
        if here.any():
            rows.append(f"bar {b}: hit {hit_margin[here].min():+.1f}, warning {warn_margin[here].min():+.1f}, best cue {cue_margin[here].min():+.1f}")
    return check(f"dense bars {DENSE_BARS[0]}-{DENSE_BARS[1]} (weakest per bar, dB)", True, "; ".join(rows) or "no strikes in these bars")


def layer_checks(built, sheet, rate):
    """Checks on what was built (the arrays that are written; `check_files` repeats the length and grid ones on the bytes)."""
    lv, c = sheet["levels"], sheet["checks"]
    layers = dict(Music=built["music"], Strike=built["strike"], Fury=built["fury"])
    lengths = {k: len(v) for k, v in layers.items()}
    mix_peak = medidas.peak_db(built["music"] + built["strike"] + built["fury"])
    hit_margin = strike_margin(built["music"], built["strike"], rate, built["hits"])
    warn_margin = strike_margin(built["music"], built["strike"], rate, [w for w in built["warnings"]])
    cue_margin = np.maximum(hit_margin, warn_margin)  # the player has two cues per event: the warning and the hit
    worst = float(min(hit_margin.min(), warn_margin.min()))
    rms = medidas.rms_db(built["music"][built["spans"][1][1]:])
    return [
        check("layers", len(set(lengths.values())) == 1 and next(iter(lengths.values())) == built["total"],
              f"lengths {lengths}; the song is {built['total']} samples = {built['bars']} bars"),
        check("peak", mix_peak <= lv["mixPeakDbfs"] + 0.05 and medidas.peak_db(built["music_stereo"]) <= lv["mixPeakDbfs"] + 0.05,
              f"all layers summed peak {mix_peak:.2f} dBFS (limit {lv['mixPeakDbfs']}), stereo music {medidas.peak_db(built['music_stereo']):.2f}"),
        check("strike never buried, 1-4 kHz", cue_margin.min() >= c["buriedBelowDb"] and hit_margin.min() >= c["hitFloorDb"],
              f"hits {hit_margin.min():+.1f} to {hit_margin.max():+.1f} dB, warnings {warn_margin.min():+.1f} to {warn_margin.max():+.1f} dB "
              f"over the music; fails if an event's best cue (warning or hit) is under {c['buriedBelowDb']:+.1f} dB "
              f"(worst {cue_margin.min():+.1f}) or a hit under {c['hitFloorDb']:+.1f} dB (worst {hit_margin.min():+.1f})"),
        dense_check(built, hit_margin, warn_margin, cue_margin),
        check("strike margin", worst >= c["minStrikeMarginDb"],
              f"{int(np.sum(hit_margin < c['minStrikeMarginDb']))} hits and {int(np.sum(warn_margin < c['minStrikeMarginDb']))} "
              f"warnings under {c['minStrikeMarginDb']:+.1f} dB: listen to them (the densest bars)", warn=True),
        check("level", abs(rms - lv["targetRmsDbfs"]) <= 1.5,
              f"music RMS {rms:.2f} dBFS in the mix (target {lv['targetRmsDbfs']} +-1.5; final gain {built['final_gain_db']:+.2f} dB"
              + ("; held back by the music's peak" if built["level_limited_by_peak"] else "") + ")", warn=True),
        check("start of the music", abs(built["music"][built["spans"][1][1]]) < 10 ** (-50 / 20.0),
              f"first music sample {medidas.db(abs(built['music'][built['spans'][1][1]])):.1f} dBFS (a 2 ms fade-in keeps the cut from clicking)"),
    ]


def check_files(folder, name, expected_bars):
    """The kit's own check on the written bytes: same rate and length, whole bars, strikes on the grid (< 1 ms), every
    chart event on an attack."""
    result = sound_metrics.song_check(folder, name)
    return [check("kit song_check (bytes)", result["ok"] and result["bars"] == expected_bars,
                  f"{result['seconds']:.3f} s = {result['bars']} bars, {result['attacks']} attacks, worst off grid "
                  f"{result['worst_grid_ms']:.3f} ms, worst event to attack {result['worst_event_ms']:.3f} ms"
                  + "".join(f"; {i}" for i in result["issues"]))]


def report(checks):
    lines = []
    for c in checks:
        lines.append(f"  {'PASS' if c['ok'] else ('WARN' if c['warn'] else 'FAIL')}  {c['name']}: {c['detail']}")
    return "\n".join(lines)


def failed(checks):
    return [c for c in checks if not c["ok"] and not c["warn"]]


# ---- files ------------------------------------------------------------------------------------------------------------
def refuse_to_touch(source_path, outputs):
    """The source must never be an output (the originals stay as generated)."""
    real = os.path.normcase(os.path.realpath(source_path))
    for path in outputs:
        if os.path.normcase(os.path.realpath(path)) == real:
            raise SheetError(f"{path} is the source file")
    if os.path.normcase(os.path.realpath(os.path.dirname(outputs[0]))) == os.path.normcase(os.path.realpath(os.path.dirname(source_path))):
        raise SheetError("the output folder is the source folder")


def write_song(folder, sheet, built, rate):
    """Game layers (mono 16-bit), chart check, `<name>_Song.json`. Returns the layer file names."""
    name = sheet["name"]
    os.makedirs(folder, exist_ok=True)
    files = []
    for layer, key in (("Music", "music"), ("Strike", "strike"), ("Fury", "fury")):
        file = f"{name}_{layer}.wav"
        medidas.write_wav(os.path.join(folder, file), built[key], rate)
        files.append(file)
    chart_path = os.path.join(folder, f"{name}_Chart.txt")
    with open(chart_path, "w", encoding="ascii", newline="\n") as f:
        f.write(built["chart"])
    return files, chart_path


def song_json(sheet, built, files, folder):
    roles = {p["name"]: p["role"] for p in built["parts"]}
    layout, first = [], 0
    for p in built["parts"]:
        layout.append((p["name"], first, p["bars"]))
        first += p["bars"]
    return {
        "format": FORMAT, "name": sheet["name"], "milliBpm": built["milli"], "beatsPerBar": 4, "chart": built["chart"],
        "parts": [{"name": n, "role": roles[n], "firstBar": f, "bars": b} for n, f, b in layout],
        "rehearsals": [{"bar": f + i, "phraseBar": f + i + 1, "bars": 1} for n, f, b in layout if roles[n] == "fight"
                       for i in range(0, b, 2)],
        "layers": files, "sha256": [medidas.sha256_file(os.path.join(folder, f)) for f in files],
    }


STYLE_NOTE = "Música: feita no Stable Audio (IA), cortada e nivelada por Tools/audio/prepara_faixa.py; golpes, contagem, Fúria e clique por síntese própria."


def listening_page(folder, sheet, built, rate, seconds_check):
    """Copies the layers and the page-only extras (stereo music, click) into `folder` and writes the kit's page."""
    name = sheet["name"]
    os.makedirs(folder, exist_ok=True)
    medidas.write_wav(os.path.join(folder, f"{name}_Estereo.wav"), built["music_stereo"], rate)
    medidas.write_wav(os.path.join(folder, f"{name}_Clique.wav"), built["click"], rate)
    for layer, key in (("Music", "music"), ("Strike", "strike"), ("Fury", "fury")):
        medidas.write_wav(os.path.join(folder, f"{name}_{layer}.wav"), built[key], rate)
    bar = 4 * 60.0 / sheet["bpm"]
    first, spans = 0, []
    for p in built["parts"]:
        spans.append((p["name"], first * bar, (first + p["bars"]) * bar))
        first += p["bars"]
    _, per_beat, events = sound_metrics.read_chart(built["chart"])
    tick = bar / 16
    entry = dict(
        id="s1", name=f"{name}: {sheet['genre']} a {sheet['bpm']:g} BPM, a luta inteira", seconds=built["total"] / rate,
        about=f"{built['bars']} compassos ({built['bars'] - 1} da música mais o de contagem), {len(events)} golpes na pauta. "
              "Música em estéreo e mono (o jogo toca mono), golpes e Fúria por síntese própria.",
        parts=spans, strikes=[t * tick for t, _, _ in events],
        layers=[("Estereo", "Música (estéreo, a que você aprovou)", f"{name}_Estereo.wav"),
                ("Music", "Música (mono, como no jogo)", f"{name}_Music.wav"),
                ("Strike", "Golpes e contagem", f"{name}_Strike.wav"),
                ("Fury", "Fúria (bateria dobrada na pausa)", f"{name}_Fury.wav"),
                ("Clique", "Clique sobre cada tempo (grade)", f"{name}_Clique.wav")],
        check=seconds_check)
    path = os.path.join(folder, "listen.html")
    sound_metrics.write_song_page(
        path, f"Escuta: {name}", f"Escuta: {name}",
        ["Página privada, só no seu PC. Ouça de preferência com fone. Cada botão liga ou desliga uma camada; toque no mapa ou "
         "no nome de uma parte para pular. O primeiro compasso é a contagem, que o jogo põe antes da música.",
         "<b>1. A grade.</b> Ligue \"Clique sobre cada tempo\" (começa desligado) e desligue os golpes e a Fúria. O clique mais agudo "
         "é o tempo 1 de cada compasso. Ele cai junto com o bumbo e a caixa da música, do começo ao fim? Ouça o começo, o meio e os "
         "últimos compassos. Se o clique estiver adiantado ou atrasado, diga quanto (em ms, mais ou menos) e para que lado.",
         "<b>2. Os golpes.</b> Desligue o clique e ligue \"Golpes e contagem\". O aviso (meia batida antes) e a batida metálica "
         "aparecem por cima da música, inclusive nos últimos compassos, onde ela é mais densa? Antes de cada frase vem um "
         "compasso de ensaio sem golpe.",
         "<b>3. A Fúria.</b> Ligue \"Fúria\" e vá à parte \"Pausa\": a bateria dobrada soa como parte desta música ou como outra "
         "faixa colada? A pausa está calma e vazia o bastante para ela entrar? E as emendas: o final some de forma natural?",
         "Decida: a grade, os golpes e a Fúria estão bons? Se a Fúria \"não é da mesma música\", o plano B é gerar a faixa em multipista."],
        [entry], STYLE_NOTE, search=f"Página privada de escuta de uma faixa de {sheet['genre']} para um jogo de ritmo de luta entre robôs.")
    with open(path, encoding="utf-8") as f:
        page = f.read()
    start_on = "s.layers.forEach(l => on[l.name] = true);"
    if start_on not in page:
        raise RuntimeError("the kit's page script changed: cannot start the click and the mono mix muted")
    page = page.replace(start_on, f"s.layers.forEach(l => on[l.name] = !{json.dumps(list(MUTED_LAYERS))}.includes(l.name));")
    for muted in MUTED_LAYERS:
        page = page.replace(f"<button aria-pressed='true' data-l='{muted}'>", f"<button aria-pressed='false' data-l='{muted}'>")
    page = add_volume_sliders(page, sheet)
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write(page)
    return path


SLIDERS = (("Strike", "Golpes e contagem", "strikePeakDbfs"), ("Clique", "Clique de conferência", "clickPeakDbfs"))


def add_volume_sliders(page, sheet):
    """Two live volume sliders (strikes, click) in dB against the level this build wrote, and a button that shows the chosen
    values as sheet levels (it copies them when the browser allows). The sliders only trim the page's own gain nodes."""
    hooks = (("const gains = {}, on = {};", "const gains = {}, on = {}; window.BPM_GAINS = gains; window.BPM_ON = on;"),
             ("gains[l.name].gain.value = on[l.name] ? 1 : 0;", "gains[l.name].gain.value = (on[l.name] ? 1 : 0) * (window.BPM_TRIM[l.name] || 1);"),
             ("if (gains[n]) gains[n].gain.value = on[n] ? 1 : 0; });", "if (gains[n]) gains[n].gain.value = (on[n] ? 1 : 0) * (window.BPM_TRIM[n] || 1); });"))
    for old, new in hooks:
        if page.count(old) != 1:
            raise RuntimeError("the kit's page script changed: cannot add the volume sliders")
        page = page.replace(old, new)
    levels = {layer: sheet["levels"][key] for layer, _, key in SLIDERS}
    rows = "".join(
        f"<label>{label}: <input type='range' min='-24' max='12' step='0.5' value='0' data-layer='{layer}' style='width:60%;vertical-align:middle'> "
        f"<b id='v{layer}'>0 dB</b></label><br>" for layer, label, _ in SLIDERS)
    block = (f"<div id='bpm-mix' style='margin:1em 0;padding:.8em;border:1px solid #888;border-radius:8px'>"
             f"<b>Volume ao vivo</b> (0 dB = o nível desta versão; muda na hora, tocando ou parado)<br>{rows}"
             "<button id='bpmShow' style='margin-top:.6em;padding:.5em 1em'>Mostrar o valor escolhido</button> "
             "<span id='bpmOut' style='font-family:monospace'></span></div>"
             "<script>(function(){const base=" + json.dumps(levels) + ",names=" + json.dumps({k: v for k, _, v in SLIDERS}) + ";"
             "window.BPM_TRIM={};"
             "const db=v=>(v>0?'+':'')+v+' dB';"
             "document.querySelectorAll('#bpm-mix input').forEach(i=>i.oninput=()=>{const l=i.dataset.layer,d=+i.value;"
             "window.BPM_TRIM[l]=Math.pow(10,d/20);document.getElementById('v'+l).textContent=db(d);"
             "const g=window.BPM_GAINS&&window.BPM_GAINS[l];if(g)g.gain.value=((window.BPM_ON&&window.BPM_ON[l])?1:0)*window.BPM_TRIM[l];});"
             "document.getElementById('bpmShow').onclick=()=>{const t=[...document.querySelectorAll('#bpm-mix input')].map(i=>{"
             "const l=i.dataset.layer,d=+i.value;return names[l]+': '+(base[l]+d).toFixed(1)+' (golpes/clique '+db(d)+' sobre esta versão)';}).join(' | ');"
             "document.getElementById('bpmOut').textContent=t;"
             "if(navigator.clipboard)navigator.clipboard.writeText(t).catch(()=>{});};})();</script>")
    marker = "<canvas"
    i = page.find(marker)
    if i < 0:
        raise RuntimeError("the kit's page changed: no canvas to put the sliders before")
    return page[:i] + block + page[i:]


def serve(folder, port=PORT):
    """Serves `folder` on 127.0.0.1 only, until Ctrl+C. Returns the server (not started) so a test can drive it."""
    handler = functools.partial(http.server.SimpleHTTPRequestHandler, directory=folder)

    class Server(socketserver.ThreadingTCPServer):
        allow_reuse_address = True
        daemon_threads = True

    return Server(("127.0.0.1", port), handler)


# ---- commands ---------------------------------------------------------------------------------------------------------
def build(sheet_path, source_dir, out_root):
    with open(sheet_path, encoding="utf-8") as f:
        sheet = validate_sheet(json.load(f))
    name = sheet["name"]
    source_path = os.path.join(source_dir, sheet["source"]["file"])
    folder = os.path.join(out_root, name)
    refuse_to_touch(source_path, [os.path.join(folder, f"{name}_Music.wav"), os.path.join(folder, "escuta", f"{name}_Estereo.wav")])
    before = medidas.sha256_file(source_path)
    if before != sheet["source"]["sha256"]:
        raise SheetError(f"{source_path}: SHA-256 {before} is not the sheet's {sheet['source']['sha256']}")
    print(f"[prepara] {name}: source {sheet['source']['file']} sha256 ok")
    samples, rate = medidas.read_wav(source_path)
    try:
        m = medidas.measure_track(from_bar(samples, rate, sheet), rate, sheet["bpm"], sheet["backbeatSteps"])
    except ValueError as e:  # no grid at all near the declared tempo, or a track too short to measure
        print(f"  FAIL  grid: {e}\n[prepara] FAIL: the track does not fit its sheet; nothing was cut")
        return 1
    pc, mode, corr = medidas.estimate_key(samples, rate)
    checks = source_checks(m, sheet)
    checks.append(check("key (hint for the strike sounds)", True,
                        f"measured {medidas.NOTE_NAMES[pc]} {mode} (correlation {corr:.2f}); the sheet's tonic is "
                        f"{medidas.NOTE_NAMES[int(sheet['tonic']) % 12]}", warn=True))
    print(report(checks))
    if failed(checks):
        print(f"[prepara] FAIL: the track does not fit its sheet; nothing was cut")
        return 1
    offset = m["offset_ms"] + sheet["offsetAdjustMs"]
    print(f"[prepara] cut starts {offset:+.2f} ms into the source (measured {m['offset_ms']:+.2f}, adjust {sheet['offsetAdjustMs']:+.2f})")
    built = build_track(samples, rate, sheet, offset)
    checks = layer_checks(built, sheet, rate)
    files, chart_path = write_song(folder, sheet, built, rate)
    checks += check_files(folder, name, built["bars"])
    os.remove(chart_path)  # the chart lives in the JSON, next to its parts
    song = song_json(sheet, built, files, folder)
    with open(os.path.join(folder, f"{name}_Song.json"), "w", encoding="utf-8", newline="\n") as f:
        f.write(json.dumps(song, indent=1) + "\n")
    print(report(checks))
    after = medidas.sha256_file(source_path)
    checks.append(check("source untouched", after == before, f"SHA-256 {after[:16]}... before and after"))
    print(report(checks[-1:]))
    origin = dict(source=dict(sheet["source"], seconds=m["seconds"], peakDbfs=m["peak_db"], rmsDbfs=m["rms_db"],
                              clippedSamples=m["clipped_samples"]),
                  measured=dict(bpm=m["bpm"], offsetMs=m["offset_ms"], quarterMedianMs=[q["median_ms"] for q in m["quarters"]]),
                  applied=dict(offsetMs=offset, finalGainDb=built["final_gain_db"]),
                  derived={f: medidas.sha256_file(os.path.join(folder, f)) for f in files},
                  checks=[dict(name=c["name"], ok=c["ok"], warn=c["warn"], detail=c["detail"]) for c in checks])
    with open(os.path.join(folder, f"{name}_Origem.json"), "w", encoding="utf-8", newline="\n") as f:
        f.write(json.dumps(origin, indent=1) + "\n")
    page = listening_page(os.path.join(folder, "escuta"), sheet, built, rate,
                          "Medido nos bytes: " + "; ".join(f"{c['name']}: {'ok' if c['ok'] else 'FALHOU'}" for c in checks) + ".")
    print(f"[prepara] listening page: {page}")
    bad = failed(checks)
    print(f"[prepara] {'FAIL' if bad else 'PASS'} {name}")
    return 1 if bad else 0


def measure_command(path, bpm, steps):
    samples, rate = medidas.read_wav(path)
    m = medidas.measure_track(samples, rate, bpm, steps)
    print(f"{os.path.basename(path)}: {m['seconds']:.3f} s, peak {m['peak_db']:.2f} dBFS, RMS {m['rms_db']:.2f} dBFS, "
          f"{m['clipped_samples']} samples at full scale")
    print(f"  tempo {m['bpm']:.4f} BPM ({m['bpm_error']:+.4f} from {bpm}); the grid sits {m['offset_ms']:+.2f} ms from sample 0")
    print("  median error per quarter (ms): " + ", ".join(f"{q['median_ms']:.1f}" for q in m["quarters"]))
    print(f"  backbeat on {steps}: {'fits' if m['backbeat_ok'] else 'does not fit'} ({m['backbeat_score']:.2f} against {m['backbeat_other']:.2f})")
    pc, mode, corr = medidas.estimate_key(samples, rate)
    print(f"  key {medidas.NOTE_NAMES[pc]} {mode} (correlation {corr:.2f})")
    return 0


def main(argv):
    parser = argparse.ArgumentParser(description="Prepares a recorded track for a fight (M.1).")
    sub = parser.add_subparsers(dest="command", required=True)
    b = sub.add_parser("build")
    b.add_argument("sheet")
    b.add_argument("--source-dir", default=DEFAULT_SOURCE_DIR)
    b.add_argument("--out", default=DEFAULT_OUT)
    m = sub.add_parser("measure")
    m.add_argument("wav")
    m.add_argument("bpm", type=float)
    m.add_argument("steps", nargs="?", default="4,12")
    s = sub.add_parser("serve")
    s.add_argument("folder")
    s.add_argument("--port", type=int, default=PORT)
    args = parser.parse_args(argv)
    try:
        if args.command == "build":
            return build(args.sheet, args.source_dir, args.out)
        if args.command == "measure":
            return measure_command(args.wav, args.bpm, [int(x) for x in args.steps.split(",")])
        server = serve(args.folder, args.port)
        print(f"Ouvindo só neste PC: http://127.0.0.1:{args.port}/listen.html   (Ctrl+C para encerrar; PID {os.getpid()})")
        try:
            server.serve_forever()
        except KeyboardInterrupt:
            pass
        finally:
            server.server_close()
        return 0
    except SheetError as e:
        print(f"[prepara] FAIL: {e}")
        return 1


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
