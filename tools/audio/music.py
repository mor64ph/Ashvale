"""Four looping music tracks, written as note patterns rather than samples.

Each track is three channels in the chiptune tradition: a square lead, a
triangle bass, and a quiet noise channel for pulse. Loops are built so the end
meets the start -- the last bar resolves to the tonic, and nothing is left
ringing past the loop point, which is what makes a seam audible.

Ashvale is a game about a poisoned valley, so everything here sits in a minor
key and no track resolves brightly. The battle theme is the only one that
pushes; the rest are meant to be lived in for a long time without grating.
"""
from __future__ import annotations

import numpy as np

from .synth import RATE, adsr, decay, mix, noise, seconds, silence, tone

# Equal temperament from A4 = 440. Note names as "c4", "ds3", "-" for a rest.
_SEMITONE = {"c": 0, "cs": 1, "d": 2, "ds": 3, "e": 4, "f": 5, "fs": 6,
             "g": 7, "gs": 8, "a": 9, "as": 10, "b": 11}


def freq(note: str) -> float:
    if note in ("-", ""):
        return 0.0
    name = note[:-1]
    octave = int(note[-1])
    midi = 12 * (octave + 1) + _SEMITONE[name]
    return 440.0 * (2.0 ** ((midi - 69) / 12.0))


def channel(pattern: list[str], step: float, wave: str, vol: float,
            sustain: float = 0.9, duty: float = 0.5) -> np.ndarray:
    """
    Renders one line of notes. A note holds for `sustain` of its step so
    repeated notes articulate instead of fusing into one long tone.
    """
    out = np.zeros(seconds(step * len(pattern)) + RATE)
    for i, note in enumerate(pattern):
        f = freq(note)
        if f <= 0:
            continue
        n = seconds(step * sustain)
        env = adsr(n, a=0.005, d=step * 0.25, s=0.55, r=step * 0.4)
        seg = tone(f, step * sustain, wave, vol, env=env, duty=duty)
        start = seconds(step * i)
        out[start:start + len(seg)] += seg
    return out[:seconds(step * len(pattern))]


def drums(pattern: str, step: float, vol: float = 0.05) -> np.ndarray:
    """`x` is a hit, `.` a rest. Noise bursts, short enough to read as a tick."""
    out = np.zeros(seconds(step * len(pattern)) + RATE)
    for i, ch in enumerate(pattern):
        if ch != "x":
            continue
        n = seconds(0.045)
        seg = noise(n, seed=i) * decay(n, 12.0) * vol
        start = seconds(step * i)
        out[start:start + len(seg)] += seg
    return out[:seconds(step * len(pattern))]


# ---------------------------------------------------------------- the tracks

def title() -> np.ndarray:
    """Slow, sparse, unresolved. Plays under a menu, so it stays out of the way."""
    step = 0.40
    lead = ["a3", "-", "c4", "-", "e4", "-", "d4", "-",
            "c4", "-", "-", "-", "b3", "-", "-", "-",
            "a3", "-", "c4", "-", "e4", "-", "g4", "-",
            "f4", "-", "e4", "-", "-", "-", "-", "-"]
    bass = ["a2", "-", "-", "-", "f2", "-", "-", "-",
            "c2", "-", "-", "-", "g2", "-", "-", "-",
            "a2", "-", "-", "-", "f2", "-", "-", "-",
            "d2", "-", "-", "-", "e2", "-", "-", "-"]
    return mix(channel(lead, step, "square", 0.085, duty=0.25),
               channel(bass, step, "triangle", 0.11))


def town() -> np.ndarray:
    """Warm and walkable. Emberreach is poor but it is still someone's home."""
    step = 0.22
    lead = ["e4", "g4", "a4", "g4", "e4", "d4", "e4", "-",
            "c4", "e4", "g4", "e4", "c4", "b3", "c4", "-",
            "d4", "f4", "a4", "f4", "d4", "c4", "d4", "-",
            "e4", "g4", "b4", "a4", "g4", "e4", "a3", "-"]
    bass = ["a2", "-", "e3", "-", "a2", "-", "e3", "-",
            "c3", "-", "g3", "-", "c3", "-", "g3", "-",
            "d3", "-", "a3", "-", "d3", "-", "a3", "-",
            "e3", "-", "b3", "-", "e3", "-", "e3", "-"]
    return mix(channel(lead, step, "square", 0.075, duty=0.5),
               channel(bass, step, "triangle", 0.10),
               drums("x..x..x." * 4, step, 0.035))


def route() -> np.ndarray:
    """Brisker, with a walking bass. Heard for longer than anything else."""
    step = 0.17
    lead = ["a3", "c4", "e4", "c4", "a3", "c4", "e4", "g4",
            "f4", "e4", "d4", "c4", "d4", "e4", "d4", "-",
            "g3", "b3", "d4", "b3", "g3", "b3", "d4", "f4",
            "e4", "d4", "c4", "b3", "c4", "d4", "a3", "-"]
    bass = ["a2", "a2", "e3", "e3", "a2", "a2", "e3", "e3",
            "f2", "f2", "c3", "c3", "f2", "f2", "c3", "c3",
            "g2", "g2", "d3", "d3", "g2", "g2", "d3", "d3",
            "e2", "e2", "b2", "b2", "e2", "e2", "e2", "e2"]
    return mix(channel(lead, step, "square", 0.075, duty=0.25),
               channel(bass, step, "triangle", 0.10, sustain=0.6),
               drums("x.x.x.x." * 4, step, 0.04))


def battle() -> np.ndarray:
    """The only track that pushes: fast, driving, and it does not let up."""
    step = 0.135
    lead = ["a4", "a4", "g4", "a4", "e4", "a4", "g4", "e4",
            "f4", "f4", "e4", "f4", "c4", "f4", "e4", "c4",
            "g4", "g4", "f4", "g4", "d4", "g4", "f4", "d4",
            "a4", "b4", "c5", "b4", "a4", "g4", "e4", "e4"]
    bass = ["a2", "a2", "a2", "a2", "a2", "a2", "g2", "g2",
            "f2", "f2", "f2", "f2", "f2", "f2", "e2", "e2",
            "g2", "g2", "g2", "g2", "g2", "g2", "f2", "f2",
            "a2", "a2", "e2", "e2", "a2", "a2", "a2", "a2"]
    return mix(channel(lead, step, "square", 0.08, duty=0.5),
               channel(bass, step, "saw", 0.075, sustain=0.55),
               drums("xx.xx.x." * 4, step, 0.05))


def trainer() -> np.ndarray:
    """
    A Warden, not an animal. Squarer and more martial than the wild theme --
    the same tempo so the two read as the same game, but it marches where the
    wild theme scurries, and the bass hits on the beat instead of running.
    """
    step = 0.135
    lead = ["a4", "-", "a4", "e5", "-", "e5", "d5", "c5",
            "b4", "-", "b4", "g4", "-", "g4", "a4", "b4",
            "c5", "-", "c5", "g4", "-", "g4", "f4", "e4",
            "d4", "e4", "f4", "g4", "a4", "-", "a4", "-"]
    bass = ["a2", "a2", "-", "-", "a2", "a2", "-", "-",
            "e2", "e2", "-", "-", "e2", "e2", "-", "-",
            "f2", "f2", "-", "-", "c3", "c3", "-", "-",
            "d2", "d2", "e2", "e2", "a2", "a2", "-", "-"]
    return mix(channel(lead, step, "square", 0.08, duty=0.5),
               channel(bass, step, "saw", 0.08, sustain=0.7),
               drums("x..xx..x" * 4, step, 0.05))


def victory() -> np.ndarray:
    """
    The one bright thing in the score, and the only track that does not loop.

    Everything else sits in a minor key because the valley is poisoned, but a
    won fight is the moment the game is allowed to sound pleased. It resolves
    to a major tonic and then stops dead, because it has to hand the field
    music back -- AudioEngine.PlayFanfare disables looping for exactly this.
    """
    step = 0.115
    lead = ["e4", "e4", "e4", "-", "a4", "-", "-", "-",
            "c5", "-", "b4", "-", "a4", "-", "e5", "-",
            "-", "-", "d5", "-", "c5", "-", "a4", "-",
            "-", "-", "-", "-", "-", "-", "-", "-"]
    bass = ["a2", "a2", "a2", "-", "a2", "-", "-", "-",
            "f2", "-", "g2", "-", "a2", "-", "a2", "-",
            "-", "-", "d3", "-", "e3", "-", "a2", "-",
            "-", "-", "-", "-", "-", "-", "-", "-"]
    return mix(channel(lead, step, "square", 0.095, duty=0.5),
               channel(bass, step, "triangle", 0.11),
               drums("xx.x" + "." * 28, step, 0.05))


TRACKS = {
    "title": title,
    "town": town,
    "route": route,
    "battle": battle,
    "trainer": trainer,
    "victory": victory,
}
