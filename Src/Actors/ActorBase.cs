using Gamelab.Core;
using Gamelab.ImGuiIntegration;
using Microsoft.Xna.Framework;

namespace Gamelab.Actors;

public abstract class ActorBase : IActor
{
    public Vector2 Pos;
    public Vector2 Vel;
    public Vector2 BaseVel;

    public virtual void Update() { }

    public virtual void Draw() { }

    public virtual void ImGuiDebug()
    {
        ImGui.DragFloat2("Position", ref Pos);
        ImGui.DragFloat2("Velocity", ref Vel);
    }
}
