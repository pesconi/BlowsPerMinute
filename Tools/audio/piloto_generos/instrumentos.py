"""Prototype instruments for the genre pilot (D13 C): what the studio kit's synth does not have yet.

Pilot only, lives in this game (rule 6: this game never writes in the studiokit). Whatever the listener approves goes to
the kit as a K.x delivery with its own tests. Math only: no samples, no third-party audio, fixed seeds, same bytes.
Mono, 44.1 kHz, like the kit. Uses the kit's blocks (`synth`) for oscillators, noise, filters, envelopes and room.
"""
import os
import sys

import numpy as np
from scipy.signal import lfilter, sosfilt

KIT_AUDIO = os.environ.get("STUDIOKIT_AUDIO") or os.path.normpath(os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "..", "studiokit", "com.jungledegree.studiokit",
    "Tools~", "audio"))
sys.path.insert(0, KIT_AUDIO)
import synth  # noqa: E402
from synth import SR, TAU, env_ad, noise, place, t_axis, sweep_phase  # noqa: E402

_cache = {}


def cached(key, make):
    if key not in _cache:
        _cache[key] = make()
    return _cache[key]


def mtof(n):
    return 440.0 * 2 ** ((n - 69) / 12.0)


# ---------------------------------------------------------------- filters with resonance and per-block settings

def biquad_block(x, kind, freqs, q, block=256):
    """RBJ biquad (low, band or high) whose cutoff follows `freqs` (one value per sample, read once per block)."""
    out = np.zeros_like(x)
    zi = np.zeros((1, 2))
    for s in range(0, len(x), block):
        e = min(s + block, len(x))
        f = float(np.clip(freqs[min(s + block // 2, len(x) - 1)], 20.0, SR * 0.45))
        w = TAU * f / SR
        alpha = np.sin(w) / (2.0 * q)
        c = np.cos(w)
        if kind == "low":
            b = [(1 - c) / 2, 1 - c, (1 - c) / 2]
        elif kind == "high":
            b = [(1 + c) / 2, -(1 + c), (1 + c) / 2]
        else:
            b = [alpha, 0.0, -alpha]
        a0 = 1 + alpha
        sos = np.array([[b[0] / a0, b[1] / a0, b[2] / a0, 1.0, -2 * c / a0, (1 - alpha) / a0]])
        out[s:e], zi = sosfilt(sos, x[s:e], zi=zi)
    return out


# ---------------------------------------------------------------- drums

def kick(kind="rock"):
    def make():
        if kind == "rock":
            body = np.sin(sweep_phase(150.0, 52.0, 0.4, 3.0)) * env_ad(0.4, 0.001, 7.0)
            return synth.drive(synth.mix(body * 1.2, synth.tick(11, 1200.0, 5000.0, 0.012) * 0.5), 1.8)
        if kind == "bb":  # dusty boom bap kick: round, a little dirty
            body = np.sin(sweep_phase(115.0, 46.0, 0.45, 2.6)) * env_ad(0.45, 0.002, 6.0)
            return synth.lowpass(synth.drive(synth.mix(body * 1.1, synth.tick(13, 600.0, 3000.0, 0.01) * 0.3), 1.6), 3500.0)
        if kind == "funk":  # short, hard, distorted
            body = np.sin(sweep_phase(190.0, 58.0, 0.28, 3.4)) * env_ad(0.28, 0.0008, 10.0)
            return synth.drive(synth.mix(body * 1.5, synth.tick(17, 1500.0, 6000.0, 0.01) * 0.6), 3.2)
        body = np.sin(sweep_phase(210.0, 48.0, 0.5, 4.0)) * env_ad(0.5, 0.0006, 5.5)  # dub: deep with a click
        return synth.drive(synth.mix(body * 1.3, synth.tick(19, 2000.0, 7000.0, 0.008) * 0.6), 2.4)
    return cached(("kick", kind), make)


def snare(kind="rock"):
    def make():
        if kind == "bb":
            body = synth.tri(sweep_phase(210.0, 170.0, 0.3, 1.5)) * env_ad(0.3, 0.001, 24.0)
            sn = synth.lowpass(noise(0.3, 21), 6500.0) * env_ad(0.3, 0.001, 17.0)
            return synth.crush(synth.drive(body * 0.7 + sn * 0.9, 2.0), 2)
        if kind == "dub":
            body = synth.tri(sweep_phase(260.0, 150.0, 0.3, 2.0)) * env_ad(0.3, 0.0008, 18.0)
            sn = synth.bandpass(noise(0.3, 23), 1200.0, 9000.0) * env_ad(0.3, 0.001, 14.0)
            cl = np.pad(synth.clap(33, 0.25), (0, int(0.3 * SR) - int(0.25 * SR)))
            return synth.drive(body * 0.8 + sn * 1.1 + cl * 0.7, 2.6)
        body = synth.tri(sweep_phase(240.0, 180.0, 0.3, 1.6)) * env_ad(0.3, 0.0008, 26.0)  # rock
        sn = synth.bandpass(noise(0.3, 22), 1500.0, 10000.0) * env_ad(0.3, 0.0008, 15.0)
        return synth.drive(body * 0.8 + sn, 1.7)
    return cached(("snare", kind), make)


def tom(freq):
    def make():
        return synth.drive(synth.mix(np.sin(sweep_phase(freq * 1.5, freq, 0.4, 3.0)) * env_ad(0.4, 0.001, 9.0),
                                     synth.tick(41, 900.0, 4000.0, 0.01) * 0.3), 1.5)
    return cached(("tom", round(freq)), make)


def crash():
    def make():
        n = noise(2.2, 51)
        metal = sum(np.sin(TAU * f * t_axis(2.2) + i) for i, f in enumerate((412.0, 689.0, 1137.0, 1583.0, 2287.0, 3171.0)))
        return (synth.highpass(n, 3500.0) * env_ad(2.2, 0.002, 2.4) * 0.9 + synth.highpass(metal, 1500.0) * 0.05
                * env_ad(2.2, 0.002, 3.0))
    return cached(("crash",), make)


def ride():
    def make():
        t = t_axis(0.9)
        metal = sum(np.sin(TAU * f * t + i) * a for i, (f, a) in enumerate(
            ((820.0, 1.0), (1370.0, 0.8), (2090.0, 0.6), (3230.0, 0.5), (4410.0, 0.3))))
        return (synth.highpass(metal, 700.0) * 0.18 + synth.highpass(noise(0.9, 53), 6000.0) * 0.25) * env_ad(0.9, 0.0008, 7.0)
    return cached(("ride",), make)


def hat(vel, open_=False, seed=61):
    key = ("hat", open_, seed % 5)
    return cached(key, lambda: synth.open_hat(seed % 5 + 100) if open_ else synth.closed_hat(seed % 5 + 100)) * vel


def conga(freq, slap=0.3):
    def make():
        body = np.sin(sweep_phase(freq * 1.25, freq, 0.28, 2.0)) * env_ad(0.28, 0.0008, 15.0)
        sl = synth.bandpass(noise(0.05, 71), 1400.0, 5200.0) * env_ad(0.05, 0.0005, 80.0) * slap
        return synth.drive(body + np.pad(sl, (0, len(body) - len(sl))), 1.6)
    return cached(("conga", round(freq)), make)


def agogo(freq):
    def make():
        t = t_axis(0.3)
        return (np.sin(TAU * freq * t) + 0.6 * np.sin(TAU * freq * 1.505 * t + 1) + 0.3 * np.sin(TAU * freq * 2.76 * t)) \
            * env_ad(0.3, 0.0005, 22.0)
    return cached(("agogo", round(freq)), make)


def eight_oh_eight(freq, seconds, glide_from=None, decay=3.0, gain=2.4):
    """The long low drum of trap and funk: a sine that holds, glides into pitch and is saturated so it is heard on a phone."""
    f0 = freq * 2.0 if glide_from is None else glide_from
    t = t_axis(seconds)
    f = np.where(t < 0.04, f0 + (freq - f0) * (t / 0.04), freq)
    if glide_from is not None:
        f = glide_from + (freq - glide_from) * np.clip(t / 0.09, 0, 1)
    ph = TAU * np.cumsum(f) / SR
    env = env_ad(seconds, 0.002, decay)
    body = synth.drive(np.sin(ph) * env * 1.2, gain)
    # a hard-clipped copy keeps only its upper harmonics: that is what a phone speaker can play of a 55 Hz note
    upper = synth.highpass(synth.drive(np.sin(ph) * env * 4.0, 9.0), 150.0)
    return body + upper * 0.6


# ---------------------------------------------------------------- strings (plucked, with distortion and speaker cabinet)

def pluck(freq, seconds, damp=0.5, decay=0.997, seed=1, bright=1.0):
    """Karplus-Strong string with a fractional-delay correction for the averaging filter."""
    def make():
        n = max(int(round(SR / freq - 0.5)), 2)
        a = np.zeros(n + 2)
        a[0] = 1.0
        a[n] = -decay * (1.0 - damp)
        a[n + 1] = -decay * damp
        burst = np.random.default_rng(seed).uniform(-1, 1, n)
        if bright < 1.0:
            burst = synth.lowpass(burst, 600.0 + 6000.0 * bright)
        exc = np.zeros(int(seconds * SR))
        exc[:n] = burst
        return lfilter([1.0], a, exc)
    return cached(("pluck", round(freq, 2), round(seconds, 3), damp, decay, seed, bright), make)


def cabinet(x):
    """Guitar speaker: no deep lows, a presence peak, nothing above 5 kHz."""
    x = synth.highpass(x, 90.0)
    return synth.lowpass(x, 4800.0) * 0.8 + synth.bandpass(x, 1100.0, 3200.0) * 0.5


def power_chord(root, seconds, muted=False, gain=7.0, spread=0.007):
    def make():
        notes = (root, root + 7, root + 12)
        dur = min(seconds, 0.16) if muted else seconds
        out = np.zeros(int(seconds * SR))
        for i, n in enumerate(notes):
            s = pluck(mtof(n), dur, damp=0.55 if muted else 0.45, decay=0.985 if muted else 0.998, seed=100 + n,
                      bright=0.3 if muted else 0.8)
            place(out, s, i * spread, 1.0)
        if muted:
            out = synth.lowpass(out, 1300.0)
        out = synth.drive(out * 1.4, gain)
        out = cabinet(out)
        return synth.fade(out, 0.001, 0.012 if muted else 0.04)
    return cached(("pc", root, round(seconds, 3), muted, gain), make)


def lead_guitar(freq, seconds, bend_from=0.0, vibrato=5.0):
    t = t_axis(seconds)
    f = freq * (2 ** ((bend_from * np.clip(1 - t / 0.12, 0, 1)) / 12.0))
    f = f * (1.0 + 0.006 * np.sin(TAU * vibrato * t) * np.clip((t - 0.2) / 0.3, 0, 1))
    ph = TAU * np.cumsum(f) / SR
    tone = synth.saw(ph, 14) * 0.6 + np.sin(ph) * 0.4
    tone = synth.drive(tone * env_ad(seconds, 0.01, 0.8) * 1.6, 5.0)
    return synth.fade(cabinet(tone), 0.003, 0.05)


def bass_guitar(freq, seconds, drive_gain=3.5):
    def make():
        s = pluck(freq, seconds, damp=0.62, decay=0.9985, seed=7, bright=0.25)
        s = synth.lowpass(s, 1400.0)
        s = synth.drive(s * 2.0, drive_gain)  # the saturation puts harmonics above 150 Hz: heard on a phone
        return synth.fade(s * env_ad(seconds, 0.003, 0.4 / max(seconds, 0.1)), 0.002, 0.03)
    return cached(("bass", round(freq, 2), round(seconds, 3), drive_gain), make)


# ---------------------------------------------------------------- keys and synths

def epiano(freq, seconds, gain=1.0):
    """Electric piano by frequency modulation: a soft body and a short bright tine at the start."""
    def make():
        t = t_axis(seconds)
        idx = 1.6 * np.exp(-t * 2.2) + 0.25
        body = np.sin(TAU * freq * t + idx * np.sin(TAU * freq * t))
        tine = np.sin(TAU * freq * t + 0.8 * np.exp(-t * 18) * np.sin(TAU * freq * 14.0 * t)) * np.exp(-t * 14) * 0.5
        return synth.fade((body + tine) * env_ad(seconds, 0.003, 2.0) * (1 - 0.15 * np.sin(TAU * 4.6 * t)) * gain
                          * 0.45, 0.002, 0.08)
    return cached(("ep", round(freq, 2), round(seconds, 3)), make)


def dark_bell(freq, seconds):
    def make():
        t = t_axis(seconds)
        tone = np.sin(TAU * freq * t + 2.0 * np.exp(-t * 5) * np.sin(TAU * freq * 3.5 * t)) * env_ad(seconds, 0.002, 4.5)
        return synth.lowpass(synth.drive(tone * 0.9, 1.4), 2600.0) * 0.5
    return cached(("bell", round(freq, 2), round(seconds, 3)), make)


def pad_chord(notes, seconds, cutoff=1400.0):
    out = np.zeros(int(seconds * SR))
    for n in notes:
        out += synth.supersaw(mtof(n), seconds, 0.012, 5, 10) * 0.25
    return synth.lowpass(out, cutoff) * synth.env_adsr(seconds, 0.4, 0.2, 0.9, min(0.5, seconds * 0.4))


def pointed(freq, seconds, gain=1.0):
    """The high, piercing synth 'point' of funk: a narrow pulse, crushed a little."""
    t = t_axis(seconds)
    ph = TAU * freq * t
    tone = synth.square(ph, 7) * 0.7 + synth.saw(ph * 1.004, 7) * 0.3
    tone = synth.highpass(synth.drive(tone * 1.5, 3.0), 500.0)
    return synth.fade(tone * env_ad(seconds, 0.002, 7.0) * 0.5 * gain, 0.001, 0.01)


# ---------------------------------------------------------------- dubstep bass

def growl(freq, seconds, rate, vowel=(350.0, 900.0, 700.0, 2300.0), fm=1.8, q=5.0, seed=0):
    """Dubstep bass: an FM-ed saw stack through two formant filters that sweep between two vowels at `rate` Hz, then saturated."""
    t = t_axis(seconds)
    ph = TAU * freq * t + fm * np.sin(TAU * freq * 0.5 * t + seed)
    src = synth.saw(ph, 24) * 0.55 + synth.saw(ph * 1.007 + 1.1, 24) * 0.4 + synth.square(ph * 0.5, 8) * 0.35
    lfo = 0.5 - 0.5 * np.cos(TAU * rate * t)
    f1 = vowel[0] + (vowel[1] - vowel[0]) * lfo
    f2 = vowel[2] + (vowel[3] - vowel[2]) * lfo
    a = biquad_block(src, "band", f1, q)
    b = biquad_block(src, "band", f2, q * 1.2)
    low = synth.lowpass(src, 260.0)
    out = synth.drive((a * 1.1 + b * 0.8) * 2.0 + low * 0.7, 3.0)
    return synth.fade(out * synth.env_adsr(seconds, 0.004, 0.05, 0.92, min(0.03, seconds * 0.3)), 0.002, 0.01)


def sub(freq, seconds, gain=1.0):
    t = t_axis(seconds)
    s = np.sin(TAU * freq * t) + 0.25 * np.sin(TAU * freq * 2 * t)
    return synth.drive(s, 1.5) * synth.env_adsr(seconds, 0.006, 0.05, 0.95, min(0.04, seconds * 0.3)) * gain


def riser(seconds, f0=300.0, f1=9000.0):
    n = noise(seconds, 81)
    x = np.linspace(0, 1, len(n))
    sw = biquad_block(n, "band", f0 * (f1 / f0) ** (x ** 1.5), 2.5)
    ph = TAU * np.cumsum(180.0 * 8 ** (x ** 1.4)) / SR
    return (sw * 1.0 + synth.saw(ph, 10) * 0.25) * x ** 1.6


# ---------------------------------------------------------------- robot voice (formants, no words)

VOWELS = dict(a=(800, 1150, 2900), e=(420, 2000, 2550), i=(280, 2250, 2900), o=(450, 800, 2830), u=(325, 700, 2530),
              A=(650, 1080, 2650))


def robot_syllable(f0, seconds, vowel, glide=0.0):
    """A pulse train through three formant filters, then a bit crush and a comb: a talking machine that says nothing."""
    def make():
        t = t_axis(seconds)
        f = f0 * (2 ** ((glide * t / seconds) / 12.0))
        ph = TAU * np.cumsum(f) / SR
        src = synth.saw(ph, 30) + 0.35 * synth.square(ph * 2.0, 6)
        out = np.zeros_like(src)
        for (fc, gain_) in zip(VOWELS[vowel], (1.0, 0.7, 0.35)):
            out += synth.bandpass(src, fc * 0.9, fc * 1.12, 2) * gain_
        out += synth.highpass(noise(seconds, 91), 4500.0) * 0.04 * env_ad(seconds, 0.001, 30.0)
        out = synth.crush(out, 3)
        d = int(0.0011 * SR)
        out = out + 0.6 * np.concatenate([np.zeros(d), out[:-d]])
        env = np.clip(t / 0.006, 0, 1) * np.clip((seconds - t) / 0.025, 0, 1) * (0.55 + 0.45 * np.exp(-t * 9))
        return synth.drive(out * env * 3.0, 1.8) * 0.5
    return cached(("voice", round(f0), round(seconds, 3), vowel, glide), make)


def vinyl(seconds, seed=5):
    rng = np.random.default_rng(seed)
    out = synth.highpass(noise(seconds, seed), 3000.0) * 0.012
    for at in np.sort(rng.uniform(0, seconds, int(seconds * 6))):
        place(out, synth.tick(int(at * 1000) + 1, 1500.0, 7000.0, 0.006), at, rng.uniform(0.05, 0.25))
    return out


# ---------------------------------------------------------------- mixing

def sidechain(x, kick_times, depth=0.7, tau=0.12, release_floor=0.0):
    env = np.ones(len(x))
    for k in kick_times:
        i = int(k * SR)
        if i >= len(x):
            continue
        seg = len(x) - i
        n = min(seg, int(tau * 6 * SR))
        env[i:i + n] = np.minimum(env[i:i + n], 1.0 - depth * np.exp(-np.arange(n) / (tau * SR)))
    return x * env


def compress(x, threshold_db=-18.0, ratio=3.0, attack=0.004, release=0.12):
    """Feed-forward compressor: smoothed level, gain reduction above the threshold. Deterministic, vectorized."""
    level = np.abs(x)
    block = 64
    n = (len(level) + block - 1) // block
    peaks = np.array([level[i * block:(i + 1) * block].max() for i in range(n)])
    env = np.zeros(n)
    cur = 0.0
    step_r = np.exp(-block / (release * SR))
    step_a = np.exp(-block / (attack * SR))
    for i, p in enumerate(peaks):
        cur = p + (cur - p) * (step_a if p > cur else step_r)
        env[i] = cur
    env_db = 20 * np.log10(np.maximum(env, 1e-6))
    over = np.maximum(env_db - threshold_db, 0.0)
    gain_db = -over * (1 - 1 / ratio)
    gain = np.repeat(10 ** (gain_db / 20.0), block)[:len(x)]
    return x * gain


def master(x, peak_db=-1.0, comp=(-20.0, 2.5)):
    """Highpass at 28 Hz, gentle compression, soft limiter, final peak at `peak_db`: never clipped."""
    x = synth.highpass(x, 28.0)
    x = compress(x, comp[0], comp[1])
    x = np.tanh(x * 1.15 / np.max(np.abs(x))) / np.tanh(1.15)
    return x * (10 ** (peak_db / 20.0) / np.max(np.abs(x)))


# ---------------------------------------------------------------- round 2

def scratch(seconds, seed=0, rate=7.0):
    """A turntable scratch: a pitched buzz pushed forward and back, gated in and out, with a highpassed crackle. No sample."""
    t = t_axis(seconds)
    rng = np.random.default_rng(seed)
    pos = np.sin(TAU * rate * 0.5 * t + rng.uniform(0, 6.28)) * (0.5 + 0.5 * t / seconds)
    f = 220.0 + 900.0 * np.abs(pos) ** 1.2
    ph = TAU * np.cumsum(f) / SR
    src = synth.saw(ph, 20) * 0.6 + noise(seconds, 100 + seed) * 0.25
    gate = (np.abs(pos) > 0.12) * np.abs(pos)
    out = synth.bandpass(src * gate, 400.0, 5200.0, 2)
    return synth.fade(synth.drive(out * 3.0, 2.0) * 0.5 * np.clip((seconds - t) / 0.03, 0, 1), 0.002, 0.01)
