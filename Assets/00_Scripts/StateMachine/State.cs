public abstract class State<T> : IState
{
    protected T _owner;

    protected State(T owner)
    {
        _owner = owner;
    }

    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void FixedUpdate() { }
    public virtual void Update() { }
    public virtual void LastUpdate() { }
}