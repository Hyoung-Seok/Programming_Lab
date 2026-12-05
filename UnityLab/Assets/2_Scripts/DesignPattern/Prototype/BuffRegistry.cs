using System.Collections.Generic;

public class BuffRegistry
{
    private readonly Dictionary<BuffType, Buff> _buffDict = new Dictionary<BuffType, Buff>();

    public void Register(Buff proto)
    {
        _buffDict.Add(proto.Type, proto);
    }

    public bool TryGetBuff(BuffType buffType, out Buff buff)
    {
        return _buffDict.TryGetValue(buffType, out buff);
    }
}
