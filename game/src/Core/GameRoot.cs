using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Ashvale.Battle;
using Ashvale.UI;
using Ashvale.World;

namespace Ashvale.Core;

/// <summary>
/// Top-level flow: title → overworld ⇄ battle, plus autosave and party wipe.
///
/// The world scene is kept alive and hidden during a battle rather than freed
/// and rebuilt — rebuilding would lose position, facing and visited-map state,
/// and the legacy build's equivalent (reloading the map after every encounter)
/// is why it had to re-derive spawns constantly.
/// </summary>
public partial class GameRoot : Node
{
    private GameState _state = null!;
    private WorldScene? _world;
    private BattleScene? _battle;
    private TitleScreen _title = null!;
    private DialogueBox _dialogue = null!;
    private TouchControls _touch = null!;

    /// <summary>Set while a trainer battle is running, for reward handling.</summary>
    private NpcData? _trainerNpc;

    public override async void _Ready()
    {
        // Release export templates refuse a scene-path override, so the Boot
        // harness cannot be pointed at from outside a shipped build. This flag
        // is the only way to run the checks against the artifact that actually
        // ships, packed data and all. Invoked as: Ashvale.exe -- --self-check
        if (OS.GetCmdlineUserArgs().Contains("--self-check"))
        {
            var problems = await Boot.RunChecksAsync(this);
            GD.Print($"Self-check complete — exit {(problems.Count == 0 ? 0 : 1)}");
            GetTree().Quit(problems.Count == 0 ? 0 : 1);
            return;
        }

        GameData.Load();
        AudioEngine.Ensure(this);
        Settings.Current.ApplyBinds();
        AudioEngine.PlayMusic("title");

        _dialogue = new DialogueBox { Name = "Dialogue" };
        AddChild(_dialogue);

        _touch = new TouchControls { Name = "TouchControls" };
        AddChild(_touch);

        _title = new TitleScreen { Name = "Title" };
        _title.StartNewGame += OnNewGame;
        _title.ContinueGame += OnContinue;
        _title.LoadGame += OnLoadSlot;
        AddChild(_title);

        GD.Print("[root] title");
    }

    // The surface Playthrough drives the whole game through. It starts a real
    // new game and then reads what the player would see, so the harness gets
    // GameRoot's actual wiring — the world/battle handoff, the reward payout
    // and the wipe handling — rather than a second copy of it that could agree
    // with itself while the shipped flow was broken.

    internal void BeginNewGame() => OnNewGame();

    /// <summary>
    /// Enters the world on a supplied save rather than a new one, so the
    /// harness can start from a checkpoint instead of re-playing the prologue
    /// every run. The same door a loaded save comes through — everything after
    /// this point is the shipped flow, and nothing here knows the difference.
    /// </summary>
    internal void BeginFrom(GameState state) => EnterWorld(state);

    internal WorldScene? DrivenWorld => _world;
    internal BattleScene? DrivenBattle => _battle;
    internal GameState DrivenState => _state;
    internal DialogueBox DrivenDialogue => _dialogue;

    // ---- title actions ---------------------------------------------------

    private void OnNewGame() => EnterWorld(GameState.NewGame());

    private void OnContinue()
    {
        var recent = SaveSystem.MostRecent();
        if (recent is null) { OnNewGame(); return; }
        EnterWorld(recent.Value.state);
    }

    private void OnLoadSlot(int slot)
    {
        var loaded = SaveSystem.Load(slot);
        if (loaded is null)
        {
            _dialogue.Say($"Slot {slot} could not be read.");
            return;
        }
        EnterWorld(loaded);
    }

    private void EnterWorld(GameState state)
    {
        _state = state;
        _title.Visible = false;
        AudioEngine.PlayMusic(null);   // the map's own theme starts on load

        _world = new WorldScene { Name = "World", State = _state, Dialogue = _dialogue };
        _world.WildEncounter += OnWildEncounter;
        _world.TrainerBattle += OnTrainerBattle;
        _world.StoryBattleRequested += OnStoryBattle;
        _world.CreditsRequested += OnCredits;
        AddChild(_world);
        MoveChild(_world, 0);   // beneath the UI layers

        GD.Print($"[root] world: {_state.Describe()}");
    }

    // ---- battle ----------------------------------------------------------

    private void OnWildEncounter(string speciesId, int level)
    {
        StartBattle(new BattleSetup
        {
            Foes = new List<Wyldkin> { Wyldkin.Create(speciesId, level) },
            IsWild = true,
            Tutorial = _world?.PendingTutorial ?? false,
        });
    }

    /// <summary>Set while a story-defined battle runs, to carry its follow-ups.</summary>
    private WorldScene.StoryBattle? _storyBattle;

    private void OnStoryBattle()
    {
        if (_world?.PendingStoryBattle is not { } battle) return;
        _world.ClearPendingStoryBattle();
        _storyBattle = battle;

        StartBattle(new BattleSetup
        {
            Foes = battle.Foes,
            IsWild = false,
            IsDouble = battle.Double,
            TrainerName = battle.TrainerName,
            Reward = battle.Reward,
            FoeItems = battle.Items,
        });
    }

    private void OnTrainerBattle(string npcId)
    {
        if (_world is null) return;
        var map = GameData.GetMap(_state.MapId);
        var npc = map.Npcs.FirstOrDefault(n => n.Id == npcId);
        if (npc?.Team is null) { GD.PushWarning($"trainer '{npcId}' has no team"); return; }

        _trainerNpc = npc;

        // `scale` keeps a rematch or a late first visit relevant instead of
        // trivial: the ace gains a level over the party average, the rest lose one.
        var avg = _state.LiveParty.Count > 0
            ? (int)Math.Round(_state.LiveParty.Average(w => w.Level))
            : 5;

        var offset = Settings.Current.DifficultyOffset;
        var foes = npc.Team.Select(t =>
        {
            var lvl = npc.Scale ? Math.Max(t.Level, avg + (t.Boss ? 1 : -1)) : t.Level;
            return Wyldkin.Create(t.SpeciesId, Math.Clamp(lvl + offset, 2, 100));
        }).ToList();

        StartBattle(new BattleSetup
        {
            Foes = foes,
            IsWild = false,
            TrainerName = npc.DisplayName,
            Reward = npc.Reward,
        });
    }

    private void StartBattle(BattleSetup setup)
    {
        if (_battle is not null || _world is null) return;

        // Release held touch input, or the player keeps walking the instant the
        // battle ends.
        _touch.ReleaseAll();

        // battle.wav was generated, committed and checked on boot, and nothing
        // ever played it — every fight ran under the field theme.
        AudioEngine.PlayMusic(setup.IsWild ? "battle" : "trainer");

        _world.ProcessMode = ProcessModeEnum.Disabled;
        _world.Visible = false;

        _battle = new BattleScene
        {
            Name = "Battle",
            State = _state,
            Dialogue = _dialogue,
            Setup = setup,
        };
        _battle.BattleFinished += OnBattleFinished;
        AddChild(_battle);
        MoveChild(_battle, 0);
    }

    private void OnBattleFinished(string outcome)
    {
        // Read before the scene goes: the battle is what knows whether anyone
        // was carrying a Toll Purse when it ended.
        var payout = _battle?.Payout ?? 0;
        if (_battle is not null) { _battle.QueueFree(); _battle = null; }
        _touch.ReleaseAll();

        if (_trainerNpc is { } npc)
        {
            if (outcome == "won")
            {
                if (npc.TrainerFlag is { } flag) _state.SetFlag(flag);
                if (npc.Reward > 0) _state.Cinders += payout;
            }
            _trainerNpc = null;
        }

        if (_world is null) return;
        _world.Visible = true;
        _world.ProcessMode = ProcessModeEnum.Inherit;
        _world.ResumeFromState();

        // A win earns the fanfare, and the field theme comes back when it
        // ends. Losing or fleeing goes straight back, since dwelling on either
        // with a flourish would be an odd thing for the game to do.
        var world = _world;
        if (outcome is "won" or "bonded")
            AudioEngine.PlayFanfare("victory", () => world.PlayMapMusic());
        else
            world.PlayMapMusic();

        // OnWin is what grants the sigils, so it is claimed before the wipe
        // check — a player who wins and then faints to residual damage keeps
        // what they earned. OnEnd only speaks, so it yields to the wipe
        // message rather than being talked over by it.
        if (_storyBattle is { } story)
        {
            _storyBattle = null;
            if (outcome == "won")
            {
                story.OnWin?.Invoke();
                if (story.Reward > 0) _state.Cinders += payout;
            }
            if (!_state.PartyWiped) story.OnEnd?.Invoke();
        }

        // A wipe returns the player to the last settlement, healed — the genre
        // convention, and far kinder than a hard game over on mobile.
        if (_state.PartyWiped)
        {
            _state.HealParty();
            var home = GameData.WorldMap.NearestSettlement(
                _state.MapId, id => _state.Flag(WorldMapData.EnteredFlag(id))) ?? "emberreach";
            var homeName = GameData.Maps.TryGetValue(home, out var m) ? m.Name : home;
            _dialogue.Say(new[]
            {
                "Everything goes white at the edges, and then someone is holding you up.",
                $"You wake in {homeName}. Nobody says anything about it, which is its own kindness.",
            }, onDone: () =>
            {
                _world.LoadMap(home);
                SaveSystem.Autosave(_state);
            });
            return;
        }

        SaveSystem.Autosave(_state);
    }

    private void OnCredits()
    {
        SaveSystem.Autosave(_state);
        _dialogue.Say(new[]
        {
            "ASHVALE — Act 1: \"Roots in Ash\"",
            "Thank you for playing. Act 2 begins at the Deepvault.",
            "(Your progress has been saved.)",
        }, onDone: ReturnToTitle);
    }

    private void ReturnToTitle()
    {
        if (_world is not null) { _world.QueueFree(); _world = null; }
        _title.RefreshSaves();
        _title.Visible = true;
        AudioEngine.PlayMusic("title");
        GD.Print("[root] returned to title");
    }
}
