using Gamelab.Actors;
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

    public Alexei Alexei = new();
    public Boris Boris = new();

    public OrthographicCamera Camera;
    public Vector2 CameraPosition;

    public LevelHandler Level = new();

    public static GameState Instance { get; private set; }
}
