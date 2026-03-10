using System.Collections.Generic;
using FontStashSharp;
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
        int width = Game.GraphicsDevice.Viewport.Width;
        int height = Game.GraphicsDevice.Viewport.Height;

        spriteBatch.Begin();

        spriteBatch.FillRectangle(new RectangleF(0, 0, width, height), Color.Lime);

        SpriteFontBase promptFont = Game.SpaceMonoRegular.GetFont(80);
        SpriteFontBase titleFont = Game.SpaceMonoBold.GetFont(200);

        string titleText = "Chernobyl";
        Vector2 titleSize = titleFont.MeasureString(titleText);
        Vector2 titlePos = new Vector2((width - titleSize.X) / 2, height / 3 - titleSize.Y / 2);
        spriteBatch.DrawString(titleFont, titleText, titlePos, Color.Green);

        string promptText = "Press Enter";
        Vector2 promptSize = promptFont.MeasureString(promptText);
        Vector2 promptPos = new Vector2((width - promptSize.X) / 2, titlePos.Y + titleSize.Y + 40);
        spriteBatch.DrawString(promptFont, promptText, promptPos, Color.Green);

        spriteBatch.End();
    }
}
