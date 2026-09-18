using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Godot;
using Ashvale.Battle;

namespace Ashvale.Core;

/// <summary>Serialisable form of a live Wyldkin.</summary>
public sealed class WyldkinSave
{
    [JsonPropertyName("species")] public string SpeciesId { get; set; } = "";
    [JsonPropertyName("level")] public int Level { get; set; } = 1;
    [JsonPropertyName("xp")] public int Xp { get; set; }
    [JsonPropertyName("hp")] public int Hp { get; set; }
    [JsonPropertyName("nickname")] public string? Nickname { get; set; }
    [JsonPropertyName("ailment")] public int Ailment { get; set; }
    [JsonPropertyName("held")] public string? HeldItemId { get; set; }
    [JsonPropertyName("moves")] public List<MoveSave> Moves { get; set; } = new();
}

public sealed class MoveSave
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("pp")] public int Pp { get; set; }
}

/// <summary>
/// The whole mutable game. One object, so a save is a single serialise and a
/// load cannot leave half the world on the old file — the legacy build spread
/// state across several globals and had to hand-roll each one into its save.
/// </summary>
public sealed class GameState
{
    public const int PartySize = 6;

    [JsonPropertyName("version")] public int Version { get; set; } = 1;
    [JsonPropertyName("mapId")] public string MapId { get; set; } = "prologue";
    [JsonPropertyName("x")] public int X { get; set; } = 1;
    [JsonPropertyName("y")] public int Y { get; set; } = 1;
    [JsonPropertyName("facing")] public string Facing { get; set; } = "down";

    [JsonPropertyName("cinders")] public int Cinders { get; set; } = 120;
    [JsonPropertyName("playtimeSeconds")] public double PlaytimeSeconds { get; set; }
    [JsonPropertyName("savedAtUnix")] public long SavedAtUnix { get; set; }

    /// <summary>
    /// In-game seconds since the story began, never wrapped: the time of day
    /// is this modulo a day and the weather spell is this divided by one. A
    /// save written before the clock existed loads at 08:00 rather than at
    /// midnight, which is what the default here is for.
    /// </summary>
    [JsonPropertyName("clockSeconds")] public double ClockSeconds { get; set; } = 8 * 3600;

    /// <summary>Shifts the weather schedule, so two playthroughs do not get
    /// the same rain at the same minute.</summary>
    [JsonPropertyName("weatherSeed")] public int WeatherSeed { get; set; }

    /// <summary>Steps left of a repel / lure field item. Only one runs at a time.</summary>
    [JsonPropertyName("repelSteps")] public int RepelSteps { get; set; }
    [JsonPropertyName("lureSteps")] public int LureSteps { get; set; }

    /// <summary>Where an escape item returns to: the last place the party rested.</summary>
    [JsonPropertyName("havenMap")] public string? HavenMapId { get; set; }
    [JsonPropertyName("havenX")] public int HavenX { get; set; }
    [JsonPropertyName("havenY")] public int HavenY { get; set; }

    [JsonPropertyName("flags")] public HashSet<string> Flags { get; set; } = new();
    [JsonPropertyName("party")] public List<WyldkinSave> Party { get; set; } = new();
    [JsonPropertyName("reserve")] public List<WyldkinSave> Reserve { get; set; } = new();
    [JsonPropertyName("bag")] public Dictionary<string, int> Bag { get; set; } = new();

    /// <summary>Species seen in the wild.</summary>
    [JsonPropertyName("seen")] public HashSet<string> Seen { get; set; } = new();

    /// <summary>Species successfully bonded.</summary>
    [JsonPropertyName("bonded")] public HashSet<string> Bonded { get; set; } = new();

    [JsonPropertyName("questsStarted")] public HashSet<string> QuestsStarted { get; set; } = new();
    [JsonPropertyName("questsTurnedIn")] public HashSet<string> QuestsTurnedIn { get; set; } = new();

    // ---- live (non-serialised) -----------------------------------------

    [JsonIgnore] private readonly List<Wyldkin> _liveParty = new();
    [JsonIgnore] public IReadOnlyList<Wyldkin> LiveParty => _liveParty;

    // ---- flags ----------------------------------------------------------

    public bool Flag(string name) => Flags.Contains(name);

    /// <summary>Sets a flag. Returns true if it was newly set.</summary>
    public bool SetFlag(string name) => Flags.Add(name);

    // ---- party ----------------------------------------------------------

    public Wyldkin? Lead => _liveParty.FirstOrDefault(w => !w.IsFainted) ?? _liveParty.FirstOrDefault();

    public bool PartyWiped => _liveParty.Count > 0 && _liveParty.All(w => w.IsFainted);

    /// <summary>Adds to the party, or the reserve when the party is full.</summary>
    public string AddWyldkin(Wyldkin w)
    {
        Bonded.Add(w.SpeciesId);
        Seen.Add(w.SpeciesId);
        if (_liveParty.Count < PartySize)
        {
            _liveParty.Add(w);
            return "party";
        }
        Reserve.Add(Capture(w));
        return "reserve";
    }

    public void HealParty()
    {
        foreach (var w in _liveParty) w.HealFull();
    }

    // ---- party <-> reserve ----------------------------------------------
    //
    // Captures past a full party went to Reserve, which was serialised but had
    // no way back out: those Wyldkin were saved forever and unreachable. These
    // are the operations the box screen needs.

    public int ReserveCount => Reserve.Count;

    public Wyldkin ReserveAt(int index) => Restore(Reserve[index]);

    /// <summary>Moves a reserve entry into the party. False when the party is full.</summary>
    public bool Withdraw(int reserveIndex)
    {
        if (_liveParty.Count >= PartySize) return false;
        if (reserveIndex < 0 || reserveIndex >= Reserve.Count) return false;
        _liveParty.Add(Restore(Reserve[reserveIndex]));
        Reserve.RemoveAt(reserveIndex);
        return true;
    }

    /// <summary>
    /// Moves a party member to the reserve. Refuses to empty the party, which
    /// would leave the player unable to battle and unable to get anything back.
    /// </summary>
    public bool Deposit(int partyIndex)
    {
        if (_liveParty.Count <= 1) return false;
        if (partyIndex < 0 || partyIndex >= _liveParty.Count) return false;
        Reserve.Add(Capture(_liveParty[partyIndex]));
        _liveParty.RemoveAt(partyIndex);
        return true;
    }

    public void SwapParty(int a, int b)
    {
        if (a == b) return;
        if (a < 0 || b < 0 || a >= _liveParty.Count || b >= _liveParty.Count) return;
        (_liveParty[a], _liveParty[b]) = (_liveParty[b], _liveParty[a]);
    }

    /// <summary>
    /// Evolves a Wyldkin in place and records the new form. In place rather
    /// than by replacement so references held mid-battle stay valid.
    /// </summary>
    public void Evolve(Wyldkin w, string intoSpeciesId)
    {
        w.EvolveInto(intoSpeciesId);
        Seen.Add(intoSpeciesId);
        Bonded.Add(intoSpeciesId);
    }

    public void GiveItem(string itemId, int count = 1)
    {
        if (count <= 0) return;
        Bag[itemId] = Bag.GetValueOrDefault(itemId) + count;
    }

    /// <summary>Consumes one of an item. False when none held.</summary>
    public bool TakeItem(string itemId)
    {
        if (Bag.GetValueOrDefault(itemId) <= 0) return false;
        Bag[itemId]--;
        if (Bag[itemId] <= 0) Bag.Remove(itemId);
        return true;
    }

    public int ItemCount(string itemId) => Bag.GetValueOrDefault(itemId);

    // ---- held items -----------------------------------------------------

    /// <summary>
    /// Moves an item from the bag onto a Wyldkin. Anything it was already
    /// holding goes back to the bag rather than being destroyed.
    /// </summary>
    public bool HoldItem(Wyldkin w, string itemId)
    {
        if (!GameData.Items.TryGetValue(itemId, out var def) || !def.IsHeld) return false;
        if (!TakeItem(itemId)) return false;
        if (w.HeldItemId is { } previous) GiveItem(previous);
        w.HeldItemId = itemId;
        return true;
    }

    /// <summary>Returns a Wyldkin's held item to the bag. False when it holds nothing.</summary>
    public bool TakeHeldItem(Wyldkin w)
    {
        if (w.HeldItemId is not { } id) return false;
        w.HeldItemId = null;
        GiveItem(id);
        return true;
    }

    // ---- field items ----------------------------------------------------

    /// <summary>Remembers where the party last rested, for escape items.</summary>
    public void SetHaven(string mapId, int x, int y)
    {
        HavenMapId = mapId;
        HavenX = x;
        HavenY = y;
    }

    /// <summary>Moves the player to their haven. False when none is known yet.</summary>
    public bool TravelToHaven()
    {
        if (HavenMapId is not { } map || !GameData.Maps.ContainsKey(map)) return false;
        MapId = map;
        X = HavenX;
        Y = HavenY;
        RepelSteps = 0;
        LureSteps = 0;
        return true;
    }

    /// <summary>Counts a step down against whichever field effect is running.</summary>
    public void StepFieldEffects()
    {
        if (RepelSteps > 0) RepelSteps--;
        if (LureSteps > 0) LureSteps--;
    }

    /// <summary>Multiplier on the map's encounter rate. 0 suppresses encounters.</summary>
    public double EncounterRateScale => RepelSteps > 0 ? 0.0 : LureSteps > 0 ? 2.5 : 1.0;

    // ---- quests ---------------------------------------------------------

    /// <summary>Whether a quest step's declarative condition is satisfied.</summary>
    public bool ConditionMet(QuestCondition c) => c.Kind switch
    {
        "flag" => c.Flag is not null && Flag(c.Flag),
        "caughtAnyOf" => c.SpeciesIds?.Any(Bonded.Contains) ?? false,
        "caughtAnyOfType" => c.Type is not null && Bonded.Any(id =>
            GameData.Species.TryGetValue(id, out var sp) && sp.Types.Contains(c.Type)),
        "caughtTypeVariety" => Bonded
            .Where(GameData.Species.ContainsKey)
            .SelectMany(id => GameData.Species[id].Types)
            .Distinct().Count() >= c.Count,
        _ => false,
    };

    /// <summary>A quest is ready to turn in: started, all steps met, not yet claimed.</summary>
    public bool QuestReady(Quest q)
    {
        if (q.IsMain) return false;
        if (q.StartFlag is not null && !Flag(q.StartFlag)) return false;
        if (QuestsTurnedIn.Contains(q.Id)) return false;
        return q.Steps.All(s => ConditionMet(s.Condition));
    }

    // ---- serialisation --------------------------------------------------

    private static WyldkinSave Capture(Wyldkin w) => new()
    {
        SpeciesId = w.SpeciesId,
        Level = w.Level,
        Xp = w.XpSnapshot,
        Hp = w.Hp,
        Nickname = w.Nickname,
        Ailment = (int)w.Ailment,
        HeldItemId = w.HeldItemId,
        Moves = w.Moves.Select(m => new MoveSave { Id = m.MoveId, Pp = m.Pp }).ToList(),
    };

    private static Wyldkin Restore(WyldkinSave s)
    {
        var w = Wyldkin.Create(s.SpeciesId, s.Level);

        // A save naming an item the tables no longer define would throw on the
        // first lookup, so drop it here rather than at the point of use.
        var held = s.HeldItemId is { } id && GameData.Items.ContainsKey(id) ? id : null;
        w.RestoreProgress(s.Xp, s.Hp, (Ailment)s.Ailment, s.Nickname, held);
        foreach (var m in s.Moves)
        {
            var slot = w.Moves.Find(x => x.MoveId == m.Id);
            if (slot is not null) slot.Pp = Math.Clamp(m.Pp, 0, slot.MaxPp);
        }
        return w;
    }

    /// <summary>Folds the live party into the serialisable list before saving.</summary>
    public void PrepareForSave()
    {
        Party = _liveParty.Select(Capture).ToList();
        SavedAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    /// <summary>Rebuilds live objects after loading. Must be called once.</summary>
    public void Rehydrate()
    {
        _liveParty.Clear();
        foreach (var s in Party)
        {
            if (!GameData.Species.ContainsKey(s.SpeciesId))
            {
                GD.PushWarning($"save references unknown species '{s.SpeciesId}'; dropped");
                continue;
            }
            _liveParty.Add(Restore(s));
        }
    }

    /// <summary>A fresh game, with Act 1's starting kit.</summary>
    public static GameState NewGame()
    {
        var st = new GameState
        {
            MapId = "prologue",
            Cinders = 120,
            WeatherSeed = Random.Shared.Next(),
        };
        var spawn = GameData.Maps.TryGetValue("prologue", out var m) ? m.Spawn : null;
        st.X = spawn?.X ?? 7;
        st.Y = spawn?.Y ?? 8;
        st.Facing = spawn?.Facing ?? "up";
        st.GiveItem("salve", 3);
        st.GiveItem("bondorb", 5);
        return st;
    }

    public string Describe()
    {
        var span = TimeSpan.FromSeconds(PlaytimeSeconds);
        var name = GameData.Maps.TryGetValue(MapId, out var m) ? m.Name : MapId;
        var lead = Party.Count > 0 ? $"{GameData.GetSpecies(Party[0].SpeciesId).Name} Lv{Party[0].Level}" : "no party";
        return $"{name}  ·  {lead}  ·  {Bonded.Count}/100 bonded  ·  {span:hh\\:mm}";
    }
}
