/* Story engine for Act 1 — "Roots in Ash".
 * Each function is a scripted beat, called from map triggers / NPC talk.
 * Progression is driven entirely by A.State flags. */
'use strict';

A.Story = {

  // ===== BEAT 1: Prologue close =========================================
  prologueEnd() {
    A.UI.say([
      "The light is cold. It wraps around you like water.",
      "Something huge and gentle notices you — and then everything goes dark.",
      "..."
    ], { onDone: function () { A.World.loadMap('emberreach', 3, 4, 'down'); } });
  },

  // ===== BEAT 2 / 4: Emberreach on entry ================================
  emberreachEnter(first) {
    if (!A.State.flag('wokeEmberreach')) {
      A.State.setFlag('wokeEmberreach');
      this._wakeScene();
      return;
    }
    if (A.State.flag('metElari') && !A.State.flag('leaveEmberreach') && !A.State.flag('accusationDone')) {
      A.State.setFlag('accusationDone');
      this._accusationScene();
    }
  },

  _wakeScene() {
    A.UI.say([
      "You wake in your cot, tangled in a blanket that smells of iron and cold ash.",
      { speaker: 'Maren', text: "Kael. You were at the lake again last night. Barefoot, in the dark. You don't remember, do you." },
      { speaker: 'Kael', text: "...No. I never do." },
      { speaker: 'Maren', text: "One day that forest is going to keep you. Come see me at the forge before you wander off — I mean it." },
      "(Arrow keys / WASD to move. Z to talk or confirm. C opens your menu.)",
      "(Talk to the villagers if you like — then find Maren, and follow the pull north to the lake-forest.)"
    ]);
  },

  _accusationScene() {
    A.UI.say([
      "The moment you step back into Emberreach with the strange moth-light drifting at your shoulder, the square goes quiet.",
      { speaker: 'Villager', text: "There. THERE. The Voss boy, and — what IS that thing? Storehouse was ransacked last night and here he comes with a demon on a leash!" },
      { speaker: 'Kael', text: "I didn't touch your storehouse. I wasn't even—" },
      { speaker: 'Villager', text: "You never are. You're never anywhere, and things go wrong anyway. That's what you are." },
      { speaker: 'Elari', text: "(The light at your shoulder pulses once, warm and steady. It does not leave.)" },
      { speaker: 'Maren', text: "ENOUGH. Nobody robbed anybody — a bracket gave way and the shelves came down. I checked at dawn. Leave the boy be." },
      { speaker: 'Maren', text: "Kael — the forge. Now. There's something I should have given you years ago." }
    ]);
  },

  maren() {
    if (A.State.flag('leaveEmberreach')) {
      A.UI.say([
        { speaker: 'Maren', text: "Still here? The road south is open. Go on — and mind you eat something now and then." },
        { speaker: 'Maren', text: "Whatever you find out there about Alder... come tell me. I'll keep the forge warm." }
      ]);
      return;
    }
    if (A.State.flag('accusationDone')) {
      A.UI.say([
        { speaker: 'Maren', text: "I'm sorry. For them, and for keeping quiet as long as I did." },
        { speaker: 'Maren', text: "Your father's name was Alder Voss. He wasn't from here. He came in off the ash with burns down one arm and a head full of numbers." },
        { speaker: 'Maren', text: "He said he'd found something in the deep ash that could 'unmake the Cinderfall.' Then one night he left to chase it, and he didn't come back." },
        { speaker: 'Maren', text: "You've got his eyes and his terrible habit of walking toward dangerous light. Take these. Don't do it unarmed." }
      ], {
        onDone: function () {
          A.State.addItem('salve', 5);
          A.State.addItem('greatersalve', 1);
          A.State.addItem('bondorb', 2);
          A.State.addCinders(300);
          A.State.setFlag('leaveEmberreach');
          A.UI.say([
            "Maren pressed a pouch of Salves, Bond Orbs, and 300 Cinders into your hands.",
            { speaker: 'Maren', text: "The Tribal Circles are south of here. If you want answers about Alder, that's where the roads lead. The gate's open. Go." },
            { speaker: 'Kael', text: "...Thank you, Maren. For everything." },
            "(The south gate of Emberreach is now open.)"
          ]);
        }
      });
      return;
    }
    // First meeting — establish the one kind figure in Kael's life.
    A.UI.say([
      { speaker: 'Maren', text: "There you are. Careful with that arm, the tongs are still hot." },
      { speaker: 'Maren', text: "This village decided what you were the day they took you in and blamed the first frost on you. That's their smallness, not your fault." },
      { speaker: 'Maren', text: "But that forest, Kael — the way it calls you. That's real, and it isn't small. If you're set on answering it, answer it in daylight and come straight back." },
      { speaker: 'Kael', text: "It feels like it's trying to tell me something. Like I've been there before I was born." },
      { speaker: 'Maren', text: "Then go and listen. Just... come back to me. The path north, past the dead orchard." }
    ]);
  },

  villager(id) {
    const cold = {
      villager1: A.State.flag('metElari')
        ? ["Keep that... thing away from my door."]
        : ["Don't stand so close. Bad luck rubs off."],
      villager2: A.State.flag('metElari')
        ? ["First you skulk off to the forest, now you come back with a spirit. Figures."]
        : ["We fed you for years and you never once smiled right. Ungrateful."],
      villager3: A.State.flag('metElari')
        ? ["Mum says the moth-light means you're cursed for true now."]
        : ["Mum says I'm not s'posed to talk to you. So I'm not."]
    };
    A.UI.say(cold[id] || ["..."]);
  },

  accuser() {
    A.UI.say([{ speaker: 'Villager', text: "Don't think a kind word from the smith changes what you are. Take your demon and go." }]);
  },

  // ===== BEAT 3: The Lake-Forest — meeting Elari + capture tutorial ======
  elariGlade() {
    A.UI.say([
      "The light you've chased since childhood finally goes still.",
      "It folds into a pair of pale wings — a moth that shouldn't still be alive out here.",
      { speaker: '???', text: "You came back. You always come back. And I keep meeting you for the first time." },
      { speaker: 'Kael', text: "You can talk. And I — I know you. Why do I know you?" },
      { speaker: '???', text: "We've done this before. We'll do it again. Call me Elari. I remember things that haven't happened yet." },
      { speaker: 'Elari', text: "I can't explain what I am — not safely, not yet. But I can travel with you. Will you let me?" },
      { speaker: 'Kael', text: "...Yeah. Whatever you are. Yeah." }
    ], {
      onDone: function () {
        var elari = A.game.createWyldkin('elari', 5);
        A.State.addToParty(elari);
        A.State.markCaught('elari');
        A.State.addItem('bondorb', 3);
        A.State.addItem('salve', 2);
        A.UI.say([
          "Elari settles on your shoulder. Your Kinlog powers on in your pack.",
          { speaker: 'Elari', text: "Something small is stalking the reeds — hungry, not dangerous. Let me show you how a Warden bonds a wild one." }
        ], {
          onDone: function () {
            var foe = A.game.createWyldkin('cindermouse', 4);
            A.Battle.startWild(foe, {
              tutorial: true, canFlee: true,
              introText: 'A wild Cindermouse bares its glowing whiskers!',
              onEnd: function (result) {
                var line = (result === 'caught')
                  ? { speaker: 'Elari', text: "Cleanly done. It trusts you now — and not many will, at first." }
                  : { speaker: 'Elari', text: "Good enough for a first lesson. Wear a wild one down, then throw a Bond Orb." };
                A.UI.say([
                  line,
                  { speaker: 'Elari', text: "Emberreach won't love you more for me being here. But you don't belong to Emberreach. Let's go — and then let's leave." }
                ]);
              }
            });
          }
        });
      }
    });
  },

  // ===== BEAT 5: Circle of Stone ========================================
  circleStoneEnter(first) {
    if (!A.State.flag('metDoran')) {
      A.State.setFlag('metDoran');
      A.Story._doranIntro();
    }
  },

  _doranIntro() {
    A.UI.say([
      "A young Warden in a stone-grey coat plants himself in your path, grinning like he already won.",
      { speaker: 'Doran', text: "New face. Ash on your boots, a spirit-moth on your shoulder, and no idea where the Elder's hall is. Let me guess — Emberreach?" },
      { speaker: 'Doran', text: "Name's Doran. I'm going to be the Warden the Circles talk about. You can be the story I tell about my first easy win." },
      { speaker: 'Kael', text: "Elari, ready?" }
    ], {
      onDone: function () {
        A.Battle.startTrainer([A.game.createWyldkin('cindermouse', 8)], {
          trainerName: 'Doran', reward: 120,
          introText: 'Doran wants to battle!',
          onWin: function () { A.State.setFlag('beatDoran1'); },
          onEnd: function () { A.Story._doranAfter1(); }
        });
      }
    });
  },
  _doranAfter1() {
    if (A.State.flag('beatDoran1')) {
      A.UI.say([
        { speaker: 'Doran', text: "Huh. Okay. Not the story I planned." },
        { speaker: 'Doran', text: "Elder Tovak's at the back of the Circle. Beat him and you get the Sigil of Stone. Watch yourself — 'endure' isn't just their motto, it's his whole style." },
        { speaker: 'Doran', text: "The vendor's got Salves and Orbs. Stock up. I'll see you down the road, Emberreach." }
      ]);
    } else {
      A.UI.say([{ speaker: 'Doran', text: "Ha! Come back when your moth's had breakfast." }]);
    }
  },
  doranStone() {
    if (!A.State.flag('beatDoran1')) {
      A.UI.say([{ speaker: 'Doran', text: "Ready for round two? Come on then." }], {
        onDone: function () {
          A.Battle.startTrainer([A.game.createWyldkin('cindermouse', 8)], {
            trainerName: 'Doran', reward: 120,
            onWin: function () { A.State.setFlag('beatDoran1'); },
            onEnd: function () { A.Story._doranAfter1(); }
          });
        }
      });
    } else {
      A.UI.say([
        { speaker: 'Doran', text: "Tovak first. Then the road south, then the Weft — that's where the real Wardens gather." },
        { speaker: 'Doran', text: "I'll be there before you. Try to keep up." }
      ]);
    }
  },

  shopkeeper() {
    A.UI.say([{ speaker: 'Vendor', text: "Stoneside Provisions. Everything a Warden needs to keep breathing. Have a look." }], {
      onDone: function () { A.core.push(A.scenes.Shop('circle_stone')); }
    });
  },

  tovak() {
    if (A.State.flag('sigil1')) {
      // Sigil earned — offer a practice rechallenge.
      A.UI.confirm(
        { speaker: 'Elder Tovak', text: "You hold the Sigil of Stone. But a Warden who stops being tested starts to rot. Stand against me again?" },
        function () { A.Story._tovakBattle(true); }
      );
      return;
    }
    A.UI.say([
      { speaker: 'Elder Tovak', text: "So. Emberreach's stray, and a spirit that shouldn't exist. The Circle of Stone cares for neither. It cares whether you can stand." },
      { speaker: 'Elder Tovak', text: "The Cinderfall took my sons, my sight in one eye, and the taste of clean water. I am still here. That is the only lesson I have." },
      { speaker: 'Elder Tovak', text: "Show me you can take a blow and rise. Then we will talk about Sigils." }
    ], { onDone: function () { A.Story._tovakBattle(false); } });
  },
  _tovakBattle(rematch) {
    var ace = rematch ? Math.max(15, Math.round(A.game.partyAvgLevel()) + 1) : 13;
    A.Battle.startTrainer([
      A.game.createWyldkin('gravelkin', rematch ? ace - 2 : 11),
      A.game.createWyldkin('monolith', ace)
    ], {
      trainerName: 'Elder Tovak',
      reward: rematch ? 90 : 360,
      introText: rematch ? 'Elder Tovak sets his stance once more.' : 'Elder Tovak rises to meet you.',
      onWin: function () { if (!rematch) { A.State.setFlag('sigil1'); A.State.addItem('greatersalve', 2); } },
      onEnd: function () { rematch ? A.Story._tovakRematchAfter() : A.Story._tovakAfter(); }
    });
  },
  _tovakRematchAfter() {
    A.UI.say([{ speaker: 'Elder Tovak', text: "Win or lose, you rose. That is the whole of the lesson. Come back when the road tries you again." }]);
  },
  _tovakAfter() {
    if (A.State.flag('sigil1')) {
      A.UI.say([
        { speaker: 'Elder Tovak', text: "...You rose. Every time. The moth-light steadies you — or you steady it. I no longer care which." },
        "Elder Tovak presses a chip of black glass into your palm — the SIGIL OF STONE. (He also handed you 2 Greater Salves.)",
        { speaker: 'Elder Tovak', text: "The road south leads to the Verge, and past it, the Circle of the Weft. They grow things there. Fools. But kind fools." },
        "(The south gate of the Circle of Stone is open.)"
      ]);
    } else {
      A.UI.say([{ speaker: 'Elder Tovak', text: "Rest. Mend your friends. Then stand before me again." }]);
    }
  },

  // ===== BEAT 6: Ashborn Legion, first contact ==========================
  ceris() {
    if (A.State.flag('cerisTalkedOnce')) {
      A.UI.say([{ speaker: 'Ceris', text: "Think on it. That's all I ask. We'll know each other again." }]);
      return;
    }
    A.State.setFlag('cerisTalkedOnce');
    A.UI.say([
      "A traveler sits on a broken guardrail, sharing dried meat with a Dustcrow. No weapon drawn. A charred sigil is stitched at their collar.",
      { speaker: 'Ceris', text: "Easy. I'm not here for a fight — Wardens always brace for one. Sit, if you like. Name's Ceris." },
      { speaker: 'Ceris', text: "That collar-mark? Ashborn Legion. Before you spit, hear it: I watched my whole family cough themselves hollow over nine years. Nine. The ash doesn't kill you, Warden. It takes its time." },
      { speaker: 'Ceris', text: "We don't hate the world. We love it too much to watch it rot by inches. If there were a way to end all of it — clean, at once, no more nine-year deaths — wouldn't that be a mercy?" },
      { speaker: 'Kael', text: "That's not mercy. That's giving up wearing mercy's face." },
      { speaker: 'Ceris', text: "Maybe. The one who leads us said almost the same thing, once — before the ash took what it took from her. You'd have things to say to each other, I think." },
      { speaker: 'Ceris', text: "Go on to the Weft. Watch them plant seeds in poison and call it hope. Then decide who's really pretending. I'll be seeing you." },
      "You walk on. The conversation sits under your ribs like a swallowed stone."
    ]);
  },

  // ===== BEAT 7: Circle of the Weft ======================================
  havenEnter(first) {
    if (first) {
      A.UI.say([
        "The Verge opens onto impossible green. Terraced gardens climb the ridge; clean water runs in carved channels; children chase a Puddlepup through the rows.",
        { speaker: 'Elari', text: "It's alive here. I'd almost forgotten the ash ever allowed that." }
      ]);
    }
  },

  doranHaven() {
    if (!A.State.flag('beatDoran2')) {
      A.UI.say([
        { speaker: 'Doran', text: "Told you I'd beat you here. The Weft's Elder is a different animal from Tovak — she fights like a garden: slow, patient, and suddenly you're strangled in vines." },
        { speaker: 'Doran', text: "But first — I owe myself a rematch, and my team's not the pushover you met at the Circle of Stone. Come on!" }
      ], {
        onDone: function () {
          A.Battle.startTrainer([
            A.game.createWyldkin('cinderhound', 14),
            A.game.createWyldkin('emberat', 15)
          ], {
            trainerName: 'Doran', reward: 320,
            onWin: function () { A.State.setFlag('beatDoran2'); },
            onEnd: function () { A.Story._doranAfter2(); }
          });
        }
      });
    } else {
      A.UI.say([
        { speaker: 'Doran', text: "Twice now. I should be furious. Instead I keep wanting to see how far you go." },
        { speaker: 'Doran', text: "Get Sable's Sigil. And whatever's south of here past the gardens — the growers won't say. Be careful, Emberreach." }
      ]);
    }
  },
  _doranAfter2() {
    if (A.State.flag('beatDoran2')) {
      A.UI.say([{ speaker: 'Doran', text: "Hah — okay. OKAY. Go see Sable. This isn't over, it's just... not today." }]);
    } else {
      A.UI.say([{ speaker: 'Doran', text: "Patch up and try me again. I can do this all afternoon." }]);
    }
  },

  sable() {
    if (A.State.flag('sigil2')) {
      A.UI.confirm(
        { speaker: 'Elder Sable', text: "The Weft's Sigil is yours to keep. But a garden tests its gardener. Shall we spar again, ash-walker?" },
        function () { A.Story._sableBattle(true); }
      );
      return;
    }
    A.UI.say([
      { speaker: 'Elder Sable', text: "Welcome, ash-walker. And welcome to the small bright thing on your shoulder — I've not seen its like, and I've seen a great deal." },
      { speaker: 'Elder Sable', text: "Emberreach curdled after the Cinderfall. Bitterness is easy; it asks nothing of you. The Weft chose the harder thing — to tend, and mourn, and grow anyway." },
      { speaker: 'Elder Sable', text: "You carry grief like a stone in the chest. I can see it. If you want the Weft's Sigil, show me the shape of what you're growing toward. Come." }
    ], { onDone: function () { A.Story._sableBattle(false); } });
  },
  _sableBattle(rematch) {
    var ace = rematch ? Math.max(20, Math.round(A.game.partyAvgLevel()) + 2) : 18;
    A.Battle.startTrainer([
      A.game.createWyldkin('marshmaw', rematch ? ace - 2 : 16),
      A.game.createWyldkin('verdania', ace)
    ], {
      trainerName: 'Elder Sable',
      reward: rematch ? 140 : 520,
      introText: rematch ? 'Elder Sable steps back into the garden ring.' : 'Elder Sable steps into the garden ring.',
      onWin: function () { if (!rematch) { A.State.setFlag('sigil2'); A.State.addItem('reviveember', 1); A.State.addItem('greatersalve', 2); } },
      onEnd: function () { rematch ? A.Story._sableRematchAfter() : A.Story._sableAfter(); }
    });
  },
  _sableRematchAfter() {
    A.UI.say([{ speaker: 'Elder Sable', text: "Still growing, I see. Come back whenever the road wears you thin — the garden keeps." }]);
  },
  _sableAfter() {
    if (A.State.flag('sigil2')) {
      A.UI.say([
        { speaker: 'Elder Sable', text: "Green, under all that ash. I thought so." },
        "Elder Sable ties a living seedling-cord around your wrist — the SIGIL OF THE WEFT. (She also gave you a Revive Ember and 2 Greater Salves.)",
        { speaker: 'Elder Sable', text: "South of the gardens the ridge falls away over the old reactor lands. Wardens don't go there. Something down in the ash still... burns." },
        { speaker: 'Elder Sable', text: "If your feet are already turning that way — and I see that they are — then go with your eyes open. The gate is yours." },
        "(The path south to the Cinderfall Overlook is open.)"
      ]);
    } else {
      A.UI.say([{ speaker: 'Elder Sable', text: "No shame in it. Rest your friends and return when you're ready to grow." }]);
    }
  },

  // ===== BEAT 8: The Corium sighting ====================================
  coriumSighting() {
    A.State.setFlag('coriumVisible');
    A.State.markSeen('corium');
    A.UI.say([
      "You crest the overlook. The valley below is a wound in the world — glass and ash where a city used to be.",
      "And in the center of it, moving, is a thing the size of a hill.",
      { speaker: 'Elari', text: "(Elari goes utterly still. The air tastes of the moment before lightning.)" },
      { speaker: 'Elari', text: "...There. That's the one everything turns around. I'm not allowed to say the name. Even here it's trying to make me forget I ever knew it." },
      "It does not see you. Light bleeds off it in slow, breathing pulses — fusion, fission, a heartbeat that could end a coastline.",
      { speaker: 'Kael', text: "It's beautiful. Why is it so beautiful? It shouldn't be allowed to be beautiful." },
      { speaker: 'Elari', text: "Because it's the most alive thing left in Ashvale. And the most alone. Ashborn wants to end it. Others want to wake it. Both are the same mistake." },
      "Your Kinlog flickers and spits static, then logs a single entry: ??? — data corrupted.",
      "You watch until the light sinks below the glass, and the valley goes dark, and the cold comes back."
    ], { onDone: function () { A.Story.act1Close(); } });
  },

  // ===== BEAT 9: Act 1 close =============================================
  act1Close() {
    A.UI.say([
      "As you turn to go, your boot scrapes a half-buried case — Warden-issue, decades old, its lock long rusted through.",
      "Inside: a water-stained page in a hand you've never seen but somehow recognize.",
      { speaker: "Alder's log", text: "'...CINDER-0 is not a weapon and not a cure. It is a door. If I'm right, the Deepvault under the old reactor still holds the key to opening it — and closing it for good. — A.V.'" },
      { speaker: 'Kael', text: "Alder Voss. My father. He stood right here. He was chasing... that." },
      { speaker: 'Kael', text: "Maren said the answers were down the road. She didn't know the road went this far." },
      { speaker: 'Elari', text: "You could go home. Emberreach is still there. The forge is still warm." },
      { speaker: 'Kael', text: "...No. Home was never the village. Whatever CINDER-0 is, whatever he found — I'm going to find it too. Let's keep going." },
      "You fold the page into your coat — two Sigils, a name, and Elari on your shoulder — and head south into the dark."
    ], { onDone: function () { A.State.setFlag('act1done'); A.core.push(A.scenes.Ending()); } });
  }
};
