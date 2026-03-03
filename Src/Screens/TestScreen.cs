using System;
using System.Collections.Generic;
using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Gamelab.Character;
using Gamelab.Utils.Input;

namespace Gamelab.Screens;

public class TestScreen(GamelabGame game) : GamelabGameScreen(game)
{
    private Level.Level level;
    private Alexei alexei;
    private Boris boris;
    private IControlState controlA;
    private IControlState controlB;
    private Texture2D testTexture, castleTexture;
    private ulong Frame; 

    public override void Initialize()
    {
        level = new Level.Level(Game);

        alexei = new Alexei();
        alexei.ResetTo(new Vector2(320, 180));
        boris = new Boris();
        boris.ResetTo(new Vector2(340, 180));

        testTexture = Game.Content.Load<Texture2D>("Textures/test");
        castleTexture = Game.Content.Load<Texture2D>("Textures/castle");

        controlA = ControlStateFactory.Create(Game, PlayerIndex.One);
        controlB = ControlStateFactory.Create(Game, PlayerIndex.Two);

        base.Initialize();
    }

    protected override void Update(GameTime gameTime, KeyboardState keyboard, Dictionary<int, GamePadState> gamePads)
    {
        if (keyboard.IsKeyDown(Keys.Escape))
        {
            Game.Exit();
        }

        controlA.UpdateState(keyboard, gamePads);
        controlB.UpdateState(keyboard, gamePads);

        UpdateCharacter(alexei, controlA);
        UpdateCharacter(boris, controlB);

        Frame++;
    }

    private void UpdateCharacter(Character.Character character, IControlState control)
    {
        if (control.IsButtonDown(Buttons.X))
        {
            character.ResetTo(new Vector2(320, 180));
            return;
        }

        Vector2 moveInput = new(control.LeftThumbstick.X, 0);
        bool jumpPressed = control.IsButtonDown(Buttons.A);
        character.Update(moveInput, jumpPressed, level);
    }

    public override void Draw(GameTime gameTime)
    {
        // spriteBatch with ingame coordinates 640x360
        spriteBatch.Begin(transformMatrix: viewportAdapter.GetScaleMatrix(), samplerState: SamplerState.PointClamp);

        spriteBatch.Draw(castleTexture, new Vector2(), Color.Gray);

        float testTime = Frame / 60.0f;
        float testX = 200 + MathF.Sin(testTime * 2f) * 80;
        float testY = 150 + MathF.Cos(testTime * 1.3f) * 50;
        spriteBatch.Draw(testTexture, new Vector2(testX, testY), Color.White);

        level.Draw(spriteBatch);
        alexei.Draw(spriteBatch);
        boris.Draw(spriteBatch);

        spriteBatch.End();

        // spriteBatch at native resolution
        spriteBatch.Begin();

        SpriteFontBase FontRegular = Game.SpaceMonoRegular.GetFont(50);
        Vector2 pos = new(10, 0);

        spriteBatch.DrawString(FontRegular, $"Alexei  vel: {alexei.Vel.X,5:0.00}, {alexei.Vel.Y,5:0.00}", pos, Color.White);
        pos.Y += FontRegular.LineHeight;
        spriteBatch.DrawString(FontRegular, $"Boris   vel: {boris.Vel.X,5:0.00}, {boris.Vel.Y,5:0.00}", pos, Color.White);
        pos.Y += FontRegular.LineHeight;

        
        SpriteFontBase FontBold = Game.SpaceMonoBold.GetFont(80);
        
        string frameText = $"Frame: {Frame}";
        Vector2 frameSize = FontBold.MeasureString(frameText);
        float frameX = Game.GraphicsDevice.Viewport.Width - frameSize.X - 20;
        spriteBatch.DrawString(FontBold, frameText, new Vector2(frameX, 0), gameTime.IsRunningSlowly ? Color.Red : Color.White);

        spriteBatch.End();

        base.Draw(gameTime);
    }
}
