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
        "metDoran", "beatDoran1", "sigil1", "beatDoran2", "sigil2",
        "cerisTalkedOnce", "coriumVisible", "act1done", "championBeaten",
    };

    /// <summary>Every beat name the map data may reference.</summary>
    public static readonly string[] KnownBeats =
    {
        "prologueEnd", "emberreachEnter", "elariGlade", "ceris",
        "coriumSighting", "circleStoneEnter", "havenEnter",
        // Reached from npc.talk rather than a trigger. These were dropped by
        // the porter until portNpcTalk existed, which left all three Act 1
        // progression gates unreachable.
        "maren", "villager", "accuser", "shopkeeper", "doranStone", "tovak",
        "doranHaven", "sable", "trialMaster",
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
            case "maren": Maren(); break;
            case "villager": Villager(arg); break;
            case "accuser": Accuser(); break;
            case "shopkeeper": Shopkeeper(); break;
            case "doranStone": DoranStone(); break;
            case "tovak": Tovak(); break;
            case "doranHaven": DoranHaven(); break;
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
        "Kael: ...No. I never do.",
        "Maren: One day that forest is going to keep you. Come see me at the forge before you wander off — I mean it.",
        "(Arrow keys / WASD to move. Z to talk or confirm. C opens your menu.)",
        "(Talk to the villagers if you like — then find Maren, and follow the pull north to the lake-forest.)",
    });

    private void AccusationScene() => _dialogue.Say(new[]
    {
        "The moment you step back into Emberreach with the strange moth-light drifting at your shoulder, the square goes quiet.",
        "Villager: There. THERE. The Voss boy, and — what IS that thing? Storehouse was ransacked last night and here he comes with a demon on a leash!",
        "Kael: I didn't touch your storehouse. I wasn't even—",
        "Villager: You never are. You're never anywhere, and things go wrong anyway. That's what you are.",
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
        "Kael: You can talk. And I — I know you. Why do I know you?",
        "???: We've done this before. We'll do it again. Call me Elari. I remember things that haven't happened yet.",
        "Elari: I can't explain what I am — not safely, not yet. But I can travel with you. Will you let me?",
        "Kael: ...Yeah. Whatever you are. Yeah.",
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
            "Kael: That's not mercy. That's giving up wearing mercy's face.",
            "Ceris: Maybe. The one who leads us said almost the same thing, once — before the ash took what it took from her. You'd have things to say to each other, I think.",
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
            "Kael: It's beautiful. Why is it so beautiful? It shouldn't be allowed to be beautiful.",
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
            "Kael: ...Dad.",
            "Elari: The Deepvault. That is where this goes next. You know that already, I think.",
            "You could turn back for Emberreach. The forge would still be warm.",
            "Kael: No. South. Whatever he found, I want to see it before the Legion does.",
            "— End of Act 1: \"Roots in Ash\" —",
        }, onDone: () => _world.ShowCredits());
    }

    // ===== BEAT 5 / 7: circle entries ====================================

    private void CircleStoneEnter()
    {
        if (!_state.SetFlag("metDoran")) return;
        _dialogue.Say(new[]
        {
            "A Warden about your age is drilling in the yard, and stops when he sees you.",
            "Doran: New face. You came up the south road, so you're either lost or you want the Sigil.",
            "Doran: Tovak doesn't hand those out. Beat me first and I'll tell him you're worth the hour.",
        });
    }

    private void HavenEnter(bool firstVisit)
    {
        if (!firstVisit) return;
        _dialogue.Say(new[]
        {
            "The Verge opens onto impossible green. Terraced gardens climb the ridge; clean water runs in carved channels; children chase a Puddlepup through the rows.",
            "Elari: It's alive here. I'd almost forgotten the ash ever allowed that.",
        });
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
            "Kael: It feels like it's trying to tell me something. Like I've been there before I was born.",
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
            "Kael: ...Thank you, Maren. For everything.",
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

    private void DoranStone()
    {
        if (_state.Flag("beatDoran1"))
        {
            _dialogue.Say(new[]
            {
                "Doran: Tovak first. Then the road south, then the Weft — that's where the real Wardens gather.",
                "Doran: I'll be there before you. Try to keep up.",
            });
            return;
        }

        _dialogue.Say("Doran: Ready for round two? Come on then.", onDone: () =>
            _world.StartStoryBattle(new WorldScene.StoryBattle
            {
                Foes = new List<Wyldkin> { Wyldkin.Create("cindermouse", 8) },
                TrainerName = "Doran",
                Reward = 120,
                OnWin = () => _state.SetFlag("beatDoran1"),
                OnEnd = () => _dialogue.Say(_state.Flag("beatDoran1")
                    ? "Doran: Hah — fine. You've got something. Go see Tovak; he'll want to test it himself."
                    : "Doran: Patch up and try me again. I can do this all afternoon."),
            }));
    }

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

        _dialogue.Say(new[]
        {
            "Elder Tovak: So. Emberreach's stray, and a spirit that shouldn't exist. The Circle of Stone cares for neither. It cares whether you can stand.",
            "Elder Tovak: The Cinderfall took my sons, my sight in one eye, and the taste of clean water. I am still here. That is the only lesson I have.",
            "Elder Tovak: Show me you can take a blow and rise. Then we will talk about Sigils.",
        }, onDone: () => TovakBattle(rematch: false));
    }

    private void TovakBattle(bool rematch)
    {
        var ace = rematch ? Math.Max(15, PartyAverageLevel() + 1) : 13;
        _world.StartStoryBattle(new WorldScene.StoryBattle
        {
            Foes = new List<Wyldkin>
            {
                Wyldkin.Create("gravelkin", rematch ? ace - 2 : 11),
                Wyldkin.Create("monolith", ace),
            },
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

    private void DoranHaven()
    {
        if (_state.Flag("beatDoran2"))
        {
            _dialogue.Say(new[]
            {
                "Doran: Twice now. I should be furious. Instead I keep wanting to see how far you go.",
                "Doran: Get Sable's Sigil. And whatever's south of here past the gardens — the growers won't say. Be careful, Emberreach.",
            });
            return;
        }

        _dialogue.Say(new[]
        {
            "Doran: Told you I'd beat you here. The Weft's Elder is a different animal from Tovak — she fights like a garden: slow, patient, and suddenly you're strangled in vines.",
            "Doran: But first — I owe myself a rematch, and my team's not the pushover you met at the Circle of Stone. Come on!",
        }, onDone: () => _world.StartStoryBattle(new WorldScene.StoryBattle
        {
            Foes = new List<Wyldkin>
            {
                Wyldkin.Create("cinderhound", 14),
                Wyldkin.Create("emberat", 15),
            },
            TrainerName = "Doran",
            Reward = 320,
            OnWin = () => _state.SetFlag("beatDoran2"),
            OnEnd = () => _dialogue.Say(_state.Flag("beatDoran2")
                ? "Doran: Hah — okay. OKAY. Go see Sable. This isn't over, it's just... not today."
                : "Doran: Patch up and try me again. I can do this all afternoon."),
        }));
    }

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

        _world.StartStoryBattle(new WorldScene.StoryBattle
        {
            Foes = team.Select(t => Wyldkin.Create(t.Species, t.Level)).ToList(),
            TrainerName = name,
            Reward = 0,
            IntroText = (index == 0 ? "The Warden's Trial begins! " : "") + name +
                        (last ? ", Champion of the Weft, steps up!" : " steps up!"),
            OnWin = () =>
            {
                if (!last) return;
                _state.SetFlag("championBeaten");
                _state.Cinders += GauntletReward;
            },
            OnEnd = () =>
            {
                // A loss ends the run: the Trial is explicitly "no rest between".
                if (_state.Flag("championBeaten") && last)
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
