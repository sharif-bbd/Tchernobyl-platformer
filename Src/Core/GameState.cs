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

        Levels.Enqueue(new Level("level00"));
        Levels.Enqueue(new Level("level00"));
        Levels.Enqueue(new Level("level00"));
        Levels.Enqueue(new Level("level00"));
    }
    public static GameState Instance { get; private set; }

    public ulong Frame { get; private set; }

    public ActorManager ActorManager = new();
    public PlayerAlexei Alexei;
    public PlayerBoris Boris;

    public Queue<Level> Levels = new();
    public Level ActiveLevel => Levels.First();

    public OrthographicCamera Camera;
    public Vector2 CameraPosition;

    public DebugOptions DebugOptions = new();
}
