"""Mechanical enforcement of design/00-ART-DIRECTION.md.

The legacy roster's faults were all *checkable*, and none of them were checked:

  - 26 of 31 evolution lines never changed silhouette
  - 18 creatures shared one shape template
  - a final form was often its stage-1 at larger scale (Infernat = Cindermouse)

Every one of those would have been caught by `evolution_change()` or
`roster_uniqueness()` below. The point of this module is that "don't look like
a cheap copy" stops being a matter of taste and becomes a build failure.

Comparison is *scale-invariant*: silhouettes are cropped to their bounding box
and resampled to a common grid before being compared. That is essential —
otherwise "same shape, 20% bigger" reads as a different silhouette, which is
precisely the legacy mistake.
"""
from __future__ import annotations

from dataclasses import dataclass

import numpy as np

NORM = 32           # comparison grid
SAME_SHAPE = 0.86   # IoU at or above this == effectively the same silhouette
EVO_MAX = 0.80      # consecutive stages must differ more than this
ASYM_MAX = 0.94     # mirror-IoU at or above this == too symmetric


@dataclass
class Finding:
    severity: str    # "error" | "warn"
    rule: str
    message: str

    def __str__(self) -> str:
        tag = "ERROR" if self.severity == "error" else "warn "
        return f"  [{tag}] {self.rule}: {self.message}"


def normalise(mask: np.ndarray, size: int = NORM) -> np.ndarray:
    """Crop to content, then nearest-resample to a `size` grid."""
    ys, xs = np.nonzero(mask)
    if len(ys) == 0:
        return np.zeros((size, size), dtype=bool)
    crop = mask[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    h, w = crop.shape
    yi = (np.arange(size) * h // size).clip(0, h - 1)
    xi = (np.arange(size) * w // size).clip(0, w - 1)
    return crop[yi][:, xi]


def iou(a: np.ndarray, b: np.ndarray) -> float:
    union = np.logical_or(a, b).sum()
    if union == 0:
        return 1.0
    return float(np.logical_and(a, b).sum() / union)


def asymmetry(mask: np.ndarray) -> float:
    """0 == perfectly mirror-symmetric, higher == more asymmetric."""
    n = normalise(mask)
    return 1.0 - iou(n, n[:, ::-1])


def check_asymmetry(species_id: str, stage: int, mask: np.ndarray) -> list[Finding]:
    """design/00 section 3.2 — asymmetry is mandatory above stage 1."""
    if stage < 2:
        return []
    mirror = iou(normalise(mask), normalise(mask)[:, ::-1])
    if mirror >= ASYM_MAX:
        return [Finding(
            "error", "asymmetry",
            f"{species_id} (stage {stage}) is {mirror:.0%} mirror-symmetric; "
            f"design/00 s3.2 requires an asymmetric feature above stage 1",
        )]
    return []


def check_evolution_change(line: list[tuple[str, np.ndarray]]) -> list[Finding]:
    """design/00 section 3.1 — evolution must break silhouette.

    Scale-invariant by construction, so a bigger-but-identical form fails.
    """
    findings: list[Finding] = []
    for i in range(len(line) - 1):
        a_id, a_mask = line[i]
        b_id, b_mask = line[i + 1]
        score = iou(normalise(a_mask), normalise(b_mask))
        if score > EVO_MAX:
            findings.append(Finding(
                "error", "evolution-silhouette",
                f"{a_id} -> {b_id} silhouettes are {score:.0%} identical "
                f"(scale-invariant); evolution must be more than a size bump",
            ))
    return findings


def check_roster_uniqueness(masks: dict[str, np.ndarray]) -> list[Finding]:
    """Every creature must be distinguishable in black fill (design/00 s3)."""
    findings: list[Finding] = []
    ids = sorted(masks)
    norms = {i: normalise(masks[i]) for i in ids}
    for a_idx, a in enumerate(ids):
        for b in ids[a_idx + 1:]:
            score = iou(norms[a], norms[b])
            if score >= SAME_SHAPE:
                findings.append(Finding(
                    "error", "roster-uniqueness",
                    f"{a} and {b} share {score:.0%} of their silhouette; "
                    f"one of them needs redesigning",
                ))
    return findings


#: Below this many authored creatures a share-of-roster cap is meaningless —
#: 2 of 3 creatures is "67%" but says nothing. Gating it keeps the warning
#: trustworthy instead of training people to ignore the validator.
EYE_DIST_MIN_ROSTER = 20

#: Cap for a *visible* eye type.
EYE_CAP_VISIBLE = 0.25

#: Separate, higher cap for `none`.
#:
#: The rule in design/00 s5 exists to stop the genre's default — two large
#: glossy eyes with a specular highlight — dominating the roster. `none` is the
#: furthest thing from that default: a creature with no findable face is the
#: anti-derivative choice, and for Stone and deep-dwelling species it is a
#: deliberate world-building motif rather than a look.
#:
#: So concentration in `none` does not carry the risk the rule guards against,
#: and holding it to 25% would force visible eyes onto creatures the design
#: docs explicitly specify as faceless. It still gets a ceiling, because a
#: roster that is *mostly* faceless stops reading as a choice.
EYE_CAP_NONE = 0.36


def check_eye_distribution(eyes: dict[str, str]) -> list[Finding]:
    """design/00 section 5 — eye-type concentration limits."""
    if len(eyes) < EYE_DIST_MIN_ROSTER:
        return []
    counts: dict[str, int] = {}
    for e in eyes.values():
        counts[e] = counts.get(e, 0) + 1
    total = len(eyes)
    findings = []
    for eye_type, n in sorted(counts.items(), key=lambda kv: -kv[1]):
        share = n / total
        cap = EYE_CAP_NONE if eye_type == "none" else EYE_CAP_VISIBLE
        if share > cap:
            findings.append(Finding(
                "warn", "eye-distribution",
                f"eye type '{eye_type}' is {share:.0%} of the roster "
                f"({n}/{total}); cap for this type is {cap:.0%}",
            ))
    return findings


#: A roster where nearly everything glows carries no information, which is the
#: same as no emissive pass at all.
GLOW_SHARE_MAX = 0.60

#: Species must not all come out at one brightness either — the spread between
#: the dimmest and brightest lit species is what makes the channel mean
#: something. Measured as dimmest / brightest.
GLOW_FLAT_MAX = 0.55


def peak_glow(emissive: np.ndarray) -> float:
    """The strongest alpha in an emissive map, in 0..1."""
    return float(emissive[:, :, 3].max()) / 255.0


def check_emissive_spread(glow: dict[str, np.ndarray]) -> list[Finding]:
    """design/00 section 7.1 — emissive is a property some creatures have.

    A mask on everything, or one brightness for everyone, would light the
    roster without saying anything about it.
    """
    if len(glow) < EYE_DIST_MIN_ROSTER:
        return []

    peaks = {sid: peak_glow(e) for sid, e in glow.items()}
    lit = [p for p in peaks.values() if p > 0]
    if not lit:
        return [Finding("error", "emissive-spread", "no species carries an emissive map")]

    findings = []
    share = len(lit) / len(peaks)
    if share > GLOW_SHARE_MAX:
        findings.append(Finding(
            "error", "emissive-spread",
            f"{share:.0%} of the roster glows ({len(lit)}/{len(peaks)}); "
            f"lighting everything is the same as lighting nothing",
        ))
    flat = min(lit) / max(lit)
    if flat > GLOW_FLAT_MAX:
        findings.append(Finding(
            "error", "emissive-spread",
            f"dimmest lit species is {flat:.0%} as bright as the brightest; "
            f"type and material are supposed to separate them",
        ))
    return findings


def report(findings: list[Finding]) -> int:
    """Print findings; return the number of errors."""
    errors = [f for f in findings if f.severity == "error"]
    warns = [f for f in findings if f.severity == "warn"]

    if not findings:
        print("  design conformance: OK")
        return 0

    for f in errors:
        print(str(f))
    for f in warns:
        print(str(f))
    print(f"\n  {len(errors)} error(s), {len(warns)} warning(s)")
    return len(errors)
