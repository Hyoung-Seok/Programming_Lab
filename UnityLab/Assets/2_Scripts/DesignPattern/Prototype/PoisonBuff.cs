using UnityEngine;

public class PoisonBuff : Buff
{
    private readonly float _dmgPerSecond;
    
    public PoisonBuff(string name, float duration, float dmg) : base(name, duration, BuffType.Poison)
    {
        _dmgPerSecond = dmg;
    }

    protected override void OnTick(Unit target, float dt)
    {
        target.TakeDamage(_dmgPerSecond * dt);
    }
}
