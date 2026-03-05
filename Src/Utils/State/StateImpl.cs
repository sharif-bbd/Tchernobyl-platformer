using Gamelab.Core;

namespace Gamelab.Utils.State;

public abstract class StateImpl<Actor> where Actor : IActor
{
    public abstract void EnterState(Actor a);
    public abstract void Update(Actor a);
    public abstract void ExitState(Actor a);
}
