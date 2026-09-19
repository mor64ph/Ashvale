using System;
using System.Collections.Generic;
using System.Linq;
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
        // Opt-in deep sweep: `tools/godot.sh --headless -- --audit[=N]`. Kept
        // out of the default path on purpose — it plays hundreds of thousands
        // of battles and takes minutes, where this harness has to be cheap
        // enough to run on every change.
        // The one check that plays the game rather than a part of it:
        // `tools/godot.sh --headless -- --play`. Opt-in for the same reason as
        // the audit — it runs thousands of actions and real battles.
        if (OS.GetCmdlineUserArgs().Contains("--play"))
        {
            await Playthrough.Run(this);
            GetTree().Quit(0);
            return;
        }

        if (AuditScale() is { } scale)
        {
            GameData.Load();
            Battle.BattleAudit.Run(this, scale);
            GetTree().Quit(0);
            return;
        }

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
    /// The audit's scale factor when <c>--audit</c> (or <c>--audit=N</c>) was
    /// passed after the <c>--</c>, and null otherwise. Godot puts only the args
    /// following <c>--</c> in GetCmdlineUserArgs, which is the same reason
    /// <c>--self-check</c> is read that way.
    /// </summary>
    private static int? AuditScale()
    {
        foreach (var arg in OS.GetCmdlineUserArgs())
        {
            if (arg == "--audit") return 1;
            if (arg.StartsWith("--audit=") && int.TryParse(arg[8..], out var n) && n > 0) return n;
        }
        return null;
    }

    /// <summary>
    /// Every check, including the ones that have to watch a scene draw and so
    /// need frames to pass. Both entry points — CI and a shipped build's
    /// <c>--self-check</c> — go through here.
    /// </summary>
    public static async Task<List<string>> RunChecksAsync(Node host)
    {
        var problems = RunChecks(host);
        problems.AddRange(await VerifyCreatureGlow(host));
        foreach (var problem in problems) GD.PushError("check failed: " + problem);
        return problems;
    }

    /// <summary>
    /// Every automated check that runs without a frame passing, in order of
    /// cost. Returns the problems found so the caller decides what to do about
    /// them — CI exits, a shipped build prints and quits.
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
        problems.AddRange(VerifySky());
        problems.AddRange(VerifyItems());
        problems.AddRange(VerifyHeld(host));
        problems.AddRange(VerifyRespawn());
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
    /// The clock and the weather must change what is drawn, must leave roofed
    /// maps alone, and must never take the night past readable.
    ///
    /// Same guard as VerifyBattleFx and for the same reason: every part of
    /// this is derived rather than stored, so a wrong signal would light the
    /// whole basin identically again without anything failing.
    /// </summary>
    private static List<string> VerifySky()
    {
        var problems = new List<string>();

        var route = GameData.GetMap("route1");
        var forge = GameData.GetMap("emberreach_forge");

        if (!route.OpenSky) problems.Add("sky: route1 is roofed");
        if (forge.OpenSky) problems.Add("sky: the forge interior is under an open sky");
        if (!GameData.GetMap("emberreach").OpenSky) problems.Add("sky: Emberreach's town square is roofed");
        if (GameData.GetMap("prologue").OpenSky) problems.Add("sky: the prologue's authored dark is on the clock");

        var noon = World.Sky.Read(route, 12 * 3600, 0);
        var midnight = World.Sky.Read(route, 24 * 3600, 0);
        if (midnight.Exposure >= noon.Exposure) problems.Add("sky: midnight is no darker than noon");
        if (midnight.LightBoost <= noon.LightBoost) problems.Add("sky: lamps do not matter more at night");
        if (noon.Phase != World.SkyPhase.Day || midnight.Phase != World.SkyPhase.Night)
            problems.Add("sky: phases do not follow the clock");
        if (World.Sky.Read(forge, 24 * 3600, 0).Exposure < 1f)
            problems.Add("sky: an interior is being darkened by the hour");

        // Night is allowed to be dark and not allowed to be unreadable. Over
        // several seeds, so the floor includes the hours when it is also
        // raining rather than only the clear ones.
        var darkest = 1f;
        for (var seed = 0; seed < 8; seed++)
        for (var minute = 0; minute < 1440; minute++)
            darkest = Mathf.Min(darkest, World.Sky.Read(route, minute * 60, seed).Exposure);
        if (darkest < 0.45f) problems.Add($"sky: night bottoms out at exposure {darkest:F2}, too dark to play");

        // Every weather must be reachable where it belongs, and nowhere else:
        // ash falls on the smelter side of the basin and rain on the coast.
        foreach (var (mapId, wanted) in new[] { ("route1", World.Weather.Ashfall), ("salt_road", World.Weather.Rain) })
        {
            var map = GameData.GetMap(mapId);
            var seen = new HashSet<World.Weather>();
            for (var seed = 0; seed < 256; seed++)
                seen.Add(World.Sky.WeatherAt(map, World.Sky.SpellSeconds / 2, seed));
            if (!seen.Contains(wanted)) problems.Add($"sky: {mapId} never has {wanted}");
            if (!seen.Contains(World.Weather.Clear)) problems.Add($"sky: {mapId} never clears up");
            if (seen.Count > 2) problems.Add($"sky: {mapId} gets weather from the other half of the basin");
        }

        if (problems.Count == 0)
            GD.Print($"Sky: {CountOpenSky()}/{GameData.Maps.Count} maps on the day/night cycle, " +
                     $"night floor exposure {darkest:F2}");
        return problems;
    }

    private static int CountOpenSky()
    {
        var n = 0;
        foreach (var map in GameData.Maps.Values) if (map.OpenSky) n++;
        return n;
    }

    /// <summary>
    /// Items must do something, and be gettable.
    ///
    /// Both halves guard the defect this project keeps hitting rather than a
    /// hypothetical one. The nine TMs sat in the shops for the whole legacy
    /// build with nothing modelling the field they needed, so they cost
    /// Cinders and did nothing; validation could not see it because every
    /// reference in the data was perfectly valid. So: each usable kind is
    /// exercised against a scratch party and must change observable state, and
    /// every item must have at least one source a player can actually reach.
    /// </summary>
    private static List<string> VerifyItems()
    {
        var problems = new List<string>();
        var state = GameState.NewGame();
        state.AddWyldkin(Battle.Wyldkin.Create("cindermouse", 20));
        var subject = state.LiveParty[0];

        void Exercise(string id, System.Action setup, System.Func<bool> changed)
        {
            if (!GameData.Items.ContainsKey(id)) { problems.Add($"item check: no item '{id}'"); return; }
            setup();
            state.GiveItem(id);
            var outcome = GameData.GetItem(id).Kind == "field"
                ? ItemUse.UseField(state, id)
                : ItemUse.UseOn(state, id, subject, 0);
            if (!outcome.Consumed) problems.Add($"item check: '{id}' refused a case it should accept ({outcome.Message})");
            else if (!changed()) problems.Add($"item check: '{id}' was consumed and changed nothing");
        }

        Exercise("grandsalve", () => subject.Hp = 1, () => subject.Hp > 1);
        Exercise("scaldwrap", () => subject.Ailment = Battle.Ailment.Burn,
                 () => subject.Ailment == Battle.Ailment.None);
        Exercise("purgevial", () => subject.Ailment = Battle.Ailment.Sleep,
                 () => subject.Ailment == Battle.Ailment.None);
        Exercise("mendingkit", () => { subject.Hp = 1; subject.Ailment = Battle.Ailment.Poison; },
                 () => subject.Hp == subject.MaxHp && subject.Ailment == Battle.Ailment.None);
        Exercise("revivebrand", () => subject.Hp = 0, () => subject.Hp == subject.MaxHp);
        Exercise("recallvial", () => subject.Moves[0].Pp = 0, () => subject.Moves[0].Pp > 0);
        Exercise("weftbrew", () => subject.Moves.ForEach(m => m.Pp = 0),
                 () => subject.Moves.TrueForAll(m => m.Pp == m.MaxPp));
        Exercise("forgetonic", () => subject.StageAtk = 0, () => subject.StageAtk > 0);
        Exercise("ashveil", () => state.RepelSteps = 0, () => state.RepelSteps > 0);
        Exercise("carrionlure", () => state.LureSteps = 0, () => state.LureSteps > 0);

        // A repel has to actually suppress encounters, and a lure raise them.
        state.RepelSteps = 10;
        state.LureSteps = 0;
        if (state.EncounterRateScale != 0.0) problems.Add("item check: a repel does not suppress encounters");
        state.RepelSteps = 0;
        state.LureSteps = 10;
        if (state.EncounterRateScale <= 1.0) problems.Add("item check: a lure does not raise the encounter rate");
        state.LureSteps = 0;

        // Held items must survive a save round trip, or every one of them is
        // lost the moment the player puts the game down.
        state.GiveItem("emberplate");
        if (!state.HoldItem(subject, "emberplate")) problems.Add("item check: a held item cannot be given");
        state.PrepareForSave();
        state.Rehydrate();
        if (state.LiveParty[0].HeldItemId != "emberplate")
            problems.Add("item check: a held item does not survive save and load");
        if (state.LiveParty[0].HeldEffect != "typeBoost")
            problems.Add("item check: a held item's effect is not readable from the Wyldkin");

        // Reachability: something in the game must be able to hand each item over.
        var sources = new HashSet<string>(GameState.NewGame().Bag.Keys);
        foreach (var shop in GameData.Shops.Values) sources.UnionWith(shop.Stock);
        foreach (var q in GameData.Quests.Values)
            if (q.Reward?.Item is { } reward) sources.Add(reward);
        foreach (var map in GameData.Maps.Values)
            foreach (var npc in map.Npcs)
            {
                if (npc.Give is not { } give) continue;

                // Every payload has to be one the world can actually hand over.
                // This loop used to collect the shapes it recognised and ignore
                // the rest, so four caches paying {cinders:N} were invisible to
                // it — they threw at the point of delivery, were swallowed into
                // a warning, and still burned their once-flag. A check that only
                // looks at the cases that work cannot see the ones that do not.
                if (give.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    var id = give.GetString()!;
                    if (GameData.Items.ContainsKey(id)) sources.Add(id);
                    else problems.Add($"npc '{npc.Id}' gives unknown item '{id}'");
                }
                else if (give.ValueKind == System.Text.Json.JsonValueKind.Object
                         && give.TryGetProperty("cinders", out var coin))
                {
                    if (!coin.TryGetInt32(out var amount) || amount <= 0)
                        problems.Add($"npc '{npc.Id}' gives a cinder payload that is not a positive number");
                }
                else if (give.ValueKind == System.Text.Json.JsonValueKind.Object
                         && give.TryGetProperty("item", out var itemId)
                         && itemId.GetString() is { } id)
                {
                    if (GameData.Items.ContainsKey(id)) sources.Add(id);
                    else problems.Add($"npc '{npc.Id}' gives unknown item '{id}'");
                }
                else
                {
                    problems.Add($"npc '{npc.Id}' has a give payload nothing can deliver: {give}");
                }
            }

        foreach (var id in GameData.Items.Keys)
            if (!sources.Contains(id))
                problems.Add($"item '{id}' has no source: no shop, quest, NPC or starting kit gives it");

        if (problems.Count == 0)
            GD.Print($"Items: {GameData.Items.Count} defined, all obtainable, every kind does something");
        return problems;
    }

    /// <summary>
    /// Every held effect has to change something a battle can observe.
    ///
    /// All seventeen held items shipped buyable, equippable, save-persisted and
    /// completely inert: the data was right, the give/take UI worked, and no
    /// line in the battle layer ever read <c>HeldEffect</c>. That is the same
    /// silent failure as the nine TMs and the six dead bag items, and the only
    /// thing that catches it is a check per effect that fails when the hook is
    /// deleted — not one that proves the item exists.
    ///
    /// One assertion per name in <see cref="ItemRules.HeldEffects"/>, and the
    /// coverage of that set is itself asserted, so a tenth effect cannot be
    /// added without being wired up.
    /// </summary>
    private static List<string> VerifyHeld(Node host)
    {
        var problems = new List<string>();
        var covered = new HashSet<string>();
        var half = new Battle.FixedRandom(0.5);

        Battle.Wyldkin Hold(string speciesId, int level, string? itemId)
        {
            var w = Battle.Wyldkin.Create(speciesId, level);
            if (itemId is not null && !GameData.Items.ContainsKey(itemId))
                problems.Add($"held: no item '{itemId}'");
            else if (itemId is not null && GameData.GetItem(itemId).Held is null)
                problems.Add($"held: '{itemId}' is not a held item");
            w.HeldItemId = itemId;
            return w;
        }

        void Check(string effect, bool ok, string complaint)
        {
            covered.Add(effect);
            if (!ok) problems.Add($"held: {complaint}");
        }

        // A heavy hitter against something frail, and its hardest move: these
        // multipliers are applied to an integer, so a 1.2x plate on a 3-damage
        // poke floors straight back to 3 and proves nothing either way.
        var bare = Hold("monolith", 40, null);
        var damaging = bare.Moves.Where(m => m.Def.Power > 0).OrderByDescending(m => m.Def.Power).FirstOrDefault();
        if (damaging is null) problems.Add("held: the typeBoost case has no damaging move to test with");
        else
        {
            var plate = GameData.Items
                .FirstOrDefault(kv => kv.Value.Held == "typeBoost" && kv.Value.HeldType == damaging.Def.Type).Key;
            if (plate is null)
                problems.Add($"held: no plate boosts {damaging.Def.Type}, so nine of them cover eight types");
            else
            {
                var victim = Battle.Wyldkin.Create("cindermouse", 5);
                var plain = Battle.Combat.CalcDamageSplit(bare, victim, damaging.MoveId, half).Damage;
                var boosted = Battle.Combat.CalcDamageSplit(
                    Hold("monolith", 40, plate), victim, damaging.MoveId, half).Damage;
                Check("typeBoost", boosted > plain,
                      $"{plate} left {damaging.Def.Name} at {plain} damage");

                // guard rides the same comparison from the other side.
                var braced = Battle.Combat.CalcDamageSplit(
                    bare, Hold("cindermouse", 5, "rebarbrace"), damaging.MoveId, half).Damage;
                Check("guard", braced < plain, $"rebarbrace did not reduce {plain} damage");

                // critUp: a roll between the base rate and the boosted one
                // crits only for the holder, which no amount of correct data
                // can fake.
                var edge = new Battle.FixedRandom((Battle.Combat.CritChance + 0.1825) / 2.0);
                Check("critUp",
                      !Battle.Combat.CalcDamageSplit(bare, victim, damaging.MoveId, edge).Crit
                      && Battle.Combat.CalcDamageSplit(
                             Hold("monolith", 40, "honedslag"), victim, damaging.MoveId, edge).Crit,
                      "honedslag did not raise the critical rate");
            }
        }

        Check("speed",
              Battle.Combat.TurnSpeed(Hold("monolith", 40, "swiftgreave"))
              > Battle.Combat.TurnSpeed(bare),
              "swiftgreave did not raise turn speed");

        var warded = Hold("basaltus", 20, "wardknot");
        Check("ailmentWard",
              !Battle.Combat.Inflict(warded, Battle.Ailment.Burn, half)
              && warded.Ailment == Battle.Ailment.None,
              "wardknot let a burn through");

        var enduring = Hold("basaltus", 20, "stubbornbone");
        var dealt = Battle.Held.Endure(enduring, enduring.Hp + 50, out var stood);
        Check("endure",
              stood && dealt == enduring.Hp - 1 && enduring.HeldItemId is null,
              "stubbornbone did not hold a lethal hit at 1 HP, or was not spent");

        var pinched = Hold("basaltus", 20, "lastcinder");
        pinched.Hp = Math.Max(1, pinched.MaxHp / 5);
        var before = pinched.Hp;
        Check("pinchHeal",
              Battle.Held.PinchHeal(pinched) > 0 && pinched.Hp > before && pinched.HeldItemId is null,
              "lastcinder did not heal a badly hurt holder, or was not spent");

        // xpBoost and cinderBoost are pure call sites: the helper returning the
        // right number proves nothing at all if the battle never asks it. Both
        // are read out of a real won battle instead.
        problems.AddRange(HeldPayout(host, covered));

        foreach (var effect in ItemRules.HeldEffects)
            if (!covered.Contains(effect))
                problems.Add($"held effect '{effect}' is declared but nothing checks that it does anything");

        if (problems.Count == 0)
            GD.Print($"Held items: {GameData.Items.Values.Count(i => i.Held is not null)} carried, " +
                     $"all {ItemRules.HeldEffects.Count} effects change a battle");
        return problems;
    }

    /// <summary>
    /// Wins the same trainer battle twice, once with the charm and once
    /// without, and compares what the party walked away with.
    /// </summary>
    private static List<string> HeldPayout(Node host, HashSet<string> covered)
    {
        var problems = new List<string>();
        covered.Add("xpBoost");
        covered.Add("cinderBoost");

        (int Xp, int Cinders) Fight(string? charm)
        {
            var state = GameState.NewGame();
            var lead = Battle.Wyldkin.Create("monolith", 40);
            lead.HeldItemId = charm;
            state.AddWyldkin(lead);

            var scene = new Battle.BattleScene
            {
                State = state,
                Rng = new Battle.SystemRandom(7),
                Setup = new Battle.BattleSetup
                {
                    Foes = { Battle.Wyldkin.Create("cindermouse", 12) },
                    IsWild = false, TrainerName = "Paymaster", Reward = 100,
                },
            };
            host.AddChild(scene);
            try
            {
                var pressed = 0;
                while (scene.CurrentPhase != Battle.BattleScene.Phase.Over && pressed++ < 400)
                    scene.OnConfirm();
                if (scene.Outcome != "won") problems.Add($"held: the payout battle ended '{scene.Outcome}'");
                return (lead.XpSnapshot, scene.Payout);
            }
            finally
            {
                host.RemoveChild(scene);
                scene.QueueFree();
            }
        }

        var plain = Fight(null);
        if (Fight("kinbrand").Xp <= plain.Xp)
            problems.Add("held: kinbrand (xpBoost) paid no more XP than carrying nothing");
        if (Fight("tollpurse").Cinders <= plain.Cinders)
            problems.Add("held: tollpurse (cinderBoost) paid no more cinders than carrying nothing");
        return problems;
    }

    /// <summary>
    /// A wipe is meant to return the player to the last settlement. It spent
    /// the whole rewrite hardcoded to Emberreach under a comment saying exactly
    /// that, which is the sort of claim only an assertion keeps honest.
    /// </summary>
    private static List<string> VerifyRespawn()
    {
        var problems = new List<string>();
        var wm = GameData.WorldMap;
        var visited = new HashSet<string> { "emberreach", "circle_stone", "tidereach" };

        var onRoad = wm.NearestSettlement("salt_road", visited.Contains);
        if (onRoad != "tidereach")
            problems.Add($"respawn: fainting on the salt road lands in '{onRoad}', not Tidereach");

        // A wild node has no settlement of its own, so the walk has to leave it.
        var inWild = wm.NearestSettlement("corium_ridge", visited.Contains);
        if (inWild != "circle_stone")
            problems.Add($"respawn: fainting on the Corium ridge lands in '{inWild}'");

        if (wm.NearestSettlement("prologue", _ => false) is { } invented)
            problems.Add($"respawn: nothing visited, yet the walk produced '{invented}'");

        if (problems.Count == 0)
            GD.Print("Respawn: walks the roads to the nearest settlement entered");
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
    /// Every sound the code can ask for must be a resource Godot can load —
    /// and something must actually ask for it.
    ///
    /// A generated .wav that has never been imported exists happily on disk and
    /// in git while being invisible to ResourceLoader, so the game runs in
    /// silence with nothing failing. That is precisely what happened when the
    /// audio was first generated, and only this check makes it loud.
    ///
    /// Loadable was never enough, though: battle.wav and buy.wav were both
    /// generated, committed and asserted here while no code path played
    /// either, so fights ran under the field theme and shops were silent. The
    /// caller scan below closes that gap.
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

        missing.AddRange(UncalledAudio(effects, tracks));

        if (missing.Count == 0)
            GD.Print($"Audio: {effects.Length} effects + {tracks.Length} tracks importable, all called");
        return missing;
    }

    /// <summary>
    /// Any sound whose name appears in no source file under res://src.
    ///
    /// A literal scan rather than a call-graph: names are handed to
    /// AudioEngine through ternaries and locals as often as inline, so
    /// matching on Play("x") alone would report half the library as dead. The
    /// cost is that a name which happens to mean something else in the source
    /// reads as called — "status" is also a move category — so this catches
    /// an asset nobody named, not every asset nobody plays.
    ///
    /// Source is not packed into an exported build, so this is skipped there
    /// rather than failing --self-check.
    /// </summary>
    private static List<string> UncalledAudio(string[] effects, string[] tracks)
    {
        if (!DirAccess.DirExistsAbsolute("res://src")) return new List<string>();

        var source = new System.Text.StringBuilder();
        void Walk(string dir)
        {
            foreach (var file in DirAccess.GetFilesAt(dir))
                if (file.EndsWith(".cs") && file != "Boot.cs")   // this file lists every name
                    source.Append(FileAccess.GetFileAsString($"{dir}/{file}"));
            foreach (var sub in DirAccess.GetDirectoriesAt(dir)) Walk($"{dir}/{sub}");
        }
        Walk("res://src");

        var text = source.ToString();
        var uncalled = new List<string>();
        foreach (var name in effects)
            if (!text.Contains($"\"{name}\"")) uncalled.Add($"sfx/{name} is never played by anything");
        foreach (var name in tracks)
            if (!text.Contains($"\"{name}\"")) uncalled.Add($"music/{name} is never played by anything");
        return uncalled;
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
