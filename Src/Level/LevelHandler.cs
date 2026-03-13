using MonoGame.Extended.Tiled.Renderers;

namespace Gamelab.Level;

/// <summary>
/// Handles drawing the level and actor collision with the level.
/// </summary>
public class LevelHandler(LevelData level)
{
    private readonly LevelData data = level;
    private readonly TiledMapRenderer renderer = new(GamelabGame.Instance.GraphicsDevice, level.Map);

    public void Update()
    {
        renderer.Update(new());
    }

    public void Draw()
    {
        renderer.Draw();
    }
}
