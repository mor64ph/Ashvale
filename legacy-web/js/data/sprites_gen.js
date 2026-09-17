/* Ashvale — procedural 16x16 sprite generator (Stage B).
 * Draws a bespoke-looking pixel sprite for every species that has no hand-authored
 * `px` yet (the 61 generated Wyldkin). Pure logic — deterministic per species id,
 * so the browser and the headless preview harness produce identical art. No canvas
 * here: it only builds the same {pal, px} shape the hand-drawn sprites use, which
 * A.Gfx._pix renders. Runs after sprites.js so it never clobbers a hand-drawn sprite. */
'use strict';

(function () {
  var W = A.data.wyldkin, TC = A.data.types.colors;

  // ---- colour helpers -------------------------------------------------
  function h2r(h) { h = h.replace('#', ''); return [parseInt(h.slice(0, 2), 16), parseInt(h.slice(2, 4), 16), parseInt(h.slice(4, 6), 16)]; }
  function r2h(c) { return '#' + c.map(function (v) { v = Math.max(0, Math.min(255, Math.round(v))); return (v < 16 ? '0' : '') + v.toString(16); }).join(''); }
  function mix(a, b, t) { return [a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t]; }
  var BLACK = [0, 0, 0], WHITE = [255, 255, 255];
  var TYPE_ACCENT = { Ash: '#c4c4cc', Ember: '#ffb24a', Verdant: '#e2e070', Tide: '#bfe6ff', Spark: '#fff2a0', Stone: '#ffcf6a', Gale: '#eef4ff', Umbra: '#c8b0f0', Memory: '#fff0fb' };

  function paletteFor(sp) {
    var m = h2r(sp.color);
    var accHex = TYPE_ACCENT[sp.types[0]] || sp.color;
    var secHex = sp.types[1] ? (TYPE_ACCENT[sp.types[1]] || TC[sp.types[1]]) : '#dfe6a0';
    return {
      o: r2h(mix(m, BLACK, 0.70)),
      d: r2h(mix(m, BLACK, 0.34)),
      m: r2h(m),
      l: r2h(mix(m, WHITE, 0.42)),
      a: accHex,
      g: r2h(mix(h2r(accHex), WHITE, 0.35)),
      b: secHex,
      w: '#ffffff',
      k: r2h(mix(m, BLACK, 0.86))
    };
  }

  // ---- deterministic rng ---------------------------------------------
  function seedOf(s) { var h = 2166136261; for (var i = 0; i < s.length; i++) { h ^= s.charCodeAt(i); h = Math.imul(h, 16777619); } return h >>> 0; }
  function rngFrom(seed) { var s = seed >>> 0; return function () { s ^= s << 13; s >>>= 0; s ^= s >>> 17; s ^= s << 5; s >>>= 0; return (s >>> 0) / 4294967296; }; }

  // ---- pixel toolkit --------------------------------------------------
  var SZ = 16;
  function grid() { var g = []; for (var y = 0; y < SZ; y++) { var r = []; for (var x = 0; x < SZ; x++) r.push('.'); g.push(r); } return g; }
  function inb(x, y) { return x >= 0 && x < SZ && y >= 0 && y < SZ; }
  function put(g, x, y, c) { x = Math.round(x); y = Math.round(y); if (inb(x, y)) g[y][x] = c; }
  function got(g, x, y) { return inb(x, y) ? g[y][x] : '.'; }
  // symmetric put: mirror across the vertical centre (x and 15-x)
  function sym(g, x, y, c) { put(g, x, y, c); put(g, SZ - 1 - x, y, c); }
  function ell(g, cx, cy, rx, ry, c) { for (var y = 0; y < SZ; y++) for (var x = 0; x < SZ; x++) { var dx = (x - cx) / rx, dy = (y - cy) / ry; if (dx * dx + dy * dy <= 1.02) put(g, x, y, c); } }
  function rect(g, x0, y0, x1, y1, c) { for (var y = y0; y <= y1; y++) for (var x = x0; x <= x1; x++) put(g, x, y, c); }
  var BODY = { m: 1, d: 1, l: 1, a: 1, g: 1, b: 1, k: 1, w: 1 };

  // shade: darken the lowest body pixel of each column, add an upper-left highlight
  function shade(g) {
    for (var x = 0; x < SZ; x++) {
      var low = -1; for (var y = 0; y < SZ; y++) if (g[y][x] === 'm') low = y;
      if (low >= 0) g[low][x] = 'd';
    }
    // find the body mass top so the highlight sits on the "lit" upper-left curve
    var miny = 99, minx = 99;
    for (var yy = 0; yy < SZ; yy++) for (var xx = 0; xx < SZ; xx++) if (g[yy][xx] === 'm') { if (yy < miny) miny = yy; if (xx < minx) minx = xx; }
    if (miny < 90) {
      for (var y2 = miny; y2 < Math.min(SZ, miny + 3); y2++) {
        // leftmost 'm' on this row, nudged in, becomes a light highlight
        for (var x2 = 0; x2 < SZ; x2++) if (g[y2][x2] === 'm') { if (got(g, x2 + 1, y2) === 'm') g[y2][x2 + 1] = 'l'; break; }
      }
    }
  }

  function outline(g) {
    var add = [];
    for (var y = 0; y < SZ; y++) for (var x = 0; x < SZ; x++) {
      if (g[y][x] !== '.') continue;
      if (BODY[got(g, x - 1, y)] || BODY[got(g, x + 1, y)] || BODY[got(g, x, y - 1)] || BODY[got(g, x, y + 1)]) add.push([x, y]);
    }
    for (var i = 0; i < add.length; i++) g[add[i][1]][add[i][0]] = 'o';
  }

  // eyes at a symmetric pair; only land them on body pixels
  function eyes(g, cx, ey, spread, glow) {
    var lx = Math.round(cx - spread), rx = Math.round(cx + spread);
    function eye(px, hx) {
      if (BODY[got(g, px, ey)]) { g[ey][px] = 'k'; if (BODY[got(g, hx, ey)]) g[ey][hx] = glow ? 'g' : 'w'; }
    }
    eye(lx, lx - 1); eye(rx, rx + 1);
  }

  // a scattering of accent pixels above the head (flames / sparks / aura / leaves)
  function crown(g, ctx, cx, topY, kind) {
    var r = ctx.rnd, ch = kind || 'a';
    var picks = ctx.size + 2;
    for (var i = 0; i < picks; i++) {
      var dx = Math.round((r() * 2 - 1) * 4), yy = topY - Math.round(r() * 2);
      if (BODY[got(g, cx + dx, yy + 1)] || got(g, cx + dx, yy + 1) === '.') put(g, cx + dx, yy, ch);
    }
  }

  // ---- shape drawers --------------------------------------------------
  // Each returns { headCx, headEy, eyeSpread } so the caller can set eyes.
  var DRAW = {
    blob: function (g, ctx) {
      var cx = 7.5, cy = 9 - ctx.size * 0.3, rx = 4.6 + ctx.size * 0.7, ry = 4.4 + ctx.size * 0.9;
      ell(g, cx, cy, rx, ry, 'm');
      sym(g, 5, Math.min(15, Math.round(cy + ry)), 'm');            // little feet
      return { headCx: cx, headEy: Math.round(cy - 0.5), eyeSpread: 2 + ctx.size };
    },
    beast: function (g, ctx) {
      var s = ctx.size;
      // body
      ell(g, 8, 10 - s * 0.2, 5 + s * 0.5, 3.4 + s * 0.5, 'm');
      // head
      ell(g, 8, 5.5 - s * 0.2, 3.4 + s * 0.4, 3 + s * 0.3, 'm');
      // ears (triangular)
      sym(g, 5, 2, 'm'); sym(g, 5, 3, 'm'); sym(g, 6, 3, 'm');
      // legs
      rect(g, 3, 13, 4, 14, 'm'); rect(g, 6, 14, 7, 14, 'm'); rect(g, 8, 14, 9, 14, 'm'); rect(g, 11, 13, 12, 14, 'm');
      // tail
      put(g, 14, 10, 'm'); put(g, 14, 9, 'm'); put(g, 13, 10, 'm');
      return { headCx: 8, headEy: 5, eyeSpread: 2 };
    },
    bird: function (g, ctx) {
      var s = ctx.size;
      ell(g, 7.5, 8.5, 3 + s * 0.4, 4 + s * 0.5, 'm');          // body
      ell(g, 7.5, 4.5, 2.6 + s * 0.3, 2.4, 'm');                // head
      // swept wings out to both sides
      sym(g, 3, 7, 'm'); sym(g, 2, 8, 'm'); sym(g, 3, 8, 'm'); sym(g, 2, 9, 'm'); sym(g, 3, 9, 'm'); sym(g, 3, 10, 'm');
      if (s > 0) { sym(g, 1, 8, 'm'); sym(g, 1, 9, 'm'); }
      // beak + feet (accent)
      put(g, 7, 6, 'a'); put(g, 8, 6, 'a');
      put(g, 6, 14, 'a'); put(g, 9, 14, 'a');
      return { headCx: 7.5, headEy: 4, eyeSpread: 2 };
    },
    serpent: function (g, ctx) {
      var s = ctx.size;
      // rearing column
      rect(g, 6, 3, 9, 12, 'm');
      ell(g, 7.5, 4, 2.6 + s * 0.2, 2.4, 'm');                  // head
      // side scales (accent)
      for (var y = 6; y <= 11; y += 2) { sym(g, 4, y, 'a'); }
      // coiled base
      ell(g, 7.5, 13, 4 + s * 0.4, 2.2, 'm');
      return { headCx: 7.5, headEy: 4, eyeSpread: 2 };
    },
    bug: function (g, ctx) {
      var s = ctx.size;
      // slim body
      rect(g, 7, 4, 8, 13, 'm');
      // symmetric wings (two per side)
      ell(g, 4.5, 6.5, 2.4 + s * 0.3, 2.2, 'm'); ell(g, 11.5 - 0.0, 6.5, 2.4 + s * 0.3, 2.2, 'm');
      ell(g, 4.5, 10.5, 2.2, 1.9 + s * 0.2, 'm'); ell(g, 11.5, 10.5, 2.2, 1.9 + s * 0.2, 'm');
      // wing spots
      sym(g, 4, 6, 'a'); sym(g, 4, 10, 'a');
      // antennae
      sym(g, 6, 2, 'a'); sym(g, 5, 1, 'a');
      return { headCx: 7.5, headEy: 4, eyeSpread: 1 };
    },
    golem: function (g, ctx) {
      var s = ctx.size;
      rect(g, 4, 4, 11, 13, 'm');                               // blocky torso
      rect(g, 5, 2, 10, 3, 'm');                                // brow slab
      // arms
      rect(g, 2, 6, 3, 11, 'm'); rect(g, 12, 6, 13, 11, 'm');
      // feet
      rect(g, 4, 14, 6, 14, 'm'); rect(g, 9, 14, 11, 14, 'm');
      // cracks / runes (accent)
      sym(g, 5, 9, 'a'); sym(g, 6, 11, 'a');
      return { headCx: 7.5, headEy: 6, eyeSpread: 2 };
    },
    mound: function (g, ctx) {
      var s = ctx.size;
      // low wide dome
      ell(g, 7.5, 12, 6.2 + s * 0.4, 4.2 + s * 0.3, 'm');
      rect(g, 2, 13, 13, 14, 'm');
      // rubble bumps (accent)
      sym(g, 3, 10, 'a'); sym(g, 5, 8, 'a');
      return { headCx: 7.5, headEy: 10, eyeSpread: 2 };
    },
    bloom: function (g, ctx) {
      var s = ctx.size;
      // petals crown (accent)
      ell(g, 7.5, 3.5, 3.2 + s * 0.3, 2.2, 'b');
      sym(g, 4, 3, 'b'); sym(g, 5, 2, 'a');
      put(g, 7, 3, 'a'); put(g, 8, 3, 'a');
      // stem
      rect(g, 7, 5, 8, 7, 'm');
      // body
      ell(g, 7.5, 10.5, 4.6 + s * 0.5, 3.8 + s * 0.5, 'm');
      put(g, 4, 14, 'm'); put(g, 11, 14, 'm');
      return { headCx: 7.5, headEy: 9, eyeSpread: 2 };
    },
    wisp: function (g, ctx) {
      var s = ctx.size;
      // floating orb
      ell(g, 7.5, 6.5, 3.4 + s * 0.4, 3.6 + s * 0.4, 'm');
      // trailing tail
      sym(g, 6, 11, 'm'); sym(g, 6, 12, 'm'); put(g, 7, 13, 'm'); put(g, 8, 13, 'm'); put(g, 8, 14, 'm');
      // aura dots (accent)
      sym(g, 2, 5, 'a'); sym(g, 3, 9, 'a'); sym(g, 12, 4, 'g');
      return { headCx: 7.5, headEy: 6, eyeSpread: 2 };
    },
    fish: function (g, ctx) {
      var s = ctx.size;
      ell(g, 7, 9, 5 + s * 0.5, 3.2 + s * 0.4, 'm');            // body (teardrop-ish)
      // tail fin
      put(g, 13, 7, 'm'); put(g, 14, 6, 'm'); put(g, 13, 9, 'm'); put(g, 14, 11, 'm'); put(g, 13, 11, 'm'); put(g, 13, 8, 'm'); put(g, 13, 10, 'm');
      // dorsal fin (accent)
      put(g, 6, 5, 'a'); put(g, 7, 5, 'a'); put(g, 8, 5, 'a'); put(g, 7, 4, 'a');
      // lower fin
      put(g, 6, 12, 'a'); put(g, 7, 12, 'a');
      return { headCx: 4, headEy: 9, eyeSpread: 1 };
    }
  };

  function drawSpecies(id, sp) {
    var ctx = { rnd: rngFrom(seedOf(id)), size: sizeOf(id, sp), type: sp.types[0], sec: sp.types[1] || null, shape: sp.shape };
    var g = grid();
    var drawer = DRAW[sp.shape] || DRAW.blob;
    var info = drawer(g, ctx);
    shade(g);
    eyes(g, info.headCx, info.headEy, info.eyeSpread, ctx.type === 'Umbra' || ctx.type === 'Memory');
    // type flair above the head
    var flair = { Ember: 'a', Spark: 'a', Verdant: 'b', Gale: 'l', Umbra: 'g', Memory: 'g', Tide: 'a', Stone: 'a' }[ctx.type] || 'a';
    if (sp.shape !== 'bloom' && sp.shape !== 'bug' && sp.shape !== 'mound') crown(g, ctx, Math.round(info.headCx), Math.max(1, info.headEy - 2), flair);
    outline(g);
    return { pal: paletteFor(sp), px: g.map(function (r) { return r.join(''); }) };
  }

  // infer evolutionary size: base=0, mid=1, final/single=2
  var evolvesInto = {}; for (var k in W) if (W[k].evo) evolvesInto[W[k].evo.to] = k;
  function sizeOf(id, sp) {
    var isEvolved = !!evolvesInto[id], willEvolve = !!sp.evo;
    if (willEvolve && !isEvolved) return 0;       // base
    if (willEvolve && isEvolved) return 1;        // mid
    return 2;                                     // final or single-stage
  }

  var made = 0;
  for (var id in W) {
    var sp = W[id];
    if (sp.px) continue;                          // keep hand-authored art
    var r = drawSpecies(id, sp);
    sp.pal = r.pal; sp.px = r.px;
    made++;
  }
  A.data._genSpriteCount = made;
})();
