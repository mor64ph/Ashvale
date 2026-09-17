/* Scrolling credits scene. Push A.scenes.Credits() to show. X skips, Z returns when done. */
'use strict';

A.scenes.Credits = function () {
  const SPEED = 22; // logical px per second
  let scroll = 0, time = 0, finished = false;
  let lines = [], endY = 0;

  const DEFS = [
    { gap: 60 },
    { text: 'ASHVALE', size: 22, color: 'ink', spacing: 5 },
    { gap: 4 },
    { text: 'ACT ONE - ROOTS IN ASH', size: 7, color: 'amber', spacing: 2 },
    { gap: 16 },
    { text: '- - - - - - - - - - - - - - - - - - -', size: 5, color: 'dim' },
    { gap: 20 },
    { text: '-- DESIGN & PROGRAMMING --', size: 7, color: 'dim' },
    { gap: 4 },
    { text: 'Hrisit Biswas', size: 10, color: 'ink' },
    { gap: 20 },
    { text: '-- WORLD & STORY --', size: 7, color: 'dim' },
    { gap: 4 },
    { text: 'Ashvale Basin . The Wyldkin . Nine Beats', size: 7, color: 'ink' },
    { gap: 20 },
    { text: '-- ENGINE --', size: 7, color: 'dim' },
    { gap: 4 },
    { text: 'HTML5 Canvas + Vanilla JavaScript', size: 7, color: 'ink' },
    { gap: 2 },
    { text: 'Zero dependencies . Zero build step', size: 7, color: 'dim' },
    { gap: 20 },
    { text: '-- CONTENT --', size: 7, color: 'dim' },
    { gap: 4 },
    { text: '100 Wyldkin . 31 Evolution Lines', size: 7, color: 'ink' },
    { gap: 2 },
    { text: '9 Types . 34 Moves . 9 TMs . 32 Maps', size: 7, color: 'ink' },
    { gap: 2 },
    { text: '10 Trainers . 13 Quests', size: 7, color: 'ink' },
    { gap: 20 },
    { text: '-- AUDIO --', size: 7, color: 'dim' },
    { gap: 4 },
    { text: 'Procedural SFX . No external assets', size: 7, color: 'ink' },
    { gap: 24 },
    { text: '- - - - - - - - - - - - - - - - - - -', size: 5, color: 'dim' },
    { gap: 16 },
    { text: 'Thank you for playing.', size: 9, color: 'ink' },
    { gap: 8 },
    { text: 'Act 2 - The Deepvault awaits.', size: 7, color: 'amber' },
    { gap: 80 }
  ];

  return {
    opaque: true,
    enter() {
      scroll = 0; time = 0; finished = false;
      lines = []; let y = 0;
      for (const d of DEFS) {
        if (d.text) {
          lines.push({ text: d.text, size: d.size || 7, color: d.color || 'ink', spacing: d.spacing || 0, y });
          y += (d.size || 7) + (d.gap !== undefined ? d.gap : 4);
        } else {
          y += d.gap || 0;
        }
      }
      endY = y;
    },
    update(dt) {
      time += dt;
      if (!finished) {
        scroll += SPEED * dt;
        if (scroll >= endY) { scroll = endY; finished = true; }
      }
      if (A.Input.justPressed('cancel') || (finished && A.Input.justPressed('confirm'))) {
        A.Audio.cancel(); A.core.pop();
      }
    },
    render(ctx) {
      const P = A.Gfx.PAL;
      ctx.fillStyle = '#0b0906'; ctx.fillRect(0, 0, A.W, A.H);

      // Ember motes (same as title)
      for (let i = 0; i < 8; i++) {
        const ex = (i * 61 + Math.sin(time * 0.4 + i) * 10) % A.W;
        const ey = A.H - ((i * 43 + time * 9) % A.H);
        ctx.globalAlpha = 0.07 + 0.05 * Math.sin(time + i);
        ctx.fillStyle = '#c9662f'; ctx.fillRect(Math.round(ex), Math.round(ey), 1, 1);
      }
      ctx.globalAlpha = 1;

      // Scrolling lines
      for (const l of lines) {
        const ly = Math.round(l.y - scroll + A.H);
        if (ly < -20 || ly > A.H + 20) continue;
        A.Gfx.text(ctx, l.text, A.W / 2, ly, {
          align: 'center', size: l.size,
          color: P[l.color] || P.ink,
          spacing: l.spacing
        });
      }

      // Fade masks (top and bottom bleed)
      const mt = ctx.createLinearGradient(0, 0, 0, 22);
      mt.addColorStop(0, 'rgba(11,9,6,1)'); mt.addColorStop(1, 'rgba(11,9,6,0)');
      ctx.fillStyle = mt; ctx.fillRect(0, 0, A.W, 22);
      const mb = ctx.createLinearGradient(0, A.H - 22, 0, A.H);
      mb.addColorStop(0, 'rgba(11,9,6,0)'); mb.addColorStop(1, 'rgba(11,9,6,1)');
      ctx.fillStyle = mb; ctx.fillRect(0, A.H - 22, A.W, 22);

      // Hint
      const hint = finished ? 'PRESS Z TO RETURN' : 'X TO SKIP';
      if (!finished || Math.floor(time * 2) % 2 === 0) {
        A.Gfx.text(ctx, hint, A.W / 2, A.H - 12, {
          align: 'center', size: 6,
          color: finished ? P.ember : P.dim, spacing: 0.5
        });
      }
    }
  };
};
