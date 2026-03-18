using Gamelab.Actors;
using Gamelab.Core;
using Gamelab.Input;
using Gamelab.Level;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.ViewportAdapters;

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
        gameState.ActorManager.actors.Add(new PlayerAlexei() { Pos = new Vector2(300, 100) });
        gameState.ActorManager.actors.Add(new PlayerBoris() { Pos = new Vector2(300, 100) });
        gameState.Level = new(new LevelData("level00"));
    }

    protected override void Update()
    {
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
        InputStateHistory.AddCurrentState();
        if (InputHandler.GetFreshAny(InputAction.Pause) || (!Game.IsDebug && !Game.IsActive))
        {
            Game.screenManager.ShowScreen(new PausedScreen(Game));
        }

        if (InputHandler.GetFreshA(InputAction.Equip))
        {
            foreach (var i in gameState.ActorManager.actors)
            {
                if (i is PlayerAlexei)
                {
                    var j = (PlayerBase)i;
                    j.ResetTo(new Vector2(320, 150));
                }
            }
        }

        if (InputHandler.GetFreshB(InputAction.Equip))
        {
            foreach (var i in gameState.ActorManager.actors)
            {
                if (i is PlayerBoris)
                {
                    var j = (PlayerBase)i;
                    j.ResetTo(new Vector2(320, 150));
                }
            }
        }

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
