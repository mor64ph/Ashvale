/* Title screen and Act 1 ending card. */
'use strict';

A.scenes.Title = function () {
  let sel = 0, time = 0, mode = 'menu', loadSel = 0;
  function options() {
    const o = [];
    if (A.Save.anySave()) { o.push({ key: 'continue', label: 'Continue' }); o.push({ key: 'load', label: 'Load Game' }); }
    o.push({ key: 'new', label: 'New Game' });
    o.push({ key: 'settings', label: 'Settings' });
    o.push({ key: 'credits', label: 'Credits' });
    return o;
  }
  function slotsWithData() { return A.Save.SLOTS.map(s => A.Save.metaOf(s)).filter(Boolean).sort((a, b) => b.savedAt - a.savedAt); }
  function firstFreeSlot() { for (const s of ['1', '2', '3']) if (!A.Save.has(s)) return s; return '1'; }
  function startNew() {
    A.State.newGame();
    A.Save.current = firstFreeSlot();
    const sp = A.data.maps['prologue'].spawn;
    A.State.player.map = 'prologue';
    A.State.player.tx = sp.x; A.State.player.ty = sp.y; A.State.player.facing = sp.facing;
    A.World.mapId = null;
    A.core.replace(A.World);
    if (!A.State.flag('onboarded')) {
      A.State.setFlag('onboarded');
      A.UI.say({ speaker: 'Field Kit', text: 'Move with the Arrow keys or WASD. Z talks and confirms, X cancels, C opens your menu. Press Z while facing signs, crates, and people to interact.' });
    }
  }
  function slotName(m) { return (m.slot === 'auto' ? 'Auto' : 'Slot ' + m.slot); }
  return {
    opaque: true,
    enter() { sel = 0; mode = 'menu'; },
    update(dt) {
      time += dt;
      if (mode === 'loadpick') {
        const slots = slotsWithData(), n = slots.length + 1;
        if (A.Input.justPressed('up')) { loadSel = (loadSel - 1 + n) % n; A.Audio.cursor(); }
        if (A.Input.justPressed('down')) { loadSel = (loadSel + 1) % n; A.Audio.cursor(); }
        if (A.Input.justPressed('cancel')) { mode = 'menu'; A.Audio.cancel(); return; }
        if (A.Input.justPressed('confirm')) {
          A.Audio.confirm();
          if (loadSel >= slots.length) { mode = 'menu'; return; }
          const slot = slots[loadSel].slot;
          if (A.Save.loadFrom(slot)) { A.World.mapId = null; A.core.replace(A.World); }
        }
        return;
      }
      const opts = options();
      if (sel >= opts.length) sel = 0;
      if (A.Input.justPressed('up')) { sel = (sel - 1 + opts.length) % opts.length; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { sel = (sel + 1) % opts.length; A.Audio.cursor(); }
      if (A.Input.justPressed('confirm')) {
        A.Audio.confirm();
        const choice = opts[sel].key;
        if (choice === 'continue') { const s = A.Save.mostRecent(); if (s && A.Save.loadFrom(s)) { A.World.mapId = null; A.core.replace(A.World); } }
        else if (choice === 'load') { mode = 'loadpick'; loadSel = 0; }
        else if (choice === 'settings') { A.core.push(A.scenes.Settings()); }
        else if (choice === 'credits') { A.core.push(A.scenes.Credits()); }
        else { startNew(); }
      }
    },
    render(ctx) {
      const P = A.Gfx.PAL;

      // Bright GBA-style sky gradient.
      const sky = ctx.createLinearGradient(0, 0, 0, A.H);
      sky.addColorStop(0, '#5090d8'); sky.addColorStop(0.55, '#88bef0'); sky.addColorStop(1, '#b8daf8');
      ctx.fillStyle = sky; ctx.fillRect(0, 0, A.W, A.H);

      // Drifting clouds (simple white rectangles — GBA style).
      ctx.fillStyle = 'rgba(255,255,255,0.82)';
      const cx1 = ((time * 5) % (A.W + 56)) - 40;
      ctx.fillRect(cx1,      18, 32, 9); ctx.fillRect(cx1 + 5,  13, 22, 9);
      ctx.fillRect(cx1 + 80, 32, 24, 7); ctx.fillRect(cx1 + 84, 28, 16, 7);
      ctx.fillRect(((cx1 + 148) % (A.W + 56)) - 40, 22, 28, 8);

      // Green hills silhouette (darker layer behind).
      ctx.fillStyle = '#5a9830';
      ctx.beginPath(); ctx.moveTo(0, A.H);
      ctx.lineTo(0, 148); ctx.lineTo(20, 140); ctx.lineTo(50, 146); ctx.lineTo(82, 136);
      ctx.lineTo(118, 144); ctx.lineTo(152, 134); ctx.lineTo(188, 142); ctx.lineTo(220, 136);
      ctx.lineTo(A.W, 140); ctx.lineTo(A.W, A.H); ctx.closePath(); ctx.fill();
      // Bright near-grass.
      ctx.fillStyle = '#78c840';
      ctx.fillRect(0, 157, A.W, A.H - 157);
      ctx.fillStyle = '#60a828'; ctx.fillRect(0, 154, A.W, 5);
      // Flower dots.
      for (let i = 0; i < 8; i++) {
        const fx = (i * 37 + 6) % (A.W - 10);
        ctx.fillStyle = i % 2 === 0 ? '#f8f030' : '#f8f8f8';
        ctx.fillRect(fx, 158, 2, 2);
      }

      // Sunlight sparkles in sky.
      for (let i = 0; i < 6; i++) {
        const sx = (i * 71 + Math.sin(time * 0.5 + i) * 8) % A.W;
        const sy = (i * 47 + time * 4) % 130;
        ctx.globalAlpha = 0.18 + 0.12 * Math.sin(time * 1.2 + i);
        ctx.fillStyle = '#ffffff'; ctx.fillRect(Math.round(sx), Math.round(sy), 1, 1);
      }
      ctx.globalAlpha = 1;

      // Title panel.
      A.Gfx.panel(ctx, A.W / 2 - 92, 8, 184, 46);
      A.Gfx.text(ctx, 'ASHVALE', A.W / 2, 14, { align: 'center', size: 24, color: P.ember, spacing: 5, shadow: false });
      ctx.fillStyle = P.ember; ctx.fillRect(A.W / 2 - 78, 36, 156, 2);
      ctx.fillRect(A.W / 2 - 78, 34, 2, 6); ctx.fillRect(A.W / 2 + 76, 34, 2, 6);
      A.Gfx.text(ctx, 'ACT ONE -- ROOTS IN ASH', A.W / 2, 40, { align: 'center', size: 6, color: P.dim, spacing: 1, shadow: false });

      // Creature (Elari) floating.
      A.Gfx.creature(ctx, A.data.wyldkin.elari, A.W / 2, 72 + Math.sin(time * 2) * 2.5, 28);

      if (mode === 'loadpick') {
        const slots = slotsWithData();
        const ph = slots.length * 14 + 32, px = A.W / 2 - 94, py = 102;
        A.Gfx.panel(ctx, px, py, 188, ph);
        A.Gfx.text(ctx, 'LOAD GAME', A.W / 2, py + 8, { align: 'center', size: 8, color: P.ember, spacing: 1, shadow: false });
        for (let i = 0; i < slots.length; i++) {
          const m = slots[i], iy = py + 22 + i * 14, on = i === loadSel;
          if (on) { ctx.fillStyle = 'rgba(200,40,40,0.10)'; ctx.fillRect(px + 3, iy - 2, 182, 13); }
          if (on) A.Gfx.text(ctx, '▶', px + 8, iy, { color: P.ember, shadow: false });
          A.Gfx.text(ctx, slotName(m) + ' -- ' + m.name + '  ' + m.party + ' kin  ' + m.caught + ' bonded',
            px + 20, iy, { size: 6, color: on ? P.ink : P.dim, shadow: false });
        }
        const by = py + 22 + slots.length * 14, bon = loadSel >= slots.length;
        if (bon) { ctx.fillStyle = 'rgba(200,40,40,0.10)'; ctx.fillRect(px + 3, by - 2, 182, 13); }
        if (bon) A.Gfx.text(ctx, '▶', px + 8, by, { color: P.ember, shadow: false });
        A.Gfx.text(ctx, 'Back', A.W / 2, by, { align: 'center', size: 7, color: bon ? P.ember : P.dim, shadow: false });
        A.Gfx.text(ctx, 'Z LOAD   X BACK', A.W / 2, A.H - 9, { align: 'center', size: 6, color: P.dim, shadow: false });
        return;
      }

      const opts = options();
      const step = 13, oy0 = 110;
      const ph = opts.length * step + 16;
      A.Gfx.panel(ctx, A.W / 2 - 66, 102, 132, ph);
      for (let i = 0; i < opts.length; i++) {
        const iy = oy0 + i * step, on = i === sel;
        if (on) {
          ctx.fillStyle = 'rgba(200,40,40,0.10)';
          ctx.fillRect(A.W / 2 - 64, iy - 2, 128, 12);
          A.Gfx.text(ctx, '▶', A.W / 2 - 58, iy, { color: P.ember, shadow: false });
        }
        A.Gfx.text(ctx, on ? opts[i].label.toUpperCase() : opts[i].label, A.W / 2, iy,
          { align: 'center', size: 8, color: on ? P.ember : P.ink, spacing: on ? 1 : 0, shadow: false });
      }
      A.Gfx.text(ctx, 'ARROWS  Z CONFIRM  X BACK  M MUTE',
        A.W / 2, A.H - 9, { align: 'center', size: 6, color: P.dim, spacing: 0.5, shadow: false });
    }
  };
};

A.scenes.Ending = function () {
  let time = 0;
  return {
    opaque: true,
    enter() { A.Save.save(); },
    update(dt) {
      time += dt;
      if (A.Input.justPressed('confirm') && time > 1.2) { A.Audio.confirm(); A.core.pop(); }
    },
    render(ctx) {
      const P = A.Gfx.PAL;
      ctx.fillStyle = '#0b0906'; ctx.fillRect(0, 0, A.W, A.H);
      A.Gfx.text(ctx, 'ASHVALE', A.W / 2, 26, { align: 'center', size: 18, color: P.ink, spacing: 4 });
      A.Gfx.text(ctx, 'ACT ONE — ROOTS IN ASH', A.W / 2, 48, { align: 'center', size: 7, color: P.amber, spacing: 1 });
      A.Gfx.text(ctx, '— END OF ACT ONE —', A.W / 2, 66, { align: 'center', size: 7, color: P.dim, spacing: 1 });

      const lines = [
        'An ostracized orphan walked out of Emberreach.',
        'A Warden with two Sigils, a father\'s name, and a',
        'moth of borrowed time walks south toward the reactor.',
        '',
        'Sigils earned: ' + ((A.State.flag('sigil1') ? 1 : 0) + (A.State.flag('sigil2') ? 1 : 0)) + ' / 2',
        'Wyldkin bonded: ' + A.State.caughtCount(),
        'Kinlog entries seen: ' + A.State.seenCount(),
        '',
        'To be continued in Act 2 — "The Deepvault."'
      ];
      for (let i = 0; i < lines.length; i++) {
        A.Gfx.text(ctx, lines[i], A.W / 2, 84 + i * 11, { align: 'center', size: 7, color: P.ink });
      }
      if (time > 1.2 && Math.floor(time * 2) % 2 === 0) {
        A.Gfx.text(ctx, 'PRESS Z TO KEEP EXPLORING (FREE ROAM)', A.W / 2, A.H - 16, { align: 'center', size: 6, color: P.ember, spacing: 1 });
      }
    }
  };
};
