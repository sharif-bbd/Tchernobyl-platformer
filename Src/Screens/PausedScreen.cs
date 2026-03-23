using FontStashSharp;
using Gamelab.Core;
using Gamelab.Input;
using Gamelab.Utils;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using System;

namespace Gamelab.Screens;

public class PausedScreen(GamelabGame game) : GamelabGameScreen(game)
{
    private int state = 0;
    private const int numOptions = 3;

    protected override void Update()
    {
        if (InputHandler.GetFreshAny(InputAction.MenuSelect) && state == 0 || InputHandler.GetFreshAny(InputAction.Pause))
        {
            Game.screenManager.CloseScreen();
        }
        else if (InputHandler.GetFreshAny(InputAction.MenuSelect) && state == 1)
        {
            GameState.Instance.IsSlowdownGrappleMode = !GameState.Instance.IsSlowdownGrappleMode;
        }
        else if (InputHandler.GetFreshAny(InputAction.MenuSelect) && state == 2)
        {
            Game.Exit();
        }
        else if (InputHandler.GetIntAny(InputAction.MenuUp) % 30 == 1)
        {
            state = (state - 1 + numOptions) % numOptions;
        }
        else if (InputHandler.GetIntAny(InputAction.MenuDown) % 30 == 1)
        {
            state = (state + 1) % numOptions;
        }
    }

    protected override void Draw()
    {
        int width = Game.GraphicsDevice.Viewport.Width;
        int height = Game.GraphicsDevice.Viewport.Height;

        spriteBatch.Begin();

        spriteBatch.FillRectangle(new RectangleF(0, 0, width, height), Color.Black);

        SpriteFontBase titleFont = FontManager.Get(200, FontWeight.Bold);
        SpriteFontBase buttonFont = FontManager.Get(80);

        string titleText = "Paused";
        Vector2 titleSize = titleFont.MeasureString(titleText);
        Vector2 titlePos = new Vector2((width - titleSize.X) / 2, height / 3 - titleSize.Y / 2);
        spriteBatch.DrawString(titleFont, titleText, titlePos, Color.Gray);

        string resumeText = "Resume";
        Vector2 resumeSize = buttonFont.MeasureString(resumeText);
        Vector2 resumePos = new Vector2((width - resumeSize.X) / 2, titlePos.Y + titleSize.Y + 40);
        spriteBatch.DrawString(buttonFont, resumeText, resumePos, state == 0 ? Color.White : Color.Gray);

        string optionText = "Alexei slowdown hook mode: " + (GameState.Instance.IsSlowdownGrappleMode ? "ON" : "OFF");
        Vector2 optionSize = buttonFont.MeasureString(optionText);
        Vector2 optionPos = new Vector2((width - optionSize.X) / 2, resumePos.Y + resumeSize.Y + 20);
        spriteBatch.DrawString(buttonFont, optionText, optionPos, state == 1 ? Color.White : Color.Gray);

        string exitText = "Exit";
        Vector2 exitSize = buttonFont.MeasureString(exitText);
        Vector2 exitPos = new Vector2((width - exitSize.X) / 2, optionPos.Y + optionSize.Y + 20);
        spriteBatch.DrawString(buttonFont, exitText, exitPos, state == 2 ? Color.White : Color.Gray);

        spriteBatch.End();
    }
}
