using System.Collections;
using UnityEngine;

public class DieState : State<PlayerController>
{
    public DieState(PlayerController player) : base(player)
    {

    }

    public override void Enter()
    {
        _owner.PlayerDie();
    }

    public override void Exit()
    {
    }

    public override void Update()
    {

    }

    public override void FixedUpdate()
    {

    }

    public override void LastUpdate()
    {
        Debug.Log("Player Died");
        _owner.StartCoroutine(LoadSceneAfterDelay(2f));
    }


    IEnumerator LoadSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        EventBus.Publish("Game Result", ("Lose", GameManager.Instance.currentLevelId));
        GameManager.Instance.LoadScene("UI Scene");
    }

}