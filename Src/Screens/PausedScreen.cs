using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;

namespace Gamelab.Screens;

public class PausedScreen(GamelabGame game) : GamelabGameScreen(game)
{
    protected override void Update(KeyboardState keyboard, Dictionary<int, GamePadState> gamePads)
    {

    }

    protected override void Draw()
    {
        spriteBatch.Begin(transformMatrix: viewportAdapter.GetScaleMatrix());
        spriteBatch.FillRectangle(new RectangleF(0, 0, virtualScreenSize.X, virtualScreenSize.Y), Color.Black);        
        spriteBatch.End();
    }
}
