using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Gamelab.Input;

public class InputHandler
{
    private static PlayerInput Input1 = new();
    private static PlayerInput Input2 = new();
    private static bool Swapped;

    public static PlayerInput PlayerA => Swapped ? Input2 : Input1;
    public static PlayerInput PlayerB => Swapped ? Input1 : Input2;

    public static void Swap() => Swapped = !Swapped;

    public static void Update(ControllerState state1, ControllerState state2)
    {
        Input1.Update(state1);
        Input2.Update(state2);
    }

    public static void SampleInput()
    {
        var pads = new List<GamePadState>();
        for (int i = 0; i < GamePad.MaximumGamePadCount && pads.Count < 2; i++)
        {
            if (GamePad.GetCapabilities(i).IsConnected)
                pads.Add(GamePad.GetState((PlayerIndex)i));
        }

        if (pads.Count >= 2)
        {
            Update(FromGamePad(pads[0]), FromGamePad(pads[1]));
        }
        else if (pads.Count == 1)
        {
            Update(FromGamePad(pads[0]), FromKeyboard(Keyboard.GetState()));
        }
        else
        {
            Update(FromKeyboard(Keyboard.GetState()), new ControllerState());
        }
    }

    private static ControllerState FromGamePad(GamePadState gp)
    {
        return new ControllerState
        {
            A = gp.Buttons.A == ButtonState.Pressed,
            B = gp.Buttons.B == ButtonState.Pressed,
            X = gp.Buttons.X == ButtonState.Pressed,
            Y = gp.Buttons.Y == ButtonState.Pressed,
            Start = gp.Buttons.Start == ButtonState.Pressed,
            Back = gp.Buttons.Back == ButtonState.Pressed,
            LeftShoulder = gp.Buttons.LeftShoulder == ButtonState.Pressed,
            RightShoulder = gp.Buttons.RightShoulder == ButtonState.Pressed,
            LeftStickButton = gp.Buttons.LeftStick == ButtonState.Pressed,
            RightStickButton = gp.Buttons.RightStick == ButtonState.Pressed,
            DPadUp = gp.DPad.Up == ButtonState.Pressed,
            DPadDown = gp.DPad.Down == ButtonState.Pressed,
            DPadLeft = gp.DPad.Left == ButtonState.Pressed,
            DPadRight = gp.DPad.Right == ButtonState.Pressed,
            LeftTrigger = gp.Triggers.Left,
            RightTrigger = gp.Triggers.Right,
            LeftStick = gp.ThumbSticks.Left,
            RightStick = gp.ThumbSticks.Right,
        };
    }

    private static ControllerState FromKeyboard(KeyboardState kb)
    {
        var right = kb.IsKeyDown(Keys.D) || kb.IsKeyDown(Keys.Right);
        var left = kb.IsKeyDown(Keys.A) || kb.IsKeyDown(Keys.Left);
        var up = kb.IsKeyDown(Keys.W) || kb.IsKeyDown(Keys.Up);
        var down = kb.IsKeyDown(Keys.S) || kb.IsKeyDown(Keys.Down);

        return new ControllerState
        {
            A = kb.IsKeyDown(Keys.Space),
            B = kb.IsKeyDown(Keys.LeftShift),
            X = kb.IsKeyDown(Keys.X),
            Y = kb.IsKeyDown(Keys.C),
            Start = kb.IsKeyDown(Keys.Escape),
            Back = kb.IsKeyDown(Keys.Back),
            DPadUp = up,
            DPadDown = down,
            DPadLeft = left,
            DPadRight = right,
            LeftStick = new Vector2((right ? 1 : 0) - (left ? 1 : 0), (up ? 1 : 0) - (down ? 1 : 0)),
        };
    }
}
