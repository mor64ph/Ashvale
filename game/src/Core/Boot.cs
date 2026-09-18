using System.Collections.Generic;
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
    public override void _Ready()
    {
        var problems = RunChecks(this);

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
    /// Every automated check, in order of cost. Returns the problems found so
    /// the caller decides what to do about them — CI exits, a shipped build
    /// prints and quits.
    ///
    /// <paramref name="host"/> is a node already in the tree: DoubleBattleCheck
    /// plays real BattleScene instances and needs somewhere to parent them.
    /// </summary>
    public static List<string> RunChecks(Node host)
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
        problems.AddRange(VerifyAilments());

        // Same silent-asset trap as the audio: a shader that is not in the
        // export is a null material and an ungraded screen, with no error.
        if (!ResourceLoader.Exists(World.Ambience.ShaderPath))
            problems.Add("shader missing: " + World.Ambience.ShaderPath);

        // Proves the C# battle maths reproduces the legacy JS formulas exactly.
        if (!Battle.FormulaCheck.RunAndReport())
            problems.Add("battle formulas diverge from legacy");

        // ...and that the physical/special split, which legacy has no
        // equivalent for, leaves that path alone while actually doing something.
        if (!Battle.SplitCheck.RunAndReport())
            problems.Add("physical/special split problems");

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

        // ...and the same again through the scene itself, which is the only
        // thing that exercises command collection, targeting and the two-a-side
        // field a double battle adds.
        if (!Battle.DoubleBattleCheck.RunAndReport(host))
            problems.Add("double battle problems");

        foreach (var problem in problems) GD.PushError("check failed: " + problem);
        return problems;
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
    /// Every ailment the data can inflict must map to a condition, and each
    /// condition must change something a battle can observe.
    ///
    /// Same shape as VerifyBattleFx, and for the same reason. The data spells
    /// paralysis "paralyze"; both battle loops read it with a switch that
    /// spelled it "paralysis", so all three Spark moves inflicted nothing and
    /// the 25% skip, the speed halving and the log line were all unreachable.
    /// Nothing could catch it: the parity fixture had no ailment cases and the
    /// battle sim only asserts that turns end and HP stays in range.
    /// </summary>
    private static List<string> VerifyAilments()
    {
        var problems = new List<string>();

        foreach (var (id, move) in GameData.Moves)
        {
            if (string.IsNullOrEmpty(move.Ailment)) continue;
            if (move.Inflicts == Battle.Ailment.None)
                problems.Add($"move '{id}' inflicts '{move.Ailment}', which maps to no condition");
            else if (UI.Ui.AilmentVerb(move.Inflicts).Length == 0)
                problems.Add($"move '{id}' inflicts {move.Inflicts}, which has no log line");
        }

        var healthy = Battle.Wyldkin.Create("cindermouse", 40);
        var always = new Battle.FixedRandom(0.99);

        var poisoned = Battle.Wyldkin.Create("cindermouse", 40);
        poisoned.Ailment = Battle.Ailment.Poison;
        var burned = Battle.Wyldkin.Create("cindermouse", 40);
        burned.Ailment = Battle.Ailment.Burn;

        if (Battle.Combat.ResidualDamage(poisoned) <= Battle.Combat.ResidualDamage(burned))
            problems.Add("ailments: poison does not chip harder than burn");
        if (Battle.Combat.ResidualDamage(healthy) != 0)
            problems.Add("ailments: a healthy Wyldkin takes chip damage");

        // A burned attacker's physical hits land at half strength; its special
        // ones do not. A phys move both can use, so the two are comparable.
        var phys = FirstMoveOf(MoveCategory.Phys);
        if (phys is null) problems.Add("ailments: no physical move to test the burn penalty with");
        else if (Battle.Combat.CalcDamageSplit(burned, healthy, phys, new Battle.FixedRandom(0.5)).Damage >=
                 Battle.Combat.CalcDamageSplit(healthy, healthy, phys, new Battle.FixedRandom(0.5)).Damage)
            problems.Add("ailments: burn does not weaken a physical hit");

        var paralysed = Battle.Wyldkin.Create("cindermouse", 40);
        paralysed.Ailment = Battle.Ailment.Paralysis;
        if (Battle.Combat.TurnSpeed(paralysed) >= Battle.Combat.TurnSpeed(healthy))
            problems.Add("ailments: paralysis does not slow its carrier");
        if (Battle.Combat.CanAct(paralysed, new Battle.FixedRandom(0.1)))
            problems.Add("ailments: paralysis never costs a turn");

        var asleep = Battle.Wyldkin.Create("cindermouse", 40);
        asleep.Ailment = Battle.Ailment.Sleep;
        asleep.SleepTurns = 2;
        if (Battle.Combat.CanAct(asleep, always))
            problems.Add("ailments: sleep never costs a turn");

        for (var seed = 0; seed < 32; seed++)
        {
            var sleeper = Battle.Wyldkin.Create("cindermouse", 10);
            Battle.Combat.Inflict(sleeper, Battle.Ailment.Sleep, new Battle.SystemRandom(seed));
            if (sleeper.SleepTurns is >= 2 and <= 3) continue;
            problems.Add($"ailments: sleep ran {sleeper.SleepTurns} turns, legacy inflicts 2-3");
            break;
        }

        // Lull and Toxin carry no `effect`: the ailment is the entire move.
        foreach (var (id, move) in GameData.Moves)
        {
            if (move.Category != MoveCategory.Status || move.Inflicts == Battle.Ailment.None) continue;
            var victim = Battle.Wyldkin.Create("cindermouse", 10);
            Battle.Combat.ApplyStatusEffect(Battle.Wyldkin.Create("bogbloom", 10), victim, move, always);
            if (victim.Ailment != move.Inflicts)
                problems.Add($"ailments: status move '{id}' left its target unaffected");
        }

        if (problems.Count == 0)
            GD.Print("Ailments: every data key maps to a condition that changes a battle");
        return problems;
    }

    private static string? FirstMoveOf(MoveCategory cat)
    {
        foreach (var (id, move) in GameData.Moves)
            if (move.Category == cat && move.Power > 0) return id;
        return null;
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
