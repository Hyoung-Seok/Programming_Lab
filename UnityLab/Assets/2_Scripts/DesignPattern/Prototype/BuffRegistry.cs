using System.Collections.Generic;

public class BuffRegistry
{
    private readonly Dictionary<BuffID, Buff> _buffDict = new Dictionary<BuffID, Buff>();

    public void Register(Buff proto)
    {
        _buffDict.Add(proto.BuffID, proto);
    }

    public bool TryGetBuff(BuffID buffType, out Buff buff)
    {
        return _buffDict.TryGetValue(buffType, out buff);
    }
}
