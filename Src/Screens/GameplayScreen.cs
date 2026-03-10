using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;

namespace Gamelab.Screens;

public class GameplayScreen(GamelabGame game) : GamelabGameScreen(game)
{
    protected override void Update(KeyboardState keyboard, Dictionary<int, GamePadState> gamePads)
    {
        if (keyboard.IsKeyDown(Keys.Escape) || !Game.IsActive)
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
