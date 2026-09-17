/* Map data for Act 1. Tiles are rows of single chars; see tileDefs for meaning.
 * Story-critical NPCs/triggers call into A.Story.* (defined in story.js) and
 * A.Battle.* (battle scene). Simple flavor NPCs use inline `talk` arrays. */
'use strict';

// ---- Tile definitions ---------------------------------------------------
// solid: blocks movement. encounter: standing here may trigger a wild battle.
A.data.tileDefs = {
  '.': { kind: 'dirt' },
  ',': { kind: 'grass' },
  '*': { kind: 'tallgrass', encounter: true },
  'P': { kind: 'path' },
  'F': { kind: 'floor' },
  'L': { kind: 'glow' },
  'r': { kind: 'ash' },
  'g': { kind: 'lush' },
  'f': { kind: 'flowers' },
  '_': { kind: 'plank' },
  'D': { kind: 'door' },
  'T': { kind: 'tree', solid: true },
  '#': { kind: 'wall', solid: true },
  'H': { kind: 'house', solid: true },
  'B': { kind: 'roof', solid: true },
  'R': { kind: 'rock', solid: true },
  '~': { kind: 'water', solid: true },
  '=': { kind: 'fence', solid: true },
  'M': { kind: 'statue', solid: true },
  'S': { kind: 'sign', solid: true },
  'W': { kind: 'well', solid: true },
  // ---- Expanded-world terrain & interior tiles ----
  's': { kind: 'sand' },                     // coast / dunes
  'c': { kind: 'cobble' },                   // paved city street
  'b': { kind: 'bridge' },                   // boardwalk / bridge over water
  'm': { kind: 'marsh', encounter: true },   // wet marsh — creatures lurk
  'e': { kind: 'scorch' },                   // cracked ember ground
  'v': { kind: 'metalfloor' },               // salvaged metal decking (interiors)
  'C': { kind: 'counter', solid: true },     // shop / interior counter
  'i': { kind: 'machine', solid: true },     // machinery / conduit
  ' ': { kind: 'void', solid: true }
};

A.data.maps = {

  // ===== BEAT 1: Prologue — the lake-forest at night =====================
  prologue: {
    name: '', dark: true, hud: false, tint: 'rgba(6,8,24,0.62)',
    tiles: [
      'TTTTTTTTTTTTTTTT',
      'TTTTTTTLLTTTTTTT',
      'TTTTTT.LL.TTTTTT',
      'TTTTT..LL..TTTTT',
      'TTTTT.L..L.TTTTT',
      'TTTTT..LL..TTTTT',
      'TTTTTT.LL.TTTTTT',
      'TTTTTT.LL.TTTTTT',
      'TTTTTT.LL.TTTTTT',
      'TTTTTT.LL.TTTTTT',
      'TTTTTT.LL.TTTTTT',
      'TTTTTT.LL.TTTTTT',
      'TTTTTT....TTTTTT',
      'TTTTTTTTTTTTTTTT'
    ],
    spawn: { x: 7, y: 12, facing: 'up' },
    npcs: [],
    warps: [],
    triggers: [
      { x: 7, y: 2, once: 'prologueDone', run: function () { A.Story.prologueEnd(); } },
      { x: 8, y: 2, once: 'prologueDone', run: function () { A.Story.prologueEnd(); } }
    ]
  },

  // ===== BEAT 2/4: Village of Emberreach =================================
  emberreach: {
    name: 'Emberreach',
    ambient: 'rgba(58,30,15,0.10)',
    tiles: [
      'TTTTTTTTTT..TTTTTTTTTT',
      'T,,,,,,,,,,,,,,,,,,,,T',
      'T,HHH,,,,,,,,,,,HHH,,T',
      'T,HDH,,,,,,,,,,,HDH,,T',
      'T,,,,,,,,,,,,,,,,,,,,T',
      'T,,,,,,,,,,,,,,,,,,,,T',
      'T,,,PPPPPPPPPPPPP,,,,T',
      'T,,,P,,,,,,,,,,,P,,,,T',
      'T,,,P,,HHHH,,,,,P,,,,T',
      'T,,,P,,,,,,,,,,,P,,,,T',
      'T,,,PPPPPPPPPPPPP,,,,T',
      'T,,,,,,,,,W,,,,,,,,,,T',
      'T,,,,,,,,,,,,,,,,,,,,T',
      'T,,,S,,,,,,,,,,,,,,,,T',
      'T,,,,,,,,,,,,,,,,,,,,T',
      'TTTTTTTTTT..TTTTTTTTTT'
    ],
    spawn: { x: 3, y: 4, facing: 'down' },
    onEnter: function (first) { A.Story.emberreachEnter(first); },
    signs: [
      { x: 4, y: 13, text: "Emberreach — \"The ember that will not catch.\" Settled by those the other Circles turned away." },
      { x: 10, y: 11, text: "The village well. The water still tastes faintly of iron and ash." }
    ],
    npcs: [
      { id: 'maren', x: 8, y: 9, facing: 'down', kind: 'human',
        colors: { hair: '#b9b2a4', body: '#7a4a2a', skin: '#d8a878' },
        name: 'Maren', talk: function () { A.Story.maren(); } },
      { id: 'villager1', x: 14, y: 5, facing: 'left', kind: 'human',
        colors: { hair: '#3a2a1a', body: '#5a5a66', skin: '#e0b088' },
        talk: function () { A.Story.villager('villager1'); } },
      { id: 'villager2', x: 6, y: 12, facing: 'up', kind: 'human',
        colors: { hair: '#5a3a1a', body: '#6a5a44', skin: '#d8a070' },
        talk: function () { A.Story.villager('villager2'); } },
      { id: 'villager3', x: 16, y: 12, facing: 'down', kind: 'human',
        colors: { hair: '#2a2a2a', body: '#88603a', skin: '#e8c090' },
        talk: function () { A.Story.villager('villager3'); } },
      { id: 'accuser', x: 10, y: 6, facing: 'down', kind: 'human',
        colors: { hair: '#4a2a1a', body: '#7a3a3a', skin: '#d09868' },
        visibleIf: function () { return A.State.flag('metElari') && !A.State.flag('leaveEmberreach'); },
        talk: function () { A.Story.accuser(); } },
      { id: 'e_pack', x: 2, y: 5, kind: 'object', sprite: 'sack',
        text: "A patched rucksack. Everything Kael owns fits inside, with room to spare." },
      { id: 'e_store', x: 18, y: 5, kind: 'object', sprite: 'crate',
        text: "The village storehouse. One shelf bracket sheared clean through — just like Maren said. Nobody broke in." },
      { id: 'e_notice', x: 13, y: 9, kind: 'object', sprite: 'tablet',
        text: "VILLAGE NOTICE: Ration tokens issued at the well, dawn only. Curfew at dusk. Strangers report to the Council." },
      { id: 'e_supply', x: 18, y: 9, kind: 'object', sprite: 'barrel', once: 'ember_barrel',
        give: { item: 'salve', count: 2 },
        text: "A crate tucked behind the storehouse.", emptyText: "Empty now — you already cleared it out." },
      { id: 'forge_hand', x: 12, y: 7, facing: 'left', kind: 'human',
        colors: { hair: '#4a2a1a', body: '#7a4a2a', skin: '#d09868' },
        name: 'Forge-Hand',
        visibleIf: function () { return A.State.flag('leaveEmberreach'); },
        talk: function () { A.game.offerQuest('sq_maren'); } }
    ],
    warps: [
      { x: 10, y: 0, to: 'lakeforest', tx: 9, ty: 16, facing: 'up' },
      { x: 11, y: 0, to: 'lakeforest', tx: 9, ty: 16, facing: 'up' },
      { x: 2, y: 3, to: 'emberreach_forge', tx: 6, ty: 7, facing: 'up' },
      { x: 10, y: 15, to: 'route1', tx: 7, ty: 1, facing: 'down',
        requireFlag: 'leaveEmberreach', lockedMsg: "Kael: There's nothing for me south of here. Not yet." },
      { x: 11, y: 15, to: 'route1', tx: 7, ty: 1, facing: 'down',
        requireFlag: 'leaveEmberreach', lockedMsg: "Kael: There's nothing for me south of here. Not yet." }
    ]
  },

  // ===== BEAT 3: The Lake-Forest ========================================
  lakeforest: {
    name: 'Lake-Forest',
    ambient: 'rgba(26,36,58,0.13)',
    tiles: [
      'TTTTTTTTTTTTTTTTTTTT',
      'TTTTTTTLLLLLLTTTTTTT',
      'TTTTTT.LLLLLL.TTTTTT',
      'TTTTT..LLLLLL..TTTTT',
      'TTTTT.,,LLLL,,.TTTTT',
      'TTTT..,,,LL,,,..TTTT',
      'TTTT.,,**..**,,.TTTT',
      'TTTT.,,,....,,,.TTTT',
      'TTT..,,,,,,,,,,..TTT',
      'TTT.**,,,,,,,,**.TTT',
      'TTT..,,,,~~,,,,..TTT',
      'TTTT.,,,~~~~,,,.TTTT',
      'TTTT.,,,~~~~,,,.TTTT',
      'TTTT.,,**..**,,.TTTT',
      'TTTTT.,,....,,.TTTTT',
      'TTTTTT.,,..,,.TTTTTT',
      'TTTTTTT.,,,,.TTTTTTT',
      'TTTTTTTTT..TTTTTTTTT'
    ],
    spawn: { x: 9, y: 16, facing: 'up' },
    encounters: {
      requireFlag: 'metElari', rate: 0.14,
      table: [
        { s: 'sootmoth', min: 3, max: 5, w: 3 },
        { s: 'bogbloom', min: 3, max: 5, w: 3 },
        { s: 'glimmermoth', min: 4, max: 6, w: 2 },
        { s: 'puddlepup', min: 3, max: 5, w: 2 },
        { s: 'dustcrow', min: 4, max: 6, w: 2 },
        { s: 'cindermouse', min: 3, max: 5, w: 2 }
      ]
    },
    triggers: [
      { x: 9, y: 3, once: 'metElari', run: function () { A.Story.elariGlade(); } },
      { x: 10, y: 3, once: 'metElari', run: function () { A.Story.elariGlade(); } }
    ],
    npcs: [
      { id: 'elari_glade', x: 10, y: 2, facing: 'down', kind: 'creature', species: 'elari',
        visibleIf: function () { return !A.State.flag('metElari'); },
        talk: function () { A.Story.elariGlade(); } },
      { id: 'lf_stone', x: 6, y: 8, kind: 'object', sprite: 'tablet',
        text: "A stone half-sunk in moss, carved with a spiral. The grooves are warm to the touch." },
      { id: 'lf_cache', x: 13, y: 8, kind: 'object', sprite: 'sack', once: 'lf_cache',
        give: { item: 'bondorb', count: 1 },
        text: "A traveler's cache, long abandoned.", emptyText: "Just the empty pack now." }
    ],
    warps: [
      { x: 9, y: 17, to: 'emberreach', tx: 10, ty: 1, facing: 'down' },
      { x: 10, y: 17, to: 'emberreach', tx: 10, ty: 1, facing: 'down' }
    ]
  },

  // ===== BEAT 5 (approach): Route 1 =====================================
  route1: {
    name: 'Ashen Road',
    ambient: 'rgba(46,38,22,0.09)',
    tiles: [
      'TTTTTTT..TTTTTTT',
      'T,,,,,,,,,,,,,,T',
      'T,,**,,,,,,**,,T',
      'T,,,,,,,,,,,,,,T',
      'T,,,RR,,,,,,,,,T',
      'T,,,****,,,,,,,T',
      'T,,,****,,,,,,,T',
      'T,,,,,,,,,,,,,,T',
      'T,,,,,,RR,,,,,,T',
      'T,,,,,,,,,,,,,,T',
      'T,,,,,,,,****,,T',
      'T,,,,,,,,****,,T',
      'T,,,,,,,,,,,,,,T',
      'T,,RR,,,,,,RR,,T',
      'T,,,,,,,,,,,,,,T',
      'T,**,,,,,,,,**,T',
      'T,,,,,,,,,,,,,,T',
      'T,,,,,,,,,,,,,,T',
      'T,,,,,,,,,,,,,,T',
      'TTTTTTT..TTTTTTT'
    ],
    spawn: { x: 7, y: 1, facing: 'down' },
    encounters: {
      rate: 0.14,
      table: [
        { s: 'cindermouse', min: 4, max: 7, w: 3 },
        { s: 'boltvole', min: 4, max: 7, w: 3 },
        { s: 'dustcrow', min: 5, max: 8, w: 2 },
        { s: 'gravelkin', min: 5, max: 8, w: 2 },
        { s: 'sootmoth', min: 4, max: 6, w: 2 },
        { s: 'ferrospine', min: 7, max: 9, w: 1 }
      ]
    },
    npcs: [
      { id: 'route1_hound', x: 8, y: 9, facing: 'down', kind: 'wild', species: 'cinderhound', level: 8,
        visibleIf: function () { return !A.State.flag('route1_hound_done'); },
        wildFlag: 'route1_hound_done' },
      { id: 'r1_mile', x: 3, y: 3, kind: 'object', sprite: 'tablet',
        text: "A weathered milestone: 'ASHEN ROAD — Circle of Stone, 2 leagues south.'" },
      { id: 'r1_cart', x: 12, y: 7, kind: 'object', sprite: 'crate',
        text: "A cart, picked clean years ago. The axle has fused solid with rust." },
      { id: 'r1_stash', x: 12, y: 16, kind: 'object', sprite: 'barrel', once: 'r1_stash',
        give: { cinders: 60 },
        text: "Something glints under a broken slab of concrete.", emptyText: "Just rubble now." }
    ],
    warps: [
      { x: 7, y: 0, to: 'emberreach', tx: 10, ty: 14, facing: 'up' },
      { x: 8, y: 0, to: 'emberreach', tx: 10, ty: 14, facing: 'up' },
      { x: 7, y: 19, to: 'circle_stone', tx: 10, ty: 1, facing: 'down' },
      { x: 8, y: 19, to: 'circle_stone', tx: 11, ty: 1, facing: 'down' }
    ]
  },

  // ===== BEAT 5: Tribal Circle #1 — Circle of Stone =====================
  circle_stone: {
    name: 'Circle of Stone',
    ambient: 'rgba(40,42,52,0.08)',
    tiles: [
      '##########..##########',
      '#.........PP.........#',
      '#..###....PP...###...#',
      '#..###....PP...###...#',
      '#.........PP.........#',
      '#.........PP.........#',
      '#....HH...PP...HH....#',
      '#....HH...PP...DH....P',
      '#.........PP.........P',
      '#..*****..PP..*****..#',
      '#..*****..PP..*****..#',
      '#..*****..PP..*****..#',
      '#.........PP.........#',
      '#...HH....PP....HH...#',
      '#...HH....PP....HH...#',
      '#.........PP.........#',
      '#.......MMPPMM.......#',
      '##########..##########'
    ],
    spawn: { x: 10, y: 1, facing: 'down' },
    onEnter: function (first) { A.Story.circleStoneEnter(first); },
    encounters: {
      rate: 0.16,
      table: [
        { s: 'gravelkin', min: 8, max: 11, w: 3 },
        { s: 'boltvole', min: 8, max: 10, w: 2 },
        { s: 'ferrospine', min: 9, max: 12, w: 2 },
        { s: 'cindermouse', min: 8, max: 10, w: 2 },
        { s: 'dustcrow', min: 8, max: 11, w: 2 }
      ]
    },
    npcs: [
      { id: 'shopkeeper', x: 5, y: 8, facing: 'down', kind: 'human',
        colors: { hair: '#6a4a2a', body: '#4a6a4a', skin: '#e0b088' },
        name: 'Vendor', talk: function () { A.Story.shopkeeper(); } },
      { id: 'doran', x: 14, y: 5, facing: 'down', kind: 'human',
        colors: { hair: '#c05a2a', body: '#3a3a5a', skin: '#e8c090' },
        name: 'Doran', visibleIf: function () { return A.State.flag('metDoran'); },
        talk: function () { A.Story.doranStone(); } },
      { id: 'stonefolk1', x: 4, y: 4, facing: 'right', kind: 'human',
        colors: { hair: '#4a4a4a', body: '#6a6a72', skin: '#d8a878' },
        talk: ["The Circle of Stone keeps only one law: endure.",
               "The Cinderfall took everything soft from us. What's left is stone."] },
      { id: 'stonefolk2', x: 18, y: 13, facing: 'left', kind: 'human',
        colors: { hair: '#2a2a2a', body: '#7a6a5a', skin: '#e0b088' },
        talk: ["Elder Tovak has held the gate for forty years. Beat him and you've earned your Sigil.",
               "Nobody's managed it this season."] },
      { id: 'tovak', x: 8, y: 15, facing: 'right', kind: 'human',
        colors: { hair: '#d8d0c0', body: '#5a5a5a', skin: '#c89868' },
        name: 'Elder Tovak', talk: function () { A.Story.tovak(); } },
      { id: 'cs_memorial', x: 3, y: 4, kind: 'object', sprite: 'memorial',
        text: "MEMORIAL OF THE CINDERFALL. Below the names, three words are cut deep: 'WE ENDURED.'" },
      { id: 'cs_creed', x: 17, y: 4, kind: 'object', sprite: 'tablet',
        text: "A creed cut into the wall: 'The Circle of Stone bends to nothing. Not grief. Not the ash. Not you.'" },
      { id: 'cs_dummy', x: 2, y: 12, kind: 'object', sprite: 'dummy',
        text: "A straw practice dummy, packed with ash-grass. Wardens drill their Wyldkin against it." },
      { id: 'cs_plinth', x: 13, y: 15, kind: 'object', sprite: 'tablet',
        text: "The plinth where challengers kneel for the Sigil of Stone. Yours — if you can beat Elder Tovak." },
      { id: 'cs_supply', x: 19, y: 6, kind: 'object', sprite: 'crate', once: 'cs_supply',
        give: { item: 'greatersalve', count: 1 },
        text: "A merchant's crate, forgotten in the lee of a house.", emptyText: "Empty — you took what was inside." }
    ],
    warps: [
      { x: 10, y: 0, to: 'route1', tx: 7, ty: 18, facing: 'up' },
      { x: 11, y: 0, to: 'route1', tx: 8, ty: 18, facing: 'up' },
      { x: 21, y: 7, to: 'quarry_pass', tx: 1, ty: 6, facing: 'right' },
      { x: 21, y: 8, to: 'quarry_pass', tx: 1, ty: 6, facing: 'right' },
      { x: 15, y: 7, to: 'stone_hall', tx: 6, ty: 7, facing: 'up' },
      { x: 10, y: 17, to: 'route2', tx: 9, ty: 1, facing: 'down',
        requireFlag: 'sigil1', lockedMsg: "Kael: I should earn the Circle's Sigil before I move on." },
      { x: 11, y: 17, to: 'route2', tx: 10, ty: 1, facing: 'down',
        requireFlag: 'sigil1', lockedMsg: "Kael: I should earn the Circle's Sigil before I move on." }
    ]
  },

  // ===== BEAT 6: Route 2 — Ashborn Legion, first contact ================
  route2: {
    name: 'The Long Verge',
    ambient: 'rgba(44,36,22,0.09)',
    tiles: [
      'TTTTTTTTT..TTTTTTTTT',
      'T,,,,,,,,,,,,,,,,,,T',
      'T,,**,,,,,,,,,,**,,T',
      'T,,,,,,,,,,,,,,,,,,T',
      'T,,,,,,RR,,RR,,,,,,T',
      'P,,,,,,,,,,,,,,,,,,T',
      'P,,,,,,,,,,,,,,,,,,T',
      'T,,,,,,,,,,,,,,,,,,T',
      'T,,**,,,,,,,,,,**,,T',
      'T,,,,,,,,,,,,,,,,,,T',
      'T,,,,,,,,,,,,,,,,,,T',
      'TTTTTTTTT..TTTTTTTTT'
    ],
    spawn: { x: 9, y: 1, facing: 'down' },
    encounters: {
      rate: 0.14,
      table: [
        { s: 'dustcrow', min: 10, max: 13, w: 3 },
        { s: 'ferrospine', min: 11, max: 14, w: 2 },
        { s: 'boltvole', min: 10, max: 12, w: 2 },
        { s: 'cinderhound', min: 11, max: 13, w: 2 },
        { s: 'glimmermoth', min: 10, max: 12, w: 2 }
      ]
    },
    triggers: [
      { x: 9, y: 7, once: 'metCeris', run: function () { A.Story.ceris(); } },
      { x: 10, y: 7, once: 'metCeris', run: function () { A.Story.ceris(); } }
    ],
    npcs: [
      { id: 'ceris', x: 10, y: 5, facing: 'up', kind: 'human',
        colors: { hair: '#1a1a1a', body: '#3a2a2a', skin: '#c89060' },
        name: 'Ceris', talk: function () { A.Story.ceris(); } },
      { id: 'r2_fire', x: 4, y: 3, kind: 'object', sprite: 'sack',
        text: "A cold campfire ringed with stones. Someone shared a meal here, and recently." },
      { id: 'r2_mile', x: 15, y: 9, kind: 'object', sprite: 'tablet',
        text: "A milestone: 'THE LONG VERGE — Circle of the Weft ahead. Travelers are welcome.'" },
      { id: 'r2_stash', x: 4, y: 9, kind: 'object', sprite: 'barrel', once: 'r2_stash',
        give: { item: 'reviveember', count: 1 },
        text: "A Legion supply drop, half-buried. They won't miss one.", emptyText: "Emptied already." }
    ],
    warps: [
      { x: 9, y: 0, to: 'circle_stone', tx: 10, ty: 16, facing: 'up' },
      { x: 10, y: 0, to: 'circle_stone', tx: 11, ty: 16, facing: 'up' },
      { x: 0, y: 5, to: 'crossreed', tx: 18, ty: 7, facing: 'left' },
      { x: 0, y: 6, to: 'crossreed', tx: 18, ty: 7, facing: 'left' },
      { x: 9, y: 11, to: 'circle_haven', tx: 10, ty: 1, facing: 'down' },
      { x: 10, y: 11, to: 'circle_haven', tx: 11, ty: 1, facing: 'down' }
    ]
  },

  // ===== BEAT 7: Tribal Circle #2 — Circle of the Weft ==================
  circle_haven: {
    name: 'Circle of the Weft',
    ambient: 'rgba(40,56,28,0.09)',
    tiles: [
      'TTTTTTTTTT..TTTTTTTTTT',
      'TgggggggggPPgggggggggT',
      'TgfHHgggggPPgggggHHfgT',
      'TgfHHgggggPPgggggDHfgT',
      'TgggggggggPPgggggggggT',
      'Tggg~~~gggPPggg~~~gggT',
      'Tggg~~~gggPPggg~~~gggT',
      'TgggggggggPPgggggggggT',
      'TggffgggggPPgggggffggP',
      'TgggggggggPPgggggggggP',
      'TgggggggggPPgggggggggT',
      'TggHHgggggPPgggggHHggT',
      'TggHHgggggPPgggggHHggT',
      'TgggggggggPPgggggggggT',
      'TgggggggggPPgggggggggT',
      'TgggggggggPPgggggggggT',
      'TgggggggggPPgggggggggT',
      'TTTTTTTTTT..TTTTTTTTTT'
    ],
    spawn: { x: 10, y: 1, facing: 'down' },
    onEnter: function (first) { A.Story.havenEnter(first); },
    npcs: [
      { id: 'doran2', x: 8, y: 3, facing: 'down', kind: 'human',
        colors: { hair: '#c05a2a', body: '#3a3a5a', skin: '#e8c090' },
        name: 'Doran', talk: function () { A.Story.doranHaven(); } },
      { id: 'weftfolk1', x: 5, y: 8, facing: 'down', kind: 'human',
        colors: { hair: '#3a5a2a', body: '#4a7a5a', skin: '#d8a878' },
        talk: ["Welcome, traveler! Mind the seedlings by the water.",
               "The Weft doesn't pretend the Cinderfall didn't happen. We just decided to grow anyway."] },
      { id: 'weftfolk2', x: 16, y: 10, facing: 'left', kind: 'human',
        colors: { hair: '#6a4a6a', body: '#7a5a8a', skin: '#e0b088' },
        talk: ["Elder Sable can coax green from poisoned soil. Some say she coaxes it from people, too.",
               "You look like you've been carrying something heavy. Set it down a while."] },
      { id: 'sable', x: 14, y: 15, facing: 'left', kind: 'human',
        colors: { hair: '#e0d0b0', body: '#3a7a5a', skin: '#c89868' },
        name: 'Elder Sable', talk: function () { A.Story.sable(); } },
      { id: 'weft_kid', x: 6, y: 13, facing: 'down', kind: 'human',
        colors: { hair: '#4a3a22', body: '#c86a4a', skin: '#e8c090' },
        talk: ["Did you see my Puddlepup? It ran off thataway!", "It likes your moth. Everything likes your moth."] },
      { id: 'weft_plaque', x: 7, y: 4, kind: 'object', sprite: 'tablet',
        text: "Garden plaque: 'Every seed planted in poisoned soil is an argument with despair.' — Elder Sable" },
      { id: 'weft_shrine', x: 14, y: 7, kind: 'object', sprite: 'memorial',
        text: "A small shrine over the spring. Cups of clean water are left out for anyone who passes through." },
      { id: 'weft_stall', x: 6, y: 10, kind: 'object', sprite: 'crate',
        text: "A seed stall. 'Take what you need, leave what you can' — the Weft's only real rule." },
      { id: 'weft_gift', x: 16, y: 7, kind: 'object', sprite: 'sack', once: 'weft_gift',
        give: { item: 'greatersalve', count: 1 },
        text: "A guest basket, set out the Weft way.", emptyText: "You've already taken the Weft's welcome." },
      { id: 'trial_master', x: 13, y: 9, facing: 'down', kind: 'human', name: 'Trial-Master',
        colors: { hair: '#d8c090', body: '#5a7a4a', skin: '#c89868' },
        visibleIf: function () { return A.State.flag('act1done'); },
        talk: function () { A.game.trialMaster(); } }
    ],
    warps: [
      { x: 10, y: 0, to: 'route2', tx: 9, ty: 10, facing: 'up' },
      { x: 11, y: 0, to: 'route2', tx: 10, ty: 10, facing: 'up' },
      { x: 21, y: 8, to: 'fenway', tx: 1, ty: 6, facing: 'right' },
      { x: 21, y: 9, to: 'fenway', tx: 1, ty: 6, facing: 'right' },
      { x: 17, y: 3, to: 'weft_green', tx: 6, ty: 7, facing: 'up' },
      { x: 10, y: 17, to: 'corium_ridge', tx: 9, ty: 12, facing: 'down',
        requireFlag: 'sigil2', lockedMsg: "Kael: The path beyond the Weft can wait until I've earned Sable's Sigil." },
      { x: 11, y: 17, to: 'corium_ridge', tx: 10, ty: 12, facing: 'down',
        requireFlag: 'sigil2', lockedMsg: "Kael: The path beyond the Weft can wait until I've earned Sable's Sigil." }
    ]
  },

  // ===== BEAT 8 & 9: Corium Ridge — the sighting + Act 1 close ===========
  corium_ridge: {
    name: 'Cinderfall Overlook',
    ambient: 'rgba(60,24,9,0.15)',
    tiles: [
      'TTTTTTTTTTTTTTTTTTTT',
      'TRRRRRRRRRRRRRRRRRRT',
      'TrrrrrrrrrrrrrrrrrrT',
      'Trrrr,,,,,,,,,,rrrrT',
      'Trrr,,,,,,,,,,,,rrrT',
      'Trrrr,,,,,,,,,,rrrrT',
      'TrrrrrrrrrrrrrrrrrrT',
      'TrrrrrrrrrrrrrrrrrrT',
      'TrrrrrrrrrrrrrrrrrrT',
      'TrrrrrrrrrrrrrrrrrrT',
      'TrrrrrrrrrrrrrrrrrrT',
      'TrrrrrrrrrrrrrrrrrrT',
      'Trrrrrrrrr..rrrrrrrT',
      'TTTTTTTTT..TTTTTTTTT'
    ],
    spawn: { x: 9, y: 12, facing: 'up' },
    triggers: [
      { x: 9, y: 2, once: 'coriumSeen', run: function () { A.Story.coriumSighting(); } },
      { x: 10, y: 2, once: 'coriumSeen', run: function () { A.Story.coriumSighting(); } }
    ],
    npcs: [
      { id: 'ridge_cairn', x: 5, y: 4, kind: 'object', sprite: 'memorial',
        text: "A cairn of half-melted Warden badges. Others came to see it, too. Not all of them left." },
      { id: 'ridge_dose', x: 14, y: 4, kind: 'object', sprite: 'terminal',
        text: "A cracked dosimeter on a post, needle pinned deep in the red. It has read like this for years." },
      { id: 'ridge_pack', x: 14, y: 8, kind: 'object', sprite: 'sack', once: 'ridge_cache',
        give: { item: 'strongorb', count: 1 },
        text: "A dead Warden's pack. One last Strong Orb inside. Take it — carry them a little further.",
        emptyText: "The pack is empty now." }
    ],
    warps: [
      { x: 9, y: 13, to: 'circle_haven', tx: 10, ty: 16, facing: 'up' },
      { x: 10, y: 13, to: 'circle_haven', tx: 11, ty: 16, facing: 'up' }
    ]
  },

  // =======================================================================
  // ===== EXPANDED WORLD (optional branches off the Act 1 spine) ==========
  // =======================================================================

  // ---- WEST BRANCH: Ashen Waste route -> Cinderhearth (Legion city) -----
  ashen_reach: {
    name: 'The Ashen Waste',
    ambient: 'rgba(52,30,16,0.10)',
    tiles: [
      'TTTTTTTTTTTTTTTTTT',
      'T,,rr,,,,,,,,rr,,T',
      'T,,,,,,RR,,,,,,,,T',
      'T,rr,,,,,,,,**,,,T',
      'T,,,,,,,,,,,,,,,,T',
      'T,,**,,,,RR,,,,,,T',
      'P,,,,,,,,,,,,,,,,P',
      'P,,,,,,,,,,,,,,,,P',
      'T,,,,RR,,,,,,rr,,T',
      'T,,,,,,,,**,,,,,,T',
      'T,rr,,,,,,,,,,RR,T',
      'T,,,,,,RR,,,,,,,,T',
      'T,,**,,,,,,,,rr,,T',
      'TTTTTTTTTTTTTTTTTT'
    ],
    spawn: { x: 1, y: 6, facing: 'right' },
    encounters: {
      rate: 0.13,
      table: [
        { s: 'cindermouse', min: 12, max: 15, w: 3 },
        { s: 'cinderkin', min: 12, max: 15, w: 2 },
        { s: 'cinderhound', min: 13, max: 16, w: 2 },
        { s: 'dustcrow', min: 12, max: 15, w: 2 },
        { s: 'ferrospine', min: 14, max: 17, w: 2 }
      ]
    },
    npcs: [
      { id: 't_bram', x: 4, y: 4, facing: 'down', kind: 'trainer', name: 'Legion Scout Bram', scale: true,
        colors: { hair: '#2a2a2a', body: '#5a3a3a', skin: '#c89060' },
        team: [ { s: 'cinderkin', lvl: 14 }, { s: 'cinderhound', lvl: 15, boss: true } ], reward: 100, trainerFlag: 't_bram',
        introText: 'Legion Scout Bram: Nobody crosses the Waste without a word with me first. Show me what you run with.',
        afterText: 'Bram: Clean line, stray. The Waste respects that.' },
      { id: 't_sela', x: 13, y: 7, facing: 'left', kind: 'trainer', name: 'Ash-Runner Sela', scale: true,
        colors: { hair: '#5a3a1a', body: '#7a4a2a', skin: '#d8a070' },
        team: [ { s: 'dustcrow', lvl: 14 }, { s: 'cindermouse', lvl: 15, boss: true } ], reward: 80, trainerFlag: 't_sela',
        introText: 'Ash-Runner Sela: You move like you have somewhere to be. So do I. Make it quick.',
        afterText: 'Sela: Fast enough. Go on, then.' },
      { id: 'aw_wreck', x: 8, y: 4, kind: 'object', sprite: 'crate',
        text: "A convoy wreck, stripped to the frame. Whatever the Legion was hauling, it's long gone." },
      { id: 'aw_cache', x: 12, y: 9, kind: 'object', sprite: 'barrel', once: 'aw_cache',
        give: { item: 'greatersalve', count: 1 },
        text: "A supply drum wedged under a lean of rebar.", emptyText: "Emptied already." }
    ],
    signs: [
      { x: 6, y: 2, text: "The waste between the Circles. Nothing grows here that the Cinderfall didn't first kill." }
    ],
    warps: [
      { x: 0, y: 6, to: 'cinderhearth', tx: 10, ty: 16, facing: 'up' },
      { x: 0, y: 7, to: 'cinderhearth', tx: 11, ty: 16, facing: 'up' },
      { x: 17, y: 6, to: 'crossreed', tx: 1, ty: 7, facing: 'right' },
      { x: 17, y: 7, to: 'crossreed', tx: 1, ty: 7, facing: 'right' }
    ]
  },

  cinderhearth: {
    name: 'Cinderhearth',
    ambient: 'rgba(60,26,12,0.12)',
    tiles: [
      '######################',
      '#eeeeeeeeeeeeeeeeeeee#',
      '#eBBBBeeeeeeeeeeBBBBe#',
      '#eHHDHeeeeeeeeeeHDHHe#',
      '#eeeeeeeeeeeeeeeeeeee#',
      '#eeeeeeeeeeeeeeeeeeee#',
      '#eeeeeeeeMMeeeeeeeeee#',
      '#eeeeeeeeeeeeeeeeeeee#',
      '#eeeeeeeeeeeeeeeeeeee#',
      '#eBBBBeeeeeeeeeeBBBBe#',
      '#eHHHHeeeeeeeeeeHHHHe#',
      '#eeeeeeeeeeeeeeeeeeee#',
      '#eeeeeeeeeeeeeeeeeeee#',
      '#eeeeeeeeeeeeeeeeeeee#',
      '#eeeeBBBBBBBBeeeeeeee#',
      '#eeeeHHHHHHHHeeeeeeee#',
      '#eeeeeeeeeeeeeeeeeeee#',
      '##########..##########'
    ],
    spawn: { x: 10, y: 16, facing: 'up' },
    npcs: [
      { id: 'ch_officer', x: 13, y: 7, facing: 'down', kind: 'human',
        colors: { hair: '#2a2a2a', body: '#5a3a3a', skin: '#c89060' },
        name: 'Legion Officer',
        talk: ["Cinderhearth holds the western line. Every soul here lost something to the fall — and decided to make the ash pay for it.",
               "You're the stray from Emberreach. Word travels. Keep your Wyldkin close and your questions quiet."] },
      { id: 'ch_recruit', x: 6, y: 12, facing: 'right', kind: 'human',
        colors: { hair: '#3a2a1a', body: '#6a4a3a', skin: '#e0b088' },
        talk: ["They drill us at dawn on the scorch-yard. Say the heat makes you honest.",
               "Ceris used to teach the recruits. Then she went quiet and asked for the road instead."] },
      { id: 'ch_forge', x: 15, y: 12, facing: 'left', kind: 'human',
        colors: { hair: '#5a3a1a', body: '#7a4a2a', skin: '#d8a070' },
        talk: ["The forge runs on salvaged coke and stubbornness. Mind the sparks."] },
      { id: 'ch_supply_clerk', x: 10, y: 10, facing: 'down', kind: 'human',
        colors: { hair: '#3a3a3a', body: '#5a4a3a', skin: '#c89060' },
        name: 'Supply Clerk',
        visibleIf: function () { return A.State.flag('sigil1'); },
        talk: function () { A.game.offerQuest('sq_ember'); } },
      { id: 'ch_terminal', x: 8, y: 8, kind: 'object', sprite: 'terminal',
        text: "A Legion muster board. Patrol rosters, casualty lists. The second column is much longer than the first." },
      { id: 'ch_supply', x: 18, y: 8, kind: 'object', sprite: 'barrel', once: 'ch_supply',
        give: { item: 'strongorb', count: 1 },
        text: "A quartermaster's drum left unlatched.", emptyText: "Empty now." }
    ],
    signs: [
      { x: 9, y: 6, text: "MONUMENT OF THE WESTERN LINE. 'They burned so the rest could keep the cold.'" },
      { x: 6, y: 15, text: "Cinderhearth Armoury — Legion issue only. The lock has been changed twice this month." }
    ],
    warps: [
      { x: 10, y: 17, to: 'ashen_reach', tx: 1, ty: 6, facing: 'right' },
      { x: 11, y: 17, to: 'ashen_reach', tx: 1, ty: 6, facing: 'right' },
      { x: 4, y: 3, to: 'cinderhearth_command', tx: 6, ty: 7, facing: 'up' },
      { x: 17, y: 3, to: 'cinderhearth_barracks', tx: 6, ty: 7, facing: 'up' }
    ]
  },

  // ---- EAST BRANCH: Quarry Pass -> Voltspire (Spark salvage-city) --------
  quarry_pass: {
    name: 'Quarry Pass',
    ambient: 'rgba(40,42,50,0.09)',
    tiles: [
      'TTTTTTTTTTTTTTTTTT',
      'T,,RR,,,,,,RR,,,,T',
      'T,,,,,,,,,,,,,,,,T',
      'T,RR,,**,,,,,RR,,T',
      'T,,,,,,,,,,,,,,,,T',
      'T,,,,,,RR,,**,,,,T',
      'P,,,,,,,,,,,,,,,,P',
      'P,,,,,,,,,,,,,,,,P',
      'T,,**,,,,RR,,,,,,T',
      'T,,,,,,,,,,,,RR,,T',
      'T,RR,,,,**,,,,,,,T',
      'T,,,,,,,,,,,,,,,,T',
      'T,,,,RR,,,,,,**,,T',
      'TTTTTTTTTTTTTTTTTT'
    ],
    spawn: { x: 1, y: 6, facing: 'right' },
    encounters: {
      rate: 0.14,
      table: [
        { s: 'gravelkin', min: 13, max: 16, w: 3 },
        { s: 'slaglet', min: 13, max: 16, w: 2 },
        { s: 'fizzle', min: 13, max: 15, w: 2 },
        { s: 'arclet', min: 15, max: 17, w: 1 },
        { s: 'ferrospine', min: 14, max: 17, w: 2 },
        { s: 'boltvole', min: 13, max: 16, w: 1 }
      ]
    },
    npcs: [
      { id: 't_doss', x: 6, y: 4, facing: 'down', kind: 'trainer', name: 'Quarryhand Doss', scale: true,
        colors: { hair: '#4a4a4a', body: '#6a6a72', skin: '#d8a878' },
        team: [ { s: 'slaglet', lvl: 15 }, { s: 'gravelkin', lvl: 16, boss: true } ], reward: 120, trainerFlag: 't_doss',
        introText: "Quarryhand Doss: Voltspire's my beat. You want the pass, you get past me first.",
        afterText: 'Doss: Solid work. Mind the rockfall on your way through.' },
      { id: 't_wick', x: 12, y: 11, facing: 'up', kind: 'trainer', name: 'Sparkhand Wick', scale: true,
        colors: { hair: '#3a3a4a', body: '#4a5a6a', skin: '#e0b088' },
        team: [ { s: 'fizzle', lvl: 15 }, { s: 'boltvole', lvl: 16, boss: true } ], reward: 100, trainerFlag: 't_wick',
        introText: "Sparkhand Wick: Caught a live one in the junction boxes this morning. Want to meet it?",
        afterText: 'Wick: Ha! Good current in your team. Head on up to the Spire.' },
      { id: 'qp_rig', x: 9, y: 4, kind: 'object', sprite: 'crate',
        text: "An abandoned quarry rig. The Circle of Stone cut its foundations from pits like this." },
      { id: 'qp_cache', x: 4, y: 10, kind: 'object', sprite: 'barrel', once: 'qp_cache',
        give: { cinders: 120 },
        text: "A pay-tin dropped in the scree, still sealed.", emptyText: "Just gravel now." }
    ],
    signs: [
      { x: 11, y: 1, text: "QUARRY PASS. Rockfall frequent. Voltspire salvage-crews have right of way." }
    ],
    warps: [
      { x: 0, y: 6, to: 'circle_stone', tx: 20, ty: 7, facing: 'left' },
      { x: 0, y: 7, to: 'circle_stone', tx: 20, ty: 7, facing: 'left' },
      { x: 17, y: 6, to: 'voltspire', tx: 10, ty: 16, facing: 'up' },
      { x: 17, y: 7, to: 'voltspire', tx: 11, ty: 16, facing: 'up' }
    ]
  },

  voltspire: {
    name: 'Voltspire',
    ambient: 'rgba(20,30,44,0.12)',
    tiles: [
      '######################',
      '#cccccccccccccccccccc#',
      '#cBBBBccccccccccBBBBc#',
      '#cHHDHccccccccccHDHHc#',
      '#cccccccccccccccccccc#',
      '#cccccccccccccccccccc#',
      '#cccccccciicccccccccc#',
      '#cccccccccccccccccccc#',
      '#cccccccccccccccccccc#',
      '#cBBBBccccccccccBBBBc#',
      '#cHHHHccccccccccHHHHc#',
      '#cccccccccccccccccccc#',
      '#cccccccccccccccccccc#',
      '#cccccccccccccccccccc#',
      '#ccccBBBBBBBBcccccccc#',
      '#ccccHHHHHHHHcccccccc#',
      '#cccccccccccccccccccc#',
      '##########..##########'
    ],
    spawn: { x: 10, y: 16, facing: 'up' },
    npcs: [
      { id: 'vs_tinker', x: 6, y: 7, facing: 'down', kind: 'human',
        colors: { hair: '#3a3a4a', body: '#4a5a6a', skin: '#d8a878' },
        name: 'Salvage-Tinker',
        talk: function () { A.game.offerQuest('sq_voltspire'); } },
      { id: 'vs_kid', x: 15, y: 8, facing: 'left', kind: 'human',
        colors: { hair: '#2a2a2a', body: '#6a5a3a', skin: '#e0b088' },
        talk: ["When the spire's lamps flicker, the whole town holds its breath. No lamps, no Voltspire.",
               "Sparkwork Wyldkin nest in the conduits. Don't stick your hand where the hum is loudest."] },
      { id: 'vs_line', x: 12, y: 12, facing: 'up', kind: 'human',
        colors: { hair: '#4a3a2a', body: '#5a6a4a', skin: '#d8a070' },
        talk: ["Line's live from the ridge turbines. Careful where you step, stray."] },
      { id: 'vs_terminal', x: 9, y: 8, kind: 'object', sprite: 'terminal',
        text: "A load-balancing panel, half its gauges dark. Someone keeps it running with sheer bloody-mindedness." },
      { id: 'vs_supply', x: 18, y: 12, kind: 'object', sprite: 'barrel', once: 'vs_supply',
        give: { item: 'reviveember', count: 1 },
        text: "A crate of spare cells, one still warm.", emptyText: "Spent." }
    ],
    signs: [
      { x: 9, y: 6, text: "THE SPIRE CORE — salvaged reactor stack. 'It gave the old world light, then took it away. We only borrow.'" },
      { x: 6, y: 15, text: "Voltspire Workshop — trade in salvage, trade out sparks." }
    ],
    warps: [
      { x: 10, y: 17, to: 'quarry_pass', tx: 16, ty: 6, facing: 'left' },
      { x: 11, y: 17, to: 'quarry_pass', tx: 16, ty: 6, facing: 'left' },
      { x: 4, y: 3, to: 'voltspire_workshop', tx: 6, ty: 7, facing: 'up' },
      { x: 17, y: 3, to: 'voltspire_grid', tx: 6, ty: 7, facing: 'up' }
    ]
  },

  // ---- SOUTH-WEST BRANCH: Crossreed (trade town) ------------------------
  crossreed: {
    name: 'Crossreed',
    ambient: 'rgba(46,38,22,0.08)',
    tiles: [
      '####################',
      '#cccccccccccccccccc#',
      '#cBBBBcccccccBBBBcc#',
      '#cHHDHcccccccHHHHcc#',
      '#cccccccccccccccccc#',
      '#ccccccccMMcccccccc#',
      '#cccccccccccccccccc#',
      'PccccccccccccccccccP',
      'PccccccccccccccccccP',
      '#cccccccccccccccccc#',
      '#ccccBBBBcccccccccc#',
      '#ccccHHHHcccccccccc#',
      '#cccccccccccccccccc#',
      '#cccccccccccccccccc#',
      '#########..#########'
    ],
    spawn: { x: 9, y: 13, facing: 'up' },
    npcs: [
      { id: 'cr_trader', x: 12, y: 7, facing: 'down', kind: 'human',
        colors: { hair: '#5a3a1a', body: '#7a6a3a', skin: '#e0b088' },
        name: 'Reed-Trader',
        talk: function () { A.game.offerQuest('sq_crossreed'); } },
      { id: 'cr_pilgrim', x: 6, y: 9, facing: 'right', kind: 'human',
        colors: { hair: '#c0b0d0', body: '#4a3a6a', skin: '#d0a878' },
        talk: ["I'm bound for Cael Hollow. They say the archive there remembers things the rest of us chose to forget.",
               "The road south gets strange. The air gets... thin, somehow. Like it's listening."] },
      { id: 'cr_merchant', x: 14, y: 11, facing: 'down', kind: 'human',
        colors: { hair: '#3a2a1a', body: '#6a5a3a', skin: '#d8a070' },
        name: 'Exchange Clerk',
        talk: function () { A.game.openShop('crossreed', 'Exchange Clerk', "Crossreed Exchange — supplies for every road out of here. Everyone stocks up before the fork. What'll it be?"); } },
      { id: 'cr_well', x: 14, y: 8, kind: 'object', sprite: 'sack', once: 'cr_well',
        give: { item: 'greatersalve', count: 2 },
        text: "A traveller's dropped satchel, handed in and never claimed.", emptyText: "Claimed at last — by you." },
      { id: 'cr_naturalist', x: 9, y: 11, facing: 'right', kind: 'human',
        colors: { hair: '#8a7a6a', body: '#4a6a4a', skin: '#d8b090' },
        name: 'Wandering Naturalist',
        talk: function () { A.game.offerQuest('sq_naturalist'); } }
    ],
    signs: [
      { x: 9, y: 5, text: "CROSSREED WAYSTONE — N: Circle of Stone · W: Cinderhearth · S: Cael Hollow. Mind the fork." }
    ],
    warps: [
      { x: 9, y: 14, to: 'hollow_path', tx: 8, ty: 1, facing: 'down' },
      { x: 10, y: 14, to: 'hollow_path', tx: 8, ty: 1, facing: 'down' },
      { x: 0, y: 7, to: 'ashen_reach', tx: 16, ty: 6, facing: 'left' },
      { x: 0, y: 8, to: 'ashen_reach', tx: 16, ty: 6, facing: 'left' },
      { x: 19, y: 7, to: 'route2', tx: 1, ty: 5, facing: 'right' },
      { x: 19, y: 8, to: 'route2', tx: 1, ty: 5, facing: 'right' },
      { x: 4, y: 3, to: 'crossreed_inn', tx: 6, ty: 7, facing: 'up' }
    ]
  },

  // ---- SOUTH BRANCH: Hollow Path -> Cael Hollow (Umbra/Memory city) -----
  hollow_path: {
    name: 'The Hollow Path',
    ambient: 'rgba(30,22,44,0.13)',
    tiles: [
      'TTTTTTTT..TTTTTTTT',
      'T,,,,,,,,,,,,,,,,T',
      'T,**,,,,,,,,,**,,T',
      'T,,,,,TT,,TT,,,,,T',
      'T,,,,,,,,,,,,,,,,T',
      'T,,**,,,,,,,,,,,,T',
      'T,,,,,,TT,,,,**,,T',
      'T,,,,,,,,,,,,,,,,T',
      'T,,,,,,,,,,TT,,,,T',
      'T,**,,,,,,,,,,,,,T',
      'T,,,,,TT,,,,,**,,T',
      'T,,,,,,,,,,,,,,,,T',
      'T,,,,,,,,,,,,,,,,T',
      'TTTTTTTT..TTTTTTTT'
    ],
    spawn: { x: 8, y: 1, facing: 'down' },
    encounters: {
      rate: 0.15,
      table: [
        { s: 'gloamkit', min: 15, max: 18, w: 3 },
        { s: 'sootmoth', min: 15, max: 18, w: 2 },
        { s: 'umbrafang', min: 17, max: 19, w: 1 },
        { s: 'glimmermoth', min: 15, max: 18, w: 2 },
        { s: 'echoling', min: 16, max: 18, w: 1 }
      ]
    },
    npcs: [
      { id: 't_yew', x: 4, y: 4, facing: 'down', kind: 'trainer', name: 'Pilgrim Yew', scale: true,
        colors: { hair: '#c0b0d0', body: '#4a3a6a', skin: '#d0a878' },
        team: [ { s: 'gloamkit', lvl: 17 }, { s: 'sootmoth', lvl: 18, boss: true } ], reward: 130, trainerFlag: 't_yew',
        introText: 'Pilgrim Yew: The Hollow tests everyone who walks to it. Consider me the first test.',
        afterText: 'Yew: The fog will let you through now. It was only ever waiting to see your heart.' },
      { id: 't_wardash', x: 13, y: 11, facing: 'up', kind: 'trainer', name: 'Hollow-Warden Esk', scale: true,
        colors: { hair: '#8a7a9a', body: '#3a4a5a', skin: '#d8b088' },
        team: [ { s: 'echoling', lvl: 17 }, { s: 'glimmermoth', lvl: 18, boss: true } ], reward: 140, trainerFlag: 't_wardash',
        introText: "Hollow-Warden Esk: You keep a Memory-kin. So does the Hollow. Let's see whose remembers better.",
        afterText: 'Esk: Your Elari hums a truer note than mine. Go and meet the archive.' },
      { id: 'hp_stone', x: 9, y: 7, kind: 'object', sprite: 'tablet',
        text: "A wayshrine spiral, same as the one in the lake-forest. Warm under a cold sky. Elari's hum answers it." },
      { id: 'hp_cache', x: 13, y: 10, kind: 'object', sprite: 'sack', once: 'hp_cache',
        give: { item: 'strongorb', count: 1 },
        text: "A pilgrim's offering left in a hollow, never collected.", emptyText: "Only the hollow remains." }
    ],
    signs: [
      { x: 2, y: 2, text: "The fog thickens the further you go. The trees here don't creak — they wait." }
    ],
    warps: [
      { x: 8, y: 0, to: 'crossreed', tx: 9, ty: 13, facing: 'up' },
      { x: 9, y: 0, to: 'crossreed', tx: 9, ty: 13, facing: 'up' },
      { x: 8, y: 13, to: 'cael_hollow', tx: 10, ty: 16, facing: 'up' },
      { x: 9, y: 13, to: 'cael_hollow', tx: 11, ty: 16, facing: 'up' }
    ]
  },

  cael_hollow: {
    name: 'Cael Hollow',
    ambient: 'rgba(30,22,44,0.15)',
    tiles: [
      '######################',
      '#rrrrrrrrrrrrrrrrrrrr#',
      '#rBBBBrrrrrrrrrrBBBBr#',
      '#rHHDHrrrrrrrrrrHDHHr#',
      '#rrrrrrrrrrrrrrrrrrrr#',
      '#rrrrrrrrrrrrrrrrrrrr#',
      '#rrrrrrrrMMrrrrrrrrrr#',
      '#rrrrrrrrrrrrrrrrrrrr#',
      '#rrrrrrrrrrrrrrrrrrrr#',
      '#rBBBBrrrrrrrrrrBBBBr#',
      '#rHHHHrrrrrrrrrrHHHHr#',
      '#rrrrrrrrrrrrrrrrrrrr#',
      '#rrrrvvvvvvvvrrrrrrrr#',
      '#rrrrvvvvvvvvrrrrrrrr#',
      '#rrrrBBBBBBBBrrrrrrrr#',
      '#rrrrHHHHHHHHrrrrrrrr#',
      '#rrrrrrrrrrrrrrrrrrrr#',
      '##########..##########'
    ],
    spawn: { x: 10, y: 16, facing: 'up' },
    npcs: [
      { id: 'cael_keeper', x: 13, y: 7, facing: 'down', kind: 'human',
        colors: { hair: '#c0b0d0', body: '#4a3a6a', skin: '#d0a878' },
        name: 'Hollow-Keeper',
        talk: ["Welcome to Cael Hollow. We are the town that sits atop what the old world buried — and we keep its memory so it stays buried.",
               "Your moth-wisp. Elari. It has been here before, hasn't it? No — it will have been. Time is loose, this close to the Deepvault.",
               "Ask me nothing more. Some doors are sealed for mercy, not secrecy."] },
      { id: 'cael_scribe', x: 6, y: 8, facing: 'right', kind: 'human',
        colors: { hair: '#8a7a9a', body: '#3a4a5a', skin: '#d8b088' },
        talk: ["We copy the old records by hand before they rot. Half of it is nonsense. The other half we're afraid to understand.",
               "CINDER-0. You've not heard the name yet. You will."] },
      { id: 'cael_relay', x: 9, y: 8, kind: 'object', sprite: 'terminal',
        text: "An archive relay, humming. The screen scrolls the same fragment over and over: '...the vault must not be opened from within...'" },
      { id: 'cael_offering', x: 16, y: 12, kind: 'object', sprite: 'sack', once: 'cael_offering',
        give: { item: 'strongorb', count: 2 },
        text: "An offering niche, its keeper long gone.", emptyText: "The niche is bare." }
    ],
    signs: [
      { x: 9, y: 6, text: "THE REMEMBERING STONE. Names with no dates. Dates with no names. 'We hold what the fall unmade.'" },
      { x: 6, y: 15, text: "SEALED VAULT ANNEXE — no entry. The seal is Deepvault-era. Nobody living set it." }
    ],
    warps: [
      { x: 10, y: 17, to: 'hollow_path', tx: 8, ty: 12, facing: 'up' },
      { x: 11, y: 17, to: 'hollow_path', tx: 8, ty: 12, facing: 'up' },
      { x: 4, y: 3, to: 'cael_archive', tx: 6, ty: 7, facing: 'up' },
      { x: 17, y: 3, to: 'cael_vault', tx: 6, ty: 7, facing: 'up' }
    ]
  },

  // ---- FAR-SOUTH BRANCH: Fenway -> Reedhollow -> Salt Road -> Tidereach -
  fenway: {
    name: 'The Fenway',
    ambient: 'rgba(30,44,34,0.12)',
    tiles: [
      'TTTTTTTTTTTTTTTTTT',
      'T,gg,,mm,,,gg,,,,T',
      'T,,,mmmm,,,,,mm,,T',
      'T,mm,,,,mmm,,,,,,T',
      'T,,,gg,,,,mm,,gg,T',
      'Tmm,,,,,,mm,,,,,,T',
      'P,,,,mm,,,,,,mm,,P',
      'P,,gg,,,,mmm,,,,,P',
      'T,,,,mm,,,,,gg,,,T',
      'T,mm,,,,gg,,,,mm,T',
      'T,,,,mm,,,,mm,,,,T',
      'T,gg,,,,mm,,,,gg,T',
      'T,,,mm,,,,,,mm,,,T',
      'TTTTTTTTTTTTTTTTTT'
    ],
    spawn: { x: 1, y: 6, facing: 'right' },
    encounters: {
      rate: 0.17,
      table: [
        { s: 'bogbloom', min: 15, max: 18, w: 3 },
        { s: 'thornbud', min: 15, max: 18, w: 2 },
        { s: 'brinelet', min: 15, max: 18, w: 2 },
        { s: 'puddlepup', min: 15, max: 18, w: 2 },
        { s: 'marshmaw', min: 18, max: 21, w: 1 },
        { s: 'glimmermoth', min: 15, max: 17, w: 1 }
      ]
    },
    npcs: [
      { id: 't_ruck', x: 4, y: 4, facing: 'down', kind: 'trainer', name: 'Fen-Angler Ruck', scale: true,
        colors: { hair: '#3a2a1a', body: '#3a6a7a', skin: '#d8a878' },
        team: [ { s: 'brinelet', lvl: 17 }, { s: 'puddlepup', lvl: 18, boss: true } ], reward: 130, trainerFlag: 't_ruck',
        introText: 'Fen-Angler Ruck: Landed more than fish out here today. Care to be the catch?',
        afterText: 'Ruck: Slippery team you got. Reedhollow\'s just east.' },
      { id: 't_isla', x: 13, y: 11, facing: 'up', kind: 'trainer', name: 'Reed-Keeper Isla', scale: true,
        colors: { hair: '#3a5a2a', body: '#4a7a5a', skin: '#e0b088' },
        team: [ { s: 'thornbud', lvl: 17 }, { s: 'bogbloom', lvl: 18, boss: true } ], reward: 130, trainerFlag: 't_isla',
        introText: 'Reed-Keeper Isla: The Weft sends me to tend the fen. The fen sends me you, apparently.',
        afterText: 'Isla: Green grows where you tread. Good. We need more of that.' },
      { id: 'fen_boat', x: 9, y: 3, kind: 'object', sprite: 'crate',
        text: "A flat-bottomed fen boat, hull patched a dozen times. Reedhollow folk pole these through the shallows." },
      { id: 'fen_cache', x: 12, y: 9, kind: 'object', sprite: 'barrel', once: 'fen_cache',
        give: { item: 'reviveember', count: 1 },
        text: "A crab-trap snagged something better than crabs.", emptyText: "Empty and dripping." }
    ],
    signs: [
      { x: 2, y: 1, text: "THE FENWAY. Stay to the reeds you can see. The Weft drains its poisoned water down through here — and it comes out clean." }
    ],
    warps: [
      { x: 0, y: 6, to: 'circle_haven', tx: 20, ty: 8, facing: 'left' },
      { x: 0, y: 7, to: 'circle_haven', tx: 20, ty: 8, facing: 'left' },
      { x: 17, y: 6, to: 'reedhollow', tx: 9, ty: 1, facing: 'down' },
      { x: 17, y: 7, to: 'reedhollow', tx: 9, ty: 1, facing: 'down' }
    ]
  },

  reedhollow: {
    name: 'Reedhollow',
    ambient: 'rgba(30,44,34,0.12)',
    tiles: [
      '#########..#########',
      '#bbbbbbbbbbbbbbbbbb#',
      '#bBBBBbbbbbbbBBBBbb#',
      '#bHHDHbbbbbbbHHHHbb#',
      '#bbbbbbbbbbbbbbbbbb#',
      '#bbbbbbb~~bbbbbbbbb#',
      '#bbbbbbb~~bbbbbbbbb#',
      '#bbbbbbbbbbbbbbbbbb#',
      '#bbbbbbbbbbbbbbbbbb#',
      '#bbBBBBbbbbbbbbbbbb#',
      '#bbHHHHbbbbbbbbbbbb#',
      '#bbbbbbbbbbbbbbbbbb#',
      '#bbbbbbbbbbbbbbbbbb#',
      '#bbbbbbbbbbbbbbbbbb#',
      '#########..#########'
    ],
    spawn: { x: 9, y: 1, facing: 'down' },
    npcs: [
      { id: 'rh_angler', x: 12, y: 8, facing: 'down', kind: 'human',
        colors: { hair: '#3a2a1a', body: '#3a6a7a', skin: '#d8a878' },
        name: 'Old Angler',
        talk: function () { A.game.offerQuest('sq_reedhollow'); } },
      { id: 'rh_child', x: 6, y: 12, facing: 'right', kind: 'human',
        colors: { hair: '#4a3a22', body: '#5a7a6a', skin: '#e8c090' },
        talk: ["Puddlepup keeps my boots dry! Well. Drier.", "Salt Road's south. It smells like the whole sky got wet."] },
      { id: 'rh_dock', x: 14, y: 6, kind: 'object', sprite: 'barrel', once: 'rh_dock',
        give: { cinders: 90 },
        text: "A catch-tin left on the dock, coins still inside.", emptyText: "Emptied." }
    ],
    signs: [
      { x: 9, y: 5, text: "The fen-spring. Cups left for travellers — the same custom as the Weft. The water is cold and tastes of nothing at all, which here is a miracle." }
    ],
    warps: [
      { x: 9, y: 0, to: 'fenway', tx: 16, ty: 6, facing: 'left' },
      { x: 10, y: 0, to: 'fenway', tx: 16, ty: 6, facing: 'left' },
      { x: 9, y: 14, to: 'salt_road', tx: 8, ty: 1, facing: 'down' },
      { x: 10, y: 14, to: 'salt_road', tx: 8, ty: 1, facing: 'down' },
      { x: 4, y: 3, to: 'reedhollow_hut', tx: 6, ty: 7, facing: 'up' }
    ]
  },

  salt_road: {
    name: 'The Salt Road',
    ambient: 'rgba(30,50,68,0.10)',
    tiles: [
      'TTTTTTTT..TTTTTTTT',
      'TssssssssssssssssT',
      'TssssssssssssssssT',
      'Ts~~ssssssssss~~sT',
      'Tss****ssss****ssT',
      'T~~ssssssssssss~~T',
      'TssssssssssssssssT',
      'Tsss**ssss**sssssT',
      'TssssssssssssssssT',
      'T~~ssssssssssss~~T',
      'T~~~ssssssssss~~~T',
      'T~~~~ssssssss~~~~T',
      'T~~~~~ssssss~~~~~T',
      'TTTTTTTT..TTTTTTTT'
    ],
    spawn: { x: 8, y: 1, facing: 'down' },
    encounters: {
      rate: 0.15,
      table: [
        { s: 'brinelet', min: 17, max: 19, w: 2 },
        { s: 'sculkfin', min: 20, max: 22, w: 2 },
        { s: 'driftling', min: 18, max: 21, w: 2 },
        { s: 'puddlepup', min: 18, max: 21, w: 2 },
        { s: 'marshmaw', min: 19, max: 22, w: 1 },
        { s: 'dustcrow', min: 18, max: 21, w: 1 }
      ]
    },
    npcs: [
      { id: 't_coll', x: 4, y: 4, facing: 'down', kind: 'trainer', name: 'Salt-Diver Coll', scale: true,
        colors: { hair: '#1a2a2a', body: '#2a5a6a', skin: '#c89060' },
        team: [ { s: 'brinelet', lvl: 19 }, { s: 'sculkfin', lvl: 21, boss: true } ], reward: 160, trainerFlag: 't_coll',
        introText: 'Salt-Diver Coll: I dive the drowned blocks. What I bring up bites. Ready?',
        afterText: 'Coll: The sea likes you. Tidereach is just down the road.' },
      { id: 't_perr', x: 12, y: 6, facing: 'left', kind: 'trainer', name: 'Coast-Warden Perr', scale: true,
        colors: { hair: '#5a4a3a', body: '#4a6a6a', skin: '#e0b088' },
        team: [ { s: 'driftling', lvl: 20 }, { s: 'puddlepup', lvl: 21, boss: true } ], reward: 160, trainerFlag: 't_perr',
        introText: 'Coast-Warden Perr: High tide soon. Battle me before the low road floods, stray.',
        afterText: "Perr: Beat the tide and me both. Not bad. Mind the low streets in town." },
      { id: 'sr_post', x: 5, y: 2, kind: 'object', sprite: 'tablet',
        text: "A salt-crusted marker: 'THE SALT ROAD — Tidereach ahead. The sea took the rest of the road years ago.'" },
      { id: 'sr_cache', x: 12, y: 3, kind: 'object', sprite: 'barrel', once: 'sr_cache',
        give: { item: 'strongorb', count: 1 },
        text: "A crate washed up and wedged in the dunes.", emptyText: "Just wet sand inside now." }
    ],
    warps: [
      { x: 8, y: 0, to: 'reedhollow', tx: 9, ty: 13, facing: 'up' },
      { x: 9, y: 0, to: 'reedhollow', tx: 9, ty: 13, facing: 'up' },
      { x: 8, y: 13, to: 'tidereach', tx: 10, ty: 16, facing: 'up' },
      { x: 9, y: 13, to: 'tidereach', tx: 11, ty: 16, facing: 'up' }
    ]
  },

  tidereach: {
    name: 'Tidereach',
    ambient: 'rgba(30,50,68,0.11)',
    tiles: [
      '######################',
      '#ssssssssssssssssssss#',
      '#sBBBBssssssssssBBBBs#',
      '#sHHDHssssssssssHDHHs#',
      '#ssssssssssssssssssss#',
      '#ssssssssMMssssssssss#',
      '#ssssssssssssssssssss#',
      '#ssssssbbbbbbssssssss#',
      '#ssssssb~~~~bssssssss#',
      '#sBBBBsb~~~~bsssBBBBs#',
      '#sHHHHsbbbbbbsssHHHHs#',
      '#ssssssssssssssssssss#',
      '#ssssssssssssssssssss#',
      '#ssss~~~~~bb~~~~~ssss#',
      '#sss~~~~~~bb~~~~~~sss#',
      '#ss~~~~~~~bb~~~~~~~ss#',
      '#ssssssssssssssssssss#',
      '##########..##########'
    ],
    spawn: { x: 10, y: 16, facing: 'up' },
    npcs: [
      { id: 'tr_harbor', x: 13, y: 6, facing: 'down', kind: 'human',
        colors: { hair: '#2a3a4a', body: '#3a6a8a', skin: '#d8a878' },
        name: 'Harbourmaster',
        talk: function () { A.game.offerQuest('sq_salt'); } },
      { id: 'tr_diver', x: 6, y: 12, facing: 'right', kind: 'human',
        colors: { hair: '#1a2a2a', body: '#2a5a6a', skin: '#c89060' },
        talk: ["I dive the flooded blocks for old-world salvage. Some of it still hums. Some of it still bites.",
               "Tide Wyldkin followed the water up into the streets. They think the whole town is theirs now. Maybe it is."] },
      { id: 'tr_gull', x: 16, y: 12, facing: 'left', kind: 'human',
        colors: { hair: '#5a4a3a', body: '#4a6a6a', skin: '#e0b088' },
        talk: ["Mind the low streets at high tide. Learned that one the wet way."] },
      { id: 'tr_net', x: 9, y: 12, kind: 'object', sprite: 'crate',
        text: "Drying nets heavy with salvage — bottle-glass, wire, a doll's cracked head." },
      { id: 'tr_supply', x: 18, y: 6, kind: 'object', sprite: 'barrel', once: 'tr_supply',
        give: { item: 'greatersalve', count: 2 },
        text: "A dock-crate nobody's claimed since the last tide.", emptyText: "Claimed now." }
    ],
    signs: [
      { x: 9, y: 5, text: "THE DROWNED BELL. Rung for those the sea kept. 'We built above the water. The water built higher.'" },
      { x: 6, y: 10, text: "Tidereach Market — fresh catch, clean water, salvage by weight." }
    ],
    warps: [
      { x: 10, y: 17, to: 'salt_road', tx: 8, ty: 12, facing: 'up' },
      { x: 11, y: 17, to: 'salt_road', tx: 8, ty: 12, facing: 'up' },
      { x: 4, y: 3, to: 'tidereach_market', tx: 6, ty: 7, facing: 'up' },
      { x: 17, y: 3, to: 'tidereach_wharf', tx: 6, ty: 7, facing: 'up' }
    ]
  },

  // =======================================================================
  // ===== BUILDING INTERIORS ==============================================
  // =======================================================================

  cinderhearth_command: {
    name: 'Command Post', ambient: 'rgba(60,26,12,0.14)',
    tiles: [
      '#############', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#',
      '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '######D######'
    ],
    spawn: { x: 6, y: 7, facing: 'up' },
    npcs: [
      { id: 'ch_commander', x: 6, y: 2, facing: 'down', kind: 'human',
        colors: { hair: '#c0b8b0', body: '#6a3a3a', skin: '#c89060' },
        name: 'Legion Commander',
        talk: function () { A.game.offerQuest('sq_ash'); } },
      { id: 'chc_maps', x: 9, y: 5, facing: 'down', kind: 'object', sprite: 'terminal',
        text: "A campaign table. Pins mark patrol routes; black pins mark where patrols stopped reporting. The black outnumber the rest." }
    ],
    warps: [{ x: 6, y: 8, to: 'cinderhearth', tx: 4, ty: 4, facing: 'down' }]
  },

  cinderhearth_barracks: {
    name: 'Legion Barracks', ambient: 'rgba(50,30,20,0.13)',
    tiles: [
      '#############', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#',
      '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '######D######'
    ],
    spawn: { x: 6, y: 7, facing: 'up' },
    npcs: [
      { id: 'chb_soldier', x: 3, y: 2, facing: 'down', kind: 'human',
        colors: { hair: '#2a2a2a', body: '#5a4a3a', skin: '#d8a070' },
        talk: ["Off-shift. Don't tell the Commander.",
               "You bond your Wyldkin, right? We don't. We work alongside ours. There's a difference, out here — you'll learn it or you won't."] },
      { id: 'chb_cache', x: 9, y: 5, kind: 'object', sprite: 'crate', once: 'chb_cache',
        give: { item: 'reviveember', count: 1 },
        text: "A footlocker left unlocked at shift change.", emptyText: "Empty — and someone's going to notice." }
    ],
    warps: [{ x: 6, y: 8, to: 'cinderhearth', tx: 17, ty: 4, facing: 'down' }]
  },

  voltspire_workshop: {
    name: 'Voltspire Workshop', ambient: 'rgba(20,30,44,0.14)',
    tiles: [
      '#############', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#',
      '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '######D######'
    ],
    spawn: { x: 6, y: 7, facing: 'up' },
    npcs: [
      { id: 'vw_tinker', x: 6, y: 2, facing: 'down', kind: 'human',
        colors: { hair: '#3a3a4a', body: '#4a5a6a', skin: '#d8a878' },
        name: 'Master Tinker',
        talk: function () { A.game.openShop('voltspire', 'Master Tinker', "Voltspire Salvage-Works. I coax dead old-world tech into orbs and salves. Trade in salvage, trade out sparks — what do you need?"); } },
      { id: 'vw_bench', x: 3, y: 3, facing: 'down', kind: 'object', sprite: 'terminal',
        text: "A workbench strewn with gutted salvage. A half-rebuilt lantern flickers on when your shadow crosses it, then thinks better of it." },
      { id: 'vw_cache', x: 9, y: 5, kind: 'object', sprite: 'crate', once: 'vw_cache',
        give: { cinders: 140 },
        text: "A tip-jar of Cinders for 'parts fund'. The Tinker waves you off — take it.", emptyText: "Emptied, with the Tinker's blessing." }
    ],
    warps: [{ x: 6, y: 8, to: 'voltspire', tx: 4, ty: 4, facing: 'down' }]
  },

  voltspire_grid: {
    name: 'The Spire Core', ambient: 'rgba(16,26,40,0.16)',
    tiles: [
      '#############', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#',
      '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '######D######'
    ],
    spawn: { x: 6, y: 7, facing: 'up' },
    npcs: [
      { id: 'vg_engineer', x: 3, y: 2, facing: 'down', kind: 'human',
        colors: { hair: '#4a3a2a', body: '#5a6a4a', skin: '#d8a070' },
        name: 'Grid-Keeper',
        talk: ["Stand clear of the stack. It's a salvaged reactor core — a small cousin of the thing that ended the old world.",
               "We run it cold, slow, terrified. It gives us light. It could give us Cinderfall. Every keeper before me died at this post of old age, and we count that a triumph."] },
      { id: 'vg_core', x: 9, y: 3, facing: 'down', kind: 'object', sprite: 'terminal',
        text: "The core readout hums behind lead glass. A steady amber line. The keeper watches it the way you'd watch a sleeping predator." },
      { id: 'vg_cache', x: 9, y: 6, kind: 'object', sprite: 'barrel', once: 'vg_cache',
        give: { item: 'strongorb', count: 1 },
        text: "A shielded locker with a spare charge-cell.", emptyText: "Spent." }
    ],
    warps: [{ x: 6, y: 8, to: 'voltspire', tx: 17, ty: 4, facing: 'down' }]
  },

  crossreed_inn: {
    name: 'The Knot & Kettle', ambient: 'rgba(56,40,20,0.14)',
    tiles: [
      '#############', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#',
      '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '######D######'
    ],
    spawn: { x: 6, y: 7, facing: 'up' },
    npcs: [
      { id: 'inn_keeper', x: 6, y: 2, facing: 'down', kind: 'human',
        colors: { hair: '#5a3a2a', body: '#7a5a3a', skin: '#e0b088' },
        name: 'Innkeeper',
        talk: function () {
          var hurt = A.State.party.some(function (w) { return w.hp < w.maxHp; });
          if (!hurt) { A.UI.say("Innkeeper: Your Wyldkin look rested enough. Safe roads, traveller."); return; }
          A.State.healParty(); A.Audio.confirm();
          A.UI.say(["Innkeeper: Sit a while. The kettle's on, and I'll see to your Wyldkin.", "Your whole party is fully restored."]);
        } },
      { id: 'inn_patron', x: 3, y: 5, facing: 'right', kind: 'human',
        colors: { hair: '#3a3a3a', body: '#4a5a6a', skin: '#c89060' },
        talk: ["Everyone's got a road here and a reason. Mine's not your business, and yours isn't mine — that's the Knot's whole appeal.",
               "Heard a stray from Emberreach was asking after Alder Voss. Careful who hears that name."] }
    ],
    warps: [{ x: 6, y: 8, to: 'crossreed', tx: 4, ty: 4, facing: 'down' }]
  },

  cael_archive: {
    name: 'The Hollow Archive', ambient: 'rgba(30,22,44,0.16)',
    tiles: [
      '#############', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#',
      '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '######D######'
    ],
    spawn: { x: 6, y: 7, facing: 'up' },
    npcs: [
      { id: 'ca_archivist', x: 6, y: 2, facing: 'down', kind: 'human',
        colors: { hair: '#c0b0d0', body: '#4a3a6a', skin: '#d0a878' },
        name: 'Chief Archivist',
        talk: function () { A.game.offerQuest('sq_cael'); } },
      { id: 'ca_relay', x: 9, y: 5, facing: 'down', kind: 'object', sprite: 'terminal',
        text: "Reader-glass scrolling recovered fragments: '...CINDER-0 stable... CINDER-0 unstable... do not open the vault from within...' — then it loops." },
      { id: 'ca_cache', x: 3, y: 5, kind: 'object', sprite: 'sack', once: 'ca_cache',
        give: { item: 'bondorb', count: 3 },
        text: "A donations basket for travellers bound deeper in.", emptyText: "Empty. Go well." }
    ],
    warps: [{ x: 6, y: 8, to: 'cael_hollow', tx: 4, ty: 4, facing: 'down' }]
  },

  cael_vault: {
    name: 'Sealed Annexe', ambient: 'rgba(24,18,38,0.20)',
    tiles: [
      '#############', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#',
      '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '#vvvvvvvvvvv#', '######D######'
    ],
    spawn: { x: 6, y: 7, facing: 'up' },
    npcs: [
      { id: 'cv_seal', x: 6, y: 2, facing: 'down', kind: 'object', sprite: 'terminal',
        text: "A blast-door, older than Cael Hollow itself. The seal-plate reads DEEPVAULT ACCESS — INTERNAL LOCKOUT. Beyond it, something is very patient. Elari will not come near this room." },
      { id: 'cv_cache', x: 9, y: 5, kind: 'object', sprite: 'sack', once: 'cv_cache',
        give: { item: 'strongorb', count: 2 },
        text: "A last researcher's kit, left facing the door as if they meant to come back.", emptyText: "The kit is empty now." }
    ],
    warps: [{ x: 6, y: 8, to: 'cael_hollow', tx: 17, ty: 4, facing: 'down' }]
  },

  tidereach_market: {
    name: 'Tidereach Market', ambient: 'rgba(30,50,68,0.13)',
    tiles: [
      '#############', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#',
      '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '######D######'
    ],
    spawn: { x: 6, y: 7, facing: 'up' },
    npcs: [
      { id: 'tm_vendor', x: 6, y: 2, facing: 'down', kind: 'human',
        colors: { hair: '#2a3a3a', body: '#3a6a7a', skin: '#d8a878' },
        name: 'Fishmonger',
        talk: function () { A.game.openShop('tidereach', 'Fishmonger', "Tidereach Market — catch, salvage, clean water, and everything a traveller burns through. If it came up from under, I'll sell it to you."); } },
      { id: 'tm_stall', x: 3, y: 3, facing: 'down', kind: 'object', sprite: 'crate',
        text: "Baskets of glinting salvage and iced catch. A cracked screen in one basket still shows a frozen, smiling family." },
      { id: 'tm_cache', x: 9, y: 5, kind: 'object', sprite: 'barrel', once: 'tm_cache',
        give: { item: 'greatersalve', count: 2 },
        text: "A crate of brine-salves the monger presses on you 'for the road'.", emptyText: "Taken, with thanks." }
    ],
    warps: [{ x: 6, y: 8, to: 'tidereach', tx: 4, ty: 4, facing: 'down' }]
  },

  tidereach_wharf: {
    name: 'The Wharf House', ambient: 'rgba(24,42,60,0.14)',
    tiles: [
      '#############', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#',
      '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '######D######'
    ],
    spawn: { x: 6, y: 7, facing: 'up' },
    npcs: [
      { id: 'tw_keeper', x: 6, y: 2, facing: 'down', kind: 'human',
        colors: { hair: '#3a3a2a', body: '#2a5a6a', skin: '#d8a878' },
        name: 'Wharf Warden',
        talk: function () {
          var hurt = A.State.party.some(function (w) { return w.hp < w.maxHp; });
          if (!hurt) { A.UI.say("Wharf Warden: Your Wyldkin have their sea-legs back. Off with you."); return; }
          A.State.healParty(); A.Audio.confirm();
          A.UI.say(["Wharf Warden: Bunk's free for those who don't ask the Legion for favours. Rest up.", "Your party is fully restored."]);
        } },
      { id: 'tw_diver', x: 3, y: 5, facing: 'right', kind: 'human',
        colors: { hair: '#1a2a2a', body: '#2a5a6a', skin: '#c89060' },
        talk: ["Deepest I dove, the old world was still down there — streets, doors, a stopped clock. The Tide Wyldkin let me pass. They remember it's theirs now."] }
    ],
    warps: [{ x: 6, y: 8, to: 'tidereach', tx: 17, ty: 4, facing: 'down' }]
  },

  reedhollow_hut: {
    name: "Angler's Hut", ambient: 'rgba(30,44,34,0.14)',
    tiles: [
      '#############', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#',
      '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '######D######'
    ],
    spawn: { x: 6, y: 7, facing: 'up' },
    npcs: [
      { id: 'rhh_kin', x: 6, y: 2, facing: 'down', kind: 'human',
        colors: { hair: '#4a3a22', body: '#3a6a5a', skin: '#e0b088' },
        name: 'Fenwife',
        talk: ["My father's out on the water till dusk. You're welcome to dry off.",
               "Bogbloom took root under our stilts years back. Now the whole hut smells of green things growing. We don't mind. It means the poison's losing."] },
      { id: 'rhh_cache', x: 9, y: 5, kind: 'object', sprite: 'crate', once: 'rhh_cache',
        give: { item: 'reviveember', count: 1 },
        text: "A tackle-chest with more than tackle inside.", emptyText: "Just hooks and line now." }
    ],
    warps: [{ x: 6, y: 8, to: 'reedhollow', tx: 4, ty: 4, facing: 'down' }]
  },

  stone_hall: {
    name: "Warden's Hall", ambient: 'rgba(40,42,52,0.13)',
    tiles: [
      '#############', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#',
      '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '######D######'
    ],
    spawn: { x: 6, y: 7, facing: 'up' },
    npcs: [
      { id: 'sh_warden', x: 6, y: 2, facing: 'down', kind: 'human',
        colors: { hair: '#4a4a4a', body: '#6a6a72', skin: '#d8a878' },
        name: 'Stone Warden',
        talk: ["This hall is where challengers wait for Elder Tovak. Sit. Steady your breathing. Stone doesn't hurry.",
               "Every Sigil-bearer's name is cut into that wall. Beat the Elder and a mason adds yours. Lose and the chisel stays capped."] },
      { id: 'sh_rack', x: 3, y: 3, facing: 'down', kind: 'object', sprite: 'dummy',
        text: "A practice rack of chipped training weights. Wardens drill their Wyldkin here until the ash-light fails." },
      { id: 'sh_cache', x: 9, y: 5, kind: 'object', sprite: 'crate', once: 'sh_cache',
        give: { item: 'greatersalve', count: 1 },
        text: "A challenger's forfeited kit, kept for whoever needs it next.", emptyText: "Taken." }
    ],
    warps: [{ x: 6, y: 8, to: 'circle_stone', tx: 15, ty: 8, facing: 'down' }]
  },

  weft_green: {
    name: 'The Weft Greenhouse', ambient: 'rgba(40,56,28,0.13)',
    tiles: [
      '#############', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#',
      '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '######D######'
    ],
    spawn: { x: 6, y: 7, facing: 'up' },
    npcs: [
      { id: 'wg_gardener', x: 6, y: 2, facing: 'down', kind: 'human',
        colors: { hair: '#3a5a2a', body: '#4a7a5a', skin: '#d8a878' },
        name: 'Weft Gardener',
        talk: function () {
          var hurt = A.State.party.some(function (w) { return w.hp < w.maxHp; });
          if (!hurt) { A.UI.say("Gardener: Your Wyldkin are hale. Take some sun before you go."); return; }
          A.State.healParty(); A.Audio.confirm();
          A.UI.say(["Gardener: Rest them here among the green. The Weft heals what it can, and asks nothing.", "Your party is fully restored."]);
        } },
      { id: 'wg_bed', x: 3, y: 5, facing: 'down', kind: 'object', sprite: 'sack',
        text: "Seed-beds of things that should not grow in poisoned soil, growing anyway. Bogbloom seedlings crowd the warmest corner." }
    ],
    warps: [{ x: 6, y: 8, to: 'circle_haven', tx: 17, ty: 4, facing: 'down' }]
  },

  emberreach_forge: {
    name: "Maren's Forge", ambient: 'rgba(58,30,15,0.14)',
    tiles: [
      '#############', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#',
      '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '#FFFFFFFFFFF#', '######D######'
    ],
    spawn: { x: 6, y: 7, facing: 'up' },
    npcs: [
      { id: 'ef_cot', x: 6, y: 2, facing: 'down', kind: 'object', sprite: 'sack',
        talk: function () {
          var hurt = A.State.party.some(function (w) { return w.hp < w.maxHp; });
          if (!hurt) { A.UI.say("The cot Maren keeps for you by the forge-warmth. The one place in Emberreach that was ever only yours."); return; }
          A.State.healParty(); A.Audio.confirm();
          A.UI.say(["You rest a while by the forge, the way you did as a child.", "Your party is fully restored."]);
        } },
      { id: 'ef_bench', x: 3, y: 5, facing: 'down', kind: 'object', sprite: 'crate',
        text: "Maren's workbench. Under a rag: a cold-chisel stamped 'A. VOSS'. Your father's mark, on a tool that predates the day Maren swears she found you alone." }
    ],
    warps: [{ x: 6, y: 8, to: 'emberreach', tx: 2, ty: 4, facing: 'down' }]
  }
};

// ---- World-map overlay data -------------------------------------------
// A schematic of the Ashvale Basin: settlements are nodes, the routes that
// join them are collapsed into edges. `locate` resolves any non-node map
// (routes, interiors, the prologue) to the node the "you are here" marker
// should sit on, so the overlay works from anywhere.
A.data.worldMap = {
  nodes: {
    lakeforest:   { col: 2, row: 0, short: 'Lake-Forest',  kind: 'wild' },
    emberreach:   { col: 2, row: 1, short: 'Emberreach',   kind: 'town' },
    cinderhearth: { col: 0, row: 2, short: 'Cinderhearth', kind: 'city' },
    crossreed:    { col: 1, row: 2, short: 'Crossreed',    kind: 'town' },
    circle_stone: { col: 2, row: 2, short: 'Stone',        kind: 'city' },
    voltspire:    { col: 3, row: 2, short: 'Voltspire',    kind: 'city' },
    cael_hollow:  { col: 1, row: 3, short: 'Cael Hollow',  kind: 'city' },
    circle_haven: { col: 2, row: 3, short: 'The Weft',     kind: 'city' },
    corium_ridge: { col: 2, row: 4, short: 'Corium',       kind: 'wild' },
    reedhollow:   { col: 3, row: 4, short: 'Reedhollow',   kind: 'town' },
    tidereach:    { col: 3, row: 5, short: 'Tidereach',    kind: 'city' }
  },
  edges: [
    ['lakeforest', 'emberreach'], ['emberreach', 'circle_stone'],
    ['cinderhearth', 'crossreed'], ['crossreed', 'circle_stone'],
    ['circle_stone', 'voltspire'], ['crossreed', 'cael_hollow'],
    ['circle_stone', 'circle_haven'], ['circle_haven', 'corium_ridge'],
    ['circle_haven', 'reedhollow'], ['reedhollow', 'tidereach']
  ],
  // non-node map -> node the marker sits on. `road` maps show "on the road".
  locate: {
    prologue: 'lakeforest',
    route1: 'emberreach', route2: 'circle_stone', ashen_reach: 'crossreed',
    quarry_pass: 'voltspire', hollow_path: 'cael_hollow', fenway: 'reedhollow',
    salt_road: 'tidereach',
    cinderhearth_command: 'cinderhearth', cinderhearth_barracks: 'cinderhearth',
    voltspire_workshop: 'voltspire', voltspire_grid: 'voltspire',
    crossreed_inn: 'crossreed', cael_archive: 'cael_hollow', cael_vault: 'cael_hollow',
    tidereach_market: 'tidereach', tidereach_wharf: 'tidereach',
    reedhollow_hut: 'reedhollow', emberreach_forge: 'emberreach',
    stone_hall: 'circle_stone', weft_green: 'circle_haven'
  },
  // maps where the marker means "traveling near", not "standing in".
  roads: {
    route1: 1, route2: 1, ashen_reach: 1, quarry_pass: 1,
    hollow_path: 1, fenway: 1, salt_road: 1, prologue: 1
  }
};

// Weave the procedurally-generated roster's base forms into region encounter tables.
// A.data._genEncounters is populated by data/wyldkin_gen.js (loaded before this file),
// so the 61 new Wyldkin are actually catchable in the wild without hand-editing tables.
(function () {
  var ge = A.data._genEncounters;
  if (!ge) return;
  for (var mid in ge) {
    var m = A.data.maps[mid];
    if (!m || !m.encounters || !m.encounters.table) continue;
    for (var i = 0; i < ge[mid].length; i++) m.encounters.table.push(ge[mid][i]);
  }
})();
