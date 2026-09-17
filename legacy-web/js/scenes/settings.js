/* Settings overlay: text speed, volume, battle animations, and key rebinding.
 * Reachable from the title screen and the in-game System tab. Changes persist
 * immediately via A.Settings / A.Input. */
'use strict';

A.scenes.Settings = function () {
  const S = A.Settings, P = A.Gfx.PAL;
  const SPEEDS = ['slow', 'normal', 'fast', 'instant'];
  const DIFFICULTIES = ['easy', 'normal', 'hard'];
  const BIND_LABEL = { confirm: 'Confirm', cancel: 'Cancel', menu: 'Menu', run: 'Run' };
  let sel = 0, capturing = false, note = '';

  function rows() {
    const r = [{ t: 'speed' }, { t: 'volume' }, { t: 'anims' }, { t: 'difficulty' }, { t: 'head' }];
    for (const a of A.Input.REMAPPABLE) r.push({ t: 'bind', action: a });
    r.push({ t: 'reset' }, { t: 'back' });
    return r;
  }
  function selectable(i, r) { return r[i].t !== 'head'; }
  function move(dir) {
    const r = rows(); let i = sel;
    do { i = (i + dir + r.length) % r.length; } while (!selectable(i, r));
    sel = i;
  }

  return {
    opaque: true,
    enter() { sel = 0; capturing = false; note = ''; },
    update(dt) {
      if (capturing) return;               // the key-capture callback drives the exit
      const r = rows(), row = r[sel];
      if (A.Input.justPressed('up')) { move(-1); A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { move(1); A.Audio.cursor(); }
      const left = A.Input.justPressed('left'), right = A.Input.justPressed('right');
      if (row.t === 'speed' && (left || right)) {
        let i = SPEEDS.indexOf(S.data.textSpeed); i = (i + (right ? 1 : -1) + SPEEDS.length) % SPEEDS.length;
        S.data.textSpeed = SPEEDS[i]; S.save(); A.Audio.cursor();
      } else if (row.t === 'volume' && (left || right)) {
        S.data.volume = Math.max(0, Math.min(4, S.data.volume + (right ? 1 : -1))); S.save(); A.Audio.confirm();
      } else if (row.t === 'anims' && (left || right)) {
        S.data.battleAnims = !S.data.battleAnims; S.save(); A.Audio.cursor();
      } else if (row.t === 'difficulty' && (left || right)) {
        let i = DIFFICULTIES.indexOf(S.data.difficulty); i = (i + (right ? 1 : -1) + DIFFICULTIES.length) % DIFFICULTIES.length;
        S.data.difficulty = DIFFICULTIES[i]; S.save(); A.Audio.cursor();
      }
      if (A.Input.justPressed('confirm')) {
        if (row.t === 'bind') {
          capturing = true; note = 'Press a key for ' + BIND_LABEL[row.action] + '  (Esc to keep current)'; A.Audio.confirm();
          A.Input.captureNext((code) => {
            if (code !== 'Escape') { A.Input.rebind(row.action, code); note = BIND_LABEL[row.action] + ' set to ' + A.Input.keyName(code); }
            else note = 'Kept current binding.';
            capturing = false; A.Audio.confirm();
          });
        } else if (row.t === 'reset') { A.Input.clearBinds(); note = 'Controls reset to defaults.'; A.Audio.confirm(); }
        else if (row.t === 'back') { S.save(); A.Audio.cancel(); A.core.pop(); }
        else if (row.t === 'anims') { S.data.battleAnims = !S.data.battleAnims; S.save(); A.Audio.cursor(); }
        else if (row.t === 'difficulty') {
          let i = DIFFICULTIES.indexOf(S.data.difficulty); i = (i + 1) % DIFFICULTIES.length;
          S.data.difficulty = DIFFICULTIES[i]; S.save(); A.Audio.cursor();
        }
      }
      if (A.Input.justPressed('cancel')) { S.save(); A.Audio.cancel(); A.core.pop(); }
    },
    render(ctx) {
      ctx.fillStyle = '#12100b'; ctx.fillRect(0, 0, A.W, A.H);
      A.Gfx.text(ctx, 'SETTINGS', A.W / 2, 12, { align: 'center', size: 12, color: P.ink, spacing: 3 });
      A.Gfx.panel(ctx, 8, 28, A.W - 16, A.H - 52);
      const r = rows();
      let y = 36;
      const val = (label, value, i, col) => {
        if (i === sel) { ctx.fillStyle = 'rgba(224,102,47,0.18)'; ctx.fillRect(12, y - 1, A.W - 24, 12); A.Gfx.text(ctx, '▶', 14, y, { color: P.ember }); }
        A.Gfx.text(ctx, label, 24, y, { size: 8 });
        A.Gfx.text(ctx, value, A.W - 24, y, { size: 8, color: col || P.amber, align: 'right' });
        y += 14;
      };
      for (let i = 0; i < r.length; i++) {
        const row = r[i];
        if (row.t === 'speed') val('Text speed', '‹ ' + S.speedLabel() + ' ›', i);
        else if (row.t === 'volume') val('Volume', '‹ ' + S.volLabel() + ' ›', i);
        else if (row.t === 'anims') val('Battle animations', S.data.battleAnims ? '‹ On ›' : '‹ Off ›', i);
        else if (row.t === 'difficulty') val('Difficulty', '‹ ' + S.diffLabel() + ' ›', i);
        else if (row.t === 'head') { A.Gfx.text(ctx, 'CONTROLS  (Z to rebind)', 20, y + 2, { size: 6, color: P.amber, spacing: 1 }); y += 13; }
        else if (row.t === 'bind') val(BIND_LABEL[row.action], A.Input.keyName(A.Input.boundKey(row.action)), i, P.ink);
        else if (row.t === 'reset') val('Reset controls', 'Z', i, P.dim);
        else if (row.t === 'back') val('Back', 'X', i, P.dim);
      }
      const foot = capturing ? note : (note || '←/→ change · ↑/↓ move · Z select · X back');
      A.Gfx.panel(ctx, 8, A.H - 20, A.W - 16, 15);
      A.Gfx.text(ctx, foot, 14, A.H - 16, { size: 6, color: capturing ? P.ember : 'rgba(230,220,180,0.7)' });
    }
  };
};
