using UnityEngine;

public abstract class TrapBase : MonoBehaviour
{

    protected virtual void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            ActivateTrap();
        }
    }
    public abstract void ActivateTrap();
}