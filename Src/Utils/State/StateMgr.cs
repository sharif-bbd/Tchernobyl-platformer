namespace Gamelab.Utils.State;
using Gamelab.Core;

public class StateMgr<Actor, InitialState>(Actor self)
    where Actor : IActor
    where InitialState : StateImpl<Actor>, new()
{
    private readonly Actor self = self;
    public StateImpl<Actor> CurrentState { get; private set; } = new InitialState();
    public string CurrentStateName => CurrentState.GetType().Name;

    public void Execute()
    {
        CurrentState.Update(self);
    }

    public void ChangeState<T>() where T : StateImpl<Actor>, new()
    {
        CurrentState.ExitState(self);
        CurrentState = new T();
        CurrentState.EnterState(self);
    }

    public bool IsState<T>() where T : StateImpl<Actor>
    {
        return CurrentState is T;
    }
}
