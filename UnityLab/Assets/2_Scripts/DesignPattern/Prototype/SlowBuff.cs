using UnityEngine;

public class SlowBuff : Buff
{
    private readonly float _speedRatio;
    
    public SlowBuff(string name, float duration, float speedRatio) : base(name, duration, BuffType.Slow)
    {
        _speedRatio = speedRatio;
    }

    public override void OnApply(Unit target) => target.SpeedMultiplier *= _speedRatio;
    public override void OnRemove(Unit target) => target.SpeedMultiplier /= _speedRatio;
    
}
