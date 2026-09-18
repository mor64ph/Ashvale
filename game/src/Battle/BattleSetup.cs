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

    /// <summary>
    /// Two out per side instead of one. <see cref="Foes"/> still lists the whole
    /// opposing team: the first two take the field and the rest are sent in as
    /// those fall, exactly as they queue up in a single battle.
    ///
    /// A double battle degrades rather than refusing: one usable party member
    /// means one against two, and a one-creature opponent means two against one.
    /// </summary>
    public bool IsDouble { get; init; }
}
