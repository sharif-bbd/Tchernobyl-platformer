using Gamelab.Actors;

namespace Gamelab.Core;

public class GameState
{
    public GameState()
    {
        Instance = this;
    }
    public static GameState Instance { get; private set; }

    public ulong Frame { get; private set; }

    public ActorManager ActorManager = new();
    public PlayerAlexei Alexei;
    public PlayerBoris Boris;

    public bool IsSlowdownGrappleMode = false;

    public void LoadLevel(string levelName)
    {
        ActiveLevel = new Level(levelName);
        ActiveLevel.Reset();
    }

    public bool died;

    public Level ActiveLevel;

    public LevelCamera LevelCam;
    public DebugOptions DebugOptions = new();
}
