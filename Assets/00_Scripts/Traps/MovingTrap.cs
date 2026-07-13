using UnityEngine;

public class MovingTrap : TrapBase
{
    [Header("Movement Settings")]
    [SerializeField] Transform[] waypoints;
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] float waitTime = 1f;

    int currentWaypointIndex = 0;
    bool isWaiting = false;
    bool movingForward = true;

    public override void ActivateTrap()
    {
        // Trap is always active - just moves
    }

    private void Update()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        if (isWaiting) return;

        Transform target = waypoints[currentWaypointIndex];
        transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.01f)
        {
            StartCoroutine(WaitAtWaypoint());
        }
    }

    System.Collections.IEnumerator WaitAtWaypoint()
    {
        isWaiting = true;
        yield return new WaitForSeconds(waitTime);

        if (movingForward)
        {
            currentWaypointIndex++;
            if (currentWaypointIndex >= waypoints.Length)
            {
                currentWaypointIndex = waypoints.Length - 2;
                movingForward = false;
            }
        }
        else
        {
            currentWaypointIndex--;
            if (currentWaypointIndex < 0)
            {
                currentWaypointIndex = 1;
                movingForward = true;
            }
        }

        isWaiting = false;
    }

    protected override void OnCollisionEnter(Collision collision)
    {
        // No action needed - trap moves automatically
    }
}
