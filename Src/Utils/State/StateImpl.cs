using Gamelab.Core;

namespace Gamelab.Utils.State;

/// <summary>
/// The interface for a state implementation. You probably don't want to implement this directly, but rather use StateImpl<TActor> instead.
/// </summary>
public interface IStateImpl
{
    public void EnterState(IActor a);
    public void Update(IActor a);
    public void ExitState(IActor a);
}

/// <summary>
/// A simple dummy state implementation that does nothing. Startup state for a state manager.
/// </summary>
public class StateNull : IStateImpl
{
    public void EnterState(IActor a) { }
    public void Update(IActor a) { }
    public void ExitState(IActor a) { }
}

/// <summary>
/// The base class for a state implementation. You should inherit from this class when creating a new state implementation
/// and implement the EnterState, Update, and ExitState methods with the appropriate logic for your actor.
/// Make sure to specify your actor type so that you can access its properties and methods.
/// </summary>
/// <typeparam name="TActor">The type of the actor for which this state is implemented.</typeparam>
public abstract class StateImpl<TActor> : IStateImpl where TActor : IActor
{
    // We just assume that the actor is actually the correct type. We need to do this in order to support
    // inherited actors that want to use the base class' state manager.
    public void EnterState(IActor a) => EnterState((TActor)a);
    public void Update(IActor a) => Update((TActor)a);
    public void ExitState(IActor a) => ExitState((TActor)a);

    /// <summary>
    /// This method is called when the state is entered.
    /// </summary>
    public abstract void EnterState(TActor a);
    /// <summary>
    /// This method is called every frame while the state is active.
    /// </summary>
    public abstract void Update(TActor a);
    /// <summary>
    /// This method is called when the state is exited.
    /// </summary>
    public abstract void ExitState(TActor a);
}
