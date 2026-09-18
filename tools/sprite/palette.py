"""Type-driven palettes, derived from design/00-ART-DIRECTION.md section 8.

A creature's palette is generated from its type(s) plus a material, rather than
picked per creature. That is deliberate: it keeps 100 creatures reading as one
world, and it removes the single biggest source of the legacy build's sameness
(every sprite was the same template with `sp.color` swapped in, so colour was
the ONLY thing distinguishing two creatures that shared a shape).

Here colour is shared and *form* distinguishes — the inverse of the legacy
approach, and the reason the overhaul reads differently.

Palette slots, darkest to lightest:
    out     outline / darkest occlusion
    shadow  core shadow
    base    the material's true midtone
    light   directly-lit surface
    accent  type accent (design 00 section 8)
    hot     emissive / brightest highlight
    eye     eye colour (per eye type)
"""
from __future__ import annotations

from dataclasses import dataclass

# design/00 section 8 — core and accent per type.
TYPE_CORE = {
    "Ash": "#9a9aa6",
    "Ember": "#d0502a",
    "Verdant": "#5fbf5f",
    "Tide": "#4aa3e0",
    "Spark": "#f2d43c",
    "Stone": "#b08a52",
    "Gale": "#cfe0f0",
    "Umbra": "#7a5fa8",
    "Memory": "#e78fd0",
}

TYPE_ACCENT = {
    "Ash": "#c4c4cc",
    "Ember": "#ffb24a",
    "Verdant": "#e2e070",
    "Tide": "#bfe6ff",
    "Spark": "#fff2a0",
    "Stone": "#ffcf6a",
    "Gale": "#eef4ff",
    "Umbra": "#c8b0f0",
    "Memory": "#fff0fb",
}

# design/00 section 6 — a material biases value range and saturation, so the
# same type reads differently on slag vs silt vs membrane.
#   (value_lo, value_hi, saturation_mul, roughness)
# roughness drives dither density in the shader step: high roughness scatters
# more, which is how slag and scree read as matte while water reads as smooth.
MATERIALS = {
    "slag": (0.18, 0.92, 1.00, 0.55),
    "coal": (0.10, 0.80, 1.05, 0.45),
    "ash": (0.30, 0.85, 0.55, 0.70),
    "silt": (0.22, 0.78, 0.75, 0.50),
    "water": (0.35, 1.00, 0.85, 0.10),
    "shale": (0.25, 0.80, 0.60, 0.65),
    "quartz": (0.30, 1.00, 0.70, 0.15),
    "copper": (0.20, 0.95, 1.10, 0.25),
    "ceramic": (0.40, 0.95, 0.35, 0.20),
    "root": (0.20, 0.82, 0.90, 0.60),
    "frond": (0.25, 0.88, 0.95, 0.50),
    "membrane": (0.40, 1.00, 0.65, 0.15),
    "bone": (0.35, 0.95, 0.30, 0.35),
    "soot": (0.05, 0.55, 0.45, 0.60),
    "glass": (0.35, 1.00, 0.60, 0.05),
    "rebar": (0.20, 0.75, 0.80, 0.55),
    "husk": (0.28, 0.85, 0.50, 0.55),
}

# How brightly a surface shows light from within (design/00 section 6, the
# "surface behaviour" column). Burn-line slag and banked coal are defined by
# cracks lit from inside; rebar, bone and silt are not lit by anything.
MATERIAL_GLOW = {
    "slag": 1.00,
    "coal": 0.95,
    "copper": 0.92,
    "ceramic": 0.88,
    "ash": 0.72,
    "glass": 0.72,
    "quartz": 0.62,
    "membrane": 0.55,
    "shale": 0.55,
    "water": 0.52,
    "soot": 0.45,
    "frond": 0.42,
    "root": 0.40,
    "silt": 0.40,
    "husk": 0.38,
    "rebar": 0.35,
    "bone": 0.30,
}

# What kind of light the type emits (design/00 section 8). Ember and Spark own
# light; Verdant and Stone are lit by something else happening to them.
TYPE_GLOW = {
    "Ember": 1.00,
    "Spark": 1.00,
    "Ash": 0.72,
    "Memory": 0.68,
    "Umbra": 0.58,
    "Tide": 0.50,
    "Verdant": 0.45,
    "Stone": 0.42,
    "Gale": 0.42,
}

# design/00 section 7.1 — a stage-3 design must use at least two of the
# renderer features, of which this is one, so finals commit to theirs.
STAGE_GLOW = {1: 0.85, 2: 1.00, 3: 1.15}


def emissive_gain(types: list[str], material: str, stage: int) -> float:
    """How strongly this species' lit pixels burn, in 0..1.

    Material and type are multiplied rather than maxed: a surface that shows
    internal light and a type that produces it are two separate conditions,
    and a creature needs both to glow properly. It is why Corium — Ash typing
    on slag — is luminous while a Gale membrane is a rumour of light.
    """
    return (MATERIAL_GLOW[material]
            * TYPE_GLOW[types[0]]
            * STAGE_GLOW.get(stage, 1.0))


# design/00 section 5 — eye taxonomy. Value is (colour, emissive).
EYE_TYPES = {
    "slit": ("#ffd27a", False),
    "ember": ("#ffb24a", True),
    "occluded": ("#6b6b72", False),
    "compound": ("#1a1016", False),
    "instrument": ("#bfe6ff", False),
    "void": ("#0a060c", False),
    "none": (None, False),
}


def hex_to_rgb(h: str) -> tuple[int, int, int]:
    h = h.lstrip("#")
    return int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16)


def rgb_to_hex(c: tuple[float, float, float]) -> str:
    return "#" + "".join(f"{max(0, min(255, round(v))):02x}" for v in c)


def _mix(a, b, t):
    return tuple(a[i] + (b[i] - a[i]) * t for i in range(3))


def _saturate(rgb, mul):
    """Scale saturation about the pixel's own luma."""
    luma = 0.299 * rgb[0] + 0.587 * rgb[1] + 0.114 * rgb[2]
    return tuple(luma + (rgb[i] - luma) * mul for i in range(3))


@dataclass(frozen=True)
class Palette:
    out: str
    shadow: str
    base: str
    light: str
    accent: str
    hot: str
    eye: str | None
    eye_emissive: bool
    roughness: float
    material: str

    def as_list(self) -> list[str]:
        """Ordered slots, for indexed-colour output and palette-cycle ranges."""
        return [self.out, self.shadow, self.base, self.light, self.accent, self.hot]


def build(types: list[str], material: str, eye: str = "slit") -> Palette:
    """Derive a palette from type(s) + material + eye type.

    Dual types take the PRIMARY's core and the SECONDARY's accent — never a
    50/50 blend, which muddies both (design/00 section 8).
    """
    if material not in MATERIALS:
        raise ValueError(f"unknown material {material!r}; see MATERIALS")
    if eye not in EYE_TYPES:
        raise ValueError(f"unknown eye type {eye!r}; see design/00 section 5")

    primary = types[0]
    if primary not in TYPE_CORE:
        raise ValueError(f"unknown type {primary!r}")

    core = hex_to_rgb(TYPE_CORE[primary])
    accent_type = types[1] if len(types) > 1 else primary
    accent = hex_to_rgb(TYPE_ACCENT.get(accent_type, TYPE_ACCENT[primary]))

    lo, hi, sat, rough = MATERIALS[material]
    core = _saturate(core, sat)

    black, white = (0, 0, 0), (255, 255, 255)
    eye_hex, eye_emis = EYE_TYPES[eye]

    return Palette(
        out=rgb_to_hex(_mix(core, black, 1.0 - lo * 0.55)),
        shadow=rgb_to_hex(_mix(core, black, 0.42)),
        base=rgb_to_hex(core),
        light=rgb_to_hex(_mix(core, white, (hi - 0.5) * 0.62)),
        accent=rgb_to_hex(accent),
        hot=rgb_to_hex(_mix(accent, white, 0.45)),
        eye=eye_hex,
        eye_emissive=eye_emis,
        roughness=rough,
        material=material,
    )
