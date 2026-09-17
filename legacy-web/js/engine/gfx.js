/* Shared drawing helpers: text, windows, bars, and procedural sprites.
 * Drawing happens in logical units; core applies a device-scale transform so
 * everything (including text) renders crisp. */
'use strict';

A.Gfx = {
  FONT: '"Consolas", "DejaVu Sans Mono", "Courier New", monospace',
  // Fire Red-inspired palette: bright sky + clean white UI + red accent.
  PAL: {
    ink: '#282820',    // primary text (dark)
    dim: '#686858',    // secondary text (mid grey)
    bone: '#c0b8a0',   // frame / divider lines
    slate: '#f0ede0',  // panel fill (warm cream)
    slate2: '#e0dcc8', // deeper panel fill
    ember: '#c82828',  // primary accent (Fire Red red)
    amber: '#2058d0',  // signal / values (GBA blue)
    void: '#9098a8'    // background (GBA sky grey-blue)
  },

  text(ctx, str, x, y, opts) {
    opts = opts || {};
    const size = opts.size || 8;
    ctx.font = (opts.weight ? opts.weight + ' ' : '') + size + 'px ' + this.FONT;
    ctx.textBaseline = 'top';
    ctx.textAlign = opts.align || 'left';
    const hasSpacing = (opts.spacing != null && 'letterSpacing' in ctx);
    if (hasSpacing) ctx.letterSpacing = opts.spacing + 'px';
    if (opts.outline) {
      ctx.fillStyle = opts.outlineColor || 'rgba(240,237,224,0.9)';
      const o = opts.outlineW || 0.9;
      const d = [[-o, 0], [o, 0], [0, -o], [0, o], [-o, -o], [o, -o], [-o, o], [o, o]];
      for (const p of d) ctx.fillText(str, x + p[0], y + p[1]);
    } else if (opts.shadow !== false) {
      ctx.fillStyle = opts.shadowColor || 'rgba(240,237,224,0.55)';
      ctx.fillText(str, x + 0.7, y + 0.9);
    }
    ctx.fillStyle = opts.color || this.PAL.ink;
    ctx.fillText(str, x, y);
    if (hasSpacing) ctx.letterSpacing = '0px';
    ctx.textAlign = 'left';
  },

  // Word-wrap into lines of at most `maxChars` characters.
  wrap(str, maxChars) {
    const words = String(str).split(' ');
    const lines = [];
    let cur = '';
    for (const w of words) {
      if ((cur + (cur ? ' ' : '') + w).length > maxChars) {
        if (cur) lines.push(cur);
        cur = w;
      } else {
        cur += (cur ? ' ' : '') + w;
      }
    }
    if (cur) lines.push(cur);
    return lines;
  },

  // Fire Red-style window: cream fill, thick dark border, inner highlight/shadow.
  panel(ctx, x, y, w, h, opts) {
    opts = opts || {};
    const P = this.PAL;
    // Outer dark border (2 px)
    ctx.fillStyle = opts.borderColor || '#181810';
    ctx.fillRect(x, y, w, 2); ctx.fillRect(x, y + h - 2, w, 2);
    ctx.fillRect(x, y, 2, h); ctx.fillRect(x + w - 2, y, 2, h);
    // Panel fill
    ctx.fillStyle = opts.fill || P.slate;
    ctx.fillRect(x + 2, y + 2, w - 4, h - 4);
    // Inner highlight: bright top-left edge, shadow bottom-right
    ctx.fillStyle = '#ffffff';
    ctx.fillRect(x + 2, y + 2, w - 4, 1);
    ctx.fillRect(x + 2, y + 2, 1, h - 4);
    ctx.fillStyle = '#b8b0a0';
    ctx.fillRect(x + 2, y + h - 3, w - 4, 1);
    ctx.fillRect(x + w - 3, y + 2, 1, h - 4);
  },

  bar(ctx, x, y, w, h, pct, color) {
    pct = Math.max(0, Math.min(1, pct));
    ctx.fillStyle = '#181810'; ctx.fillRect(x - 1, y - 1, w + 2, h + 2);
    ctx.fillStyle = '#909080'; ctx.fillRect(x, y, w, h);
    ctx.fillStyle = color; ctx.fillRect(x, y, Math.round(w * pct), h);
  },

  hpColor(pct) {
    if (pct > 0.5) return '#38c028';  // GBA green
    if (pct > 0.2) return '#f8d028';  // GBA yellow
    return '#f02828';                  // GBA red
  },

  shadow(ctx, cx, cy, rx, ry, a) {
    ctx.save();
    ctx.fillStyle = 'rgba(0,0,0,' + (a || 0.28) + ')';
    ctx.beginPath(); ctx.ellipse(cx, cy, rx, ry, 0, 0, Math.PI * 2); ctx.fill();
    ctx.restore();
  },

  // ---- Procedural creature sprites -------------------------------------
  creature(ctx, spec, cx, cy, s, opts) {
    opts = opts || {};
    const col = spec.color || '#cccccc';
    const col2 = opts.accent || this._shade(col, -28);
    const hi = this._shade(col, 26);
    const shape = spec.shape || 'blob';
    const flip = opts.flip ? -1 : 1;
    if (opts.shadow !== false) this.shadow(ctx, cx, cy + s * 0.42, s * 0.42, s * 0.13, 0.3);
    // Bespoke pixel-art sprite when available.
    if (spec.px) { this._pix(ctx, spec, cx, cy, s, opts); return; }
    ctx.save();
    ctx.translate(cx, cy);
    ctx.scale(flip, 1);
    const u = s / 16;
    const R = (x, y, w, h, c) => { ctx.fillStyle = c; ctx.fillRect(Math.round(x * u), Math.round(y * u), Math.ceil(w * u), Math.ceil(h * u)); };
    switch (shape) {
      case 'mouse':
        R(-5, -1, 10, 6, col); R(-6, -5, 3, 3, col); R(3, -5, 3, 3, col);
        R(-5, 4, 3, 3, col2); R(2, 4, 3, 3, col2);
        R(-4, 0, 3, 2, hi);
        R(-3, 0, 2, 2, '#141014'); R(1, 0, 2, 2, '#141014'); R(-2, 0, 1, 1, '#fff');
        R(5, 1, 3, 1, col2);
        break;
      case 'moth': case 'wisp':
        if (shape === 'wisp') { ctx.globalAlpha = 0.4; R(-8, -6, 16, 14, hi); ctx.globalAlpha = 1; }
        R(-1, -3, 3, 9, col2);
        R(-7, -4, 6, 6, col); R(1, -4, 6, 6, col);
        R(-6, 1, 5, 5, hi); R(1, 1, 5, 5, hi);
        R(-6, -3, 2, 2, hi); R(3, -3, 2, 2, hi);
        R(-1, -3, 1, 1, '#fff'); R(0, -3, 1, 1, '#fff');
        break;
      case 'bird':
        R(-4, -2, 8, 5, col); R(3, -5, 4, 4, col);
        R(-8, -1, 5, 3, col2); R(-8, -1, 3, 1, hi);
        R(6, -4, 3, 1, '#f2c84a'); R(4, -4, 1, 1, '#141014');
        R(-4, 3, 2, 3, col2); R(0, 3, 2, 3, col2);
        break;
      case 'blob': case 'bloom':
        R(-5, -2, 10, 7, col); R(-4, -5, 8, 4, col); R(-4, -4, 6, 2, hi);
        R(-3, -1, 2, 2, '#141014'); R(1, -1, 2, 2, '#141014');
        if (shape === 'bloom') { R(-6, -7, 3, 3, '#f28fb0'); R(3, -7, 3, 3, '#f28fb0'); R(-1, -8, 3, 3, '#f2d04a'); }
        break;
      case 'rock': case 'stone':
        R(-6, 0, 12, 6, col); R(-4, -4, 8, 5, col2); R(-2, -6, 4, 3, col);
        R(-4, -4, 6, 1, hi);
        R(-3, -1, 2, 2, '#f2c84a'); R(1, -1, 2, 2, '#f2c84a');
        R(-6, -2, 2, 2, this._shade(col, -50)); R(4, 2, 2, 2, this._shade(col, -50));
        break;
      case 'hound':
        R(-6, -2, 11, 6, col); R(4, -5, 5, 5, col);
        R(-6, -2, 9, 1, hi);
        R(-8, 2, 3, 4, col2); R(6, 2, 3, 4, col2);
        R(6, -4, 2, 2, '#f2c84a'); R(3, -6, 2, 2, col);
        R(-8, -3, 3, 2, col2);
        break;
      case 'serpent':
        R(-7, 2, 14, 3, col); R(-7, -1, 8, 3, col); R(-2, -4, 6, 3, col); R(3, -6, 5, 4, col);
        R(3, -6, 5, 1, hi);
        R(6, -5, 2, 2, '#141014');
        break;
      case 'titan':
        R(-7, -6, 14, 12, col); R(-5, -9, 10, 4, col2);
        R(-7, -6, 12, 2, hi);
        R(-4, -3, 3, 3, '#ff5a2a'); R(1, -3, 3, 3, '#ff5a2a');
        R(-6, 3, 3, 4, col2); R(3, 3, 3, 4, col2);
        ctx.globalAlpha = 0.5; R(-9, -9, 18, 18, '#ff7a3a'); ctx.globalAlpha = 1;
        break;
      default:
        R(-5, -4, 10, 9, col);
        R(-3, -1, 2, 2, '#141014'); R(1, -1, 2, 2, '#141014');
    }
    ctx.restore();
  },

  // Render a bespoke bitmap sprite (rows of palette keys; '.'/' ' = clear).
  _pix(ctx, spec, cx, cy, s, opts) {
    const px = spec.px, pal = spec.pal;
    const rows = px.length, cols = px[0].length;
    const grid = Math.max(rows, cols);
    const cell = s / grid;
    const ox = cx - (cols * cell) / 2, oy = cy - (rows * cell) / 2;
    const flip = opts.flip ? -1 : 1;
    ctx.save();
    if (flip < 0) { ctx.translate(cx, 0); ctx.scale(-1, 1); ctx.translate(-cx, 0); }
    for (let r = 0; r < rows; r++) {
      const row = px[r];
      for (let c = 0; c < cols; c++) {
        const ch = row[c];
        if (ch === '.' || ch === ' ') continue;
        const color = pal[ch];
        if (!color) continue;
        ctx.fillStyle = color;
        ctx.fillRect(Math.floor(ox + c * cell), Math.floor(oy + r * cell), Math.ceil(cell), Math.ceil(cell));
      }
    }
    ctx.restore();
  },

  // ---- Overworld humanoid (player + NPCs) ------------------------------
  actor(ctx, x, y, colors, facing, opts) {
    colors = colors || {}; opts = opts || {};
    const hair = colors.hair || '#3a2a1a';
    const skin = colors.skin || '#e0b088';
    const body = colors.body || '#8a5a3a';
    const bodyD = this._shade(body, -26);
    const step = opts.step || 0;
    this.shadow(ctx, x + 8, y + 16, 6, 2, 0.28);
    const R = (dx, dy, w, h, c) => { ctx.fillStyle = c; ctx.fillRect(Math.round(x + dx), Math.round(y + dy), w, h); };
    const OL = (dx, dy, w, h) => { ctx.fillStyle = 'rgba(10,8,12,0.85)'; ctx.fillRect(Math.round(x + dx), Math.round(y + dy), w, h); };
    // legs with a little walk cycle
    OL(3, 12, 4, 4); OL(9, 12, 4, 4);
    R(4, 12 - (step === 1 ? 0 : 0), 3, 4, bodyD);
    R(9, 12, 3, 4, bodyD);
    if (step === 1) { R(4, 12, 3, 3, bodyD); } else if (step === 2) { R(9, 12, 3, 3, bodyD); }
    // body
    OL(2, 6, 12, 8); R(3, 7, 10, 6, body); R(3, 7, 10, 1, this._shade(body, 20));
    // head
    OL(3, 0, 10, 9); R(4, 1, 8, 7, skin);
    // hair
    R(3, 0, 10, 3, hair); R(3, 1, 2, 3, hair); R(11, 1, 2, 3, hair);
    if (facing === 'down') { R(6, 4, 1, 2, '#141014'); R(9, 4, 1, 2, '#141014'); }
    else if (facing === 'up') { R(3, 1, 10, 4, hair); }
    else if (facing === 'left') { R(5, 4, 1, 2, '#141014'); R(3, 1, 3, 4, hair); }
    else if (facing === 'right') { R(10, 4, 1, 2, '#141014'); R(10, 1, 3, 4, hair); }
  },

  _shade(hex, amt) {
    hex = hex.replace('#', '');
    if (hex.length === 3) hex = hex.split('').map(c => c + c).join('');
    let r = parseInt(hex.slice(0, 2), 16), g = parseInt(hex.slice(2, 4), 16), b = parseInt(hex.slice(4, 6), 16);
    const f = amt / 100;
    const adj = (c) => Math.max(0, Math.min(255, Math.round(c + 255 * f)));
    return '#' + [adj(r), adj(g), adj(b)].map(c => c.toString(16).padStart(2, '0')).join('');
  }
};
