using UnityEngine;

public abstract class Buff
{
    public string BuffName { get; private set; }
    public BuffID BuffID { get; private set; }
    public float Remaining { get; private set; }
    public virtual float SpeedModifier => 1f;

    private readonly float _duration;

    protected Buff(BuffID buffID, string name, float duration)
    {
        BuffName = name;
        _duration = duration;
        BuffID = buffID;
    }

    public virtual Buff Clone()
    {
        var proto = (Buff)MemberwiseClone();
        proto.Remaining = _duration;

        return proto;
    }

    public virtual void OnApply(Unit target) {}
    public virtual void Refresh() => Remaining = _duration;
    public virtual void OnRemove(Unit target) {}
    protected virtual void OnTick(Unit target, float dt) {}

    public bool TickAndCheckExpired(Unit target, float dt)
    {
        var time = Mathf.Min(Remaining, dt);
        Remaining -= time;
        OnTick(target, time);
        
        return Remaining <= 0f;
    }
}
