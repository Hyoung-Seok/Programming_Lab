using UnityEngine;

public class BuffStation : MonoBehaviour
{
    [Header("Poison Config")]
    [SerializeField] private float dmgPerSecond;
    [SerializeField] private float poisonDuration;
    
    [Header("SlowBuff")]
    [SerializeField] private float slowRatio;
    [SerializeField] private float slowDuration;

    public static BuffStation Instance {get; private set;}
    public Buff PoisonBuff { get; private set; }
    public Buff SlowBuff { get; private set; }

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

        PoisonBuff = new PoisonBuff("독", poisonDuration, dmgPerSecond);
        SlowBuff = new SlowBuff("둔화", slowDuration, slowRatio);
    }
}
