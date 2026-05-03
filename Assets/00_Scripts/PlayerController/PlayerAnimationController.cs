using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimationController : MonoBehaviour
{
    Animator anim;

    static readonly int StateHash = Animator.StringToHash("state");
    static readonly int DieHash = Animator.StringToHash("die");

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void SetState(PlayerState state)
    {
        anim.SetInteger(StateHash, (int)state);
    }

    public void PlayDie()
    {
        anim.SetTrigger(DieHash);
    }


}