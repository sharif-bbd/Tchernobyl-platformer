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
        if (InputHandler.Instance.State.InputPlayerA.Actions[InputAction.Pause] || (!Game.IsDebug && !Game.IsActive))
        {
            Game.SwitchToScreen(new PausedScreen(Game));
        }
        else
        {
            gameState.ActorManager.Update();
        }
    }

    protected override void Draw()
    {
        GraphicsDevice.SamplerStates[0] = SamplerState.PointClamp;

        gameState.Camera.LookAt(gameState.CameraPosition);

        GraphicsDevice.Clear(Color.BurlyWood);
        gameState.Level.Draw();

        spriteBatch.Begin(transformMatrix: gameState.Camera.GetViewMatrix());
        gameState.ActorManager.Draw();
        spriteBatch.End();
    }
}
