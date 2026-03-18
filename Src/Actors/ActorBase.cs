using Gamelab.Core;
using Hexa.NET.ImGui;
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
        ImGui.Text($"Pos: ({Pos.X:F1}, {Pos.Y:F1})");
        ImGui.Text($"Vel: ({Vel.X:F1}, {Vel.Y:F1})");
    }
}