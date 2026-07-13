

using UnityEngine;

public class JumpState : State<PlayerController>
{
    float jumpTime;
    public JumpState(PlayerController player) : base(player)
    {

    }

    public override void Enter()
    {
        _owner.ChangeAnimation(PlayerState.Jump);
        _owner.Jump();

    }

    public override void Exit()
    {
    }

    public override void Update()
    {
        if (_owner.VerticalVelocity < 0f)
        {
            _owner.stateMachine.ChangeState<FallState>();
        }
    }

    public override void FixedUpdate()
    {
        _owner.Move();
    }
}