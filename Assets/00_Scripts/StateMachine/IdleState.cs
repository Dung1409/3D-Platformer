using UnityEngine;

public class IdleState : State<PlayerController>
{
    public IdleState(PlayerController owner)
        : base(owner)
    {
    }

    public override void Enter()
    {
        _owner.ChangeAnimation(PlayerState.Idle);
    }

    public override void Update()
    {
        // Fall khỏi platform
        if (!_owner.IsGrounded() &&
            _owner.VerticalVelocity < 0f)
        {
            _owner.stateMachine.ChangeState<FallState>();
            return;
        }

        // Jump
        if (_owner.Input.Jump &&
            _owner.IsGrounded())
        {
            _owner.stateMachine.ChangeState<JumpState>();
            return;
        }

        // Move
        if (_owner.Input.MoveInput.magnitude > 0.1f)
        {
            _owner.stateMachine.ChangeState<MoveState>();
        }
    }
}