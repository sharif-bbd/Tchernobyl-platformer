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

    public void Update()
    {
        CurrentState.Update(self);
    }

    /// <summary>
    /// Changes to the specified state.
    /// </summary>
    /// <typeparam name="T">The base actor type of the state.</typeparam>
    /// <param name="newState">The state to change to.</param>
    public void ChangeState<T>(State<T> newState) where T : IActor
    {
        CurrentState.ExitState(self);
        CurrentState = newState;
        CurrentState.EnterState(self);
    }

    /// <summary>
    /// Checks if the current state is the specified state.
    /// </summary>
    /// <typeparam name="T">The base actor type of the state.</typeparam>
    /// <param name="state">The state to check against the current state.</param>
    public bool IsState<T>(State<T> state) where T : IActor
    {
        return CurrentState == state;
    }
}
