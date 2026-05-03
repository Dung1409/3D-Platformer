public class FallState : State<PlayerController>
{
    public FallState(PlayerController player) : base(player)
    {

    }

    public override void Enter()
    {
    }

    public override void Exit()
    {
    }

    public override void Update()
    {
        if (_owner.IsGrounded())
        {
            if (_owner.Input.MoveInput.magnitude > 0.1f)
            {
                _owner.stateMachine.ChangeState<MoveState>();
            }
            else
            {
                _owner.stateMachine.ChangeState<IdleState>();
            }
            return;
        }

        if (_owner.VerticalVelocity < 0f)
        {
            return;
        }
    }

    public override void FixedUpdate()
    {
    }
}