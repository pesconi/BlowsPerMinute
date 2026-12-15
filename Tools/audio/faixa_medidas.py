"""Measurements on a recorded track (M.1): tempo, first beat, grid error per quarter, backbeat phase, key.

Pure functions on sample arrays (numpy and scipy only; no ffmpeg, no GPU). `prepara_faixa.py` uses them to refuse a track
whose grid does not fit the declared tempo before anything is cut.

Method (the study's, docs/estudo-faixas-ia-no-jogo.md, "Método"): the energy of the 800-8000 Hz band is folded over the
bar in 1 ms bins; the attacks are the steepest rises of the folded profile. The folded profile is stable where a single
onset list is not (the tracks are not loops). The tempo is where folding is sharpest. Nothing here looks at the kick band,
which mislocated attacks by 50 ms in the study's own test.
"""
import hashlib
import warnings

import numpy as np
from scipy import signal
from scipy.io import wavfile

ATTACK_BAND = (800.0, 8000.0)
BACKBEAT_BAND = (1500.0, 5000.0)
BIN_MS = 1.0
STEPS = 16  # sixteenths per bar (the game's tick grid is a sixteenth)


def sha256_file(path):
    digest = hashlib.sha256()
    with open(path, "rb") as f:
        for block in iter(lambda: f.read(1 << 20), b""):
            digest.update(block)
    return digest.hexdigest()


def read_wav(path):
    """A 16-bit PCM WAV as float samples in [-1, 1): (array of shape (frames, channels), rate). Unknown chunks (such as
    the C2PA block of the Stable Audio files) are skipped, never written back."""
    with warnings.catch_warnings():
        warnings.simplefilter("ignore")
        rate, data = wavfile.read(path)
    if data.dtype != np.int16:
        raise ValueError(f"{path}: only 16-bit PCM is read (got {data.dtype})")
    data = data.astype(np.float64) / 32768.0
    return (data[:, None] if data.ndim == 1 else data), rate


def write_wav(path, samples, rate):
    """16-bit PCM, rounded and clipped; `samples` is (frames,) or (frames, channels)."""
    wavfile.write(path, rate, np.clip(np.round(np.asarray(samples) * 32768.0), -32768, 32767).astype(np.int16))


def mono(samples):
    return samples.mean(axis=1) if samples.ndim == 2 else samples


def db(x):
    return 20.0 * np.log10(max(float(x), 1e-12))


def peak_db(x):
    return db(np.max(np.abs(x))) if len(x) else -240.0


def rms_db(x):
    return db(np.sqrt(np.mean(np.square(x)))) if len(x) else -240.0


def band_energy(x, rate, band):
    """Squared samples of `x` in a band (zero-phase, so attacks keep their place)."""
    sos = signal.butter(4, band, btype="band", fs=rate, output="sos")
    y = signal.sosfiltfilt(sos, x)
    return y * y


def fold_profile(energy, rate, bpm, start=0, end=None):
    """Root of the mean energy per 1 ms bin of the bar, folded over the whole bars between `start` and `end` samples."""
    end = len(energy) if end is None else end
    bar = 4 * 60.0 * rate / bpm
    bins = int(round(bar / (rate * BIN_MS / 1000.0)))
    whole = int((end - start) // bar)
    if whole < 4:
        raise ValueError(f"{whole} whole bars: too short to measure a grid")
    n = int(whole * bar)
    index = np.arange(n)
    slot = np.minimum((np.mod(index / bar, 1.0) * bins).astype(np.int64), bins - 1)
    energy = energy[start:start + n]
    return np.sqrt(np.bincount(slot, weights=energy, minlength=bins) / np.maximum(np.bincount(slot, minlength=bins), 1))


def _smooth(profile):
    padded = np.concatenate([profile[-2:], profile, profile[:2]])
    return np.convolve(padded, np.ones(3) / 3.0, "same")[2:-2]


def sharpness(profile):
    """How peaky a folded profile is: the larger, the better the fold's tempo fits (a wrong tempo smears it flat)."""
    ps = _smooth(profile)
    return float(np.std(ps) / max(np.mean(ps), 1e-12))


def profile_attacks(profile, min_strength=0.15):
    """Attacks of a folded profile: dicts (step 0-15, resid_ms from that step's grid line, strength 0-1)."""
    bins = len(profile)
    ps = _smooth(profile)
    rise = np.maximum(np.diff(ps, prepend=ps[-1]), 0.0)
    if rise.max() <= 0:
        return []
    wrap = 30
    peaks, _ = signal.find_peaks(np.concatenate([rise[-wrap:], rise, rise[:wrap]]), height=rise.max() * min_strength,
                                 distance=25)
    step_ms = bins / STEPS
    found = []
    for p in peaks - wrap:
        if 0 <= p < bins:
            nearest = int(round(p / step_ms))
            found.append(dict(step=nearest % STEPS, resid_ms=float(p - nearest * step_ms), strength=float(rise[p] / rise.max())))
    return found


def weighted_median(values, weights):
    order = np.argsort(values)
    values, weights = np.asarray(values)[order], np.asarray(weights)[order]
    cumulative = np.cumsum(weights)
    return float(values[np.searchsorted(cumulative, cumulative[-1] / 2.0)])


def grid_offset_ms(attacks, strong=0.3, window_ms=30.0):
    """Where the grid sits against the audio: the strength-weighted median residual of the strong attacks near a grid line
    (positive = the sound comes after the grid line, so the cut must start that late)."""
    near = [a for a in attacks if a["strength"] >= strong and abs(a["resid_ms"]) <= window_ms]
    if not near:
        raise ValueError("no strong attack near the grid: the declared tempo does not fit this track")
    return weighted_median([a["resid_ms"] for a in near], [a["strength"] for a in near])


def estimate_bpm(energy, rate, declared, span=0.3, resolution=0.005):
    """The tempo near `declared` where the folded profile is sharpest (parabolic refinement between candidates)."""
    candidates = declared + np.arange(-span, span + resolution / 2, resolution)
    scores = np.array([sharpness(fold_profile(energy, rate, c)) for c in candidates])
    i = int(np.argmax(scores))
    if 0 < i < len(scores) - 1:
        a, b, c = scores[i - 1], scores[i], scores[i + 1]
        denominator = a - 2 * b + c
        shift = 0.5 * (a - c) / denominator if denominator != 0 else 0.0
        return float(candidates[i] + shift * resolution), bool(i in (0, len(scores) - 1))
    return float(candidates[i]), True  # the best is at the edge of the search: not a trustworthy peak


def quarter_errors(energy, rate, bpm, offset_ms, strong=0.3, window_ms=30.0):
    """Per quarter of the track: median |residual - offset| (ms) of its strong attacks, and how many there were."""
    bar = 4 * 60.0 * rate / bpm
    bars = int(len(energy) // bar)
    out = []
    for q in range(4):
        a, b = int(round(q * bars / 4.0)), int(round((q + 1) * bars / 4.0))
        attacks = profile_attacks(fold_profile(energy, rate, bpm, int(a * bar), int(b * bar)))
        errors = [abs(x["resid_ms"] - offset_ms) for x in attacks if x["strength"] >= strong and abs(x["resid_ms"]) <= window_ms]
        out.append(dict(quarter=q + 1, median_ms=float(np.median(errors)) if errors else float("inf"), attacks=len(errors)))
    return out


def backbeat_fit(attacks, expected):
    """Does the strongest energy of the declared backbeat steps sit at those steps, against every rotation of the bar?

    Returns (ok, score at rotation 0, best other rotation's score). Rotations that map the set onto itself (a backbeat on
    4 and 12 is the same set 8 steps on) tie and are not a failure; the bar's own downbeat is confirmed by ear.
    """
    strongest = np.zeros(STEPS)
    for a in attacks:
        strongest[a["step"]] = max(strongest[a["step"]], a["strength"])
    expected = sorted(set(expected))
    rotated = {r: sorted((s + r) % STEPS for s in expected) for r in range(STEPS)}
    scores = {r: float(np.mean(strongest[rotated[r]])) for r in range(STEPS)}
    others = [scores[r] for r in range(STEPS) if rotated[r] != expected]
    best_other = max(others) if others else 0.0
    return scores[0] > best_other, scores[0], best_other


def measure_track(samples, rate, declared_bpm, backbeat_steps):
    """Everything the checks need from a track, from its bytes. `samples`: (frames, channels) floats."""
    m = mono(samples)
    energy = band_energy(m, rate, ATTACK_BAND)
    bpm, at_edge = estimate_bpm(energy, rate, declared_bpm)
    attacks = profile_attacks(fold_profile(energy, rate, declared_bpm))
    offset = grid_offset_ms(attacks)
    snare_energy = band_energy(m, rate, BACKBEAT_BAND)
    ok, score, other = backbeat_fit(profile_attacks(fold_profile(snare_energy, rate, declared_bpm)), backbeat_steps)
    return dict(bpm=bpm, bpm_at_edge=at_edge, bpm_error=bpm - declared_bpm, offset_ms=offset,
                quarters=quarter_errors(energy, rate, declared_bpm, offset), attacks=attacks,
                backbeat_ok=ok, backbeat_score=score, backbeat_other=other,
                seconds=len(m) / rate, peak_db=peak_db(samples), rms_db=rms_db(m),
                clipped_samples=int(np.sum(np.abs(samples) >= 32767 / 32768.0)))


# Krumhansl-Kessler key profiles (the common reference values for major and minor keys), C-rooted.
_MAJOR = np.array([6.35, 2.23, 3.48, 2.33, 4.38, 4.09, 2.52, 5.19, 2.39, 3.66, 2.29, 2.88])
_MINOR = np.array([6.33, 2.68, 3.52, 5.38, 2.60, 3.53, 2.54, 4.75, 3.98, 2.69, 3.34, 3.17])
NOTE_NAMES = ("C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B")


def estimate_key(samples, rate, low=60.0, high=1500.0):
    """Best key by chroma correlation: (tonic pitch class 0-11, 'major' or 'minor', correlation). A hint for the strike
    sounds' pitch, never a verdict."""
    m = mono(samples)
    window = signal.get_window("hann", 1 << 15)
    chroma = np.zeros(12)
    for start in range(0, len(m) - len(window), 1 << 14):
        spectrum = np.abs(np.fft.rfft(m[start:start + len(window)] * window))
        freqs = np.fft.rfftfreq(len(window), 1.0 / rate)
        keep = (freqs >= low) & (freqs <= high)
        pitch = np.round(12 * np.log2(freqs[keep] / 440.0) + 69).astype(int) % 12
        chroma += np.bincount(pitch, weights=spectrum[keep] ** 2, minlength=12)
    best = (-2.0, 0, "major")
    for tonic in range(12):
        for mode, profile in (("major", _MAJOR), ("minor", _MINOR)):
            r = float(np.corrcoef(chroma, np.roll(profile, tonic))[0, 1])
            if r > best[0]:
                best = (r, tonic, mode)
    return best[1], best[2], best[0]
