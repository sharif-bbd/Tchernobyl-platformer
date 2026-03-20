using Microsoft.Xna.Framework;
using HexaImGui = Hexa.NET.ImGui.ImGui;

namespace Gamelab.ImGuiIntegration;

public static class ImGuiExtensions
{
    public static bool DragFloat2(string label, ref Vector2 vec)
    {
        var vecCopy = vec.ToNumerics();
        if (HexaImGui.DragFloat2(label, ref vecCopy))
        {
            vec = new(vecCopy.X, vecCopy.Y);
            return true;
        }

        return false;
    }
}
