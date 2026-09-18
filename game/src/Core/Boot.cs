using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

namespace Ashvale.Core;

/// <summary>
/// The validation harness: loads the static data tables and runs every
/// automated check the project has, reporting problems and exiting non-zero
/// when headless. CI runs this scene; <c>GameRoot</c> runs the same checks
/// when the shipped binary is passed <c>--self-check</c>.
/// </summary>
public partial class Boot : Node2D
{
    public override async void _Ready()
    {
        var problems = await RunChecksAsync(this);

        // Headless smoke-test path used by CI and tools/godot.sh --headless.
        //
        // DisplayServer.GetName() is the reliable probe. OS.HasFeature("headless")
        // is NOT a Godot 4 feature tag, and OS.GetCmdlineArgs() returns only
        // user args (those after --), so it is empty for `--headless --path X`.
        // Testing either of those leaves the process running forever with no
        // window, which looks exactly like a hang.
        if (DisplayServer.GetName() == "headless")
        {
            GD.Print($"Headless smoke test complete — exit {(problems.Count == 0 ? 0 : 1)}");
            GetTree().Quit(problems.Count == 0 ? 0 : 1);
        }
    }

    /// <summary>
    /// Every check, including the ones that have to watch a scene draw and so
    /// need frames to pass. Both entry points — CI and a shipped build's
    /// <c>--self-check</c> — go through here.
    /// </summary>
    public static async Task<List<string>> RunChecksAsync(Node host)
    {
        var problems = RunChecks();
        problems.AddRange(await VerifyCreatureGlow(host));
        foreach (var problem in problems) GD.PushError("check failed: " + problem);
        return problems;
    }

    /// <summary>
    /// Every automated check that runs without a frame passing, in order of
    /// cost. Returns the problems found so the caller decides what to do about
    /// them — CI exits, a shipped build prints and quits.
    /// </summary>
    public static List<string> RunChecks()
    {
        GD.Print("Ashvale booting...");
        GameData.Load();

        var problems = GameData.Validate();
        GD.Print(problems.Count == 0
            ? "Data validation: OK"
            : $"Data validation: {problems.Count} problem(s)");

        var finals = 0;
        foreach (var _ in GameData.FinalForms()) finals++;
        GD.Print($"Final forms carrying the 64x64 budget: {finals}");

        // Sanity check the evolution graph end to end.
        var line = GameData.EvolutionLine("cindermouse");
        GD.Print("Sample line: " + string.Join(" -> ", line.ConvertAll(s => $"{s.Name}({s.Resolution}px)")));

        var missingActions = VerifyInputMap();
        if (missingActions.Count > 0)
            problems.Add("input map missing: " + string.Join(", ", missingActions));

        var missingAudio = VerifyAudio();
        if (missingAudio.Count > 0)
            problems.Add("audio not importable: " + string.Join(", ", missingAudio));

        problems.AddRange(VerifyBattleFx());

        // Same silent-asset trap as the audio: a shader that is not in the
        // export is a null material and an ungraded screen, with no error.
        if (!ResourceLoader.Exists(World.Ambience.ShaderPath))
            problems.Add("shader missing: " + World.Ambience.ShaderPath);

        // Proves the C# battle maths reproduces the legacy JS formulas exactly.
        if (!Battle.FormulaCheck.RunAndReport())
            problems.Add("battle formulas diverge from legacy");

        // Flood-fills every map: catches content that is referenced correctly
        // but that no player can physically walk to.
        if (!World.WorldCheck.RunAndReport())
            problems.Add("world reachability problems");

        GD.Print($"Maps: {GameData.Maps.Count}, tile kinds: {GameData.TileDefs.Count}");

        // Plays thousands of battles headlessly: proves turns terminate and
        // battle state stays sane across many rounds, which a single-shot
        // formula check cannot show.
        if (!Battle.BattleSim.RunAndReport())
            problems.Add("battle simulation problems");

        return problems;
    }

    private const string CreatureDir = "res://assets/creatures";

    /// <summary>
    /// Per-species emissive maps must exist, import, AND be drawn by
    /// something.
    ///
    /// Asserting they load would prove nothing: they loaded the whole time
    /// nothing read them, which is this project's signature defect and is how
    /// battle.wav, MapData.Ambient and the entire tileset passed every check
    /// while doing nothing. So this runs the two scenes that draw creatures
    /// and counts the glows their light passes actually emit.
    /// </summary>
    private static async Task<List<string>> VerifyCreatureGlow(Node host)
    {
        var problems = new List<string>();

        var lit = new List<string>();
        foreach (var sp in GameData.Species.Values)
            if (ResourceLoader.Exists($"{CreatureDir}/{sp.Id}_emissive.png")) lit.Add(sp.Id);

        // A generated PNG Godot has never imported sits in git looking present
        // while ResourceLoader cannot see it at all (HANDOFF trap 5). Only the
        // source listing exposes that gap, so it is checked where visible.
        foreach (var file in DirAccess.GetFilesAt(CreatureDir))
            if (file.EndsWith("_emissive.png") && !ResourceLoader.Exists($"{CreatureDir}/{file}"))
                problems.Add($"emissive map present but never imported: {file}");

        if (lit.Count == 0)
            problems.Add("no creature emissive maps import; run `python -m tools.sprite.build`");
        else if (lit.Count > GameData.Species.Count / 2)
            problems.Add($"{lit.Count} of {GameData.Species.Count} species glow; "
                         + "lighting everything is the same as lighting nothing");
        if (lit.Count == 0) return problems;

        var before = UI.Ui.GlowsDrawn;

        var state = GameState.NewGame();
        state.AddWyldkin(Battle.Wyldkin.Create(lit[0], 10));
        var battle = new Battle.BattleScene
        {
            State = state,
            Setup = new Battle.BattleSetup { Foes = { Battle.Wyldkin.Create(lit[0], 10) }, IsWild = true },
        };
        host.AddChild(battle);
        await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
        var inBattle = UI.Ui.GlowsDrawn - before;
        Discard(host, battle);
        if (inBattle < 2)
            problems.Add($"battle drew {inBattle} creature glows over two lit combatants");

        // Derived, not a kept pair: the first map carrying a creature
        // set-piece whose species happens to glow.
        foreach (var (mapId, map) in GameData.Maps)
        foreach (var npc in map.Npcs)
        {
            if (npc.Kind is not ("creature" or "wild") || !lit.Contains(npc.SpeciesId ?? "")) continue;

            before = UI.Ui.GlowsDrawn;
            var world = GD.Load<PackedScene>("res://scenes/World.tscn").Instantiate<World.WorldScene>();
            host.AddChild(world);
            world.LoadMap(mapId, npc.X, npc.Y);
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
            await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);
            var inWorld = UI.Ui.GlowsDrawn - before;
            Discard(host, world);

            if (inWorld < 1)
                problems.Add($"{mapId}'s {npc.SpeciesId} set-piece is drawn without its glow");
            if (problems.Count == 0)
                GD.Print($"Creature glow: {lit.Count} species lit, drawn in battle and on {mapId}");
            return problems;
        }

        problems.Add("no map carries a creature set-piece that glows, so the world pass is unproven");
        return problems;
    }

    /// <summary>Unparent before freeing: a queued-free scene still draws for
    /// the rest of the frame, and its glows would be counted against the
    /// scene measured next.</summary>
    private static void Discard(Node host, Node scene)
    {
        host.RemoveChild(scene);
        scene.QueueFree();
    }

    /// <summary>
    /// The battle animation layer must both animate and, crucially, stop
    /// animating when the setting is off.
    ///
    /// This guards a specific defect rather than a hypothetical one: "Battle
    /// animations" shipped as an option that saved, displayed and toggled
    /// itself while nothing in the game ever read it. A settings row that does
    /// nothing is worse than no row at all, and only an assertion that the flag
    /// changes observable output can keep that from silently returning.
    /// </summary>
    private static List<string> VerifyBattleFx()
    {
        const double frame = 1.0 / 60;
        var problems = new List<string>();

        var on = new Battle.BattleFx(towardFoe: 1f);
        on.Bind(20);
        on.Hit(2.0);
        on.Step(frame, hp: 10, maxHp: 20, animate: true);
        if (on.Offset == Vector2.Zero)
            problems.Add("battle fx: a hit moves nothing with animations on");
        if (Mathf.IsEqualApprox(on.ShownHp, 10f))
            problems.Add("battle fx: the meter jumps instead of draining");

        var off = new Battle.BattleFx(towardFoe: 1f);
        off.Bind(20);
        off.Hit(2.0);
        off.Step(frame, hp: 10, maxHp: 20, animate: false);
        if (off.Offset != Vector2.Zero)
            problems.Add("battle fx: still moving with animations off");
        if (!Mathf.IsEqualApprox(off.ShownHp, 10f))
            problems.Add("battle fx: meter still lags with animations off");

        if (problems.Count == 0)
            GD.Print("Battle fx: animates, and honours the animations setting");
        return problems;
    }

    /// <summary>
    /// Every sound the code can ask for must be a resource Godot can load.
    ///
    /// A generated .wav that has never been imported exists happily on disk and
    /// in git while being invisible to ResourceLoader, so the game runs in
    /// silence with nothing failing. That is precisely what happened when the
    /// audio was first generated, and only this check makes it loud.
    /// </summary>
    private static List<string> VerifyAudio()
    {
        string[] effects =
        {
            "cursor", "confirm", "cancel", "open", "hit", "hit_weak", "hit_strong",
            "faint", "capture", "levelup", "encounter", "status", "evolve",
            "heal", "buy", "warp", "deny",
        };
        string[] tracks = { "title", "town", "route", "battle", "trainer", "victory" };

        var missing = new List<string>();
        foreach (var name in effects)
            if (!ResourceLoader.Exists($"res://assets/audio/sfx/{name}.wav")) missing.Add($"sfx/{name}");
        foreach (var name in tracks)
            if (!ResourceLoader.Exists($"res://assets/audio/music/{name}.wav")) missing.Add($"music/{name}");

        if (missing.Count == 0)
            GD.Print($"Audio: {effects.Length} effects + {tracks.Length} tracks importable");
        return missing;
    }

    /// <summary>
    /// The input map is hand-written in project.godot. A malformed entry there
    /// fails silently and leaves the game unplayable, so it is checked on boot.
    /// These action names are also what the on-screen mobile controls drive.
    /// </summary>
    private static List<string> VerifyInputMap()
    {
        string[] required =
        {
            "move_up", "move_down", "move_left", "move_right",
            "confirm", "cancel", "menu", "run",
        };

        var missing = new List<string>();
        foreach (var action in required)
            if (!InputMap.HasAction(action)) missing.Add(action);

        if (missing.Count == 0)
            GD.Print($"Input map: all {required.Length} actions registered");
        return missing;
    }
}
