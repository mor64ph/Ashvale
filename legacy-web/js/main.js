/* Bootstrap: initialise engine, wire global keys, launch the title screen. */
'use strict';

window.addEventListener('load', function () {
  A.Settings.load();     // must precede Input.init (key bindings) and any audio
  A.core.init();
  A.Input.init();

  // Global mute toggle (not a gameplay action, so handled outside A.Input).
  window.addEventListener('keydown', function (e) {
    if (e.code === 'KeyM') A.Audio.toggleMute();
  });
  // Resume the audio context on the first interaction (browser autoplay policy).
  window.addEventListener('pointerdown', function () { A.Audio._ensure(); if (A.Audio.ctx && A.Audio.ctx.state === 'suspended') A.Audio.ctx.resume(); }, { once: true });
  window.addEventListener('keydown', function () { A.Audio._ensure(); if (A.Audio.ctx && A.Audio.ctx.state === 'suspended') A.Audio.ctx.resume(); }, { once: true });

  A.core.push(A.scenes.Title());
  A.core.start();
});
