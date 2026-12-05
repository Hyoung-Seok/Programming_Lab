using UnityEngine;
using UnityEngine.Serialization;

public class BuffZone : MonoBehaviour
{
    [SerializeField, FormerlySerializedAs("buffType")] private BuffID buffID;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Unit>(out var unit))
        {
            if (!BuffStation.Instance.TryGetBuff(buffID, out var buff))
            {
                Debug.LogWarning($"Buff ID {buffID} not found");
                return;
            }
            
            unit.AddBuff(buff);
        }
    }
}
