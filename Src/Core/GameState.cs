using Gamelab.Level;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Gamelab.Core;

public class GameState
{
    public GameState()
    {
        Instance = this;
    }

    public ulong Frame { get; private set; }

    public ActorManager ActorManager = new();
    public OrthographicCamera Camera;
    public Vector2 CameraPosition;

    public LevelHandler Level;

    public static GameState Instance { get; private set; }
}
