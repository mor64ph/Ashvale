using Godot;

namespace Ashvale.Battle;

/// <summary>
/// The drawn state of one combatant: where it sits relative to its home
/// position, how hard it is flashing, how faded it is, and the HP its bar is
/// currently showing.
///
/// None of this is ever read by turn logic. A turn resolves completely in the
/// frame it is confirmed, whatever is still sliding around on screen, so the
/// live game and the headless battle simulation stay on one code path. An
/// animation that gated logic would mean the 1,960-battle sim no longer proves
/// anything about what a player actually runs.
/// </summary>
public sealed class BattleFx
{
    private const float SlideSeconds = 0.30f;
    private const float ShakeSeconds = 0.34f;
    private const float LungeSeconds = 0.24f;
    private const float FlashSeconds = 0.28f;
    private const float FaintSeconds = 0.45f;

    /// <summary>Distance a lunging attacker travels toward its target, in pixels.</summary>
    private const float LungeReach = 9f;

    /// <summary>How far off-screen an entering combatant starts, in pixels.</summary>
    private const float SlideReach = 64f;

    /// <summary>A full bar drains in this long, so a big hit reads as a big drain.</summary>
    private const float BarDrainSeconds = 0.7f;

    /// <summary>+1 for a combatant whose opponent is to its right.</summary>
    private readonly float _towardFoe;

    public BattleFx(float towardFoe) => _towardFoe = towardFoe;

    /// <summary>The HP the bar draws, which trails the real value.</summary>
    public float ShownHp { get; private set; }

    // Each of these runs 1 -> 0 over its own duration, except _faint which
    // runs 0 -> 1 and stays there.
    private float _slide, _shake, _lunge, _flash, _faint;
    private float _shakeAmp;
    private bool _down;

    /// <summary>True once nothing is moving and the bar has caught up.</summary>
    public bool Settled { get; private set; } = true;

    /// <summary>Re-seats the effect on a different creature, with no animation.</summary>
    public void Bind(int hp)
    {
        ShownHp = hp;
        _slide = _shake = _lunge = _flash = _faint = 0f;
        _down = false;
        Settled = true;
    }

    /// <summary>Slides in from off-screen. Used on send-out and on switching.</summary>
    public void Enter() { _slide = 1f; Settled = false; }

    /// <summary>Steps toward the opponent and back, on the frame a move lands.</summary>
    public void Lunge() { _lunge = 1f; Settled = false; }

    /// <summary>
    /// Recoils. <paramref name="effectiveness"/> is the type multiplier, so a
    /// super-effective hit visibly rocks the target harder than a resisted one
    /// — the shake carries the same information as the text, a beat earlier.
    /// </summary>
    public void Hit(double effectiveness)
    {
        _shakeAmp = 2f + 3.2f * (float)Mathf.Clamp(effectiveness, 0.25, 2.0);
        _shake = 1f;
        _flash = 1f;
        Settled = false;
    }

    /// <summary>Sinks and fades out. Idempotent — a creature only faints once.</summary>
    public void Faint()
    {
        if (_down) return;
        _down = true;
        Settled = false;
    }

    public void Step(double delta, int hp, int maxHp, bool animate)
    {
        if (!animate)
        {
            // The toggle has to mean something, so with animations off every
            // effect is already over: no offset, no flash, bar at the true value.
            _slide = _shake = _lunge = _flash = 0f;
            _faint = _down ? 1f : 0f;
            ShownHp = hp;
            Settled = true;
            return;
        }

        var d = (float)delta;
        Fade(ref _slide, d / SlideSeconds);
        Fade(ref _shake, d / ShakeSeconds);
        Fade(ref _lunge, d / LungeSeconds);
        Fade(ref _flash, d / FlashSeconds);

        if (_down) _faint = Mathf.Min(1f, _faint + d / FaintSeconds);

        var rate = Mathf.Max(6f, maxHp / BarDrainSeconds);
        ShownHp = Mathf.MoveToward(ShownHp, hp, rate * d);

        Settled = _slide == 0f && _shake == 0f && _lunge == 0f && _flash == 0f
                  && Mathf.IsEqualApprox(ShownHp, hp) && (!_down || _faint >= 1f);
    }

    private static void Fade(ref float v, float step) => v = Mathf.Max(0f, v - step);

    /// <summary>Where to draw, relative to the combatant's home position.</summary>
    public Vector2 Offset
    {
        get
        {
            // Each term is skipped rather than evaluated to zero: sin(pi) is
            // ~1e-7 in float, not 0, so an unguarded lunge would leave the
            // sprite permanently a hair off its home position.
            var x = 0f;

            // Entry eases out: fast at first, settling gently into place.
            if (_slide > 0f) x += -_towardFoe * SlideReach * _slide * _slide;

            // Lunge is a there-and-back arc, so it peaks mid-effect.
            if (_lunge > 0f) x += _towardFoe * LungeReach * Mathf.Sin(Mathf.Pi * (1f - _lunge));

            // Shake oscillates while decaying, rather than drifting one way.
            if (_shake > 0f) x += Mathf.Sin((1f - _shake) * 46f) * _shakeAmp * _shake;

            return new Vector2(x, _faint * 18f);
        }
    }

    /// <summary>
    /// Multiplied into the sprite when drawing. Components above 1 brighten in
    /// Godot's 2D modulate, which is what makes the hit flash read as a flash
    /// rather than a tint.
    /// </summary>
    public Color Modulate =>
        new(1f + 0.85f * _flash, 1f + 0.25f * _flash, 1f + 0.15f * _flash, 1f - _faint);
}
