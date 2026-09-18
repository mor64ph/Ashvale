using System.Collections.Generic;

namespace Ashvale.Battle;

/// <summary>Everything a battle needs to know before it starts.</summary>
public sealed class BattleSetup
{
    public List<Wyldkin> Foes { get; init; } = new();

    /// <summary>Wild battles allow bonding and fleeing; trainer battles do not.</summary>
    public bool IsWild { get; init; } = true;

    public string? TrainerName { get; init; }
    public int Reward { get; init; }

    /// <summary>The tutorial battle cannot be lost in a way that strands the player.</summary>
    public bool Tutorial { get; init; }
}
