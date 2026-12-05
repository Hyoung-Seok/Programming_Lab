using UnityEngine;

public abstract class Buff
{
    public string BuffName { get; private set; }
    public float Duration { get; private set; }
    public float Remaining { get; private set; }

    protected Buff(string name, float duration)
    {
        BuffName = name;
        Duration = duration;
    }

    public virtual Buff Clone()
    {
        var proto = (Buff)MemberwiseClone();
        proto.Remaining = Duration;

        return proto;
    }

    public virtual void OnApply(Unit target) {}
    public virtual void OnRemove(Unit target) {}
    protected virtual void OnTick(Unit target, float dt) {}

    public bool Tick(Unit target, float dt)
    {
        Remaining -= dt;
        OnTick(target, dt);
        
        return Remaining <= 0f;
    }
}
