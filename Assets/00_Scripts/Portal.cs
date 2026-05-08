using System.Collections;
using System.Threading.Tasks;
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
        player.stateMachine.ChangeState<MoveState>();
        Debug.Log("Moving to port...");

        while (Vector3.Distance(player.transform.position,
                                _portCenter.position) > 0.05f)
        {
            MoveToPort(player);
            yield return null;
        }
        EventBus.Publish("Game Result", ("Win", GameManager.Instance.currentLevelId));
        GameManager.Instance.CompleteLevel();
        GameManager.Instance.LoadScene("UI Scene");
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