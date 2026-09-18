"""Creature art specs and the render entry point.

A creature is a function that composes forms into a Sprite and pairs it with a
palette and eye placements. Registered functions are discovered by build.py.
"""
from __future__ import annotations

from dataclasses import dataclass, field
from typing import Callable

import numpy as np

from . import palette as pal
from .canvas import Sprite, shade

REGISTRY: dict[str, Callable[[], "CreatureArt"]] = {}


def creature(species_id: str):
    """Register a creature art function under its species id."""
    def deco(fn):
        REGISTRY[species_id] = fn
        fn.species_id = species_id
        return fn
    return deco


@dataclass
class Eye:
    x: float
    y: float
    r: float = 1.0


@dataclass
class CreatureArt:
    sprite: Sprite
    palette: pal.Palette
    eye_type: str
    eyes: list[Eye] = field(default_factory=list)
    stage: int = 1
    notes: str = ""

    def render(self) -> tuple[np.ndarray, np.ndarray]:
        rgba, emissive = shade(self.sprite, self.palette)
        self._stamp_eyes(rgba, emissive)
        return rgba, emissive

    def _stamp_eyes(self, rgba: np.ndarray, emissive: np.ndarray) -> None:
        """Eyes are stamped after shading so they are never shaded over.

        `none` and `occluded` deliberately draw nothing / draw dark, per the
        eye taxonomy in design/00 section 5.
        """
        colour_hex, is_emissive = pal.EYE_TYPES[self.eye_type]
        if colour_hex is None or not self.eyes:
            return
        colour = pal.hex_to_rgb(colour_hex)
        res = self.sprite.res
        sil = self.sprite.silhouette()

        for eye in self.eyes:
            r = max(eye.r, 0.5)
            y0, y1 = int(eye.y - r), int(eye.y + r) + 1
            x0, x1 = int(eye.x - r), int(eye.x + r) + 1
            for y in range(max(0, y0), min(res, y1)):
                for x in range(max(0, x0), min(res, x1)):
                    if (x + 0.5 - eye.x) ** 2 + (y + 0.5 - eye.y) ** 2 > r * r:
                        continue
                    if not sil[y, x]:
                        continue  # never draw an eye off-body
                    rgba[y, x, 0:3] = colour
                    rgba[y, x, 3] = 255
                    if is_emissive:
                        emissive[y, x] = 255
