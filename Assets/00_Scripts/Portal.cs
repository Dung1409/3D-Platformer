using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Portal : MonoBehaviour
{
    [SerializeField]
    private Transform _navPoint;

    [SerializeField]
    private Transform _portCenter;

    void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            StartCoroutine(MoveToNavPoint(player));
        }
    }

    IEnumerator MoveToNavPoint(PlayerController player)
    {
        // Move to port animation here
        player.stateMachine.ChangeState<MoveState>();

        NavMeshAgent agent = player.GetOrAddComponent<NavMeshAgent>();
        agent.enabled = true;
        agent.SetDestination(_navPoint.position);
        // chờ agent đi tới nav point
        while (agent.pathPending ||
               agent.remainingDistance > 0.1f)
        {
            yield return null;
        }
        // tắt agent để move tay vào portal
        agent.enabled = false;
        Debug.Log("Moving to port...");
        // move liên tục tới center
        while (Vector3.Distance(player.transform.position,
                                _portCenter.position) > 0.05f)
        {
            MoveToPort(player);
            yield return null;
        }

        // Load win scene here
    }

    void MoveToPort(PlayerController player)
    {
        // Rotate towards center
        Vector3 direction = (_portCenter.position - player.transform.position).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        player.transform.rotation = Quaternion.Slerp(player.transform.rotation, targetRotation, Time.deltaTime * 5f);
        player.transform.position =
            Vector3.MoveTowards(
                player.transform.position,
                _portCenter.position,
                Time.deltaTime * 2f
            );
    }
}