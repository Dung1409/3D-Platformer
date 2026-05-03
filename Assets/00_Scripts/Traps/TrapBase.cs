using UnityEngine;

public abstract class TrapBase : MonoBehaviour
{

    protected virtual void OnTriggerEnter(Collider other)
    {
        
    }
    public abstract void ActivateTrap(PlayerController player);
}