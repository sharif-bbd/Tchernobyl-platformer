using Gamelab.Core;
using Gamelab.ImGuiIntegration;
using Microsoft.Xna.Framework;

namespace Gamelab.Actors;

public abstract class LevelActor : IActor
{
    public Vector2 Pos;
    public Vector2 Vel;
    public Vector2 BaseVel;

    public virtual void Update() { }

    public virtual void Draw() { }

    public virtual void ImGuiDebug()
    {
        ImGuiExtensions.DragFloat2("Position", ref Pos);
        ImGuiExtensions.DragFloat2("Velocity", ref Vel);
    }
}
