using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Gamelab.Core;

namespace Gamelab.Utils.State;

/// <summary>
/// The interface for a state implementation. You probably don't want to implement this directly, but rather use StateImpl<TActor> instead.
/// </summary>
public interface IStateImpl
{
    public string Name => "";
    public void Enter(IActor a);
    public void Update(IActor a);
    public void Exit(IActor a);
}

/// <summary>
/// A simple dummy state implementation that does nothing. Startup state for a state manager.
/// </summary>
public class StateNull : IStateImpl
{
    public void Enter(IActor a) { }
    public void Update(IActor a) { }
    public void Exit(IActor a) { }
}

public class StateMethodNotFoundException(string methodName, Type actorType, Exception innerException = null) :
    Exception(
        $"State method {methodName} not found for actor type {actorType.Name}. " +
        "Make sure to implement the method with the correct name and signature.",
        innerException
    )
{ }

/// <summary>
/// The base class for a state implementation. You should inherit from this class when creating a new state implementation
/// and implement the EnterState, Update, and ExitState methods with the appropriate logic for your actor.
/// Make sure to specify your actor type so that you can access its properties and methods.
/// </summary>
/// <typeparam name="TActor">The type of the actor for which this state is implemented.</typeparam>
public class State<TActor> : IStateImpl where TActor : IActor
{
    public string Name { get; }
    private readonly MethodInfo methodEnter;
    private readonly MethodInfo methodUpdate;
    private readonly MethodInfo methodExit;

    private MethodInfo GetMethod(string methodName)
    {
        Type actorType = typeof(TActor);
        string fullName = $"{methodName}_{Name}";
        return actorType.GetMethod(fullName, []) ?? throw new StateMethodNotFoundException(fullName, actorType);
    }

    // By default, use the member name of the state as the name.
    public State([CallerMemberNameAttribute] string name = "")
    {
        Name = name;
        methodEnter = GetMethod("Enter");
        methodUpdate = GetMethod("Update");
        methodExit = GetMethod("Exit");
    }

    public void Enter(IActor a) => methodEnter.Invoke(a, []);

    public void Update(IActor a) => methodUpdate.Invoke(a, []);

    public void Exit(IActor a) => methodExit.Invoke(a, []);
}
