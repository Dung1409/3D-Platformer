public class StateMachine<T>
{
    public State<T> currentState { get; private set; }


    public void ChangeState(State<T> newState)
    {

        currentState?.Exit();
        if (currentState == newState) return;
        currentState = newState;
        currentState.Enter();
    }

    public void Update()
    {
        currentState?.Update();
    }

    public void FixedUpdate()
    {
        currentState?.FixedUpdate();
    }

    public void LastUpdate()
    {
        currentState?.LastUpdate();
    }
    public void Exit()
    {
        currentState?.Exit();
        currentState = null;
    }
}