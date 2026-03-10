using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
namespace Gamelab.Input;

public interface IInputDevice;
public record KeyboardLeft : IInputDevice;
public record KeyboardRight : IInputDevice;
public record Controller(int Idx) : IInputDevice;

public class InputHandler
{
    public InputState State { get; set; }
    public IInputDevice DevicePlayerA { get; set; }
    public IInputDevice DevicePlayerB { get; set; }
    public static InputHandler Instance { get; } = new();
    private InputHandler()
    {
        // Initialize input devices by checking connected gamepads. 
        // If none are connected, default to keyboard controls. 
        // If one gamepad is connected, assign it to Player A and use keyboard for Player B.
        for (int i = 0; i < GamePad.MaximumGamePadCount; i++)
        {
            var playerIndex = (PlayerIndex)i;
            var capabilities = GamePad.GetCapabilities(playerIndex);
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
    public InputState SampleAndUpdate()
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
        

        State = new InputState
        {
            InputPlayerA = DevicePlayerA switch
            {
                KeyboardLeft => GetControllerStateKeyboard(keyboard, true),
                KeyboardRight => GetControllerStateKeyboard(keyboard, false),
                Controller c when gamePads.ContainsKey(c.Idx) => GetControllerStateGamePad(gamePads[c.Idx]),
                _ => new ControllerState(),
            },
            InputPlayerB = DevicePlayerB switch
            {
                KeyboardLeft => GetControllerStateKeyboard(keyboard, true),
                KeyboardRight => GetControllerStateKeyboard(keyboard, false),
                Controller c when gamePads.ContainsKey(c.Idx) => GetControllerStateGamePad(gamePads[c.Idx]),
                _ => new ControllerState(),
            }
        };
        return State;
    }

    private ControllerState GetControllerStateGamePad(GamePadState gamePad)
    {
        var actions = new Dictionary<InputAction, bool>();
        foreach (InputAction action in Enum.GetValues<InputAction>())
        {
            if (InputBindings.Instance.GamePad.TryGetValue(action, out var button))
                actions[action] = gamePad.IsButtonDown(button);
            else
                actions[action] = false;
        }
        
        return new ControllerState
        {
            Actions = actions,
            LeftStick = new FixedMathSharp.Vector2d(gamePad.ThumbSticks.Left.X, gamePad.ThumbSticks.Left.Y),
            RightStick = new FixedMathSharp.Vector2d(gamePad.ThumbSticks.Right.X, gamePad.ThumbSticks.Right.Y),
        };
    }

    private ControllerState GetControllerStateKeyboard(KeyboardState keyboard, bool is_primary)
    {
        var actions = new Dictionary<InputAction, bool>();
        var input_bindings = is_primary ? InputBindings.Instance.Keyboard0 : InputBindings.Instance.Keyboard1;
        foreach (InputAction action in Enum.GetValues<InputAction>())
        {   
            if (input_bindings.TryGetValue(action, out var key))
                actions[action] = keyboard.IsKeyDown(key);
            else
                actions[action] = false;
        }
        var leftStickX = (actions[InputAction.MoveRight] ? 1 : 0) - (actions[InputAction.MoveLeft] ? 1 : 0);
        var leftStickY = (actions[InputAction.MoveUp] ? 1 : 0) - (actions[InputAction.MoveDown] ? 1 : 0);
        
        return new ControllerState
        {
            Actions = actions,
            LeftStick = new FixedMathSharp.Vector2d(leftStickX, leftStickY),
            RightStick = FixedMathSharp.Vector2d.Zero,
        };
    }
}
