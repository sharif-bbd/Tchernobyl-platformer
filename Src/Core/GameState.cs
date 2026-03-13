using Gamelab.Level;

namespace Gamelab.Core;

public class GameState
{
    public GameState()
    {
        Instance = this;
    }

    public ulong Frame { get; private set; }

    public ActorManager ActorManager = new();

    public LevelHandler Level;

    public static GameState Instance { get; private set; }
}
