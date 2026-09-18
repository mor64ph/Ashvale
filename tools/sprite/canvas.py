"""Raster core: form primitives, silhouette composition, automatic shading.

The legacy pipeline had authors hand-type a 16x16 grid of palette characters.
That is why 61 of 100 sprites ended up procedurally stamped instead — the
authoring cost per creature was too high to do 100 of them by hand.

Here a creature is composed from *forms* (ellipses, tapered capsules, polygons,
arc bands, columns) placed in continuous coordinates. Two consequences:

  1. The silhouette is genuinely authored per creature, which is the thing the
     Silhouette Law in design/00 section 3 requires.
  2. Shading, outlining and the emissive mask are DERIVED, not drawn, so every
     creature is lit consistently without an artist doing it 100 times.

Coordinates are in sprite pixels with origin top-left, +y down. Forms are
evaluated with 4x supersampling so edges land on sensible pixels instead of
aliasing into mush at 32px.
"""
from __future__ import annotations

import math
from dataclasses import dataclass, field

import numpy as np

SS = 4  # supersampling factor per axis


# --------------------------------------------------------------------------
# form primitives — each returns a float coverage mask at sprite resolution
# --------------------------------------------------------------------------

def _grid(res: int):
    """Supersampled pixel-centre coordinates."""
    n = res * SS
    step = 1.0 / SS
    coords = (np.arange(n) + 0.5) * step
    return np.meshgrid(coords, coords, indexing="xy")


def _downsample(hi: np.ndarray, res: int) -> np.ndarray:
    return hi.reshape(res, SS, res, SS).mean(axis=(1, 3))


def ellipse(res, cx, cy, rx, ry, rot=0.0) -> np.ndarray:
    x, y = _grid(res)
    dx, dy = x - cx, y - cy
    if rot:
        c, s = math.cos(-rot), math.sin(-rot)
        dx, dy = dx * c - dy * s, dx * s + dy * c
    inside = (dx / max(rx, 1e-6)) ** 2 + (dy / max(ry, 1e-6)) ** 2 <= 1.0
    return _downsample(inside.astype(np.float32), res)


def capsule(res, x0, y0, x1, y1, r0, r1=None) -> np.ndarray:
    """Tapered capsule — limbs, necks, tails, spurs, rebar."""
    r1 = r0 if r1 is None else r1
    x, y = _grid(res)
    vx, vy = x1 - x0, y1 - y0
    seg2 = vx * vx + vy * vy
    if seg2 < 1e-9:
        return ellipse(res, x0, y0, r0, r0)
    t = np.clip(((x - x0) * vx + (y - y0) * vy) / seg2, 0.0, 1.0)
    px, py = x0 + t * vx, y0 + t * vy
    r = r0 + (r1 - r0) * t
    inside = ((x - px) ** 2 + (y - py) ** 2) <= r * r
    return _downsample(inside.astype(np.float32), res)


def polygon(res, points) -> np.ndarray:
    """Plates, wedges, crests, sails. Even-odd fill."""
    x, y = _grid(res)
    inside = np.zeros_like(x, dtype=bool)
    n = len(points)
    for i in range(n):
        x0, y0 = points[i]
        x1, y1 = points[(i + 1) % n]
        if y0 == y1:
            continue
        crosses = ((y >= np.minimum(y0, y1)) & (y < np.maximum(y0, y1)))
        xint = x0 + (y - y0) * (x1 - x0) / (y1 - y0)
        inside ^= crosses & (x < xint)
    return _downsample(inside.astype(np.float32), res)


def arc_band(res, cx, cy, radius, thickness, a0, a1) -> np.ndarray:
    """Apertures, wreaths, rings, orbiting manes. Angles in degrees, 0 = +x."""
    x, y = _grid(res)
    dx, dy = x - cx, y - cy
    dist = np.sqrt(dx * dx + dy * dy)
    ang = np.degrees(np.arctan2(dy, dx)) % 360.0
    a0, a1 = a0 % 360.0, a1 % 360.0
    within = (ang >= a0) & (ang <= a1) if a0 <= a1 else (ang >= a0) | (ang <= a1)
    band = (dist >= radius - thickness * 0.5) & (dist <= radius + thickness * 0.5)
    return _downsample((band & within).astype(np.float32), res)


def column(res, cx, top, bottom, width) -> np.ndarray:
    """Vertical prism — basalt jointing, rebar cage, chimney vents."""
    return polygon(res, [
        (cx - width * 0.5, top), (cx + width * 0.5, top),
        (cx + width * 0.5, bottom), (cx - width * 0.5, bottom),
    ])


# --------------------------------------------------------------------------
# composition
# --------------------------------------------------------------------------

@dataclass
class Part:
    """One form in a creature, plus how it participates in shading."""
    mask: np.ndarray
    # Relative height. Higher parts catch more light and occlude lower ones,
    # which is what gives the sprite readable depth without hand-shading.
    elevation: float = 0.0
    emissive: bool = False
    accent: bool = False
    subtract: bool = False   # carve out (Galvanox's core gap, Ferrotitan's cage)


@dataclass
class Sprite:
    res: int
    parts: list[Part] = field(default_factory=list)

    def add(self, mask, elevation=0.0, emissive=False, accent=False, subtract=False):
        self.parts.append(Part(mask, elevation, emissive, accent, subtract))
        return self

    def silhouette(self, threshold=0.5) -> np.ndarray:
        """Boolean fill — the thing the Silhouette Law is checked against."""
        acc = np.zeros((self.res, self.res), dtype=np.float32)
        for p in self.parts:
            if p.subtract:
                acc = np.minimum(acc, 1.0 - p.mask)
            else:
                acc = np.maximum(acc, p.mask)
        return acc >= threshold

    def elevation_field(self) -> np.ndarray:
        elev = np.full((self.res, self.res), -1e9, dtype=np.float32)
        for p in self.parts:
            if p.subtract:
                continue
            hit = p.mask >= 0.5
            elev = np.where(hit, np.maximum(elev, p.elevation), elev)
        return elev

    def flag_field(self, attr: str) -> np.ndarray:
        out = np.zeros((self.res, self.res), dtype=bool)
        for p in self.parts:
            if p.subtract or not getattr(p, attr):
                continue
            out |= p.mask >= 0.5
        return out & self.silhouette()


# --------------------------------------------------------------------------
# derived shading
# --------------------------------------------------------------------------

def _interior_depth(mask: np.ndarray) -> np.ndarray:
    """Chebyshev distance from the silhouette edge, by iterative erosion.

    Cheap and dependency-free at 32-128px, and gives the banded falloff pixel
    art wants rather than the smooth gradient a true EDT would produce.
    """
    depth = np.zeros(mask.shape, dtype=np.int32)
    cur = mask.copy()
    for step in range(1, max(mask.shape)):
        p = np.pad(cur, 1, constant_values=False)
        eroded = (
            p[1:-1, 1:-1] & p[:-2, 1:-1] & p[2:, 1:-1] & p[1:-1, :-2] & p[1:-1, 2:]
            & p[:-2, :-2] & p[:-2, 2:] & p[2:, :-2] & p[2:, 2:]
        )
        if not eroded.any():
            break
        depth[eroded] = step
        cur = eroded
    return depth


def shade(sprite: Sprite, palette, light=(-0.55, -0.8)) -> tuple[np.ndarray, np.ndarray]:
    """Render to (rgba uint8 image, emissive mask uint8).

    Shading bands, outermost first: outline -> shadow -> base -> light, with
    elevation and light direction biasing which band a pixel lands in. Material
    roughness scatters the base/light boundary so matte materials read matte.
    """
    res = sprite.res
    sil = sprite.silhouette()
    if not sil.any():
        raise ValueError("sprite has an empty silhouette")

    depth = _interior_depth(sil)
    elev = sprite.elevation_field()

    # Directional term: how far the pixel sits toward the light along each axis,
    # normalised into roughly [-1, 1] across the occupied bounding box.
    ys, xs = np.nonzero(sil)
    y0, y1 = ys.min(), ys.max()
    x0, x1 = xs.min(), xs.max()
    gy, gx = np.mgrid[0:res, 0:res].astype(np.float32)
    nx = (gx - (x0 + x1) / 2) / max((x1 - x0) / 2, 1)
    ny = (gy - (y0 + y1) / 2) / max((y1 - y0) / 2, 1)
    lx, ly = light
    directional = -(nx * lx + ny * ly)  # +1 == facing the light

    elev_n = np.where(sil, elev, 0.0)
    if elev_n.max() > elev_n.min():
        elev_n = (elev_n - elev_n.min()) / (elev_n.max() - elev_n.min())
    else:
        elev_n = np.zeros_like(elev_n)

    # Deterministic dither so repeated builds are byte-identical. Kept low:
    # heavy jitter reads as noise at 32px rather than as matte material.
    rng = np.random.default_rng(1077)
    jitter = (rng.random((res, res)).astype(np.float32) - 0.5) * palette.roughness * 0.28

    lit = directional * 0.70 + elev_n * 0.42 + jitter

    idx = np.full((res, res), -1, dtype=np.int8)   # -1 transparent
    inner = sil & (depth >= 1)
    idx[sil] = 0                                   # outline ring
    idx[inner] = 1                                 # shadow
    idx[inner & (lit > -0.10)] = 2                 # base
    idx[inner & (lit > 0.34)] = 3                  # light

    # Rim light: edge pixels that face the light are promoted out of the
    # outline into the lightest band. This is the single biggest readability
    # win in pixel art at this scale — without it, a uniform dark outline
    # flattens every form into a silhouette with no direction to the light.
    rim = sil & (depth == 0) & (lit > 0.46)
    idx[rim] = 3

    # Contact shadow: the away-from-light edge goes to true outline so forms
    # keep a hard boundary against the background on their dark side.
    idx[sil & (depth == 0) & (lit < -0.34)] = 0

    # Internal occlusion edges.
    #
    # Composed forms otherwise read as one soft blob, because nothing marks
    # where one part ends and the part behind it begins — the single biggest
    # cause of the "amateur" look in generated pixel art. Detecting a step DOWN
    # in the elevation field and darkening the lower side draws that contour
    # automatically, so a chimney reads as sitting on a back rather than
    # merging into it.
    elev_masked = np.where(sil, elev, -1e9)
    padded = np.pad(elev_masked, 1, constant_values=-1e9)
    neighbour_max = np.maximum.reduce([
        padded[:-2, 1:-1], padded[2:, 1:-1], padded[1:-1, :-2], padded[1:-1, 2:],
    ])
    span = max(elev_masked[sil].max() - elev_masked[sil].min(), 1e-6)
    step_down = (neighbour_max - elev_masked) > span * 0.12
    idx[inner & step_down] = 1                      # contour in shadow
    idx[inner & step_down & (lit < 0.1)] = 0        # harder where unlit

    accent = sprite.flag_field("accent")
    emis = sprite.flag_field("emissive")
    idx[accent & inner] = 4
    idx[emis & inner] = 5

    slots = [palette.out, palette.shadow, palette.base, palette.light, palette.accent, palette.hot]
    lut = np.array([_hex(s) for s in slots], dtype=np.uint8)

    rgba = np.zeros((res, res, 4), dtype=np.uint8)
    for i in range(len(slots)):
        sel = idx == i
        rgba[sel, 0:3] = lut[i]
        rgba[sel, 3] = 255

    emissive_mask = np.zeros((res, res), dtype=np.uint8)
    emissive_mask[emis] = 255
    if palette.eye_emissive:
        pass  # eyes are stamped by creature.py, which also updates this mask

    return rgba, emissive_mask


#: The share of a body that may burn at full strength. Above it every lit
#: pixel is dimmed so the total stays roughly the same.
BUDGET = 0.20


def emissive_map(core: np.ndarray, sil: np.ndarray, palette, gain: float) -> np.ndarray:
    """Grade the binary hot-pixel mask into the RGBA glow map the game draws.

    The map carries its own bloom: alpha is the diffused lit field, so it
    peaks in the middle of a lit region and falls away through its edge and
    out past the silhouette. Rendering is then one additive blit, and nothing
    in the engine has to be told each species' glow colour or halo size.

    Diffusing rather than flood-filling is what keeps a wide lit panel from
    becoming one flat white slab: a hairline crack and a molten core both
    peak, but only the core has a middle to be brighter than its own rim.

    Strength is budgeted across the whole body rather than set per pixel. A
    creature that is half light clips to white otherwise — the same lesson the
    tile lights learned, where a glow tuned on one lamp turned a row of them
    into paste.
    """
    res = core.shape[0]
    lit = core.astype(np.float32)
    rgba = np.zeros((res, res, 4), dtype=np.uint8)
    if gain <= 0 or not lit.any():
        return rgba

    coverage = lit.sum() / max(sil.sum(), 1)
    strength = gain * min(1.0, BUDGET / coverage)

    field = lit
    for _ in range(max(2, round(res / 10))):
        p = np.pad(field, 1)
        field = (p[1:-1, 1:-1] * 4 + p[:-2, 1:-1] + p[2:, 1:-1]
                 + p[1:-1, :-2] + p[1:-1, 2:]) / 8.0
    alpha = field / field.max() * strength

    # The accent, not the `hot` slot the lit pixels are already painted in:
    # hot is accent already mixed halfway to white, so adding it back over
    # itself goes straight to flat white and throws the type colour away.
    rgba[:, :, 0:3] = _hex(palette.accent)
    rgba[:, :, 3] = np.round(np.clip(alpha, 0.0, 1.0) * 255).astype(np.uint8)
    return rgba


def _hex(h: str):
    h = h.lstrip("#")
    return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16))
