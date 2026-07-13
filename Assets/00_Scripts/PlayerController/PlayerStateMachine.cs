using System;
using System.Collections.Generic;

public class PlayerStateMachine
{
    public StateMachine<PlayerController> Machine
    { get; private set; }

    Dictionary<Type, State<PlayerController>> states;

    PlayerController owner;

    public PlayerStateMachine(PlayerController owner)
    {
        this.owner = owner;

        Machine = new();

        states = new()
        {
            { typeof(IdleState), new IdleState(owner) },
            { typeof(MoveState), new MoveState(owner) },
            { typeof(JumpState), new JumpState(owner) },
            { typeof(DieState), new DieState(owner) },
            { typeof(FallState), new FallState(owner) },
        };

        Initialize();
    }

    public void Initialize()
    {
        ChangeState<IdleState>();
    }

    public void Update()
    {
        Machine.Update();
    }

    public void FixedUpdate()
    {
        Machine.FixedUpdate();
    }

    public void LastUpdate()
    {
        Machine.LastUpdate();
    }

    public void ChangeState<T>()
        where T : State<PlayerController>
    {
        Machine.ChangeState(GetState<T>());
    }

    public T GetState<T>()
        where T : State<PlayerController>
    {
        return (T)states[typeof(T)];
    }
}