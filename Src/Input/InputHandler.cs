using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using static Gamelab.Input.InputAction;


namespace Gamelab.Input;

public interface IInputDevice;
public record KeyboardLeft : IInputDevice;
public record KeyboardRight : IInputDevice;
public record Controller(int Idx) : IInputDevice;

public static class InputHandler
{
    public static InputState State { get; set; }
    public static IInputDevice DevicePlayerA { get; set; }
    public static IInputDevice DevicePlayerB { get; set; }
    static InputHandler()
    {
        State = new InputState
        {
            InputPlayerA = new ControllerState(),
            InputPlayerB = new ControllerState()
        };

        // Initialize input devices by checking connected gamepads.
        // If none are connected, default to keyboard controls.
        // If one gamepad is connected, assign it to Player A and use keyboard for Player B.
        for (int i = 0; i < GamePad.MaximumGamePadCount; i++)
        {
            var capabilities = GamePad.GetCapabilities(i);
            if (capabilities.IsConnected)
            {
                if (DevicePlayerA == null)
                    DevicePlayerA = new Controller(i);
                else if (DevicePlayerB == null)
                {
                    DevicePlayerB = new Controller(i);
                    break;
                }
            }
        }
        DevicePlayerA ??= new KeyboardLeft();

        if (DevicePlayerB == null)
        {
            if (DevicePlayerA is KeyboardLeft)
                DevicePlayerB = new KeyboardRight();
            else
                DevicePlayerB = new KeyboardLeft();
        }
    }

    // Sample the current state of the input devices and update the InputState accordingly.
    public static InputState SampleAndUpdate()
    {
        var keyboard = Keyboard.GetState();
        var gamePads = new Dictionary<int, GamePadState>();
        for (int i = 0; i < GamePad.MaximumGamePadCount; i++)
        {
            var playerIndex = (PlayerIndex)i;
            var capabilities = GamePad.GetCapabilities(playerIndex);
            if (capabilities.IsConnected)
            {
                gamePads[i] = GamePad.GetState(playerIndex);
            }
        }

        var newInputPlayerA = DevicePlayerA switch
        {
            KeyboardLeft => GetControllerStateKeyboard(keyboard, true),
            KeyboardRight => GetControllerStateKeyboard(keyboard, false),
            Controller c when gamePads.ContainsKey(c.Idx) => GetControllerStateGamePad(gamePads[c.Idx]),
            _ => new ControllerState(),
        };
        var newInputPlayerB = DevicePlayerB switch
        {
            KeyboardLeft => GetControllerStateKeyboard(keyboard, true),
            KeyboardRight => GetControllerStateKeyboard(keyboard, false),
            Controller c when gamePads.ContainsKey(c.Idx) => GetControllerStateGamePad(gamePads[c.Idx]),
            _ => new ControllerState(),
        };


        var actionsA = newInputPlayerA.Actions;
        var actionsB = newInputPlayerB.Actions;
        foreach (InputAction action in Enum.GetValues<InputAction>())
        {
            actionsA[(int)action] = Utils.Math.SaturatingUpdate(actionsA[(int)action], State.InputPlayerA.Actions[(int)action]);
            actionsB[(int)action] = Utils.Math.SaturatingUpdate(actionsB[(int)action], State.InputPlayerB.Actions[(int)action]);
        }


        State = new InputState
        {
            InputPlayerA = new ControllerState { Actions = actionsA, LeftStick = newInputPlayerA.LeftStick, RightStick = newInputPlayerA.RightStick },
            InputPlayerB = new ControllerState { Actions = actionsB, LeftStick = newInputPlayerB.LeftStick, RightStick = newInputPlayerB.RightStick }
        };
        return State;
    }

    public static void SwapControls()
    {
        (DevicePlayerA, DevicePlayerB) = (DevicePlayerB, DevicePlayerA);
    }

    public static bool GetBoolA(InputAction action) => State.InputPlayerA.GetBool(action);
    public static bool GetBoolB(InputAction action) => State.InputPlayerB.GetBool(action);
    public static bool GetBoolAny(InputAction action) => GetBoolA(action) || GetBoolB(action);
    public static bool GetFreshA(InputAction action) => State.InputPlayerA.GetFresh(action);
    public static bool GetFreshB(InputAction action) => State.InputPlayerB.GetFresh(action);
    public static bool GetFreshAny(InputAction action) => GetFreshA(action) || GetFreshB(action);
    public static int GetIntA(InputAction action) => State.InputPlayerA.GetInt(action);
    public static int GetIntB(InputAction action) => State.InputPlayerB.GetInt(action);
    public static int GetIntAny(InputAction action) => Math.Max(GetIntA(action), GetIntB(action));

    private static ControllerState GetControllerStateGamePad(GamePadState gamePad)
    {
        var actions = new int[Enum.GetValues<InputAction>().Length];
        foreach (InputAction action in Enum.GetValues<InputAction>())
            if (InputBindings.Instance.GamePad.TryGetValue(action, out var button))
                actions[(int)action] = gamePad.IsButtonDown(button) ? 1 : 0;

        // Map thumbstick directions to menu navigation if not already triggered by buttons
        if (actions[(int)MenuDown] == 0 && actions[(int)MenuUp] == 0)
        {
            actions[(int)MenuDown] = gamePad.ThumbSticks.Left.Y < -0.5f ? 1 : 0;
            actions[(int)MenuUp] = gamePad.ThumbSticks.Left.Y > 0.5f ? 1 : 0;
        }

        return new ControllerState
        {
            Actions = actions,
            LeftStick = gamePad.ThumbSticks.Left,
            RightStick = gamePad.ThumbSticks.Right,
        };
    }

    private static ControllerState GetControllerStateKeyboard(KeyboardState keyboard, bool is_primary)
    {
        var actions = new int[Enum.GetValues<InputAction>().Length];
        var input_bindings = is_primary ? InputBindings.Instance.Keyboard0 : InputBindings.Instance.Keyboard1;
        foreach (InputAction action in Enum.GetValues<InputAction>())
            if (input_bindings.TryGetValue(action, out var key))
                actions[(int)action] = keyboard.IsKeyDown(key) ? 1 : 0;

        var leftStickX = actions[(int)MoveRight] - actions[(int)MoveLeft];

        return new ControllerState
        {
            Actions = actions,
            LeftStick = new Vector2(leftStickX, 0),
            RightStick = Vector2.Zero,
        };
    }
}
