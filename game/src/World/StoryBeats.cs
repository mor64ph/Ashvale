using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Ashvale.Battle;
using Ashvale.Core;
using Ashvale.UI;

namespace Ashvale.World;

/// <summary>
/// The Act 1 scripted beats, dispatched by name from map data.
///
/// `trigger.run` and `map.onEnter` in the legacy data were live functions that
/// each dispatched to one <c>A.Story.*</c> beat; the porter extracts the name
/// and this resolves it. Progression is driven entirely by flags, exactly as
/// the legacy engine was, so a save mid-Act resumes correctly.
///
/// Dialogue is transcribed from legacy js/scenes/story.js. Side effects (party
/// grants, items, battles, map loads) are reproduced in order, because several
/// beats hand the player the thing the next beat assumes they have.
///
/// Kael never speaks. The legacy script gave him ten lines; they are rewritten
/// as narration or handed to whoever he is standing in front of. See
/// design/05-STORY-BIBLE.md §3.
/// </summary>
public sealed class StoryBeats
{
    private readonly GameState _state;
    private readonly DialogueBox _dialogue;
    private readonly WorldScene _world;

    public StoryBeats(GameState state, DialogueBox dialogue, WorldScene world)
    {
        _state = state;
        _dialogue = dialogue;
        _world = world;
    }

    /// <summary>
    /// Flags the scripted beats grant. Declared so WorldCheck can prove every
    /// flag-gated warp is openable; keep it in step with the beats below.
    /// </summary>
    public static readonly string[] GrantableFlags =
    {
        "wokeEmberreach", "accusationDone", "metElari", "leaveEmberreach",
        "sigil1", "sigil2",
        "cerisTalkedOnce", "metCeris", "coriumVisible", "act1done", "championBeaten",
        "tovakMeasured",
        // The rival. metVesna is the gate every later Vesna scene checks.
        "metVesna", "vesnaRoadDone", "circleStoneArrival", "vesnaStoneMet",
        "beatVesna1", "vesnaVergeDone", "vesnaHollowDone", "vesnaWeftSighted",
        "vesnaWeftMet", "beatVesna2", "vesnaLedger",
    };

    /// <summary>Every beat name the map data may reference.</summary>
    public static readonly string[] KnownBeats =
    {
        "prologueEnd", "emberreachEnter", "elariGlade", "ceris",
        "coriumSighting", "circleStoneEnter", "havenEnter", "route1Enter",
        // Reached from npc.talk rather than a trigger. These were dropped by
        // the porter until portNpcTalk existed, which left all three Act 1
        // progression gates unreachable.
        "maren", "villager", "accuser", "shopkeeper", "tovak", "sable",
        "trialMaster",
        "vesnaRoad", "vesnaStone", "vesnaVerge", "vesnaHollow", "vesnaWeft",
    };

    /// <summary>
    /// Runs a named beat. `firstVisit` is passed through for onEnter hooks.
    /// Unknown names are a data/code mismatch and are reported rather than
    /// silently ignored — a missing beat means a story stall.
    /// </summary>
    public void Run(string beat, bool firstVisit = false, string? arg = null)
    {
        switch (beat)
        {
            case "prologueEnd": PrologueEnd(); break;
            case "emberreachEnter": EmberreachEnter(); break;
            case "elariGlade": ElariGlade(); break;
            case "ceris": Ceris(); break;
            case "coriumSighting": CoriumSighting(); break;
            case "circleStoneEnter": CircleStoneEnter(); break;
            case "havenEnter": HavenEnter(firstVisit); break;
            case "route1Enter": Route1Enter(); break;
            case "vesnaRoad": VesnaRoad(); break;
            case "vesnaStone": VesnaStone(); break;
            case "vesnaVerge": VesnaVerge(); break;
            case "vesnaHollow": VesnaHollow(); break;
            case "vesnaWeft": VesnaWeft(); break;
            case "maren": Maren(); break;
            case "villager": Villager(arg); break;
            case "accuser": Accuser(); break;
            case "shopkeeper": Shopkeeper(); break;
            case "tovak": Tovak(); break;
            case "sable": Sable(); break;
            case "trialMaster": TrialMaster(); break;
            default:
                GD.PushError($"story: unknown beat '{beat}' — the map data references " +
                             "a beat this build does not implement, which will stall progression");
                break;
        }
    }

    // ===== BEAT 1: prologue close ========================================

    private void PrologueEnd() => _dialogue.Say(new[]
    {
        "The light is cold. It wraps around you like water.",
        "Something huge and gentle notices you — and then everything goes dark.",
        "...",
    }, onDone: () => _world.LoadMap("emberreach", 3, 4, "down"));

    // ===== BEATS 2 / 4: Emberreach on entry ==============================

    private void EmberreachEnter()
    {
        if (_state.SetFlag("wokeEmberreach")) { WakeScene(); return; }

        if (_state.Flag("metElari") && !_state.Flag("leaveEmberreach")
            && _state.SetFlag("accusationDone"))
        {
            AccusationScene();
        }
    }

    private void WakeScene() => _dialogue.Say(new[]
    {
        "You wake in your cot, tangled in a blanket that smells of iron and cold ash.",
        "Maren: Kael. You were at the lake again last night. Barefoot, in the dark. You don't remember, do you.",
        "(You shake your head. You never do.)",
        "Maren: One day that forest is going to keep you. Come see me at the forge before you wander off — I mean it.",
        "(Arrow keys / WASD to move. Z to talk or confirm. C opens your menu.)",
        "(Talk to the villagers if you like — then find Maren, and follow the pull north to the lake-forest.)",
    });

    private void AccusationScene() => _dialogue.Say(new[]
    {
        "The moment you step back into Emberreach with the strange moth-light drifting at your shoulder, the square goes quiet.",
        "Villager: There. THERE. The Voss boy, and — what IS that thing? Storehouse was ransacked last night and here he comes with a demon on a leash!",
        "You don't answer. There has never once been an answer that worked.",
        "Villager: Nothing to say. There's never anything to say. You're never anywhere, and things go wrong anyway. That's what you are.",
        "Elari: (The light at your shoulder pulses once, warm and steady. It does not leave.)",
        "Maren: ENOUGH. Nobody robbed anybody — a bracket gave way and the shelves came down. I checked at dawn. Leave the boy be.",
        "Maren: Kael — the forge. Now. There's something I should have given you years ago.",
    });

    // ===== BEAT 3: Elari in the glade ====================================

    private void ElariGlade() => _dialogue.Say(new[]
    {
        "The light you've chased since childhood finally goes still.",
        "It folds into a pair of pale wings — a moth that shouldn't still be alive out here.",
        "???: You came back. You always come back. And I keep meeting you for the first time.",
        "You have never heard it speak before. You are entirely certain you have heard it speak before.",
        "???: We've done this before. We'll do it again. Call me Elari. I remember things that haven't happened yet.",
        "Elari: I can't explain what I am — not safely, not yet. But I can travel with you. Will you let me?",
        "You hold out a hand. It isn't steady, and you don't take it back.",
    }, onDone: GrantElari);

    private void GrantElari()
    {
        _state.AddWyldkin(Wyldkin.Create("elari", 5));
        _state.GiveItem("bondorb", 3);
        _state.GiveItem("salve", 2);

        _dialogue.Say(new[]
        {
            "Elari settles on your shoulder. Your Kinlog powers on in your pack.",
            "Elari: Something small is stalking the reeds — hungry, not dangerous. " +
            "Let me show you how a Warden bonds a wild one.",
        }, onDone: () => _world.StartScriptedWild("cindermouse", 4, tutorial: true));
    }

    // ===== BEAT 6: the Legion scout ======================================

    private void Ceris()
    {
        // The main quest's "meet Ceris" step waits on metCeris, which only a
        // floor trigger at route2 (9,7)/(10,7) sets — while the conversation
        // itself sets cerisTalkedOnce. Arriving from Crossreed lands the player
        // on row 5, the same row Ceris stands on, so it is entirely possible to
        // meet Ceris, talk to Ceris, leave, and have the step that says "meet
        // Ceris" stay unticked for the rest of the game. Talking is meeting.
        _state.SetFlag("metCeris");

        if (!_state.SetFlag("cerisTalkedOnce"))
        {
            _dialogue.Say("Ceris: Think on it. That's all I ask. We'll know each other again.");
            return;
        }

        _dialogue.Say(new[]
        {
            "A traveler sits on a broken guardrail, sharing dried meat with a Dustcrow. No weapon drawn. A charred sigil is stitched at their collar.",
            "Ceris: Easy. I'm not here for a fight — Wardens always brace for one. Sit, if you like. Name's Ceris.",
            "Ceris: That collar-mark? Ashborn Legion. Before you spit, hear it: I watched my whole family cough themselves hollow over nine years. Nine. The ash doesn't kill you, Warden. It takes its time.",
            "Ceris: We don't hate the world. We love it too much to watch it rot by inches. If there were a way to end all of it — clean, at once, no more nine-year deaths — wouldn't that be a mercy?",
            "You don't answer. Your face does it for you.",
            "Ceris: Mm. \"That's not mercy, that's giving up wearing mercy's face.\" Near enough?",
            "Ceris: The one who leads us said almost that, once — before the ash took what it took from her. She'd have a great deal to say to you. And you'd let her say all of it, wouldn't you.",
            "Ceris: Go on to the Weft. Watch them plant seeds in poison and call it hope. Then decide who's really pretending. I'll be seeing you.",
        });
    }

    // ===== BEAT 8: the Corium sighting ===================================

    private void CoriumSighting()
    {
        _state.SetFlag("coriumVisible");
        _state.Seen.Add("corium");

        _dialogue.Say(new[]
        {
            "You crest the overlook. The valley below is a wound in the world — glass and ash where a city used to be.",
            "And in the center of it, moving, is a thing the size of a hill.",
            "Elari: (Elari goes utterly still. The air tastes of the moment before lightning.)",
            "Elari: ...There. That's the one everything turns around. I'm not allowed to say the name. Even here it's trying to make me forget I ever knew it.",
            "It does not see you. Light bleeds off it in slow, breathing pulses — fusion, fission, a heartbeat that could end a coastline.",
            "It is beautiful. You have no word for why that should be allowed, and no way at all to ask.",
            "Elari: Because it's the most alive thing left in Ashvale. And the most alone. Ashborn wants to end it. Others want to wake it. Both are the same mistake.",
            "Your Kinlog flickers and spits static, then logs a single entry: ??? — data corrupted.",
            "You watch until the light sinks below the glass, and the valley goes dark, and the cold comes back.",
        }, onDone: Act1Close);
    }

    // ===== BEAT 9: Act 1 close ===========================================

    private void Act1Close()
    {
        _state.SetFlag("act1done");
        _dialogue.Say(new[]
        {
            "Tucked in the lee of the overlook cairn is a research fragment, rain-swollen and half legible.",
            "\"...CINDER-0 remains stable within the Deepvault. Containment holds. It is not a weapon and it was never a weapon. Whoever finds this: it is a CHILD. — A. Voss\"",
            "You read the last two words again. Then the name. Then the name again.",
            "Elari: The Deepvault. That is where this goes next. You knew that before you finished reading.",
        }, onDone: () =>
        {
            if (_state.Flag("metVesna")) VesnaLedger();
            else Act1Leave();
        });
    }

    private void Act1Leave() => _dialogue.Say(new[]
    {
        "You could turn back for Emberreach. The forge would still be warm.",
        "You don't turn back. You don't decide not to, either — you simply find that you have not.",
        "— End of Act 1: \"Roots in Ash\" —",
    }, onDone: () => _world.ShowCredits());

    // ===== BEAT 5 / 7: circle entries ====================================

    // Both Circle arrivals put the rival in front of the player before the
    // Elder is. That pacing beat used to be Doran's, at both towns; he fought
    // Kael in the same two places Vesna does and nowhere she does not, so his
    // two scenes were folded into hers. See design/05-STORY-BIBLE.md §10.5.

    private void CircleStoneEnter()
    {
        if (!_state.SetFlag("circleStoneArrival")) return;
        _dialogue.Say(new[]
        {
            "The Circle of Stone is a ring of grey houses set around a memorial, and the memorial carries more names than the town has doors.",
            "Someone is already kneeling at the foot of it, working down the first column. There is a stub of charcoal worn to nothing beside her knee and she is most of the way through the next one.",
            "Vesna: Four hundred and eleven names on this stone. The Hollow holds three hundred and eighty. I walked a day and a half for the thirty-one, and I'll copy all four hundred and eleven to be certain which thirty-one they are.",
            "Vesna: Tovak's at the south end. He won't hand you the Sigil — nobody in this Circle hands anybody anything, it's very nearly the creed — so you'll have to be worth his hour first.",
            "Vesna: You're still down as 'nothing yet.' I left the line open instead of closing it, which is not a thing I do. Come and correct it before you go to him.",
            "She is writing again before she has finished the sentence.",
        });
    }

    private void HavenEnter(bool firstVisit)
    {
        if (!firstVisit) return;

        var pages = new List<string>
        {
            "The Verge opens onto impossible green. Terraced gardens climb the ridge; clean water runs in carved channels; children chase a Puddlepup through the rows.",
            "Elari: It's alive here. I'd almost forgotten the ash ever allowed that.",
        };

        if (_state.SetFlag("vesnaWeftSighted"))
        {
            pages.Add("Down at the near channel someone has taken her boots off and put her feet in the water. The book lies face-down on the bank beside her.");
            pages.Add("Elari: She was sitting on the Verge behind us. I watched that road the whole way down and I never saw her pass.");
        }

        _dialogue.Say(pages.ToArray());
    }

    // ===== Maren — the gate out of Emberreach ============================
    //
    // This beat sets `leaveEmberreach`, and nothing else does. Emberreach's
    // only two exits both require that flag, so until npc.talk was ported the
    // game could not be left at all.

    private void Maren()
    {
        if (_state.Flag("leaveEmberreach"))
        {
            _dialogue.Say(new[]
            {
                "Maren: Still here? The road south is open. Go on — and mind you eat something now and then.",
                "Maren: Whatever you find out there about Alder... come tell me. I'll keep the forge warm.",
            });
            return;
        }

        if (_state.Flag("accusationDone"))
        {
            _dialogue.Say(new[]
            {
                "Maren: I'm sorry. For them, and for keeping quiet as long as I did.",
                "Maren: Your father's name was Alder Voss. He wasn't from here. He came in off the ash with burns down one arm and a head full of numbers.",
                "Maren: He said he'd found something in the deep ash that could 'unmake the Cinderfall.' Then one night he left to chase it, and he didn't come back.",
                "Maren: You've got his eyes and his terrible habit of walking toward dangerous light. Take these. Don't do it unarmed.",
            }, onDone: MarenGift);
            return;
        }

        _dialogue.Say(new[]
        {
            "Maren: There you are. Careful with that arm, the tongs are still hot.",
            "Maren: This village decided what you were the day they took you in and blamed the first frost on you. That's their smallness, not your fault.",
            "Maren: But that forest, Kael — the way it calls you. That's real, and it isn't small. If you're set on answering it, answer it in daylight and come straight back.",
            "You look north, past her shoulder, at nothing she can see.",
            "Maren: Then go and listen. Just... come back to me. The path north, past the dead orchard.",
        });
    }

    private void MarenGift()
    {
        _state.GiveItem("salve", 5);
        _state.GiveItem("greatersalve", 1);
        _state.GiveItem("bondorb", 2);
        _state.Cinders += 300;
        _state.SetFlag("leaveEmberreach");

        _dialogue.Say(new[]
        {
            "Maren pressed a pouch of Salves, Bond Orbs, and 300 Cinders into your hands.",
            "Maren: The Tribal Circles are south of here. If you want answers about Alder, that's where the roads lead. The gate's open. Go.",
            "You don't have the words. Maren has never once needed you to have them.",
            "(The south gate of Emberreach is now open.)",
        });
    }

    // ===== Emberreach villagers ==========================================

    private void Villager(string? id)
    {
        var met = _state.Flag("metElari");
        var line = id switch
        {
            "villager1" => met
                ? "Keep that... thing away from my door."
                : "Don't stand so close. Bad luck rubs off.",
            "villager2" => met
                ? "First you skulk off to the forest, now you come back with a spirit. Figures."
                : "We fed you for years and you never once smiled right. Ungrateful.",
            "villager3" => met
                ? "Mum says the moth-light means you're cursed for true now."
                : "Mum says I'm not s'posed to talk to you. So I'm not.",
            _ => "...",
        };
        _dialogue.Say(line);
    }

    private void Accuser() => _dialogue.Say(
        "Villager: Don't think a kind word from the smith changes what you are. Take your demon and go.");

    // ===== Circle of Stone ===============================================

    private void Shopkeeper() => _dialogue.Say(
        "Vendor: Stoneside Provisions. Everything a Warden needs to keep breathing. Have a look.",
        onDone: () => _world.OpenShopById("circle_stone"));

    // Tovak grants sigil1, which gates the road south out of the Circle of Stone.
    private void Tovak()
    {
        if (_state.Flag("sigil1"))
        {
            _dialogue.Ask(
                "Elder Tovak: You hold the Sigil of Stone. But a Warden who stops being tested starts to rot. Stand against me again?",
                onYes: () => TovakBattle(rematch: true),
                onNo: () => _dialogue.Say("Elder Tovak: Then rest. The stone keeps."));
            return;
        }

        // The measure comes before the match. Tovak's whole creed is "show me
        // you can take a blow and rise", and the player could not: he was met
        // cold, fought once, and either won or hit a wall with no story around
        // it. Measured across five runs, four lost to him at least once anyway
        // — at party L9, L10, L12 and L14 — so the beat was already happening
        // and reading as the game being broken.
        //
        // The flag is set before the bout rather than after it, because a loss
        // wipes the party and GameRoot does not run OnEnd on a wipe. Setting it
        // here means the measure happens exactly once however it ends, and the
        // next visit is the real challenge.
        if (_state.SetFlag("tovakMeasured"))
        {
            _dialogue.Say(new[]
            {
                "Elder Tovak: So. Emberreach's stray, and a spirit that shouldn't exist. The Circle of Stone cares for neither. It cares whether you can stand.",
                "Elder Tovak: The Cinderfall took my sons, my sight in one eye, and the taste of clean water. I am still here. That is the only lesson I have.",
                "Elder Tovak: You want the Sigil. Everyone wants the Sigil. First I take a measure, and a measure is not a match — I am not going to be kind about it.",
                "He does not call for the young one at his heel. He calls for the thing behind the pillars, and it takes its time coming.",
            }, onDone: TovakMeasure);
            return;
        }

        _dialogue.Say(new[]
        {
            "Elder Tovak: Back. Good. Most of them measure once and find somewhere else to be.",
            "Elder Tovak: That was never a fight you could win. It was a question, and you answered it by standing up afterwards.",
            "Elder Tovak: Now the match. Show me you can take a blow and rise — this time with the Sigil on the table.",
        }, onDone: () => TovakBattle(rematch: false));
    }

    /// <summary>
    /// The measure: one Wyldkin, well above anything the road has handed the
    /// player, and no Sigil riding on it.
    ///
    /// Deliberately not made unwinnable. A party that has genuinely outgrown
    /// this part of the basin can take it, and taking it hands the Sigil there
    /// and then — being forced to lose a fight you were winning is the failure
    /// mode a scripted defeat has, and an escape hatch costs nothing. Everyone
    /// else loses, which is the point, and loses without paying for it: no
    /// reward to miss and the wipe's own walk home lands one door from the hall
    /// that heals.
    /// </summary>
    private void TovakMeasure()
    {
        _world.StartStoryBattle(new WorldScene.StoryBattle
        {
            Foes = new List<Wyldkin> { Wyldkin.Create("monolith", 20) },
            TrainerName = "Elder Tovak",
            Reward = 0,
            IntroText = "Elder Tovak: This one has been with me since before the ash. Mind the feet.",
            OnWin = () =>
            {
                _state.SetFlag("sigil1");
                _state.GiveItem("greatersalve", 2);
            },
            OnEnd = () => _dialogue.Say(_state.Flag("sigil1")
                ? new[]
                {
                    "Elder Tovak: ...Well. That is the first time in nine years the measure has gone the other way.",
                    "Elder Tovak presses a chip of black glass into your palm — the SIGIL OF STONE. (He also handed you 2 Greater Salves.)",
                    "Elder Tovak: I will not pretend I planned that. Take the road south, before I think about it too long.",
                    "(The south gate of the Circle of Stone is open.)",
                }
                : new[]
                {
                    "Elder Tovak: There. That is what it looks like when the ground wins.",
                    "Elder Tovak: Mend them. Eat something. Come back when you are not doing me the courtesy of pretending that did not hurt.",
                }),
        });
    }

    /// <summary>
    /// Tovak's pair. Exposed so the audit measures the fight the game actually
    /// starts rather than its own copy of it — the reason the first Elder's
    /// difficulty was read off one-on-one duels for so long is that nothing
    /// ever played his real team.
    /// </summary>
    public static List<Wyldkin> TovakTeam(int ace, bool rematch)
    {
        return new List<Wyldkin>
        {
            Wyldkin.Create("gravelkin", rematch ? ace - 2 : 11),
            Wyldkin.Create("monolith", ace),
        };
    }

    private void TovakBattle(bool rematch)
    {
        var ace = rematch ? Math.Max(15, PartyAverageLevel() + 1) : 13;
        _world.StartStoryBattle(new WorldScene.StoryBattle
        {
            Foes = TovakTeam(ace, rematch),
            TrainerName = "Elder Tovak",
            Reward = rematch ? 90 : 360,
            OnWin = () =>
            {
                if (rematch) return;
                _state.SetFlag("sigil1");
                _state.GiveItem("greatersalve", 2);
            },
            OnEnd = () =>
            {
                if (rematch)
                {
                    _dialogue.Say("Elder Tovak: Win or lose, you rose. That is the whole of the lesson. Come back when the road tries you again.");
                    return;
                }
                _dialogue.Say(_state.Flag("sigil1")
                    ? new[]
                    {
                        "Elder Tovak: ...You rose. Every time. The moth-light steadies you — or you steady it. I no longer care which.",
                        "Elder Tovak presses a chip of black glass into your palm — the SIGIL OF STONE. (He also handed you 2 Greater Salves.)",
                        "Elder Tovak: The road south leads to the Verge, and past it, the Circle of the Weft. They grow things there. Fools. But kind fools.",
                        "(The south gate of the Circle of Stone is open.)",
                    }
                    : new[] { "Elder Tovak: Rest. Mend your friends. Then stand before me again." });
            },
        });
    }

    // ===== Circle of the Weft ============================================

    // Sable grants sigil2, which gates the path to the Corium ridge and the
    // Act 1 finale.
    private void Sable()
    {
        if (_state.Flag("sigil2"))
        {
            _dialogue.Ask(
                "Elder Sable: The Weft's Sigil is yours to keep. But a garden tests its gardener. Shall we spar again, ash-walker?",
                onYes: () => SableBattle(rematch: true),
                onNo: () => _dialogue.Say("Elder Sable: Then sit a while. The garden keeps."));
            return;
        }

        _dialogue.Say(new[]
        {
            "Elder Sable: Welcome, ash-walker. And welcome to the small bright thing on your shoulder — I've not seen its like, and I've seen a great deal.",
            "Elder Sable: Emberreach curdled after the Cinderfall. Bitterness is easy; it asks nothing of you. The Weft chose the harder thing — to tend, and mourn, and grow anyway.",
            "Elder Sable: You carry grief like a stone in the chest. I can see it. If you want the Weft's Sigil, show me the shape of what you're growing toward. Come.",
        }, onDone: () => SableBattle(rematch: false));
    }

    private void SableBattle(bool rematch)
    {
        var ace = rematch ? Math.Max(20, PartyAverageLevel() + 2) : 18;
        _world.StartStoryBattle(new WorldScene.StoryBattle
        {
            Foes = new List<Wyldkin>
            {
                Wyldkin.Create("marshmaw", rematch ? ace - 2 : 16),
                Wyldkin.Create("verdania", ace),
            },
            TrainerName = "Elder Sable",
            Reward = rematch ? 140 : 520,
            OnWin = () =>
            {
                if (rematch) return;
                _state.SetFlag("sigil2");
                _state.GiveItem("reviveember", 1);
                _state.GiveItem("greatersalve", 2);
            },
            OnEnd = () =>
            {
                if (rematch)
                {
                    _dialogue.Say("Elder Sable: Still growing, I see. Come back whenever the road wears you thin — the garden keeps.");
                    return;
                }
                _dialogue.Say(_state.Flag("sigil2")
                    ? new[]
                    {
                        "Elder Sable: Green, under all that ash. I thought so.",
                        "Elder Sable ties a living seedling-cord around your wrist — the SIGIL OF THE WEFT. (She also gave you a Revive Ember and 2 Greater Salves.)",
                        "Elder Sable: South of the gardens the ridge falls away over the old reactor lands. Wardens don't go there. Something down in the ash still... burns.",
                        "Elder Sable: If your feet are already turning that way — and I see that they are — then go with your eyes open. The gate is yours.",
                        "(The path south to the Cinderfall Overlook is open.)",
                    }
                    : new[] { "Elder Sable: No shame in it. Rest your friends and return when you're ready to grow." });
            },
        });
    }

    // ===== Vesna — the rival =============================================
    //
    // Six appearances across Act 1, two of them battles, plus the two Circle
    // arrivals above that put her in front of the player before the Elder is.
    // She is never a progression gate: nothing she does opens a warp, so a
    // player who walks past her every time still finishes the Act. See
    // design/05-STORY-BIBLE.md.
    //
    // Kael never speaks, so she does the talking for both of them — every
    // scene she files a one-line classification of him, and every one of them
    // is wrong until the last.

    /// <summary>
    /// The first sighting. On route1's onEnter rather than a trigger because
    /// route1 is the only road out of Emberreach: this way the rival cannot be
    /// walked around, which is what lets the Act 1 close assume her.
    /// </summary>
    private void Route1Enter()
    {
        if (!_state.SetFlag("metVesna")) return;
        _dialogue.Say(new[]
        {
            "The Ashen Road runs south between dead trees, and it is not empty.",
            "Partway down it someone is kneeling at the wreck of a cart with a stub of charcoal and an enormous book, copying something off the axle.",
            "She has heard you. She keeps writing.",
        });
    }

    private void VesnaRoad()
    {
        if (!_state.SetFlag("vesnaRoadDone"))
        {
            _dialogue.Say("Vesna: Two hundred and nine plates on this road and I'm at forty. You're still standing there. I've written that down as well.");
            return;
        }

        _dialogue.Say(new[]
        {
            "She finishes the line before she looks up. Whatever she is copying matters more than you do.",
            "Vesna: Serial plate. Eleven digits, nine still legible. Everything the old world built has a number stamped on it, and most of the numbers are still lying out here in the grass.",
            "Vesna: That's the whole trick of my trade. People burn. Paper burns. Stamped steel doesn't.",
            "She stands. She looks at you, then at the moth-light at your shoulder, and her expression does not shift by one degree.",
            "Vesna: Vesna. Runner for the Hollow Archive. I write down what's left.",
            "Vesna: And you won't tell me what that is.",
            "(You don't.)",
            "Vesna: Fine. Then I'll guess, and you'll have to live inside my guess. That's the arrangement when you don't talk.",
            "She writes. Upside down you can read the shape of it — a place, an age, and a long blank where a person should be.",
            "Vesna: Emberreach. Seventeen. Won't speak. Category: nothing yet.",
            "Vesna: Don't take it hard. Most people are nothing yet. I'm nothing yet. The difference is which of us is holding the book.",
            "Vesna: South is the Circle of Stone. Tovak will make you bleed before he makes you welcome. I'd hurry — I mean to be through there before you.",
        });
    }

    private void VesnaStone()
    {
        if (_state.Flag("beatVesna1"))
        {
            _dialogue.Say(new[]
            {
                "Vesna: I don't fight the same person twice in one town. It skews the entry.",
                "Vesna: Go and get hit by Tovak until he likes you. That's the whole ritual — thirty years he's been running it and he's never once noticed it's a ritual.",
                "Vesna: Then south, past the Verge, to the Circle that grows things instead of enduring them. Both of them will tell you that's the whole difference, and both of them are right. I'll be there first.",
            });
            return;
        }

        // Asked, not assumed. SetFlag returns false the second time, so this
        // branch is the one a player lands on after LOSING — and it used to
        // walk them straight back into the same fight with no way to decline.
        // Vesna's own battles grant nothing that gates anything, so being
        // unable to say "not yet" was pure cost.
        if (!_state.SetFlag("vesnaStoneMet"))
        {
            _dialogue.Ask("Vesna: Still here. Still not talking. Again, then?",
                onYes: VesnaStoneBattle,
                onNo: () => _dialogue.Say("Vesna: Sensible. An entry taken too early isn't an entry, it's noise."));
            return;
        }

        _dialogue.Say(new[]
        {
            "She is at the memorial, copying names. Four pages filled, and she is not a third of the way down the stone.",
            "Vesna: One of the wardens drilling in the yard came over to be friendly at me. Asked what my favourite Wyldkin was. I told him I don't keep favourites, I keep entries, and he laughed like I'd made a joke.",
            "Vesna: You, though. You're a problem, and I don't care for problems left out in the open where anyone might pick one up.",
            "Vesna: I looked Emberreach up in the Hollow's rolls. Births, deaths, intake. Seventeen years back there's you — 'boy, unnamed, found' — and after that nothing. No parents. No line. A blank where the ink goes.",
            "Vesna: So I'm going to do the one honest thing available to me, and take a measurement.",
            "Something uncoils from the shadow at her heel. It has been there for the whole conversation.",
            "Vesna: A gloamkit eats memory and it eats wind. Your moth is both. Let's see what's under it when it can't help you.",
        }, onDone: VesnaStoneBattle);
    }

    private void VesnaStoneBattle()
    {
        var ace = Math.Max(11, PartyAverageLevel() + 1);
        _world.StartStoryBattle(new WorldScene.StoryBattle
        {
            Foes = new List<Wyldkin>
            {
                Wyldkin.Create("dustcrow", ace - 2),
                Wyldkin.Create("gloamkit", ace),
            },
            TrainerName = "Vesna",
            Reward = 220,
            OnWin = () => _state.SetFlag("beatVesna1"),
            OnEnd = () => _dialogue.Say(_state.Flag("beatVesna1")
                ? new[]
                {
                    "Vesna: Hm.",
                    "She writes for longer than the fight lasted.",
                    "Vesna: Amend. Not nothing. Stubborn — and not the loud kind. You don't get louder when you're losing, you get slower and more careful. That's rarer. That's worse for me.",
                    "Vesna: Tovak's at the south end. Go and be endured at.",
                }
                : new[]
                {
                    "Vesna: That's the measurement. Take it badly if you like. It's still the measurement.",
                    "Vesna: Come back when it's wrong.",
                }),
        });
    }

    private void VesnaVerge()
    {
        if (!_state.SetFlag("vesnaVergeDone"))
        {
            _dialogue.Say("Vesna: South. Go and look at the gardens. Then come back and tell me they aren't a very beautiful way of not looking at the problem.");
            return;
        }

        // Route 2 can also be entered from the west, so the Legion scene the
        // rest of this beat reacts to may not have happened yet.
        if (!_state.Flag("cerisTalkedOnce"))
        {
            _dialogue.Say(new[]
            {
                "Vesna is sitting on a guardrail with the book open on her knee, and she is not writing in it.",
                "Vesna: There's an Ashborn recruiter further up this road. Charred collar worn openly, sharing her lunch with a Dustcrow.",
                "Vesna: Go and let her talk at you. People who are wrong politely are the only ones worth the ink.",
            });
            return;
        }

        _dialogue.Say(new[]
        {
            "Vesna is sitting on the guardrail Ceris was sitting on. In the exact spot, as though checking whether it was still warm.",
            "Vesna: I heard all of it. Four rows of ash away and she never once looked.",
            "Vesna: Nine years, she said. Her family. Mine's eight and counting — my father, in a back room in Cael Hollow, bringing up the inside of himself one careful piece at a time.",
            "Vesna: Same arithmetic. She got 'burn all of it.' I got 'find out who.' One of us is wrong and it isn't me, and I think about that more than I would like to.",
            "Vesna: She wants an ending. I want an accounting. From far enough off those look identical.",
            "She glances at you, then at the moth-light, and something in her face pulls tight.",
            "Vesna: You're supposed to argue. Everyone argues. You stand there and make me listen to myself.",
            "(You say nothing. You have not said anything yet.)",
            "Vesna: That is a filthy trick, and I don't believe you know you're doing it.",
            "Vesna: Amend: he thinks he's picked a side. He hasn't. There are no sides. There's a list, and every last person is on it.",
        });
    }

    private void VesnaHollow()
    {
        if (!_state.SetFlag("vesnaHollowDone"))
        {
            _dialogue.Say("Vesna: Still morning. Still here. Go away kindly.");
            return;
        }

        _dialogue.Say(new[]
        {
            "You find her at the Remembering Stone with the book shut on her knee. It is the first time you have seen it shut.",
            "Vesna: You came all this way out. Don't make it mean anything.",
            "Vesna: That building is the Hollow Archive. Everything anyone troubled to write down since the Cinderfall is behind that door, and the great majority of it is laundry inventories.",
            "Vesna: Third room along there's a man who used to be able to lift me over his head. Now he measures the day by how many times he has to stop talking.",
            "Vesna: I don't go in before noon. He can hear me not knowing what to say, and it costs him breath to be kind about it.",
            "A long pause. She doesn't fill it, which for her is remarkable.",
            "Vesna: You're good at this. The nothing. I had it down as a defect.",
            "Vesna: Go on. There's a vault at the far end of town that nobody will open and everybody prays at. You'll like it. It's exactly your kind of conversation.",
        });
    }

    private void VesnaWeft()
    {
        if (_state.Flag("beatVesna2"))
        {
            _dialogue.Say(new[]
            {
                "Vesna: Sable's at the south end, past the rows. After her, the ridge.",
                "Vesna: Don't go up in the dark. The dose-markers on that road aren't decorative, whatever the growers tell you.",
            });
            return;
        }

        // Same again, and it matters more here: this ace is Max(18, average+2),
        // so it climbs with the party and cannot be out-grown. A player who
        // loses and walks back past her was refought on contact, forever.
        if (!_state.SetFlag("vesnaWeftMet"))
        {
            _dialogue.Ask("Vesna: Again? And don't hold anything back this time — it wastes the entry.",
                onYes: VesnaWeftBattle,
                onNo: () => _dialogue.Say("Vesna: Then go and be ready. I'd rather file a real result than a quick one."));
            return;
        }

        _dialogue.Say(new[]
        {
            "Vesna is at the edge of the water-channel with her boots off, which is the least composed you have ever seen her.",
            "Vesna: It runs clean. Three beds of reed and a bank of char, and it comes out clean enough to drink.",
            "Vesna: In the Hollow we boil it twice and it still tastes like the end of the world.",
            "She puts her boots back on. Composure shuts like a door.",
            "Vesna: Sable, before you ask. Which you won't.",
            "Vesna: Forty-one challengers in the Hollow's record and thirty-six of them lost on the fifth turn or later. She doesn't win quickly. She lets a fight get long, and by the time it's long it is already finished.",
            "Vesna: I'm telling you because a result you get while blind isn't a result, it's an accident, and I can't file an accident. That isn't kindness. It's hygiene.",
            "Vesna: Right. You've been doing well. I've had to watch you do well, which is a good deal worse than losing to you.",
            "Vesna: The gloamkit isn't a gloamkit any more. It found whatever it wanted in the dark somewhere past Crossreed and it hasn't looked at me the same way since.",
            "Vesna: Show me the part of you that isn't the moth.",
        }, onDone: VesnaWeftBattle);
    }

    private void VesnaWeftBattle()
    {
        var ace = Math.Max(18, PartyAverageLevel() + 2);
        _world.StartStoryBattle(new WorldScene.StoryBattle
        {
            Foes = new List<Wyldkin>
            {
                Wyldkin.Create("echoling", ace - 3),
                Wyldkin.Create("dustcrow", ace - 2),
                Wyldkin.Create("umbrafang", ace),
            },
            TrainerName = "Vesna",
            Reward = 460,
            OnWin = () => _state.SetFlag("beatVesna2"),
            OnEnd = () => _dialogue.Say(_state.Flag("beatVesna2")
                ? new[]
                {
                    "Vesna: Hm.",
                    "Vesna: Amend: he is better than I am. I've put that down in ink, because I know I won't want it there later.",
                    "Vesna: The echoling hums the same note your moth does. You noticed. Mine is a copy of something, and I've known that since the day I bonded it.",
                    "Vesna: I don't know what to do with you. You don't want the Sigils — you pick them up the way a man picks things up on his way to somewhere else. So what is the somewhere else?",
                    "(You say nothing.)",
                    "Vesna: One day you are going to answer me, and I am going to be furious about how long it took.",
                }
                : new[]
                {
                    "Vesna: There. That's the shape of it.",
                    "Vesna: Mend them and come back. I don't want it like this — it's a bad entry.",
                }),
        });
    }

    /// <summary>
    /// The rival's Act 1 close, between the research fragment and the credits.
    /// Guarded on metVesna: every other Vesna scene can be walked past, and
    /// this one must never be the introduction.
    /// </summary>
    private void VesnaLedger()
    {
        _state.SetFlag("vesnaLedger");
        _dialogue.Say(new[]
        {
            "Boots on glass, behind you. She has been climbing since the light went.",
            "Vesna: I saw it from the switchback. I won't pretend I understood what I was looking at.",
            "She sees the fragment before you can close your hand on it. She doesn't ask. She reads it the way she reads everything — fast, and once.",
            "Vesna: A. Voss.",
            "She opens the book. She doesn't hunt for the page. She already knows the page.",
            "Vesna: Alder Voss. Containment lead, second shift. Page four hundred and six, column one. I have carried that name since I was eleven years old.",
            "Vesna: Column one is the one I keep for the people who did it.",
            "She looks at you for a long time. Long enough that the cold gets into both of you.",
            "Vesna: ...There it is. That's the face. You didn't know.",
            "(You say nothing. There is nothing left in you to say it with.)",
            "Vesna: My book has two columns, Voss. Guilty, and dead. I have never once needed a third.",
            "She shuts it. The sound is very small and it carries a very long way.",
            "Vesna: Find the Deepvault before I do. I mean that as a warning and I mean it as a favour, and I could not tell you which is on top.",
            "She goes back down the ridge without looking round, which is not the same thing as not wanting to.",
        }, onDone: Act1Leave);
    }

    // ===== The Warden's Trial ============================================

    private static readonly (string Name, (string Species, int Level)[] Team)[] Gauntlet =
    {
        ("Trial-Warden Pell", new[] { ("basaltus", 40), ("stormcrest", 41) }),
        ("Trial-Warden Vex", new[] { ("galvanox", 42), ("quagmire", 42), ("duskwarden", 43) }),
        ("Champion Aurelia", new[] { ("verdethorn", 44), ("maelkin", 44), ("infernat", 45), ("mnemoth", 46) }),
    };

    private const int GauntletReward = 2500;

    private void TrialMaster()
    {
        // The quest turn-in takes precedence, so the Trial can be logged.
        if (GameData.Quests.TryGetValue("sq_trial", out var quest)
            && (!_state.Flag("sq_trial_s") || _state.QuestReady(quest)))
        {
            _world.OfferQuestById("sq_trial", "Trial-Master");
            return;
        }

        var beaten = _state.Flag("championBeaten");
        _dialogue.Ask(new[]
        {
            beaten
                ? "Trial-Master: Champion. The Trial stands open if you would test yourself again."
                : "Trial-Master: The Warden's Trial: three challengers, then the Champion of the Weft, and no rest between.",
            "Trial-Master: Your party is healed before it begins. Take up the Trial?",
        },
        onYes: () => { _state.HealParty(); GauntletStage(0); },
        onNo: () => _dialogue.Say("Trial-Master: The Weft keeps your name either way."));
    }

    private void GauntletStage(int index)
    {
        var (name, team) = Gauntlet[index];
        var last = index == Gauntlet.Length - 1;

        // This run's result, not the record of every run. OnEnd used to read
        // the championBeaten flag, which a previous clear leaves set forever —
        // so re-running the Trial and failing the last stage printed "the stray
        // who walked in and won" and announced a 2,500-cinder reward that was
        // never paid. Losing normally wipes the party and OnEnd does not fire
        // at all, which hid it; a battle lost while something is still standing
        // — no PP, empty bag, nobody to switch to — reaches it.
        var wonThisTime = false;

        _world.StartStoryBattle(new WorldScene.StoryBattle
        {
            Foes = team.Select(t => Wyldkin.Create(t.Species, t.Level)).ToList(),
            TrainerName = name,
            Reward = 0,
            IntroText = (index == 0 ? "The Warden's Trial begins! " : "") + name +
                        (last ? ", Champion of the Weft, steps up!" : " steps up!"),
            OnWin = () =>
            {
                wonThisTime = true;
                if (!last) return;
                _state.SetFlag("championBeaten");
                _state.Cinders += GauntletReward;
            },
            OnEnd = () =>
            {
                // A loss ends the run: the Trial is explicitly "no rest between".
                if (wonThisTime && last)
                {
                    _dialogue.Say(new[]
                    {
                        "Champion Aurelia: A true Warden. The Weft will remember the stray who walked in and won.",
                        $"Warden's Trial cleared! Reward: {GauntletReward} cinders. See the Trial-Master to log it.",
                    });
                    return;
                }
                if (!StillStanding)
                {
                    _dialogue.Say("You step back from the Trial. Return to the Trial-Master to try again.");
                    return;
                }
                _dialogue.Ask("The next challenger approaches — no rest. Press on?",
                    onYes: () => GauntletStage(index + 1),
                    onNo: () => _dialogue.Say("You step back from the Trial. Return to the Trial-Master to try again."));
            },
        });
    }

    /// <summary>
    /// Whether the player can continue the Trial. The gauntlet grants no flag
    /// per stage, so having something left standing is the only signal there is.
    /// </summary>
    private bool StillStanding => _state.LiveParty.Any(w => !w.IsFainted);

    private int PartyAverageLevel() =>
        _state.LiveParty.Count == 0
            ? 5
            : (int)Math.Round(_state.LiveParty.Average(w => w.Level));
}
