using UnityEngine;

public class SlowBuff : Buff
{
    public override float SpeedModifier { get; }

    public SlowBuff(string name, float duration, float speedRatio) : base(name, duration, BuffType.Slow)
    {
        SpeedModifier = speedRatio;
    }
}
