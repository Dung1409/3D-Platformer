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
}