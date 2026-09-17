/* Minimal WebAudio sound effects — synthesized blips, no asset files.
 * Toggle with M. Audio context is created lazily on first user gesture. */
'use strict';

A.Audio = {
  ctx: null,
  muted: false,

  _ensure() {
    if (this.ctx) return;
    try { this.ctx = new (window.AudioContext || window.webkitAudioContext)(); }
    catch (e) { this.ctx = null; }
  },

  blip(freq, dur, type, vol) {
    if (this.muted) return;
    const factor = (window.A && A.Settings) ? A.Settings.volFactor() : 1;
    if (factor <= 0) return;
    this._ensure();
    if (!this.ctx) return;
    const t = this.ctx.currentTime;
    const o = this.ctx.createOscillator();
    const g = this.ctx.createGain();
    o.type = type || 'square';
    o.frequency.setValueAtTime(freq, t);
    g.gain.setValueAtTime((vol || 0.12) * factor, t);
    g.gain.exponentialRampToValueAtTime(0.0001, t + (dur || 0.08));
    o.connect(g); g.connect(this.ctx.destination);
    o.start(t); o.stop(t + (dur || 0.08));
  },

  cursor() { this.blip(440, 0.05, 'square', 0.06); },
  confirm() { this.blip(660, 0.06, 'square', 0.08); },
  cancel() { this.blip(220, 0.07, 'square', 0.07); },
  hit(mult) {
    const f = mult >= 2 ? 180 : mult < 1 ? 320 : 240;
    this.blip(f, 0.1, 'sawtooth', 0.1);
  },
  faint() { this.blip(120, 0.3, 'sawtooth', 0.12); },
  capture() { this.blip(523, 0.09, 'square', 0.1); setTimeout(() => this.blip(784, 0.14, 'square', 0.1), 120); },
  levelup() { this.blip(523, 0.08); setTimeout(() => this.blip(659, 0.08), 90); setTimeout(() => this.blip(784, 0.14), 180); },
  encounter() { this.blip(392, 0.08, 'square', 0.1); setTimeout(() => this.blip(330, 0.12, 'square', 0.1), 90); },
  status() { this.blip(200, 0.09, 'triangle', 0.1); setTimeout(() => this.blip(150, 0.12, 'triangle', 0.09), 70); },

  toggleMute() { this.muted = !this.muted; return this.muted; }
};
