namespace Gamelab.Core;

public interface IActor
{
    void Update();
    void Draw();
    void ImGuiDebug() { }
}
