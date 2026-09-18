shader_type canvas_item;

// Post-process over the world: the per-map ambient wash, the time of day, a
// vignette, and whatever is falling out of the sky.
//
// This is the thing the move off Canvas 2D was for. The vignette and the ash
// were impossible in Canvas 2D, so the basin read as a tile grid rather than
// as somewhere a smelter had recently poisoned.
//
// Everything is driven off SCREEN_UV quantised to the game's 384x216 grid.
// The stretch mode is canvas_items, which renders at the *window* resolution
// and scales canvas items up — so an unquantised effect lands on window pixels
// and produces gradients and specks finer than any sprite, which reads as a
// video filter laid over pixel art rather than part of it.

uniform sampler2D screen_tex : hint_screen_texture, filter_nearest;

uniform vec2 grid = vec2(384.0, 216.0);

// The per-map ambient wash, composited exactly as the legacy build did it:
// a translucent colour laid over the scene, not a multiply. Deliberately not
// source_color, which would sRGB-convert the value and darken the wash well
// past what the authored number says.
uniform vec3 wash = vec3(0.12, 0.11, 0.16);
uniform float wash_amount : hint_range(0.0, 1.0) = 0.12;

// The time of day, laid over the map's own wash rather than replacing it, then
// a brightness multiply. Two passes because the authored ambient is a hue the
// map should keep at every hour, while dusk and night are a hue *and* a loss
// of light, and tinting alone cannot darken.
uniform vec3 sky = vec3(1.0);
uniform float sky_amount : hint_range(0.0, 1.0) = 0.0;
uniform float exposure : hint_range(0.0, 2.0) = 1.0;

uniform float vignette : hint_range(0.0, 1.0) = 0.40;

// Precipitation, off by default: interiors should not snow. The same mote
// field draws ash and rain — a drifting round speck and a fast vertical streak
// are the same primitive at different shapes, speeds and densities.
uniform float precip : hint_range(0.0, 1.0) = 0.0;
uniform vec3 precip_colour = vec3(0.86, 0.82, 0.78);
uniform float precip_speed = 0.05;
uniform float precip_cells = 26.0;
uniform float precip_density : hint_range(0.0, 1.0) = 0.045;
uniform vec2 precip_shape = vec2(0.085, 0.085);
uniform float precip_sway = 0.22;

float hash21(vec2 p) {
	return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

// One layer of sparse motes on a hashed cell grid, falling and swaying.
float motes(vec2 uv, float t, float cells, float density, vec2 shape) {
	vec2 g = vec2(uv.x * cells, uv.y * cells * 0.6 + t);
	vec2 id = floor(g);
	vec2 f = fract(g);

	float h = hash21(id);
	float present = step(1.0 - density, h);

	vec2 c = vec2(hash21(id + 1.3), hash21(id + 7.7));
	c.x += sin(t * 3.1 + h * 6.28318) * precip_sway;

	// A hard edge, not a smoothstep falloff. A soft blob spread over a few
	// quantised cells reads as blur against sprites that have none, and only
	// its centre pixel ends up bright enough to see anyway.
	float d = length((f - c) / shape);
	return present * (1.0 - step(1.0, d)) * (0.55 + 0.45 * h);
}

void fragment() {
	vec2 quv = floor(SCREEN_UV * grid) / grid;

	vec3 col = texture(screen_tex, SCREEN_UV).rgb;

	col = mix(col, wash, wash_amount);
	col = mix(col, sky, sky_amount);
	col *= exposure;

	// Radial falloff, widened on x so a 16:9 frame darkens evenly rather than
	// pinching at the sides.
	vec2 d = (quv - vec2(0.5)) * vec2(1.05, 1.0);
	col *= clamp(1.0 - vignette * dot(d, d) * 2.6, 0.0, 1.0);

	// Added after the grade, not before it: rain and ash are lit by the sky
	// rather than by the scene, so they stay legible at night instead of
	// going out with everything else.
	if (precip > 0.001) {
		float t = TIME * precip_speed;
		float a = motes(quv, t, precip_cells, precip_density, precip_shape) * 0.75
		        + motes(quv + vec2(3.7, 1.9), t * 1.7, precip_cells * 1.54,
		                precip_density * 0.62, precip_shape * 0.85) * 0.45;
		col += precip_colour * a * precip;
	}

	COLOR = vec4(col, 1.0);
}
