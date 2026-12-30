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
    public bool TryGetBuff(BuffID buffID, out Buff buff) => _registry.TryGetBuff(buffID, out buff);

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
        
        _registry.Register(new PoisonBuff(BuffID.Poison, "독", poisonDuration, dmgPerSecond));
        _registry.Register(new SlowBuff(BuffID.Slow, "둔화", slowDuration, slowRatio));
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
