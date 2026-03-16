using Gamelab.Core;
using Microsoft.Xna.Framework;

namespace Gamelab.Actors;

public abstract class ActorBase : IActor
{
    public Vector2 Pos;
    public Vector2 Vel;
    public Vector2 BaseVel;

    public virtual void Update() { }

    public virtual void Draw() { }
}