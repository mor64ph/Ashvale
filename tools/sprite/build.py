"""Render every registered creature and enforce the art direction.

Usage (from the repo root):
    python -m tools.sprite.build             # render + validate
    python -m tools.sprite.build --check     # validate only, no files written
    python -m tools.sprite.build --sheet     # also write a contact sheet

Outputs, per creature, into game/assets/creatures/:
    <id>.png            albedo (indexed-feel RGBA)
    <id>_emissive.png   emissive mask, for the bloom pass (design/00 s7.1)

Exit code is non-zero if any design rule fails, so this is CI-able.
"""
from __future__ import annotations

import argparse
import importlib
import json
import pkgutil
import sys
from pathlib import Path

import numpy as np
from PIL import Image

from . import validate
from .creature import REGISTRY

ROOT = Path(__file__).resolve().parents[2]
OUT_DIR = ROOT / "game" / "assets" / "creatures"
SPECIES_JSON = ROOT / "game" / "data" / "species.json"


def load_creature_modules() -> None:
    """Import every module in tools/sprite/creatures/ so it self-registers."""
    from . import creatures
    for mod in pkgutil.iter_modules(creatures.__path__):
        importlib.import_module(f"{creatures.__name__}.{mod.name}")


def load_species() -> dict:
    if not SPECIES_JSON.exists():
        print(f"error: {SPECIES_JSON} missing — run `node tools/port_data.js` first", file=sys.stderr)
        sys.exit(2)
    return json.loads(SPECIES_JSON.read_text(encoding="utf-8"))


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("--check", action="store_true", help="validate only; write nothing")
    ap.add_argument("--sheet", action="store_true", help="also write a contact sheet")
    args = ap.parse_args()

    load_creature_modules()
    species = load_species()

    if not REGISTRY:
        print("no creatures registered in tools/sprite/creatures/")
        return 0

    print(f"Ashvale sprite build — {len(REGISTRY)} of {len(species)} creatures authored\n")

    rendered: dict[str, tuple[np.ndarray, np.ndarray]] = {}
    masks: dict[str, np.ndarray] = {}
    eyes: dict[str, str] = {}
    findings: list[validate.Finding] = []

    for sid in sorted(REGISTRY):
        if sid not in species:
            findings.append(validate.Finding(
                "error", "unknown-species",
                f"'{sid}' is registered for art but is not in species.json",
            ))
            continue

        art = REGISTRY[sid]()
        sp = species[sid]

        expected = sp["resolution"]
        if art.sprite.res != expected:
            findings.append(validate.Finding(
                "error", "resolution",
                f"{sid} rendered at {art.sprite.res}px but species.json says "
                f"{expected}px (stage {sp['stage']}, isFinal={sp['isFinal']})",
            ))

        rgba, emissive = art.render()
        rendered[sid] = (rgba, emissive)
        masks[sid] = art.sprite.silhouette()
        eyes[sid] = art.eye_type

        findings += validate.check_asymmetry(sid, sp["stage"], masks[sid])

        asym = validate.asymmetry(masks[sid])
        emis_px = int((emissive > 0).sum())
        fill = int(masks[sid].sum())
        print(f"  {sid:<18} {art.sprite.res:>3}px  fill {fill:>5}px  "
              f"asym {asym:>5.2f}  emissive {emis_px:>4}px  eyes {art.eye_type}")

    # --- roster-wide rules ------------------------------------------------
    print()
    findings += validate.check_roster_uniqueness(masks)
    findings += validate.check_eye_distribution(eyes)

    # Evolution lines, but only where every member of the line is authored.
    lines: dict[str, list[str]] = {}
    for sid in masks:
        sp = species[sid]
        root = sid
        guard = 0
        while species[root].get("evolvesFrom") and guard < 10:
            root = species[root]["evolvesFrom"]
            guard += 1
        lines.setdefault(root, [])

    for root in lines:
        chain, cursor, guard = [], root, 0
        while cursor and guard < 10:
            chain.append(cursor)
            cursor = species[cursor].get("evolvesTo")
            guard += 1
        if len(chain) > 1 and all(c in masks for c in chain):
            print(f"  evolution line: {' -> '.join(chain)}")
            for i in range(len(chain) - 1):
                a, b = chain[i], chain[i + 1]
                score = validate.iou(validate.normalise(masks[a]), validate.normalise(masks[b]))
                verdict = "OK" if score <= validate.EVO_MAX else "TOO SIMILAR"
                print(f"      {a} -> {b}: silhouette overlap {score:.0%}  [{verdict}]")
            findings += validate.check_evolution_change([(c, masks[c]) for c in chain])

    print()
    errors = validate.report(findings)

    # --- write ------------------------------------------------------------
    if not args.check and errors == 0:
        OUT_DIR.mkdir(parents=True, exist_ok=True)
        for sid, (rgba, emissive) in rendered.items():
            Image.fromarray(rgba, "RGBA").save(OUT_DIR / f"{sid}.png")
            if (emissive > 0).any():
                Image.fromarray(emissive, "L").save(OUT_DIR / f"{sid}_emissive.png")
        print(f"\n  wrote {len(rendered)} sprite(s) to {OUT_DIR.relative_to(ROOT)}")

        if args.sheet:
            write_sheet(rendered)
    elif errors:
        print("\n  nothing written — fix the errors above first")

    return 1 if errors else 0


def write_sheet(rendered: dict[str, tuple[np.ndarray, np.ndarray]]) -> None:
    """A contact sheet: albedo on top, black-fill silhouette beneath.

    The silhouette row is the point — it is how you eyeball the Silhouette Law
    the way the validator measures it.
    """
    pad, cell = 4, 72
    ids = sorted(rendered)
    w = pad + len(ids) * (cell + pad)
    h = pad + 2 * (cell + pad)
    sheet = Image.new("RGBA", (w, h), (18, 14, 20, 255))

    for i, sid in enumerate(ids):
        rgba, _ = rendered[sid]
        img = Image.fromarray(rgba, "RGBA")
        x = pad + i * (cell + pad) + (cell - img.width) // 2
        sheet.paste(img, (x, pad + (cell - img.height) // 2), img)

        sil = np.zeros((*rgba.shape[:2], 4), dtype=np.uint8)
        opaque = rgba[:, :, 3] > 0
        sil[opaque] = (235, 235, 240, 255)
        sil_img = Image.fromarray(sil, "RGBA")
        sheet.paste(sil_img, (x, pad * 2 + cell + (cell - sil_img.height) // 2), sil_img)

    path = OUT_DIR / "_contact_sheet.png"
    sheet.save(path)
    print(f"  wrote contact sheet to {path.relative_to(ROOT)}")


if __name__ == "__main__":
    sys.exit(main())
