"""Render candidate creatures for review, without letting them into the game.

The five endgame creatures — the Still Three, Chronarch and Elari's shadow —
are being designed five ways each so one of each can be picked. That is 25
sprites that must be lookable-at and must NOT reach `game/assets/creatures/`,
`species.json` or the shipped roster: the build asserts the roster is exactly
the authored hundred, and a draft leaking into it would fail the port, the
sprite validator and the Godot data check all at once.

So drafts register themselves in a separate table, render to `review/` at the
repo root, and are never imported by `tools.sprite.build`.

    python -m tools.sprite.draft                 # every draft
    python -m tools.sprite.draft stillkeeper     # one family
    python -m tools.sprite.draft --sheet         # + a side-by-side per family

Each family writes review/<family>/<family>_<n>.png at 4x nearest-neighbour,
plus a contact sheet, because a 64px sprite judged at 64px on a modern screen
is judged at the size of a thumbnail.
"""
from __future__ import annotations

import argparse
import importlib
import pkgutil
import sys
from dataclasses import dataclass, field
from pathlib import Path

import numpy as np
from PIL import Image

from .creature import CreatureArt

ROOT = Path(__file__).resolve().parents[2]
REVIEW = ROOT / "review"

#: family -> list of (name, builder, rationale)
DRAFTS: dict[str, list[tuple[str, callable, str]]] = {}


def draft(family: str, rationale: str = ""):
    """Registers one candidate. `family` groups the five variants of a creature."""
    def wrap(fn):
        DRAFTS.setdefault(family, []).append((fn.__name__, fn, rationale or fn.__doc__ or ""))
        return fn
    return wrap


def load() -> None:
    from . import drafts
    for mod in pkgutil.iter_modules(drafts.__path__):
        importlib.import_module(f"{drafts.__name__}.{mod.name}")


def scale(rgba: np.ndarray, factor: int = 4) -> Image.Image:
    img = Image.fromarray(rgba, mode="RGBA")
    return img.resize((img.width * factor, img.height * factor), Image.NEAREST)


def sheet(images: list[Image.Image], labels: list[str]) -> Image.Image:
    """Five across, on a mid grey — a silhouette reads differently on black
    than on white and both lie, so neither is used."""
    if not images:
        raise ValueError("no images to sheet")
    w, h, pad = images[0].width, images[0].height, 12
    out = Image.new("RGBA", (len(images) * (w + pad) + pad, h + pad * 2), (108, 108, 116, 255))
    for i, im in enumerate(images):
        out.alpha_composite(im, (pad + i * (w + pad), pad))
    return out


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("family", nargs="?", help="render only this family")
    ap.add_argument("--sheet", action="store_true", help="also write a per-family contact sheet")
    args = ap.parse_args()

    # Read the registry through the canonical module, not through this one.
    #
    # `python -m tools.sprite.draft` executes this file as `__main__`, while a
    # family module's `from ..draft import draft` imports it a second time
    # under its real name. That is two module objects with two DRAFTS dicts:
    # the decorators fill one, main() read the other, and the tool reported
    # "no drafts registered" with every draft present and correct. build.py is
    # immune only because its REGISTRY lives in creature.py.
    from . import draft as canonical

    canonical.load()
    if not canonical.DRAFTS:
        print("no drafts registered — add modules under tools/sprite/drafts/", file=sys.stderr)
        return 1

    families = [args.family] if args.family else sorted(canonical.DRAFTS)
    for fam in families:
        if fam not in canonical.DRAFTS:
            print(f"unknown family '{fam}'; have {', '.join(sorted(canonical.DRAFTS))}", file=sys.stderr)
            return 1

        out = REVIEW / fam
        out.mkdir(parents=True, exist_ok=True)
        images, labels = [], []
        for i, (name, fn, why) in enumerate(canonical.DRAFTS[fam], start=1):
            art: CreatureArt = fn()
            rgba, _ = art.render()
            img = scale(rgba)
            img.save(out / f"{fam}_{i}_{name}.png")
            images.append(img)
            labels.append(name)
            print(f"  {fam} {i}. {name:<22} {why.strip().splitlines()[0] if why.strip() else ''}")

        if args.sheet:
            sheet(images, labels).save(out / f"{fam}_sheet.png")
        print(f"{fam}: {len(images)} drafts -> {out}")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
