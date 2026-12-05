using UnityEngine;

public class BuffStation : MonoBehaviour
{
    [Header("Poison Config")]
    [SerializeField] private float dmgPerSecond;
    [SerializeField] private float poisonDuration;
    
    [Header("Slow Config")]
    [SerializeField] private float slowRatio;
    [SerializeField] private float slowDuration;

    public static BuffStation Instance {get; private set;}
    public bool TryGetBuff(BuffType buffType, out Buff buff) => _registry.TryGetBuff(buffType, out buff);

    private BuffRegistry _registry;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        _registry = new BuffRegistry();
        
        _registry.Register(new PoisonBuff("독", poisonDuration, dmgPerSecond));
        _registry.Register(new SlowBuff("둔화", slowDuration, slowRatio));
    }

    private void OnDestroy()
    {
        Instance = null;
    }
}
