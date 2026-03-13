using MonoGame.Extended.Tiled;

namespace Gamelab.Level;

/// <summary>
/// Represents the data of a level. This is a separate class so that it can extended in the future, if needed.
/// </summary>
public class LevelData(string levelName)
{
    public TiledMap Map = GamelabGame.Instance.Content.Load<TiledMap>($"Levels/{levelName}");
}
