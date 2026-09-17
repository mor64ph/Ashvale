/* Save/load via localStorage. Act 1 uses three manual slots plus a dedicated
 * autosave slot. Legacy single-slot saves are migrated into slot 1 on first read. */
'use strict';

A.Save = {
  PREFIX: 'ashvale_act1_save_',
  LEGACY_KEY: 'ashvale_act1_save',
  SLOTS: ['1', '2', '3', 'auto'],
  current: '1',

  _key(slot) { return this.PREFIX + slot; },

  // One-time migration of the old single-slot save into slot 1.
  _migrate() {
    try {
      const legacy = localStorage.getItem(this.LEGACY_KEY);
      if (legacy && !localStorage.getItem(this._key('1'))) {
        localStorage.setItem(this._key('1'), legacy);
        localStorage.removeItem(this.LEGACY_KEY);
      }
    } catch (e) {}
  },

  saveTo(slot) {
    try {
      const data = A.State.snapshot();
      data.savedAt = Date.now();
      localStorage.setItem(this._key(slot), JSON.stringify(data));
      return true;
    } catch (e) { console.warn('Save failed', e); return false; }
  },
  loadFrom(slot) {
    try {
      this._migrate();
      const raw = localStorage.getItem(this._key(slot));
      if (!raw) return false;
      A.State.restore(JSON.parse(raw));
      if (slot !== 'auto') this.current = slot;      // continue playing on the slot you loaded
      return true;
    } catch (e) { console.warn('Load failed', e); return false; }
  },
  has(slot) { try { this._migrate(); return !!localStorage.getItem(this._key(slot)); } catch (e) { return false; } },
  wipe(slot) { try { localStorage.removeItem(this._key(slot)); } catch (e) {} },

  metaOf(slot) {
    try {
      this._migrate();
      const raw = localStorage.getItem(this._key(slot));
      if (!raw) return null;
      const d = JSON.parse(raw);
      return {
        slot: slot,
        name: d.player && d.player.name,
        map: d.player && d.player.map,
        party: (d.party || []).length,
        caught: d.kinlog ? Object.keys(d.kinlog.caught || {}).length : 0,
        savedAt: d.savedAt || 0
      };
    } catch (e) { return null; }
  },

  // The slot most recently written to (any kind), or null.
  mostRecent() {
    let best = null, bestT = -1;
    for (const s of this.SLOTS) { const m = this.metaOf(s); if (m && m.savedAt > bestT) { bestT = m.savedAt; best = s; } }
    return best;
  },
  anySave() { return this.SLOTS.some(s => this.has(s)); },

  // Autosave writes to the dedicated slot (never clobbers a manual save).
  autosave() { if (A.State && A.State.started) return this.saveTo('auto'); return false; },

  // ---- Back-compat shims (old call sites) ----
  save() { return this.saveTo(this.current); },
  load() { const s = this.mostRecent(); return s ? this.loadFrom(s) : false; },
  hasSave() { return this.anySave(); },
  meta() { return this.metaOf(this.current); }
};
