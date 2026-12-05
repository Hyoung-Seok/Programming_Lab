public class SlowBuff : Buff
{
    public override float SpeedModifier { get; }

    public SlowBuff(BuffID buffID, string name, float duration, float speedModifier) : 
        base(buffID, name, duration)
    {
        SpeedModifier = speedModifier;
    }
}
