using Godot;
using Ashvale.Battle;
using Ashvale.World;

namespace Ashvale.Core;

/// <summary>
/// Owns the top-level scene flow: overworld to battle and back.
///
/// The world scene is kept alive and merely hidden during a battle rather than
/// freed and rebuilt. Rebuilding would lose the player's position, facing and
/// story flags, and the legacy build's equivalent bug — reloading the map after
/// every encounter — is why it had to re-derive spawn points constantly.
/// </summary>
public partial class GameRoot : Node
{
    [Export] public string StartMapId { get; set; } = "emberreach";

    private WorldScene _world = null!;
    private BattleScene? _battle;
    private TouchControlsHolder _touch = null!;

    public override void _Ready()
    {
        GameData.Load();

        _world = new WorldScene { Name = "World", StartMapId = StartMapId };
        AddChild(_world);
        _world.WildEncounter += OnWildEncounter;

        _touch = new TouchControlsHolder();
        AddChild(_touch);

        GD.Print("[root] overworld active");
    }

    private void OnWildEncounter(string speciesId, int level)
    {
        if (_battle is not null) return;   // already in a battle

        // Release any held touch direction, or the player keeps walking the
        // instant the battle ends.
        _touch.Controls?.ReleaseAll();

        _world.SetProcessUnhandledInput(false);
        _world.ProcessMode = ProcessModeEnum.Disabled;
        _world.Visible = false;

        _battle = new BattleScene
        {
            Name = "Battle",
            FoeSpeciesId = speciesId,
            FoeLevel = level,
            PlayerSpeciesId = "elari",
            PlayerLevel = 7,
        };
        _battle.BattleFinished += OnBattleFinished;
        AddChild(_battle);

        GD.Print($"[root] battle started vs {speciesId} L{level}");
    }

    private void OnBattleFinished(string outcome)
    {
        GD.Print($"[root] battle finished: {outcome}");

        if (_battle is not null)
        {
            _battle.QueueFree();
            _battle = null;
        }

        _touch.Controls?.ReleaseAll();

        _world.Visible = true;
        _world.ProcessMode = ProcessModeEnum.Inherit;
        _world.SetProcessUnhandledInput(true);
    }

    /// <summary>
    /// Holds a single shared TouchControls instance across scene changes, so the
    /// control layer is not rebuilt (and its held-action state lost) per scene.
    /// </summary>
    private sealed partial class TouchControlsHolder : Node
    {
        public UI.TouchControls? Controls { get; private set; }

        public override void _Ready()
        {
            Controls = new UI.TouchControls { Name = "TouchControls" };
            AddChild(Controls);
        }
    }
}
