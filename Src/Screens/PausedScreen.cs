using FontStashSharp;
using Gamelab.Input;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using System;

namespace Gamelab.Screens;

public class PausedScreen(GamelabGame game) : GamelabGameScreen(game)
{
    private int state = 0;
    private int timeout = 0;

    protected override void Update()
    {
        if (InputHandler.Instance.State.InputPlayerA.Actions[InputAction.Jump] && state == 0)
        {
            Game.SwitchToScreen(new GameplayScreen(Game));
        }
        else if (InputHandler.Instance.State.InputPlayerA.Actions[InputAction.Jump] && state == 1)
        {
            Game.Exit();
        }
        else if (InputHandler.Instance.State.InputPlayerA.LeftStick.y > FixedMathSharp.Fixed64.Half && timeout == 0)
        {
            state = Math.Max(state - 1, 0);
            timeout = 8;
        }
        else if (InputHandler.Instance.State.InputPlayerA.LeftStick.y < -FixedMathSharp.Fixed64.Half && timeout == 0)
        {
            state = Math.Min(state + 1, 1);
            timeout = 8;
        }

        if (timeout > 0) timeout--;
    }

    protected override void Draw()
    {
        int width = Game.GraphicsDevice.Viewport.Width;
        int height = Game.GraphicsDevice.Viewport.Height;

        spriteBatch.Begin();

        spriteBatch.FillRectangle(new RectangleF(0, 0, width, height), Color.Black);

        SpriteFontBase titleFont = Game.SpaceMonoBold.GetFont(200);
        SpriteFontBase buttonFont = Game.SpaceMonoRegular.GetFont(80);

        string titleText = "Paused";
        Vector2 titleSize = titleFont.MeasureString(titleText);
        Vector2 titlePos = new Vector2((width - titleSize.X) / 2, height / 3 - titleSize.Y / 2);
        spriteBatch.DrawString(titleFont, titleText, titlePos, Color.Gray);

        string resumeText = "Resume";
        Vector2 resumeSize = buttonFont.MeasureString(resumeText);
        Vector2 resumePos = new Vector2((width - resumeSize.X) / 2, titlePos.Y + titleSize.Y + 40);
        spriteBatch.DrawString(buttonFont, resumeText, resumePos, state == 0 ? Color.White : Color.Gray);

        string exitText = "Exit";
        Vector2 exitSize = buttonFont.MeasureString(exitText);
        Vector2 exitPos = new Vector2((width - exitSize.X) / 2, resumePos.Y + resumeSize.Y + 20);
        spriteBatch.DrawString(buttonFont, exitText, exitPos, state == 1 ? Color.White : Color.Gray);

        spriteBatch.End();
    }
}
