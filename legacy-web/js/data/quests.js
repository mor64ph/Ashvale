/* Quest journal — data + helpers.
 *
 * MAIN quests track the Act 1 story spine automatically via the flags the story
 * already sets (no accept / turn-in — they just progress as you play).
 * SIDE quests are accepted and turned in at a town/city NPC:
 *   - startFlag is set on accept, doneFlag on turn-in.
 *   - each step's done() reads live game state (flags / kinlog / etc).
 * A quest is "ready" when it's started, every step is done, and it hasn't been
 * turned in — that's when the giver hands over the reward.
 */
'use strict';

A.data.quests = {

  // ===== MAIN — the Act 1 through-line (auto-tracked) ====================
  mq_belong: {
    id: 'mq_belong', type: 'main', title: 'A Place to Belong', giver: 'Emberreach',
    desc: 'Kael wakes an outsider in Emberreach. Find a reason to stay — or to go.',
    steps: [
      { text: 'Meet Elari in the lake-forest and learn to bond.', done: function () { return A.State.flag('metElari'); } },
      { text: 'Clear your name and leave Emberreach by the south gate.', done: function () { return A.State.flag('leaveEmberreach'); } }
    ]
  },
  mq_sigils: {
    id: 'mq_sigils', type: 'main', title: 'The Two Sigils', giver: 'The Circles',
    desc: 'Two Circles bar the road south. Earn their Sigils to pass.',
    steps: [
      { text: 'Earn the Sigil of Stone from Elder Tovak.', done: function () { return A.State.flag('sigil1'); } },
      { text: 'Meet the Ashborn Legion on the Long Verge.', done: function () { return A.State.flag('metCeris'); } },
      { text: 'Earn the Sigil of the Weft from Elder Sable.', done: function () { return A.State.flag('sigil2'); } }
    ]
  },
  mq_remember: {
    id: 'mq_remember', type: 'main', title: 'What the Ash Remembers', giver: 'Cinderfall Overlook',
    desc: 'The road ends at the thing that ended the world. Go and look.',
    steps: [
      { text: 'Reach the Cinderfall Overlook and witness the Corium.', done: function () { return A.State.flag('coriumSeen'); } },
      { text: 'Choose your road at the close of Act 1.', done: function () { return A.State.flag('act1done'); } }
    ]
  },

  // ===== SIDE — accepted / turned in at a town NPC =======================
  sq_crossreed: {
    id: 'sq_crossreed', type: 'side', title: 'The Unclaimed Satchel',
    giver: 'Crossreed', giverName: 'Reed-Trader',
    startFlag: 'sq_crossreed_s', doneFlag: 'sq_crossreed_d',
    desc: 'A traveller\'s satchel was handed in at Crossreed and never claimed.',
    steps: [ { text: 'Find the unclaimed satchel somewhere in Crossreed.', done: function () { return A.State.flag('cr_well'); } } ],
    reward: { cinders: 120 },
    offer: [
      { speaker: 'Reed-Trader', text: 'Crossreed\'s where the roads knot together — everyone passes through eventually.' },
      { speaker: 'Reed-Trader', text: 'Someone left a satchel by the well days back, and nobody\'s come for it. Find it and it\'s yours — just tell me it\'s claimed so I can stop watching it. Will you look?' }
    ],
    reminder: 'Reed-Trader: The satchel should still be by the well. Have a proper look.',
    turnIn: 'Reed-Trader: Claimed at last! Off my conscience and into your pack. Take this for the trouble.',
    thanks: 'Reed-Trader: Roads stay busy. Safe travels, stray.'
  },
  sq_reedhollow: {
    id: 'sq_reedhollow', type: 'side', title: 'Clean Water',
    giver: 'Reedhollow', giverName: 'Old Angler',
    startFlag: 'sq_reedhollow_s', doneFlag: 'sq_reedhollow_d',
    desc: 'The fen runs clean because of the Wyldkin that filter it. Reedhollow wants proof one still lives here.',
    steps: [ { text: 'Bond any Tide-type Wyldkin from the fen or coast.', done: function () {
      var c = A.State.kinlog.caught || {};
      return Object.keys(c).some(function (id) { var s = A.data.wyldkin[id]; return s && s.types.indexOf('Tide') >= 0; });
    } } ],
    reward: { item: 'reviveember', count: 1, cinders: 100 },
    offer: [
      { speaker: 'Old Angler', text: 'Clean water started coming maybe ten years back. Wyldkin doing, the Weft says. We just say thanks and drink.' },
      { speaker: 'Old Angler', text: 'I\'d sleep easier knowing one still keeps the fen. Bond a Tide-kin and show me — would you do that for an old man?' }
    ],
    reminder: 'Old Angler: Still after a Tide-kin? The fen and the salt road both have them, if you\'ve the patience.',
    turnIn: 'Old Angler: There it is — the fen\'s own. Bless you. The water\'ll run clean another lifetime yet.',
    thanks: 'Old Angler: Mind the reeds you can see. Go well.'
  },
  sq_voltspire: {
    id: 'sq_voltspire', type: 'side', title: 'Grid Down',
    giver: 'Voltspire', giverName: 'Salvage-Tinker',
    startFlag: 'sq_voltspire_s', doneFlag: 'sq_voltspire_d',
    desc: 'Quarry Pass toughs have been shaking down Voltspire\'s salvage crews. The Tinker wants them put in their place.',
    steps: [
      { text: 'Beat Quarryhand Doss on Quarry Pass.', done: function () { return A.State.flag('t_doss'); } },
      { text: 'Beat Sparkhand Wick on Quarry Pass.', done: function () { return A.State.flag('t_wick'); } }
    ],
    reward: { item: 'strongorb', count: 1, cinders: 150 },
    offer: [
      { speaker: 'Salvage-Tinker', text: 'Everything in Voltspire is held together with salvage and swearing. Lately, less salvage — a couple of toughs on the pass keep "inspecting" our crews.' },
      { speaker: 'Salvage-Tinker', text: 'Doss and Wick. Battle-hungry, both. Put them on their backs and the pass is ours again. Interested?' }
    ],
    reminder: 'Salvage-Tinker: Doss and Wick are still holding the pass. Both of them, mind — one\'s no lesson.',
    turnIn: 'Salvage-Tinker: Ha! Word travels fast on a live wire. The crews can breathe again. This is yours.',
    thanks: 'Salvage-Tinker: Bring me a dead thing from the old world sometime. I\'ll make it sing.'
  },
  sq_salt: {
    id: 'sq_salt', type: 'side', title: "The Tide's Own",
    giver: 'Tidereach', giverName: 'Harbourmaster',
    startFlag: 'sq_salt_s', doneFlag: 'sq_salt_d',
    desc: 'The harbour keeps a record of what the drowned streets hold. The Harbourmaster wants a hunter of the flooded blocks bonded and logged.',
    steps: [ { text: 'Bond a Sculkfin or Maelkin from the flooded blocks.', done: function () {
      var c = A.State.kinlog.caught || {}; return !!(c.sculkfin || c.maelkin);
    } } ],
    reward: { item: 'greatersalve', count: 2, cinders: 150 },
    offer: [
      { speaker: 'Harbourmaster', text: 'Tidereach is the last honest harbour on the drowned coast. We keep records of what the water took — and what took the water back.' },
      { speaker: 'Harbourmaster', text: 'The hunters of the flooded blocks — Sculkfin, or the grown Maelkin — I want one bonded and on the books. Can you land me one?' }
    ],
    reminder: 'Harbourmaster: No Sculkfin on the books yet. Try the salt road, or the streets at low tide.',
    turnIn: 'Harbourmaster: Logged and proud of it. The drowned coast keeps its hunters — good to have one on our side. Take these.',
    thanks: "Harbourmaster: We don't ask the Legion for a thing, and we don't need to. Fair winds."
  },
  sq_cael: {
    id: 'sq_cael', type: 'side', title: 'Echoes in the Vault',
    giver: 'The Hollow Archive', giverName: 'Chief Archivist',
    startFlag: 'sq_cael_s', doneFlag: 'sq_cael_d',
    desc: 'The archive records what the fall tried to erase. It wants the song of a Memory-kin set down before it fades.',
    steps: [ { text: 'Bond an Echoling or Mnemoth for the archive.', done: function () {
      var c = A.State.kinlog.caught || {}; return !!(c.echoling || c.mnemoth);
    } } ],
    reward: { item: 'strongorb', count: 2, cinders: 150 },
    offer: [
      { speaker: 'Chief Archivist', text: 'We keep what the fall tried to erase — not to use it, but so no one else can. Some of it is only sound now. A hum with no mouth left to make it.' },
      { speaker: 'Chief Archivist', text: 'The Memory-kin of the Hollow Path carry that hum. Bond an Echoling and bring it here, so the archive can set the song down. Will you?' }
    ],
    reminder: 'Chief Archivist: The Echolings haunt the Hollow Path, at the edge of the fog. Patience finds them.',
    turnIn: 'Chief Archivist: Listen — there. The archive has it now, safe as anything is here. You have our thanks, and this.',
    thanks: 'Chief Archivist: When you are ready to hate a name, it will be CINDER-0. Not yet. Go on.'
  },
  sq_ash: {
    id: 'sq_ash', type: 'side', title: 'The Western Line',
    giver: 'Cinderhearth', giverName: 'Legion Commander',
    startFlag: 'sq_ash_s', doneFlag: 'sq_ash_d',
    desc: 'Cinderhearth holds the western line. The Commander wants to know whether a stray can hold a patch of it.',
    steps: [
      { text: 'Beat Legion Scout Bram on the Ashen Waste.', done: function () { return A.State.flag('t_bram'); } },
      { text: 'Beat Ash-Runner Sela on the Ashen Waste.', done: function () { return A.State.flag('t_sela'); } }
    ],
    reward: { item: 'reviveember', count: 1, cinders: 130 },
    offer: [
      { speaker: 'Legion Commander', text: 'The western line holds because we decided it would. That is the whole strategy, stray.' },
      { speaker: 'Legion Commander', text: 'My people on the Waste — Bram and Sela — are worth a hundred speeches. Best them both, and I\'ll know Emberreach\'s stray is worth watching. Well?' }
    ],
    reminder: 'Legion Commander: Bram and Sela still hold the Waste. Both, mind. The line is not held by halves.',
    turnIn: 'Legion Commander: Both of them. Good. Cinderhearth keeps a bunk for those who can hold a line. Take this, and remember it.',
    thanks: 'Legion Commander: If you meet Ceris on the road, tell her Cinderhearth still keeps her bunk.'
  },
  sq_maren: {
    id: 'sq_maren', type: 'side', title: "The Forge-Hand's Request",
    giver: 'Emberreach', giverName: 'Forge-Hand',
    startFlag: 'sq_maren_s', doneFlag: 'sq_maren_d',
    desc: "Maren's apprentice is trying to mend something that resists ordinary heat. A Stone-type Wyldkin's resilience might help.",
    steps: [ { text: 'Bond any Stone-type Wyldkin and show it to the Forge-Hand.', done: function () {
      var c = A.State.kinlog.caught || {};
      return Object.keys(c).some(function (id) { var s = A.data.wyldkin[id]; return s && s.types.indexOf('Stone') >= 0; });
    } } ],
    reward: { item: 'greatersalve', count: 2, cinders: 180 },
    offer: [
      { speaker: 'Forge-Hand', text: "Maren's gone, but the commission didn't leave with her. I'm trying to temper an alloy that just won't set." },
      { speaker: 'Forge-Hand', text: 'Stone-type Wyldkin carry a steadiness that the metal respects — I\'ve seen it work. Bond one and bring it by? Won\'t take a moment.' }
    ],
    reminder: 'Forge-Hand: Stone-kin live in the training grounds near Circle of Stone. They\'re stubborn — fits the job.',
    turnIn: 'Forge-Hand: There it is. That presence alone is enough — the alloy will set now. You\'ve got a smith\'s thanks, and this.',
    thanks: 'Forge-Hand: Come find me if you need gear looked at. A stray who knows Stone is always welcome at the forge.'
  },
  sq_naturalist: {
    id: 'sq_naturalist', type: 'side', title: 'The Ashvale Survey',
    giver: 'Crossreed', giverName: 'Wandering Naturalist',
    startFlag: 'sq_naturalist_s', doneFlag: 'sq_naturalist_d',
    desc: "A field researcher is mapping Ashvale's Wyldkin diversity. She needs proof that at least five elemental types still thrive.",
    steps: [ { text: 'Bond Wyldkin covering at least 5 different elemental types.', done: function () {
      var c = A.State.kinlog.caught || {}, types = {};
      Object.keys(c).forEach(function (id) { var s = A.data.wyldkin[id]; if (s) s.types.forEach(function (t) { types[t] = true; }); });
      return Object.keys(types).length >= 5;
    } } ],
    reward: { item: 'strongorb', count: 2, cinders: 300 },
    offer: [
      { speaker: 'Wandering Naturalist', text: "I'm compiling a diversity report — every researcher with sense thinks the Cinderfall narrowed the types that survived. I think they're wrong." },
      { speaker: 'Wandering Naturalist', text: 'Bond Wyldkin of five different types and let me log them. Every road out of Crossreed leads somewhere different — the variety is out there. Will you help?' }
    ],
    reminder: "Wandering Naturalist: Five distinct types — check the Kinlog to see what you've covered. Coast, fog, stone, ash and spark are all different paths.",
    turnIn: "Wandering Naturalist: Five types and counting — this is exactly the data I needed. The basin survived richer than anyone gave it credit for. Here, take this.",
    thanks: "Wandering Naturalist: If you find something that doesn't fit any known type, come back. I mean that."
  },
  sq_ember: {
    id: 'sq_ember', type: 'side', title: "Cinderhearth's Commission",
    giver: 'Cinderhearth', giverName: 'Supply Clerk',
    startFlag: 'sq_ember_s', doneFlag: 'sq_ember_d',
    desc: "The Legion's supply depot runs hot — Ember-type Wyldkin help keep the generators live. The Clerk wants one bonded and on the rolls.",
    steps: [ { text: 'Bond any Ember-type Wyldkin for the Legion depot.', done: function () {
      var c = A.State.kinlog.caught || {};
      return Object.keys(c).some(function (id) { var s = A.data.wyldkin[id]; return s && s.types.indexOf('Ember') >= 0; });
    } } ],
    reward: { item: 'reviveember', count: 2, cinders: 200 },
    offer: [
      { speaker: 'Supply Clerk', text: "The depot runs three generators. Two are temperamental. An Ember-type near the coils keeps them stable — don't ask me to explain the physics." },
      { speaker: 'Supply Clerk', text: 'Bond an Ember-kin and register it with me. Route 1 and the Ashen Waste both have them — shouldn\'t take long. Deal?' }
    ],
    reminder: "Supply Clerk: Cinderkin and their kin run wild on Route 1, right off Emberreach. Try the tall grass.",
    turnIn: 'Supply Clerk: Logged and assigned. The depot thanks you — quietly, because the Commander doesn\'t approve of thanks. Take your pay.',
    thanks: 'Supply Clerk: Generators are holding. Come back if you need anything requisitioned — off the books.'
  },
  sq_trial: {
    id: 'sq_trial', type: 'side', title: "The Warden's Trial",
    giver: 'The Weft', giverName: 'Trial-Master',
    startFlag: 'sq_trial_s', doneFlag: 'sq_trial_d',
    desc: 'A post-Act-1 gauntlet at the Weft: three challengers and the Champion, with no rest between.',
    steps: [ { text: 'Clear the Trial and defeat Champion Aurelia.', done: function () { return A.State.flag('championBeaten'); } } ],
    reward: { item: 'strongorb', count: 3, cinders: 500 },
    offer: [
      { speaker: 'Trial-Master', text: 'You closed Act One. The Weft keeps a Trial for Wardens who want to know how far their bonds really go.' },
      { speaker: 'Trial-Master', text: 'Three challengers, then the Champion, no rest between them. Clear it and come tell me. Will you take it up?' }
    ],
    reminder: 'Trial-Master: The Trial is open whenever you are ready — speak to me to begin.',
    turnIn: "Trial-Master: Champion. Word runs ahead of you now. The Weft is proud to have grown a Warden like you. Take these.",
    thanks: 'Trial-Master: The Trial stands open for a rematch whenever you wish.'
  }
};

// Fixed display order for the journal (mains first, then sides).
A.data.questOrder = [
  'mq_belong', 'mq_sigils', 'mq_remember',
  'sq_crossreed', 'sq_reedhollow', 'sq_voltspire', 'sq_salt', 'sq_cael', 'sq_ash',
  'sq_maren', 'sq_naturalist', 'sq_ember', 'sq_trial'
];

// ---- Quest helpers (state derived from flags) --------------------------
A.game.questAllDone = function (q) { return q.steps.every(function (s) { return !!s.done(); }); };
A.game.questStepsDone = function (q) { var n = 0; for (var i = 0; i < q.steps.length; i++) if (q.steps[i].done()) n++; return n; };
A.game.questComplete = function (q) { return q.type === 'main' ? A.game.questAllDone(q) : A.State.flag(q.doneFlag); };
A.game.questStarted = function (q) { return q.type === 'main' ? true : A.State.flag(q.startFlag); };
A.game.questReady = function (q) { return q.type === 'side' && A.State.flag(q.startFlag) && !A.State.flag(q.doneFlag) && A.game.questAllDone(q); };
A.game.questKnown = function (q) { return q.type === 'main' || A.State.flag(q.startFlag) || A.State.flag(q.doneFlag); };

A.game.questRewardText = function (r) {
  var p = [];
  if (r) {
    if (r.cinders) p.push(r.cinders + ' Cinders');
    if (r.item) p.push((r.count || 1) + 'x ' + A.data.items[r.item].name);
  }
  return p.join(' & ') || 'nothing';
};
A.game.questGrantReward = function (r) {
  if (r) {
    if (r.cinders) A.State.addCinders(r.cinders);
    if (r.item) A.State.addItem(r.item, r.count || 1);
  }
  return A.game.questRewardText(r);
};

// The one entry point a giver NPC calls. Handles offer / reminder / turn-in / thanks.
A.game.offerQuest = function (id) {
  var q = A.data.quests[id];
  if (!q) return;
  var spk = q.giverName || 'Quest';
  if (A.State.flag(q.doneFlag)) { A.UI.say(q.thanks || 'Thank you again.', { defaultSpeaker: spk }); return; }
  if (A.State.flag(q.startFlag)) {
    if (A.game.questAllDone(q)) {
      A.State.setFlag(q.doneFlag);
      var got = A.game.questGrantReward(q.reward);
      A.Audio.confirm();
      var head = (typeof q.turnIn === 'string') ? { speaker: spk, text: q.turnIn } : q.turnIn;
      A.UI.say([head, { speaker: spk, text: 'Reward: ' + got + '.' }]);
    } else {
      A.UI.say(q.reminder || (spk + ': Still working on it?'), { defaultSpeaker: spk });
    }
    return;
  }
  // Not started yet — offer it.
  A.UI.confirm(q.offer, function () {
    A.State.setFlag(q.startFlag);
    A.Audio.confirm();
    A.UI.say('New side quest logged: "' + q.title + '". Check the Quests tab in the menu.');
  });
};
