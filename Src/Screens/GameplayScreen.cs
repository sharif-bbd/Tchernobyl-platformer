using Gamelab.Actors;
using Gamelab.Core;
using Gamelab.Input;
using Gamelab.Level;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Gamelab.Screens;

public class GameplayScreen : GamelabGameScreen
{
    ActorGraphics actorGraphics;
    GameState gameState;

    public GameplayScreen(GamelabGame game) : base(game)
    {
        gameState = new GameState();
        gameState.ActorManager.actors.Add(new PlayerAlexei());
        gameState.ActorManager.actors.Add(new PlayerBoris());
        gameState.Level = new(new LevelData("00_TestingLevel"));
    }

    public override void Initialize()
    {
        base.Initialize();
        actorGraphics = new ActorGraphics(spriteBatch);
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
        spriteBatch.Begin(transformMatrix: viewportAdapter.GetScaleMatrix());
        spriteBatch.FillRectangle(new RectangleF(0, 0, virtualScreenSize.X, virtualScreenSize.Y), Color.BurlyWood);
        gameState.ActorManager.Draw();
        gameState.Level.Draw();
        spriteBatch.End();
    }
}
