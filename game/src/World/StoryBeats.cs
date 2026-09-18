using System;
using System.Collections.Generic;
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

    /// <summary>Every beat name the map data may reference.</summary>
    public static readonly string[] KnownBeats =
    {
        "prologueEnd", "emberreachEnter", "elariGlade", "ceris",
        "coriumSighting", "circleStoneEnter", "havenEnter",
    };

    /// <summary>
    /// Runs a named beat. `firstVisit` is passed through for onEnter hooks.
    /// Unknown names are a data/code mismatch and are reported rather than
    /// silently ignored — a missing beat means a story stall.
    /// </summary>
    public void Run(string beat, bool firstVisit = false)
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
}
