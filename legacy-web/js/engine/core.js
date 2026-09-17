/* Ashvale — Act 1: "Roots in Ash"
 * Core engine: global namespace, canvas, game loop, camera, scene manager.
 * Pure vanilla JS, no build step, no dependencies.
 */
'use strict';

// Global namespace. Everything hangs off `A`.
window.A = window.A || {};
A.data = A.data || {};      // static content (types, moves, species, items, maps, dialogue)
A.scenes = A.scenes || {};  // scene factories
A.game = A.game || {};       // gameplay logic (wyldkin instances, battle math)

// ---- Config -------------------------------------------------------------
A.TILE = 16;          // logical pixels per tile
A.VIEW_W = 16;        // tiles across the viewport
A.VIEW_H = 12;        // tiles down the viewport
A.SCALE = 3;          // integer upscale
A.W = A.TILE * A.VIEW_W;   // logical width  (256)
A.H = A.TILE * A.VIEW_H;   // logical height (192)

// ---- Engine state -------------------------------------------------------
A.core = {
  canvas: null,
  ctx: null,
  sceneStack: [],     // top of stack is active; scenes below render underneath overlays
  _last: 0,
  _acc: 0,
  running: false,

  dpr: 1,

  init() {
    const canvas = document.getElementById('game');
    // Render the backing store at full device resolution and draw in logical
    // units via a base transform. This keeps pixel-art crisp AND makes text
    // razor-sharp (no nearest-neighbour upscaling of antialiased glyphs).
    const dpr = Math.max(1, Math.min(3, window.devicePixelRatio || 1));
    this.dpr = dpr;
    canvas.width = A.W * A.SCALE * dpr;
    canvas.height = A.H * A.SCALE * dpr;
    canvas.style.width = (A.W * A.SCALE) + 'px';
    canvas.style.height = (A.H * A.SCALE) + 'px';
    const ctx = canvas.getContext('2d');
    ctx.setTransform(A.SCALE * dpr, 0, 0, A.SCALE * dpr, 0, 0);
    ctx.imageSmoothingEnabled = false;   // crisp tiles/sprites (does not affect text)
    ctx.textBaseline = 'top';
    this.canvas = canvas;
    this.ctx = ctx;
  },

  // ---- Scene management ----
  // A scene is a plain object: { enter(), exit(), update(dt), render(ctx), opaque:bool }
  // opaque=false means scenes below it still render (used for menus/dialogue overlays).
  push(scene) {
    this.sceneStack.push(scene);
    if (scene.enter) scene.enter();
  },
  pop() {
    const s = this.sceneStack.pop();
    if (s && s.exit) s.exit();
    return s;
  },
  replace(scene) {
    while (this.sceneStack.length) this.pop();
    this.push(scene);
  },
  top() { return this.sceneStack[this.sceneStack.length - 1]; },

  // ---- Main loop ----
  start() {
    this.running = true;
    this._last = performance.now();
    requestAnimationFrame(this._frame.bind(this));
  },

  _frame(now) {
    if (!this.running) return;
    let dt = (now - this._last) / 1000;
    this._last = now;
    if (dt > 0.1) dt = 0.1; // clamp after tab-switch / breakpoint

    // Poll gamepad before update so button presses are available to scenes this frame.
    if (A.Input && A.Input.pollGamepad) A.Input.pollGamepad();
    // Update only the top scene (it drives modality). Render bottom-up for overlays.
    const active = this.top();
    if (active && active.update) active.update(dt);
    if (A.FX) A.FX.update(dt);

    const ctx = this.ctx;
    ctx.fillStyle = '#9098a8';
    ctx.fillRect(0, 0, A.W, A.H);
    for (let i = 0; i < this.sceneStack.length; i++) {
      const s = this.sceneStack[i];
      if (s.render) s.render(ctx);
    }
    if (A.FX) A.FX.render(ctx);

    A.Input.endFrame();
    requestAnimationFrame(this._frame.bind(this));
  }
};

// ---- Screen transition (fade-to-black wipe) ----------------------------
// Driven from the main loop so it plays over whatever scene is active.
// A.FX.wipe(cb) fades out, runs cb at full black (swap maps here), fades back.
A.FX = {
  a: 0, dir: 0, cb: null, speed: 5.5,
  busy() { return this.dir !== 0; },
  wipe(cb) { if (this.dir !== 0) { if (cb) cb(); return; } this.dir = 1; this.cb = cb || null; },
  update(dt) {
    if (this.dir === 0) return;
    this.a += this.dir * this.speed * dt;
    if (this.dir > 0 && this.a >= 1) {
      this.a = 1; this.dir = -1;
      const c = this.cb; this.cb = null; if (c) c();
    } else if (this.dir < 0 && this.a <= 0) { this.a = 0; this.dir = 0; }
  },
  render(ctx) {
    if (this.a <= 0) return;
    ctx.fillStyle = 'rgba(6,5,7,' + this.a.toFixed(3) + ')';
    ctx.fillRect(0, 0, A.W, A.H);
  }
};

// ---- Camera (used by world scene) --------------------------------------
A.Camera = {
  x: 0, y: 0,
  // Center on a world-pixel target, clamped to map bounds.
  centerOn(px, py, mapPxW, mapPxH) {
    let cx = Math.round(px - A.W / 2);
    let cy = Math.round(py - A.H / 2);
    cx = Math.max(0, Math.min(cx, Math.max(0, mapPxW - A.W)));
    cy = Math.max(0, Math.min(cy, Math.max(0, mapPxH - A.H)));
    this.x = cx; this.y = cy;
  }
};
