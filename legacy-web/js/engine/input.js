/* Input: keyboard + pointer (mouse/touch). Both synthesize the same logical
 * actions (up/down/left/right/confirm/cancel/menu/run), so no scene needs to
 * know how the input arrived. Pointer support makes the game playable inside
 * embedded browser previews that swallow keyboard events. */
'use strict';

A.Input = {
  _down: {},        // action -> held (keyboard / mouse / touch)
  _pressed: {},     // action -> pressed this frame (any source, cleared by endFrame)
  _ptrDir: null,    // direction currently held by pointer
  _ptrConfirm: false,
  _capture: null,   // when set, the next keydown is captured (for remapping) not acted on
  _gpDown: {},      // gamepad actions held this frame
  _gpPrev: {},      // gamepad actions held last frame (for edge detection)
  DEFAULTS: {
    ArrowUp: 'up', KeyW: 'up',
    ArrowDown: 'down', KeyS: 'down',
    ArrowLeft: 'left', KeyA: 'left',
    ArrowRight: 'right', KeyD: 'right',
    KeyZ: 'confirm', Space: 'confirm', Enter: 'confirm',
    KeyX: 'cancel', Escape: 'cancel', Backspace: 'cancel',
    KeyC: 'menu', Tab: 'menu',
    ShiftLeft: 'run', ShiftRight: 'run'
  },
  _map: {},
  REMAPPABLE: ['confirm', 'cancel', 'menu', 'run'],

  // Rebuild the active keycode->action map from defaults + user bindings.
  applyBinds() {
    const m = {};
    for (const k in this.DEFAULTS) m[k] = this.DEFAULTS[k];
    const binds = (window.A && A.Settings && A.Settings.data.binds) || {};
    for (const action in binds) { if (binds[action]) m[binds[action]] = action; }
    this._map = m;
  },
  captureNext(cb) { this._capture = cb; },
  rebind(action, code) {
    if (window.A && A.Settings) { A.Settings.data.binds[action] = code; A.Settings.save(); }
    this.applyBinds();
  },
  clearBinds() { if (window.A && A.Settings) { A.Settings.data.binds = {}; A.Settings.save(); } this.applyBinds(); },
  keyName(code) {
    if (!code) return '—';
    return code.replace(/^Key/, '').replace(/^Arrow/, '').replace('Left', ' L').replace('Right', ' R')
      .replace('Space', 'Space').replace('Escape', 'Esc').replace('Backspace', 'Bksp');
  },
  boundKey(action) {
    const b = (window.A && A.Settings && A.Settings.data.binds) || {};
    if (b[action]) return b[action];
    for (const code in this.DEFAULTS) if (this.DEFAULTS[code] === action) return code;
    return null;
  },

  init() {
    this.applyBinds();
    const onDown = (e) => {
      if (this._capture) { e.preventDefault(); const cb = this._capture; this._capture = null; cb(e.code); return; }
      const a = this._map[e.code];
      if (a) {
        e.preventDefault();
        if (!this._down[a]) this._pressed[a] = true;
        this._down[a] = true;
      }
    };
    const onUp = (e) => {
      const a = this._map[e.code];
      if (a) { e.preventDefault(); this._down[a] = false; }
    };
    // Attach to both window and document — some embedded viewers only deliver
    // key events to one of them.
    window.addEventListener('keydown', onDown);
    window.addEventListener('keyup', onUp);
    document.addEventListener('keydown', onDown);
    document.addEventListener('keyup', onUp);
    window.addEventListener('blur', () => { this._down = {}; this._pressed = {}; this._gpDown = {}; this._gpPrev = {}; this._ptrDir = null; this._ptrConfirm = false; });

    // ---- Pointer (mouse / touch) ----
    const canvas = A.core.canvas;
    canvas.tabIndex = 0;
    const focus = () => { try { canvas.focus(); } catch (e) {} };
    focus();

    const toLogical = (e) => {
      const r = canvas.getBoundingClientRect();
      const cx = (e.touches ? e.touches[0].clientX : e.clientX);
      const cy = (e.touches ? e.touches[0].clientY : e.clientY);
      return { lx: (cx - r.left) / r.width * A.W, ly: (cy - r.top) / r.height * A.H };
    };

    const press = (e) => {
      focus();
      e.preventDefault();
      const p = toLogical(e);
      // Overworld menu button (top-right corner) when roaming freely.
      if (A.core.top() === A.World && p.lx > A.W - 22 && p.ly < 18) { this._pressed.menu = true; return; }
      const dx = p.lx - A.W / 2, dy = p.ly - A.H / 2;
      const cboxX = A.W * 0.17, cboxY = A.H * 0.17;
      if (Math.abs(dx) < cboxX && Math.abs(dy) < cboxY) {
        this._pressed.confirm = true; this._down.confirm = true; this._ptrConfirm = true;
      } else if (Math.abs(dx) > Math.abs(dy)) {
        const d = dx < 0 ? 'left' : 'right';
        this._pressed[d] = true; this._down[d] = true; this._ptrDir = d;
      } else {
        const d = dy < 0 ? 'up' : 'down';
        this._pressed[d] = true; this._down[d] = true; this._ptrDir = d;
      }
    };
    const release = () => {
      if (this._ptrDir) { this._down[this._ptrDir] = false; this._ptrDir = null; }
      if (this._ptrConfirm) { this._down.confirm = false; this._ptrConfirm = false; }
    };

    canvas.addEventListener('mousedown', press);
    canvas.addEventListener('mouseup', release);
    canvas.addEventListener('mouseleave', release);
    canvas.addEventListener('touchstart', press, { passive: false });
    canvas.addEventListener('touchend', (e) => { e.preventDefault(); release(); }, { passive: false });
    // touchmove: update direction continuously as finger drags — only fires when direction changes,
    // never re-fires confirm so rapid-dialogue-advance doesn't happen accidentally.
    canvas.addEventListener('touchmove', (e) => {
      e.preventDefault();
      const p = toLogical(e);
      const dx = p.lx - A.W / 2, dy = p.ly - A.H / 2;
      const cboxX = A.W * 0.17, cboxY = A.H * 0.17;
      if (Math.abs(dx) < cboxX && Math.abs(dy) < cboxY) return; // stay in confirm zone — no change
      const newDir = Math.abs(dx) > Math.abs(dy) ? (dx < 0 ? 'left' : 'right') : (dy < 0 ? 'up' : 'down');
      if (newDir !== this._ptrDir) {
        if (this._ptrDir) this._down[this._ptrDir] = false;
        if (this._ptrConfirm) { this._down.confirm = false; this._ptrConfirm = false; }
        this._pressed[newDir] = true;
        this._down[newDir] = true;
        this._ptrDir = newDir;
      }
    }, { passive: false });
    canvas.addEventListener('contextmenu', (e) => { e.preventDefault(); this._pressed.cancel = true; });
    canvas.addEventListener('wheel', (e) => {
      e.preventDefault();
      this._pressed[e.deltaY < 0 ? 'up' : 'down'] = true;
    }, { passive: false });
  },

  held(action) { return !!this._down[action] || !!this._gpDown[action]; },
  justPressed(action) { return !!this._pressed[action]; },
  anyDir() {
    if (this._down.up    || this._gpDown.up)    return 'up';
    if (this._down.down  || this._gpDown.down)  return 'down';
    if (this._down.left  || this._gpDown.left)  return 'left';
    if (this._down.right || this._gpDown.right) return 'right';
    return null;
  },

  // Called once per frame from core._frame BEFORE update so gamepad presses are
  // available to scenes in the same frame they occur.
  pollGamepad() {
    const newDown = {};
    try {
      if (navigator.getGamepads) {
        const pads = navigator.getGamepads();
        let gp = null;
        for (let i = 0; i < pads.length; i++) if (pads[i] && pads[i].connected) { gp = pads[i]; break; }
        if (gp) {
          // Standard gamepad layout (most controllers).
          const B = { 0: 'confirm', 1: 'cancel', 3: 'menu', 8: 'menu', 9: 'menu',
                      4: 'run', 5: 'run', 12: 'up', 13: 'down', 14: 'left', 15: 'right' };
          for (const idx in B) { const b = gp.buttons[+idx]; if (b && b.pressed) newDown[B[idx]] = true; }
          // Left stick with deadzone.
          if (gp.axes[0] < -0.5) newDown.left  = true; else if (gp.axes[0] > 0.5) newDown.right = true;
          if (gp.axes[1] < -0.5) newDown.up    = true; else if (gp.axes[1] > 0.5) newDown.down  = true;
        }
      }
    } catch (e) {}
    // Rising edges → justPressed this frame.
    for (const a in newDown) if (!this._gpPrev[a]) this._pressed[a] = true;
    this._gpDown = newDown;
    this._gpPrev = Object.assign({}, newDown);
  },

  endFrame() { this._pressed = {}; }
};
