using UnityEngine;

public class SlowAoE : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Unit>(out var unit))
        {
            unit.AddBuff(BuffStation.Instance.SlowBuff);
        }
    }
}
