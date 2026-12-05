using UnityEngine;

public class BuffZone : MonoBehaviour
{
    [SerializeField] private BuffType buffType;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Unit>(out var unit))
        {
            if (!BuffStation.Instance.TryGetBuff(buffType, out var buff))
            {
                Debug.LogWarning($"Buff Type {buffType} not found");
                return;
            }
            
            unit.AddBuff(buff);
        }
    }
}
