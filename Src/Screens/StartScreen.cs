using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;

namespace Gamelab.Screens;

public class StartScreen(GamelabGame game) : GamelabGameScreen(game)
{
    protected override void Update(KeyboardState keyboard, Dictionary<int, GamePadState> gamePads)
    {
        if (keyboard.IsKeyDown(Keys.Enter))
        {
            Game.SwitchToScreen(new GameplayScreen(Game));
        }
    }

    protected override void Draw()
    {
        spriteBatch.Begin(transformMatrix: viewportAdapter.GetScaleMatrix());
        spriteBatch.FillRectangle(new RectangleF(0, 0, virtualScreenSize.X, virtualScreenSize.Y), Color.Blue);
        spriteBatch.End();
    }
}
