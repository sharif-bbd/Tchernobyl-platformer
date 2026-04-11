using Gamelab.Actors;
using Microsoft.Xna.Framework.Content;

namespace Gamelab.Core;

public class GameState
{
    private ContentManager _content;

    public GameState(ContentManager content)
    {
        Instance = this;
        _content = content;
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

        PlayerBase.LoadSounds(_content);
        PlayerBoris.LoadSounds(_content);
        PlayerAlexei.LoadSounds(_content);
    }

    public bool died;

    public Level ActiveLevel;

    public LevelCamera LevelCam;
    public DebugOptions DebugOptions = new();
}
