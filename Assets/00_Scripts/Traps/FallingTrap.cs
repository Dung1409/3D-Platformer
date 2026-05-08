using System.Collections;
using UnityEngine;
public class FallingTrap : TrapBase
{

    Vector3 initialPosition;
    private void Start()
    {
        initialPosition = transform.position;
    }
    protected override void OnCollisionEnter(Collision collision)
    {
        base.OnCollisionEnter(collision);
        if (collision.gameObject.CompareTag("DeadZone"))
        {
            GetComponent<MeshCollider>().isTrigger = true; // Disable the collider to prevent further interactions
        }
    }
    public override void ActivateTrap()
    {

        Debug.Log("Falling trap activated! Player hit!");
        StartCoroutine(Fall());
    }

    IEnumerator Fall()
    {
        // Drop down wwhen the trap is activated
        while (transform.position.y > initialPosition.y - 8f) // Adjust the fall distance as needed
        {
            transform.position += Vector3.down * Time.deltaTime * 5f; // Adjust the fall speed as needed
            yield return null;
        }
    }
}