using System.Collections.Generic;
using System.Linq;
using Gamelab.Actors;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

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

    public void LoadLevel(string levelName)
    {
        ActiveLevel = new Level(levelName);
        ActorManager.actors.Clear();
        ActiveLevel.SpawnActors();
        Camera.EnableWorldBounds(new Rectangle(0, 0, ActiveLevel.GetWidth(), ActiveLevel.GetHeight()));
    }

    public Level ActiveLevel;

    public OrthographicCamera Camera;
    public Vector2 CameraPosition;

    public DebugOptions DebugOptions = new();
}
