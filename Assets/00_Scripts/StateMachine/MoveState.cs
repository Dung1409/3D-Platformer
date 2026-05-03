using UnityEngine;

public class MoveState : State<PlayerController>
{
    public MoveState(PlayerController player) : base(player)
    {

    }

    public override void Enter()
    {
        _owner.ChangeAnimation(PlayerState.Move);
    }

    public override void Exit()
    {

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

        // Idle
        if (_owner.Input.MoveInput.magnitude < 0.1f)
        {
            _owner.stateMachine.ChangeState<IdleState>();
        }
    }

    public override void FixedUpdate()
    {
        _owner.Move();
    }
}