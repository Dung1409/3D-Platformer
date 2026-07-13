using System.Collections;
using UnityEngine;

public class SpikeTrap : TrapBase
{
    [Header("Spike Settings")]
    [SerializeField] float spikeHeight = 0.5f;
    [SerializeField] float riseSpeed = 3f;
    [SerializeField] float stayDuration = 1.5f;
    [SerializeField] float cooldown = 2f;

    Vector3 initialPosition;
    Vector3 raisedPosition;
    bool isActive = false;

    private void Start()
    {
        initialPosition = transform.localPosition;
        raisedPosition = initialPosition + Vector3.up * spikeHeight;
    }

    public override void ActivateTrap()
    {
        if (!isActive)
        {
            StartCoroutine(SpikeSequence());
        }
    }

    IEnumerator SpikeSequence()
    {
        isActive = true;

        // Rise up
        float elapsed = 0f;
        while (elapsed < riseSpeed)
        {
            transform.localPosition = Vector3.Lerp(initialPosition, raisedPosition, elapsed / riseSpeed);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = raisedPosition;

        // Stay raised
        yield return new WaitForSeconds(stayDuration);

        // Go back down
        elapsed = 0f;
        while (elapsed < riseSpeed)
        {
            transform.localPosition = Vector3.Lerp(raisedPosition, initialPosition, elapsed / riseSpeed);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = initialPosition;

        // Cooldown
        yield return new WaitForSeconds(cooldown);
        isActive = false;
    }

    protected override void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ActivateTrap();
        }
    }
}
