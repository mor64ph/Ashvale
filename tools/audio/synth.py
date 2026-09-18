"""Waveform synthesis and WAV output.

There are no audio asset files in this project, the same way there are no
image asset files: everything is generated from code by tools/. That keeps the
repo small, keeps the sound consistent, and means a change to the instrument
is a change to one function rather than a re-record.

16-bit mono at 22050 Hz. That is a deliberate retro budget, not a limitation
worked around -- the whole SFX set plus four music loops lands under 2 MB.
"""
from __future__ import annotations

import math
import wave
from pathlib import Path

import numpy as np

RATE = 22050


# ---------------------------------------------------------------- oscillators

def _phase(freq: float | np.ndarray, n: int) -> np.ndarray:
    """Running phase in cycles, so a frequency sweep stays continuous."""
    if np.isscalar(freq):
        return np.arange(n) * (float(freq) / RATE)
    return np.cumsum(np.asarray(freq, dtype=np.float64) / RATE)


def square(freq, n: int, duty: float = 0.5) -> np.ndarray:
    return np.where((_phase(freq, n) % 1.0) < duty, 1.0, -1.0)


def saw(freq, n: int) -> np.ndarray:
    return 2.0 * (_phase(freq, n) % 1.0) - 1.0


def triangle(freq, n: int) -> np.ndarray:
    p = _phase(freq, n) % 1.0
    return 4.0 * np.abs(p - 0.5) - 1.0


def sine(freq, n: int) -> np.ndarray:
    return np.sin(2.0 * math.pi * _phase(freq, n))


def noise(n: int, seed: int = 0) -> np.ndarray:
    # Seeded so a rebuild produces byte-identical output; the sprite pipeline
    # holds to the same rule.
    return np.random.default_rng(seed).uniform(-1.0, 1.0, n)


WAVES = {"square": square, "saw": saw, "triangle": triangle, "sine": sine}


# ----------------------------------------------------------------- envelopes

def decay(n: int, power: float = 4.0) -> np.ndarray:
    """Exponential fall to silence. The legacy blips used exactly this shape."""
    return np.exp(-power * np.linspace(0.0, 1.0, n))


def adsr(n: int, a: float = 0.01, d: float = 0.06, s: float = 0.6, r: float = 0.2) -> np.ndarray:
    na, nd = int(a * RATE), int(d * RATE)
    nr = int(r * RATE)
    ns = max(0, n - na - nd - nr)
    parts = [
        np.linspace(0.0, 1.0, na, endpoint=False) if na else np.empty(0),
        np.linspace(1.0, s, nd, endpoint=False) if nd else np.empty(0),
        np.full(ns, s),
        np.linspace(s, 0.0, nr) if nr else np.empty(0),
    ]
    env = np.concatenate(parts)
    return np.resize(env, n)


def seconds(t: float) -> int:
    return max(1, int(t * RATE))


# --------------------------------------------------------------------- tones

def tone(freq, dur: float, wave: str = "square", vol: float = 0.25,
         env: np.ndarray | None = None, duty: float = 0.5) -> np.ndarray:
    n = seconds(dur)
    fn = WAVES[wave]
    raw = fn(freq, n, duty) if wave == "square" else fn(freq, n)
    return raw * (decay(n) if env is None else env) * vol


def silence(dur: float) -> np.ndarray:
    return np.zeros(seconds(dur))


def chain(*segments: np.ndarray) -> np.ndarray:
    """Concatenates, for sounds that are a sequence of blips."""
    return np.concatenate([s for s in segments if len(s)])


def mix(*layers: np.ndarray) -> np.ndarray:
    """Sums layers of different lengths, padding to the longest."""
    if not layers:
        return np.empty(0)
    n = max(len(x) for x in layers)
    out = np.zeros(n)
    for x in layers:
        out[: len(x)] += x
    return out


def at(offset: float, signal: np.ndarray) -> np.ndarray:
    """Pads a signal so it starts at `offset` seconds, for use inside mix()."""
    return np.concatenate([np.zeros(seconds(offset)), signal])


# ---------------------------------------------------------------------- write

def write_wav(path: Path, samples: np.ndarray, headroom: float = 0.89) -> int:
    """
    Normalises only when clipping would occur, so the relative loudness set in
    each effect is preserved -- normalising everything to full scale would make
    a cursor blip as loud as a faint.
    """
    peak = float(np.max(np.abs(samples))) if len(samples) else 0.0
    if peak > headroom:
        samples = samples * (headroom / peak)

    pcm = np.clip(samples, -1.0, 1.0)
    data = (pcm * 32767.0).astype("<i2")

    path.parent.mkdir(parents=True, exist_ok=True)
    with wave.open(str(path), "wb") as f:
        f.setnchannels(1)
        f.setsampwidth(2)
        f.setframerate(RATE)
        f.writeframes(data.tobytes())
    return path.stat().st_size
