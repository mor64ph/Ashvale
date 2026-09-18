"""Renders every sound effect and music loop into game/assets/audio/.

Usage:
    python -m tools.audio.build            # write the WAVs
    python -m tools.audio.build --check    # verify committed output is current

--check is what CI runs: the WAVs are committed so a fresh clone is playable
without Python, exactly as the creature sprites are, and this proves the
committed files still match the code that claims to generate them.
"""
from __future__ import annotations

import hashlib
import sys
from pathlib import Path

from .music import TRACKS
from .sfx import EFFECTS
from .synth import RATE, write_wav

OUT = Path(__file__).resolve().parents[2] / "game" / "assets" / "audio"


def render_all(check: bool) -> int:
    sfx_dir = OUT / "sfx"
    music_dir = OUT / "music"

    stale: list[str] = []
    total = 0

    def emit(path: Path, samples) -> None:
        nonlocal total
        before = hashlib.sha256(path.read_bytes()).hexdigest() if path.exists() else ""
        size = write_wav(path, samples)
        after = hashlib.sha256(path.read_bytes()).hexdigest()
        total += size
        if check and before != after:
            stale.append(str(path.relative_to(OUT.parents[2])))
        seconds = size / (RATE * 2)
        print(f"  {path.name:<18} {seconds:5.2f}s  {size / 1024:6.1f} KB")

    print(f"sound effects -> {sfx_dir}")
    for name, fn in EFFECTS.items():
        emit(sfx_dir / f"{name}.wav", fn())

    print(f"\nmusic -> {music_dir}")
    for name, fn in TRACKS.items():
        emit(music_dir / f"{name}.wav", fn())

    print(f"\n  {len(EFFECTS)} effects + {len(TRACKS)} tracks, {total / 1024:.0f} KB total")

    if check and stale:
        print("\nERROR: committed audio is out of date; run "
              "`python -m tools.audio.build` and commit:", file=sys.stderr)
        for s in stale:
            print(f"  {s}", file=sys.stderr)
        return 1

    print("\nOK")
    return 0


if __name__ == "__main__":
    raise SystemExit(render_all(check="--check" in sys.argv))
