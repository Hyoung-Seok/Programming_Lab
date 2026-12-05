public class PoisonBuff : Buff
{
    private readonly float _dmgPerSecond;
    
    public PoisonBuff(BuffID buffID, string name, float duration, float dmgPerSecond) : 
        base(buffID, name, duration)
    {
        _dmgPerSecond = dmgPerSecond;
    }

    protected override void OnTick(Unit target, float dt)
    {
        target.TakeDamage(_dmgPerSecond * dt);
    }
}
