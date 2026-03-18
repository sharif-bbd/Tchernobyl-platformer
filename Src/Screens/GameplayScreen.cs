using Gamelab.Actors;
using Gamelab.Core;
using Gamelab.Input;
using Gamelab.Level;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace Gamelab.Screens;

public class GameplayScreen : GamelabGameScreen
{
    ActorGraphics actorGraphics;
    GameState gameState;

    public GameplayScreen(GamelabGame game) : base(game)
    {
        gameState = new GameState();
    }

    public override void Initialize()
    {
        base.Initialize();
        actorGraphics = new ActorGraphics(spriteBatch);
        gameState.Camera = new OrthographicCamera(viewportAdapter);
        gameState.CameraPosition = gameState.Camera.Origin;
        gameState.Level = new(new LevelData("level00"));
        gameState.Level.LoadActors();
        gameState.Camera.EnableWorldBounds(new Rectangle(0, 0, gameState.Level.GetWidth(), gameState.Level.GetHeight()));
    }

    protected override void Update()
    {
        InputStateHistory.AddCurrentState();
        if (InputHandler.GetFreshAny(InputAction.DebugPersistInputHistory))
        {
            InputStateHistory.PersistToFile("example");
            Game.screenManager.ShowScreen(new GameplayScreen(Game));
        }
        if (InputHandler.GetFreshAny(InputAction.DebugToggleReplay))
        {
            InputHandler.StartReplay();
            Game.screenManager.ShowScreen(new GameplayScreen(Game));
        }
        if (InputHandler.GetFreshAny(InputAction.Pause) || (!Game.IsDebug && !Game.IsActive))
        {
            Game.screenManager.ShowScreen(new PausedScreen(Game));
        }

        if (InputHandler.GetFreshA(InputAction.DebugReset))
        {
            GameState.Instance.ActorManager.actors.OfType<PlayerAlexei>().FirstOrDefault()?.ResetTo(GameState.Instance.Camera.ScreenToWorld(new Vector2(320, 150)));
        }

        if (InputHandler.GetFreshB(InputAction.DebugReset))
        {
            GameState.Instance.ActorManager.actors.OfType<PlayerBoris>().FirstOrDefault()?.ResetTo(GameState.Instance.Camera.ScreenToWorld(new Vector2(320, 150)));
        }

        // Update camera position
        Vector2 pos_alexei = GameState.Instance.ActorManager.actors.OfType<PlayerAlexei>().FirstOrDefault()?.Pos ?? Vector2.Zero;
        Vector2 pos_boris = GameState.Instance.ActorManager.actors.OfType<PlayerBoris>().FirstOrDefault()?.Pos ?? Vector2.Zero;
        float pos_x = (pos_alexei.X + pos_boris.X) / 2;
        float pos_y = (pos_alexei.Y + pos_boris.Y) / 2;
        GameState.Instance.CameraPosition = new Vector2(pos_x, pos_y);

        gameState.ActorManager.Update();
    }

    protected override void Draw()
    {
        GraphicsDevice.SamplerStates[0] = SamplerState.PointClamp;

        gameState.Camera.LookAt(gameState.CameraPosition);

        GraphicsDevice.Clear(Color.BurlyWood);
        gameState.Level.Draw();

        spriteBatch.Begin(transformMatrix: gameState.Camera.GetViewMatrix());
        if (Program.IsDebugMode)
        {
            gameState.Level.DebugDrawCollision();
        }
        gameState.ActorManager.Draw();
        spriteBatch.End();
    }
}
