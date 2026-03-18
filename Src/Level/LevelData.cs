using MonoGame.Extended.Tilemaps;

namespace Gamelab.Level;

/// <summary>
/// Represents the data of a level. This is a separate class so that it can extended in the future, if needed.
/// </summary>
public class LevelData(string levelName)
{
    public Tilemap Map = GamelabGame.Instance.Content.Load<Tilemap>($"Levels/{levelName}");
}
