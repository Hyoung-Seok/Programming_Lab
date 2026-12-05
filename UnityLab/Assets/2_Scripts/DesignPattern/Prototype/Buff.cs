using UnityEngine;

public abstract class Buff
{
    public string BuffName { get; private set; }
    public BuffType Type { get; private set; }
    public float Duration { get; private set; }
    public float Remaining { get; private set; }
    public virtual float SpeedModifier => 1f;

    protected Buff(string name, float duration, BuffType type)
    {
        BuffName = name;
        Duration = duration;
        Type = type;
    }

    public virtual Buff Clone()
    {
        var proto = (Buff)MemberwiseClone();
        proto.Remaining = Duration;

        return proto;
    }

    public virtual void OnApply(Unit target) {}
    public virtual void Refresh(float duration)
    {
        Remaining = duration;
    }
    public virtual void OnRemove(Unit target) {}
    protected virtual void OnTick(Unit target, float dt) {}

    public bool Tick(Unit target, float dt)
    {
        var time = Mathf.Min(Remaining, dt);
        Remaining -= time;
        OnTick(target, time);
        
        return Remaining <= 0f;
    }
}
