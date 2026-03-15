namespace Gamelab.Utils.State;

using Gamelab.Core;

/// <summary>
/// A class to manage state of an actor. The basic idea is that every actor is a certain state at any given time.
/// This state determines the behavior of the actor.
/// </summary>
/// <typeparam name="TActor">The type of the actor for which this state manager is implemented.</typeparam>
/// <param name="self">The actor instance for which to manage states.</param>
public class StateMgr<TActor>(TActor self) where TActor : IActor
{
    private readonly TActor self = self;
    public IStateImpl CurrentState { get; private set; } = new StateNull();
    public string CurrentStateName => CurrentState.GetType().Name;

    public void Update()
    {
        CurrentState.Update(self);
    }

    /// <summary>
    /// Changes to the specified state.
    /// </summary>
    /// <typeparam name="T">The state to change to.</typeparam>
    public void ChangeState<T>() where T : IStateImpl, new()
    {
        CurrentState.ExitState(self);
        CurrentState = new T();
        CurrentState.EnterState(self);
    }

    /// <summary>
    /// Checks if the current state is the specified state.
    /// </summary>
    /// <typeparam name="T">The state to check for.</typeparam>
    public bool IsState<T>() where T : IStateImpl
    {
        return CurrentState is T;
    }
}
