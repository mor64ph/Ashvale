using Godot;

namespace Ashvale.Core;

/// <summary>
/// Entry point. Loads the static data tables, reports validation, then hands
/// off to the title scene. Kept deliberately thin — see design docs for the
/// wider architecture.
/// </summary>
public partial class Boot : Node2D
{
    public override void _Ready()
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

        VerifyInputMap();

        // Proves the C# battle maths reproduces the legacy JS formulas exactly.
        var formulasOk = Battle.FormulaCheck.RunAndReport();
        if (!formulasOk) problems.Add("battle formulas diverge from legacy");

        // Flood-fills every map: catches content that is referenced correctly
        // but that no player can physically walk to.
        var worldOk = World.WorldCheck.RunAndReport();
        if (!worldOk) problems.Add("world reachability problems");

        GD.Print($"Maps: {GameData.Maps.Count}, tile kinds: {GameData.TileDefs.Count}");

        // Plays thousands of battles headlessly: proves turns terminate and
        // battle state stays sane across many rounds, which a single-shot
        // formula check cannot show.
        var simOk = Battle.BattleSim.RunAndReport();
        if (!simOk) problems.Add("battle simulation problems");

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
    /// The input map is hand-written in project.godot. A malformed entry there
    /// fails silently and leaves the game unplayable, so it is checked on boot.
    /// These action names are also what the on-screen mobile controls drive.
    /// </summary>
    private static void VerifyInputMap()
    {
        string[] required =
        {
            "move_up", "move_down", "move_left", "move_right",
            "confirm", "cancel", "menu", "run",
        };

        var missing = new System.Collections.Generic.List<string>();
        foreach (var action in required)
            if (!InputMap.HasAction(action)) missing.Add(action);

        if (missing.Count > 0)
            GD.PushError("Input map missing action(s): " + string.Join(", ", missing));
        else
            GD.Print($"Input map: all {required.Length} actions registered");
    }
}
