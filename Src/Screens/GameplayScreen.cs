using Gamelab.Input;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace Gamelab.Screens;

public class GameplayScreen(GamelabGame game) : GamelabGameScreen(game)
{
    protected override void Update()
    {
        if (InputHandler.Instance.State.InputPlayerA.Actions[InputAction.Pause] || !Game.IsActive)
        {
            Game.SwitchToScreen(new PausedScreen(Game));
        }
    }

    protected override void Draw()
    {
        spriteBatch.Begin(transformMatrix: viewportAdapter.GetScaleMatrix());
        spriteBatch.FillRectangle(new RectangleF(0, 0, virtualScreenSize.X, virtualScreenSize.Y), Color.Red);
        spriteBatch.End();
    }
}
