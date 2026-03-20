using Gamelab.Actors;
using Gamelab.Core;
using Gamelab.Input;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using Hexa.NET.ImGui;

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
        gameState.ActiveLevel.SpawnActors();
        gameState.Camera.EnableWorldBounds(new Rectangle(0, 0, gameState.ActiveLevel.GetWidth(), gameState.ActiveLevel.GetHeight()));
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
            GameState.Instance.Alexei.ResetTo(GameState.Instance.Camera.ScreenToWorld(new Vector2(320, 150)));
        }

        if (InputHandler.GetFreshB(InputAction.DebugReset))
        {
            GameState.Instance.Boris.ResetTo(GameState.Instance.Camera.ScreenToWorld(new Vector2(320, 150)));
        }

        // Update camera position
        Vector2 pos_alexei = GameState.Instance.Alexei.Pos;
        Vector2 pos_boris = GameState.Instance.Boris.Pos;
        float pos_x = (pos_alexei.X + pos_boris.X) / 2;
        float pos_y = (pos_alexei.Y + pos_boris.Y) / 2;
        GameState.Instance.CameraPosition = new Vector2(pos_x, pos_y);

        gameState.ActorManager.Update();
    }

    protected override void Draw()
    {
        if (Game.IsDebug)
        {
            ImGui.BeginTabBar("Debug menu");
            if (ImGui.BeginTabItem("Debug options"))
            {
                ImGui.Checkbox("Draw actor collision", ref gameState.DebugOptions.ActorCollisionDraw);
                ImGui.Checkbox("Draw level collision", ref gameState.DebugOptions.LevelCollisionDraw);
                ImGui.EndTabItem();
            }
        }

        GraphicsDevice.SamplerStates[0] = SamplerState.PointClamp;

        gameState.Camera.LookAt(gameState.CameraPosition);

        GraphicsDevice.Clear(Color.BurlyWood);
        gameState.ActiveLevel.Draw();

        spriteBatch.Begin(transformMatrix: gameState.Camera.GetViewMatrix());
        if (gameState.DebugOptions.LevelCollisionDraw)
        {
            gameState.ActiveLevel.DebugDrawCollision();
        }
        gameState.ActorManager.Draw();
        spriteBatch.End();

        if (Game.IsDebug)
        {
            ImGui.EndTabBar();
        }
    }
}
