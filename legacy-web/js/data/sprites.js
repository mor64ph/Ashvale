/* Bespoke 16x16 pixel-art for every Wyldkin. Each row is 16 chars; '.'/' ' are
 * transparent. Palette keys per species map to colours. Attached onto the
 * species objects (loaded after wyldkin.js) and drawn by A.Gfx._pix. */
'use strict';

(function () {
  var W = A.data.wyldkin;
  function set(id, pal, px) { if (W[id]) { W[id].pal = pal; W[id].px = px; } }

  // ---- Cindermouse — round ember rodent, big ears, glowing cheeks ------
  set('cindermouse',
    { o: '#6e2810', d: '#c0451f', m: '#e8663a', l: '#f6a06a', a: '#ffd27a', w: '#ffffff', k: '#1a1016' },
    [
      "................",
      "..ooo......ooo..",
      "..oao......oao..",
      ".oooooooooooooo.",
      ".ommmmmmmmmmmmo.",
      ".ommaammmmaammo.",
      ".ommmmmmmmmmmmo.",
      ".omwkmmmmmmkwmo.",
      ".ommmmmkkmmmmmo.",
      ".ommmmmmmmmmmmo.",
      ".odmmmmmmmmmmdo.",
      "..oddmmmmmmddo..",
      "...oommmmmmoo...",
      "....oo....oo....",
      "................",
      "................"
    ]);

  // ---- Emberat — fiercer, tall pointed ears, crest, fangs --------------
  set('emberat',
    { o: '#5a1c0a', d: '#a83618', m: '#d84a24', l: '#f07a42', a: '#ffb24a', w: '#ffffff', k: '#1a1016' },
    [
      "...o........o...",
      "..oo........oo..",
      "..odo......odo..",
      ".oooooooooooooo.",
      ".ommaaaaaaaammo.",
      ".ommmmmmmmmmmmo.",
      ".omwkmmmmmmkwmo.",
      ".ommmmmkkmmmmmo.",
      ".ommwwmmmmwwmmo.",
      ".odmmmmmmmmmmdo.",
      "..oddmmmmmmddo..",
      "...ommmmmmmmo...",
      "...oommmmmmoo...",
      "....oo....oo....",
      "................",
      "................"
    ]);

  // ---- Boltvole — spark rodent, upright ears, charged cheeks -----------
  set('boltvole',
    { o: '#7a5a10', d: '#caa11c', m: '#f2d04a', l: '#fbe98a', a: '#fff2b0', w: '#ffffff', k: '#1a1016' },
    [
      "...a........a...",
      "...o........o...",
      "..oao......oao..",
      "..oao......oao..",
      ".oooooooooooooo.",
      ".ommmmmmmmmmmmo.",
      ".ommaammmmaammo.",
      ".omwkmmmmmmkwmo.",
      ".ommmmmkkmmmmmo.",
      ".ommmmmmmmmmmmo.",
      ".odmmmmmmmmmmdo.",
      "..oddmmmmmmddo..",
      "...oommmmmmoo...",
      "....oo....oo....",
      "................",
      "................"
    ]);

  // ---- Cinderhound — sitting hound, mane, glowing eyes, snout ----------
  set('cinderhound',
    { o: '#521a08', d: '#9a3014', m: '#d0502a', l: '#e87a44', a: '#ff9a3a', w: '#ffcf5a', k: '#1a1016' },
    [
      "................",
      "..oo........oo..",
      "..od........do..",
      "...oooooooooo...",
      "...ommmmmmmmo...",
      "...ommwkkwmmo...",
      "...ommmaammmo...",
      "...ommwwwwmmo...",
      "...ommmmmmmmo...",
      "..ommmmmmmmmmo..",
      "..omaaaaaaaamo..",
      "...ommmmmmmmo...",
      "...oo......oo...",
      "...oo......oo...",
      "................",
      "................"
    ]);

  // ---- Puddlepup — round water pup, big eyes, droplet ears -------------
  set('puddlepup',
    { o: '#123a5a', d: '#2f6f9e', m: '#4aa3e0', l: '#8fcdf2', a: '#cfeeff', w: '#ffffff', k: '#101820' },
    [
      "................",
      "...oo......oo...",
      "...odo....odo...",
      "..oooooooooooo..",
      "..ommmmmmmmmmo..",
      "..ommwwmmwwmmo..",
      "..ommkkmmkkmmo..",
      "..ommmmaammmmo..",
      "..ommmmmmmmmmo..",
      "..odmmmmmmmmdo..",
      "...ommmmmmmmo...",
      "...oommmmmmoo...",
      "....oo....oo....",
      "................",
      "................",
      "................"
    ]);

  // ---- Bogbloom — sprout with a flower bud crown -----------------------
  set('bogbloom',
    { o: '#1e4a1e', d: '#357a35', m: '#5fbf5f', l: '#8fe08f', a: '#f28fb0', w: '#ffffff', k: '#12210f', b: '#f2d04a' },
    [
      "......aaaa......",
      ".....aabbaa.....",
      "......abba......",
      ".......oo.......",
      "....oooooooo....",
      "...oooooooooo...",
      "..ommmmmmmmmmo..",
      "..ommwkmmkwmmo..",
      "..ommmmaammmmo..",
      "..ommmmmmmmmmo..",
      "..odmmmmmmmmdo..",
      "...ommmmmmmmo...",
      "...oommmmmmoo...",
      "....oo....oo....",
      "................",
      "................"
    ]);

  // ---- Marshmaw — wide toad, big grin, eyes on top ---------------------
  set('marshmaw',
    { o: '#123a2a', d: '#2f7a5a', m: '#3f9f7f', l: '#6fc0a0', a: '#f0e0a0', w: '#ffffff', k: '#0f1a14' },
    [
      "................",
      "...oo......oo...",
      "...oo......oo...",
      "..owko....okwo..",
      ".oooooooooooooo.",
      ".ommmmmmmmmmmmo.",
      ".ommmmmmmmmmmmo.",
      ".okkkkkkkkkkkko.",
      ".ommmmmmmmmmmmo.",
      ".oddmmmmmmmmddo.",
      "..oommmmmmmmoo..",
      "...oommmmmmoo...",
      "..oo........oo..",
      "................",
      "................",
      "................"
    ]);

  // ---- Gravelkin — boulder golem, arms, crack-glow eyes ----------------
  set('gravelkin',
    { o: '#3a2c18', d: '#6a5030', m: '#a8824e', l: '#c8a86a', a: '#ffcf6a', w: '#ffcf6a', k: '#241a10' },
    [
      "................",
      "....oooooooo....",
      "...ommmmmmmmo...",
      "..ommmmmmmmmmo..",
      ".ommmmmmmmmmmmo.",
      ".ommaammmmaammo.",
      ".ommmmmmmmmmmmo.",
      "oommmmmmmmmmmmoo",
      "ommmmmmmmmmmmmmo",
      ".ommmmmmmmmmmmo.",
      ".oddmmmmmmmmddo.",
      ".ommmmmmmmmmmmo.",
      ".oommmmmmmmmmoo.",
      ".oooo......oooo.",
      "................",
      "................"
    ]);

  // ---- Ferrospine — rearing scrap-metal serpent, side spines -----------
  set('ferrospine',
    { o: '#2e281e', d: '#5e5040', m: '#8a7a66', l: '#a89a84', a: '#c0603a', w: '#f2c84a', k: '#141008' },
    [
      "......oooo......",
      ".....ommmmo.....",
      ".....owkkwo.....",
      ".....ommmmo.....",
      "....aommmmoa....",
      ".....ommmmo.....",
      "....aommmmoa....",
      ".....ommmmo.....",
      "....aommmmoa....",
      ".....ommmmo.....",
      "....ommmmmmo....",
      "...ommmmmmmmo...",
      "..ommmmmmmmmmo..",
      "..ommmmmmmmmmo..",
      "...oommmmmmoo...",
      "....oooooooo...."
    ]);

  // ---- Dustcrow — perched ash crow, beak, light wing feathers ----------
  set('dustcrow',
    { o: '#22222a', d: '#42424c', m: '#6e6e78', l: '#9a9aa5', a: '#f2c84a', w: '#ffffff', k: '#101014' },
    [
      "................",
      "......oooo......",
      ".....ommmmo.....",
      ".....owkkwo.....",
      ".....ommmmo.....",
      ".......aa.......",
      "....oommmmoo....",
      "...ommmmmmmmo...",
      "..ommllllllmmo..",
      "..ommllllllmmo..",
      "..ommmmmmmmmmo..",
      "...ommmmmmmmo...",
      "...oommmmmmoo...",
      "....oo....oo....",
      "................",
      "................"
    ]);

  // ---- Sootmoth — dull moth, patterned wings spread --------------------
  set('sootmoth',
    { o: '#2c2c34', d: '#50505a', m: '#82828d', l: '#b6b6c0', a: '#4a3a2a', w: '#ffffff', k: '#101014' },
    [
      "...o........o...",
      "....o......o....",
      ".......oo.......",
      "..ooooo..ooooo..",
      "..ommmo..ommmo..",
      "..omamo..omamo..",
      "..ommmo..ommmo..",
      "..ooooo..ooooo..",
      "...ooo....ooo...",
      "...omo.oo.omo...",
      "...ooo.oo.ooo...",
      ".......oo.......",
      ".......oo.......",
      "................",
      "................",
      "................"
    ]);

  // ---- Glimmermoth — luminous moth, rounder bright wings ---------------
  set('glimmermoth',
    { o: '#324258', d: '#5f7ea0', m: '#a9c7e8', l: '#d6e8fb', a: '#fff2c0', w: '#ffffff', k: '#101418' },
    [
      "...o........o...",
      "....o......o....",
      ".......oo.......",
      "..ooooo..ooooo..",
      ".ommmmo..ommmmo.",
      ".omaamo..omaamo.",
      ".ommmmo..ommmmo.",
      "..ooooo..ooooo..",
      "...ooo....ooo...",
      "...oao.oo.oao...",
      "...ooo.oo.ooo...",
      ".......oo.......",
      ".......oo.......",
      "................",
      "................",
      "................"
    ]);

  // ---- Elari — ethereal memory-moth, big eyes, aura, trailing ----------
  set('elari',
    { o: '#7a3a68', d: '#c05a9a', m: '#e78fd0', l: '#f7c8ec', a: '#fff0fb', w: '#ffffff', k: '#2a1428' },
    [
      "...o........o...",
      "....o......o....",
      "....l.oooo.l....",
      ".....oooooo.....",
      "....ommmmmmo....",
      "....owwkkwwo....",
      "....owwwwwwo....",
      "....ommaammo....",
      "..oo.ommmmo.oo..",
      "..oo.ommmmo.oo..",
      "...l.ommmmo.l...",
      ".....ommmmo.....",
      "......oooo......",
      ".......ll.......",
      "................",
      "................"
    ]);

  // ---- Monolith — towering standing-stone golem, rune glow -------------
  set('monolith',
    { o: '#33312a', d: '#5f5a50', m: '#8f8a7e', l: '#b0ac9e', a: '#ff8a4a', w: '#ffb26a', k: '#201e18' },
    [
      "....oooooooo....",
      "...ommmmmmmmo...",
      "...ommmmmmmmo...",
      "...ommaaaammo...",
      "...ommmmmmmmo...",
      "..ommwkkkkwmmo..",
      "..ommmmmmmmmmo..",
      "..ommmaaaammmo..",
      "..ommmmmmmmmmo..",
      ".ommmmmmmmmmmmo.",
      ".ommmmmmmmmmmmo.",
      ".oddmmmmmmmmddo.",
      ".ommmmmmmmmmmmo.",
      ".oommmmmmmmmmoo.",
      "..oo........oo..",
      "................"
    ]);

  // ---- Verdania — flower guardian, bloom crown, vined body -------------
  set('verdania',
    { o: '#153a2a', d: '#2f7a55', m: '#3fae7f', l: '#7fd0a8', a: '#f27ab0', w: '#ffffff', k: '#0f2018', b: '#ffd24a' },
    [
      "....aaa..aaa....",
      "...aaaaaaaaaa...",
      "...aabbbbbbaa...",
      "...aabbbbbbaa...",
      "....aaaaaaaa....",
      ".......oo.......",
      "....oooooooo....",
      "...ommmmmmmmo...",
      "..ommwkmmkwmmo..",
      "..ommmmmmmmmmo..",
      "..ommaaaaaammo..",
      ".ommmmmmmmmmmmo.",
      ".ommmmmmmmmmmmo.",
      ".oddmmmmmmmmddo.",
      "..oo........oo..",
      "................"
    ]);

  // ---- Corium — the glimpse: molten titan, glowing core, spikes --------
  set('corium',
    { o: '#4a1806', d: '#b8431f', m: '#ff7a3a', l: '#ffb26a', a: '#ffe08a', w: '#ffffff', k: '#200a04', g: '#ffcf5a' },
    [
      "...o..o..o..o...",
      "...o.oo..oo.o...",
      "..oooooooooooo..",
      ".ommmmmmmmmmmmo.",
      ".ommmggggggmmmo.",
      ".ommggwkkwggmmo.",
      ".ommgggwwgggmmo.",
      ".ommmggggggmmmo.",
      "oommmmggggmmmmoo",
      "ommmmmmmmmmmmmmo",
      ".ommmmmmmmmmmmo.",
      ".oddmmmmmmmmddo.",
      ".oommmmmmmmmmoo.",
      "..oo.oo..oo.oo..",
      "...o........o...",
      "................"
    ]);

  // ======================================================================
  // ---- Expanded roster (Phase 2) ---------------------------------------
  // ======================================================================

  // ---- Infernat — Cindermouse final: flame-crest, fangs ----------------
  set('infernat',
    { o: '#4a1206', d: '#9a2a10', m: '#c93a18', l: '#f06a34', a: '#ffb24a', w: '#ffffff', k: '#180804', g: '#ff8a3a' },
    [
      "..g..g....g..g..",
      "..o.oo....oo.o..",
      "..odo......odo..",
      ".oooooooooooooo.",
      ".ommaaaaaaaammo.",
      ".ommmmmmmmmmmmo.",
      ".omwkmmmmmmkwmo.",
      ".ommmmmkkmmmmmo.",
      ".ommggmmmmggmmo.",
      ".ommwwmmmmwwmmo.",
      ".odmmmmmmmmmmdo.",
      "..oddmmmmmmddo..",
      "...ommmmmmmmo...",
      "...oommmmmmoo...",
      "....oo....oo....",
      "................"
    ]);

  // ---- Quagmire — Bogbloom final: vast mossy wetland-toad --------------
  set('quagmire',
    { o: '#0e2e20', d: '#245a42', m: '#2f6f57', l: '#5f9a80', a: '#8fd0b0', w: '#ffffff', k: '#0a1810', b: '#6fbf8f' },
    [
      "..bb........bb..",
      "..oo..bbbb..oo..",
      "..owko.bb.okwo..",
      ".oooooooooooooo.",
      ".ommmmmmmmmmmmo.",
      "oommbbmmmmbbmmoo",
      "ommmmmmmmmmmmmmo",
      "okkkkkkkkkkkkkko",
      "ommmmmmmmmmmmmmo",
      "ommbbmmmmmmbbmmo",
      ".ommmmmmmmmmmmo.",
      ".oddmmmmmmmmddo.",
      "..oommmmmmmmoo..",
      "..oo........oo..",
      "................",
      "................"
    ]);

  // ---- Brinelet — tide-fry: round, big eyes, little tail ---------------
  set('brinelet',
    { o: '#123a5a', d: '#2f6f9e', m: '#4aa3e0', l: '#8fcdf2', a: '#bfe6ff', w: '#ffffff', k: '#101820' },
    [
      "................",
      "................",
      "......oooo......",
      ".....ommmmo.....",
      "....ommmmmmo....",
      "...ommwkmmmmo.oo",
      "..ommmmmmmmmommo",
      "..ommlllmmmmmmmo",
      "..ommmmmmmmmommo",
      "...ommmmmmmmo.oo",
      "....odmmmmdo....",
      ".....ommmmo.....",
      "......oooo......",
      ".......aa.......",
      "................",
      "................"
    ]);

  // ---- Sculkfin — lean hunter fish, dorsal fin, tail -------------------
  set('sculkfin',
    { o: '#0f2f4a', d: '#245f90', m: '#2f7fc0', l: '#6fb0e8', a: '#bfe6ff', w: '#ffffff', k: '#0d1620' },
    [
      ".......a........",
      "......aa........",
      "....ooaoo.......",
      "...ommmmmo......",
      "..ommmmmmmo..oo.",
      "..ommwkmmmmoommo",
      ".ommmwkmmmmmmmmo",
      ".ommmmmmmmmmmmmo",
      ".ommlllmmmmmmmmo",
      "..ommmmmmmmoommo",
      "..ommmmmmmmo..oo",
      "...ommmmmmo.....",
      "....oooooo......",
      ".....a..a.......",
      "................",
      "................"
    ]);

  // ---- Maelkin — apex tide-serpent, rearing ----------------------------
  set('maelkin',
    { o: '#0a2438', d: '#184a70', m: '#1f5f9a', l: '#4a8fc0', a: '#7fd0f0', w: '#ffffff', k: '#0a1018' },
    [
      "......oooo......",
      ".....ommmmo.....",
      ".....owkmmo.....",
      ".....ommmmo.....",
      "....aommmmoa....",
      ".....ommmmo.....",
      "....aommmmoa....",
      ".....ommmmo.....",
      "....ommmmmmo....",
      "...ommmlllmmo...",
      "..ommmmmmmmmmo..",
      "..ommmmmmmmmmo..",
      "...ommmmmmmmo...",
      "....oo....oo....",
      "......aaaa......",
      "................"
    ]);

  // ---- Fizzle — static ball rodent, sparks -----------------------------
  set('fizzle',
    { o: '#7a5a10', d: '#caa11c', m: '#f2d04a', l: '#fbe98a', a: '#fff2b0', w: '#ffffff', k: '#1a1016' },
    [
      "..a..........a..",
      "...o........o...",
      "...oo......oo...",
      "....oooooooo....",
      "...ommmmmmmmo...",
      "..ommmmmmmmmmo..",
      "..ommwkmmmkwmo..",
      "..ommmmmmmmmmo..",
      "..ommmmaammmmo..",
      "..odmmmmmmmmdo..",
      "...ommmmmmmmo...",
      "...oommmmmmoo...",
      "....oo....oo....",
      ".a............a.",
      "................",
      "................"
    ]);

  // ---- Arclet — sleeker spark rodent, tall ears ------------------------
  set('arclet',
    { o: '#6a4a08', d: '#b8901a', m: '#e8b81c', l: '#f7d84a', a: '#fff2b0', w: '#ffffff', k: '#1a1016' },
    [
      "...a........a...",
      "...o........o...",
      "..oao......oao..",
      "..oao......oao..",
      ".oooooooooooooo.",
      ".ommmmmmmmmmmmo.",
      ".ommwkmmmmkwmmo.",
      ".ommmmmmmmmmmmo.",
      ".ommmaaaaaammmo.",
      ".odmmmmmmmmmmdo.",
      "..oddmmmmmmddo..",
      "...ommmmmmmmo...",
      "...oommmmmmoo...",
      "....oo....oo....",
      ".a............a.",
      "................"
    ]);

  // ---- Galvanox — spark beast, bolt-mane -------------------------------
  set('galvanox',
    { o: '#5a4208', d: '#a88014', m: '#c99a10', l: '#f2c828', a: '#fff2a0', w: '#ffffff', k: '#1a1016' },
    [
      "..a..a...a..a...",
      "..oo.oo..oo.oo..",
      "...oooooooooo...",
      "...ommmmmmmmo...",
      "..ommwkmmkwmmo..",
      "..ommmmmmmmmmo..",
      "..ommmaaaammmo..",
      "..ommmwwwwmmmo..",
      ".ommmmmmmmmmmmo.",
      ".omaaammmmaaamo.",
      ".ommmmmmmmmmmmo.",
      ".oddmmmmmmmmddo.",
      ".oommmmmmmmmmoo.",
      "..oo......oo....",
      "...a..........a.",
      "................"
    ]);

  // ---- Gloamkit — shy shadow-cub, big ears -----------------------------
  set('gloamkit',
    { o: '#2a1c44', d: '#4a3a72', m: '#8a6fc0', l: '#b49ae0', a: '#d8c0ff', w: '#e0d0ff', k: '#100818' },
    [
      "................",
      "..oo......oo....",
      ".oddo....oddo...",
      ".oddo....oddo...",
      "..oooooooooo....",
      "..ommmmmmmmo....",
      "..ommwkmmkwmo...",
      "..ommmmmmmmo....",
      "..ommmaaaammo...",
      ".ommmmmmmmmmo...",
      ".ommmmmmmmmmo...",
      ".oddmmmmmmddo...",
      "..oo......oo....",
      "..oo......oo....",
      "................",
      "................"
    ]);

  // ---- Umbrafang — shadow-wolf, fangs ----------------------------------
  set('umbrafang',
    { o: '#241640', d: '#3f2f68', m: '#6f56a0', l: '#9a80d0', a: '#c8b0f0', w: '#ffffff', k: '#0e0616' },
    [
      "..oo........oo..",
      ".oddo......oddo.",
      ".oddo......oddo.",
      "..oooooooooooo..",
      "..ommmmmmmmmmo..",
      "..ommwkmmkwmmo..",
      "..ommmmmmmmmmo..",
      "..ommwwwwwwmmo..",
      ".ommmaaaaaammmo.",
      ".ommmmmmmmmmmmo.",
      ".ommmmmmmmmmmmo.",
      ".oddmmmmmmmmddo.",
      ".oommmmmmmmmmoo.",
      "..oo......oo....",
      "................",
      "................"
    ]);

  // ---- Duskwarden — Hollow guardian, shadow crown ----------------------
  set('duskwarden',
    { o: '#1a1030', d: '#302050', m: '#54407e', l: '#7a62aa', a: '#b090e0', w: '#ffffff', k: '#0a0414', g: '#c8a0ff' },
    [
      ".a..a....a..a...",
      ".oo.oo..oo.oo...",
      "..oooooooooooo..",
      "..ommmmmmmmmmo..",
      ".ommwkmmmmkwmmo.",
      ".ommmmmmmmmmmmo.",
      ".ommmgggggggmmo.",
      ".ommwwwwwwwwmmo.",
      "oommmmmmmmmmmmoo",
      "ommmaaaaaaaammmo",
      "ommmmmmmmmmmmmmo",
      ".oddmmmmmmmmddo.",
      ".oommmmmmmmmmoo.",
      "..oo......oo....",
      "...a......a.....",
      "................"
    ]);

  // ---- Thornbud — thorn-sprout with a spiky bud ------------------------
  set('thornbud',
    { o: '#1e4a1e', d: '#357a35', m: '#5fbf5f', l: '#8fe08f', a: '#2f6f2f', w: '#ffffff', k: '#12210f', b: '#e0e070' },
    [
      ".......a........",
      "......aba.......",
      ".....a.b.a......",
      "......ooo.......",
      "....oooooooo....",
      "...oaooooooao...",
      "..ommmmmmmmmmo..",
      "..ommwkmmkwmmo..",
      "..ommmmmmmmmmo..",
      "..oammmmmmmmao..",
      "..odmmmmmmmmdo..",
      "...ommmmmmmmo...",
      "...oommmmmmoo...",
      "....oo....oo....",
      "................",
      "................"
    ]);

  // ---- Bramblehorn — thornwood-horned rammer ---------------------------
  set('bramblehorn',
    { o: '#153a15', d: '#2a662a', m: '#3f8f3f', l: '#6fc06f', a: '#7a4a2a', w: '#ffffff', k: '#0f200f', b: '#d8d060' },
    [
      ".a............a.",
      ".aa..........aa.",
      "..aa........aa..",
      "...oooooooooo...",
      "..oaoooooooooao.",
      "..ommmmmmmmmmo..",
      ".ommwkmmmmkwmmo.",
      ".ommmmmmmmmmmmo.",
      ".ommmaaaaaammmo.",
      ".ommmmmmmmmmmmo.",
      ".oddmmmmmmmmddo.",
      "..ommmmmmmmmmo..",
      "..oommmmmmmmoo..",
      "...oo....oo.....",
      "................",
      "................"
    ]);

  // ---- Verdethorn — walking thicket, bloom + horns ---------------------
  set('verdethorn',
    { o: '#0f2f0f', d: '#245a24', m: '#2f7a2f', l: '#5fa05f', a: '#7a4a2a', w: '#ffffff', k: '#0a180a', b: '#e0d860' },
    [
      ".b..b....b..b...",
      "..aa.a..a.aa....",
      "...oooooooooo...",
      "..oaoooooooooao.",
      "..ommmmmmmmmmo..",
      ".ommwkmmmmkwmmo.",
      ".ommmmmmmmmmmmo.",
      ".ommmaaaaaammmo.",
      "oommmmmmmmmmmmoo",
      "ommmmmmmmmmmmmmo",
      "ommmaaaaaaaammmo",
      ".oddmmmmmmmmddo.",
      ".oommmmmmmmmmoo.",
      "..oo......oo....",
      "...a......a.....",
      "................"
    ]);

  // ---- Driftling — downy puff-bird -------------------------------------
  set('driftling',
    { o: '#324258', d: '#5f7ea0', m: '#a9c7e8', l: '#d6e8fb', a: '#f2c84a', w: '#ffffff', k: '#101418' },
    [
      "................",
      ".......oo.......",
      "......ommmo.....",
      ".....ommmmmo....",
      "....ommwwmmo....",
      "....omkmmkmo....",
      "....ommaammo....",
      "...oommmmmmoo...",
      "..ommllmmllmmo..",
      "..ommmmmmmmmmo..",
      "...oommmmmmoo...",
      "....oo....oo....",
      "................",
      "................",
      "................",
      "................"
    ]);

  // ---- Kitehawk — spread-wing hawk -------------------------------------
  set('kitehawk',
    { o: '#28384c', d: '#4a6788', m: '#7fa3d0', l: '#b0cdf0', a: '#f2b84a', w: '#ffffff', k: '#0e1218' },
    [
      "................",
      "oo....oooo....oo",
      ".oo..ommmmo..oo.",
      "..ooommwwmmooo..",
      "..ommmwkkwmmmo..",
      "..ommmmaammmmo..",
      ".oommmmmmmmmmoo.",
      "ommllmmmmmmllmmo",
      "ommmmmmmmmmmmmmo",
      ".oommmmmmmmmmoo.",
      "...ommmmmmmmo...",
      "....oo....oo....",
      "................",
      "................",
      "................",
      "................"
    ]);

  // ---- Stormcrest — storm-riding raptor, crest -------------------------
  set('stormcrest',
    { o: '#1c2838', d: '#3a5678', m: '#5f7ea8', l: '#9ab8e0', a: '#f2d24a', w: '#ffffff', k: '#0a0e16', g: '#c8e0ff' },
    [
      "...a........a...",
      "oo..a......a..oo",
      ".oo.oooooooo..oo",
      "..oommwkkwmmoo..",
      "..ommmwkkwmmmo..",
      "..ommmmaammmmo..",
      ".oommmmmmmmmmoo.",
      "ommllmmmmmmllmmo",
      "ommlmmmmmmmmlmmo",
      "ommmmmmmmmmmmmmo",
      ".oommmmmmmmmmoo.",
      "...ommmmmmmmo...",
      "....oo....oo....",
      "................",
      "................",
      "................"
    ]);

  // ---- Echoling — faint memory-wisp (kin of Elari) ---------------------
  set('echoling',
    { o: '#7a3a68', d: '#c05a9a', m: '#e78fd0', l: '#f7c8ec', a: '#fff0fb', w: '#ffffff', k: '#2a1428' },
    [
      "................",
      ".......oo.......",
      "......ommo......",
      ".....ommmmo.....",
      "....ommmmmmo....",
      "....owwkkwwo....",
      "....ommmmmmo....",
      "....ommaammo....",
      ".....ommmmo.....",
      "...l.ommmmo.l...",
      "....l.oooo.l....",
      ".....l.ll.l.....",
      "................",
      "................",
      "................",
      "................"
    ]);

  // ---- Mnemoth — larger memory-moth ------------------------------------
  set('mnemoth',
    { o: '#5a2848', d: '#a04a80', m: '#c05a9a', l: '#e88fc8', a: '#fff0fb', w: '#ffffff', k: '#1e0e1c', g: '#f7c8ec' },
    [
      "...o........o...",
      "....o......o....",
      ".......oo.......",
      "..ooooo..ooooo..",
      ".ommmmo..ommmmo.",
      ".omgamo..omagmo.",
      ".ommmmo..ommmmo.",
      ".oggmmo..ommggo.",
      "..ooooo..ooooo..",
      "...ooo.wk.ooo...",
      "...oao.wk.oao...",
      "...ooo.oo.ooo...",
      ".......oo.......",
      ".......oo.......",
      "................",
      "................"
    ]);

  // ---- Slaglet — grumpy slag lump --------------------------------------
  set('slaglet',
    { o: '#3a2c18', d: '#6a5030', m: '#b08a52', l: '#c8a86a', a: '#ff9a4a', w: '#ffcf6a', k: '#241a10' },
    [
      "................",
      "................",
      ".....oooooo.....",
      "....ommmmmmo....",
      "...ommmmmmmmo...",
      "..ommaammaammo..",
      "..ommmmmmmmmmo..",
      "..ommmkkkkmmmo..",
      ".ommmmmmmmmmmmo.",
      ".oddmmmmmmmmddo.",
      ".ommmmmmmmmmmmo.",
      ".oommmmmmmmmmoo.",
      "..oooo....oooo..",
      "................",
      "................",
      "................"
    ]);

  // ---- Basaltus — walking basalt column --------------------------------
  set('basaltus',
    { o: '#2e2618', d: '#5a4830', m: '#8a7048', l: '#b09060', a: '#ff9a4a', w: '#ffcf6a', k: '#1a140a' },
    [
      "....oooooooo....",
      "...ommmmmmmmo...",
      "...ommaaaammo...",
      "...ommmmmmmmo...",
      "..ommmkkkkmmmo..",
      "..ommmmmmmmmmo..",
      "..ommaaaaaammo..",
      "..ommmmmmmmmmo..",
      ".ommmmmmmmmmmmo.",
      ".ommmmmmmmmmmmo.",
      ".ommaaaaaaaammo.",
      ".oddmmmmmmmmddo.",
      ".ommmmmmmmmmmmo.",
      ".oommmmmmmmmmoo.",
      "..oo........oo..",
      "................"
    ]);

  // ---- Cinderkin — coal-lump with ember cracks -------------------------
  set('cinderkin',
    { o: '#3a1c0c', d: '#7a3418', m: '#d0502a', l: '#f07a44', a: '#ff9a3a', w: '#ffcf5a', k: '#1a0e08', g: '#ffb24a' },
    [
      "................",
      "................",
      ".....oooooo.....",
      "....ommmmmmo....",
      "...ommgmmgmmo...",
      "..ommwkmmkwmmo..",
      "..ommmmggmmmmo..",
      "..ommmggggmmmo..",
      ".ommmmmmmmmmmmo.",
      ".ommgmmmmmmgmmo.",
      ".oddmmmmmmmmddo.",
      ".oommmmmmmmmmoo.",
      "..oooo....oooo..",
      "................",
      "................",
      "................"
    ]);

  // ---- Magmalith — cracked magma-shell golem ---------------------------
  set('magmalith',
    { o: '#2a0e04', d: '#8a2e12', m: '#b8431f', l: '#e8663a', a: '#ff7a3a', w: '#ffcf5a', k: '#180804', g: '#ffb24a' },
    [
      "....oooooooo....",
      "...ommgggmmmo...",
      "..ommwkggkwmmo..",
      "..ommmggggmmmo..",
      ".ommmmmmmmmmmmo.",
      ".ommgggmmgggmmo.",
      ".ommmmmmmmmmmmo.",
      "oommmggggggmmmoo",
      "ommmmmmmmmmmmmmo",
      "ommgmmmmmmmmgmmo",
      "ommmmmmmmmmmmmmo",
      ".oddmmmmmmmmddo.",
      ".oommmmmmmmmmoo.",
      "..oooo....oooo..",
      "................",
      "................"
    ]);
})();
