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
        gameState.ActorManager.actors.Add(new PlayerAlexei());
        gameState.ActorManager.actors.Add(new PlayerBoris());
        gameState.Level = new(new LevelData("00_TestingLevel"));
    }

    protected override void Update()
    {
        if (InputHandler.Instance.State.InputPlayerA.Actions[InputAction.Pause] || !Game.IsActive)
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
        GraphicsDevice.SamplerStates[0] = SamplerState.PointClamp; // prevent blurry pixels when scaling up the virtual resolution

        gameState.Camera.LookAt(gameState.CameraPosition);
        GraphicsDevice.SamplerStates[0] = SamplerState.PointClamp;

        GraphicsDevice.Clear(Color.BurlyWood);
        gameState.Level.Draw();

        spriteBatch.Begin(transformMatrix: gameState.Camera.GetViewMatrix());
        gameState.ActorManager.Draw();
        spriteBatch.End();
    }
}
