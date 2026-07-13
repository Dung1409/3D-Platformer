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
            StartCoroutine(LoadUIScene());
        }
    }

    IEnumerator LoadUIScene(float delay = 2f)
    {
        yield return new WaitForSeconds(delay);
        EventBus.Publish("Game Result", ("Win", GameManager.Instance.currentLevelId));
        GameManager.Instance.CompleteLevel();
        GameManager.Instance.LoadScene("UI Scene");
    }



}