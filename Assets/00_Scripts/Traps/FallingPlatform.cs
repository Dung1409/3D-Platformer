using System.Collections;
using UnityEngine;

public class FallingPlatform : TrapBase
{
    [Header("Platform Settings")]
    [SerializeField] float fallDelay = 0.5f;
    [SerializeField] float fallSpeed = 5f;
    [SerializeField] float respawnTime = 3f;
    [SerializeField] float shakeIntensity = 0.05f;

    Vector3 initialPosition;
    bool isActivated = false;
    bool isFalling = false;

    private void Start()
    {
        initialPosition = transform.position;
    }

    public override void ActivateTrap()
    {
        if (!isActivated)
        {
            StartCoroutine(FallSequence());
        }
    }

    IEnumerator FallSequence()
    {
        isActivated = true;

        // Shake effect before falling
        float elapsed = 0f;
        Vector3 originalPos = transform.position;
        while (elapsed < fallDelay)
        {
            transform.position = originalPos + (Vector3)Random.insideUnitSphere * shakeIntensity;
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = originalPos;

        // Start falling
        isFalling = true;
        GetComponent<Collider>().enabled = false;

        while (transform.position.y > initialPosition.y - 20f)
        {
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;
            yield return null;
        }

        // Wait then respawn
        yield return new WaitForSeconds(respawnTime);
        Respawn();
    }

    void Respawn()
    {
        transform.position = initialPosition;
        GetComponent<Collider>().enabled = true;
        isActivated = false;
        isFalling = false;
    }

    protected override void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ActivateTrap();
        }
    }
}
