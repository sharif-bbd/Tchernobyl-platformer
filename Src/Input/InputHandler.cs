using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Gamelab.Input;

public class PlayerInput
{
    private ControllerState Current;
    private int _heldA, _heldB, _heldX, _heldY;

    // Face buttons
    public bool A => Current.A;
    public bool B => Current.B;
    public bool X => Current.X;
    public bool Y => Current.Y;

    // Menu
    public bool Start => Current.Start;
    public bool Back => Current.Back;

    // Shoulders
    public bool LeftShoulder => Current.LeftShoulder;
    public bool RightShoulder => Current.RightShoulder;

    // Stick buttons
    public bool LeftStickButton => Current.LeftStickButton;
    public bool RightStickButton => Current.RightStickButton;

    // DPad
    public bool DPadUp => Current.DPadUp;
    public bool DPadDown => Current.DPadDown;
    public bool DPadLeft => Current.DPadLeft;
    public bool DPadRight => Current.DPadRight;

    // Triggers + Sticks
    public float LeftTrigger => Current.LeftTrigger;
    public float RightTrigger => Current.RightTrigger;
    public Vector2 LeftStick => Current.LeftStick;
    public Vector2 RightStick => Current.RightStick;

    // Hold counters — 0 = not held, 1 = just pressed, N = held for N frames
    public int HeldA => _heldA;
    public int HeldB => _heldB;
    public int HeldX => _heldX;
    public int HeldY => _heldY;

    // Edge detection
    public bool APressed => _heldA == 1;
    public bool BPressed => _heldB == 1;
    public bool XPressed => _heldX == 1;
    public bool YPressed => _heldY == 1;

    public void Update(ControllerState state)
    {
        Current = state;
        _heldA = state.A ? _heldA + 1 : 0;
        _heldB = state.B ? _heldB + 1 : 0;
        _heldX = state.X ? _heldX + 1 : 0;
        _heldY = state.Y ? _heldY + 1 : 0;
    }
}

public class InputHandler
{
    private static readonly PlayerInput Input1 = new();
    private static readonly PlayerInput Input2 = new();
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
