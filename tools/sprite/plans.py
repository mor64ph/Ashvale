"""Body plans — parameterised silhouette families.

Authoring L1 by hand took ~50 lines per creature. At that rate 100 creatures is
not finishable, which is precisely the trap the legacy build fell into (and why
61 sprites ended up stamped from 15 templates).

The answer is NOT fewer shapes. It is a set of *plans* expressive enough that
each creature's own silhouette — the one design/01-03 specifies for it — can be
realised in a handful of parameters, with its signature feature layered on top.

The guard against this becoming templating again is mechanical, not a promise:
validate.py compares every pair of silhouettes scale-invariantly and fails the
build when two are 86%+ identical, and requires consecutive evolution stages to
differ. If a plan is used lazily, the build breaks.

Every plan returns the sprite for chaining and takes an `elev` base so callers
can layer signature forms above or below the plan's own parts.
"""
from __future__ import annotations

import math

from .canvas import Sprite, arc_band, capsule, column, ellipse, polygon


# ---------------------------------------------------------------------------
# helpers
# ---------------------------------------------------------------------------

def _legs(s: Sprite, R: int, pairs, elev: float):
    """pairs: iterable of (x_top, y_top, x_bot, y_bot, r_top, r_bot)."""
    for i, (x0, y0, x1, y1, r0, r1) in enumerate(pairs):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=elev - i * 0.02)
    return s


# ---------------------------------------------------------------------------
# plans
# ---------------------------------------------------------------------------

def quadruped(s: Sprite, R: int, *, cx, cy, body_w, body_h, head_dx, head_dy,
              head_r, leg_len, leg_r=2.0, tail_len=0.0, tail_rise=0.0,
              stoop=0.0, elev=0.4, shoulder=0.0):
    """Four-legged. `stoop` rotates the body and drops the head: a stoop of 0
    reads alert, 0.3 reads hunched, 0.6 reads collapsed."""
    s.add(ellipse(R, cx, cy, body_w, body_h, rot=-stoop * 0.5), elevation=elev)
    if shoulder:
        s.add(ellipse(R, cx + head_dx * 0.45, cy - shoulder, body_w * 0.42,
                      body_h * 0.95), elevation=elev + 0.2)
    hx, hy = cx + head_dx, cy + head_dy + stoop * head_r * 1.4
    s.add(ellipse(R, hx, hy, head_r, head_r * 0.85), elevation=elev + 0.12)

    foot = cy + body_h + leg_len
    sign = 1.0 if head_dx < 0 else -1.0
    _legs(s, R, [
        (cx + sign * body_w * 0.55, cy + body_h * 0.6, cx + sign * body_w * 0.58, foot, leg_r, leg_r * 0.8),
        (cx + sign * body_w * 0.18, cy + body_h * 0.7, cx + sign * body_w * 0.22, foot - 0.6, leg_r * 0.85, leg_r * 0.7),
        (cx - sign * body_w * 0.30, cy + body_h * 0.7, cx - sign * body_w * 0.34, foot - 0.4, leg_r * 0.9, leg_r * 0.75),
        (cx - sign * body_w * 0.62, cy + body_h * 0.6, cx - sign * body_w * 0.66, foot, leg_r, leg_r * 0.8),
    ], elev - 0.2)

    if tail_len:
        tx = cx - head_dx * 1.15
        s.add(capsule(R, tx, cy + body_h * 0.2, tx - head_dx * 0.1 + (-sign * tail_len),
                      cy - tail_rise, leg_r * 0.7, leg_r * 0.25), elevation=elev - 0.25)
    return s


def serpentine(s: Sprite, R: int, *, points, thick_start, thick_end, head_r,
               elev=0.4, crossing=False):
    """A body defined by a polyline. `crossing=True` lifts the later segments
    so a self-crossing loop resolves which strand is in front."""
    n = len(points)
    for i in range(n - 1):
        t0, t1 = i / (n - 1), (i + 1) / (n - 1)
        r0 = thick_start + (thick_end - thick_start) * t0
        r1 = thick_start + (thick_end - thick_start) * t1
        lift = (0.16 * t0) if crossing else 0.0
        s.add(capsule(R, *points[i], *points[i + 1], r0, r1), elevation=elev + lift)
    hx, hy = points[0]
    s.add(ellipse(R, hx, hy, head_r, head_r * 0.8), elevation=elev + 0.3)
    return s


def avian(s: Sprite, R: int, *, cx, cy, body_w, body_h, span, sweep,
          wing_droop=0.0, head_dx=-4.0, head_r=3.0, tail_len=0.0,
          asym=0.0, elev=0.4, airborne=False, leg_len=0.0):
    """Winged. `span` is half-width, `sweep` how far back the tips trail,
    `asym` shortens the right wing so the two read differently."""
    s.add(ellipse(R, cx, cy, body_w, body_h, rot=-0.1), elevation=elev)
    s.add(ellipse(R, cx + head_dx, cy - head_r * 0.4, head_r, head_r * 0.85),
          elevation=elev + 0.15)

    left = [(cx, cy - body_h * 0.4), (cx - span, cy - body_h - sweep * 0.4),
            (cx - span * 0.9, cy - body_h * 0.1 + wing_droop), (cx, cy + body_h * 0.2)]
    right_span = span * (1.0 - asym)
    right = [(cx, cy - body_h * 0.4), (cx + right_span, cy - body_h - sweep * 0.4),
             (cx + right_span * 0.9, cy - body_h * 0.1 + wing_droop), (cx, cy + body_h * 0.2)]
    s.add(polygon(R, left), elevation=elev - 0.12)
    s.add(polygon(R, right), elevation=elev - 0.16)

    if tail_len:
        s.add(polygon(R, [(cx + body_w * 0.6, cy), (cx + body_w * 0.6 + tail_len, cy - 2.0),
                          (cx + body_w * 0.6 + tail_len, cy + 2.4), (cx + body_w * 0.6, cy + 1.2)]),
              elevation=elev - 0.2)
    if leg_len and not airborne:
        for dx in (-body_w * 0.25, body_w * 0.2):
            s.add(capsule(R, cx + dx, cy + body_h * 0.7, cx + dx, cy + body_h + leg_len, 1.3, 1.0),
                  elevation=elev - 0.25)
    return s


def columnar(s: Sprite, R: int, *, cx, base_y, columns, elev=0.5):
    """A bundle of vertical prisms of differing heights — basalt jointing,
    rebar cage. `columns` is (dx, height, width)."""
    for i, (dx, h, w) in enumerate(columns):
        s.add(column(R, cx + dx, base_y - h, base_y, w), elevation=elev + i * 0.02)
    return s


def arch(s: Sprite, R: int, *, cx, base_y, width, height, thickness, elev=0.5,
         lean=0.0):
    """An arch enclosing visible negative space — the silhouette has a hole."""
    s.add(arc_band(R, cx + lean, base_y - height * 0.15, width * 0.5, thickness, 182, 358),
          elevation=elev)
    for sx in (-1, 1):
        s.add(capsule(R, cx + sx * width * 0.5 + lean * 0.5, base_y - height * 0.15,
                      cx + sx * width * 0.5, base_y, thickness * 0.55, thickness * 0.75),
              elevation=elev - 0.05)
    return s


def aperture(s: Sprite, R: int, *, cx, cy, outer_r, thickness, elev=0.6,
             gap_from=None, gap_to=None):
    """A ragged ring framing a body — Duskwarden's mandorla. Leaves the ring
    interior empty so the caller can fill it (or deliberately not)."""
    if gap_from is None:
        s.add(arc_band(R, cx, cy, outer_r, thickness, 0, 359.9), elevation=elev)
    else:
        s.add(arc_band(R, cx, cy, outer_r, thickness, gap_to, gap_from), elevation=elev)
    return s


def twin_fused(s: Sprite, R: int, *, cx, cy, sep, body_w, body_h, elev=0.45,
               seam=True, mismatch=0.0):
    """Two masses joined at a seam. `mismatch` makes the halves disagree in
    size, which is what sells 'it stopped being one thing'."""
    for sx, scale in ((-1, 1.0), (1, 1.0 - mismatch)):
        s.add(ellipse(R, cx + sx * sep * 0.5, cy, body_w * scale, body_h * scale),
              elevation=elev - (0.0 if sx < 0 else 0.04))
    if seam:
        s.add(polygon(R, [(cx - 1.2, cy - body_h * 0.9), (cx + 1.2, cy - body_h * 0.75),
                          (cx + 1.2, cy + body_h * 0.8), (cx - 1.2, cy + body_h * 0.95)]),
              elevation=elev + 0.25)
    return s


def suspended(s: Sprite, R: int, *, cx, cy, body_w, body_h, fray_depth,
              head_dx=-5.0, head_r=3.6, elev=0.45):
    """A body whose lower half frays away instead of reaching the ground."""
    s.add(ellipse(R, cx, cy, body_w, body_h), elevation=elev)
    s.add(ellipse(R, cx + head_dx, cy - body_h * 0.5, head_r, head_r * 0.85),
          elevation=elev + 0.15)
    steps = 5
    for i in range(steps):
        t = (i + 1) / steps
        w = body_w * (1.0 - 0.72 * t)
        s.add(ellipse(R, cx + (t * 1.2), cy + body_h * 0.7 + fray_depth * t, w, body_h * 0.28),
              elevation=elev - 0.1 - t * 0.2)
    return s


def bulwark(s: Sprite, R: int, *, cx, base_y, width, height, elev=0.5,
            buttress_r=3.4, head_sunk=0.0):
    """Wider than tall, front-heavy, forelimbs planted as buttresses."""
    s.add(polygon(R, [(cx - width * 0.5, base_y), (cx - width * 0.42, base_y - height),
                      (cx + width * 0.40, base_y - height * 0.86), (cx + width * 0.5, base_y)]),
          elevation=elev)
    s.add(ellipse(R, cx, base_y - height * 0.45, width * 0.46, height * 0.42), elevation=elev + 0.1)
    s.add(ellipse(R, cx - width * 0.40, base_y - height * 0.30 + head_sunk,
                  width * 0.15, height * 0.22), elevation=elev - 0.05)
    for sx in (-0.34, 0.30):
        s.add(capsule(R, cx + width * sx, base_y - height * 0.35,
                      cx + width * sx * 1.1, base_y, buttress_r, buttress_r * 0.85),
              elevation=elev - 0.15)
    return s


def radiant(s: Sprite, R: int, *, cx, cy, core_r, petals, petal_len,
            petal_w, elev=0.5, stunt=()):
    """A core with plates radiating outward — censer, monstrance, scree mane.
    `stunt` lists petal indices to shorten, which breaks the symmetry."""
    s.add(ellipse(R, cx, cy, core_r, core_r * 0.95), elevation=elev)
    for i in range(petals):
        ang = -90 + (360.0 / petals) * i
        length = petal_len * (0.55 if i in stunt else 1.0)
        rad = math.radians(ang)
        tipx, tipy = cx + math.cos(rad) * (core_r + length), cy + math.sin(rad) * (core_r + length)
        basex, basey = cx + math.cos(rad) * core_r * 0.9, cy + math.sin(rad) * core_r * 0.9
        perp = math.radians(ang + 90)
        ox, oy = math.cos(perp) * petal_w * 0.5, math.sin(perp) * petal_w * 0.5
        s.add(polygon(R, [(basex + ox, basey + oy), (tipx + ox * 0.35, tipy + oy * 0.35),
                          (tipx - ox * 0.35, tipy - oy * 0.35), (basex - ox, basey - oy)]),
              elevation=elev + 0.1 + i * 0.01)
    return s


def stacked_vanes(s: Sprite, R: int, *, cx, cy, spar_len, pairs, span, gap,
                  elev=0.45):
    """A slender spar carrying several vane-pairs in a descending column —
    nothing touches the ground."""
    s.add(capsule(R, cx - spar_len * 0.5, cy, cx + spar_len * 0.5, cy + 2.0, 2.2, 1.4),
          elevation=elev + 0.2)
    for i in range(pairs):
        vy = cy + gap * (i + 1)
        w = span * (1.0 - 0.13 * i)
        for sx in (-1, 1):
            s.add(polygon(R, [(cx, vy - 1.0), (cx + sx * w, vy - gap * 0.45),
                              (cx + sx * w * 0.85, vy + gap * 0.35), (cx, vy + 1.2)]),
                  elevation=elev - i * 0.05)
    return s


def chain_segments(s: Sprite, R: int, *, path, seg_r, count, mane=0.0, elev=0.45):
    """Linked discrete segments along a path, each slightly different — reads
    as *many things* at thumbnail size rather than one body."""
    n = len(path)
    for i in range(count):
        t = i / max(count - 1, 1)
        idx = min(int(t * (n - 1)), n - 2)
        local = t * (n - 1) - idx
        x = path[idx][0] + (path[idx + 1][0] - path[idx][0]) * local
        y = path[idx][1] + (path[idx + 1][1] - path[idx][1]) * local
        r = seg_r * (0.82 + 0.3 * ((i * 7) % 5) / 4.0)
        s.add(ellipse(R, x, y, r, r * 0.86, rot=t * 1.2), elevation=elev + i * 0.012)
        if mane:
            for sx in (-1, 1):
                s.add(capsule(R, x, y, x + sx * mane * (0.6 + 0.4 * ((i * 3) % 3) / 2),
                              y + mane * 0.5, r * 0.34, r * 0.12), elevation=elev - 0.1)
    return s


def opened_panels(s: Sprite, R: int, *, cx, cy, core_r, panels, panel_w,
                  panel_h, spread, elev=0.5):
    """Hinged flat panels opened around a small core — an opened reliquary.
    Geometric rather than organic; the silhouette reads as flat plates."""
    s.add(ellipse(R, cx, cy, core_r, core_r), elevation=elev + 0.3)
    for i in range(panels):
        ang = -90 + (360.0 / panels) * i + 45.0 / panels
        rad = math.radians(ang)
        px, py = cx + math.cos(rad) * spread, cy + math.sin(rad) * spread
        s.add(polygon(R, [(px - panel_w * 0.5, py - panel_h * 0.5),
                          (px + panel_w * 0.5, py - panel_h * 0.42),
                          (px + panel_w * 0.5, py + panel_h * 0.5),
                          (px - panel_w * 0.5, py + panel_h * 0.42)]),
              elevation=elev - i * 0.03)
    return s


def mound(s: Sprite, R: int, *, cx, base_y, width, height, elev=0.45,
          facets=3, spur_side=1, spurs=()):
    """A low flat-faceted mass. `spurs` is (t_along, length, width) placed on
    one side only, so it is visibly lopsided."""
    s.add(polygon(R, [(cx - width * 0.5, base_y), (cx - width * 0.34, base_y - height * 0.82),
                      (cx + width * 0.02, base_y - height), (cx + width * 0.38, base_y - height * 0.7),
                      (cx + width * 0.5, base_y)]), elevation=elev)
    for i in range(1, facets):
        t = i / facets
        s.add(polygon(R, [(cx - width * (0.42 - 0.1 * t), base_y - height * 0.25 * t),
                          (cx + width * (0.40 - 0.1 * t), base_y - height * 0.22 * t),
                          (cx + width * 0.30, base_y - height * 0.5 * t),
                          (cx - width * 0.30, base_y - height * 0.55 * t)]),
              elevation=elev + 0.06 * i)
    for t, length, w in spurs:
        sx = cx + spur_side * width * (0.1 + 0.35 * t)
        sy = base_y - height * (0.55 + 0.35 * t)
        s.add(polygon(R, [(sx - w, sy), (sx, sy - length), (sx + w, sy)]),
              elevation=elev + 0.3)
    return s


def bloom(s: Sprite, R: int, *, cx, base_y, stalk_h, bud_r, skirt_w, elev=0.45,
          open_amount=0.0, bow=0.0):
    """A stalked bud with a root skirt. `open_amount` splits the bud into a
    lipped funnel; `bow` bends the stalk under its weight."""
    top = base_y - stalk_h
    s.add(capsule(R, cx, base_y, cx + bow, top, 2.2, 1.7), elevation=elev)
    s.add(ellipse(R, cx - skirt_w * 0.05, base_y - 1.0, skirt_w, 2.4), elevation=elev - 0.15)
    if open_amount <= 0.01:
        s.add(ellipse(R, cx + bow, top, bud_r, bud_r * 1.15), elevation=elev + 0.2)
    else:
        lip = bud_r * (1.0 + open_amount)
        s.add(polygon(R, [(cx + bow - lip, top - bud_r * 0.5),
                          (cx + bow + lip, top - bud_r * 0.25),
                          (cx + bow + bud_r * 0.5, top + bud_r * 0.9),
                          (cx + bow - bud_r * 0.6, top + bud_r * 0.8)]),
              elevation=elev + 0.2)
    return s


def wisp(s: Sprite, R: int, *, cx, cy, core_w, core_h, wings, elev=0.45,
         trail=0.0):
    """A soft-edged core with unequal wings and an unsettled lower body.
    `wings` is (dx, dy, len, w, rot)."""
    s.add(ellipse(R, cx, cy, core_w, core_h), elevation=elev + 0.1)
    for i, (dx, dy, length, w, rot) in enumerate(wings):
        s.add(ellipse(R, cx + dx, cy + dy, length, w, rot=rot), elevation=elev - 0.06 - i * 0.03)
    if trail:
        steps = 4
        for i in range(steps):
            t = (i + 1) / steps
            s.add(ellipse(R, cx + t * 1.4, cy + core_h * 0.8 + trail * t,
                          core_w * (0.7 - 0.45 * t), core_h * 0.32),
                  elevation=elev - 0.15 - t * 0.15)
    return s


def blob(s: Sprite, R: int, *, cx, cy, width, height, lobes=(), elev=0.45):
    """A soft mass built from a main body plus offset lobes. Kept deliberately
    plain: it is a base for signature features, not a finished creature."""
    s.add(ellipse(R, cx, cy, width, height), elevation=elev)
    for i, (dx, dy, w, h) in enumerate(lobes):
        s.add(ellipse(R, cx + dx, cy + dy, w, h), elevation=elev + 0.08 + i * 0.03)
    return s
