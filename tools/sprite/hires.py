"""Render the candidate designs large, for judging form rather than pixels.

A 64px sprite blown up 4x is still 64px of information — you can see the
blocks and not the drawing. That is the wrong tool for choosing between five
designs, and it is what the drafts were first delivered as.

The way out is that none of these creatures is pixel art underneath. Every
one is analytic geometry — ellipses, capsules, polygons and arcs evaluated
against a coordinate grid — and `canvas._grid(res)` already builds that grid
at `res * SS` before downsampling. So the identical design can be rasterised
at any resolution, and at 768 the drawing is the drawing rather than a
staircase.

Nothing is re-authored to do it. The draft modules say `R = 64` and place
every feature in 64-space, so this scales the primitives underneath them:
`res` and every coordinate argument are multiplied by K on the way in. The
patch has to land BEFORE the draft modules are imported, because they do
`from ..canvas import ellipse` and bind the function object at import time.

    python -m tools.sprite.hires                 # every family at 768
    python -m tools.sprite.hires chronarch       # one family
    python -m tools.sprite.hires --scale 16      # 1024px

Writes review/<family>/hires/<n>_<name>.png plus a per-family sheet. These
are review artefacts only — the shipped sprites are still whatever
`tools.sprite.build` renders at the authored resolution, and this module is
never imported by it.
"""
from __future__ import annotations

import argparse
import sys
from pathlib import Path

import numpy as np
from PIL import Image

from . import canvas as cv

ROOT = Path(__file__).resolve().parents[2]
REVIEW = ROOT / "review"

#: Primitive name -> indices of positional args that are lengths in res-space.
#: `res` is always arg 0 and is handled separately.
_COORD_ARGS = {
    "ellipse": (1, 2, 3, 4),       # cx, cy, rx, ry   (rot is an angle: not scaled)
    "capsule": (1, 2, 3, 4, 5, 6),  # x0, y0, x1, y1, r0, r1
    "arc_band": (1, 2, 3, 4),      # cx, cy, radius, thickness  (a0, a1 are angles)
    "column": (1, 2, 3, 4),        # cx, top, bottom, width
}


#: True while a scaled primitive is running, so a primitive that is built out
#: of another one does not get scaled twice. `column` is a `polygon`, and with
#: both patched a draft using it asked for a 36864x36864 grid and died trying
#: to allocate 1.27 GiB. Only one family used `column`, so four rendered fine
#: and the fifth failed — the kind of bug a partial success hides.
_inside = False


def patch(k: int) -> None:
    """Scales every drawing primitive by `k`. Call before importing drafts."""
    for name, idx in _COORD_ARGS.items():
        original = getattr(cv, name)

        def scaled(*args, _f=original, _idx=idx, **kw):
            global _inside
            if _inside:
                return _f(*args, **kw)
            args = list(args)
            args[0] = int(round(args[0] * k))          # res
            for i in _idx:
                if i < len(args) and args[i] is not None:
                    args[i] = args[i] * k
            _inside = True
            try:
                return _f(*args, **kw)
            finally:
                _inside = False

        setattr(cv, name, scaled)

    # polygon takes a point list rather than loose coordinates.
    _poly = cv.polygon

    def polygon(res, points, _f=_poly):
        global _inside
        if _inside:
            return _f(res, points)
        _inside = True
        try:
            return _f(int(round(res * k)), [(x * k, y * k) for x, y in points])
        finally:
            _inside = False

    cv.polygon = polygon

    # The Sprite the parts are added to has to match the grid they were drawn on.
    _Sprite = cv.Sprite

    def Sprite(res, *a, _S=_Sprite, **kw):
        return _S(int(round(res * k)), *a, **kw)

    cv.Sprite = Sprite

    # Eyes are stamped in res-space after shading, so they scale too.
    from . import creature as cr
    _Eye = cr.Eye

    def Eye(x, y, r=1.0, _E=_Eye):
        return _E(x * k, y * k, r * k)

    cr.Eye = Eye


def sheet(images: list[Image.Image], pad: int = 24) -> Image.Image:
    w, h = images[0].width, images[0].height
    out = Image.new("RGBA", (len(images) * (w + pad) + pad, h + pad * 2), (108, 108, 116, 255))
    for i, im in enumerate(images):
        out.alpha_composite(im, (pad + i * (w + pad), pad))
    return out


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("family", nargs="?")
    ap.add_argument("--scale", type=int, default=12, help="multiplier on the authored size")
    args = ap.parse_args()

    patch(args.scale)

    # Imported only after the patch, so the drafts bind the scaled primitives.
    from . import draft as d
    d.load()
    if not d.DRAFTS:
        print("no drafts registered", file=sys.stderr)
        return 1

    families = [args.family] if args.family else sorted(d.DRAFTS)
    for fam in families:
        if fam not in d.DRAFTS:
            print(f"unknown family '{fam}'; have {', '.join(sorted(d.DRAFTS))}", file=sys.stderr)
            return 1

        out = REVIEW / fam / "hires"
        out.mkdir(parents=True, exist_ok=True)
        images, fills = [], []
        for i, (name, fn, _why) in enumerate(d.DRAFTS[fam], start=1):
            art = fn()
            rgba, _ = art.render()
            img = Image.fromarray(rgba, mode="RGBA")
            img.save(out / f"{i}_{name}.png")
            images.append(img)

            # The black fill, at the same size. This is the actual design test
            # — validate compares silhouettes, not colour — and it is the one
            # view where a shape cannot hide behind shading or a palette.
            sil = art.sprite.silhouette()
            flat = np.zeros((*sil.shape, 4), dtype=np.uint8)
            flat[sil] = (24, 22, 28, 255)
            fill = Image.fromarray(flat, mode="RGBA")
            fill.save(out / f"{i}_{name}_fill.png")
            fills.append(fill)
            print(f"  {fam} {i}. {name:<22} {img.width}x{img.height}")

        sheet(images).save(out / f"{fam}_sheet.png")
        sheet(fills).save(out / f"{fam}_sheet_fill.png")
        print(f"{fam}: {len(images)} at {images[0].width}px -> {out}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
