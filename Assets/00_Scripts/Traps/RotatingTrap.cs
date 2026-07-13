using UnityEngine;

public class RotatingTrap : TrapBase
{
    [Header("Rotation Settings")]
    [SerializeField] Vector3 rotationAxis = Vector3.up;
    [SerializeField] float rotationSpeed = 100f;
    [SerializeField] bool rotateOnContact = false;

    private void Update()
    {
        if (!rotateOnContact)
        {
            transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
        }
    }

    public override void ActivateTrap()
    {
        if (rotateOnContact)
        {
            rotateOnContact = false;
        }
    }

    protected override void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ActivateTrap();
        }
    }
}
