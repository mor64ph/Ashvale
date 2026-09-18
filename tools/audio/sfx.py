"""The sound effects.

Frequencies, durations and waveforms are taken from the legacy WebAudio blips
in legacy-web/js/engine/audio.js so the game still sounds like itself. Where
the legacy chained blips with setTimeout, the offsets here are the same in
seconds.

Effects the legacy build did not have (open, heal, buy, evolve, warp) are new
and follow the same vocabulary: square waves for interface, triangle for
status, saw for impact.
"""
from __future__ import annotations

import numpy as np

from .synth import (RATE, adsr, at, chain, decay, mix, noise, seconds,
                    silence, tone)

# Interface ------------------------------------------------------------------

def cursor():
    return tone(440, 0.05, "square", 0.06)


def confirm():
    return tone(660, 0.06, "square", 0.08)


def cancel():
    return tone(220, 0.07, "square", 0.07)


def open_menu():
    # A rising pair: the inverse of cancel, so opening and closing are audibly
    # opposite motions rather than two unrelated noises.
    return chain(tone(330, 0.04, "square", 0.06), tone(495, 0.06, "square", 0.06))


# Battle ---------------------------------------------------------------------

def hit(mult: float = 1.0):
    freq = 180 if mult >= 2 else 320 if mult < 1 else 240
    body = tone(freq, 0.10, "saw", 0.10)
    # A short noise transient gives the saw an attack; without it the impact
    # reads as a tone rather than a strike.
    crack = noise(seconds(0.035), seed=int(freq)) * decay(seconds(0.035), 9.0) * 0.07
    return mix(body, crack)


def faint():
    # The legacy single 120 Hz saw, plus a downward slide, because a faint is
    # the one moment that should sound like something ending.
    n = seconds(0.34)
    sweep = np.linspace(190.0, 90.0, n)
    return mix(tone(sweep, 0.34, "saw", 0.11), tone(120, 0.30, "saw", 0.06))


def capture():
    return mix(tone(523, 0.09, "square", 0.10),
               at(0.12, tone(784, 0.14, "square", 0.10)))


def levelup():
    return mix(tone(523, 0.08, "square", 0.25),
               at(0.09, tone(659, 0.08, "square", 0.25)),
               at(0.18, tone(784, 0.14, "square", 0.25)))


def encounter():
    return mix(tone(392, 0.08, "square", 0.10),
               at(0.09, tone(330, 0.12, "square", 0.10)))


def status():
    return mix(tone(200, 0.09, "triangle", 0.10),
               at(0.07, tone(150, 0.12, "triangle", 0.09)))


def evolve():
    # Four rising steps and a held fifth: the longest cue in the set, because
    # evolution is the rarest thing the player sees.
    steps = [(440, 0.0), (554, 0.10), (659, 0.20), (880, 0.30)]
    layers = [at(t, tone(f, 0.12, "square", 0.16)) for f, t in steps]
    layers.append(at(0.42, mix(tone(880, 0.45, "square", 0.14, env=adsr(seconds(0.45), 0.02, 0.1, 0.55, 0.3)),
                               tone(1318, 0.45, "triangle", 0.07))))
    return mix(*layers)


# World ----------------------------------------------------------------------

def heal():
    return mix(tone(659, 0.10, "sine", 0.16),
               at(0.10, tone(880, 0.10, "sine", 0.16)),
               at(0.20, tone(1046, 0.22, "sine", 0.14)))


def buy():
    return mix(tone(988, 0.05, "square", 0.09), at(0.06, tone(1318, 0.09, "square", 0.08)))


def warp():
    n = seconds(0.26)
    return tone(np.linspace(300.0, 900.0, n), 0.26, "triangle", 0.09)


def deny():
    # Used wherever an action is refused: a full bag, an unaffordable item, a
    # locked door. Low and flat, deliberately unmusical.
    return mix(tone(160, 0.12, "square", 0.09), at(0.05, tone(120, 0.14, "square", 0.08)))


EFFECTS = {
    "cursor": cursor,
    "confirm": confirm,
    "cancel": cancel,
    "open": open_menu,
    "hit": lambda: hit(1.0),
    "hit_weak": lambda: hit(0.5),
    "hit_strong": lambda: hit(2.0),
    "faint": faint,
    "capture": capture,
    "levelup": levelup,
    "encounter": encounter,
    "status": status,
    "evolve": evolve,
    "heal": heal,
    "buy": buy,
    "warp": warp,
    "deny": deny,
}
