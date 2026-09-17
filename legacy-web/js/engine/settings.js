/* User settings: text speed, volume, battle animations, and key bindings.
 * Persisted to localStorage separately from save slots, and read by the audio,
 * dialogue, battle, and input systems. Safe to load with no localStorage (node). */
'use strict';

A.Settings = {
  KEY: 'ashvale_settings_v1',

  data: {
    textSpeed: 'normal',   // 'slow' | 'normal' | 'fast' | 'instant'
    volume: 3,             // 0 (mute) .. 4 (max)
    battleAnims: true,     // hit shake / faint slide
    difficulty: 'normal',  // 'easy' | 'normal' | 'hard'
    binds: {}              // action -> keycode overrides (merged over defaults)
  },

  TEXT_CPS: { slow: 26, normal: 52, fast: 92, instant: 999 },
  VOL_FACTOR: [0, 0.35, 0.62, 0.85, 1.15],   // master multiplier per volume level
  VOL_LABEL: ['Mute', 'Low', 'Med', 'High', 'Max'],
  SPEED_LABEL: { slow: 'Slow', normal: 'Normal', fast: 'Fast', instant: 'Instant' },
  DIFFICULTY_OPTS: ['easy', 'normal', 'hard'],
  DIFFICULTY_LABEL: { easy: 'Easy', normal: 'Normal', hard: 'Hard' },

  load() {
    try {
      const raw = localStorage.getItem(this.KEY);
      if (raw) {
        const o = JSON.parse(raw);
        if (o && typeof o === 'object') for (const k in this.data) if (o[k] !== undefined) this.data[k] = o[k];
      }
    } catch (e) {}
    return this.data;
  },
  save() { try { localStorage.setItem(this.KEY, JSON.stringify(this.data)); } catch (e) {} },

  // ---- Read helpers used elsewhere ----
  textCps() { return this.TEXT_CPS[this.data.textSpeed] || 52; },
  volFactor() { const v = this.data.volume | 0; return this.VOL_FACTOR[Math.max(0, Math.min(4, v))] || 0; },
  volLabel() { return this.VOL_LABEL[Math.max(0, Math.min(4, this.data.volume | 0))]; },
  speedLabel() { return this.SPEED_LABEL[this.data.textSpeed] || 'Normal'; },
  animsOn() { return this.data.battleAnims !== false; },
  diffLabel() { return (this.DIFFICULTY_LABEL[this.data.difficulty]) || 'Normal'; },
  // Level offset applied to trainer foe levels and wild encounter bands.
  // Easy: -2  Normal: 0  Hard: +2
  diffOffset() {
    const d = this.data.difficulty;
    if (d === 'easy') return -2;
    if (d === 'hard') return 2;
    return 0;
  }
};
