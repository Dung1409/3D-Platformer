public class FallState : State<PlayerController>
{
    float stuckTimer;
    const float stuckTimeout = 1.5f;

    public FallState(PlayerController player) : base(player)
    {

    }

    public override void Enter()
    {
        stuckTimer = 0f;
    }

    public override void Exit()
    {
        stuckTimer = 0f;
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

        stuckTimer += Time.deltaTime;
        if (stuckTimer > stuckTimeout)
        {
            if (_owner.Input.MoveInput.magnitude > 0.1f)
            {
                _owner.stateMachine.ChangeState<MoveState>();
            }
            else
            {
                _owner.stateMachine.ChangeState<IdleState>();
            }
        }
    }

    public override void FixedUpdate()
    {
        _owner.Move();
    }
}