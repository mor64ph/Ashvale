/* Dialogue overlay scene + UI helpers.
 * Pages are shown with a typewriter effect; optional trailing choice menu.
 *
 * A.UI.say(pages, opts)
 *   pages: string | {speaker,text} | array of those
 *   opts.onDone(): called after the last page (when no choices)
 *   opts.choices: [{label, cb}] shown after the final page
 */
'use strict';

A.UI = A.UI || {};

A.UI.say = function (pages, opts) {
  A.core.push(A.scenes.Dialogue(pages, opts));
};

// A yes/no confirmation on top of a prompt.
A.UI.confirm = function (question, onYes, onNo) {
  A.UI.say(question, {
    choices: [
      { label: 'Yes', cb: onYes },
      { label: 'No', cb: onNo || function () {} }
    ]
  });
};

A.scenes.Dialogue = function (pages, opts) {
  opts = opts || {};
  const norm = (Array.isArray(pages) ? pages : [pages]).map(p =>
    (typeof p === 'string') ? { text: p } : p);
  const cps = () => (A.Settings ? A.Settings.textCps() : 52);
  const boxH = 58, margin = 6, maxChars = 44;

  let idx = 0, acc = 0, shown = 0, full = false;
  let choosing = false, choiceIdx = 0;

  function curLines() { return A.Gfx.wrap(norm[idx].text, maxChars); }

  return {
    opaque: false,
    update(dt) {
      const page = norm[idx];
      if (choosing) {
        const n = opts.choices.length;
        if (A.Input.justPressed('up')) { choiceIdx = (choiceIdx - 1 + n) % n; A.Audio.cursor(); }
        if (A.Input.justPressed('down')) { choiceIdx = (choiceIdx + 1) % n; A.Audio.cursor(); }
        if (A.Input.justPressed('confirm')) {
          A.Audio.confirm();
          const c = opts.choices[choiceIdx];
          A.core.pop();
          if (c.cb) c.cb();
          else if (opts.onDone) opts.onDone();
        }
        return;
      }
      if (!full) {
        acc += dt * cps();
        shown = Math.floor(acc);
        if (shown >= page.text.length) { shown = page.text.length; full = true; }
        if (A.Input.justPressed('confirm')) { shown = page.text.length; acc = shown; full = true; }
      } else if (A.Input.justPressed('confirm')) {
        if (idx < norm.length - 1) { idx++; acc = 0; shown = 0; full = false; A.Audio.cursor(); }
        else if (opts.choices && opts.choices.length) { choosing = true; choiceIdx = 0; A.Audio.cursor(); }
        else { A.core.pop(); A.Audio.cursor(); if (opts.onDone) opts.onDone(); }
      }
    },
    render(ctx) {
      const y = A.H - boxH - margin, x = margin, w = A.W - 2 * margin;
      A.Gfx.panel(ctx, x, y, w, boxH);
      const page = norm[idx];
      const spk = page.speaker || opts.defaultSpeaker;
      if (spk) {
        const tagW = spk.length * 5 + 12;
        A.Gfx.panel(ctx, x + 4, y - 9, tagW, 13);
        A.Gfx.text(ctx, spk, x + 10, y - 6, { color: A.Gfx.PAL.ember, shadow: false });
      }
      // Reveal `shown` characters across wrapped lines.
      const lines = curLines();
      let remaining = shown;
      let ly = y + 8;
      for (const line of lines) {
        const take = Math.max(0, Math.min(line.length, remaining));
        A.Gfx.text(ctx, line.slice(0, take), x + 8, ly);
        remaining -= line.length + 1; // +1 for the space between wrapped words
        ly += 11;
        if (remaining <= 0 && take < line.length) break;
      }
      if (full && !choosing) {
        A.Gfx.text(ctx, '▼', x + w - 12, y + boxH - 13, { color: A.Gfx.PAL.ink, shadow: false });
      }
      if (choosing) {
        const n = opts.choices.length;
        const cw = 78, ch = n * 13 + 8;
        const cx = x + w - cw - 4, cy = y - ch - 2;
        A.Gfx.panel(ctx, cx, cy, cw, ch);
        for (let i = 0; i < n; i++) {
          const iy = cy + 5 + i * 13;
          if (i === choiceIdx) A.Gfx.text(ctx, '▶', cx + 5, iy, { color: A.Gfx.PAL.ember, shadow: false });
          A.Gfx.text(ctx, opts.choices[i].label, cx + 14, iy);
        }
      }
    }
  };
};
